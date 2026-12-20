namespace StmTestingSuite
{
    public partial class FrmRecordSensorAligner : Form
    {
        private readonly RecordSensorAligner RecordSensorAligner;

        public FrmRecordSensorAligner(StmConnector conn, StmLogger logger, ConnectionMonitor connMonitor, Action? beforeClose)
        {
            InitializeComponent();
            RecordSensorAligner = new RecordSensorAligner(this, conn, connMonitor, logger, CrtRecordSensorAlignment, BtnAutoAlign, LblStartData, LblEndData, LblHeightData, LblUpperLimitData);
        }

        private void BtnAutoAlign_Click(object sender, EventArgs e)
        {
            RecordSensorAligner.Align();
        }
    }
}
