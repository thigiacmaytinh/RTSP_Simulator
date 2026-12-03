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
    // Owns at most two decoded source frames. Reopens at EOF, keeps a continuous timeline.
    internal sealed class DecodedTimeline : IDisposable
    {
        readonly string path;
        SimulatorReader reader;
        Bitmap current, next;
        long nextAt, baseTicks, origin, lastRelative, step;
        bool haveOrigin;

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public DecodedTimeline(string path)
        {
            this.path = path;
            Open();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void Open()
        {
            reader = new SimulatorReader(path, false);
            step = reader.Fps>0?Math.Max(1,(long)Math.Round(90000/reader.Fps)) :3600;
            haveOrigin = false;
            lastRelative = -step;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private bool ReadNext(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            long pts = 0;
            next = reader.ReadFrame(ref pts, 0, 0);
            if (next == null)
                return false;
            if (!haveOrigin)
            {
                origin = pts == long.MinValue?0 :pts;
                haveOrigin = true;
            }
            long relative = pts == long.MinValue?lastRelative+step :Math.Max(0, pts-origin);
            if (relative <= lastRelative)
                relative = lastRelative+step;
            lastRelative = relative;
            nextAt = baseTicks+relative;
            return true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public Bitmap At(long ticks, CancellationToken token)
        {
            if (current == null && next == null && !ReadNext(token))
                throw new InvalidDataException("Video has no decoded frames.");
            while (next != null && nextAt <= ticks)
            {
                if (current != null)
                    current.Dispose();
                current = next;
                next = null;
                if (!ReadNext(token))
                {
                    baseTicks += Math.Max(step, lastRelative+step);
                    reader.Dispose();
                    reader = null;
                    Open();
                    if (!ReadNext(token))
                        throw new InvalidDataException("Video has no frames after loop.");
                }
            }
            if (current == null)
                throw new InvalidDataException("Missing first decoded frame.");
            return current;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Dispose()
        {
            if (reader != null)
                reader.Dispose();
            if (current != null)
                current.Dispose();
            if (next != null)
                next.Dispose();
        }
    }
}
