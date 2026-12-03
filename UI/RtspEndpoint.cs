using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharpRTSPServer;
using TGMT;

namespace CameraSimulator
{
    // Owns one RTSP listener, one video track and all of its clients. Only the camera worker calls it.
    internal sealed class RtspEndpoint : IDisposable
    {
        readonly CameraConfig config;
        RTSPServer _server;
        H264Track _track;
        byte[] _sps, _pps;
        bool _waitingForIdr = true;
        public bool Online
        {
            get
            {
                return _server != null;
            }
        }
        public bool HasParameters
        {
            get
            {
                return _sps != null && _pps != null;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public RtspEndpoint(CameraConfig config)
        {
            this.config = config;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public List<byte[]> Inspect(SimulatorPacket packet)
        {
            var nals = H264.Split(packet.Data);
            foreach (var n in nals)
            {
                if (H264.Type(n) == 7 && n.Length >= 4)
                    _sps = n;
                else if (H264.Type(n) == 8)
                    _pps = n;
            }
            return nals;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Open()
        {
            if (Online)
                return;
            if (!HasParameters)
                throw new InvalidOperationException("Missing H264 SPS/PPS.");
            var t = new SimulatorH264Track();
            t.ProfileIdc = _sps[1];
            t.ProfileIop = _sps[2];
            t.Level = _sps[3];
            t.SetParameterSets(_sps, _pps);
            var s = new RTSPServer(config.Port, null);
            try
            {
                s.AddStreamSource(new RTSPStreamSource(config.Name, t, null));
                s.StartListen();
            }
            catch
            {
                s.Dispose();
                throw;
            }
            _track = t;
            _server = s;
            _waitingForIdr = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void ResetParameters()
        {
            if (Online)
                throw new InvalidOperationException("Cannot reset parameters while online.");
            _sps = null;
            _pps = null;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void RequireKeyFrame()
        {
            _waitingForIdr = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Send(List<byte[]> nals, long pts90k)
        {
            if (!Online || nals.Count == 0)
                return;
            bool idr = H264.IsIdr(nals);
            if (_waitingForIdr && !idr)
                return;
            if (idr)
            {
                _waitingForIdr = false;
                // Include current parameter sets on every IDR so late clients can begin decoding.
                nals = nals.Where(n => H264.Type(n) != 7 && H264.Type(n) != 8).ToList();
                nals.Insert(0, _pps);
                nals.Insert(0, _sps);
            }
            var samples = new List<ReadOnlyMemory<byte>>(nals.Count);
            foreach (var n in nals)
                samples.Add(new ReadOnlyMemory<byte>(n));
            _track.FeedInRawSamples(unchecked((uint)pts90k), samples);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Dispose()
        {
            var s = _server;
            _server = null;
            _track = null;
            _waitingForIdr = true;
            if (s != null)
                s.Dispose();
        }
    }
}
