using System;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Diagnostics;
using TGMT;

namespace CameraSimulator
{
    internal static class SelfTest
    {

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static int Run(bool smoke)
        {
            var log = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "self-test.txt");
            try
            {
                byte[] input =
                {
                    0, 0, 0, 1, 0x67, 0x42, 0, 0x1e, 0, 0, 1, 0x68, 0x11, 0, 0, 1, 0x65, 0x22
                };
                var n = H264.Split(input);
                if (n.Count != 3 || H264.Type(n[0]) != 7 || !H264.IsIdr(n))
                    throw new Exception("Annex-B split test failed");
                var encoders = SimulatorEncoder.AvailableEncoders();
                var report = "PASS: Annex-B split; native bridge loaded.\r\nRegistered H264 encoders: "+string.Join(", ", encoders);
                if (smoke)
                {
                    Smoke();
                    report += "\r\nPASS: image camera encoding, two listeners, DESCRIBE, image selection, no signal, disconnect/restore.";
                }
                else report += "\r\nThis does not verify hardware encoder or RTSP runtime. Run --smoke-test for integration checks.";
                File.WriteAllText(log, report);
                return 0;
            }
            catch (Exception e)
            {
                File.WriteAllText(log, "FAIL: "+e);
                return 1;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static void WaitFor(Func<bool> condition, string description, params RtspSimulatorMgr[] cameras)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds<20000)
            {
                if (condition())
                    return;
                foreach (var m in cameras)
                    if (m.Status.StartsWith("Error:"))
                        throw new Exception(m.Status);
                Thread.Sleep(100);
            }
            throw new TimeoutException(description+": "+string.Join("; ", cameras.Select(m => m.Status)));
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static int FreePort()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int p = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return p;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static string Describe(int port, string name)
        {
            using (var c = new TcpClient())
            {
                c.ReceiveTimeout = 3000;
                c.SendTimeout = 3000;
                c.Connect(IPAddress.Loopback, port);
                using (var s = c.GetStream())
                {
                    var req = System.Text.Encoding.ASCII.GetBytes("DESCRIBE rtsp://127.0.0.1:"+port+"/"+name+" RTSP/1.0\r\nCSeq: 1\r\nAccept: application/sdp\r\n\r\n");
                    s.Write(req, 0, req.Length);
                    var reader = new StreamReader(s, System.Text.Encoding.ASCII);
                    string status = reader.ReadLine();
                    if (status == null || !status.Contains("200"))
                        throw new Exception("DESCRIBE: "+status);
                    int count = 0;
                    string line;
                    while (!string.IsNullOrEmpty(line = reader.ReadLine()))
                        if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                            count = int.Parse(line.Substring(15).Trim());
                    if (count<1 || count>65536)
                        throw new Exception("Invalid SDP size");
                    var buf = new char[count];
                    int off = 0;
                    while (off<count)
                    {
                        int n = reader.Read(buf, off, count-off);
                        if (n == 0)
                            throw new EndOfStreamException();
                        off += n;
                    }
                    string sdp = new string(buf);
                    if (!sdp.Contains("H264/90000") || !sdp.Contains("sprop-parameter-sets="))
                        throw new Exception("Unexpected SDP: "+sdp);
                    return sdp;
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static void Smoke()
        {
            string dir = Path.Combine(Path.GetTempPath(), "CameraSimulator-test-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                for (int i = 0; i<2; i++)
                    using (var b = new Bitmap(320, 240))
                        using (var g = Graphics.FromImage(b))
                {
                    g.Clear(i == 0?Color.DarkBlue :Color.DarkRed);
                    g.DrawString("TEST "+i, SystemFonts.DefaultFont, Brushes.White, 20, 20);
                    b.Save(Path.Combine(dir, i+".bmp"), System.Drawing.Imaging.ImageFormat.Bmp);
                }
                int a = FreePort(), bport;
                do
                {
                    bport = FreePort();
                }
                while (bport == a);
                using (var c1 = new RtspSimulatorMgr(new CameraConfig
                {
                    Name = "smoke1", Port = a, Path = dir, Source = SourceKind.ImageFolder, Width = 320, Height = 240, Fps = 5, BitrateKbps = 500
                })) using (var c2 = new RtspSimulatorMgr(new CameraConfig
                {
                    Name = "smoke2", Port = bport, Path = dir, Source = SourceKind.ImageFolder, Width = 320, Height = 240, Fps = 5, BitrateKbps = 500
                }))
                {
                    c1.Start();
                    WaitFor(() => c1.Status.StartsWith("Streaming"), "camera 1 startup", c1);
                    c2.Start();
                    WaitFor(() => c2.Status.StartsWith("Streaming"), "camera 2 startup", c2);
                    Describe(a, "smoke1");
                    Describe(bport, "smoke2");
                    c1.NextImage();
                    if (c1.ImageIndex != 1)
                        throw new Exception("Image index not advanced");
                    c1.SetFault(CameraFault.NoSignal);
                    WaitFor(() => c1.Status.StartsWith("No RTP"), "no signal", c1);
                    Describe(a, "smoke1");
                    c1.SetFault(CameraFault.Disconnected);
                    WaitFor(() => c1.Status.StartsWith("Disconnected"), "disconnect", c1);
                    Describe(bport, "smoke2");
                    try
                    {
                        using (var test = new TcpClient())
                        {
                            test.Connect(IPAddress.Loopback, a);
                            throw new InvalidOperationException("Disconnected port still accepting clients");
                        }
                    }
                    catch (SocketException)
                    {
                    }
                    c1.SetFault(CameraFault.Normal);
                    WaitFor(() => c1.Status.StartsWith("Streaming"), "restore", c1);
                    Describe(a, "smoke1");
                }
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
