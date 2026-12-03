using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CameraSimulator
{
    [XmlRoot("CameraSimulator")]
    public sealed class SimulatorSettings
    {
        public string AdvertisedHost { get; set; } = "127.0.0.1";
        public List<CameraConfig> Cameras { get; set; } = new List<CameraConfig>();

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static string SettingsPath
        {
            get
            {
                return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CameraSimulator", "settings.xml");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static SimulatorSettings Load(string path)
        {
            if (!File.Exists(path))
                return new SimulatorSettings();

            using (var fs = File.OpenRead(path))
            {
                using(var xml = System.Xml.XmlReader.Create(fs, new System.Xml.XmlReaderSettings
                {
                    DtdProcessing = System.Xml.DtdProcessing.Prohibit,
                    XmlResolver = null
                }))
                {
                    var s = (SimulatorSettings)new XmlSerializer(typeof(SimulatorSettings)).Deserialize(xml);
                    foreach(var c in s.Cameras)
                        c.Validate(false);
                    if(s.Cameras.Select(c => c.Port).Distinct().Count() != s.Cameras.Count)
                        throw new InvalidDataException("Duplicate camera ports.");
                    return s;
                }
            }                
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Save(string path)
        {
            path = System.IO.Path.GetFullPath(path);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            var temp = path + ".tmp";
            using (var fs = File.Create(temp))
                new XmlSerializer(typeof(SimulatorSettings)).Serialize(fs, this);

            if (File.Exists(path))
                File.Replace(temp, path, null);
            else 
                File.Move(temp, path);
        }
    }
}
