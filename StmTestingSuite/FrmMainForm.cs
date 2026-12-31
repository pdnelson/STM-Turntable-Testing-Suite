using StmTestingSuite.Command;
using StmTestingSuite.Command.Base;
using StmTestingSuite.Model.Command.Group;
using StmTestingSuite.Model.Command.Input;
using StmTestingSuite.Model.StmEnum;
using System.Text;

namespace StmTestingSuite
{
    public partial class FrmMainForm : Form
    {
        private readonly StmConnector Conn;
        private readonly StmLogger Logger;
        private readonly ConnectionMonitor ConnMonitor;
        private readonly AdvancedTabMonitor AdvTabMonitor;
        private readonly TrackSelectTabMonitor TrackSelectTabMonitor;
        private readonly RecordScannerTabMonitor RecordScannerTabMonitor;
        private readonly RecordScanner RecordScanner;
        private readonly RecordSensorAligner RecordSensorAligner;
        private List<BaseStmCommand> Commands = [];

        private FrmEditCalibration? EditCalibrationForm;

        public FrmMainForm()
        {
            InitializeComponent();
            Conn = new StmConnector();
            Logger = new StmLogger(DgvSimpleLog, this);
            AdvTabMonitor = new AdvancedTabMonitor(this, Conn, BtnPlay, BtnPause, RadSize7In, RadSize10In, RadSize12In, RadSizeAuto, LblSpeedSettingData, LblTargetSpeedData, LblActualSpeedData, LblVerticalPositionData, LblHorizontalPositionData, LblActualHorizontalPositionData, LblLiftStatusData, LblHomeStatusData, LblClutchData, LblCurrCommandData, LblCurrSubCommandData, LblCurrCommandStatusData, LblUpTimeData, CrtSensorData, LblSensorValueData, LblSensorLedStatusData, LblSensorSensitivityData);
            TrackSelectTabMonitor = new TrackSelectTabMonitor(this, Conn, BtnSendAndScan, DgvProfile, DgvPlaylist, PrgTsNowPlaying, PrgTsPlaylistProgress, LblTsCurrentTrack, ChkAutoPickup);
            ConnMonitor = new ConnectionMonitor(this, Conn, Logger, TabMain, CboSerialOptions, LblConnectionStatus, BtnConnect, GrpSimpleInput, BtnRefreshSerialPorts, BtnSimpleSendCommand);
            RecordScanner = new RecordScanner(this, Conn, ConnMonitor, Logger, CrtRawProfile, BtnScanRecord, BtnClearRawProfile, BtnExplortRawProfile, PrgScan);
            RecordScannerTabMonitor = new RecordScannerTabMonitor(this, Conn, RecordScanner, CrtBigSensorData, CrtRawProfile, LblRecordSensorIntValueData, LblRecordSensorLedData, LblScannerSensitivityData, PrgScan);
            RecordSensorAligner = new RecordSensorAligner(this, Conn, ConnMonitor, Logger, CrtRecordSensorAlignment, BtnAutoAlign, LblStartData, LblEndData, LblHeightData, LblAlignmentUpperLimitData);

            ConnMonitor.RefreshSerialOptions();
            RegisterCommands();

            DgvPlaylist.RowHeadersVisible = false;
            DgvProfile.RowHeadersVisible = false;

            // Populate command group list items
            List<StmExternalCommandGroup> groupOptions = [];
            foreach (StmExternalCommandGroupType commandGroup in Enum.GetValues<StmExternalCommandGroupType>())
            {
                groupOptions.Add(new StmExternalCommandGroup(commandGroup));
            }
            CboSimpleCommandGroupOptions.DataSource = groupOptions;
            CboSimpleCommandGroupOptions.DisplayMember = "Name";

            GrpSimpleInput.Enabled = false;
        }

        private void CboSimpleCommandGroupOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            StmExternalCommandGroup? selectedGroup = (StmExternalCommandGroup?)CboSimpleCommandGroupOptions.SelectedValue;

            // Populate combo box commands based on group selection
            List<BaseStmCommand> commandOptions = [];
            foreach (BaseStmCommand command in Commands)
            {
                if (command.GroupType == selectedGroup?.Type)
                {
                    commandOptions.Add(command);
                }
            }
            CboSimpleCommandOptions.DataSource = commandOptions.OrderBy(x => x.Name).ToList();
            CboSimpleCommandOptions.DisplayMember = "Name";
        }

