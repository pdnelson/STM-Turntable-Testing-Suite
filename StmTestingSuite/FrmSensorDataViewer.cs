using StmTestingSuite.Model;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms.DataVisualization.Charting;

namespace StmTestingSuite
{
    public partial class FrmSensorDataViewer : Form
    {
        public const int ImageDimension = 225;
        public const int ImageExportPadding = 15;
        public const int ExportWidth = 1920;
        public const int ExportHeight = 1080;

        private List<Series> series = [];

        public FrmSensorDataViewer()
        {
            InitializeComponent();
            CboRemove.DataSource = series;
            CboRemove.DisplayMember = "Name";
            CrtComparison.ChartAreas[0].AxisY.Minimum = 0;
            CrtComparison.ChartAreas[0].AxisY.Maximum = 1023;
            CboRecordSide.SelectedItem = CboRecordSide.Items[0];
        }

        private void FrmSensorDataViewer_SizeChanged(object sender, EventArgs e)
        {
            // Position the X bounds based on the window size
            NumUpper.Location = new Point(this.Size.Width - 84, NumUpper.Location.Y);
            NumLower.Location = new Point(this.Size.Width - 146, NumLower.Location.Y);
            LblBounds.Location = new Point(this.Size.Width - 212, LblBounds.Location.Y);
            BtnExport.Location = new Point(this.Size.Width - 279, BtnExport.Location.Y);
            TxtChartName.Location = new Point(this.Size.Width - 451, TxtChartName.Location.Y);
            LblChartName.Location = new Point(this.Size.Width - 499, LblChartName.Location.Y);

            // Position the images based on the window size
            PicCoverArt.Location = new Point(this.Size.Width - 253, this.Size.Height - 276);
            PicLabel.Location = new Point(this.Size.Width - 253, this.Size.Height - 501);
            PicRecord.Location = new Point(this.Size.Width - 253, this.Size.Height - 726);

            // Resize the chart based on the window size
            if (this.Size.Width - 40 > 0 && this.Size.Height - 92 > 0)
            {
                CrtComparison.Size = new Size(this.Size.Width - 40, this.Size.Height - 92);
            }
        }

        private void AddSeries(string seriesName, string fileData)
        {
            var profile = new RawRecordProfile(fileData);

            if (profile.Profile.Length != 0)
            {
                var newSeries = new Series
                {
                    Name = seriesName,
                    ChartType = SeriesChartType.Line,
                    XValueType = ChartValueType.UInt32,
                    YValueType = ChartValueType.UInt32,
                    BorderWidth = 2
                };

                var points = profile.GetPoints();

                foreach (var point in points)
                {
                    newSeries.Points.AddXY(point.X, point.Y);
                }

                if (NumLower.Value == 0 || NumUpper.Value == 0)
                {
                    NumLower.Value = profile.StartX;
                    NumUpper.Value = profile.EndX;
                }

                CrtComparison.Series.Add(newSeries);
                series.Add(newSeries);
                CboRemove.DataSource = series.ToList();
                BtnRemove.Enabled = true;
                BtnClearAll.Enabled = true;
                BtnExport.Enabled = true;
            }
            else
            {
                MessageBox.Show("that profile file is probably corrupted");
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var fileContent = Utilities.OpenFile(Constants.CsvFileExtension);
                var directoryParts = fileContent.Item1.Split("\\");
                var name = directoryParts[^2];
                AddSeries(name, fileContent.Item2);
                PopulateArt(string.Join("\\", directoryParts.Take(directoryParts.Length - 1)));
            }
            catch
            {
                // do nothing
            }
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            CrtComparison.Series.Clear();
            series.Clear();
            CboRemove.DataSource = series.ToList();
            CboRemove.Text = string.Empty;
            BtnRemove.Enabled = false;
            BtnClearAll.Enabled = false;
            BtnExport.Enabled = false;
            HidePictureBox(PicCoverArt);
            HidePictureBox(PicLabel);
            HidePictureBox(PicRecord);
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            var deleteIndex = CrtComparison.Series.IndexOf(CboRemove.Text);
            series.RemoveAt(deleteIndex);
            CboRemove.DataSource = series.ToList();
            CrtComparison.Series.RemoveAt(deleteIndex);

            if (series.Count == 0)
            {
                BtnRemove.Enabled = false;
                BtnClearAll.Enabled = false;
                BtnExport.Enabled = false;
                PicCoverArt.Visible = false;
                HidePictureBox(PicCoverArt);
                HidePictureBox(PicLabel);
                HidePictureBox(PicRecord);
            }
        }

        private void NumUpper_ValueChanged(object sender, EventArgs e)
        {
            CrtComparison.ChartAreas[0].AxisX.Maximum = (double)NumUpper.Value;
        }

