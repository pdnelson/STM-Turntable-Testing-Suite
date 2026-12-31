using StmTestingSuite.Command;
using StmTestingSuite.Model.StmEnum;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace StmTestingSuite
{
    internal class AdvancedTabMonitor(
        Form mainForm,
        StmConnector conn,

        // Buttons
        Button btnPlay,
        Button btnPause,

        // Size
        RadioButton rad7In,
        RadioButton rad10In,
        RadioButton rad12In,
        RadioButton radSizeAuto,

        // Speed
        Label lblSpeedSetting,
        Label lblTargetSpeed,
        Label lblActualSpeed,

        // Positioning
        Label lblVerticalPos,
        Label lblHorizontalPos,
        Label lblActualHorizontalPos,
        Label lblLiftStatus,
        Label lblHomeStatus,
        Label lblClutchStatus,

        // Current Command
        Label lblCurrCommand,
        Label lblCurrSubCommand,
        Label lblCommandStatus,

        // Statistics
        Label lblUpTime,

        // Record sensor data
        Chart crtRecordSensor,
        Label lblSensorValue,
        Label lblSensorLedStatus,
        Label lblSensorSensitivityStatus

        )
    {
        Form Form { get; } = mainForm;
        StmConnector Conn { get; } = conn;

        // Buttons
        Button BtnPlay { get; } = btnPlay;
        Button BtnPause { get; } = btnPause;

        // Size
        RadioButton Rad7In { get; } = rad7In;
        RadioButton Rad10In { get; } = rad10In;
        RadioButton Rad12In { get; } = rad12In;
        RadioButton RadSizeAuto { get; } = radSizeAuto;

        // Speed
        Label LblSpeedSetting { get; } = lblSpeedSetting;
        Label LblTargetSpeed { get; } = lblTargetSpeed;
        Label LblActualSpeed { get; } = lblActualSpeed;

        // Positioning
        Label LblVerticalPos { get; } = lblVerticalPos;
        Label LblHorizontalPos { get; } = lblHorizontalPos;
        Label LblActualHorizontalPos { get; } = lblActualHorizontalPos;
        Label LblLiftStatus { get; } = lblLiftStatus;
        Label LblHomeStatus { get; } = lblHomeStatus;
        Label LblClutchStatus { get; } = lblClutchStatus;

        // Current Command
        Label LblCurrCommand { get; } = lblCurrCommand;
        Label LblCurrSubCommand { get; } = lblCurrSubCommand;
        Label LblCommandStatus { get; } = lblCommandStatus;

        // Statistics
        Label LblUpTime { get; } = lblUpTime;

        // Record Sensor
        Chart CrtRecordSensor { get; } = crtRecordSensor;
        Label LblSensorValue { get; } = lblSensorValue;
        Label LblSensorLedStatus { get; } = lblSensorLedStatus;
        Label LblSensorSensitivityStatus { get; } = lblSensorSensitivityStatus;

        public bool Running { get; set; } = false;

        public bool Paused { get; set; } = false;

        public void Start()
        {
            var dataCommand = new CmdGetAdvancedSuiteData(Conn, null);
            Running = true;

            Task monitoringTask = new(async () =>
            {
                while(Running)
                {
                    if(!Paused)
                    {
                        CmdGetAdvancedSuiteData.Response? data = await dataCommand.ExecuteWithResult();

                        if (data != null)
                        {
                            UpdateUserInterface((CmdGetAdvancedSuiteData.Response)data);
                        }
                    }

                    await Task.Delay(Constants.AdvancedTabDataPollMs);
                }
            });

            monitoringTask.Start();
        }

        public void Stop()
        {
            Running = false;
        }

        private void UpdateUserInterface(CmdGetAdvancedSuiteData.Response data)
        {
            Utilities.WriteToUiFromThread(Form, () =>
            {
                // Buttons
                if(data.LiftStatus == LiftStatus.LIFTED)
                {
                    BtnPause.Text = "Lower";
                } else
                {
                    BtnPause.Text = "Lift";
                }

                if(data.HomeStatus == HomeStatus.HOMED)
                {
                    BtnPlay.Text = "Play";
                } else
                {
                    BtnPlay.Text = "Return";
                }

                // Size
                Rad7In.Checked = data.SizeSetting == SizeOption.IN_7;
                Rad10In.Checked = data.SizeSetting == SizeOption.IN_10;
                Rad12In.Checked = data.SizeSetting == SizeOption.IN_12;
                RadSizeAuto.Checked = data.SizeSetting == SizeOption.AUTO;

                // Speed
                LblSpeedSetting.Text = data.SpeedSetting.GetString();
                LblTargetSpeed.Text = data.SpeedTarget + " RPM";
                LblActualSpeed.Text = "0.0 RPM";

                // Positioning
                LblVerticalPos.Text = data.VerticalPosition.ToString();
                LblHorizontalPos.Text = data.NormalizedHorizontalPosition.ToString();
                LblActualHorizontalPos.Text = data.ActualHorizontalPosition.ToString();
                LblLiftStatus.Text = data.LiftStatus.GetString();
                LblHomeStatus.Text = data.HomeStatus.GetString();
                LblClutchStatus.Text = data.ClutchStatus.GetString();

                // Current Command
                LblCurrCommand.Text = data.CommandId.GetString();
                LblCurrSubCommand.Text = data.SubCommandId.GetString();
                LblCommandStatus.Text = data.CommandStatus.GetString();

                // Record Sensor
                CrtRecordSensor.Series[0].Points.Add(data.PhotoDiodeValue);

                if (CrtRecordSensor.Series[0].Points.Count > 25)
                {
                    CrtRecordSensor.Series[0].Points.RemoveAt(0);
                    CrtRecordSensor.ResetAutoValues();
                }

                LblSensorValue.Text = data.PhotoDiodeValue.ToString();

                if(data.HeadshellLEDStatus)
                {
                    LblSensorLedStatus.Text = "OFF";
                } else
                {
                    LblSensorLedStatus.Text = "ON";
                }

                LblSensorSensitivityStatus.Text = data.SensorSensitivity.GetString();

                // Statistics
                LblUpTime.Text = Utilities.secondsToTimeString(data.UpTimeSeconds);
            });
        }
    }
}
