using CameraSimulator;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGMTcs;

namespace Simulator
{
    public partial class FormFolder : Form
    {
        static FormFolder _instance;
        CameraTabController _cameraTab;
        readonly Timer _pathTimer = new Timer
        {
            Interval = 350
        };
        readonly ImageList _thumbs = new ImageList
        {
            ImageSize = new Size(60, 40), ColorDepth = ColorDepth.Depth32Bit
        };
        readonly List<Bitmap> _thumbnailBitmaps = new List<Bitmap>();
        readonly Label _pageLabel = new Label
        {
            AutoSize = true, Margin = new Padding(5, 7, 5, 0)
        };
        string[] _filePaths = new string[0];
        int _imageIdx = -1, _page, _loadGeneration, _thumbGeneration;
        const int PageSize = 80;
        bool _binding, _selecting, _released, _managerLoaded, _wasRunning;
        RtspSimulatorMgr _lastManager;

        double m_scaleX = 0;
        double m_scaleY = 0;
        double m_aspect = 0;

        Bitmap m_bmp;

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormFolder()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;
            this.FormBorderStyle = FormBorderStyle.None;


            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;


            listView1.SmallImageList = _thumbs;
            
            btn_next.DialogResult = btn_previous.DialogResult = DialogResult.None;
            var paging = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, Height = 33, WrapContents = false, Padding = new Padding(3, 0, 0, 0)
            };
            var prev = new Button
            {
                Text = "‹ Page", AutoSize = true
            };
            var next = new Button
            {
                Text = "Page ›", AutoSize = true
            };
            prev.Click += btn_previousPage_Click;
            next.Click += btn_nextPage_Click;
            paging.Controls.Add(prev);
            paging.Controls.Add(_pageLabel);
            paging.Controls.Add(next);
            Controls.Add(paging);
            Controls.SetChildIndex(paging, Controls.Count-1);
            _pathTimer.Tick += pathTimer_Tick;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Up)
            {
                PreviousImage();
            }
            else if(e.KeyCode == Keys.Down)
            {
                NextImage();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_previousPage_Click(object sender, EventArgs e)
        {
            ShowPage(_page - 1);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_nextPage_Click(object sender, EventArgs e)
        {
            ShowPage(_page + 1);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static FormFolder GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
                _instance = new FormFolder();
            return _instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal string GetSourcePath()
        {
            return txt_inputFolder.Text;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void Bind()
        {
            _cameraTab = new CameraTabController(SourceKind.ImageFolder);
            _cameraTab.Initialize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void BindSelection(CameraConfig config, bool running)
        {
            _binding = true;
            txt_inputFolder.Text = config?.Path ?? "";
            txt_inputFolder.Enabled = !running;
            _binding = false;
            _wasRunning = running;
            // Selection changes invalidate pending file/thumbnail reads.
            _loadGeneration++;
            _pathTimer.Stop();
            _managerLoaded = false;
            _lastManager = null;
            _imageIdx = config?.ImageIndex ?? 0;
            ReplaceFiles(new string[0], _imageIdx);
            if (!running)
                _pathTimer.Start();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_Load(object sender, EventArgs e)
        {
            if (_cameraTab != null && !_cameraTab.Running)
                _pathTimer.Start();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_SizeChanged(object sender, EventArgs e)
        {
            AdjustSize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormFolder_EnabledChanged(object sender, EventArgs e)
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void OnFormSelected(bool selected)
        {
            Tick(selected);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputFolder_TextChanged(object sender, EventArgs e)
        {
            if (_binding || _cameraTab == null || _cameraTab.Running || _released)
                return;
            _cameraTab.PathChanged(txt_inputFolder.Text);
            _loadGeneration++;
            _imageIdx = 0;
            _cameraTab.SelectImage(0);
            ReplaceFiles(new string[0], 0);
            _pathTimer.Stop();
            _pathTimer.Start();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void pathTimer_Tick(object sender, EventArgs e)
        {
            _pathTimer.Stop();
            await LoadFolderAsync();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async Task LoadFolderAsync()
        {
            if (_released || _cameraTab == null || _cameraTab.Running)
                return;
            int generation =++_loadGeneration;
            string path = (txt_inputFolder.Text ?? "").Trim().Trim('"');
            int desired = _cameraTab.Config?.ImageIndex ?? 0;
            if (!Directory.Exists(path))
            {
                ReplaceFiles(new string[0], 0);
                return;
            }
            try
            {
                var result = await Task.Run(() => Util.List(path));
                if (_released || generation != _loadGeneration || _cameraTab.Running)
                    return;
                ReplaceFiles(result, desired);
                FormMain.GetInstance().PrintMessage("Loaded "+result.Length+" images");
            }
            catch (Exception ex)
            {
                if (!_released && generation == _loadGeneration)
                    FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }
        // Legacy Designer event hookups; async loader above replaces the BackgroundWorker.

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerLoadFile_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void workerLoadFile_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ReplaceFiles(string[] paths, int desired)
        {
            _filePaths = paths;
            _imageIdx = _filePaths.Length == 0?-1 :Math.Max(0, Math.Min(_filePaths.Length-1, desired));
            ShowPage(_imageIdx<0?0 :_imageIdx/PageSize);
            if (_imageIdx<0)
                ShowPreview(null);
            else if (_cameraTab == null || !_cameraTab.Running)
                ShowCurrentFile();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ClearThumbnails()
        {
            _thumbs.Images.Clear();
            foreach (var b in _thumbnailBitmaps)
                b.Dispose();
            _thumbnailBitmaps.Clear();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ShowPage(int requested)
        {
            if (_released)
                return;
            _page = Math.Max(0, Math.Min(requested, Math.Max(0,(_filePaths.Length-1)/PageSize)));
            int from = _page*PageSize, count = Math.Min(PageSize, Math.Max(0, _filePaths.Length-from));
            _selecting = true;
            listView1.BeginUpdate();
            try
            {
                listView1.Items.Clear();
                ClearThumbnails();
                for (int i = 0; i<count; i++)
                {
                    int global = from+i;
                    var item = new ListViewItem((global+1).ToString())
                    {
                        Tag = global
                    };
                    item.SubItems.Add(Path.GetFileName(_filePaths[global]));
                    listView1.Items.Add(item);
                    if (global == _imageIdx)
                        item.Selected = true;
                }
            }
            finally
            {
                listView1.EndUpdate();
                _selecting = false;
            }
            _pageLabel.Text = (_page+1)+" / "+Math.Max(1,(_filePaths.Length+PageSize-1)/PageSize)+" pages · "+_filePaths.Length+" images";
            btn_next.Enabled = btn_previous.Enabled = _filePaths.Length>0;
            LoadThumbnailsAsync(_filePaths.Skip(from).Take(count).ToArray(),++_thumbGeneration);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void LoadThumbnailsAsync(string[] paths, int generation)
        {
            // Decode batches off the UI thread; stale generations are disposed on completion.
            for (int start = 0; start<paths.Length; start += 8)
            {
                if (_released || generation != _thumbGeneration)
                    return;
                int offset = start;
                var batch = paths.Skip(offset).Take(8).ToArray();
                Bitmap[] results = await Task.Run(() => batch.Select(Util.Create).ToArray());
                if (_released || generation != _thumbGeneration)
                {
                    foreach (var b in results)
                        b?.Dispose();
                    return;
                }
                for (int i = 0; i<results.Length; i++)
                {
                    var b = results[i];
                    if (b == null)
                        continue;
                    _thumbnailBitmaps.Add(b);
                    _thumbs.Images.Add(b);
                    listView1.Items[offset+i].ImageIndex = _thumbs.Images.Count-1;
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ShowCurrentFile()
        {
            if (_imageIdx<0 || _imageIdx >= _filePaths.Length)
                return;
            try
            {
                m_bmp = TGMTimage.LoadBitmapWithoutLock(_filePaths[_imageIdx]);
                ShowPreview(m_bmp);
            }
            catch (Exception ex)
            {
                ShowPreview(null);
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void ShowPreview(Bitmap b)
        {
            if (_released)
            {
                b?.Dispose();
                return;
            }
            var old = pictureBox1.Image;
            pictureBox1.Image = b;
            old?.Dispose();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void SetIndex(int desired, bool send)
        {
            if (_filePaths.Length == 0)
                return;
            desired = (desired%_filePaths.Length+_filePaths.Length)%_filePaths.Length;
            _imageIdx = desired;
            if (send)
                _cameraTab?.SelectImage(_imageIdx);
            if (_page != _imageIdx/PageSize)
                ShowPage(_imageIdx/PageSize);
            else
            {
                _selecting = true;
                try
                {
                    foreach (ListViewItem item in listView1.SelectedItems.Cast<ListViewItem>().ToArray())
                        item.Selected = false;
                    var target = listView1.Items[_imageIdx%PageSize];
                    target.Selected = true;
                    target.EnsureVisible();
                }
                finally
                {
                    _selecting = false;
                }
            }
            if (_cameraTab == null || !_cameraTab.Running)
                ShowCurrentFile();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_next_Click(object sender, EventArgs e)
        {
            NextImage();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_previous_Click(object sender, EventArgs e)
        {
            PreviousImage();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_selecting && listView1.SelectedItems.Count>0)
                SetIndex((int)listView1.SelectedItems[0].Tag, true);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void PreviousImage()
        {
            if(_imageIdx > 0)
                listView1.Items[_imageIdx % PageSize - 1].Selected = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void NextImage()
        {
            if(_imageIdx + 1 < _filePaths.Length)
                listView1.Items[_imageIdx % PageSize + 1].Selected = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void RefreshCamera(RtspSimulatorMgr manager)
        {
            if (_cameraTab == null || _released)
                return;
            bool running = _cameraTab.Running;
            txt_inputFolder.Enabled = !running;
            if (_wasRunning && !running)
            {
                _wasRunning = false;
                _pathTimer.Stop();
                _pathTimer.Start();
            }
            else _wasRunning = running;
            if (manager != _lastManager)
            {
                _lastManager = manager;
                _managerLoaded = false;
            }
            if (manager != null && manager.IsRunning)
            {
                if (!_managerLoaded)
                {
                    var paths = manager.Images;
                    if (paths.Length>0)
                    {
                        _managerLoaded = true;
                        ReplaceFiles(paths, manager.ImageIndex);
                    }
                }
                if (_managerLoaded && manager.ImageIndex != _imageIdx)
                    SetIndex(manager.ImageIndex, false);
            }
        }
        string CurrentPath
        {
            get
            {
                return _imageIdx >= 0 && _imageIdx<_filePaths.Length?_filePaths[_imageIdx] :"";
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DeleteImage();
                e.Handled = true;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_openFolder_Click(object sender, EventArgs e)
        {
            if (CurrentPath != "")
                System.Diagnostics.Process.Start("explorer.exe", "/select,\""+CurrentPath+"\"");
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImage_Click(object sender, EventArgs e)
        {
            if (CurrentPath != "")
            {
                var c = new StringCollection
                {
                    CurrentPath
                };
                Clipboard.SetFileDropList(c);
                FormMain.GetInstance().PrintSuccess("Image copied");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copyImgPath_Click(object sender, EventArgs e)
        {
            if (CurrentPath != "")
            {
                Clipboard.SetText(CurrentPath);
                FormMain.GetInstance().PrintSuccess("Path copied");
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_delete_Click(object sender, EventArgs e)
        {
            DeleteImage();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void DeleteImage()
        {
            if (_cameraTab == null || _cameraTab.Running)
            {
                FormMain.GetInstance().PrintError("Stop the camera before deleting source files.");
                return;
            }
            string p = CurrentPath;
            if (p == "" || MessageBox.Show("Delete permanently?\n"+p, "Delete image", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                if (CameraCollectionMgr.GetInstance().IsImageInUse(p))
                {
                    FormMain.GetInstance().PrintError("Stop other cameras using this folder before deleting images.");
                    return;
                }
                File.Delete(p);
                var remaining = _filePaths.Where(f => f != p).ToArray();
                ReplaceFiles(remaining, _imageIdx);
                _cameraTab.SelectImage(Math.Max(0, _imageIdx));
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void Tick(bool active)
        {
            _cameraTab?.Tick(active);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void StartAll()
        {
            _cameraTab?.StartAll();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void Release()
        {
            if (_released)
                return;
            _released = true;
            _pathTimer.Stop();
            _pathTimer.Dispose();
            _cameraTab?.Dispose();
            var old = pictureBox1.Image;
            pictureBox1.Image = null;
            old?.Dispose();
            listView1.SmallImageList = null;
            ClearThumbnails();
            _thumbs.Dispose();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        void AdjustSize()
        {
            if(m_bmp == null)
                return;

            m_aspect = (double)m_bmp.Width / (double)m_bmp.Height;
            double panelAspect = (double)panelPicture.Width / (double)panelPicture.Height;
            if(m_aspect > panelAspect)
            {
                pictureBox1.Width = panelPicture.Width;
                pictureBox1.Height = (int)(pictureBox1.Width / m_aspect);
            }
            else if(m_aspect < panelAspect)
            {
                pictureBox1.Height = panelPicture.Height;
                pictureBox1.Width = (int)(pictureBox1.Height * m_aspect);
            }
            m_scaleX = (double)m_bmp.Width / pictureBox1.Width;
            m_scaleY = (double)m_bmp.Height / pictureBox1.Height;

            pictureBox1.Refresh();
        }
    }
}
