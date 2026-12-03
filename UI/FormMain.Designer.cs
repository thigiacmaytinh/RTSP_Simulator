namespace Simulator
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gradientTab1 = new TGMTcontrols.GradientTab();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.timerClear = new System.Windows.Forms.Timer(this.components);
            this.statusStrip2 = new System.Windows.Forms.StatusStrip();
            this.progressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.lblMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_IP = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_VRAM = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_CPU = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_RAM = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbl_diskUsage = new System.Windows.Forms.ToolStripStatusLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.gradientTab1.SuspendLayout();
            this.statusStrip2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gradientTab1
            // 
            this.gradientTab1.Controls.Add(this.tabPage1);
            this.gradientTab1.Controls.Add(this.tabPage2);
            this.gradientTab1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gradientTab1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.gradientTab1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.gradientTab1.ImageLocation = new System.Drawing.Point(0, 0);
            this.gradientTab1.ImageSize = new System.Drawing.Size(0, 0);
            this.gradientTab1.ItemSize = new System.Drawing.Size(120, 30);
            this.gradientTab1.Location = new System.Drawing.Point(0, 57);
            this.gradientTab1.Name = "gradientTab1";
            this.gradientTab1.SelectedIndex = 0;
            this.gradientTab1.Size = new System.Drawing.Size(933, 501);
            this.gradientTab1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.gradientTab1.TabIndex = 9;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 34);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(925, 463);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Folder";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(925, 463);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Video";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // timerClear
            // 
            this.timerClear.Interval = 2000;
            this.timerClear.Tick += new System.EventHandler(this.timerClear_Tick);
            // 
            // statusStrip2
            // 
            this.statusStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.statusStrip2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.statusStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.progressBar1,
            this.lblMessage,
            this.lbl_IP,
            this.lbl_VRAM,
            this.lbl_CPU,
            this.lbl_RAM,
            this.lbl_diskUsage});
            this.statusStrip2.Location = new System.Drawing.Point(0, 558);
            this.statusStrip2.Name = "statusStrip2";
            this.statusStrip2.Size = new System.Drawing.Size(933, 30);
            this.statusStrip2.SizingGrip = false;
            this.statusStrip2.TabIndex = 33;
            this.statusStrip2.Text = "statusStrip2";
            // 
            // progressBar1
            // 
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(100, 24);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(290, 25);
            this.lblMessage.Spring = true;
            this.lblMessage.Text = "Status";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_IP
            // 
            this.lbl_IP.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lbl_IP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_IP.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.lbl_IP.Name = "lbl_IP";
            this.lbl_IP.Size = new System.Drawing.Size(124, 25);
            this.lbl_IP.Text = "IP: 127.0.0.1  |";
            // 
            // lbl_VRAM
            // 
            this.lbl_VRAM.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lbl_VRAM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_VRAM.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.lbl_VRAM.Name = "lbl_VRAM";
            this.lbl_VRAM.Size = new System.Drawing.Size(114, 25);
            this.lbl_VRAM.Text = "VRAM: 0%  |";
            // 
            // lbl_CPU
            // 
            this.lbl_CPU.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lbl_CPU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_CPU.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.lbl_CPU.Name = "lbl_CPU";
            this.lbl_CPU.Size = new System.Drawing.Size(98, 25);
            this.lbl_CPU.Text = "CPU: 0%  |";
            // 
            // lbl_RAM
            // 
            this.lbl_RAM.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lbl_RAM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_RAM.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.lbl_RAM.Name = "lbl_RAM";
            this.lbl_RAM.Size = new System.Drawing.Size(86, 25);
            this.lbl_RAM.Text = "RAM: 0  |";
            // 
            // lbl_diskUsage
            // 
            this.lbl_diskUsage.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lbl_diskUsage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_diskUsage.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.lbl_diskUsage.Name = "lbl_diskUsage";
            this.lbl_diskUsage.Size = new System.Drawing.Size(104, 25);
            this.lbl_diskUsage.Text = "DATA: 0MB";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(933, 57);
            this.panel1.TabIndex = 34;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(13, 8);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(423, 37);
            this.label3.TabIndex = 9;
            this.label3.Text = "RTSP Simulator - giả lập camera IP";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 588);
            this.Controls.Add(this.gradientTab1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip2);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormMain";
            this.Text = "RTSP Simulator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.gradientTab1.ResumeLayout(false);
            this.statusStrip2.ResumeLayout(false);
            this.statusStrip2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private TGMTcontrols.GradientTab gradientTab1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Timer timerClear;
        private System.Windows.Forms.StatusStrip statusStrip2;
        private System.Windows.Forms.ToolStripProgressBar progressBar1;
        private System.Windows.Forms.ToolStripStatusLabel lblMessage;
        private System.Windows.Forms.ToolStripStatusLabel lbl_IP;
        private System.Windows.Forms.ToolStripStatusLabel lbl_VRAM;
        private System.Windows.Forms.ToolStripStatusLabel lbl_CPU;
        private System.Windows.Forms.ToolStripStatusLabel lbl_RAM;
        private System.Windows.Forms.ToolStripStatusLabel lbl_diskUsage;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
    }
}

