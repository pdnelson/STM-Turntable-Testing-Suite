namespace StmTestingSuite
{
    partial class FrmRecordSensorAligner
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
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRecordSensorAligner));
            LblStart = new Label();
            BtnAutoAlign = new Button();
            CrtRecordSensorAlignment = new System.Windows.Forms.DataVisualization.Charting.Chart();
            LblEnd = new Label();
            LblHeight = new Label();
            LblUpperLimit = new Label();
            LblStartData = new Label();
            LblEndData = new Label();
            LblHeightData = new Label();
            LblUpperLimitData = new Label();
            ((System.ComponentModel.ISupportInitialize)CrtRecordSensorAlignment).BeginInit();
            SuspendLayout();
            // 
            // LblStart
            // 
            LblStart.AutoSize = true;
            LblStart.Location = new Point(12, 9);
            LblStart.Name = "LblStart";
            LblStart.Size = new Size(34, 15);
            LblStart.TabIndex = 0;
            LblStart.Text = "Start:";
            // 
            // BtnAutoAlign
            // 
            BtnAutoAlign.Location = new Point(634, 5);
            BtnAutoAlign.Name = "BtnAutoAlign";
            BtnAutoAlign.Size = new Size(154, 23);
            BtnAutoAlign.TabIndex = 1;
            BtnAutoAlign.Text = "Auto-Align Record Sensor";
            BtnAutoAlign.UseVisualStyleBackColor = true;
            BtnAutoAlign.Click += BtnAutoAlign_Click;
            // 
            // CrtRecordSensorAlignment
            // 
            chartArea1.AxisX.Maximum = 1023D;
            chartArea1.AxisX.Minimum = 0D;
            chartArea1.AxisY.Maximum = 1023D;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.Name = "ChartArea1";
            CrtRecordSensorAlignment.ChartAreas.Add(chartArea1);
            CrtRecordSensorAlignment.Location = new Point(12, 34);
            CrtRecordSensorAlignment.Name = "CrtRecordSensorAlignment";
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.IsVisibleInLegend = false;
            series1.Name = "Series1";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            series1.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            CrtRecordSensorAlignment.Series.Add(series1);
            CrtRecordSensorAlignment.Size = new Size(776, 404);
            CrtRecordSensorAlignment.TabIndex = 2;
            CrtRecordSensorAlignment.Text = "chart1";
            // 
            // LblEnd
            // 
            LblEnd.AutoSize = true;
            LblEnd.Location = new Point(80, 9);
            LblEnd.Name = "LblEnd";
            LblEnd.Size = new Size(30, 15);
            LblEnd.TabIndex = 3;
            LblEnd.Text = "End:";
            // 
            // LblHeight
            // 
            LblHeight.AutoSize = true;
            LblHeight.Location = new Point(153, 9);
            LblHeight.Name = "LblHeight";
            LblHeight.Size = new Size(106, 15);
            LblHeight.TabIndex = 4;
            LblHeight.Text = "Height (End-Start):";
            // 
            // LblUpperLimit
            // 
            LblUpperLimit.AutoSize = true;
            LblUpperLimit.Location = new Point(300, 9);
            LblUpperLimit.Name = "LblUpperLimit";
            LblUpperLimit.Size = new Size(131, 15);
            LblUpperLimit.TabIndex = 5;
            LblUpperLimit.Text = "Calculated Upper Limit:";
            // 
            // LblStartData
            // 
            LblStartData.AutoSize = true;
            LblStartData.Location = new Point(41, 9);
            LblStartData.Name = "LblStartData";
            LblStartData.Size = new Size(29, 15);
            LblStartData.TabIndex = 6;
            LblStartData.Text = "N/A";
            // 
            // LblEndData
            // 
            LblEndData.AutoSize = true;
            LblEndData.Location = new Point(105, 9);
            LblEndData.Name = "LblEndData";
            LblEndData.Size = new Size(29, 15);
            LblEndData.TabIndex = 7;
            LblEndData.Text = "N/A";
            // 
            // LblHeightData
            // 
            LblHeightData.AutoSize = true;
            LblHeightData.Location = new Point(254, 9);
            LblHeightData.Name = "LblHeightData";
            LblHeightData.Size = new Size(29, 15);
            LblHeightData.TabIndex = 8;
            LblHeightData.Text = "N/A";
            // 
            // LblUpperLimitData
            // 
            LblUpperLimitData.AutoSize = true;
            LblUpperLimitData.Location = new Point(426, 9);
            LblUpperLimitData.Name = "LblUpperLimitData";
            LblUpperLimitData.Size = new Size(29, 15);
            LblUpperLimitData.TabIndex = 9;
            LblUpperLimitData.Text = "N/A";
            // 
            // FrmRecordSensorAligner
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LblUpperLimitData);
            Controls.Add(LblHeightData);
            Controls.Add(LblEndData);
            Controls.Add(LblStartData);
            Controls.Add(LblUpperLimit);
            Controls.Add(LblHeight);
            Controls.Add(LblEnd);
            Controls.Add(CrtRecordSensorAlignment);
            Controls.Add(BtnAutoAlign);
            Controls.Add(LblStart);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmRecordSensorAligner";
            Text = "Record Sensor Alignment Utility";
            ((System.ComponentModel.ISupportInitialize)CrtRecordSensorAlignment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblStart;
        private Button BtnAutoAlign;
        private System.Windows.Forms.DataVisualization.Charting.Chart CrtRecordSensorAlignment;
        private Label LblEnd;
        private Label LblHeight;
        private Label LblUpperLimit;
        private Label LblStartData;
        private Label LblEndData;
        private Label LblHeightData;
        private Label LblUpperLimitData;
    }
}