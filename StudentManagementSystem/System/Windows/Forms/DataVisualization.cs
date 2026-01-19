namespace System.Windows.Forms
{
    internal class DataVisualization
    {
        internal class Charting
        {
            public static object SeriesChartType { get; internal set; }

            internal class Chart
            {
            }

            internal class ChartArea
            {
                public ChartArea()
                {
                }
            }

            internal class Series
            {
                public object ChartType { get; set; }
                public string Name { get; set; }
            }
        }
    }
}