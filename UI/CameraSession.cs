using System;
using System.Threading.Tasks;

namespace CameraSimulator
{
    internal sealed class CameraSession : IDisposable
    {
        private Task _stopTask;
        private bool _disposed;
        public CameraConfig Config { get; private set; }
        public RtspSimulatorMgr Manager { get; private set; }
        public bool Busy
        {
            get
            {
                return _stopTask != null && !_stopTask.IsCompleted;
            }
        }
        public bool Removing { get; set; }
        public bool Running
        {
            get
            {
                return Removing || Busy || (Manager != null && Manager.IsRunning);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public CameraSession(CameraConfig config)
        {
            Config = config.Copy();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void ApplyConfig(CameraConfig config)
        {
            if (Running)
                throw new InvalidOperationException("Stop camera before editing.");
            if (Manager != null)
            {
                Manager.Dispose();
                Manager = null;
            }
            Config = config.Copy();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Start()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(CameraSession));
            if (Running)
                return;
            Config.Validate(true);
            if (Manager != null)
            {
                Manager.Dispose();
                Manager = null;
            }
            Manager = new RtspSimulatorMgr(Config);
            try
            {
                Manager.Start();
            }
            catch
            {
                Manager.Dispose();
                Manager = null;
                throw;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public Task StopAsync()
        {
            if (Busy)
                return _stopTask;
            _stopTask = StopCoreAsync();
            return _stopTask;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async Task StopCoreAsync()
        {
            RtspSimulatorMgr manager = Manager;
            if (manager == null)
                return;
            await manager.StopAsync();
            Config.ImageIndex = manager.ImageIndex;
            manager.Dispose();
            Manager = null;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public CameraConfig Snapshot()
        {
            CameraConfig config = Config.Copy();
            if (Manager != null)
                config.ImageIndex = Manager.ImageIndex;
            return config;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public override string ToString()
        {
            return Config.ToString();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Dispose()
        {
            if (_disposed)
                return;
            // Called after awaited StopAsync on UI thread. No synchronous wait on UI continuations.
            if (Busy)
                throw new InvalidOperationException("Await StopAsync before disposing a camera.");
            if (Manager != null)
            {
                Manager.Dispose();
                Manager = null;
            }
            _disposed = true;
        }
    }
}
