using System;
using System.Drawing;
using System.Windows.Forms;
using CameraSimulator;

namespace Simulator
{
    internal sealed class CameraSettingsDialog : Form
    {
        readonly TextBox name = new TextBox(), encoder = new TextBox(), source = new TextBox();
        readonly NumericUpDown port = Number(1024, 65535), width = Number(0, 7680), height = Number(0, 4320), fps = Number(0, 120), bitrate = Number(100, 100000);
        readonly ComboBox mode = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private static CameraSettingsDialog _instance;
        private CameraConfig _draft;
        public CameraConfig Result
        {
            get
            {
                return _draft;
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static NumericUpDown Number(int min, int max)
        {
            return new NumericUpDown
            {
                Minimum = min, Maximum = max, Width = 150
            };
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private CameraSettingsDialog()
        {
            Text = "Camera settings";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 405);
            MinimizeBox = MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Font = new Font("Segoe UI", 10);
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 11, Padding = new Padding(12)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i<9; i++)
                grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 37));
            Add(grid, 0, "Name", name);
            Add(grid, 1, "Port", port);
            Add(grid, 2, "Mode", mode);
            Add(grid, 3, "Width (px)", width);
            Add(grid, 4, "Height (px)", height);
            Add(grid, 5, "FPS", fps);
            Add(grid, 6, "Bitrate (kbps)", bitrate);
            Add(grid, 7, "Encoder", encoder);
            Add(grid, 8, "Source", source);
            var hint = new Label
            {
                Dock = DockStyle.Fill, Text = "0 × 0 / 0 FPS = source (video) or default (folder). Encoder: auto, h264_nvenc, h264_qsv, libx264, …", ForeColor = Color.DimGray
            };
            grid.Controls.Add(hint, 0, 9);
            grid.SetColumnSpan(hint, 2);
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft
            };
            var cancel = new Button
            {
                Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true
            };
            var ok = new Button
            {
                Text = "OK", AutoSize = true
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);
            grid.Controls.Add(buttons, 0, 10);
            grid.SetColumnSpan(buttons, 2);
            Controls.Add(grid);
            AcceptButton = ok;
            CancelButton = cancel;
            ok.Click += btn_ok_Click;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public static CameraSettingsDialog GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
                _instance = new CameraSettingsDialog();
            return _instance;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        public void LoadConfig(CameraConfig config)
        {
            _draft = config.Copy();
            DialogResult = DialogResult.None;
            name.Text = config.Name;
            source.Text = config.Path;
            source.ReadOnly = true;
            port.Value = config.Port;
            width.Value = config.Width;
            height.Value = config.Height;
            fps.Value = config.Fps;
            bitrate.Value = config.BitrateKbps;
            encoder.Text = config.Encoder;
            mode.Items.Clear();
            mode.Items.Add(StreamMode.Auto);
            if (config.Source == SourceKind.Video)
                mode.Items.Add(StreamMode.Direct);
            mode.Items.Add(StreamMode.Transcode);
            mode.SelectedItem = config.Mode;
            if (mode.SelectedIndex<0)
                mode.SelectedIndex = 0;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private void btn_ok_Click(object sender, EventArgs e)
        {
            try
            {
                _draft.Name = name.Text.Trim();
                _draft.Port = (int)port.Value;
                _draft.Width = (int)width.Value;
                _draft.Height = (int)height.Value;
                _draft.Fps = (int)fps.Value;
                _draft.BitrateKbps = (int)bitrate.Value;
                _draft.Encoder = encoder.Text.Trim();
                _draft.Mode = (StreamMode)mode.SelectedItem;
                _draft.Validate(false);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////

        private static void Add(TableLayoutPanel g, int row, string text, Control c)
        {
            g.Controls.Add(new Label
            {
                Text = text, Anchor = AnchorStyles.Left, AutoSize = true
            }, 0, row);
            c.Dock = DockStyle.Fill;
            g.Controls.Add(c, 1, row);
        }
    }
}
