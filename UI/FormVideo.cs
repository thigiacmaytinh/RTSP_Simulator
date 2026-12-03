using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CameraSimulator;
using TGMTcs;

namespace Simulator
{
    public partial class FormVideo : Form
    {
        static FormVideo m_instance;
        CameraTabController _cameraTab;
        bool _binding, _released;
        string _lastRows = "";

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormVideo()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopLevel = false;
            this.Dock = DockStyle.Fill;            
            this.DoubleBuffered = true;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static FormVideo GetInstance()
        {
            if (m_instance == null || m_instance.IsDisposed)
                m_instance = new FormVideo();
            return m_instance;
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormVideo_Load(object sender, EventArgs e)
        {
            txt_inputVideo.Text = TGMTini.GetInstance().ReadString("txt_inputVideo", "");

            LayoutHeader();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal string GetSourcePath()
        {
            return txt_inputVideo.Text;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void Bind()
        {
            _cameraTab = new CameraTabController(SourceKind.Video);
            _cameraTab.Initialize();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void BindSelection(CameraConfig c, bool running)
        {
            _binding = true;
            txt_inputVideo.Text = c?.Path ?? "";
            txt_inputVideo.Enabled = !running;
            _binding = false;
            btn_start.Text = running?"Stop" :"Start";
            ShowPreview(null);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void ShowPreview(Bitmap bmp)
        {
            if (_released)
            {
                bmp?.Dispose();
                return;
            }
            var old = pictureBox1.Image;
            pictureBox1.Image = bmp;
            old?.Dispose();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void RefreshCamera(RtspSimulatorMgr manager)
        {
            if (_cameraTab == null || _released)
                return;
            bool running = _cameraTab.Running;
            txt_inputVideo.Enabled = !running;
            btn_start.Text = running?"Stop" :"Start";
            circle1.Visible = running;
            lbl_count.Text = manager?.Status ?? "Ready";
            var rows = _cameraTab.Rows().ToArray();
            string key = string.Join("\n", rows.Select(r => string.Join("|", r)));
            if (key == _lastRows)
                return;
            _lastRows = key;
            
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormExtract_SizeChanged(object sender, EventArgs e)
        {
            LayoutHeader();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void LayoutHeader()
        {
            //if (panel1 == null || btn_start == null || circle1 == null || txt_inputVideo == null)
            //    return;
            //circle1.Left = Math.Max(0, panel1.ClientSize.Width-circle1.Width-8);
            //btn_start.Left = Math.Max(0, circle1.Left-btn_start.Width-7);
            //txt_inputVideo.Width = Math.Max(80, btn_start.Left-txt_inputVideo.Left-6);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormExtract_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void OnFormSelected(bool selected)
        {
            Tick(selected);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void btn_start_Click(object sender, EventArgs e)
        {
            if (_cameraTab == null)
                return;
            try
            {
                if (_cameraTab.Running)
                    await _cameraTab.StopSelectedAsync();
                else _cameraTab.Start();
            }
            catch (Exception ex)
            {
                FormMain.GetInstance().PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_inputVideo_TextChanged(object sender, EventArgs e)
        {
            if (!_binding && _cameraTab != null && !_cameraTab.Running)
            {
                _cameraTab.PathChanged(txt_inputVideo.Text);
                ShowPreview(null);
            }

            TGMTini.GetInstance().SaveValue("txt_inputVideo", txt_inputVideo.Text);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_startFrame_TextChanged(object sender, EventArgs e)
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_frameStep_TextChanged(object sender, EventArgs e)
        {
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void txt_minArea_TextChanged(object sender, EventArgs e)
        {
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
            _cameraTab?.Dispose();
            var old = pictureBox1.Image;
            pictureBox1.Image = null;
            old?.Dispose();
        }
    }
}
