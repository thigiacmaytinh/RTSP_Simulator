using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TGMT;
using TGMTcs;

namespace CameraSimulator
{
    // Public, UI-independent manager. One worker / FFmpeg context / RTSP port per camera.
    public sealed class RtspSimulatorMgr : IDisposable
    {
        readonly object _gate = new object();
        readonly CameraConfig _config;
        CancellationTokenSource _cts;
        Task _worker;
        Bitmap _latestPreview;
        string _status = "Stopped";
        string[] _images = new string[0];
        int _imageIndex, _imageRevision;
        int _fault, _previewEnabled, _autoNext, _intervalMs;
        bool _disposed;
        public CameraConfig Config
        {
            get
            {
                lock (_gate)
                {
                    var c = _config.Copy();
                    c.ImageIndex = _imageIndex;
                    c.AutoNext = _autoNext != 0;
                    c.IntervalMs = _intervalMs;
                    return c;
                }
            }
        }
        public string Status
        {
            get
            {
                lock (_gate)
                    return _status;
            }
        }
        public bool IsRunning
        {
            get
            {
                lock (_gate)
                    return _worker != null && !_worker.IsCompleted;
            }
        }
        public int ImageIndex
        {
            get
            {
                lock (_gate)
                    return _imageIndex;
            }
        }
        public string[] Images
        {
            get
            {
                lock (_gate)
                    return (string[])_images.Clone();
            }
        }
        public CameraFault Fault
        {
            get
            {
                return (CameraFault)Volatile.Read(ref _fault);
            }
        }
        public bool PreviewEnabled
        {
            get
            {
                return Volatile.Read(ref _previewEnabled) != 0;
            }
            set
            {
                Volatile.Write(ref _previewEnabled, value?1 :0);
                if (!value)
                    ClearPreview();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public RtspSimulatorMgr(CameraConfig c)
        {
            c.Validate(false);
            _config = c.Copy();
            _imageIndex = Math.Max(0, c.ImageIndex);
            _autoNext = c.AutoNext?1 :0;
            _intervalMs = c.IntervalMs;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public string GetRtspUrl(string host)
        {
            return _config.Url(host);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void SetFault(CameraFault value)
        {
            if (!Enum.IsDefined(typeof(CameraFault), value))
                throw new ArgumentException();
            Volatile.Write(ref _fault,(int)value);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void SetAutoNext(bool enabled, int intervalMilliseconds)
        {
            if (intervalMilliseconds<100 || intervalMilliseconds>86400000)
                throw new ArgumentOutOfRangeException("intervalMilliseconds");
            lock (_gate)
            {
                _autoNext = enabled?1 :0;
                _intervalMs = intervalMilliseconds;
                _imageRevision++;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void SelectImage(int index)
        {
            lock (_gate)
            {
                if (index<0 || index >= _images.Length)
                    return;
                _imageIndex = index;
                _imageRevision++;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void NextImage()
        {
            MoveImage(1);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PreviousImage()
        {
            MoveImage(-1);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void MoveImage(int d)
        {
            lock (_gate)
            {
                if (_images.Length == 0)
                    return;
                _imageIndex = (_imageIndex+d+_images.Length)%_images.Length;
                _imageRevision++;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void SetStatus(string s)
        {
            lock (_gate)
                _status = s;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public Bitmap TakePreview()
        {
            lock (_gate)
            {
                var b = _latestPreview;
                _latestPreview = null;
                return b;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ClearPreview()
        {
            lock (_gate)
            {
                if (_latestPreview != null)
                    _latestPreview.Dispose();
                _latestPreview = null;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void PublishPreview(Bitmap b)
        {
            if (b == null)
                return;
            lock (_gate)
            {
                if (!PreviewEnabled)
                {
                    b.Dispose();
                    return;
                }
                if (_latestPreview != null)
                    _latestPreview.Dispose();
                _latestPreview = b;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Start()
        {
            lock (_gate)
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(RtspSimulatorMgr));
                if (_worker != null && !_worker.IsCompleted)
                    return;
                _config.Validate(true);
                if (_cts != null)
                    _cts.Dispose();
                _cts = new CancellationTokenSource();
                var token = _cts.Token;
                _fault = 0;
                _status = "Starting...";
                _worker = Task.Factory.StartNew(() => Run(token), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public async Task StopAsync()
        {
            Task t;
            lock (_gate)
            {
                t = _worker;
                if (t != null && !t.IsCompleted)
                    _cts.Cancel();
            }
            if (t != null)
                await t.ConfigureAwait(false);
            ClearPreview();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Dispose()
        {
            lock (_gate)
            {
                if (_disposed)
                    return;
                _disposed = true;
            }
            StopAsync().GetAwaiter().GetResult();
            lock (_gate)
            {
                if (_cts != null)
                    _cts.Dispose();
                _cts = null;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void Run(CancellationToken token)
        {
            try
            {
                using (var rtsp = new RtspEndpoint(_config))
                {
                    if (_config.Source == SourceKind.ImageFolder)
                        RunImages(rtsp, token);
                    else RunVideo(rtsp, token);
                }
                SetStatus("Stopped");
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                SetStatus("Stopped");
            }
            catch (Exception e)
            {
                SetStatus("Error: "+e.Message);
                Trace.WriteLine(e);
            }
            finally
            {
                ClearPreview();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static int SourceFps(double fps)
        {
            return fps>0 && fps <= 120?Math.Max(1,(int)Math.Round(fps)) :25;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static long Duration(double fps)
        {
            return fps>0 && fps <= 240?Math.Max(1,(long)Math.Round(90000/fps)) :3600;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static long Timestamp(SimulatorPacket p)
        {
            return p.Dts90k != long.MinValue?p.Dts90k :p.Pts90k;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private bool HandleFault(RtspEndpoint rtsp, string mode, ref CameraFault last, ref bool forceKey)
        {
            var f = Fault;
            if (f != last)
            {
                forceKey = true;
                rtsp.RequireKeyFrame();
                last = f;
            }
            if (f == CameraFault.Disconnected)
            {
                if (rtsp.Online)
                    rtsp.Dispose();
                SetStatus("Disconnected | "+mode);
                return false;
            }
            if (f == CameraFault.NoSignal)
            {
                SetStatus("No RTP (signal lost) | "+mode);
                return false;
            }
            if (!rtsp.Online && rtsp.HasParameters)
            {
                rtsp.Open();
                forceKey = true;
            }
            SetStatus((rtsp.Online?"Streaming | " :"Starting | ")+mode);
            return rtsp.Online;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void RunVideo(RtspEndpoint rtsp, CancellationToken token)
        {
            int w, h, fps;
            double originalFps;
            bool h264;
            using (var info = new SimulatorReader(_config.Path, false))
            {
                w = info.Width;
                h = info.Height;
                originalFps = info.Fps;
                fps = SourceFps(originalFps);
                h264 = info.IsH264;
            }
            bool sameSize = _config.Width == 0 || (_config.Width == w && _config.Height == h);
            bool sameFps = _config.Fps == 0 || (originalFps>0 && Math.Abs(originalFps-_config.Fps)<0.001);
            bool canDirect = h264 && sameSize && sameFps;
            if (_config.Mode == StreamMode.Direct && !canDirect)
                throw new InvalidOperationException("Direct requires H264 with unchanged resolution/FPS. Use Auto or Transcode.");
            if (canDirect && _config.Mode != StreamMode.Transcode)
            {
                SimulatorReader reader = null;
                SimulatorPacket first = null;
                try
                {
                    reader = new SimulatorReader(_config.Path, true);
                    first = FindFirstIdr(reader, rtsp, token);
                }
                catch (OperationCanceledException)
                {
                    if (reader != null)
                        reader.Dispose();
                    throw;
                }
                catch (Exception e)
                {
                    if (reader != null)
                        reader.Dispose();
                    reader = null;
                    if (_config.Mode == StreamMode.Direct)
                        throw;
                    rtsp.ResetParameters();
                    Trace.WriteLine("Direct preflight fallback: "+e.Message);
                }
                if (reader != null)
                {
                    RunDirect(rtsp, reader, first, originalFps, token);
                    return;
                }
            }
            if (_config.Width != 0)
            {
                w = _config.Width;
                h = _config.Height;
            }
            else
            {
                w = (w+1)&~1;
                h = (h+1)&~1;
            }
            if (_config.Fps != 0)
                fps = _config.Fps;
            RunEncodedVideo(rtsp, w, h, fps, token);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private SimulatorPacket FindFirstIdr(SimulatorReader r, RtspEndpoint rtsp, CancellationToken token)
        {
            for (int i = 0; i<2000; i++)
            {
                token.ThrowIfCancellationRequested();
                var p = r.ReadPacket();
                if (p == null)
                    break;
                var n = rtsp.Inspect(p);
                if (H264.IsIdr(n) && rtsp.HasParameters)
                    return p;
            }
            throw new InvalidDataException("No usable H264 IDR with SPS/PPS in the first 2000 video packets.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void RunDirect(RtspEndpoint rtsp, SimulatorReader r, SimulatorPacket first, double fps, CancellationToken token)
        {
            var clock = new StreamClock();
            long loopBase = 0, defaultDur = Duration(fps);
            CameraFault last = CameraFault.Normal;
            bool forceKey = false;
            string mode = "Direct H264 | "+r.Width+"x"+r.Height+" @ "+fps.ToString("0.##")+" fps";
            bool previewActive = false;
            long lastPreview = -90000;
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    long origin = Timestamp(first), lastDts = -defaultDur, maxEnd = 0;
                    if (origin == long.MinValue)
                        origin = 0;
                    var p = first;
                    previewActive = false;
                    r.ResetPreview();
                    rtsp.RequireKeyFrame();
                    while (p != null)
                    {
                        token.ThrowIfCancellationRequested();
                        long dt = Timestamp(p);
                        long relative = dt == long.MinValue?lastDts+defaultDur :Math.Max(0, dt-origin);
                        if (relative<lastDts)
                            relative = lastDts+defaultDur;
                        long pts = p.Pts90k == long.MinValue?relative :relative+(p.Pts90k-(dt == long.MinValue?p.Pts90k :dt));
                        long dur = p.Duration90k>0?p.Duration90k :defaultDur;
                        clock.Wait(loopBase+relative, token);
                        var nals = rtsp.Inspect(p);
                        bool send = HandleFault(rtsp, mode, ref last, ref forceKey);
                        if (send)
                            rtsp.Send(nals, loopBase+pts);
                        if (!PreviewEnabled && previewActive)
                        {
                            r.ResetPreview();
                            previewActive = false;
                        }
                        if (PreviewEnabled)
                        {
                            if (!previewActive && H264.IsIdr(nals))
                                previewActive = true;
                            if (previewActive)
                            {
                                // Decode all preview packets for reference integrity; only publish 10 fps.
                                try
                                {
                                    var b = r.PreviewPacket(p, Math.Max(2, Math.Min(r.Width, 640)), Math.Max(2,(int)Math.Round(r.Height*Math.Min(1, 640.0/r.Width))));
                                    if (b != null)
                                    {
                                        if (loopBase+relative-lastPreview >= 9000)
                                        {
                                            lastPreview = loopBase+relative;
                                            PublishPreview(b);
                                        }
                                        else b.Dispose();
                                    }
                                }
                                catch (Exception e)
                                {
                                    Trace.WriteLine("Preview: "+e.Message);
                                    r.ResetPreview();
                                    previewActive = false;
                                }
                            }
                        }
                        maxEnd = Math.Max(maxEnd, relative+dur);
                        lastDts = relative;
                        p = r.ReadPacket();
                    }
                    loopBase += Math.Max(defaultDur, maxEnd);
                    r.Dispose();
                    r = null;
                    r = new SimulatorReader(_config.Path, true);
                    first = FindFirstIdr(r, rtsp, token);
                }
            }
            finally
            {
                if (r != null)
                    r.Dispose();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static IEnumerable<string> Encoders(string preference)
        {
            var available = new HashSet<string>(SimulatorEncoder.AvailableEncoders(), StringComparer.OrdinalIgnoreCase);
            if (available.Contains("h264_mf"))
                available.Add("h264_mf_sw");
            if (!string.Equals(preference, "auto", StringComparison.OrdinalIgnoreCase))
            {
                if (!available.Contains(preference))
                    throw new InvalidOperationException("Encoder not built: "+preference);
                return new[]
                {
                    preference
                };
            }
            return new[]
            {
                "h264_nvenc", "h264_qsv", "h264_amf", "h264_mf", "libx264", "libopenh264", "h264_mf_sw"
            }.Where(available.Contains).Concat(available.OrderBy(x => x)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }
        // Probe real frame output (not merely encoder registration) before selecting a backend.

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private SimulatorEncoder OpenEncoder(int w, int h, int fps, Bitmap initial, out List<SimulatorPacket> warmup, out long submitted, CancellationToken token)
        {
            var errors = new List<string>();
            foreach (string name in Encoders(_config.Encoder))
            {
                SimulatorEncoder e = null;
                try
                {
                    token.ThrowIfCancellationRequested();
                    e = new SimulatorEncoder(name, w, h, fps, checked(_config.BitrateKbps*1000));
                    e.SetImage(initial);
                    var packets = new List<SimulatorPacket>();
                    bool sps = false, pps = false, idr = false;
                    long i = 0;
                    for (; i<Math.Min(120, Math.Max(12, fps*2)); i++)
                    {
                        token.ThrowIfCancellationRequested();
                        var result = e.Encode(i, i == 0);
                        packets.AddRange(result);
                        foreach (var p in result)
                            foreach (var n in H264.Split(p.Data))
                        {
                            sps |= H264.Type(n) == 7;
                            pps |= H264.Type(n) == 8;
                            idr |= H264.Type(n) == 5;
                        }
                        if (sps && pps && idr)
                        {
                            warmup = packets;
                            submitted = i+1;
                            return e;
                        }
                    }
                    throw new InvalidOperationException("No Annex-B SPS/PPS/IDR during startup probe.");
                }
                catch (OperationCanceledException)
                {
                    if (e != null)
                        e.Dispose();
                    throw;
                }
                catch (Exception ex)
                {
                    if (e != null)
                        e.Dispose();
                    errors.Add(name+": "+ex.Message);
                }
            }
            throw new InvalidOperationException("No usable H264 encoder. Check FFmpeg build/driver. "+string.Join(" | ", errors));
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void SendEncoded(RtspEndpoint rtsp, IEnumerable<SimulatorPacket> packets, string mode, ref CameraFault last, ref bool forceKey)
        {
            foreach (var p in packets)
            {
                var n = rtsp.Inspect(p);
                bool canSend = HandleFault(rtsp, mode, ref last, ref forceKey);
                if (canSend)
                {
                    rtsp.Send(n, p.Pts90k == long.MinValue?0 :p.Pts90k);
                    if (H264.IsIdr(n))
                        forceKey = false;
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void RunImages(RtspEndpoint rtsp, CancellationToken token)
        {
            var files = Util.List(_config.Path);
            if (files.Length == 0)
                throw new InvalidDataException("Folder has no supported images.");
            lock (_gate)
            {
                _images = files;
                _imageIndex = Math.Min(_imageIndex, files.Length-1);
                _imageRevision++;
            }
            int w = _config.Width == 0?1920 :_config.Width, h = _config.Height == 0?1080 :_config.Height, fps = _config.Fps == 0?15 :_config.Fps;
            int active = -1, seen = -1;
            long lastSwitch = 0;
            Bitmap current = null;
            SimulatorEncoder encoder = null;
            var clock = new StreamClock();
            CameraFault last = CameraFault.Normal;
            bool forceKey = true;
            long frame = 0, lastPreview = -90000;
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    long now = clock.ElapsedMs;
                    int idx, rev, interval;
                    bool auto;
                    lock (_gate)
                    {
                        idx = _imageIndex;
                        rev = _imageRevision;
                        interval = _intervalMs;
                        auto = _autoNext != 0;
                    }
                    if (seen != rev)
                    {
                        seen = rev;
                        lastSwitch = now;
                    }
                    else if (auto && now-lastSwitch >= interval)
                    {
                        NextImage();
                        continue;
                    }
                    if (active != idx)
                    {
                        Bitmap next;
                        try
                        {
                            using (var src = TGMTimage.LoadBitmapWithoutLock(files[idx]))
                                next = Util.Fit(src, w, h);
                        }
                        catch (Exception e)
                        {
                            throw new InvalidDataException("Cannot read image: "+files[idx], e);
                        }
                        if (current != null)
                            current.Dispose();
                        current = next;
                        active = idx;
                        forceKey = true;
                        if (encoder != null)
                            encoder.SetImage(current);
                    }
                    if (encoder == null)
                    {
                        List<SimulatorPacket> warmup;
                        encoder = OpenEncoder(w, h, fps, current, out warmup, out frame, token);
                        string m = "Images | "+encoder.Name+" | "+w+"x"+h+" @ "+fps;
                        // Warm-up packets preserve decoder dependencies and are paced before continuing.
                        clock = new StreamClock();
                        lastSwitch = clock.ElapsedMs;
                        foreach (var p in warmup)
                        {
                            clock.Wait(Math.Max(0, p.Dts90k == long.MinValue?p.Pts90k :p.Dts90k), token);
                            SendEncoded(rtsp, new[]
                            {
                                p
                            }, m, ref last, ref forceKey);
                        }
                    }
                    string mode = "Images | "+encoder.Name+" | "+w+"x"+h+" @ "+fps;
                    long tick = frame*90000/fps;
                    clock.Wait(tick, token);
                    HandleFault(rtsp, mode, ref last, ref forceKey);
                    if (PreviewEnabled && (tick-lastPreview >= 9000 || forceKey))
                    {
                        PublishPreview(Util.Preview(current));
                        lastPreview = tick;
                    }
                    var packets = encoder.Encode(frame++, forceKey);
                    forceKey = false;
                    SendEncoded(rtsp, packets, mode, ref last, ref forceKey);
                }
            }
            finally
            {
                if (encoder != null)
                    encoder.Dispose();
                if (current != null)
                    current.Dispose();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void RunEncodedVideo(RtspEndpoint rtsp, int w, int h, int fps, CancellationToken token)
        {
            var clock = new StreamClock();
            CameraFault last = CameraFault.Normal;
            bool forceKey = true;
            long frame = 0, lastPreview = -90000;
            using (var source = new DecodedTimeline(_config.Path))
            {
                Bitmap fitted = null;
                SimulatorEncoder encoder = null;
                try
                {
                    // Use source timestamps to duplicate/drop decoded frames at requested output FPS.
                    Bitmap raw = source.At(0, token);
                    fitted = Util.Fit(raw, w, h);
                    Bitmap lastRaw = raw;
                    List<SimulatorPacket> warmup;
                    encoder = OpenEncoder(w, h, fps, fitted, out warmup, out frame, token);
                    string mode = "Transcode | "+encoder.Name+" | "+w+"x"+h+" @ "+fps;
                    clock = new StreamClock();
                    foreach (var p in warmup)
                    {
                        clock.Wait(Math.Max(0, p.Dts90k == long.MinValue?p.Pts90k :p.Dts90k), token);
                        SendEncoded(rtsp, new[]
                        {
                            p
                        }, mode, ref last, ref forceKey);
                    }
                    while (true)
                    {
                        token.ThrowIfCancellationRequested();
                        long tick = frame*90000/fps;
                        clock.Wait(tick, token);
                        raw = source.At(tick, token);
                        if (!ReferenceEquals(raw, lastRaw))
                        {
                            fitted.Dispose();
                            fitted = null;
                            fitted = Util.Fit(raw, w, h);
                            encoder.SetImage(fitted);
                            lastRaw = raw;
                        }
                        HandleFault(rtsp, mode, ref last, ref forceKey);
                        if (PreviewEnabled && tick-lastPreview >= 9000)
                        {
                            PublishPreview(Util.Preview(fitted));
                            lastPreview = tick;
                        }
                        var packets = encoder.Encode(frame++, forceKey);
                        forceKey = false;
                        SendEncoded(rtsp, packets, mode, ref last, ref forceKey);
                    }
                }
                finally
                {
                    if (encoder != null)
                        encoder.Dispose();
                    if (fitted != null)
                        fitted.Dispose();
                }
            }
        }
    }
}
