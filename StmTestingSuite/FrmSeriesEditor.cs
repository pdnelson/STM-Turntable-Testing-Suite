using System.Windows.Forms.DataVisualization.Charting;

namespace StmTestingSuite
{
    public partial class FrmSeriesEditor : Form
    {
        private Chart? Chart;
        private Action? ClearImages;

        public FrmSeriesEditor(Chart chart, Action clearImages)
        {
            InitializeComponent();
            Chart = chart;
            ClearImages = clearImages;
            RefreshEntries();
        }

        public void RefreshEntries()
        {
            if (Chart == null) return;
            DgvSeriesEditor.Rows.Clear();
            foreach (var series in Chart.Series)
            {
                DgvSeriesEditor.Rows.Add(series.Name, series.Enabled);
            }
        }

        private void DgvSeriesEditor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var column = ((DataGridView)sender).Columns[e.ColumnIndex];

            if (column is DataGridViewButtonColumn)
            {
                DgvSeriesEditor.Rows.RemoveAt(e.RowIndex);
                Chart?.Series.RemoveAt(e.RowIndex);
                if(DgvSeriesEditor.RowCount == 0)
                {
                    ClearImages?.Invoke();
                }
            } 
            else if(column is DataGridViewCheckBoxColumn)
            {
                var cell = DgvSeriesEditor.Rows[e.RowIndex].Cells[1];

                if (cell != null && cell.Value != null)
                {
                    cell.Value = !(bool)cell.Value;
                    Chart?.Series[e.RowIndex].Enabled = (bool)cell.Value;
                }
            }
        }
    }
}
