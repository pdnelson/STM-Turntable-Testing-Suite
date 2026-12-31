namespace StmTestingSuite
{
    partial class FrmMainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.VerticalLineAnnotation verticalLineAnnotation1 = new System.Windows.Forms.DataVisualization.Charting.VerticalLineAnnotation();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMainForm));
            TabMain = new TabControl();
            TabSimple = new TabPage();
            BtnOpenDataViewer = new Button();
            BtnSimpleClearLog = new Button();
            DgvSimpleLog = new DataGridView();
            cmnSimpleTime = new DataGridViewTextBoxColumn();
            cmnSimpleSent = new DataGridViewTextBoxColumn();
            cmnSimpleReceived = new DataGridViewTextBoxColumn();
            GrpSimpleInput = new GroupBox();
            BtnCancelCommand = new Button();
            CboSimpleCommandOptions = new ComboBox();
            BtnSimpleSendCommand = new Button();
            LblSimpleExtraData = new Label();
            CboSimpleCommandGroupOptions = new ComboBox();
            LblSimpleCommand = new Label();
            TxtSimpleCommandInput = new TextBox();
            CboSimpleCommandInput = new ComboBox();
            NumSimpleCommandInput = new NumericUpDown();
            TabAdvanced = new TabPage();
            grpSensor = new GroupBox();
            BtnToggleSensorSensitivity = new Button();
            LblSensorSensitivityData = new Label();
            LblSensorSensitivity = new Label();
            CrtSensorData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            LblSensorLedStatusData = new Label();
            LblLedStatus = new Label();
            btnToggleSensorLED = new Button();
            LblSensorValueData = new Label();
            LblSensorValue = new Label();
            GrpCalibration = new GroupBox();
            LblHOffsetData = new Label();
            LblHOffset = new Label();
            BtnEdit = new Button();
            BtnCalibrateMaint = new Button();
            LblScanEndData = new Label();
            LblScanEnd = new Label();
            LblHMotorPolarityData = new Label();
            LblHMotorPolarity = new Label();
            BtnCalibrate = new Button();
            BtnCalRefresh = new Button();
            LblCal12InData = new Label();
            LblCal10InData = new Label();
            LblCal7InData = new Label();
            LblCal12In = new Label();
            LblCal10In = new Label();
            LblCal7In = new Label();
            LblHomeData = new Label();
            LblLowerLimitData = new Label();
            LblUpperLimitData = new Label();
            LblHome = new Label();
            LblLowerLimit = new Label();
            LblUpperLimit = new Label();
            LblVPolarityData = new Label();
            LblVPolarity = new Label();
            LblHPolarityData = new Label();
            LblHPolarity = new Label();
            GrpManualMovement = new GroupBox();
            BtnHomeClutch = new Button();
            BtnStepCounterClockwise = new Button();
            BtnStepClockwise = new Button();
            BtnToggleClutch = new Button();
            GrpVerticalManualMovement = new GroupBox();
            BtnStepDown = new Button();
            BtnStepUp = new Button();
            GrpAdvancedVerticalMovement = new GroupBox();
            NumVerticalMoveToPositionInput = new NumericUpDown();
            NumVerticalMoveNStepsInput = new NumericUpDown();
            LblVerticalMoveToPosition = new Label();
            LblVerticalMoveNSteps = new Label();
            BtnVerticalMoveToPositionSend = new Button();
            BtnVerticalMoveNStepsSend = new Button();
            LblVerticalAdvSpeedData = new Label();
            LblVerticalAdvSpeed = new Label();
            TrkVerticalAdvMovementSpeed = new TrackBar();
            GrpAdvancedMovement = new GroupBox();
            LblTolerance = new Label();
            NumAdvancedMTPTolerance = new NumericUpDown();
            NumMoveToPositionInput = new NumericUpDown();
            NumMoveNStepsInput = new NumericUpDown();
            LblMoveToPosition = new Label();
            LblMoveNSteps = new Label();
            BtnMoveToPositionSend = new Button();
            BtnMoveNStepsSend = new Button();
            LblAdvSpeedData = new Label();
            LblAdvSpeed = new Label();
            TrkAdvMovementSpeed = new TrackBar();
            GrpCurrentCommand = new GroupBox();
            BtnAdvancedEStop = new Button();
            LblCurrCommandStatusData = new Label();
            LblCurrSubCommandData = new Label();
            LblCurrCommandData = new Label();
            LblCommandStatus = new Label();
            LblSubCommand = new Label();
            LblCurrCommand = new Label();
            GrpPosition = new GroupBox();
            LblActualHorizontalPositionData = new Label();
            LblActualHorizontalPosition = new Label();
            LblClutchData = new Label();
            LblClutch = new Label();
            LblHomeStatusData = new Label();
            LblLiftStatusData = new Label();
            LblHorizontalPositionData = new Label();
            LblVerticalPositionData = new Label();
            LblHomeStatus = new Label();
            LblLiftStatus = new Label();
            LblHorizontalPosition = new Label();
            LblVerticalPosition = new Label();
            GrpStatistics = new GroupBox();
            LblUpTimeData = new Label();
            LblUpTime = new Label();
            GrpSimpleCommands = new GroupBox();
            BtnRotateSpeed = new Button();
            btnRotateSize = new Button();
            BtnPause = new Button();
            BtnPlay = new Button();
            GrpSizeGroup = new GroupBox();
            RadSizeAuto = new RadioButton();
            RadSize12In = new RadioButton();
            RadSize10In = new RadioButton();
            RadSize7In = new RadioButton();
            GrpSpeedGroup = new GroupBox();
            NumSpeed = new NumericUpDown();
            LblActualSpeedData = new Label();
            LblTargetSpeedData = new Label();
            LblSpeedSettingData = new Label();
            BtnSubmitSpeed = new Button();
            LblNewSpeed = new Label();
            LblActualSpeed = new Label();
            LblTargetSpeed = new Label();
            LblSpeedSetting = new Label();
            TabTrackSelect = new TabPage();
            GrpTsNowPlaying = new GroupBox();
            ChkAutoPickup = new CheckBox();
            BtnTsPlayReturn = new Button();
            BtnTsPause = new Button();
            BtnSkipForward = new Button();
            BtnTsSkipBackwards = new Button();
            PrgTsPlaylistProgress = new ProgressBar();
            LblTsPlaylistProgress = new Label();
            PrgTsNowPlaying = new ProgressBar();
            LblTsCurrentTrack = new Label();
            GrpPlaylist = new GroupBox();
            BtnSendAndScan = new Button();
            BtnClearPlaylist = new Button();
            DgvPlaylist = new DataGridView();
            CmnTsIndex = new DataGridViewTextBoxColumn();
            CmnTsPlaylistTrackNumber = new DataGridViewTextBoxColumn();
            CmnTsPlaylistName = new DataGridViewTextBoxColumn();
            CmnRemove = new DataGridViewButtonColumn();
            GrpTsProfile = new GroupBox();
            BtnTsClearProfile = new Button();
            BtnTsAddAllToPlaylist = new Button();
            BtnTsExportProfile = new Button();
            BtnTsLoadProfile = new Button();
            BtnTsAddTrack = new Button();
            DgvProfile = new DataGridView();
            CmnTsPosition = new DataGridViewTextBoxColumn();
            CmnTrackNumber = new DataGridViewTextBoxColumn();
            CmnTsName = new DataGridViewTextBoxColumn();
            CmnTsAddToPlaylist = new DataGridViewButtonColumn();
            CmnPlay = new DataGridViewButtonColumn();
            TabRecordScanner = new TabPage();
            PrgScan = new ProgressBar();
            BtnClearRawProfile = new Button();
            BtnExplortRawProfile = new Button();
            BtnScanRecord = new Button();
            LblProfileData = new Label();
            CrtRawProfile = new System.Windows.Forms.DataVisualization.Charting.Chart();
            LblRecordSensorIntValueData = new Label();
            LblRecordSensorIntValue = new Label();
            LblRecordSensorLedData = new Label();
            LblRecordSensorLed = new Label();
            LblRecordSensorLiveData = new Label();
            CrtBigSensorData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            TabSensorAlignment = new TabPage();
            CrtRecordSensorAlignment = new System.Windows.Forms.DataVisualization.Charting.Chart();
            LblAlignmentUpperLimitData = new Label();
            LblHeightData = new Label();
            LblEndData = new Label();
            LblStartData = new Label();
            LblAlignmentUpperLimit = new Label();
            LblHeight = new Label();
            LblEnd = new Label();
            BtnAutoAlign = new Button();
            LblStart = new Label();
            CboSerialOptions = new ComboBox();
            LblSerialOptions = new Label();
            LblConnectionStatus = new Label();
            BtnConnect = new Button();
            BtnRefreshSerialPorts = new Button();
            LblScannerSensitivityData = new Label();
            LblScannerSensitivity = new Label();
            TabMain.SuspendLayout();
            TabSimple.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvSimpleLog).BeginInit();
            GrpSimpleInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumSimpleCommandInput).BeginInit();
            TabAdvanced.SuspendLayout();
            grpSensor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CrtSensorData).BeginInit();
            GrpCalibration.SuspendLayout();
            GrpManualMovement.SuspendLayout();
            GrpVerticalManualMovement.SuspendLayout();
            GrpAdvancedVerticalMovement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumVerticalMoveToPositionInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumVerticalMoveNStepsInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrkVerticalAdvMovementSpeed).BeginInit();
            GrpAdvancedMovement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumAdvancedMTPTolerance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumMoveToPositionInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumMoveNStepsInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TrkAdvMovementSpeed).BeginInit();
            GrpCurrentCommand.SuspendLayout();
            GrpPosition.SuspendLayout();
            GrpStatistics.SuspendLayout();
            GrpSimpleCommands.SuspendLayout();
            GrpSizeGroup.SuspendLayout();
            GrpSpeedGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NumSpeed).BeginInit();
            TabTrackSelect.SuspendLayout();
            GrpTsNowPlaying.SuspendLayout();
            GrpPlaylist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvPlaylist).BeginInit();
            GrpTsProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvProfile).BeginInit();
            TabRecordScanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CrtRawProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CrtBigSensorData).BeginInit();
            TabSensorAlignment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CrtRecordSensorAlignment).BeginInit();
            SuspendLayout();
            // 
            // TabMain
            // 
            TabMain.Controls.Add(TabSimple);
            TabMain.Controls.Add(TabAdvanced);
            TabMain.Controls.Add(TabTrackSelect);
            TabMain.Controls.Add(TabRecordScanner);
            TabMain.Controls.Add(TabSensorAlignment);
            TabMain.Location = new Point(12, 35);
            TabMain.Name = "TabMain";
            TabMain.SelectedIndex = 0;
            TabMain.Size = new Size(769, 583);
            TabMain.TabIndex = 4;
            TabMain.Selecting += TabMain_Selecting;
            // 
            // TabSimple
            // 
            TabSimple.Controls.Add(BtnOpenDataViewer);
            TabSimple.Controls.Add(BtnSimpleClearLog);
            TabSimple.Controls.Add(DgvSimpleLog);
            TabSimple.Controls.Add(GrpSimpleInput);
            TabSimple.Location = new Point(4, 24);
            TabSimple.Name = "TabSimple";
            TabSimple.Padding = new Padding(3);
            TabSimple.Size = new Size(761, 555);
            TabSimple.TabIndex = 0;
            TabSimple.Text = "Simple";
            TabSimple.UseVisualStyleBackColor = true;
            // 
            // BtnOpenDataViewer
            // 
            BtnOpenDataViewer.Location = new Point(640, 33);
            BtnOpenDataViewer.Name = "BtnOpenDataViewer";
            BtnOpenDataViewer.Size = new Size(115, 23);
            BtnOpenDataViewer.TabIndex = 10;
            BtnOpenDataViewer.Text = "Data View";
            BtnOpenDataViewer.UseVisualStyleBackColor = true;
            BtnOpenDataViewer.Click += BtnOpenDataViewer_Click;
            // 
            // BtnSimpleClearLog
            // 
            BtnSimpleClearLog.Location = new Point(640, 62);
            BtnSimpleClearLog.Name = "BtnSimpleClearLog";
            BtnSimpleClearLog.Size = new Size(115, 23);
            BtnSimpleClearLog.TabIndex = 8;
            BtnSimpleClearLog.Text = "Clear Log";
            BtnSimpleClearLog.UseVisualStyleBackColor = true;
            BtnSimpleClearLog.Click += BtnSimpleClearLog_Click;
            // 
            // DgvSimpleLog
            // 
            DgvSimpleLog.AllowUserToAddRows = false;
            DgvSimpleLog.AllowUserToDeleteRows = false;
            DgvSimpleLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSimpleLog.Columns.AddRange(new DataGridViewColumn[] { cmnSimpleTime, cmnSimpleSent, cmnSimpleReceived });
            DgvSimpleLog.Location = new Point(6, 91);
            DgvSimpleLog.Name = "DgvSimpleLog";
            DgvSimpleLog.ReadOnly = true;
            DgvSimpleLog.RowHeadersWidth = 51;
            DgvSimpleLog.Size = new Size(749, 458);
            DgvSimpleLog.TabIndex = 9;
            // 
            // cmnSimpleTime
            // 
            cmnSimpleTime.HeaderText = "Time";
            cmnSimpleTime.MinimumWidth = 6;
            cmnSimpleTime.Name = "cmnSimpleTime";
            cmnSimpleTime.ReadOnly = true;
            cmnSimpleTime.Width = 75;
            // 
            // cmnSimpleSent
            // 
            cmnSimpleSent.HeaderText = "Sent";
            cmnSimpleSent.MinimumWidth = 6;
            cmnSimpleSent.Name = "cmnSimpleSent";
            cmnSimpleSent.ReadOnly = true;
            cmnSimpleSent.Width = 250;
            // 
            // cmnSimpleReceived
            // 
            cmnSimpleReceived.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            cmnSimpleReceived.HeaderText = "Received";
            cmnSimpleReceived.MinimumWidth = 6;
            cmnSimpleReceived.Name = "cmnSimpleReceived";
            cmnSimpleReceived.ReadOnly = true;
            // 
            // GrpSimpleInput
            // 
            GrpSimpleInput.Controls.Add(BtnCancelCommand);
            GrpSimpleInput.Controls.Add(CboSimpleCommandOptions);
            GrpSimpleInput.Controls.Add(BtnSimpleSendCommand);
            GrpSimpleInput.Controls.Add(LblSimpleExtraData);
            GrpSimpleInput.Controls.Add(CboSimpleCommandGroupOptions);
            GrpSimpleInput.Controls.Add(LblSimpleCommand);
            GrpSimpleInput.Controls.Add(TxtSimpleCommandInput);
            GrpSimpleInput.Controls.Add(CboSimpleCommandInput);
            GrpSimpleInput.Controls.Add(NumSimpleCommandInput);
            GrpSimpleInput.Location = new Point(6, 6);
            GrpSimpleInput.Name = "GrpSimpleInput";
            GrpSimpleInput.Size = new Size(628, 79);
            GrpSimpleInput.TabIndex = 8;
            GrpSimpleInput.TabStop = false;
            GrpSimpleInput.Text = "Input Data";
            // 
            // BtnCancelCommand
            // 
            BtnCancelCommand.BackColor = Color.FromArgb(237, 44, 44);
            BtnCancelCommand.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnCancelCommand.ForeColor = Color.White;
            BtnCancelCommand.Location = new Point(567, 19);
            BtnCancelCommand.Name = "BtnCancelCommand";
            BtnCancelCommand.Size = new Size(56, 50);
            BtnCancelCommand.TabIndex = 11;
            BtnCancelCommand.Text = "■";
            BtnCancelCommand.UseVisualStyleBackColor = false;
            BtnCancelCommand.Click += BtnCancelCommand_Click_1;
            // 
            // CboSimpleCommandOptions
            // 
            CboSimpleCommandOptions.DropDownStyle = ComboBoxStyle.DropDownList;
            CboSimpleCommandOptions.FormattingEnabled = true;
            CboSimpleCommandOptions.Location = new Point(203, 16);
            CboSimpleCommandOptions.Name = "CboSimpleCommandOptions";
            CboSimpleCommandOptions.Size = new Size(359, 23);
            CboSimpleCommandOptions.TabIndex = 3;
            CboSimpleCommandOptions.SelectedIndexChanged += CboSimpleCommandOptions_SelectedIndexChanged;
            // 
            // BtnSimpleSendCommand
            // 
            BtnSimpleSendCommand.Location = new Point(450, 46);
            BtnSimpleSendCommand.Name = "BtnSimpleSendCommand";
            BtnSimpleSendCommand.Size = new Size(112, 23);
            BtnSimpleSendCommand.TabIndex = 7;
            BtnSimpleSendCommand.Text = "Send Command";
            BtnSimpleSendCommand.UseVisualStyleBackColor = true;
            BtnSimpleSendCommand.Click += BtnSimpleSendCommand_Click;
            // 
            // LblSimpleExtraData
            // 
            LblSimpleExtraData.AutoSize = true;
            LblSimpleExtraData.Location = new Point(6, 48);
            LblSimpleExtraData.Name = "LblSimpleExtraData";
            LblSimpleExtraData.Size = new Size(94, 15);
            LblSimpleExtraData.TabIndex = 10;
            LblSimpleExtraData.Text = "Command Data:";
            LblSimpleExtraData.TextAlign = ContentAlignment.MiddleRight;
            // 
            // CboSimpleCommandGroupOptions
            // 
            CboSimpleCommandGroupOptions.DropDownStyle = ComboBoxStyle.DropDownList;
            CboSimpleCommandGroupOptions.FormattingEnabled = true;
            CboSimpleCommandGroupOptions.Location = new Point(106, 16);
            CboSimpleCommandGroupOptions.Name = "CboSimpleCommandGroupOptions";
            CboSimpleCommandGroupOptions.Size = new Size(91, 23);
            CboSimpleCommandGroupOptions.TabIndex = 2;
            CboSimpleCommandGroupOptions.SelectedIndexChanged += CboSimpleCommandGroupOptions_SelectedIndexChanged;
            // 
            // LblSimpleCommand
            // 
            LblSimpleCommand.AutoSize = true;
            LblSimpleCommand.Location = new Point(33, 19);
            LblSimpleCommand.Name = "LblSimpleCommand";
            LblSimpleCommand.Size = new Size(67, 15);
            LblSimpleCommand.TabIndex = 9;
            LblSimpleCommand.Text = "Command:";
            // 
            // TxtSimpleCommandInput
            // 
            TxtSimpleCommandInput.Location = new Point(218, 47);
            TxtSimpleCommandInput.Name = "TxtSimpleCommandInput";
            TxtSimpleCommandInput.Size = new Size(227, 23);
            TxtSimpleCommandInput.TabIndex = 6;
            TxtSimpleCommandInput.TextChanged += TxtSimpleCommandInput_TextChanged;
            // 
            // CboSimpleCommandInput
            // 
            CboSimpleCommandInput.DropDownStyle = ComboBoxStyle.DropDownList;
            CboSimpleCommandInput.FormattingEnabled = true;
            CboSimpleCommandInput.Location = new Point(218, 48);
            CboSimpleCommandInput.Name = "CboSimpleCommandInput";
            CboSimpleCommandInput.Size = new Size(227, 23);
            CboSimpleCommandInput.TabIndex = 4;
            CboSimpleCommandInput.SelectedIndexChanged += CboSimpleCommandInput_SelectedIndexChanged;
            // 
            // NumSimpleCommandInput
            // 
            NumSimpleCommandInput.Location = new Point(218, 48);
            NumSimpleCommandInput.Maximum = new decimal(new int[] { 16383, 0, 0, 0 });
            NumSimpleCommandInput.Name = "NumSimpleCommandInput";
            NumSimpleCommandInput.Size = new Size(227, 23);
            NumSimpleCommandInput.TabIndex = 5;
            NumSimpleCommandInput.ValueChanged += NumSimpleCommandInput_ValueChanged;
            // 
            // TabAdvanced
            // 
            TabAdvanced.Controls.Add(grpSensor);
            TabAdvanced.Controls.Add(GrpCalibration);
            TabAdvanced.Controls.Add(GrpManualMovement);
            TabAdvanced.Controls.Add(GrpVerticalManualMovement);
            TabAdvanced.Controls.Add(GrpAdvancedVerticalMovement);
            TabAdvanced.Controls.Add(GrpAdvancedMovement);
            TabAdvanced.Controls.Add(GrpCurrentCommand);
            TabAdvanced.Controls.Add(GrpPosition);
            TabAdvanced.Controls.Add(GrpStatistics);
            TabAdvanced.Controls.Add(GrpSimpleCommands);
            TabAdvanced.Controls.Add(GrpSizeGroup);
            TabAdvanced.Controls.Add(GrpSpeedGroup);
            TabAdvanced.Location = new Point(4, 24);
            TabAdvanced.Name = "TabAdvanced";
            TabAdvanced.Padding = new Padding(3);
            TabAdvanced.Size = new Size(761, 555);
            TabAdvanced.TabIndex = 1;
            TabAdvanced.Text = "Advanced";
            TabAdvanced.UseVisualStyleBackColor = true;
            // 
            // grpSensor
            // 
            grpSensor.Controls.Add(BtnToggleSensorSensitivity);
            grpSensor.Controls.Add(LblSensorSensitivityData);
            grpSensor.Controls.Add(LblSensorSensitivity);
            grpSensor.Controls.Add(CrtSensorData);
            grpSensor.Controls.Add(LblSensorLedStatusData);
            grpSensor.Controls.Add(LblLedStatus);
            grpSensor.Controls.Add(btnToggleSensorLED);
            grpSensor.Controls.Add(LblSensorValueData);
            grpSensor.Controls.Add(LblSensorValue);
            grpSensor.Location = new Point(6, 334);
            grpSensor.Name = "grpSensor";
            grpSensor.Size = new Size(172, 215);
            grpSensor.TabIndex = 14;
            grpSensor.TabStop = false;
            grpSensor.Text = "Record Sensor";
            // 
            // BtnToggleSensorSensitivity
            // 
            BtnToggleSensorSensitivity.Location = new Point(92, 189);
            BtnToggleSensorSensitivity.Name = "BtnToggleSensorSensitivity";
            BtnToggleSensorSensitivity.Size = new Size(77, 23);
            BtnToggleSensorSensitivity.TabIndex = 18;
            BtnToggleSensorSensitivity.Text = "Toggle Sen.";
            BtnToggleSensorSensitivity.UseVisualStyleBackColor = true;
            BtnToggleSensorSensitivity.Click += BtnToggleSensorSensitivity_Click;
            // 
            // LblSensorSensitivityData
            // 
            LblSensorSensitivityData.AutoSize = true;
            LblSensorSensitivityData.Location = new Point(106, 171);
            LblSensorSensitivityData.Name = "LblSensorSensitivityData";
            LblSensorSensitivityData.Size = new Size(25, 15);
            LblSensorSensitivityData.TabIndex = 17;
            LblSensorSensitivityData.Text = "n/a";
            // 
            // LblSensorSensitivity
            // 
            LblSensorSensitivity.AutoSize = true;
            LblSensorSensitivity.Location = new Point(5, 171);
            LblSensorSensitivity.Name = "LblSensorSensitivity";
            LblSensorSensitivity.Size = new Size(101, 15);
            LblSensorSensitivity.TabIndex = 16;
            LblSensorSensitivity.Text = "Sensor Sensitivity:";
            // 
            // CrtSensorData
            // 
            chartArea1.AxisX.LabelStyle.Enabled = false;
            chartArea1.AxisY.Maximum = 1024D;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.Name = "ChartArea1";
            CrtSensorData.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            CrtSensorData.Legends.Add(legend1);
            CrtSensorData.Location = new Point(6, 18);
            CrtSensorData.Name = "CrtSensorData";
            CrtSensorData.RightToLeft = RightToLeft.No;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.IsVisibleInLegend = false;
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "SensorData";
            series1.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.UInt32;
            CrtSensorData.Series.Add(series1);
            CrtSensorData.Size = new Size(160, 132);
            CrtSensorData.TabIndex = 15;
            // 
            // LblSensorLedStatusData
            // 
            LblSensorLedStatusData.AutoSize = true;
            LblSensorLedStatusData.Location = new Point(144, 153);
            LblSensorLedStatusData.Name = "LblSensorLedStatusData";
            LblSensorLedStatusData.Size = new Size(25, 15);
            LblSensorLedStatusData.TabIndex = 4;
            LblSensorLedStatusData.Text = "n/a";
            // 
            // LblLedStatus
            // 
            LblLedStatus.AutoSize = true;
            LblLedStatus.Location = new Point(114, 153);
            LblLedStatus.Name = "LblLedStatus";
            LblLedStatus.Size = new Size(30, 15);
            LblLedStatus.TabIndex = 3;
            LblLedStatus.Text = "LED:";
            // 
            // btnToggleSensorLED
            // 
            btnToggleSensorLED.Location = new Point(6, 189);
            btnToggleSensorLED.Name = "btnToggleSensorLED";
            btnToggleSensorLED.Size = new Size(80, 23);
            btnToggleSensorLED.TabIndex = 2;
            btnToggleSensorLED.Text = "Toggle LED";
            btnToggleSensorLED.UseVisualStyleBackColor = true;
            btnToggleSensorLED.Click += btnToggleSensorLED_Click;
            // 
            // LblSensorValueData
            // 
            LblSensorValueData.AutoSize = true;
            LblSensorValueData.Location = new Point(43, 153);
            LblSensorValueData.Name = "LblSensorValueData";
            LblSensorValueData.Size = new Size(25, 15);
            LblSensorValueData.TabIndex = 1;
            LblSensorValueData.Text = "n/a";
            // 
            // LblSensorValue
            // 
            LblSensorValue.AutoSize = true;
            LblSensorValue.Location = new Point(6, 153);
            LblSensorValue.Name = "LblSensorValue";
            LblSensorValue.Size = new Size(38, 15);
            LblSensorValue.TabIndex = 0;
            LblSensorValue.Text = "Value:";
            // 
            // GrpCalibration
            // 
            GrpCalibration.Controls.Add(LblHOffsetData);
            GrpCalibration.Controls.Add(LblHOffset);
            GrpCalibration.Controls.Add(BtnEdit);
            GrpCalibration.Controls.Add(BtnCalibrateMaint);
            GrpCalibration.Controls.Add(LblScanEndData);
            GrpCalibration.Controls.Add(LblScanEnd);
            GrpCalibration.Controls.Add(LblHMotorPolarityData);
            GrpCalibration.Controls.Add(LblHMotorPolarity);
            GrpCalibration.Controls.Add(BtnCalibrate);
            GrpCalibration.Controls.Add(BtnCalRefresh);
            GrpCalibration.Controls.Add(LblCal12InData);
            GrpCalibration.Controls.Add(LblCal10InData);
            GrpCalibration.Controls.Add(LblCal7InData);
            GrpCalibration.Controls.Add(LblCal12In);
            GrpCalibration.Controls.Add(LblCal10In);
            GrpCalibration.Controls.Add(LblCal7In);
            GrpCalibration.Controls.Add(LblHomeData);
            GrpCalibration.Controls.Add(LblLowerLimitData);
            GrpCalibration.Controls.Add(LblUpperLimitData);
            GrpCalibration.Controls.Add(LblHome);
            GrpCalibration.Controls.Add(LblLowerLimit);
            GrpCalibration.Controls.Add(LblUpperLimit);
            GrpCalibration.Controls.Add(LblVPolarityData);
            GrpCalibration.Controls.Add(LblVPolarity);
            GrpCalibration.Controls.Add(LblHPolarityData);
            GrpCalibration.Controls.Add(LblHPolarity);
            GrpCalibration.Location = new Point(184, 394);
            GrpCalibration.Name = "GrpCalibration";
            GrpCalibration.Size = new Size(275, 155);
            GrpCalibration.TabIndex = 4;
            GrpCalibration.TabStop = false;
            GrpCalibration.Text = "Calibration Values";
            // 
            // LblHOffsetData
            // 
            LblHOffsetData.AutoSize = true;
            LblHOffsetData.Location = new Point(227, 93);
            LblHOffsetData.Name = "LblHOffsetData";
            LblHOffsetData.Size = new Size(25, 15);
            LblHOffsetData.TabIndex = 28;
            LblHOffsetData.Text = "n/a";
            // 
            // LblHOffset
            // 
            LblHOffset.AutoSize = true;
            LblHOffset.Location = new Point(174, 93);
            LblHOffset.Name = "LblHOffset";
            LblHOffset.Size = new Size(56, 15);
            LblHOffset.TabIndex = 27;
            LblHOffset.Text = "H-Offset:";
            // 
            // BtnEdit
            // 
            BtnEdit.Location = new Point(3, 126);
            BtnEdit.Name = "BtnEdit";
            BtnEdit.Size = new Size(45, 23);
            BtnEdit.TabIndex = 26;
            BtnEdit.Text = "Edit";
            BtnEdit.UseVisualStyleBackColor = true;
            BtnEdit.Click += BtnEdit_Click;
            // 
            // BtnCalibrateMaint
            // 
            BtnCalibrateMaint.Location = new Point(136, 126);
            BtnCalibrateMaint.Name = "BtnCalibrateMaint";
            BtnCalibrateMaint.Size = new Size(57, 23);
            BtnCalibrateMaint.TabIndex = 25;
            BtnCalibrateMaint.Text = "Cal. M.";
            BtnCalibrateMaint.UseVisualStyleBackColor = true;
            BtnCalibrateMaint.Click += BtnCalibrateMaint_Click;
            // 
            // LblScanEndData
            // 
            LblScanEndData.AutoSize = true;
            LblScanEndData.Location = new Point(227, 78);
            LblScanEndData.Name = "LblScanEndData";
            LblScanEndData.Size = new Size(25, 15);
            LblScanEndData.TabIndex = 24;
            LblScanEndData.Text = "n/a";
            // 
            // LblScanEnd
            // 
            LblScanEnd.AutoSize = true;
            LblScanEnd.Location = new Point(172, 78);
            LblScanEnd.Name = "LblScanEnd";
            LblScanEnd.Size = new Size(58, 15);
            LblScanEnd.TabIndex = 23;
            LblScanEnd.Text = "Scan End:";
            // 
            // LblHMotorPolarityData
            // 
            LblHMotorPolarityData.AutoSize = true;
            LblHMotorPolarityData.Location = new Point(120, 18);
            LblHMotorPolarityData.Name = "LblHMotorPolarityData";
            LblHMotorPolarityData.Size = new Size(25, 15);
            LblHMotorPolarityData.TabIndex = 22;
            LblHMotorPolarityData.Text = "n/a";
            // 
            // LblHMotorPolarity
            // 
            LblHMotorPolarity.AutoSize = true;
            LblHMotorPolarity.Location = new Point(18, 18);
            LblHMotorPolarity.Name = "LblHMotorPolarity";
            LblHMotorPolarity.Size = new Size(100, 15);
            LblHMotorPolarity.TabIndex = 21;
            LblHMotorPolarity.Text = "H-Motor Polarity:";
            // 
            // BtnCalibrate
            // 
            BtnCalibrate.Location = new Point(69, 126);
            BtnCalibrate.Name = "BtnCalibrate";
            BtnCalibrate.Size = new Size(62, 23);
            BtnCalibrate.TabIndex = 17;
            BtnCalibrate.Text = "Cal. 1st";
            BtnCalibrate.UseVisualStyleBackColor = true;
            BtnCalibrate.Click += BtnCalibrate_Click;
            // 
            // BtnCalRefresh
            // 
            BtnCalRefresh.Location = new Point(209, 126);
            BtnCalRefresh.Name = "BtnCalRefresh";
            BtnCalRefresh.Size = new Size(60, 23);
            BtnCalRefresh.TabIndex = 16;
            BtnCalRefresh.Text = "Refresh";
            BtnCalRefresh.UseVisualStyleBackColor = true;
            BtnCalRefresh.Click += BtnCalRefresh_Click;
            // 
            // LblCal12InData
            // 
            LblCal12InData.AutoSize = true;
            LblCal12InData.Location = new Point(227, 63);
            LblCal12InData.Name = "LblCal12InData";
            LblCal12InData.Size = new Size(25, 15);
            LblCal12InData.TabIndex = 15;
            LblCal12InData.Text = "n/a";
            // 
            // LblCal10InData
            // 
            LblCal10InData.AutoSize = true;
            LblCal10InData.Location = new Point(227, 48);
            LblCal10InData.Name = "LblCal10InData";
            LblCal10InData.Size = new Size(25, 15);
            LblCal10InData.TabIndex = 14;
            LblCal10InData.Text = "n/a";
            // 
            // LblCal7InData
            // 
            LblCal7InData.AutoSize = true;
            LblCal7InData.Location = new Point(227, 33);
            LblCal7InData.Name = "LblCal7InData";
            LblCal7InData.Size = new Size(25, 15);
            LblCal7InData.TabIndex = 13;
            LblCal7InData.Text = "n/a";
            // 
            // LblCal12In
            // 
            LblCal12In.AutoSize = true;
            LblCal12In.Location = new Point(203, 63);
            LblCal12In.Name = "LblCal12In";
            LblCal12In.Size = new Size(27, 15);
            LblCal12In.TabIndex = 12;
            LblCal12In.Text = "12\":";
            // 
            // LblCal10In
            // 
            LblCal10In.AutoSize = true;
            LblCal10In.Location = new Point(203, 48);
            LblCal10In.Name = "LblCal10In";
            LblCal10In.Size = new Size(27, 15);
            LblCal10In.TabIndex = 11;
            LblCal10In.Text = "10\":";
            // 
            // LblCal7In
            // 
            LblCal7In.AutoSize = true;
            LblCal7In.Location = new Point(209, 33);
            LblCal7In.Name = "LblCal7In";
            LblCal7In.Size = new Size(21, 15);
            LblCal7In.TabIndex = 10;
            LblCal7In.Text = "7\":";
            // 
            // LblHomeData
            // 
            LblHomeData.AutoSize = true;
            LblHomeData.Location = new Point(227, 18);
            LblHomeData.Name = "LblHomeData";
            LblHomeData.Size = new Size(25, 15);
            LblHomeData.TabIndex = 9;
            LblHomeData.Text = "n/a";
            // 
            // LblLowerLimitData
            // 
            LblLowerLimitData.AutoSize = true;
            LblLowerLimitData.Location = new Point(120, 78);
            LblLowerLimitData.Name = "LblLowerLimitData";
            LblLowerLimitData.Size = new Size(25, 15);
            LblLowerLimitData.TabIndex = 8;
            LblLowerLimitData.Text = "n/a";
            // 
            // LblUpperLimitData
            // 
            LblUpperLimitData.AutoSize = true;
            LblUpperLimitData.Location = new Point(120, 63);
            LblUpperLimitData.Name = "LblUpperLimitData";
            LblUpperLimitData.Size = new Size(25, 15);
            LblUpperLimitData.TabIndex = 7;
            LblUpperLimitData.Text = "n/a";
            // 
            // LblHome
            // 
            LblHome.AutoSize = true;
            LblHome.Location = new Point(187, 18);
            LblHome.Name = "LblHome";
            LblHome.Size = new Size(43, 15);
            LblHome.TabIndex = 6;
            LblHome.Text = "Home:";
            // 
            // LblLowerLimit
            // 
            LblLowerLimit.AutoSize = true;
            LblLowerLimit.Location = new Point(46, 78);
            LblLowerLimit.Name = "LblLowerLimit";
            LblLowerLimit.Size = new Size(72, 15);
            LblLowerLimit.TabIndex = 5;
            LblLowerLimit.Text = "Lower Limit:";
            // 
            // LblUpperLimit
            // 
            LblUpperLimit.AutoSize = true;
            LblUpperLimit.Location = new Point(46, 63);
            LblUpperLimit.Name = "LblUpperLimit";
            LblUpperLimit.Size = new Size(72, 15);
            LblUpperLimit.TabIndex = 4;
            LblUpperLimit.Text = "Upper Limit:";
            // 
            // LblVPolarityData
            // 
            LblVPolarityData.AutoSize = true;
            LblVPolarityData.Location = new Point(120, 48);
            LblVPolarityData.Name = "LblVPolarityData";
            LblVPolarityData.Size = new Size(25, 15);
            LblVPolarityData.TabIndex = 3;
            LblVPolarityData.Text = "n/a";
            // 
            // LblVPolarity
            // 
            LblVPolarity.AutoSize = true;
            LblVPolarity.Location = new Point(56, 48);
            LblVPolarity.Name = "LblVPolarity";
            LblVPolarity.Size = new Size(62, 15);
            LblVPolarity.TabIndex = 2;
            LblVPolarity.Text = "V-Polarity:";
            // 
            // LblHPolarityData
            // 
            LblHPolarityData.AutoSize = true;
            LblHPolarityData.Location = new Point(120, 33);
            LblHPolarityData.Name = "LblHPolarityData";
            LblHPolarityData.Size = new Size(25, 15);
            LblHPolarityData.TabIndex = 1;
            LblHPolarityData.Text = "n/a";
            // 
            // LblHPolarity
            // 
            LblHPolarity.AutoSize = true;
            LblHPolarity.Location = new Point(54, 33);
            LblHPolarity.Name = "LblHPolarity";
            LblHPolarity.Size = new Size(64, 15);
            LblHPolarity.TabIndex = 0;
            LblHPolarity.Text = "H-Polarity:";
            // 
            // GrpManualMovement
            // 
            GrpManualMovement.Controls.Add(BtnHomeClutch);
            GrpManualMovement.Controls.Add(BtnStepCounterClockwise);
            GrpManualMovement.Controls.Add(BtnStepClockwise);
            GrpManualMovement.Controls.Add(BtnToggleClutch);
            GrpManualMovement.Location = new Point(6, 138);
            GrpManualMovement.Name = "GrpManualMovement";
            GrpManualMovement.Size = new Size(172, 114);
            GrpManualMovement.TabIndex = 6;
            GrpManualMovement.TabStop = false;
            GrpManualMovement.Text = "Manual Azimuth Movement";
            // 
            // BtnHomeClutch
            // 
            BtnHomeClutch.Location = new Point(6, 19);
            BtnHomeClutch.Name = "BtnHomeClutch";
            BtnHomeClutch.Size = new Size(160, 28);
            BtnHomeClutch.TabIndex = 3;
            BtnHomeClutch.Text = "Home Clutch";
            BtnHomeClutch.UseVisualStyleBackColor = true;
            BtnHomeClutch.Click += BtnHomeClutch_Click;
            // 
            // BtnStepCounterClockwise
            // 
            BtnStepCounterClockwise.Location = new Point(97, 79);
            BtnStepCounterClockwise.Name = "BtnStepCounterClockwise";
            BtnStepCounterClockwise.Size = new Size(69, 27);
            BtnStepCounterClockwise.TabIndex = 2;
            BtnStepCounterClockwise.Text = "Step CCW";
            BtnStepCounterClockwise.UseVisualStyleBackColor = true;
            BtnStepCounterClockwise.Click += BtnStepCounterClockwise_Click;
            // 
            // BtnStepClockwise
            // 
            BtnStepClockwise.Location = new Point(6, 78);
            BtnStepClockwise.Name = "BtnStepClockwise";
            BtnStepClockwise.Size = new Size(69, 28);
            BtnStepClockwise.TabIndex = 1;
            BtnStepClockwise.Text = "Step CW";
            BtnStepClockwise.UseVisualStyleBackColor = true;
            BtnStepClockwise.Click += BtnStepClockwise_Click;
            // 
            // BtnToggleClutch
            // 
            BtnToggleClutch.Location = new Point(6, 49);
            BtnToggleClutch.Name = "BtnToggleClutch";
            BtnToggleClutch.Size = new Size(160, 28);
            BtnToggleClutch.TabIndex = 0;
            BtnToggleClutch.Text = "Toggle Clutch";
            BtnToggleClutch.UseVisualStyleBackColor = true;
            BtnToggleClutch.Click += BtnToggleClutch_Click;
            // 
            // GrpVerticalManualMovement
            // 
            GrpVerticalManualMovement.Controls.Add(BtnStepDown);
            GrpVerticalManualMovement.Controls.Add(BtnStepUp);
            GrpVerticalManualMovement.Location = new Point(6, 258);
            GrpVerticalManualMovement.Name = "GrpVerticalManualMovement";
            GrpVerticalManualMovement.Size = new Size(172, 70);
            GrpVerticalManualMovement.TabIndex = 7;
            GrpVerticalManualMovement.TabStop = false;
            GrpVerticalManualMovement.Text = "Manual Vertical Movement";
            // 
            // BtnStepDown
            // 
            BtnStepDown.Location = new Point(97, 22);
            BtnStepDown.Name = "BtnStepDown";
            BtnStepDown.Size = new Size(69, 42);
            BtnStepDown.TabIndex = 2;
            BtnStepDown.Text = "Step Down";
            BtnStepDown.UseVisualStyleBackColor = true;
            BtnStepDown.Click += BtnStepDown_Click;
            // 
            // BtnStepUp
            // 
            BtnStepUp.Location = new Point(6, 22);
            BtnStepUp.Name = "BtnStepUp";
            BtnStepUp.Size = new Size(69, 42);
            BtnStepUp.TabIndex = 1;
            BtnStepUp.Text = "Step Up";
            BtnStepUp.UseVisualStyleBackColor = true;
            BtnStepUp.Click += BtnStepUp_Click;
            // 
            // GrpAdvancedVerticalMovement
            // 
            GrpAdvancedVerticalMovement.Controls.Add(NumVerticalMoveToPositionInput);
            GrpAdvancedVerticalMovement.Controls.Add(NumVerticalMoveNStepsInput);
            GrpAdvancedVerticalMovement.Controls.Add(LblVerticalMoveToPosition);
            GrpAdvancedVerticalMovement.Controls.Add(LblVerticalMoveNSteps);
            GrpAdvancedVerticalMovement.Controls.Add(BtnVerticalMoveToPositionSend);
            GrpAdvancedVerticalMovement.Controls.Add(BtnVerticalMoveNStepsSend);
            GrpAdvancedVerticalMovement.Controls.Add(LblVerticalAdvSpeedData);
            GrpAdvancedVerticalMovement.Controls.Add(LblVerticalAdvSpeed);
            GrpAdvancedVerticalMovement.Controls.Add(TrkVerticalAdvMovementSpeed);
            GrpAdvancedVerticalMovement.Location = new Point(184, 276);
            GrpAdvancedVerticalMovement.Name = "GrpAdvancedVerticalMovement";
            GrpAdvancedVerticalMovement.Size = new Size(275, 112);
            GrpAdvancedVerticalMovement.TabIndex = 13;
            GrpAdvancedVerticalMovement.TabStop = false;
            GrpAdvancedVerticalMovement.Text = "Advanced Vertical Movement";
            // 
            // NumVerticalMoveToPositionInput
            // 
            NumVerticalMoveToPositionInput.Location = new Point(197, 83);
            NumVerticalMoveToPositionInput.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            NumVerticalMoveToPositionInput.Name = "NumVerticalMoveToPositionInput";
            NumVerticalMoveToPositionInput.Size = new Size(72, 23);
            NumVerticalMoveToPositionInput.TabIndex = 10;
            // 
            // NumVerticalMoveNStepsInput
            // 
            NumVerticalMoveNStepsInput.Location = new Point(6, 82);
            NumVerticalMoveNStepsInput.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            NumVerticalMoveNStepsInput.Minimum = new decimal(new int[] { 400, 0, 0, int.MinValue });
            NumVerticalMoveNStepsInput.Name = "NumVerticalMoveNStepsInput";
            NumVerticalMoveNStepsInput.Size = new Size(72, 23);
            NumVerticalMoveNStepsInput.TabIndex = 9;
            // 
            // LblVerticalMoveToPosition
            // 
            LblVerticalMoveToPosition.AutoSize = true;
            LblVerticalMoveToPosition.Location = new Point(163, 65);
            LblVerticalMoveToPosition.Name = "LblVerticalMoveToPosition";
            LblVerticalMoveToPosition.Size = new Size(99, 15);
            LblVerticalMoveToPosition.TabIndex = 8;
            LblVerticalMoveToPosition.Text = "Move To Position";
            // 
            // LblVerticalMoveNSteps
            // 
            LblVerticalMoveNSteps.AutoSize = true;
            LblVerticalMoveNSteps.Location = new Point(5, 65);
            LblVerticalMoveNSteps.Name = "LblVerticalMoveNSteps";
            LblVerticalMoveNSteps.Size = new Size(80, 15);
            LblVerticalMoveNSteps.TabIndex = 7;
            LblVerticalMoveNSteps.Text = "Move N Steps";
            // 
            // BtnVerticalMoveToPositionSend
            // 
            BtnVerticalMoveToPositionSend.Location = new Point(146, 83);
            BtnVerticalMoveToPositionSend.Name = "BtnVerticalMoveToPositionSend";
            BtnVerticalMoveToPositionSend.Size = new Size(47, 23);
            BtnVerticalMoveToPositionSend.TabIndex = 6;
            BtnVerticalMoveToPositionSend.Text = "Send";
            BtnVerticalMoveToPositionSend.UseVisualStyleBackColor = true;
            BtnVerticalMoveToPositionSend.Click += BtnVerticalMoveToPositionSend_Click;
            // 
            // BtnVerticalMoveNStepsSend
            // 
            BtnVerticalMoveNStepsSend.Location = new Point(84, 83);
            BtnVerticalMoveNStepsSend.Name = "BtnVerticalMoveNStepsSend";
            BtnVerticalMoveNStepsSend.Size = new Size(47, 23);
            BtnVerticalMoveNStepsSend.TabIndex = 5;
            BtnVerticalMoveNStepsSend.Text = "Send";
            BtnVerticalMoveNStepsSend.UseVisualStyleBackColor = true;
            BtnVerticalMoveNStepsSend.Click += BtnVerticalMoveNStepsSend_Click;
            // 
            // LblVerticalAdvSpeedData
            // 
            LblVerticalAdvSpeedData.AutoSize = true;
            LblVerticalAdvSpeedData.Location = new Point(50, 49);
            LblVerticalAdvSpeedData.Name = "LblVerticalAdvSpeedData";
            LblVerticalAdvSpeedData.Size = new Size(19, 15);
            LblVerticalAdvSpeedData.TabIndex = 2;
            LblVerticalAdvSpeedData.Text = "14";
            // 
            // LblVerticalAdvSpeed
            // 
            LblVerticalAdvSpeed.AutoSize = true;
            LblVerticalAdvSpeed.Location = new Point(6, 49);
            LblVerticalAdvSpeed.Name = "LblVerticalAdvSpeed";
            LblVerticalAdvSpeed.Size = new Size(42, 15);
            LblVerticalAdvSpeed.TabIndex = 1;
            LblVerticalAdvSpeed.Text = "Speed:";
            // 
            // TrkVerticalAdvMovementSpeed
            // 
            TrkVerticalAdvMovementSpeed.Location = new Point(6, 19);
            TrkVerticalAdvMovementSpeed.Maximum = 14;
            TrkVerticalAdvMovementSpeed.Minimum = 1;
            TrkVerticalAdvMovementSpeed.Name = "TrkVerticalAdvMovementSpeed";
            TrkVerticalAdvMovementSpeed.Size = new Size(266, 45);
            TrkVerticalAdvMovementSpeed.TabIndex = 0;
            TrkVerticalAdvMovementSpeed.Value = 14;
            TrkVerticalAdvMovementSpeed.Scroll += TrkVerticalAdvMovementSpeed_Scroll;
            // 
            // GrpAdvancedMovement
            // 
            GrpAdvancedMovement.Controls.Add(LblTolerance);
            GrpAdvancedMovement.Controls.Add(NumAdvancedMTPTolerance);
            GrpAdvancedMovement.Controls.Add(NumMoveToPositionInput);
            GrpAdvancedMovement.Controls.Add(NumMoveNStepsInput);
            GrpAdvancedMovement.Controls.Add(LblMoveToPosition);
            GrpAdvancedMovement.Controls.Add(LblMoveNSteps);
            GrpAdvancedMovement.Controls.Add(BtnMoveToPositionSend);
            GrpAdvancedMovement.Controls.Add(BtnMoveNStepsSend);
            GrpAdvancedMovement.Controls.Add(LblAdvSpeedData);
            GrpAdvancedMovement.Controls.Add(LblAdvSpeed);
            GrpAdvancedMovement.Controls.Add(TrkAdvMovementSpeed);
            GrpAdvancedMovement.Location = new Point(184, 138);
            GrpAdvancedMovement.Name = "GrpAdvancedMovement";
            GrpAdvancedMovement.Size = new Size(275, 132);
            GrpAdvancedMovement.TabIndex = 7;
            GrpAdvancedMovement.TabStop = false;
            GrpAdvancedMovement.Text = "Advanced Azimuth Movement";
            // 
            // LblTolerance
            // 
            LblTolerance.AutoSize = true;
            LblTolerance.Location = new Point(127, 86);
            LblTolerance.Name = "LblTolerance";
            LblTolerance.Size = new Size(61, 15);
            LblTolerance.TabIndex = 12;
            LblTolerance.Text = "Tolerance:";
            // 
            // NumAdvancedMTPTolerance
            // 
            NumAdvancedMTPTolerance.Location = new Point(197, 83);
            NumAdvancedMTPTolerance.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            NumAdvancedMTPTolerance.Name = "NumAdvancedMTPTolerance";
            NumAdvancedMTPTolerance.Size = new Size(72, 23);
            NumAdvancedMTPTolerance.TabIndex = 11;
            // 
            // NumMoveToPositionInput
            // 
            NumMoveToPositionInput.Location = new Point(197, 104);
            NumMoveToPositionInput.Maximum = new decimal(new int[] { 16383, 0, 0, 0 });
            NumMoveToPositionInput.Name = "NumMoveToPositionInput";
            NumMoveToPositionInput.Size = new Size(72, 23);
            NumMoveToPositionInput.TabIndex = 10;
            // 
            // NumMoveNStepsInput
            // 
            NumMoveNStepsInput.Location = new Point(6, 103);
            NumMoveNStepsInput.Maximum = new decimal(new int[] { 16000, 0, 0, 0 });
            NumMoveNStepsInput.Minimum = new decimal(new int[] { 16000, 0, 0, int.MinValue });
            NumMoveNStepsInput.Name = "NumMoveNStepsInput";
            NumMoveNStepsInput.Size = new Size(72, 23);
            NumMoveNStepsInput.TabIndex = 9;
            // 
            // LblMoveToPosition
            // 
            LblMoveToPosition.AutoSize = true;
            LblMoveToPosition.Location = new Point(163, 65);
            LblMoveToPosition.Name = "LblMoveToPosition";
            LblMoveToPosition.Size = new Size(99, 15);
            LblMoveToPosition.TabIndex = 8;
            LblMoveToPosition.Text = "Move To Position";
            // 
            // LblMoveNSteps
            // 
            LblMoveNSteps.AutoSize = true;
            LblMoveNSteps.Location = new Point(5, 65);
            LblMoveNSteps.Name = "LblMoveNSteps";
            LblMoveNSteps.Size = new Size(80, 15);
            LblMoveNSteps.TabIndex = 7;
            LblMoveNSteps.Text = "Move N Steps";
            // 
            // BtnMoveToPositionSend
            // 
            BtnMoveToPositionSend.Location = new Point(146, 104);
            BtnMoveToPositionSend.Name = "BtnMoveToPositionSend";
            BtnMoveToPositionSend.Size = new Size(47, 23);
            BtnMoveToPositionSend.TabIndex = 6;
            BtnMoveToPositionSend.Text = "Send";
            BtnMoveToPositionSend.UseVisualStyleBackColor = true;
            BtnMoveToPositionSend.Click += BtnMoveToPositionSend_Click;
            // 
            // BtnMoveNStepsSend
            // 
            BtnMoveNStepsSend.Location = new Point(84, 104);
            BtnMoveNStepsSend.Name = "BtnMoveNStepsSend";
            BtnMoveNStepsSend.Size = new Size(47, 23);
            BtnMoveNStepsSend.TabIndex = 5;
            BtnMoveNStepsSend.Text = "Send";
            BtnMoveNStepsSend.UseVisualStyleBackColor = true;
            BtnMoveNStepsSend.Click += BtnMoveNStepsSend_Click;
            // 
            // LblAdvSpeedData
            // 
            LblAdvSpeedData.AutoSize = true;
            LblAdvSpeedData.Location = new Point(50, 49);
            LblAdvSpeedData.Name = "LblAdvSpeedData";
            LblAdvSpeedData.Size = new Size(19, 15);
            LblAdvSpeedData.TabIndex = 2;
            LblAdvSpeedData.Text = "25";
            // 
            // LblAdvSpeed
            // 
            LblAdvSpeed.AutoSize = true;
            LblAdvSpeed.Location = new Point(6, 49);
            LblAdvSpeed.Name = "LblAdvSpeed";
            LblAdvSpeed.Size = new Size(42, 15);
            LblAdvSpeed.TabIndex = 1;
            LblAdvSpeed.Text = "Speed:";
            // 
            // TrkAdvMovementSpeed
            // 
            TrkAdvMovementSpeed.Location = new Point(6, 19);
            TrkAdvMovementSpeed.Maximum = 50;
            TrkAdvMovementSpeed.Minimum = 1;
            TrkAdvMovementSpeed.Name = "TrkAdvMovementSpeed";
            TrkAdvMovementSpeed.Size = new Size(266, 45);
            TrkAdvMovementSpeed.TabIndex = 0;
            TrkAdvMovementSpeed.Value = 25;
            TrkAdvMovementSpeed.Scroll += TrkAdvMovementSpeed_Scroll;
            // 
            // GrpCurrentCommand
            // 
            GrpCurrentCommand.Controls.Add(BtnAdvancedEStop);
            GrpCurrentCommand.Controls.Add(LblCurrCommandStatusData);
            GrpCurrentCommand.Controls.Add(LblCurrSubCommandData);
            GrpCurrentCommand.Controls.Add(LblCurrCommandData);
            GrpCurrentCommand.Controls.Add(LblCommandStatus);
            GrpCurrentCommand.Controls.Add(LblSubCommand);
            GrpCurrentCommand.Controls.Add(LblCurrCommand);
            GrpCurrentCommand.Location = new Point(465, 138);
            GrpCurrentCommand.Name = "GrpCurrentCommand";
            GrpCurrentCommand.Size = new Size(288, 132);
            GrpCurrentCommand.TabIndex = 5;
            GrpCurrentCommand.TabStop = false;
            GrpCurrentCommand.Text = "Current Command";
            // 
            // BtnAdvancedEStop
            // 
            BtnAdvancedEStop.BackColor = Color.FromArgb(237, 44, 44);
            BtnAdvancedEStop.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnAdvancedEStop.ForeColor = Color.White;
            BtnAdvancedEStop.Location = new Point(6, 73);
            BtnAdvancedEStop.Name = "BtnAdvancedEStop";
            BtnAdvancedEStop.Size = new Size(273, 50);
            BtnAdvancedEStop.TabIndex = 12;
            BtnAdvancedEStop.Text = "■";
            BtnAdvancedEStop.UseVisualStyleBackColor = false;
            BtnAdvancedEStop.Click += BtnCancelCommand_Click_1;
            // 
            // LblCurrCommandStatusData
            // 
            LblCurrCommandStatusData.AutoSize = true;
            LblCurrCommandStatusData.Location = new Point(91, 59);
            LblCurrCommandStatusData.Name = "LblCurrCommandStatusData";
            LblCurrCommandStatusData.Size = new Size(46, 15);
            LblCurrCommandStatusData.TabIndex = 5;
            LblCurrCommandStatusData.Text = "[status]";
            // 
            // LblCurrSubCommandData
            // 
            LblCurrSubCommandData.AutoSize = true;
            LblCurrSubCommandData.Location = new Point(91, 41);
            LblCurrSubCommandData.Name = "LblCurrSubCommandData";
            LblCurrSubCommandData.Size = new Size(89, 15);
            LblCurrSubCommandData.TabIndex = 4;
            LblCurrSubCommandData.Text = "[subcommand]";
            // 
            // LblCurrCommandData
            // 
            LblCurrCommandData.AutoSize = true;
            LblCurrCommandData.Location = new Point(91, 23);
            LblCurrCommandData.Name = "LblCurrCommandData";
            LblCurrCommandData.Size = new Size(70, 15);
            LblCurrCommandData.TabIndex = 3;
            LblCurrCommandData.Text = "[command]";
            // 
            // LblCommandStatus
            // 
            LblCommandStatus.AutoSize = true;
            LblCommandStatus.Location = new Point(45, 59);
            LblCommandStatus.Name = "LblCommandStatus";
            LblCommandStatus.Size = new Size(42, 15);
            LblCommandStatus.TabIndex = 2;
            LblCommandStatus.Text = "Status:";
            // 
            // LblSubCommand
            // 
            LblSubCommand.AutoSize = true;
            LblSubCommand.Location = new Point(0, 41);
            LblSubCommand.Name = "LblSubCommand";
            LblSubCommand.Size = new Size(87, 15);
            LblSubCommand.TabIndex = 1;
            LblSubCommand.Text = "SubCommand:";
            // 
            // LblCurrCommand
            // 
            LblCurrCommand.AutoSize = true;
            LblCurrCommand.Location = new Point(20, 23);
            LblCurrCommand.Name = "LblCurrCommand";
            LblCurrCommand.Size = new Size(67, 15);
            LblCurrCommand.TabIndex = 0;
            LblCurrCommand.Text = "Command:";
            // 
            // GrpPosition
            // 
            GrpPosition.Controls.Add(LblActualHorizontalPositionData);
            GrpPosition.Controls.Add(LblActualHorizontalPosition);
            GrpPosition.Controls.Add(LblClutchData);
            GrpPosition.Controls.Add(LblClutch);
            GrpPosition.Controls.Add(LblHomeStatusData);
            GrpPosition.Controls.Add(LblLiftStatusData);
            GrpPosition.Controls.Add(LblHorizontalPositionData);
            GrpPosition.Controls.Add(LblVerticalPositionData);
            GrpPosition.Controls.Add(LblHomeStatus);
            GrpPosition.Controls.Add(LblLiftStatus);
            GrpPosition.Controls.Add(LblHorizontalPosition);
            GrpPosition.Controls.Add(LblVerticalPosition);
            GrpPosition.Location = new Point(553, 6);
            GrpPosition.Name = "GrpPosition";
            GrpPosition.Size = new Size(200, 126);
            GrpPosition.TabIndex = 4;
            GrpPosition.TabStop = false;
            GrpPosition.Text = "Position";
            // 
            // LblActualHorizontalPositionData
            // 
            LblActualHorizontalPositionData.AutoSize = true;
            LblActualHorizontalPositionData.Location = new Point(91, 55);
            LblActualHorizontalPositionData.Name = "LblActualHorizontalPositionData";
            LblActualHorizontalPositionData.Size = new Size(41, 15);
            LblActualHorizontalPositionData.TabIndex = 11;
            LblActualHorizontalPositionData.Text = "[h act]";
            // 
            // LblActualHorizontalPosition
            // 
            LblActualHorizontalPosition.AutoSize = true;
            LblActualHorizontalPosition.Location = new Point(6, 55);
            LblActualHorizontalPosition.Name = "LblActualHorizontalPosition";
            LblActualHorizontalPosition.Size = new Size(84, 15);
            LblActualHorizontalPosition.TabIndex = 10;
            LblActualHorizontalPosition.Text = "Horizontal (A):";
            // 
            // LblClutchData
            // 
            LblClutchData.AutoSize = true;
            LblClutchData.Location = new Point(91, 105);
            LblClutchData.Name = "LblClutchData";
            LblClutchData.Size = new Size(82, 15);
            LblClutchData.TabIndex = 9;
            LblClutchData.Text = "[clutch status]";
            // 
            // LblClutch
            // 
            LblClutch.AutoSize = true;
            LblClutch.Location = new Point(34, 105);
            LblClutch.Name = "LblClutch";
            LblClutch.Size = new Size(57, 15);
            LblClutch.TabIndex = 8;
            LblClutch.Text = "H Clutch:";
            // 
            // LblHomeStatusData
            // 
            LblHomeStatusData.AutoSize = true;
            LblHomeStatusData.Location = new Point(91, 87);
            LblHomeStatusData.Name = "LblHomeStatusData";
            LblHomeStatusData.Size = new Size(80, 15);
            LblHomeStatusData.TabIndex = 7;
            LblHomeStatusData.Text = "[home status]";
            // 
            // LblLiftStatusData
            // 
            LblLiftStatusData.AutoSize = true;
            LblLiftStatusData.Location = new Point(91, 72);
            LblLiftStatusData.Name = "LblLiftStatusData";
            LblLiftStatusData.Size = new Size(63, 15);
            LblLiftStatusData.TabIndex = 6;
            LblLiftStatusData.Text = "[lift status]";
            // 
            // LblHorizontalPositionData
            // 
            LblHorizontalPositionData.AutoSize = true;
            LblHorizontalPositionData.Location = new Point(91, 37);
            LblHorizontalPositionData.Name = "LblHorizontalPositionData";
            LblHorizontalPositionData.Size = new Size(54, 15);
            LblHorizontalPositionData.TabIndex = 5;
            LblHorizontalPositionData.Text = "[h norm]";
            // 
            // LblVerticalPositionData
            // 
            LblVerticalPositionData.AutoSize = true;
            LblVerticalPositionData.Location = new Point(91, 18);
            LblVerticalPositionData.Name = "LblVerticalPositionData";
            LblVerticalPositionData.Size = new Size(99, 15);
            LblVerticalPositionData.TabIndex = 4;
            LblVerticalPositionData.Text = "[vertical position]";
            // 
            // LblHomeStatus
            // 
            LblHomeStatus.AutoSize = true;
            LblHomeStatus.Location = new Point(48, 87);
            LblHomeStatus.Name = "LblHomeStatus";
            LblHomeStatus.Size = new Size(43, 15);
            LblHomeStatus.TabIndex = 3;
            LblHomeStatus.Text = "Home:";
            // 
            // LblLiftStatus
            // 
            LblLiftStatus.AutoSize = true;
            LblLiftStatus.Location = new Point(64, 72);
            LblLiftStatus.Name = "LblLiftStatus";
            LblLiftStatus.Size = new Size(27, 15);
            LblLiftStatus.TabIndex = 2;
            LblLiftStatus.Text = "Lift:";
            // 
            // LblHorizontalPosition
            // 
            LblHorizontalPosition.AutoSize = true;
            LblHorizontalPosition.Location = new Point(6, 37);
            LblHorizontalPosition.Name = "LblHorizontalPosition";
            LblHorizontalPosition.Size = new Size(85, 15);
            LblHorizontalPosition.TabIndex = 1;
            LblHorizontalPosition.Text = "Horizontal (N):";
            // 
            // LblVerticalPosition
            // 
            LblVerticalPosition.AutoSize = true;
            LblVerticalPosition.Location = new Point(43, 18);
            LblVerticalPosition.Name = "LblVerticalPosition";
            LblVerticalPosition.Size = new Size(48, 15);
            LblVerticalPosition.TabIndex = 0;
            LblVerticalPosition.Text = "Vertical:";
            // 
            // GrpStatistics
            // 
            GrpStatistics.Controls.Add(LblUpTimeData);
            GrpStatistics.Controls.Add(LblUpTime);
            GrpStatistics.Location = new Point(465, 276);
            GrpStatistics.Name = "GrpStatistics";
            GrpStatistics.Size = new Size(288, 273);
            GrpStatistics.TabIndex = 3;
            GrpStatistics.TabStop = false;
            GrpStatistics.Text = "Statistics";
            // 
            // LblUpTimeData
            // 
            LblUpTimeData.AutoSize = true;
            LblUpTimeData.Location = new Point(66, 18);
            LblUpTimeData.Name = "LblUpTimeData";
            LblUpTimeData.Size = new Size(56, 15);
            LblUpTimeData.TabIndex = 1;
            LblUpTimeData.Text = "[up time]";
            // 
            // LblUpTime
            // 
            LblUpTime.AutoSize = true;
            LblUpTime.Location = new Point(6, 18);
            LblUpTime.Name = "LblUpTime";
            LblUpTime.Size = new Size(55, 15);
            LblUpTime.TabIndex = 0;
            LblUpTime.Text = "Up Time:";
            // 
            // GrpSimpleCommands
            // 
            GrpSimpleCommands.Controls.Add(BtnRotateSpeed);
            GrpSimpleCommands.Controls.Add(btnRotateSize);
            GrpSimpleCommands.Controls.Add(BtnPause);
            GrpSimpleCommands.Controls.Add(BtnPlay);
            GrpSimpleCommands.Location = new Point(6, 6);
            GrpSimpleCommands.Name = "GrpSimpleCommands";
            GrpSimpleCommands.Size = new Size(202, 126);
            GrpSimpleCommands.TabIndex = 2;
            GrpSimpleCommands.TabStop = false;
            GrpSimpleCommands.Text = "Simple Commands";
            // 
            // BtnRotateSpeed
            // 
            BtnRotateSpeed.Location = new Point(103, 19);
            BtnRotateSpeed.Name = "BtnRotateSpeed";
            BtnRotateSpeed.Size = new Size(93, 47);
            BtnRotateSpeed.TabIndex = 3;
            BtnRotateSpeed.Text = "Rotate Speed";
            BtnRotateSpeed.UseVisualStyleBackColor = true;
            BtnRotateSpeed.Click += BtnRotateSpeed_Click;
            // 
            // btnRotateSize
            // 
            btnRotateSize.Location = new Point(103, 73);
            btnRotateSize.Name = "btnRotateSize";
            btnRotateSize.Size = new Size(93, 47);
            btnRotateSize.TabIndex = 2;
            btnRotateSize.Text = "Rotate Size";
            btnRotateSize.UseVisualStyleBackColor = true;
            btnRotateSize.Click += btnRotateSize_Click;
            // 
            // BtnPause
            // 
            BtnPause.Location = new Point(6, 72);
            BtnPause.Name = "BtnPause";
            BtnPause.Size = new Size(93, 48);
            BtnPause.TabIndex = 1;
            BtnPause.Text = "Pause";
            BtnPause.UseVisualStyleBackColor = true;
            BtnPause.Click += BtnPause_Click;
            // 
            // BtnPlay
            // 
            BtnPlay.Location = new Point(6, 18);
            BtnPlay.Name = "BtnPlay";
            BtnPlay.Size = new Size(93, 48);
            BtnPlay.TabIndex = 0;
            BtnPlay.Text = "Play";
            BtnPlay.UseVisualStyleBackColor = true;
            BtnPlay.Click += BtnPlay_Click;
            // 
            // GrpSizeGroup
            // 
            GrpSizeGroup.Controls.Add(RadSizeAuto);
            GrpSizeGroup.Controls.Add(RadSize12In);
            GrpSizeGroup.Controls.Add(RadSize10In);
            GrpSizeGroup.Controls.Add(RadSize7In);
            GrpSizeGroup.Location = new Point(214, 6);
            GrpSizeGroup.Name = "GrpSizeGroup";
            GrpSizeGroup.Size = new Size(125, 126);
            GrpSizeGroup.TabIndex = 1;
            GrpSizeGroup.TabStop = false;
            GrpSizeGroup.Text = "Size";
            // 
            // RadSizeAuto
            // 
            RadSizeAuto.AutoSize = true;
            RadSizeAuto.Location = new Point(11, 97);
            RadSizeAuto.Name = "RadSizeAuto";
            RadSizeAuto.Size = new Size(81, 19);
            RadSizeAuto.TabIndex = 3;
            RadSizeAuto.TabStop = true;
            RadSizeAuto.Text = "Automatic";
            RadSizeAuto.UseVisualStyleBackColor = true;
            RadSizeAuto.Click += RadSizeAuto_Click;
            // 
            // RadSize12In
            // 
            RadSize12In.AutoSize = true;
            RadSize12In.Location = new Point(11, 72);
            RadSize12In.Name = "RadSize12In";
            RadSize12In.Size = new Size(42, 19);
            RadSize12In.TabIndex = 2;
            RadSize12In.TabStop = true;
            RadSize12In.Text = "12\"";
            RadSize12In.UseVisualStyleBackColor = true;
            RadSize12In.Click += RadSize12In_Click;
            // 
            // RadSize10In
            // 
            RadSize10In.AutoSize = true;
            RadSize10In.Location = new Point(11, 47);
            RadSize10In.Name = "RadSize10In";
            RadSize10In.Size = new Size(42, 19);
            RadSize10In.TabIndex = 1;
            RadSize10In.TabStop = true;
            RadSize10In.Text = "10\"";
            RadSize10In.UseVisualStyleBackColor = true;
            RadSize10In.Click += RadSize10In_Click;
            // 
            // RadSize7In
            // 
            RadSize7In.AutoSize = true;
            RadSize7In.Location = new Point(11, 22);
            RadSize7In.Name = "RadSize7In";
            RadSize7In.Size = new Size(36, 19);
            RadSize7In.TabIndex = 0;
            RadSize7In.TabStop = true;
            RadSize7In.Text = "7\"";
            RadSize7In.UseVisualStyleBackColor = true;
            RadSize7In.Click += RadSize7In_Click;
            // 
            // GrpSpeedGroup
            // 
            GrpSpeedGroup.Controls.Add(NumSpeed);
            GrpSpeedGroup.Controls.Add(LblActualSpeedData);
            GrpSpeedGroup.Controls.Add(LblTargetSpeedData);
            GrpSpeedGroup.Controls.Add(LblSpeedSettingData);
            GrpSpeedGroup.Controls.Add(BtnSubmitSpeed);
            GrpSpeedGroup.Controls.Add(LblNewSpeed);
            GrpSpeedGroup.Controls.Add(LblActualSpeed);
            GrpSpeedGroup.Controls.Add(LblTargetSpeed);
            GrpSpeedGroup.Controls.Add(LblSpeedSetting);
            GrpSpeedGroup.Location = new Point(345, 6);
            GrpSpeedGroup.Name = "GrpSpeedGroup";
            GrpSpeedGroup.Size = new Size(202, 126);
            GrpSpeedGroup.TabIndex = 0;
            GrpSpeedGroup.TabStop = false;
            GrpSpeedGroup.Text = "Speed";
            // 
            // NumSpeed
            // 
            NumSpeed.DecimalPlaces = 4;
            NumSpeed.Location = new Point(92, 73);
            NumSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NumSpeed.Name = "NumSpeed";
            NumSpeed.Size = new Size(104, 23);
            NumSpeed.TabIndex = 8;
            NumSpeed.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // LblActualSpeedData
            // 
            LblActualSpeedData.AutoSize = true;
            LblActualSpeedData.Location = new Point(92, 55);
            LblActualSpeedData.Name = "LblActualSpeedData";
            LblActualSpeedData.Size = new Size(81, 15);
            LblActualSpeedData.TabIndex = 2;
            LblActualSpeedData.Text = "[actual speed]";
            // 
            // LblTargetSpeedData
            // 
            LblTargetSpeedData.AutoSize = true;
            LblTargetSpeedData.Location = new Point(92, 37);
            LblTargetSpeedData.Name = "LblTargetSpeedData";
            LblTargetSpeedData.Size = new Size(80, 15);
            LblTargetSpeedData.TabIndex = 7;
            LblTargetSpeedData.Text = "[target speed]";
            // 
            // LblSpeedSettingData
            // 
            LblSpeedSettingData.AutoSize = true;
            LblSpeedSettingData.Location = new Point(92, 19);
            LblSpeedSettingData.Name = "LblSpeedSettingData";
            LblSpeedSettingData.Size = new Size(85, 15);
            LblSpeedSettingData.TabIndex = 6;
            LblSpeedSettingData.Text = "[speed setting]";
            // 
            // BtnSubmitSpeed
            // 
            BtnSubmitSpeed.Location = new Point(69, 97);
            BtnSubmitSpeed.Name = "BtnSubmitSpeed";
            BtnSubmitSpeed.Size = new Size(75, 23);
            BtnSubmitSpeed.TabIndex = 5;
            BtnSubmitSpeed.Text = "Save";
            BtnSubmitSpeed.UseVisualStyleBackColor = true;
            BtnSubmitSpeed.Click += BtnSubmitSpeed_Click;
            // 
            // LblNewSpeed
            // 
            LblNewSpeed.AutoSize = true;
            LblNewSpeed.Location = new Point(24, 76);
            LblNewSpeed.Name = "LblNewSpeed";
            LblNewSpeed.Size = new Size(69, 15);
            LblNewSpeed.TabIndex = 3;
            LblNewSpeed.Text = "New Speed:";
            // 
            // LblActualSpeed
            // 
            LblActualSpeed.AutoSize = true;
            LblActualSpeed.Location = new Point(14, 55);
            LblActualSpeed.Name = "LblActualSpeed";
            LblActualSpeed.Size = new Size(79, 15);
            LblActualSpeed.TabIndex = 2;
            LblActualSpeed.Text = "Actual Speed:";
            // 
            // LblTargetSpeed
            // 
            LblTargetSpeed.AutoSize = true;
            LblTargetSpeed.Location = new Point(15, 37);
            LblTargetSpeed.Name = "LblTargetSpeed";
            LblTargetSpeed.Size = new Size(78, 15);
            LblTargetSpeed.TabIndex = 1;
            LblTargetSpeed.Text = "Target Speed:";
            // 
            // LblSpeedSetting
            // 
            LblSpeedSetting.AutoSize = true;
            LblSpeedSetting.Location = new Point(11, 19);
            LblSpeedSetting.Name = "LblSpeedSetting";
            LblSpeedSetting.Size = new Size(82, 15);
            LblSpeedSetting.TabIndex = 0;
            LblSpeedSetting.Text = "Speed Setting:";
            // 
            // TabTrackSelect
            // 
            TabTrackSelect.Controls.Add(GrpTsNowPlaying);
            TabTrackSelect.Controls.Add(GrpPlaylist);
            TabTrackSelect.Controls.Add(GrpTsProfile);
            TabTrackSelect.Location = new Point(4, 24);
            TabTrackSelect.Name = "TabTrackSelect";
            TabTrackSelect.Size = new Size(761, 555);
            TabTrackSelect.TabIndex = 2;
            TabTrackSelect.Text = "Track Select";
            TabTrackSelect.UseVisualStyleBackColor = true;
            // 
            // GrpTsNowPlaying
            // 
            GrpTsNowPlaying.Controls.Add(ChkAutoPickup);
            GrpTsNowPlaying.Controls.Add(BtnTsPlayReturn);
            GrpTsNowPlaying.Controls.Add(BtnTsPause);
            GrpTsNowPlaying.Controls.Add(BtnSkipForward);
            GrpTsNowPlaying.Controls.Add(BtnTsSkipBackwards);
            GrpTsNowPlaying.Controls.Add(PrgTsPlaylistProgress);
            GrpTsNowPlaying.Controls.Add(LblTsPlaylistProgress);
            GrpTsNowPlaying.Controls.Add(PrgTsNowPlaying);
            GrpTsNowPlaying.Controls.Add(LblTsCurrentTrack);
            GrpTsNowPlaying.Location = new Point(3, 12);
            GrpTsNowPlaying.Name = "GrpTsNowPlaying";
            GrpTsNowPlaying.Size = new Size(755, 142);
            GrpTsNowPlaying.TabIndex = 4;
            GrpTsNowPlaying.TabStop = false;
            GrpTsNowPlaying.Text = "Control Panel";
            // 
            // ChkAutoPickup
            // 
            ChkAutoPickup.AutoSize = true;
            ChkAutoPickup.Location = new Point(158, 113);
            ChkAutoPickup.Name = "ChkAutoPickup";
            ChkAutoPickup.Size = new Size(90, 19);
            ChkAutoPickup.TabIndex = 8;
            ChkAutoPickup.Text = "Auto Return";
            ChkAutoPickup.UseVisualStyleBackColor = true;
            ChkAutoPickup.Click += ChkAutoPickup_Click;
            // 
            // BtnTsPlayReturn
            // 
            BtnTsPlayReturn.Location = new Point(6, 110);
            BtnTsPlayReturn.Name = "BtnTsPlayReturn";
            BtnTsPlayReturn.Size = new Size(85, 23);
            BtnTsPlayReturn.TabIndex = 7;
            BtnTsPlayReturn.Text = "Play/Return";
            BtnTsPlayReturn.UseVisualStyleBackColor = true;
            BtnTsPlayReturn.Click += BtnTsPlayReturn_Click;
            // 
            // BtnTsPause
            // 
            BtnTsPause.Location = new Point(97, 110);
            BtnTsPause.Name = "BtnTsPause";
            BtnTsPause.Size = new Size(55, 23);
            BtnTsPause.TabIndex = 6;
            BtnTsPause.Text = "Pause";
            BtnTsPause.UseVisualStyleBackColor = true;
            BtnTsPause.Click += BtnTsPause_Click;
            // 
            // BtnSkipForward
            // 
            BtnSkipForward.Location = new Point(651, 110);
            BtnSkipForward.Name = "BtnSkipForward";
            BtnSkipForward.Size = new Size(92, 23);
            BtnSkipForward.TabIndex = 5;
            BtnSkipForward.Text = "Skip Forward";
            BtnSkipForward.UseVisualStyleBackColor = true;
            BtnSkipForward.Click += BtnSkipForward_Click;
            // 
            // BtnTsSkipBackwards
            // 
            BtnTsSkipBackwards.Location = new Point(553, 110);
            BtnTsSkipBackwards.Name = "BtnTsSkipBackwards";
            BtnTsSkipBackwards.Size = new Size(92, 23);
            BtnTsSkipBackwards.TabIndex = 4;
            BtnTsSkipBackwards.Text = "Skip Backward";
            BtnTsSkipBackwards.UseVisualStyleBackColor = true;
            BtnTsSkipBackwards.Click += BtnTsSkipBackwards_Click;
            // 
            // PrgTsPlaylistProgress
            // 
            PrgTsPlaylistProgress.Location = new Point(6, 81);
            PrgTsPlaylistProgress.Name = "PrgTsPlaylistProgress";
            PrgTsPlaylistProgress.Size = new Size(743, 23);
            PrgTsPlaylistProgress.TabIndex = 3;
            // 
            // LblTsPlaylistProgress
            // 
            LblTsPlaylistProgress.AutoSize = true;
            LblTsPlaylistProgress.Location = new Point(6, 63);
            LblTsPlaylistProgress.Name = "LblTsPlaylistProgress";
            LblTsPlaylistProgress.Size = new Size(44, 15);
            LblTsPlaylistProgress.TabIndex = 2;
            LblTsPlaylistProgress.Text = "Playlist";
            // 
            // PrgTsNowPlaying
            // 
            PrgTsNowPlaying.Location = new Point(6, 37);
            PrgTsNowPlaying.Name = "PrgTsNowPlaying";
            PrgTsNowPlaying.Size = new Size(743, 23);
            PrgTsNowPlaying.TabIndex = 1;
            // 
            // LblTsCurrentTrack
            // 
            LblTsCurrentTrack.AutoSize = true;
            LblTsCurrentTrack.Location = new Point(6, 19);
            LblTsCurrentTrack.Name = "LblTsCurrentTrack";
            LblTsCurrentTrack.Size = new Size(85, 15);
            LblTsCurrentTrack.TabIndex = 0;
            LblTsCurrentTrack.Text = "- Not Playing -";
            // 
            // GrpPlaylist
            // 
            GrpPlaylist.Controls.Add(BtnSendAndScan);
            GrpPlaylist.Controls.Add(BtnClearPlaylist);
            GrpPlaylist.Controls.Add(DgvPlaylist);
            GrpPlaylist.Location = new Point(441, 160);
            GrpPlaylist.Name = "GrpPlaylist";
            GrpPlaylist.Size = new Size(317, 392);
            GrpPlaylist.TabIndex = 2;
            GrpPlaylist.TabStop = false;
            GrpPlaylist.Text = "Playlist";
            // 
            // BtnSendAndScan
            // 
            BtnSendAndScan.Enabled = false;
            BtnSendAndScan.Location = new Point(6, 363);
            BtnSendAndScan.Name = "BtnSendAndScan";
            BtnSendAndScan.Size = new Size(94, 23);
            BtnSendAndScan.TabIndex = 7;
            BtnSendAndScan.Text = "Send and Scan";
            BtnSendAndScan.UseVisualStyleBackColor = true;
            // 
            // BtnClearPlaylist
            // 
            BtnClearPlaylist.Location = new Point(268, 363);
            BtnClearPlaylist.Name = "BtnClearPlaylist";
            BtnClearPlaylist.Size = new Size(43, 23);
            BtnClearPlaylist.TabIndex = 6;
            BtnClearPlaylist.Text = "Clear";
            BtnClearPlaylist.UseVisualStyleBackColor = true;
            BtnClearPlaylist.Click += BtnClearPlaylist_Click;
            // 
            // DgvPlaylist
            // 
            DgvPlaylist.AllowUserToAddRows = false;
            DgvPlaylist.AllowUserToDeleteRows = false;
            DgvPlaylist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvPlaylist.Columns.AddRange(new DataGridViewColumn[] { CmnTsIndex, CmnTsPlaylistTrackNumber, CmnTsPlaylistName, CmnRemove });
            DgvPlaylist.Location = new Point(3, 19);
            DgvPlaylist.Name = "DgvPlaylist";
            DgvPlaylist.ReadOnly = true;
            DgvPlaylist.Size = new Size(308, 336);
            DgvPlaylist.TabIndex = 0;
            DgvPlaylist.CellContentClick += DgvPlaylist_CellContentClick;
            // 
            // CmnTsIndex
            // 
            CmnTsIndex.HeaderText = "Index";
            CmnTsIndex.Name = "CmnTsIndex";
            CmnTsIndex.ReadOnly = true;
            CmnTsIndex.SortMode = DataGridViewColumnSortMode.NotSortable;
            CmnTsIndex.Width = 50;
            // 
            // CmnTsPlaylistTrackNumber
            // 
            CmnTsPlaylistTrackNumber.HeaderText = "#";
            CmnTsPlaylistTrackNumber.Name = "CmnTsPlaylistTrackNumber";
            CmnTsPlaylistTrackNumber.ReadOnly = true;
            CmnTsPlaylistTrackNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
            CmnTsPlaylistTrackNumber.Width = 30;
            // 
            // CmnTsPlaylistName
            // 
            CmnTsPlaylistName.HeaderText = "Name";
            CmnTsPlaylistName.Name = "CmnTsPlaylistName";
            CmnTsPlaylistName.ReadOnly = true;
            CmnTsPlaylistName.SortMode = DataGridViewColumnSortMode.NotSortable;
            CmnTsPlaylistName.Width = 160;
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
            // GrpTsProfile
            // 
            GrpTsProfile.Controls.Add(BtnTsClearProfile);
            GrpTsProfile.Controls.Add(BtnTsAddAllToPlaylist);
            GrpTsProfile.Controls.Add(BtnTsExportProfile);
            GrpTsProfile.Controls.Add(BtnTsLoadProfile);
            GrpTsProfile.Controls.Add(BtnTsAddTrack);
            GrpTsProfile.Controls.Add(DgvProfile);
            GrpTsProfile.Location = new Point(3, 160);
            GrpTsProfile.Name = "GrpTsProfile";
            GrpTsProfile.Size = new Size(432, 392);
            GrpTsProfile.TabIndex = 1;
            GrpTsProfile.TabStop = false;
            GrpTsProfile.Text = "Record Profile";
            // 
            // BtnTsClearProfile
            // 
            BtnTsClearProfile.Location = new Point(379, 361);
            BtnTsClearProfile.Name = "BtnTsClearProfile";
            BtnTsClearProfile.Size = new Size(46, 25);
            BtnTsClearProfile.TabIndex = 6;
            BtnTsClearProfile.Text = "Clear";
            BtnTsClearProfile.UseVisualStyleBackColor = true;
            BtnTsClearProfile.Click += BtnTsClearProfile_Click;
            // 
            // BtnTsAddAllToPlaylist
            // 
            BtnTsAddAllToPlaylist.Location = new Point(258, 361);
            BtnTsAddAllToPlaylist.Name = "BtnTsAddAllToPlaylist";
            BtnTsAddAllToPlaylist.Size = new Size(112, 25);
            BtnTsAddAllToPlaylist.TabIndex = 5;
            BtnTsAddAllToPlaylist.Text = "Add All to Playlist";
            BtnTsAddAllToPlaylist.UseVisualStyleBackColor = true;
            BtnTsAddAllToPlaylist.Click += BtnTsAddAllToPlaylist_Click;
            // 
            // BtnTsExportProfile
            // 
            BtnTsExportProfile.Location = new Point(147, 361);
            BtnTsExportProfile.Name = "BtnTsExportProfile";
            BtnTsExportProfile.Size = new Size(48, 25);
            BtnTsExportProfile.TabIndex = 4;
            BtnTsExportProfile.Text = "Export";
            BtnTsExportProfile.UseVisualStyleBackColor = true;
            BtnTsExportProfile.Click += BtnTsExportProfile_Click;
            // 
            // BtnTsLoadProfile
            // 
            BtnTsLoadProfile.Location = new Point(97, 360);
            BtnTsLoadProfile.Name = "BtnTsLoadProfile";
            BtnTsLoadProfile.Size = new Size(44, 25);
            BtnTsLoadProfile.TabIndex = 2;
            BtnTsLoadProfile.Text = "Load";
            BtnTsLoadProfile.UseVisualStyleBackColor = true;
            BtnTsLoadProfile.Click += BtnTsLoadProfile_Click;
            // 
            // BtnTsAddTrack
            // 
            BtnTsAddTrack.Location = new Point(6, 360);
            BtnTsAddTrack.Name = "BtnTsAddTrack";
            BtnTsAddTrack.Size = new Size(85, 25);
            BtnTsAddTrack.TabIndex = 1;
            BtnTsAddTrack.Text = "Add Position";
            BtnTsAddTrack.UseVisualStyleBackColor = true;
            BtnTsAddTrack.Click += BtnTsAddTrack_Click;
            // 
            // DgvProfile
            // 
            DgvProfile.AllowUserToAddRows = false;
            DgvProfile.AllowUserToDeleteRows = false;
            DgvProfile.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvProfile.Columns.AddRange(new DataGridViewColumn[] { CmnTsPosition, CmnTrackNumber, CmnTsName, CmnTsAddToPlaylist, CmnPlay });
            DgvProfile.Location = new Point(6, 22);
            DgvProfile.Name = "DgvProfile";
            DgvProfile.Size = new Size(419, 332);
            DgvProfile.TabIndex = 0;
            DgvProfile.CellContentClick += DgvProfile_CellContentClick;
            DgvProfile.CellEndEdit += DgvProfile_CellEndEdit;
            // 
            // CmnTsPosition
            // 
            CmnTsPosition.HeaderText = "Position";
            CmnTsPosition.Name = "CmnTsPosition";
            CmnTsPosition.SortMode = DataGridViewColumnSortMode.NotSortable;
            CmnTsPosition.Width = 65;
            // 
            // CmnTrackNumber
            // 
            CmnTrackNumber.HeaderText = "#";
            CmnTrackNumber.Name = "CmnTrackNumber";
            CmnTrackNumber.ReadOnly = true;
            CmnTrackNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
            CmnTrackNumber.Width = 30;
            // 
            // CmnTsName
            // 
            CmnTsName.HeaderText = "Name";
            CmnTsName.Name = "CmnTsName";
            CmnTsName.SortMode = DataGridViewColumnSortMode.NotSortable;
            CmnTsName.Width = 170;
            // 
            // CmnTsAddToPlaylist
            // 
            CmnTsAddToPlaylist.HeaderText = "";
            CmnTsAddToPlaylist.Name = "CmnTsAddToPlaylist";
            CmnTsAddToPlaylist.Text = "Add to Playlist";
            CmnTsAddToPlaylist.UseColumnTextForButtonValue = true;
            // 
            // CmnPlay
            // 
            CmnPlay.HeaderText = "";
            CmnPlay.Name = "CmnPlay";
            CmnPlay.ReadOnly = true;
            CmnPlay.Text = "Play";
            CmnPlay.UseColumnTextForButtonValue = true;
            CmnPlay.Width = 50;
            // 
            // TabRecordScanner
            // 
            TabRecordScanner.Controls.Add(LblScannerSensitivityData);
            TabRecordScanner.Controls.Add(LblScannerSensitivity);
            TabRecordScanner.Controls.Add(PrgScan);
            TabRecordScanner.Controls.Add(BtnClearRawProfile);
            TabRecordScanner.Controls.Add(BtnExplortRawProfile);
            TabRecordScanner.Controls.Add(BtnScanRecord);
            TabRecordScanner.Controls.Add(LblProfileData);
            TabRecordScanner.Controls.Add(CrtRawProfile);
            TabRecordScanner.Controls.Add(LblRecordSensorIntValueData);
            TabRecordScanner.Controls.Add(LblRecordSensorIntValue);
            TabRecordScanner.Controls.Add(LblRecordSensorLedData);
            TabRecordScanner.Controls.Add(LblRecordSensorLed);
            TabRecordScanner.Controls.Add(LblRecordSensorLiveData);
            TabRecordScanner.Controls.Add(CrtBigSensorData);
            TabRecordScanner.Location = new Point(4, 24);
            TabRecordScanner.Name = "TabRecordScanner";
            TabRecordScanner.Padding = new Padding(3);
            TabRecordScanner.Size = new Size(761, 555);
            TabRecordScanner.TabIndex = 3;
            TabRecordScanner.Text = "Record Scanner";
            TabRecordScanner.UseVisualStyleBackColor = true;
            // 
            // PrgScan
            // 
            PrgScan.Location = new Point(138, 526);
            PrgScan.Name = "PrgScan";
            PrgScan.Size = new Size(494, 23);
            PrgScan.TabIndex = 11;
            // 
            // BtnClearRawProfile
            // 
            BtnClearRawProfile.Location = new Point(696, 526);
            BtnClearRawProfile.Name = "BtnClearRawProfile";
            BtnClearRawProfile.Size = new Size(62, 23);
            BtnClearRawProfile.TabIndex = 10;
            BtnClearRawProfile.Text = "Clear";
            BtnClearRawProfile.UseVisualStyleBackColor = true;
            BtnClearRawProfile.Click += BtnClearRawProfile_Click;
            // 
            // BtnExplortRawProfile
            // 
            BtnExplortRawProfile.Enabled = false;
            BtnExplortRawProfile.Location = new Point(70, 526);
            BtnExplortRawProfile.Name = "BtnExplortRawProfile";
            BtnExplortRawProfile.Size = new Size(62, 23);
            BtnExplortRawProfile.TabIndex = 9;
            BtnExplortRawProfile.Text = "Export";
            BtnExplortRawProfile.UseVisualStyleBackColor = true;
            BtnExplortRawProfile.Click += BtnExplortRawProfile_Click;
            // 
            // BtnScanRecord
            // 
            BtnScanRecord.Location = new Point(6, 526);
            BtnScanRecord.Name = "BtnScanRecord";
            BtnScanRecord.Size = new Size(58, 23);
            BtnScanRecord.TabIndex = 8;
            BtnScanRecord.Text = "Scan";
            BtnScanRecord.UseVisualStyleBackColor = true;
            BtnScanRecord.Click += BtnScanRecord_Click;
            // 
            // LblProfileData
            // 
            LblProfileData.AutoSize = true;
            LblProfileData.Location = new Point(0, 256);
            LblProfileData.Name = "LblProfileData";
            LblProfileData.Size = new Size(96, 15);
            LblProfileData.TabIndex = 7;
            LblProfileData.Text = "Captured Profile:";
            // 
            // CrtRawProfile
            // 
            verticalLineAnnotation1.EndCap = System.Windows.Forms.DataVisualization.Charting.LineAnchorCapStyle.Round;
            verticalLineAnnotation1.Height = 85D;
            verticalLineAnnotation1.LineColor = Color.RoyalBlue;
            verticalLineAnnotation1.LineWidth = 2;
            verticalLineAnnotation1.Name = "VltCurrentTonearmPosition";
            verticalLineAnnotation1.Width = 2D;
            verticalLineAnnotation1.X = 20D;
            verticalLineAnnotation1.Y = 2D;
            CrtRawProfile.Annotations.Add(verticalLineAnnotation1);
            chartArea2.AxisX.TextOrientation = System.Windows.Forms.DataVisualization.Charting.TextOrientation.Rotated270;
            chartArea2.AxisY.Maximum = 1024D;
            chartArea2.AxisY.Minimum = 0D;
            chartArea2.Name = "ChartArea1";
            CrtRawProfile.ChartAreas.Add(chartArea2);
            CrtRawProfile.Location = new Point(3, 274);
            CrtRawProfile.Name = "CrtRawProfile";
            series2.BorderWidth = 2;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.IsVisibleInLegend = false;
            series2.Name = "Series1";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.UInt32;
            series2.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            CrtRawProfile.Series.Add(series2);
            CrtRawProfile.Size = new Size(755, 246);
            CrtRawProfile.TabIndex = 6;
            CrtRawProfile.Text = "chart1";
            // 
            // LblRecordSensorIntValueData
            // 
            LblRecordSensorIntValueData.AutoSize = true;
            LblRecordSensorIntValueData.Location = new Point(715, 3);
            LblRecordSensorIntValueData.Name = "LblRecordSensorIntValueData";
            LblRecordSensorIntValueData.Size = new Size(25, 15);
            LblRecordSensorIntValueData.TabIndex = 5;
            LblRecordSensorIntValueData.Text = "n/a";
            // 
            // LblRecordSensorIntValue
            // 
            LblRecordSensorIntValue.AutoSize = true;
            LblRecordSensorIntValue.Location = new Point(681, 3);
            LblRecordSensorIntValue.Name = "LblRecordSensorIntValue";
            LblRecordSensorIntValue.Size = new Size(38, 15);
            LblRecordSensorIntValue.TabIndex = 4;
            LblRecordSensorIntValue.Text = "Value:";
            // 
            // LblRecordSensorLedData
            // 
            LblRecordSensorLedData.AutoSize = true;
            LblRecordSensorLedData.Location = new Point(532, 3);
            LblRecordSensorLedData.Name = "LblRecordSensorLedData";
            LblRecordSensorLedData.Size = new Size(25, 15);
            LblRecordSensorLedData.TabIndex = 3;
            LblRecordSensorLedData.Text = "n/a";
            // 
            // LblRecordSensorLed
            // 
            LblRecordSensorLed.AutoSize = true;
            LblRecordSensorLed.Location = new Point(505, 3);
            LblRecordSensorLed.Name = "LblRecordSensorLed";
            LblRecordSensorLed.Size = new Size(30, 15);
            LblRecordSensorLed.TabIndex = 2;
            LblRecordSensorLed.Text = "LED:";
            // 
            // LblRecordSensorLiveData
            // 
            LblRecordSensorLiveData.AutoSize = true;
            LblRecordSensorLiveData.Location = new Point(6, 3);
            LblRecordSensorLiveData.Name = "LblRecordSensorLiveData";
            LblRecordSensorLiveData.Size = new Size(58, 15);
            LblRecordSensorLiveData.TabIndex = 1;
            LblRecordSensorLiveData.Text = "Live Data:";
            // 
            // CrtBigSensorData
            // 
            chartArea3.AxisX.LabelStyle.Enabled = false;
            chartArea3.AxisY.Maximum = 1024D;
            chartArea3.AxisY.Minimum = 0D;
            chartArea3.Name = "ChartArea1";
            CrtBigSensorData.ChartAreas.Add(chartArea3);
            CrtBigSensorData.Location = new Point(3, 21);
            CrtBigSensorData.Name = "CrtBigSensorData";
            series3.BorderWidth = 2;
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.IsVisibleInLegend = false;
            series3.IsXValueIndexed = true;
            series3.Name = "Series1";
            series3.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            series3.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            CrtBigSensorData.Series.Add(series3);
            CrtBigSensorData.Size = new Size(755, 232);
            CrtBigSensorData.TabIndex = 0;
            CrtBigSensorData.Text = "chart1";
            // 
            // TabSensorAlignment
            // 
            TabSensorAlignment.Controls.Add(CrtRecordSensorAlignment);
            TabSensorAlignment.Controls.Add(LblAlignmentUpperLimitData);
            TabSensorAlignment.Controls.Add(LblHeightData);
            TabSensorAlignment.Controls.Add(LblEndData);
            TabSensorAlignment.Controls.Add(LblStartData);
            TabSensorAlignment.Controls.Add(LblAlignmentUpperLimit);
            TabSensorAlignment.Controls.Add(LblHeight);
            TabSensorAlignment.Controls.Add(LblEnd);
            TabSensorAlignment.Controls.Add(BtnAutoAlign);
            TabSensorAlignment.Controls.Add(LblStart);
            TabSensorAlignment.Location = new Point(4, 24);
            TabSensorAlignment.Name = "TabSensorAlignment";
            TabSensorAlignment.Size = new Size(761, 555);
            TabSensorAlignment.TabIndex = 4;
            TabSensorAlignment.Text = "Sensor Alignment";
            TabSensorAlignment.UseVisualStyleBackColor = true;
            // 
            // CrtRecordSensorAlignment
            // 
            chartArea4.AxisX.Maximum = 1023D;
            chartArea4.AxisX.Minimum = 0D;
            chartArea4.AxisY.Maximum = 1023D;
            chartArea4.AxisY.Minimum = 0D;
            chartArea4.Name = "ChartArea1";
            CrtRecordSensorAlignment.ChartAreas.Add(chartArea4);
            CrtRecordSensorAlignment.Location = new Point(3, 32);
            CrtRecordSensorAlignment.Name = "CrtRecordSensorAlignment";
            series4.BorderWidth = 2;
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.IsVisibleInLegend = false;
            series4.Name = "Series1";
            series4.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            series4.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Int32;
            CrtRecordSensorAlignment.Series.Add(series4);
            CrtRecordSensorAlignment.Size = new Size(755, 520);
            CrtRecordSensorAlignment.TabIndex = 19;
            CrtRecordSensorAlignment.Text = "chart1";
            // 
            // LblAlignmentUpperLimitData
            // 
            LblAlignmentUpperLimitData.AutoSize = true;
            LblAlignmentUpperLimitData.Location = new Point(417, 3);
            LblAlignmentUpperLimitData.Name = "LblAlignmentUpperLimitData";
            LblAlignmentUpperLimitData.Size = new Size(29, 15);
            LblAlignmentUpperLimitData.TabIndex = 18;
            LblAlignmentUpperLimitData.Text = "N/A";
            // 
            // LblHeightData
            // 
            LblHeightData.AutoSize = true;
            LblHeightData.Location = new Point(245, 3);
            LblHeightData.Name = "LblHeightData";
            LblHeightData.Size = new Size(29, 15);
            LblHeightData.TabIndex = 17;
            LblHeightData.Text = "N/A";
            // 
            // LblEndData
            // 
            LblEndData.AutoSize = true;
            LblEndData.Location = new Point(96, 3);
            LblEndData.Name = "LblEndData";
            LblEndData.Size = new Size(29, 15);
            LblEndData.TabIndex = 16;
            LblEndData.Text = "N/A";
            // 
            // LblStartData
            // 
            LblStartData.AutoSize = true;
            LblStartData.Location = new Point(32, 3);
            LblStartData.Name = "LblStartData";
            LblStartData.Size = new Size(29, 15);
            LblStartData.TabIndex = 15;
            LblStartData.Text = "N/A";
            // 
            // LblAlignmentUpperLimit
            // 
            LblAlignmentUpperLimit.AutoSize = true;
            LblAlignmentUpperLimit.Location = new Point(291, 3);
            LblAlignmentUpperLimit.Name = "LblAlignmentUpperLimit";
            LblAlignmentUpperLimit.Size = new Size(131, 15);
            LblAlignmentUpperLimit.TabIndex = 14;
            LblAlignmentUpperLimit.Text = "Calculated Upper Limit:";
            // 
            // LblHeight
            // 
            LblHeight.AutoSize = true;
            LblHeight.Location = new Point(144, 3);
            LblHeight.Name = "LblHeight";
            LblHeight.Size = new Size(106, 15);
            LblHeight.TabIndex = 13;
            LblHeight.Text = "Height (End-Start):";
            // 
            // LblEnd
            // 
            LblEnd.AutoSize = true;
            LblEnd.Location = new Point(71, 3);
            LblEnd.Name = "LblEnd";
            LblEnd.Size = new Size(30, 15);
            LblEnd.TabIndex = 12;
            LblEnd.Text = "End:";
            // 
            // BtnAutoAlign
            // 
            BtnAutoAlign.Location = new Point(604, 3);
            BtnAutoAlign.Name = "BtnAutoAlign";
            BtnAutoAlign.Size = new Size(154, 23);
            BtnAutoAlign.TabIndex = 11;
            BtnAutoAlign.Text = "Auto-Align Record Sensor";
            BtnAutoAlign.UseVisualStyleBackColor = true;
            BtnAutoAlign.Click += BtnAutoAlign_Click;
            // 
            // LblStart
            // 
            LblStart.AutoSize = true;
            LblStart.Location = new Point(3, 3);
            LblStart.Name = "LblStart";
            LblStart.Size = new Size(34, 15);
            LblStart.TabIndex = 10;
            LblStart.Text = "Start:";
            // 
            // CboSerialOptions
            // 
            CboSerialOptions.DropDownStyle = ComboBoxStyle.DropDownList;
            CboSerialOptions.FormattingEnabled = true;
            CboSerialOptions.Location = new Point(81, 6);
            CboSerialOptions.Name = "CboSerialOptions";
            CboSerialOptions.Size = new Size(209, 23);
            CboSerialOptions.TabIndex = 0;
            // 
            // LblSerialOptions
            // 
            LblSerialOptions.AutoSize = true;
            LblSerialOptions.Location = new Point(12, 9);
            LblSerialOptions.Name = "LblSerialOptions";
            LblSerialOptions.Size = new Size(63, 15);
            LblSerialOptions.TabIndex = 1;
            LblSerialOptions.Text = "Serial Port:";
            // 
            // LblConnectionStatus
            // 
            LblConnectionStatus.AutoSize = true;
            LblConnectionStatus.Location = new Point(603, 9);
            LblConnectionStatus.Name = "LblConnectionStatus";
            LblConnectionStatus.Size = new Size(88, 15);
            LblConnectionStatus.TabIndex = 2;
            LblConnectionStatus.Text = "Not Connected";
            LblConnectionStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // BtnConnect
            // 
            BtnConnect.Location = new Point(697, 6);
            BtnConnect.Name = "BtnConnect";
            BtnConnect.Size = new Size(84, 23);
            BtnConnect.TabIndex = 1;
            BtnConnect.Text = "Connect";
            BtnConnect.UseVisualStyleBackColor = true;
            BtnConnect.Click += BtnConnect_Click;
            // 
            // BtnRefreshSerialPorts
            // 
            BtnRefreshSerialPorts.Location = new Point(296, 6);
            BtnRefreshSerialPorts.Name = "BtnRefreshSerialPorts";
            BtnRefreshSerialPorts.Size = new Size(59, 23);
            BtnRefreshSerialPorts.TabIndex = 10;
            BtnRefreshSerialPorts.Text = "Refresh";
            BtnRefreshSerialPorts.UseVisualStyleBackColor = true;
            BtnRefreshSerialPorts.Click += BtnRefreshSerialPorts_Click;
            // 
            // LblScannerSensitivityData
            // 
            LblScannerSensitivityData.AutoSize = true;
            LblScannerSensitivityData.Location = new Point(623, 3);
            LblScannerSensitivityData.Name = "LblScannerSensitivityData";
            LblScannerSensitivityData.Size = new Size(25, 15);
            LblScannerSensitivityData.TabIndex = 13;
            LblScannerSensitivityData.Text = "n/a";
            // 
            // LblScannerSensitivity
            // 
            LblScannerSensitivity.AutoSize = true;
            LblScannerSensitivity.Location = new Point(563, 3);
            LblScannerSensitivity.Name = "LblScannerSensitivity";
            LblScannerSensitivity.Size = new Size(63, 15);
            LblScannerSensitivity.TabIndex = 12;
            LblScannerSensitivity.Text = "Sensitivity:";
            // 
            // FrmMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(793, 630);
            Controls.Add(BtnRefreshSerialPorts);
            Controls.Add(BtnConnect);
            Controls.Add(TabMain);
            Controls.Add(LblConnectionStatus);
            Controls.Add(LblSerialOptions);
            Controls.Add(CboSerialOptions);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmMainForm";
            Text = "Statimatic Turntable Testing Suite";
            TabMain.ResumeLayout(false);
            TabSimple.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvSimpleLog).EndInit();
            GrpSimpleInput.ResumeLayout(false);
            GrpSimpleInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumSimpleCommandInput).EndInit();
            TabAdvanced.ResumeLayout(false);
            grpSensor.ResumeLayout(false);
            grpSensor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CrtSensorData).EndInit();
            GrpCalibration.ResumeLayout(false);
            GrpCalibration.PerformLayout();
            GrpManualMovement.ResumeLayout(false);
            GrpVerticalManualMovement.ResumeLayout(false);
            GrpAdvancedVerticalMovement.ResumeLayout(false);
            GrpAdvancedVerticalMovement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumVerticalMoveToPositionInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumVerticalMoveNStepsInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)TrkVerticalAdvMovementSpeed).EndInit();
            GrpAdvancedMovement.ResumeLayout(false);
            GrpAdvancedMovement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumAdvancedMTPTolerance).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumMoveToPositionInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumMoveNStepsInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)TrkAdvMovementSpeed).EndInit();
            GrpCurrentCommand.ResumeLayout(false);
            GrpCurrentCommand.PerformLayout();
            GrpPosition.ResumeLayout(false);
            GrpPosition.PerformLayout();
            GrpStatistics.ResumeLayout(false);
            GrpStatistics.PerformLayout();
            GrpSimpleCommands.ResumeLayout(false);
            GrpSizeGroup.ResumeLayout(false);
            GrpSizeGroup.PerformLayout();
            GrpSpeedGroup.ResumeLayout(false);
            GrpSpeedGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NumSpeed).EndInit();
            TabTrackSelect.ResumeLayout(false);
            GrpTsNowPlaying.ResumeLayout(false);
            GrpTsNowPlaying.PerformLayout();
            GrpPlaylist.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvPlaylist).EndInit();
            GrpTsProfile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvProfile).EndInit();
            TabRecordScanner.ResumeLayout(false);
            TabRecordScanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CrtRawProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)CrtBigSensorData).EndInit();
            TabSensorAlignment.ResumeLayout(false);
            TabSensorAlignment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CrtRecordSensorAlignment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabPage TabSimple;
        private TabPage TabAdvanced;
        private ComboBox CboSerialOptions;
        private Label LblSerialOptions;
        private Label LblConnectionStatus;
        private TabPage TabTrackSelect;
        private GroupBox GrpSimpleInput;
        private TextBox TxtSimpleCommandInput;
        private Label LblSimpleExtraData;
        private ComboBox CboSimpleCommandGroupOptions;
        private Label LblSimpleCommand;
        private Button BtnSimpleSendCommand;
        private DataGridView DgvSimpleLog;
        private Button BtnSimpleClearLog;
        private Button BtnConnect;
        private ComboBox CboSimpleCommandOptions;
        private NumericUpDown NumSimpleCommandInput;
        private ComboBox CboSimpleCommandInput;
        private Button BtnRefreshSerialPorts;
        private DataGridViewTextBoxColumn cmnSimpleTime;
        private DataGridViewTextBoxColumn cmnSimpleSent;
        private DataGridViewTextBoxColumn cmnSimpleReceived;
        private Button BtnCancelCommand;
        private GroupBox GrpSpeedGroup;
        private GroupBox GrpSizeGroup;
        private RadioButton RadSizeAuto;
        private RadioButton RadSize12In;
        private RadioButton RadSize10In;
        private RadioButton RadSize7In;
        private Label LblActualSpeed;
        private Label LblTargetSpeed;
        private Label LblSpeedSetting;
        private Label LblNewSpeed;
        private Button BtnSubmitSpeed;
        private Label LblActualSpeedData;
        private Label LblTargetSpeedData;
        private Label LblSpeedSettingData;
        private GroupBox GrpSimpleCommands;
        private Button BtnRotateSpeed;
        private Button btnRotateSize;
        private Button BtnPause;
        private Button BtnPlay;
        private GroupBox GrpStatistics;
        private Label LblUpTimeData;
        private Label LblUpTime;
        private GroupBox GrpPosition;
        private Label LblVerticalPosition;
        private Label LblHomeStatus;
        private Label LblLiftStatus;
        private Label LblHorizontalPosition;
        private Label LblHomeStatusData;
        private Label LblLiftStatusData;
        private Label LblHorizontalPositionData;
        private Label LblVerticalPositionData;
        private GroupBox GrpCurrentCommand;
        private Label LblCommandStatus;
        private Label LblSubCommand;
        private Label LblCurrCommand;
        private Label LblCurrCommandData;
        private GroupBox GrpManualMovement;
        private Button BtnStepCounterClockwise;
        private Button BtnStepClockwise;
        private Button BtnToggleClutch;
        private GroupBox GrpAdvancedMovement;
        private Label LblAdvSpeedData;
        private Label LblAdvSpeed;
        private TrackBar TrkAdvMovementSpeed;
        private Label LblMoveToPosition;
        private Label LblMoveNSteps;
        private Button BtnMoveToPositionSend;
        private Button BtnMoveNStepsSend;
        private TabControl TabMain;
        private Label LblCurrSubCommandData;
        private Label LblCurrCommandStatusData;
        private NumericUpDown NumSpeed;
        private NumericUpDown NumMoveToPositionInput;
        private NumericUpDown NumMoveNStepsInput;
        private Button BtnAdvancedEStop;
        private Label LblClutch;
        private Label LblClutchData;
        private Label LblTolerance;
        private NumericUpDown NumAdvancedMTPTolerance;
        private GroupBox GrpAdvancedVerticalMovement;
        private NumericUpDown NumVerticalMoveToPositionInput;
        private NumericUpDown NumVerticalMoveNStepsInput;
        private Label LblVerticalMoveToPosition;
        private Label LblVerticalMoveNSteps;
        private Button BtnVerticalMoveToPositionSend;
        private Button BtnVerticalMoveNStepsSend;
        private Label LblVerticalAdvSpeedData;
        private Label LblVerticalAdvSpeed;
        private TrackBar TrkVerticalAdvMovementSpeed;
        private GroupBox GrpVerticalManualMovement;
        private Button BtnStepDown;
        private Button BtnStepUp;
        private GroupBox GrpCalibration;
        private Label LblHPolarityData;
        private Label LblHPolarity;
        private Label LblVPolarityData;
        private Label LblVPolarity;
        private Label LblHomeData;
        private Label LblLowerLimitData;
        private Label LblUpperLimitData;
        private Label LblHome;
        private Label LblLowerLimit;
        private Label LblUpperLimit;
        private Label LblCal10In;
        private Label LblCal7In;
        private Button BtnCalRefresh;
        private Label LblCal12InData;
        private Label LblCal10InData;
        private Label LblCal7InData;
        private Label LblCal12In;
        private Button BtnCalibrate;
        private Label LblActualHorizontalPositionData;
        private Label LblActualHorizontalPosition;
        private Label LblHMotorPolarity;
        private Label LblHMotorPolarityData;
        private Button BtnHomeClutch;
        private DataGridView DgvProfile;
        private GroupBox GrpTsProfile;
        private Button BtnTsAddTrack;
        private Button BtnTsLoadProfile;
        private Button BtnTsExportProfile;
        private Button BtnTsClearProfile;
        private Button BtnTsAddAllToPlaylist;
        private GroupBox GrpPlaylist;
        private DataGridView DgvPlaylist;
        private GroupBox GrpTsNowPlaying;
        private Label LblTsPlaylistProgress;
        private ProgressBar PrgTsNowPlaying;
        private Label LblTsCurrentTrack;
        private Button BtnSkipForward;
        private Button BtnTsSkipBackwards;
        private ProgressBar PrgTsPlaylistProgress;
        private Button BtnClearPlaylist;
        private Button BtnSendAndScan;
        private Button BtnTsPause;
        private Button BtnTsPlayReturn;
        private DataGridViewTextBoxColumn CmnTsPosition;
        private DataGridViewTextBoxColumn CmnTrackNumber;
        private DataGridViewTextBoxColumn CmnTsName;
        private DataGridViewButtonColumn CmnTsAddToPlaylist;
        private DataGridViewButtonColumn CmnPlay;
        private DataGridViewTextBoxColumn CmnTsIndex;
        private DataGridViewTextBoxColumn CmnTsPlaylistTrackNumber;
        private DataGridViewTextBoxColumn CmnTsPlaylistName;
        private DataGridViewButtonColumn CmnRemove;
        private CheckBox ChkAutoPickup;
        private GroupBox grpSensor;
        private Label LblSensorValueData;
        private Label LblSensorValue;
        private Button btnToggleSensorLED;
        private Label LblSensorLedStatusData;
        private Label LblLedStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart CrtSensorData;
        private TabPage TabRecordScanner;
        private System.Windows.Forms.DataVisualization.Charting.Chart CrtBigSensorData;
        private Label LblRecordSensorLiveData;
        private Label LblRecordSensorLedData;
        private Label LblRecordSensorLed;
        private Label LblRecordSensorIntValueData;
        private Label LblRecordSensorIntValue;
        private Label LblScanEndData;
        private Label LblScanEnd;
        private Button BtnCalibrateMaint;
        private Button BtnClearRawProfile;
        private Button BtnExplortRawProfile;
        private Button BtnScanRecord;
        private Label LblProfileData;
        private System.Windows.Forms.DataVisualization.Charting.Chart CrtRawProfile;
        private ProgressBar PrgScan;
        private Button BtnEdit;
        private Label LblHOffsetData;
        private Label LblHOffset;
        private Button BtnOpenDataViewer;
        private TabPage TabSensorAlignment;
        private Label LblAlignmentUpperLimitData;
        private Label LblHeightData;
        private Label LblEndData;
        private Label LblStartData;
        private Label LblAlignmentUpperLimit;
        private Label LblHeight;
        private Label LblEnd;
        private Button BtnAutoAlign;
        private Label LblStart;
        private System.Windows.Forms.DataVisualization.Charting.Chart CrtRecordSensorAlignment;
        private Label LblSensorSensitivity;
        private Label LblSensorSensitivityData;
        private Button BtnToggleSensorSensitivity;
        private Label LblScannerSensitivityData;
        private Label LblScannerSensitivity;
    }
}
