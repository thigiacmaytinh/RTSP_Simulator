using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CameraSimulator
{
    // UI-thread-owned collection. Individual camera workers are thread-safe and independent.
    internal sealed class CameraCollectionMgr
    {
        private static CameraCollectionMgr _instance;
        private readonly List<CameraSession> _cameras = new List<CameraSession>();
        private int _nextPort = 8555;

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private CameraCollectionMgr()
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static CameraCollectionMgr GetInstance()
        {
            if (_instance == null)
                _instance = new CameraCollectionMgr();
            return _instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Initialize(IEnumerable<CameraConfig> configs)
        {
            if (_cameras.Count != 0)
                throw new InvalidOperationException("Already initialized.");
            foreach (CameraConfig config in configs)
                _cameras.Add(new CameraSession(config));
            if (GetCameras(SourceKind.ImageFolder).Length == 0)
                Add(SourceKind.ImageFolder);
            if (GetCameras(SourceKind.Video).Length == 0)
                Add(SourceKind.Video);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public CameraSession[] GetCameras(SourceKind kind)
        {
            return _cameras.Where(c => c.Config.Source == kind).ToArray();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public CameraSession Add(SourceKind kind)
        {
            while (_cameras.Any(c => c.Config.Port == _nextPort))
                _nextPort++;
            if (_nextPort > 65535)
                throw new InvalidOperationException("No port available.");
            int port = _nextPort++;
            CameraSession session = new CameraSession(new CameraConfig
            {
                Name = "cam" +(port - 8554), Port = port, Source = kind, Fps = 0
            });
            _cameras.Add(session);
            return session;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void ValidatePort(int port, CameraSession except)
        {
            if (_cameras.Any(c => c != except && c.Config.Port == port))
                throw new ArgumentException("Port is already assigned to another camera.");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public async Task RemoveAsync(CameraSession session)
        {
            if (!_cameras.Contains(session))
                return;
            await session.StopAsync();
            session.Dispose();
            _cameras.Remove(session);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public CameraConfig[] GetConfigs()
        {
            return _cameras.Select(c => c.Snapshot()).ToArray();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public bool IsImageInUse(string path)
        {
            return _cameras.Any(c => c.Config.Source == SourceKind.ImageFolder && c.Running && string.Equals(System.IO.Path.GetFullPath(c.Config.Path).TrimEnd('\\', '/'), System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path)).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase));
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Release()
        {
            foreach (CameraSession session in _cameras.ToArray())
                session.Dispose();
            _cameras.Clear();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public Task StopAllAsync()
        {
            return Task.WhenAll(_cameras.ToArray().Select(c => c.StopAsync()));
        }
    }
}
