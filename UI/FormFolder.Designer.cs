using TGMTcontrols;

namespace Simulator
{
    partial class FormFolder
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
            this.menu1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btn_copyImage = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_openFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_copyImgPath = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_delete = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_next = new TGMTcontrols.DefaultButton();
            this.txt_inputFolder = new TGMTcontrols.BrowseDir();
            this.btn_previous = new TGMTcontrols.DefaultButton();
            this.workerDetect = new System.ComponentModel.BackgroundWorker();
            this.workerLoadFile = new System.ComponentModel.BackgroundWorker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelPicture = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.menu1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelPicture.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu1
            // 
            this.menu1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menu1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btn_copyImage,
            this.btn_openFolder,
            this.btn_copyImgPath,
            this.btn_delete});
            this.menu1.Name = "_ctxtMnu";
            this.menu1.Size = new System.Drawing.Size(166, 92);
            // 
            // btn_copyImage
            // 
            this.btn_copyImage.Name = "btn_copyImage";
            this.btn_copyImage.Size = new System.Drawing.Size(165, 22);
            this.btn_copyImage.Text = "Copy image";
            this.btn_copyImage.Click += new System.EventHandler(this.btn_copyImage_Click);
            // 
            // btn_openFolder
            // 
            this.btn_openFolder.Name = "btn_openFolder";
            this.btn_openFolder.Size = new System.Drawing.Size(165, 22);
            this.btn_openFolder.Text = "Open folder";
            this.btn_openFolder.Click += new System.EventHandler(this.btn_openFolder_Click);
            // 
            // btn_copyImgPath
            // 
            this.btn_copyImgPath.Name = "btn_copyImgPath";
            this.btn_copyImgPath.Size = new System.Drawing.Size(165, 22);
            this.btn_copyImgPath.Text = "Copy image path";
            this.btn_copyImgPath.Click += new System.EventHandler(this.btn_copyImgPath_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(165, 22);
            this.btn_delete.Text = "Delete image";
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(24, 15);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 19);
            this.label3.TabIndex = 8;
            this.label3.Text = "Input folder";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel1.Controls.Add(this.btn_next);
            this.panel1.Controls.Add(this.txt_inputFolder);
            this.panel1.Controls.Add(this.btn_previous);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1034, 56);
            this.panel1.TabIndex = 41;
            // 
            // btn_next
            // 
            this.btn_next.Active1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(168)))), ((int)(((byte)(183)))));
            this.btn_next.Active2 = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(164)))), ((int)(((byte)(183)))));
            this.btn_next.BackColor = System.Drawing.Color.Transparent;
            this.btn_next.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn_next.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_next.ForeColor = System.Drawing.Color.White;
            this.btn_next.Icon = null;
            this.btn_next.ImageLocation = new System.Drawing.Point(0, 0);
            this.btn_next.ImageSize = new System.Drawing.Size(0, 0);
            this.btn_next.Inactive1 = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(188)))), ((int)(((byte)(210)))));
            this.btn_next.Inactive2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(167)))), ((int)(((byte)(188)))));
            this.btn_next.Location = new System.Drawing.Point(779, 7);
            this.btn_next.Name = "btn_next";
            this.btn_next.Radius = 6;
            this.btn_next.Size = new System.Drawing.Size(98, 33);
            this.btn_next.Stroke = 0;
            this.btn_next.StrokeColor = System.Drawing.Color.Gray;
            this.btn_next.TabIndex = 22;
            this.btn_next.Text = "Next";
            this.btn_next.Transparency = false;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click);
            // 
            // txt_inputFolder
            // 
            this.txt_inputFolder.BackColor = System.Drawing.Color.Transparent;
            this.txt_inputFolder.BackgroundColor = System.Drawing.Color.White;
            this.txt_inputFolder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_inputFolder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_inputFolder.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_inputFolder.Location = new System.Drawing.Point(115, 10);
            this.txt_inputFolder.Name = "txt_inputFolder";
            this.txt_inputFolder.Padding = new System.Windows.Forms.Padding(5);
            this.txt_inputFolder.Size = new System.Drawing.Size(554, 30);
            this.txt_inputFolder.TabIndex = 21;
            this.txt_inputFolder.TextChanged += new System.EventHandler(this.txt_inputFolder_TextChanged);
            // 
            // btn_previous
            // 
            this.btn_previous.Active1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(168)))), ((int)(((byte)(183)))));
            this.btn_previous.Active2 = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(164)))), ((int)(((byte)(183)))));
            this.btn_previous.BackColor = System.Drawing.Color.Transparent;
            this.btn_previous.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn_previous.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_previous.ForeColor = System.Drawing.Color.White;
            this.btn_previous.Icon = null;
            this.btn_previous.ImageLocation = new System.Drawing.Point(0, 0);
            this.btn_previous.ImageSize = new System.Drawing.Size(0, 0);
            this.btn_previous.Inactive1 = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(188)))), ((int)(((byte)(210)))));
            this.btn_previous.Inactive2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(167)))), ((int)(((byte)(188)))));
            this.btn_previous.Location = new System.Drawing.Point(675, 7);
            this.btn_previous.Name = "btn_previous";
            this.btn_previous.Radius = 6;
            this.btn_previous.Size = new System.Drawing.Size(98, 33);
            this.btn_previous.Stroke = 0;
            this.btn_previous.StrokeColor = System.Drawing.Color.Gray;
            this.btn_previous.TabIndex = 10;
            this.btn_previous.Text = "Previous";
            this.btn_previous.Transparency = false;
            this.btn_previous.Click += new System.EventHandler(this.btn_previous_Click);
            // 
            // workerDetect
            // 
            this.workerDetect.WorkerSupportsCancellation = true;
            // 
            // workerLoadFile
            // 
            this.workerLoadFile.WorkerSupportsCancellation = true;
            this.workerLoadFile.DoWork += new System.ComponentModel.DoWorkEventHandler(this.workerLoadFile_DoWork);
            this.workerLoadFile.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.workerLoadFile_RunWorkerCompleted);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(322, 280);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 43;
            this.pictureBox1.TabStop = false;
            // 
            // panelPicture
            // 
            this.panelPicture.Controls.Add(this.pictureBox1);
            this.panelPicture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPicture.Location = new System.Drawing.Point(373, 56);
            this.panelPicture.Name = "panelPicture";
            this.panelPicture.Size = new System.Drawing.Size(661, 494);
            this.panelPicture.TabIndex = 45;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listView1.ContextMenuStrip = this.menu1;
            this.listView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.listView1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 56);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(373, 494);
            this.listView1.TabIndex = 46;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listView1_KeyDown);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "#";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Image path";
            this.columnHeader2.Width = 300;
            // 
            // FormFolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 550);
            this.Controls.Add(this.panelPicture);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.panel1);
            this.Name = "FormFolder";
            this.Text = "FormFolder";
            this.Load += new System.EventHandler(this.FormFolder_Load);
            this.EnabledChanged += new System.EventHandler(this.FormFolder_EnabledChanged);
            this.SizeChanged += new System.EventHandler(this.FormFolder_SizeChanged);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormFolder_KeyDown);
            this.menu1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelPicture.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private DefaultButton btn_previous;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.ComponentModel.BackgroundWorker workerDetect;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.ComponentModel.BackgroundWorker workerLoadFile;
        private BrowseDir txt_inputFolder;
        private System.Windows.Forms.ContextMenuStrip menu1;
        private System.Windows.Forms.ToolStripMenuItem btn_copyImage;
        private System.Windows.Forms.ToolStripMenuItem btn_copyImgPath;
        private System.Windows.Forms.ToolStripMenuItem btn_openFolder;
        private System.Windows.Forms.ToolStripMenuItem btn_delete;
        private System.Windows.Forms.Panel panelPicture;
        private DefaultButton btn_next;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
    }
}