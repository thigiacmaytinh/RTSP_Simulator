using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CameraSimulator;
using TGMTcontrols;

namespace Simulator
{
    // All methods called on UI thread. Streaming runs in per-camera Manager workers.
    internal sealed class CameraTabController : IDisposable
    {
        readonly SourceKind _kind;
        readonly ComboBox _selector = new ComboBox
        {
            Width = 250, DropDownStyle = ComboBoxStyle.DropDownList
        };
        readonly TextBox _url = new TextBox
        {
            Width = 260, ReadOnly = true
        };
        readonly Label _status = new Label
        {
            AutoSize = true, Margin = new Padding(5, 7, 5, 0)
        };
        readonly DefaultButton _add, _remove, _settings, _start, _stop, _noSignal, _disconnect, _restore, _copy;
        readonly CheckBox _autoNext = new CheckBox
        {
            Text = "Auto next", AutoSize = true, Margin = new Padding(5, 7, 3, 0)
        };
        readonly System.Windows.Forms.NumericUpDown _interval = new System.Windows.Forms.NumericUpDown
        {
            Minimum = 100, Maximum = 86400000, Increment = 100, Width = 85, Value = 3000
        };
        bool _updating, _disposed;
        CameraSession[] Entries
        {
            get
            {
                return CameraCollectionMgr.GetInstance().GetCameras(_kind);
            }
        }
        CameraSession Selected
        {
            get
            {
                return _selector.SelectedItem as CameraSession;
            }
        }
        public RtspSimulatorMgr Manager
        {
            get
            {
                return Selected?.Manager;
            }
        }
        public bool Running
        {
            get
            {
                return Selected?.Running == true;
            }
        }
        public CameraConfig Config
        {
            get
            {
                return Selected?.Config;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public CameraTabController(SourceKind kind)
        {
            _kind = kind;
            Form owner = kind == SourceKind.ImageFolder ?(Form)FormFolder.GetInstance() : FormVideo.GetInstance();
            var bar = new Panel
            {
                Dock = DockStyle.Top, Height = kind == SourceKind.ImageFolder?113 :86, BackColor = Color.FromArgb(232, 240, 250)
            };
            var row1 = Row();
            var row2 = Row();
            var row3 = Row();
            bar.Controls.Add(row3);
            bar.Controls.Add(row2);
            bar.Controls.Add(row1);
            row1.Controls.Add(_selector);
            //_add = CreateButton(row1, "+ Camera", btn_add_Click);
            //_remove = CreateButton(row1, "Remove", btn_remove_Click);
            _settings = CreateButton(row1, "Settings", btn_settings_Click);
            _start = CreateButton(row1, "Start", btn_start_Click);
            _stop = CreateButton(row1, "Stop", btn_stop_Click);
            row2.Controls.Add(_url);
            _copy = CreateButton(row2, "Copy URL", btn_copy_Click);
            //_noSignal = CreateButton(row2, "No signal", btn_noSignal_Click);
            //_disconnect = CreateButton(row2, "Disconnect", btn_disconnect_Click);
            //_restore = CreateButton(row2, "Restore", btn_restore_Click);
            if (_kind == SourceKind.ImageFolder)
            {
                row3.Controls.Add(_autoNext);
                row3.Controls.Add(_interval);
                row3.Controls.Add(new Label
                {
                    Text = "ms", AutoSize = true, Margin = new Padding(2, 7, 7, 0)
                });
                row3.Controls.Add(_status);
            }
            else
            {
                _start.Visible = false;
                _stop.Visible = false;
                row3.Visible = false;
            }
            owner.Controls.Add(bar);
            owner.Controls.SetChildIndex(bar, owner.Controls.Count-1);
            _selector.SelectedIndexChanged += selector_SelectedIndexChanged;
            _autoNext.CheckedChanged += autoNext_CheckedChanged;
            _interval.ValueChanged += interval_ValueChanged;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Initialize()
        {
            Reload(Entries[0]);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private string GetSourcePath()
        {
            return _kind == SourceKind.ImageFolder ? FormFolder.GetInstance().GetSourcePath() : FormVideo.GetInstance().GetSourcePath();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void BindSelection(CameraConfig config, bool running)
        {
            if (_kind == SourceKind.ImageFolder)
                FormFolder.GetInstance().BindSelection(config, running);
            else FormVideo.GetInstance().BindSelection(config, running);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void ShowPreview(Bitmap bmp)
        {
            if (_kind == SourceKind.ImageFolder)
                FormFolder.GetInstance().ShowPreview(bmp);
            else FormVideo.GetInstance().ShowPreview(bmp);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void RefreshCamera(RtspSimulatorMgr manager)
        {
            if (_kind == SourceKind.ImageFolder)
                FormFolder.GetInstance().RefreshCamera(manager);
            else FormVideo.GetInstance().RefreshCamera(manager);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static FlowLayoutPanel Row()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 36, WrapContents = false, AutoScroll = true, Padding = new Padding(4, 2, 0, 0)
            };
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private DefaultButton CreateButton(FlowLayoutPanel row, string text, EventHandler handler)
        {
            DefaultButton btn = new DefaultButton
            {
                Text = text, AutoSize = true, Height = 32, Margin = new Padding(2, 0, 2, 0),
                Radius= 6
            };
            btn.Click += handler;
            row.Controls.Add(btn);
            return btn;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_add_Click(object sender, EventArgs e)
        {
            try
            {
                Add();
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void btn_remove_Click(object sender, EventArgs e)
        {
            await RemoveAsync();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_settings_Click(object sender, EventArgs e)
        {
            try
            {
                Edit();
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_start_Click(object sender, EventArgs e)
        {
            try
            {
                Start();
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void btn_stop_Click(object sender, EventArgs e)
        {
            await StopSelectedAsync();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_copy_Click(object sender, EventArgs e)
        {
            try
            {
                if (_url.Text.Length > 0)
                    Clipboard.SetText(_url.Text);
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_noSignal_Click(object sender, EventArgs e)
        {
            Manager?.SetFault(CameraFault.NoSignal);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_disconnect_Click(object sender, EventArgs e)
        {
            Manager?.SetFault(CameraFault.Disconnected);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_restore_Click(object sender, EventArgs e)
        {
            Manager?.SetFault(CameraFault.Normal);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void selector_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void autoNext_CheckedChanged(object sender, EventArgs e)
        {
            AutoChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void interval_ValueChanged(object sender, EventArgs e)
        {
            AutoChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void Reload(CameraSession chosen)
        {
            _updating = true;
            _selector.Items.Clear();
            _selector.Items.AddRange(Entries.Cast<object>().ToArray());
            _selector.SelectedItem = chosen;
            _updating = false;
            SelectChanged();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void SelectChanged()
        {
            if (_updating || _disposed)
                return;
            foreach (var x in Entries)
                if (x.Manager != null)
                    x.Manager.PreviewEnabled = false;
            var e = Selected;
            _updating = true;
            if (e != null)
            {
                _autoNext.Checked = e.Config.AutoNext;
                _interval.Value = Math.Max(_interval.Minimum, Math.Min(_interval.Maximum, e.Config.IntervalMs));
            }
            _updating = false;
            ShowPreview(null);
            BindSelection(e?.Config, Running);
            UpdateControls();
            RefreshCamera(e?.Manager);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PathChanged(string newPath)
        {
            var e = Selected;
            if (!_updating && e != null && !Running)
                e.Config.Path = (newPath ?? "").Trim().Trim('"');
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void AutoChanged()
        {
            var e = Selected;
            if (_updating || e == null)
                return;
            e.Config.AutoNext = _autoNext.Checked;
            e.Config.IntervalMs = (int)_interval.Value;
            e.Manager?.SetAutoNext(e.Config.AutoNext, e.Config.IntervalMs);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void Add()
        {
            Reload(CameraCollectionMgr.GetInstance().Add(_kind));
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async Task RemoveAsync()
        {
            var e = Selected;
            if (e == null || e.Busy || e.Removing)
                return;
            if (MessageBox.Show("Remove "+e.Config.Name+"?", "RTSP Simulator", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                e.Removing = true;
                UpdateControls();
                await CameraCollectionMgr.GetInstance().RemoveAsync(e);
                if (_disposed)
                    return;
                if (Entries.Length == 0)
                    CameraCollectionMgr.GetInstance().Add(_kind);
                Reload(Entries[0]);
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
            finally
            {
                e.Removing = false;
                if (!_disposed)
                    UpdateControls();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void Edit()
        {
            var e = Selected;
            if (e == null || Running)
                return;
            PathChanged(GetSourcePath());
            var draft = e.Config.Copy();
            using (var dialog = CameraSettingsDialog.GetInstance())
            {
                dialog.LoadConfig(draft);
                if (dialog.ShowDialog(FormMain.GetInstance()) != DialogResult.OK)
                    return;
                draft = dialog.Result;
                draft.Validate(false);
                CameraCollectionMgr.GetInstance().ValidatePort(draft.Port, e);
                e.ApplyConfig(draft);
                Reload(e);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Start()
        {
            var e = Selected;
            if (e == null || Running)
                return;
            PathChanged(GetSourcePath());
            StartEntry(e);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void StartEntry(CameraSession e)
        {
            if (e.Running)
                return;
            CameraCollectionMgr.GetInstance().ValidatePort(e.Config.Port, e);
            e.Start();
            if (e == Selected)
            {
                BindSelection(e.Config, true);
                UpdateControls();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void StartAll()
        {
            foreach (var e in Entries.ToArray())
                try
            {
                StartEntry(e);
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(e.Config.Name+": "+ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async Task StopAsync(CameraSession e)
        {
            Task task = e.StopAsync();
            UpdateControls();
            try
            {
                await task;
            }
            finally
            {
                if (!_disposed)
                {
                    if (e == Selected)
                        BindSelection(e.Config, false);
                    UpdateControls();
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public async Task StopSelectedAsync()
        {
            CameraSession e = Selected;
            if (e != null)
                try
            {
                await StopAsync(e);
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public IEnumerable<string[]> Rows()
        {
            return Entries.Select(e => new[]
            {
                e.Config.Name, e.Manager?.Status ?? "Stopped", e.Config.Url(Program.IP)
            });
        }
        public int ActiveCount
        {
            get
            {
                return Entries.Count(e => e.Manager?.IsRunning == true);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void SelectImage(int idx)
        {
            if (Config != null)
                Config.ImageIndex = idx;
            if (Manager?.IsRunning == true)
                Manager.SelectImage(idx);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void UpdateControls()
        {
            var e = Selected;
            bool exists = e != null, running = Running;
            bool actual = e?.Manager?.IsRunning == true;
            _url.Text = exists?e.Config.Url(Program.IP) :"";
            _status.Text = e?.Manager?.Status ?? "Stopped";
            _settings.Enabled = exists && !running;
            //_remove.Enabled = exists && e?.Busy != true && e?.Removing != true;
            _start.Enabled = exists && !running;
            _stop.Enabled = actual && e?.Busy != true;
            //_noSignal.Enabled = _disconnect.Enabled = _restore.Enabled = actual;
            _copy.Enabled = exists;
            _autoNext.Enabled = _interval.Enabled = exists;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Tick(bool active)
        {
            if (_disposed)
                return;
            var chosen = Selected;
            foreach (var e in Entries)
                if (e.Manager != null)
            {
                bool enable = active && e == chosen;
                if (e.Manager.PreviewEnabled != enable)
                    e.Manager.PreviewEnabled = enable;
            }
            UpdateControls();
            if (!active)
                return;
            var b = chosen?.Manager?.TakePreview();
            if (b != null)
                ShowPreview(b);
            RefreshCamera(chosen?.Manager);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void Dispose()
        {
            _disposed = true;
        }
    }
}