        private void CboSimpleCommandOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            BaseStmCommand? selectedCommand = (BaseStmCommand?)CboSimpleCommandOptions.SelectedValue;
            if (selectedCommand is null) return;

            TxtSimpleCommandInput.Visible = false;
            CboSimpleCommandInput.Visible = false;
            NumSimpleCommandInput.Visible = false;
            LblSimpleExtraData.Visible = false;
            BtnSimpleSendCommand.Enabled = true;

            if (selectedCommand.InputType != StmExternalCommandInputType.NONE)
            {
                LblSimpleExtraData.Text = ((BaseStmInputCommand)selectedCommand).FieldName + ":";
                LblSimpleExtraData.Visible = true;

                switch (selectedCommand.InputType)
                {
                    case StmExternalCommandInputType.NUMERIC_INT:
                        NumSimpleCommandInput.Value = 0;
                        NumSimpleCommandInput.DecimalPlaces = 0;
                        NumSimpleCommandInput.Visible = true;
                        break;
                    case StmExternalCommandInputType.NUMERIC_DEC:
                        NumSimpleCommandInput.Value = 0;
                        NumSimpleCommandInput.DecimalPlaces = 3;
                        NumSimpleCommandInput.Visible = true;
                        break;
                    case StmExternalCommandInputType.DROP_DOWN:
                        CboSimpleCommandInput.DataSource = ((BaseStmDropDownCommand)selectedCommand).Options;
                        CboSimpleCommandInput.DisplayMember = "Name";
                        CboSimpleCommandInput.SelectedIndex = 0;
                        CboSimpleCommandInput.Visible = true;
                        break;
                    case StmExternalCommandInputType.CUSTOM:
                        TxtSimpleCommandInput.Text = "";
                        TxtSimpleCommandInput.Visible = true;
                        BtnSimpleSendCommand.Enabled = false;
                        break;
                }
            }
        }

        private void BtnSimpleSendCommand_Click(object sender, EventArgs e)
        {
            BaseStmCommand? selectedCommand = (BaseStmCommand?)CboSimpleCommandOptions.SelectedValue;

            if (selectedCommand is not null)
            {
                ExecuteSimpleCommand(selectedCommand);
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            ConnMonitor.ToggleConnection();
        }

        private void BtnSimpleClearLog_Click(object sender, EventArgs e)
        {
            Logger.ClearLog();
        }

        private void BtnRefreshSerialPorts_Click(object sender, EventArgs e)
        {
            ConnMonitor.RefreshSerialOptions();
        }

        private void CboSimpleCommandInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            BaseStmDropDownCommand? command = (BaseStmDropDownCommand?)CboSimpleCommandOptions.SelectedValue;

            if (command is not null)
            {
                StmExternalCommandInputOption? option = (StmExternalCommandInputOption?)CboSimpleCommandInput.SelectedValue;

                if (option is not null)
                {
                    command.UpdateInputData((StmExternalCommandInputOption)option);
                }
            }
        }

        private void NumSimpleCommandInput_ValueChanged(object sender, EventArgs e)
        {
            BaseStmInputCommand? command = (BaseStmInputCommand?)CboSimpleCommandOptions.SelectedValue;

            if (command is not null)
            {
                decimal value = NumSimpleCommandInput.Value;

                if (command.InputType == StmExternalCommandInputType.NUMERIC_INT)
                {
                    command.UpdateInputData(Decimal.ToUInt16(value));
                }
                else
                {
                    command.UpdateInputData(Decimal.ToSingle(value));
                }
            }
        }

        private void TxtSimpleCommandInput_TextChanged(object sender, EventArgs e)
        {
            BaseStmInputCommand? command = (BaseStmInputCommand?)CboSimpleCommandOptions.SelectedValue;

            if (command is not null)
            {
                string error = command.UpdateInputData(TxtSimpleCommandInput.Text);

                if (error.Length == 0)
                {
                    BtnSimpleSendCommand.Enabled = true;
                }
                else
                {
                    BtnSimpleSendCommand.Enabled = false;
                }
            }
        }

        /**
         * Beyond here lie helper methods.
         **/

        private void RegisterCommands()
        {
            Commands =
            [
                // other
                new CmdConnectionTest(Conn, Logger),

                // action
                new CmdActionCalibrationFirst(Conn, Logger),
                new CmdActionGoToPositionH(Conn, Logger),
                new CmdActionGoToPositionV(Conn, Logger),
                new CmdActionMoveNStepsH(Conn, Logger),
                new CmdActionMoveNStepsV(Conn, Logger),
                new CmdActionPauseUnpause(Conn, Logger),
                new CmdActionStepHorizontally(Conn, Logger),
                new CmdActionToggleClutch(Conn, Logger),
                new CmdActionHomeClutch(Conn, Logger),
                new CmdActionSkipForward(Conn, Logger),
                new CmdActionSkipForward(Conn, Logger),
                new CmdActionPlayAtTrackIndex(Conn, Logger),
                new CmdActionCalibrationMaint(Conn, Logger),
                new CmdActionScanRecord(Conn, Logger),
                new CmdActionAlignRecordSensor(Conn, Logger),

                // set
                new CmdSetClearActionCommand(Conn, Logger),
                new CmdSetCustomSpeed(Conn, Logger),
                new CmdSetSize(Conn, Logger),
                new CmdSetSpeed(Conn, Logger),
                new CmdSetRotateSize(Conn, Logger),
                new CmdSetRotateSpeed(Conn, Logger),
                new CmdSetSaveSettings(Conn, Logger),
                new CmdSetClearPlaylist(Conn, Logger),
                new CmdSetClearProfile(Conn, Logger),
                new CmdSetAddTrackAtPosition(Conn, Logger),
                new CmdSetAddProfileToPlaylist(Conn, Logger),
                new CmdSetAddToPlaylist(Conn, Logger),
                new CmdSetPositionAtProfileIndex(Conn, Logger),
                new CmdSetToggleLaser(Conn, Logger),
                new CmdSetToggleSensorSensitivity(Conn, Logger),

                // get
                new CmdGetCurrentCommand(Conn, Logger),
                new CmdGetCurrentSubCommand(Conn, Logger),
                new CmdGetCommandStatus(Conn, Logger),
                new CmdGetHomeStatus(Conn, Logger),
                new CmdGetHorizontalEncoderPos(Conn, Logger),
                new CmdGetLiftStatus(Conn, Logger),
                new CmdGetSizeSetting(Conn, Logger),
                new CmdGetSpeedSetting(Conn, Logger),
                new CmdGetTargetSpeed(Conn, Logger),
                new CmdGetUpTime(Conn, Logger),
                new CmdGetVerticalEncoderPos(Conn, Logger),
                new CmdGetAdvancedSuiteData(Conn, Logger),
                new CmdGetCalibrationValues(Conn, Logger),
                new CmdGetProfilePlaylist(Conn, Logger),
                new CmdGetRecordSensorTabData(Conn, Logger),
                new CmdGetRecordProfile(Conn, Logger),
                new CmdGetRecordProfileBounds(Conn, Logger),
                new CmdGetAlignmentResult(Conn, Logger)
            ];
        }

        private void ExecuteSimpleCommand(BaseStmCommand command)
        {
            BtnCancelCommand.Enabled = false;
            BtnSimpleSendCommand.Enabled = false;

            Utilities.CommandWrapper(ConnMonitor, async () =>
            {
                await command.Execute();

                await Task.Delay(Constants.SendCommandDebounceMs);

                Utilities.WriteToUiFromThread(this, () =>
                {
                    BtnSimpleSendCommand.Enabled = true;
                    BtnCancelCommand.Enabled = true;
                    BtnSimpleSendCommand.Focus();
                });
            });
        }

        private void BtnCancelCommand_Click_1(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetClearActionCommand(Conn, Logger));
        }

        private void TabMain_Selecting(object sender, TabControlCancelEventArgs e)
        {
            TabPage? current = ((TabControl)sender).SelectedTab;

            // Don't let the user change tabs if the turntable isn't connected
            if (current != null)
            {
                if (current.Text != "Simple" && !Conn.Connected)
                {
                    e.Cancel = true;
                    MessageBox.Show("Must connnect to a turntable before changing tabs.", "Cannot Change Tabs", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    if (current.Text == "Advanced")
                    {
                        AdvTabMonitor.Start();
                        BtnCalRefresh_Click(sender, e);
                        Logger.LogMessage("Advanced Tab", "Started monitoring");
                    }
                    else if (current.Text != "Advanced" && AdvTabMonitor.Running)
                    {
                        AdvTabMonitor.Stop();
                        Logger.LogMessage("Advanced Tab", "Ended monitoring");
                    }

                    if (current.Text == "Track Select")
                    {
                        TrackSelectTabMonitor.Start();
                        Logger.LogMessage("Track Select Tab", "Started monitoring");
                    }
                    else if (current.Text != "Track Select" && TrackSelectTabMonitor.Running)
                    {
                        TrackSelectTabMonitor.Stop();
                        Logger.LogMessage("Track Select Tab", "Ended monitoring");
                    }

                    if (current.Text == "Record Scanner")
                    {
                        RecordScannerTabMonitor.Start();
                        Logger.LogMessage("Record Scanner Tab", "Started monitoring");
                    }
                    else if (current.Text != "Record Scanner" && RecordScannerTabMonitor.Running)
                    {
                        RecordScannerTabMonitor.Stop();
                        RecordScanner.Cancel();
                        Logger.LogMessage("Record Scanner Tab", "Ended monitoring");
                    }
                }
            }
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionPlayOrReturn(Conn, Logger));
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionPauseUnpause(Conn, Logger));
        }

        private void BtnRotateSpeed_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetRotateSpeed(Conn, Logger));
        }

        private void btnRotateSize_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetRotateSize(Conn, Logger));
        }

        private void UpdateSize(SizeOption newSize)
        {
            AdvTabMonitor.Paused = true;

            Utilities.CommandWrapper(ConnMonitor, async () =>
            {
                var command = new CmdSetSize(Conn, Logger);
                command.UpdateInputData((byte)newSize);
                await command.Execute();

                await Task.Delay(Constants.AdvancedTabDataPollMs);

                AdvTabMonitor.Paused = false;
            });
        }

        private void RadSize7In_Click(object sender, EventArgs e)
        {
            UpdateSize(SizeOption.IN_7);
        }

        private void RadSize10In_Click(object sender, EventArgs e)
        {
            UpdateSize(SizeOption.IN_10);
        }

        private void RadSize12In_Click(object sender, EventArgs e)
        {
            UpdateSize(SizeOption.IN_12);
        }

        private void RadSizeAuto_Click(object sender, EventArgs e)
        {
            UpdateSize(SizeOption.AUTO);
        }

        private void BtnSubmitSpeed_Click(object sender, EventArgs e)
        {
            var command = new CmdSetCustomSpeed(Conn, Logger);
            decimal value = NumSpeed.Value;
            command.UpdateInputData(Decimal.ToSingle(value));

            ExecuteSimpleCommand(command);
        }

        private void BtnToggleClutch_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionToggleClutch(Conn, Logger));
        }

        private void BtnStepClockwise_Click(object sender, EventArgs e)
        {
            var command = new CmdActionStepHorizontally(Conn, Logger);
            command.UpdateInputData("1,14");

            ExecuteSimpleCommand(command);
        }

        private void BtnStepCounterClockwise_Click(object sender, EventArgs e)
        {
            var command = new CmdActionStepHorizontally(Conn, Logger);
            command.UpdateInputData("-1,14");

            ExecuteSimpleCommand(command);
        }

        private void TrkAdvMovementSpeed_Scroll(object sender, EventArgs e)
        {
            TrackBar trackBar = (TrackBar)sender;
            LblAdvSpeedData.Text = trackBar.Value.ToString();
        }

        private void BtnMoveNStepsSend_Click(object sender, EventArgs e)
        {
            var speed = TrkAdvMovementSpeed.Value;
            var steps = (int)NumMoveNStepsInput.Value;

            if (steps != 0)
            {
                var command = new CmdActionMoveNStepsH(Conn, Logger);
                command.UpdateInputData($"{steps},{speed}");

                ExecuteSimpleCommand(command);
            }
        }

        private void BtnMoveToPositionSend_Click(object sender, EventArgs e)
        {
            var speed = TrkAdvMovementSpeed.Value;
            var tolerance = NumAdvancedMTPTolerance.Value;
            var position = NumMoveToPositionInput.Value;
            var command = new CmdActionGoToPositionH(Conn, Logger);
            command.UpdateInputData($"{position},{tolerance},{speed}");

            ExecuteSimpleCommand(command);
        }

        private void BtnVerticalMoveNStepsSend_Click(object sender, EventArgs e)
        {
            var speed = TrkVerticalAdvMovementSpeed.Value;
            var steps = (int)NumVerticalMoveNStepsInput.Value;

            if (steps != 0)
            {
                var command = new CmdActionMoveNStepsV(Conn, Logger);
                command.UpdateInputData($"{steps},{speed},1");

                ExecuteSimpleCommand(command);
            }
        }

        private void BtnVerticalMoveToPositionSend_Click(object sender, EventArgs e)
        {
            var speed = TrkVerticalAdvMovementSpeed.Value;
            var position = NumVerticalMoveToPositionInput.Value;
            var command = new CmdActionGoToPositionV(Conn, Logger);
            command.UpdateInputData($"{position},{speed}");

            ExecuteSimpleCommand(command);
        }

        private void TrkVerticalAdvMovementSpeed_Scroll(object sender, EventArgs e)
        {
            TrackBar trackBar = (TrackBar)sender;
            LblVerticalAdvSpeedData.Text = trackBar.Value.ToString();
        }

        private void BtnStepUp_Click(object sender, EventArgs e)
        {
            var command = new CmdActionMoveNStepsV(Conn, Logger);
            command.UpdateInputData("1,14,0");

            ExecuteSimpleCommand(command);
        }

        private void BtnStepDown_Click(object sender, EventArgs e)
        {
            var command = new CmdActionMoveNStepsV(Conn, Logger);
            command.UpdateInputData("-1,14,0");

            ExecuteSimpleCommand(command);
        }

        private void WriteCalibrationValuesToUi(CmdGetCalibrationValues.Response calibration)
        {
            LblHMotorPolarityData.Text = EnumStringConverter.GetString(calibration.HorizontalMotorPolarity);
            LblHPolarityData.Text = EnumStringConverter.GetString(calibration.HorizontalPolarity);
            LblVPolarityData.Text = EnumStringConverter.GetString(calibration.VerticalPolarity);

            LblUpperLimitData.Text = calibration.UpperLimit.ToString();
            LblLowerLimitData.Text = calibration.LowerLimit.ToString();
            LblHomeData.Text = calibration.Home.ToString();
            LblCal7InData.Text = calibration.In7.ToString();
            LblCal10InData.Text = calibration.In10.ToString();
            LblCal12InData.Text = calibration.In12.ToString();
            LblScanEndData.Text = calibration.ScanEnd.ToString();
            LblHOffsetData.Text = calibration.HorizontalOffset.ToString();
        }

        private void BtnCalRefresh_Click(object sender, EventArgs e)
        {
            Utilities.CommandWrapper(ConnMonitor, async () =>
            {
                var nullResult = await new CmdGetCalibrationValues(Conn, Logger).ExecuteWithResult();

                if (nullResult != null)
                {
                    var result = (CmdGetCalibrationValues.Response)nullResult;

                    Utilities.WriteToUiFromThread(this, () =>
                    {
                        WriteCalibrationValuesToUi(result);
                    });
                }
            });
        }

        private void BtnCalibrate_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionCalibrationFirst(Conn, Logger));
        }

        private void BtnHomeClutch_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionHomeClutch(Conn, Logger));
        }

        private void BtnSkipForward_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionSkipForward(Conn, Logger));
        }

        private void BtnClearPlaylist_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetClearPlaylist(Conn, Logger));
        }

        private void BtnTsSkipBackwards_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionSkipBackward(Conn, Logger));
        }

        private void BtnTsClearProfile_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetClearProfile(Conn, Logger));
        }

        private void BtnTsAddTrack_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetAddTrackAtPosition(Conn, Logger));
        }

        private void BtnTsAddAllToPlaylist_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetAddProfileToPlaylist(Conn, Logger));
        }

        private void BtnTsExportProfile_Click(object sender, EventArgs e)
        {
            StringBuilder profileString = new StringBuilder();

            for (int i = 0; i < DgvProfile.Rows.Count; i++)
            {
                profileString.Append($"{DgvProfile.Rows[i].Cells[0].Value},{DgvProfile.Rows[i].Cells[2].Value}\n");
            }

            Utilities.SaveStringBuilderToFile(profileString, Constants.RecordProfileFileExtension);
        }

        private void BtnTsLoadProfile_Click(object sender, EventArgs e)
        {
            var fileContent = Utilities.OpenFile(Constants.RecordProfileFileExtension);

            if (fileContent.Item2 != "")
            {
                TrackSelectTabMonitor.Paused = true;

                Utilities.CommandWrapper(ConnMonitor, async () =>
                {
                    await Task.Delay(Constants.TrackSelectTabDataPollMs);

                    Utilities.WriteToUiFromThread(this, () =>
                    {
                        DgvProfile.Rows.Clear();
                    });

                    await Task.Delay(Constants.SendCommandDebounceMs);

                    string[] dataRows = fileContent.Item2.Split('\n');

                    if (dataRows.Length > 0)
                    {
                        ushort[] positions = new ushort[dataRows.Length - 1];

                        // - 1 to skip the empty row at the end
                        for (ushort i = 0; i < dataRows.Length - 1; i++)
                        {
                            string[] splitRow = dataRows[i].Split(',', 2);

                            ushort position = UInt16.Parse(splitRow[0]);
                            string name = splitRow[1];

                            positions[i] = position;

                            if (i == dataRows.Length - 2)
                            {
                                Utilities.WriteToUiFromThread(this, () =>
                                {
                                    DgvProfile.Rows.Add(position, "N/A", "Record End");
                                });
                            }
                            else
                            {
                                var track = i + 1;
                                Utilities.WriteToUiFromThread(this, () =>
                                {
                                    DgvProfile.Rows.Add(position, track, name);
                                });
                            }
                        }

                        var command = new CmdSetOverwriteRecordProfile(Conn, Logger);
                        command.UpdateInputData(positions);
                        await command.Execute();

                        await Task.Delay(Constants.SendCommandDebounceMs);

                        TrackSelectTabMonitor.Paused = false;
                    }
                });
            }
        }

        private void DgvProfile_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 3)
                {
                    var command = new CmdSetAddToPlaylist(Conn, Logger);
                    command.UpdateInputData((byte)e.RowIndex);
                    ExecuteSimpleCommand(command);
                }
                else
                {
                    if (e.RowIndex != DgvProfile.Rows.Count - 1)
                    {
                        var command = new CmdActionPlayAtTrackIndex(Conn, Logger);
                        command.UpdateInputData(e.RowIndex.ToString());
                        ExecuteSimpleCommand(command);
                    }
                }
            }
        }

        private void DgvPlaylist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                e.RowIndex >= 0)
            {
                var command = new CmdSetRemoveFromPlaylist(Conn, Logger);
                command.UpdateInputData((byte)e.RowIndex);
                ExecuteSimpleCommand(command);
            }
        }

        private void DgvProfile_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewTextBoxColumn &&
                e.RowIndex >= 0)
            {
                var command = new CmdSetPositionAtProfileIndex(Conn, Logger);
                command.UpdateInputData($"{e.RowIndex},{DgvProfile.Rows[e.RowIndex].Cells[0].Value}");
                ExecuteSimpleCommand(command);
            }
        }

        private void BtnTsPause_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionPauseUnpause(Conn, Logger));
        }

        private void BtnTsPlayReturn_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionPlayOrReturn(Conn, Logger));
        }

        private void ChkAutoPickup_Click(object sender, EventArgs e)
        {
            TrackSelectTabMonitor.Paused = true;

            Utilities.CommandWrapper(ConnMonitor, async () =>
            {
                await new CmdSetToggleAutoReturn(Conn, Logger).Execute();

                await Task.Delay(Constants.TrackSelectTabDataPollMs);

                TrackSelectTabMonitor.Paused = false;
            });
        }

        private void BtnCalibrateMaint_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdActionCalibrationMaint(Conn, Logger));
        }

        private void BtnScanRecord_Click(object sender, EventArgs e)
        {
            RecordScanner.Scan();
        }

        private void BtnClearRawProfile_Click(object sender, EventArgs e)
        {
            RecordScanner.Clear();
        }

        private void BtnExplortRawProfile_Click(object sender, EventArgs e)
        {
            RecordScanner.Export();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            Utilities.CommandWrapper(ConnMonitor, async () =>
            {
                var nullResult = await new CmdGetCalibrationValues(Conn, Logger).ExecuteWithResult();

                if (nullResult != null)
                {
                    var result = (CmdGetCalibrationValues.Response)nullResult;

                    Utilities.WriteToUiFromThread(this, () =>
                    {
                        WriteCalibrationValuesToUi(result);

                        EditCalibrationForm = new FrmEditCalibration(Conn, Logger, ConnMonitor, result, () => { BtnCalRefresh_Click(sender, e); });
                        EditCalibrationForm.Show();
                    });
                }
            });
        }

        private void BtnOpenDataViewer_Click(object sender, EventArgs e)
        {
            var newForm = new FrmSensorDataViewer();
            newForm.Show();
        }

        private void BtnAutoAlign_Click(object sender, EventArgs e)
        {
            RecordSensorAligner.Align();
        }

        private void btnToggleSensorLED_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetToggleLaser(Conn, Logger));
        }

        private void BtnToggleSensorSensitivity_Click(object sender, EventArgs e)
        {
            ExecuteSimpleCommand(new CmdSetToggleSensorSensitivity(Conn, Logger));
        }
    }
}
