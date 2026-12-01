namespace StmTestingSuite
{
    partial class FrmSensorDataViewer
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSensorDataViewer));
            CrtComparison = new System.Windows.Forms.DataVisualization.Charting.Chart();
            LblBounds = new Label();
            BtnAdd = new Button();
            CboRemove = new ComboBox();
            BtnRemove = new Button();
            BtnClearAll = new Button();
            NumLower = new NumericUpDown();
            NumUpper = new NumericUpDown();
            BtnAddFolder = new Button();
            CboRecordSide = new ComboBox();
            BtnExport = new Button();
            TxtChartName = new TextBox();
            LblChartName = new Label();
            PicCoverArt = new PictureBox();
            PicLabel = new PictureBox();
            PicRecord = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)CrtComparison).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumLower).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumUpper).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicCoverArt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicLabel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicRecord).BeginInit();
            SuspendLayout();
            // 
            // CrtComparison
            // 
            chartArea1.Name = "ChartArea1";
            CrtComparison.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            CrtComparison.Legends.Add(legend1);
            CrtComparison.Location = new Point(12, 41);
            CrtComparison.Name = "CrtComparison";
            CrtComparison.Size = new Size(1115, 768);
            CrtComparison.TabIndex = 0;
            CrtComparison.Text = "Comparison";
            // 
            // LblBounds
            // 
            LblBounds.AutoSize = true;
            LblBounds.Location = new Point(943, 16);
            LblBounds.Name = "LblBounds";
            LblBounds.Size = new Size(60, 15);
            LblBounds.TabIndex = 3;
            LblBounds.Text = "X Bounds:";
            // 
            // BtnAdd
            // 
            BtnAdd.Location = new Point(12, 11);
            BtnAdd.Name = "BtnAdd";
            BtnAdd.Size = new Size(39, 23);
            BtnAdd.TabIndex = 7;
            BtnAdd.Text = "Add";
            BtnAdd.UseVisualStyleBackColor = true;
            BtnAdd.Click += BtnAdd_Click;
            // 
            // CboRemove
            // 
            CboRemove.DropDownStyle = ComboBoxStyle.DropDownList;
            CboRemove.FormattingEnabled = true;
            CboRemove.Location = new Point(200, 11);
            CboRemove.Name = "CboRemove";
            CboRemove.Size = new Size(191, 23);
            CboRemove.TabIndex = 9;
            // 
            // BtnRemove
            // 
            BtnRemove.Enabled = false;
            BtnRemove.Location = new Point(394, 11);
            BtnRemove.Name = "BtnRemove";
            BtnRemove.Size = new Size(61, 23);
            BtnRemove.TabIndex = 10;
            BtnRemove.Text = "Remove";
            BtnRemove.UseVisualStyleBackColor = true;
            BtnRemove.Click += BtnRemove_Click;
            // 
            // BtnClearAll
            // 
            BtnClearAll.Enabled = false;
            BtnClearAll.Location = new Point(461, 11);
            BtnClearAll.Name = "BtnClearAll";
            BtnClearAll.Size = new Size(61, 23);
            BtnClearAll.TabIndex = 11;
            BtnClearAll.Text = "Clear All";
            BtnClearAll.UseVisualStyleBackColor = true;
            BtnClearAll.Click += BtnClearAll_Click;
            // 
            // NumLower
            // 
            NumLower.Location = new Point(1009, 13);
            NumLower.Maximum = new decimal(new int[] { 16383, 0, 0, 0 });
            NumLower.Name = "NumLower";
            NumLower.Size = new Size(56, 23);
            NumLower.TabIndex = 12;
            NumLower.ValueChanged += NumLower_ValueChanged;
            // 
            // NumUpper
            // 
            NumUpper.Location = new Point(1071, 13);
            NumUpper.Maximum = new decimal(new int[] { 16383, 0, 0, 0 });
            NumUpper.Name = "NumUpper";
            NumUpper.Size = new Size(56, 23);
            NumUpper.TabIndex = 13;
            NumUpper.ValueChanged += NumUpper_ValueChanged;
            // 
            // BtnAddFolder
            // 
            BtnAddFolder.Location = new Point(107, 10);
            BtnAddFolder.Name = "BtnAddFolder";
            BtnAddFolder.Size = new Size(75, 23);
            BtnAddFolder.TabIndex = 14;
            BtnAddFolder.Text = "Add Folder";
            BtnAddFolder.UseVisualStyleBackColor = true;
            BtnAddFolder.Click += BtnAddFolder_Click;
            // 
            // CboRecordSide
            // 
            CboRecordSide.DropDownStyle = ComboBoxStyle.DropDownList;
            CboRecordSide.FormattingEnabled = true;
            CboRecordSide.Items.AddRange(new object[] { "1", "2" });
            CboRecordSide.Location = new Point(63, 11);
            CboRecordSide.Name = "CboRecordSide";
            CboRecordSide.Size = new Size(38, 23);
            CboRecordSide.TabIndex = 15;
            // 
            // BtnExport
            // 
            BtnExport.Enabled = false;
            BtnExport.Location = new Point(876, 12);
            BtnExport.Name = "BtnExport";
            BtnExport.Size = new Size(61, 23);
            BtnExport.TabIndex = 16;
            BtnExport.Text = "Export";
            BtnExport.UseVisualStyleBackColor = true;
            BtnExport.Click += BtnExport_Click;
            // 
            // TxtChartName
            // 
            TxtChartName.Location = new Point(704, 12);
            TxtChartName.Name = "TxtChartName";
            TxtChartName.Size = new Size(166, 23);
            TxtChartName.TabIndex = 17;
            TxtChartName.TextChanged += TxtChartName_TextChanged;
            // 
            // LblChartName
            // 
            LblChartName.AutoSize = true;
            LblChartName.Location = new Point(656, 16);
            LblChartName.Name = "LblChartName";
            LblChartName.Size = new Size(42, 15);
            LblChartName.TabIndex = 18;
            LblChartName.Text = "Name:";
            // 
            // PicCoverArt
            // 
            PicCoverArt.Location = new Point(902, 584);
            PicCoverArt.Name = "PicCoverArt";
            PicCoverArt.Size = new Size(225, 225);
            PicCoverArt.TabIndex = 19;
            PicCoverArt.TabStop = false;
            PicCoverArt.Visible = false;
            // 
            // PicLabel
            // 
            PicLabel.Location = new Point(902, 359);
            PicLabel.Name = "PicLabel";
            PicLabel.Size = new Size(225, 225);
            PicLabel.TabIndex = 20;
            PicLabel.TabStop = false;
            PicLabel.Visible = false;
            // 
            // PicRecord
            // 
            PicRecord.Location = new Point(902, 134);
            PicRecord.Name = "PicRecord";
            PicRecord.Size = new Size(225, 225);
            PicRecord.TabIndex = 21;
            PicRecord.TabStop = false;
            PicRecord.Visible = false;
            // 
            // FrmSensorDataViewer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1139, 821);
            Controls.Add(PicRecord);
            Controls.Add(PicLabel);
            Controls.Add(PicCoverArt);
            Controls.Add(LblChartName);
            Controls.Add(TxtChartName);
            Controls.Add(BtnExport);
            Controls.Add(CboRecordSide);
            Controls.Add(BtnAddFolder);
            Controls.Add(NumUpper);
            Controls.Add(NumLower);
            Controls.Add(BtnClearAll);
            Controls.Add(BtnRemove);
            Controls.Add(CboRemove);
            Controls.Add(BtnAdd);
            Controls.Add(LblBounds);
            Controls.Add(CrtComparison);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmSensorDataViewer";
            Text = "Sensor Data Viewer";
            SizeChanged += FrmSensorDataViewer_SizeChanged;
            ((System.ComponentModel.ISupportInitialize)CrtComparison).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumLower).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumUpper).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicCoverArt).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicLabel).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicRecord).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart CrtComparison;
        private Label LblBounds;
        private Button BtnAdd;
        private ComboBox CboRemove;
        private Button BtnRemove;
        private Button BtnClearAll;
        private NumericUpDown NumLower;
        private NumericUpDown NumUpper;
        private Button BtnAddFolder;
        private ComboBox CboRecordSide;
        private Button BtnExport;
        private TextBox TxtChartName;
        private Label LblChartName;
        private PictureBox PicCoverArt;
        private PictureBox PicLabel;
        private PictureBox PicRecord;
    }
}