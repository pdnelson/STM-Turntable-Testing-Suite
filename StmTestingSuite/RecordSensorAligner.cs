using StmTestingSuite.Command;
using StmTestingSuite.Model.StmEnum;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace StmTestingSuite
{
    internal class RecordSensorAligner(
        Form mainForm, 
        StmConnector conn, 
        ConnectionMonitor connMonitor,
        StmLogger logger,
        Chart crtAlignment,
        Button btnAlign,
        Label lblStart,
        Label lblEnd,
        Label lblHeight,
        Label lblUpperLimit
        )
    {
        Form Form { get; } = mainForm;
        StmConnector Conn { get; } = conn;
        ConnectionMonitor ConnMonitor { get; } = connMonitor;
        StmLogger Logger { get; } = logger;
        Chart CrtAlignment { get; } = crtAlignment;
        Button BtnAlign { get; } = btnAlign;
        Label LblStart { get; } = lblStart;
        Label LblEnd { get; } = lblEnd;
        Label LblHeight { get; } = lblHeight;
        Label LblUpperLimit { get; } = lblUpperLimit;

        public bool Running { get; set; } = false;
        public ushort[] AlignmentCurve { get; set; } = [];

        public void Align()
        {
            Clear();
            BtnAlign.Enabled = false;

            Utilities.CommandWrapper(ConnMonitor, async () =>
            {
                // Scan the record
                await new CmdActionAlignRecordSensor(Conn, Logger).Execute();

                await Task.Delay(100);

                Running = true;

                CommandId? lastCommand = CommandId.ALIGN_RECORD_SENSOR;

                // Monitor record scanning
                while (lastCommand == CommandId.ALIGN_RECORD_SENSOR && Running)
                {
                    await Task.Delay(500);

                    lastCommand = await new CmdGetCurrentCommand(Conn, null).ExecuteWithResult();
                }

                if (lastCommand == CommandId.ERROR)
                {
                    var error = (await new CmdGetCommandStatus(Conn, null).ExecuteWithResult())?.GetString();

                    Utilities.WriteToUiFromThread(Form, () =>
                    {
                        MessageBox.Show(Form, $"Failed to align the record sensor: {error}", "Alignment Failed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    });
                }
                else
                {
                    // Grab the record profile and populate data
                    AlignmentCurve = await new CmdGetLastRecordSensorAlignment(Conn, Logger).ExecuteWithResult();
                    var alignmentResult = await new CmdGetAlignmentResult(Conn, Logger).ExecuteWithResult();
                    if(alignmentResult != null)
                    {
                        PopulateChart((CmdGetAlignmentResult.Response)alignmentResult);
                    }
                }

                Utilities.WriteToUiFromThread(Form, () =>
                {
                    BtnAlign.Enabled = true;
                });
                Running = false;
            });
        }

        public void Cancel()
        {
            Running = false;
        }

        public void Clear()
        {
            AlignmentCurve = [];
            CrtAlignment.Series[0].Points.Clear();
            LblStart.Text = "N/A";
            LblEnd.Text = "N/A";
            LblHeight.Text = "N/A";
            LblUpperLimit.Text = "N/A";
        }

        private void PopulateChart(CmdGetAlignmentResult.Response alignmentResult)
        {
            Utilities.WriteToUiFromThread(Form, () =>
            {
                for (ushort i = 0; i < AlignmentCurve.Length; i++)
                {
                    CrtAlignment.Series[0].Points.AddXY(i, AlignmentCurve[i]);
                }
                LblStart.Text = alignmentResult.MaxAlignmentIntensityStart.ToString();
                LblEnd.Text = alignmentResult.MaxAlignmentIntensityEnd.ToString();
                LblHeight.Text = (alignmentResult.MaxAlignmentIntensityEnd - alignmentResult.MaxAlignmentIntensityStart).ToString();
                LblUpperLimit.Text = alignmentResult.VerticalUpperLimit.ToString();
            });
        }
    }
}
