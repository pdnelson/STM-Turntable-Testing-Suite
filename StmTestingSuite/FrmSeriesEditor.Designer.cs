namespace StmTestingSuite
{
    partial class FrmSeriesEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSeriesEditor));
            DgvSeriesEditor = new DataGridView();
            CmnName = new DataGridViewTextBoxColumn();
            CmnVisible = new DataGridViewCheckBoxColumn();
            CmnRemove = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)DgvSeriesEditor).BeginInit();
            SuspendLayout();
            // 
            // DgvSeriesEditor
            // 
            DgvSeriesEditor.AllowUserToAddRows = false;
            DgvSeriesEditor.AllowUserToDeleteRows = false;
            DgvSeriesEditor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSeriesEditor.Columns.AddRange(new DataGridViewColumn[] { CmnName, CmnVisible, CmnRemove });
            DgvSeriesEditor.Location = new Point(12, 12);
            DgvSeriesEditor.Name = "DgvSeriesEditor";
            DgvSeriesEditor.ReadOnly = true;
            DgvSeriesEditor.Size = new Size(453, 420);
            DgvSeriesEditor.TabIndex = 0;
            DgvSeriesEditor.CellContentClick += DgvSeriesEditor_CellContentClick;
            // 
            // CmnName
            // 
            CmnName.HeaderText = "Name";
            CmnName.Name = "CmnName";
            CmnName.ReadOnly = true;
            CmnName.Width = 300;
            // 
            // CmnVisible
            // 
            CmnVisible.HeaderText = "Visible";
            CmnVisible.Name = "CmnVisible";
            CmnVisible.ReadOnly = true;
            CmnVisible.Width = 50;
            // 
            // CmnRemove
            // 
            CmnRemove.HeaderText = "";
            CmnRemove.Name = "CmnRemove";
            CmnRemove.ReadOnly = true;
            CmnRemove.Text = "Remove";
            CmnRemove.UseColumnTextForButtonValue = true;
            CmnRemove.Width = 60;
            // 
            // FrmSeriesEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 444);
            Controls.Add(DgvSeriesEditor);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmSeriesEditor";
            Text = "Series Editor";
            ((System.ComponentModel.ISupportInitialize)DgvSeriesEditor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView DgvSeriesEditor;
        private DataGridViewTextBoxColumn CmnName;
        private DataGridViewCheckBoxColumn CmnVisible;
        private DataGridViewButtonColumn CmnRemove;
    }
}