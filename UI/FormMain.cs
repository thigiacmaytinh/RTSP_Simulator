using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using CameraSimulator;
using TGMTcs;

namespace Simulator
{
    public partial class FormMain : Form
    {
        static FormMain m_instance;
        SimulatorSettings _settings = new SimulatorSettings();
        readonly Timer _refreshTimer = new Timer
        {
            Interval = 150
        };
        //TextBox _host;
        bool _closing, _allowClose, _stoppingAll;

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public FormMain()
        {
            InitializeComponent();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static FormMain GetInstance()
        {
            if (m_instance == null || m_instance.IsDisposed)
                m_instance = new FormMain();
            return m_instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void FormMain_Load(object sender, EventArgs e)
        {
            try
            {
                _settings = SimulatorSettings.Load(SimulatorSettings.SettingsPath);
            }
            catch (Exception ex)
            {
                PrintError("Settings: "+ex.Message, 5000);
            }
            MinimumSize = new Size(850, 590);
            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 39, WrapContents = false, AutoScroll = true, Padding = new Padding(5, 3, 0, 0), BackColor = Color.FromArgb(232, 240, 250)
            };
            //_host = new TextBox
            //{
            //    Width = 145, Text = _settings.AdvertisedHost
            //};

            Program.IP = _settings.AdvertisedHost;
            lbl_IP.Text = "IP: " + _settings.AdvertisedHost + "  |";
            top.Controls.Add(new Label
            {
                Text = "RTSP host", AutoSize = true, Margin = new Padding(4, 7, 4, 0)
            });
            //top.Controls.Add(_host);
            //AddButton(top, "LAN IP", btn_lanIp_Click);
            //AddButton(top, "Start all", btn_startAll_Click);
            //AddButton(top, "Stop all", btn_stopAll_Click);
            //AddButton(top, "Save", btn_save_Click);
            ////Controls.Add(top);
            //Controls.SetChildIndex(top, Controls.Count-1);
            CameraCollectionMgr.GetInstance().Initialize(_settings.Cameras);
            FormFolder.GetInstance().Bind();
            FormVideo.GetInstance().Bind();
            tabPage1.Controls.Add(FormFolder.GetInstance());
            tabPage2.Controls.Add(FormVideo.GetInstance());
            FormFolder.GetInstance().Show();
            FormVideo.GetInstance().Show();
            gradientTab1.SelectedIndexChanged += gradientTab1_SelectedIndexChanged;
            _refreshTimer.Tick += refreshTimer_Tick;
            _refreshTimer.Start();


            RefreshTabs();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(_allowClose)
                return;
            e.Cancel = true;
            if(_closing)
                return;
            _closing = true;
            _refreshTimer.Stop();
            Enabled = false;
            try
            {
                await CameraCollectionMgr.GetInstance().StopAllAsync();
            }
            catch(Exception ex)
            {
                PrintError(ex.Message, 5000);
                _closing = false;
                Enabled = true;
                _refreshTimer.Start();
                return;
            }
            Save();
            FormFolder.GetInstance().Release();
            FormVideo.GetInstance().Release();
            CameraCollectionMgr.GetInstance().Release();
            _refreshTimer.Dispose();
            _allowClose = true;
            Close();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void AddButton(FlowLayoutPanel panel, string text, EventHandler handler)
        {
            Button btn = new Button
            {
                Text = text, AutoSize = true, Height = 28
            };
            btn.Click += handler;
            panel.Controls.Add(btn);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_lanIp_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    IPAddress ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a));
            //    if (ip != null)
            //        txt_ip.Text = ip.ToString();
            //}
            //catch (Exception ex)
            //{
            //    PrintError(ex.Message);
            //}

            lbl_IP.Text = "IP: " + TGMTnetwork.GetLocalIPAddress() + "  |";
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_startAll_Click(object sender, EventArgs e)
        {
            if (_stoppingAll || _closing)
                return;
            FormFolder.GetInstance().StartAll();
            FormVideo.GetInstance().StartAll();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private async void btn_stopAll_Click(object sender, EventArgs e)
        {
            if (_stoppingAll || _closing)
                return;
            _stoppingAll = true;
            Enabled = false;
            try
            {
                await CameraCollectionMgr.GetInstance().StopAllAsync();
            }
            catch (Exception ex)
            {
                PrintError(ex.Message, 5000);
            }
            finally
            {
                _stoppingAll = false;
                if (!_closing && !IsDisposed)
                    Enabled = true;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_save_Click(object sender, EventArgs e)
        {
            Save();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void gradientTab1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshTabs();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshTabs();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void RefreshTabs()
        {
            if (_closing)
                return;
            FormFolder.GetInstance().Tick(gradientTab1.SelectedTab == tabPage1);
            FormVideo.GetInstance().Tick(gradientTab1.SelectedTab == tabPage2);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void Save()
        {
            try
            {
                new SimulatorSettings
                {
                    AdvertisedHost = Program.IP, Cameras = CameraCollectionMgr.GetInstance().GetConfigs().ToList()
                }.Save(SimulatorSettings.SettingsPath);

                PrintSuccess("Settings saved");
            }
            catch (Exception ex)
            {
                PrintError(ex.Message, 5000);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void SetStatusMessage(Color color, string message, int timeout = 2000)
        {
            if (IsDisposed || Disposing)
                return;
            if (InvokeRequired)
            {
                if (IsHandleCreated)
                    BeginInvoke(new Action(() => SetStatusMessage(color, message, timeout)));
                return;
            }
            timerClear.Stop();
            lblMessage.ForeColor = color;
            lblMessage.Text = string.IsNullOrEmpty(message)?"" :DateTime.Now.ToString("(HH:mm:ss) ")+message;
            if (!string.IsNullOrEmpty(message) && timeout>0)
            {
                timerClear.Interval = timeout;
                timerClear.Start();
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PrintError(string message, int timeout = 2000)
        {
            SetStatusMessage(Color.Red, message, timeout);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PrintSuccess(string message, int timeout = 2000)
        {
            SetStatusMessage(Color.Green, message, timeout);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void PrintMessage(string message, int timeout = 2000)
        {
            SetStatusMessage(Color.Black, message, timeout);
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void timerClear_Tick(object sender, EventArgs e)
        {
            timerClear.Stop();
            lblMessage.Text = "";
        }
    }
}
