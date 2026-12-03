using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CameraSimulator
{
    public enum SourceKind
    {
        Video, ImageFolder
    }
    public enum StreamMode
    {
        Auto, Direct, Transcode
    }

    public enum CameraFault
    {
        Normal, NoSignal, Disconnected
    }
}