        private void NumLower_ValueChanged(object sender, EventArgs e)
        {
            CrtComparison.ChartAreas[0].AxisX.Minimum = (double)NumLower.Value;
        }

        private void BtnAddFolder_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog fbd = new FolderBrowserDialog();
            DialogResult result = fbd.ShowDialog();

            if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath) && CboRecordSide.SelectedItem != null)
            {
                string[] selectedDirectoryParts = fbd.SelectedPath.Split("\\");
                TxtChartName.Text = selectedDirectoryParts[^2] + " - Side " + CboRecordSide.SelectedItem;

                string[] files = Directory.GetFiles(fbd.SelectedPath, "*.csv", SearchOption.AllDirectories);

                foreach (var file in files)
                {
                    var fileDirectoryParts = file.Split("\\");
                    string fileName = fileDirectoryParts[^1];
                    string fileDirectory = fileDirectoryParts[^2];
                    string expectedFileName = (string)CboRecordSide.SelectedItem + ".csv";

                    if (fileName == expectedFileName)
                    {
                        AddSeries(fileDirectory, File.ReadAllText(file));
                    }
                }

                PopulateArt(fbd.SelectedPath);
            }
        }

        private void PopulateArt(string directory)
        {
            try
            {
                string[] selectedDirectoryParts = directory.Split("\\");
                string[] imageFiles = Directory.GetFiles(directory, "*.jpg", SearchOption.AllDirectories);

                if(imageFiles.Length == 0)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (imageFiles.Length == 0)
                        {
                            string parentDirectory = string.Join("\\", selectedDirectoryParts.Take(selectedDirectoryParts.Length - i));
                            imageFiles = Directory.GetFiles(parentDirectory, "*.jpg", SearchOption.AllDirectories);
                        }
                    }
                }

                // cover art
                string? coverDirectory = imageFiles.FirstOrDefault(f => f.EndsWith("cover.jpg"));
                if (coverDirectory != null)
                {
                    PicCoverArt.Image = FetchImage(coverDirectory);
                    PicCoverArt.Visible = true;
                }

                // label
                string? labelDirectory = imageFiles.FirstOrDefault(f => f.Contains("label") && f.EndsWith($"{CboRecordSide.SelectedItem}.jpg"));
                if (labelDirectory != null)
                {
                    PicLabel.Image = FetchImage(labelDirectory);
                    PicLabel.Visible = true;
                }

                // record
                string? recordDirectory = imageFiles.FirstOrDefault(f => f.Contains("record") && f.EndsWith($"{CboRecordSide.SelectedItem}.jpg"));
                if (recordDirectory != null)
                {
                    PicRecord.Image = FetchImage(recordDirectory);
                    PicRecord.Visible = true;
                }
            }
            catch { /* do nothin' */ }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new()
            {
                FileName = TxtChartName.Text
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var dataBitmap = new Bitmap(ExportWidth, ExportHeight);

                var oldSize = CrtComparison.Size;
                CrtComparison.Size = new Size(ExportWidth, ExportHeight);
                CrtComparison.DrawToBitmap(dataBitmap, new Rectangle(0, 0, ExportWidth, ExportHeight));
                CrtComparison.Size = oldSize;

                using (var bitmapEdit = Graphics.FromImage(dataBitmap))
                {
                    int x = ExportWidth - ImageDimension - ImageExportPadding;
                    int y = ExportHeight - ImageDimension - ImageExportPadding;

                    DrawImage(bitmapEdit, PicCoverArt, x, y);

                    y -= ImageDimension;
                    DrawImage(bitmapEdit, PicLabel, x, y);

                    y -= ImageDimension;
                    DrawImage(bitmapEdit, PicRecord, x, y);
                }

                dataBitmap.Save($"{dialog.FileName}.png", ImageFormat.Png);
                dataBitmap.Dispose();
            }
        }

        private void DrawImage(Graphics graphics, PictureBox image, int posX, int posY)
        {
            if(image.Image != null)
            {
                graphics.DrawImage(image.Image, new Rectangle(posX, posY, ImageDimension, ImageDimension), 0, 0, ImageDimension, ImageDimension, GraphicsUnit.Pixel);
            }
        }

        private void TxtChartName_TextChanged(object sender, EventArgs e)
        {
            CrtComparison.Titles.Clear();
            CrtComparison.Titles.Add(TxtChartName.Text);
        }

        public static Bitmap FetchImage(string directory)
        {
            Image image = Image.FromFile(directory);

            var destRect = new Rectangle(0, 0, ImageDimension, ImageDimension);
            var destImage = new Bitmap(ImageDimension, ImageDimension);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        private static void HidePictureBox(PictureBox p)
        {
            p.Visible = false;
            if (p.Image != null)
            {
                p.Image.Dispose();
                p.Image = null;
            }
        }
    }
}
