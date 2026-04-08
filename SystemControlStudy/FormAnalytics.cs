using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SystemControlStudy
{
    public partial class FormAnalytics : Form
    {
        public FormAnalytics()
        {
            InitializeComponent();

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value   = DateTime.Today;

            btnLoad.Click  += (s, e) => LoadData();
            btnToday.Click += (s, e) => { dtpFrom.Value = DateTime.Today; LoadData(); };
            btnWeek.Click  += (s, e) => { dtpFrom.Value = DateTime.Today.AddDays(-7); LoadData(); };
            btnMonth.Click += (s, e) => { dtpFrom.Value = DateTime.Today.AddMonths(-1); LoadData(); };

            SetupCharts();
            LoadData();
        }

        private void SetupCharts()
        {
            // chartBar
            var areaBar = new ChartArea("main") { BackColor = Color.White };
            areaBar.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            areaBar.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartBar.ChartAreas.Add(areaBar);
            chartBar.Series.Add(new Series("Дни") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(0, 120, 212) });
            chartBar.BackColor = Color.White;

            // chartPie
            var areaPie = new ChartArea("main") { BackColor = Color.White };
            chartPie.ChartAreas.Add(areaPie);
            var sPie = new Series("Категории") { ChartType = SeriesChartType.Doughnut };
            sPie["DoughnutRadius"] = "35";
            chartPie.Series.Add(sPie);
            chartPie.Legends.Add(new Legend { Font = new Font("Segoe UI", 7f), BackColor = Color.Transparent });
            chartPie.BackColor = Color.White;

            // chartLine
            var areaLine = new ChartArea("main") { BackColor = Color.White };
            areaLine.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            areaLine.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartLine.ChartAreas.Add(areaLine);
            chartLine.Series.Add(new Series("Часы") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(0, 120, 212) });
            chartLine.BackColor = Color.White;
        }

        private void LoadData()
        {
            try
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to   = dtpTo.Value.Date;
                int days = Math.Max(1, (int)(to - from).TotalDays + 1);

                int total      = DatabaseHelper.GetTotalVisitors(from, to);
                int violations = DatabaseHelper.GetViolationsCount(from, to);

                lblTotalVal.Text = total.ToString();
                lblAvgVal.Text   = (total / (double)days).ToString("F1");
                lblViolVal.Text  = violations.ToString();

                // По дням
                chartBar.Series["Дни"].Points.Clear();
                int max = 0;
                foreach (DataRow row in DatabaseHelper.GetVisitorsByDay(from, to).Rows)
                {
                    int cnt = Convert.ToInt32(row["total"]);
                    chartBar.Series["Дни"].Points.AddXY(
                        Convert.ToDateTime(row["visit_date"]).ToString("dd.MM"), cnt);
                    if (cnt > max) max = cnt;
                }
                lblMaxVal.Text = max.ToString();

                // По целям
                chartPie.Series["Категории"].Points.Clear();
                var colors = new[] { Color.FromArgb(0,120,212), Color.FromArgb(16,124,16), Color.FromArgb(216,59,1), Color.FromArgb(135,100,184), Color.FromArgb(0,164,180) };
                int ci = 0;
                foreach (DataRow row in DatabaseHelper.GetVisitorsByPurpose(from, to).Rows)
                {
                    int idx = chartPie.Series["Категории"].Points.AddXY(
                        row["visit_purpose"].ToString(), Convert.ToInt32(row["total"]));
                    chartPie.Series["Категории"].Points[idx].Color = colors[ci++ % colors.Length];
                }

                // По часам
                chartLine.Series["Часы"].Points.Clear();
                for (int h = 8; h <= 21; h++)
                {
                    int cnt = 0;
                    foreach (DataRow row in DatabaseHelper.GetVisitorsByHour(from, to).Rows)
                        if (Convert.ToInt32(row["hour_of_day"]) == h) { cnt = Convert.ToInt32(row["total"]); break; }
                    chartLine.Series["Часы"].Points.AddXY(h + ":00", cnt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
