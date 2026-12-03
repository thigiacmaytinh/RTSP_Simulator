using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharpRTSPServer;
using TGMT;

namespace CameraSimulator
{
    public static class H264
    {

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static int Start(byte[] a, int i, out int n)
        {
            for (; i + 2 < a.Length; i++)
                if (a[i] == 0 && a[i+1] == 0)
            {
                if (a[i+2] == 1)
                {
                    n = 3;
                    return i;
                }
                if (i+3<a.Length && a[i+2] == 0 && a[i+3] == 1)
                {
                    n = 4;
                    return i;
                }
            }
            n = 0;
            return -1;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static List<byte[]> Split(byte[] a)
        {
            var result = new List<byte[]>();
            int n;
            int p = Start(a, 0, out n);
            if (p<0)
                throw new InvalidOperationException("Expected Annex-B H264 from FFmpeg bitstream filter.");
            while (p >= 0)
            {
                int begin = p+n;
                int next = Start(a, begin, out n);
                int end = next<0?a.Length :next;
                while (end>begin && a[end-1] == 0)
                    end--;
                if (end>begin)
                {
                    var nal = new byte[end-begin];
                    Buffer.BlockCopy(a, begin, nal, 0, nal.Length);
                    result.Add(nal);
                }
                p = next;
            }
            return result;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static int Type(byte[] n)
        {
            return n[0]&31;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static bool IsIdr(IEnumerable<byte[]> nals)
        {
            return nals.Any(n => Type(n) == 5);
        }
    }
}
