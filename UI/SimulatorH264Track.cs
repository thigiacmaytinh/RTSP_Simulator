using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharpRTSPServer;
using TGMT;

namespace CameraSimulator
{
    // RFC 6184: SharpRTSP packetizes large NALs as FU-A, so advertise non-interleaved mode explicitly.
    internal sealed class SimulatorH264Track : H264Track
    {
        public override StringBuilder BuildSDP(StringBuilder sdp)
        {
            var media = new StringBuilder();
            base.BuildSDP(media);
            var value = media.ToString();
            if (!value.Contains("packetization-mode="))
                value = value.Replace("profile-level-id=", "packetization-mode=1; profile-level-id=");
            return sdp.Append(value);
        }
    }
}
