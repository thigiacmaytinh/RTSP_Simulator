using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TGMT;

namespace CameraSimulator
{
    internal sealed class StreamClock
    {
        readonly Stopwatch sw = Stopwatch.StartNew();
        double correction;
        public long ElapsedMs
        {
            get
            {
                return sw.ElapsedMilliseconds;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Wait(long ticks90k, CancellationToken token)
        {
            double target = ticks90k/90.0+correction;
            double lag = sw.Elapsed.TotalMilliseconds-target;
            if (lag>500)
            {
                correction += lag;
                target += lag;
            }
            while (true)
            {
                token.ThrowIfCancellationRequested();
                double remain = target-sw.Elapsed.TotalMilliseconds;
                if (remain <= 0)
                    return;
                if (token.WaitHandle.WaitOne((int)Math.Max(1, Math.Min(50, Math.Ceiling(remain)))))
                    token.ThrowIfCancellationRequested();
            }
        }
    }
}
