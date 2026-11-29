namespace StmTestingSuite.Model
{
    public struct RawRecordProfile
    {
        public RawRecordProfile(string fileData)
        {
            Profile = [];
            StartX = 0;
            EndX = 0;

            if(fileData == string.Empty)
            {
                return;
            }

            var dataRow = fileData.Split('\n');

            if(dataRow.Length == 0)
            {
                return;
            }

            try
            {
                StartX = UInt16.Parse(dataRow[0].Split(',')[0]);
                EndX = UInt16.Parse(dataRow[^2].Split(',')[0]);
            }
            catch
            {
                StartX = 0;
                return;
            }

            try
            {
                Profile = new ushort[EndX - StartX];
                for (int i = 0; i < Profile.Length; i++)
                {
                    Profile[i] = UInt16.Parse(dataRow[i].Split(',')[1]);
                }
            } catch
            {
                Profile = [];
            }
        }

        public ushort[] Profile { get; }
        public ushort StartX { get; }
        public ushort EndX { get; }

        public readonly List<Point> GetPoints()
        {
            Point[] points = new Point[Profile.Length];

            for (int i = 0; i < Profile.Length; i++)
            {
                points[i] = new Point(StartX + i, Profile[i]);
            }

            return [.. points];
        }

    }
}
