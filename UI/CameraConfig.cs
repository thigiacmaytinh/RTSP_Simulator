using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CameraSimulator
{
    public sealed class CameraConfig
    {
        public string Name { get; set; } = "cam1";
        public int Port { get; set; } = 8555;
        public SourceKind Source { get; set; } = SourceKind.Video;
        public StreamMode Mode { get; set; } = StreamMode.Auto;
        public string Path { get; set; } = "";
        public int Width { get; set; }
        // 0 = source, or 1920 for image folders
        public int Height { get; set; }
        public int Fps { get; set; }
        // 0 = source, or 15 for image folders
        public int BitrateKbps { get; set; } = 4000;
        public string Encoder { get; set; } = "auto";
        public bool AutoNext { get; set; }
        public int IntervalMs { get; set; } = 3000;
        public int ImageIndex { get; set; }
        public string Url(string host)
        {
            return "rtsp://" + host + ":" + Port + "/" + Name;
        }
        public CameraConfig Copy()
        {
            return (CameraConfig)MemberwiseClone();
        }
        public override string ToString()
        {
            return Name + "  :" + Port + "  (" + Source + ")";
        }
        public void Validate(bool requireSource)
        {
            if (!Regex.IsMatch(Name ?? "", "^[A-Za-z0-9_-]{1,64}$"))
                throw new ArgumentException("Camera name: 1–64 ASCII letters, digits, _ or -.");
            if (Port < 1024 || Port > 65535)
                throw new ArgumentException("Port must be 1024–65535.");
            if (!Enum.IsDefined(typeof(SourceKind), Source) || !Enum.IsDefined(typeof(StreamMode), Mode))
                throw new ArgumentException("Invalid source/mode.");
            if ((Width == 0) != (Height == 0) || Width < 0 || Height < 0 || Width > 7680 || Height > 4320 || Width % 2 != 0 || Height % 2 != 0)
                throw new ArgumentException("Use 0 × 0 (source) or positive even dimensions up to 7680 × 4320.");
            if (Fps < 0 || Fps > 120 || BitrateKbps < 100 || BitrateKbps > 100000 || IntervalMs < 100 || IntervalMs > 86400000)
                throw new ArgumentException("Invalid FPS, bitrate or interval.");
            if (Source == SourceKind.ImageFolder && Mode == StreamMode.Direct)
                throw new ArgumentException("Image folders require Auto or Transcode.");
            if (requireSource && (Source == SourceKind.Video ? !File.Exists(Path) : !Directory.Exists(Path)))
                throw new FileNotFoundException("Source not found: " + Path);
        }
    }
}
