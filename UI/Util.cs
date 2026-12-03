using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using TGMTcs;

namespace CameraSimulator
{
    public static class Util
    {
        private static readonly HashSet<string> Extensions = new HashSet<string>(new[]
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"
        }, StringComparer.OrdinalIgnoreCase);

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static string[] List(string folder)
        {
            return Directory.EnumerateFiles(folder).Where(p => Extensions.Contains(System.IO.Path.GetExtension(p))).OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static Bitmap Fit(Image img, int w, int h)
        {
            var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            try
            {
                using(var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Black);
                    g.InterpolationMode = InterpolationMode.Bilinear;
                    double r = Math.Min((double)w / img.Width, (double)h / img.Height);
                    int dw = Math.Max(1, (int)Math.Round(img.Width * r)), dh = Math.Max(1, (int)Math.Round(img.Height * r));
                    g.DrawImage(img, new Rectangle((w - dw) / 2, (h - dh) / 2, dw, dh));
                }
                return bmp;
            }
            catch
            {
                bmp.Dispose();
                throw;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static Bitmap Preview(Image img)
        {
            return Fit(img, 640, 360);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static Bitmap Create(string path)
        {
            Bitmap bmp = null;
            try
            {
                using(Bitmap img = TGMTimage.LoadBitmapWithoutLock(path))
                {
                    bmp = new Bitmap(60, 40);
                    using(Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        double scale = Math.Min(60.0 / img.Width, 40.0 / img.Height);
                        int w = Math.Max(1, (int)(img.Width * scale));
                        int h = Math.Max(1, (int)(img.Height * scale));
                        g.DrawImage(img, (60 - w) / 2, (40 - h) / 2, w, h);
                    }
                }
                return bmp;
            }
            catch
            {
                if(bmp != null)
                    bmp.Dispose();
                return null;
            }
        }
    }
}
