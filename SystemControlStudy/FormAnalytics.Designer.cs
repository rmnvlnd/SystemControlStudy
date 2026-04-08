namespace SystemControlStudy
{
    partial class FormAnalytics
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnWeek = new System.Windows.Forms.Button();
            this.btnMonth = new System.Windows.Forms.Button();

            // Метрики
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblAvgCaption = new System.Windows.Forms.Label();
            this.lblAvgVal = new System.Windows.Forms.Label();
            this.lblMaxCaption = new System.Windows.Forms.Label();
            this.lblMaxVal = new System.Windows.Forms.Label();
            this.lblViolCaption = new System.Windows.Forms.Label();
            this.lblViolVal = new System.Windows.Forms.Label();

            // Графики
            this.panelCharts = new System.Windows.Forms.Panel();
            this.panelBar = new System.Windows.Forms.Panel();
            this.lblBarTitle = new System.Windows.Forms.Label();
            this.chartBar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelPie = new System.Windows.Forms.Panel();
            this.lblPieTitle = new System.Windows.Forms.Label();
            this.chartPie = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelLine = new System.Windows.Forms.Panel();
            this.lblLineTitle = new System.Windows.Forms.Label();
            this.chartLine = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)(this.chartBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPie)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLine)).BeginInit();
            this.panelStats.SuspendLayout();
            this.panelCharts.SuspendLayout();
            this.panelBar.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelPie.SuspendLayout();
            this.panelLine.SuspendLayout();
            this.SuspendLayout();

            // ── Заголовок ──
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Text = "Аналитика посещаемости";

            // ── Фильтр ──
            this.lblFrom.AutoSize = true; this.lblFrom.Location = new System.Drawing.Point(10, 46); this.lblFrom.Text = "С:";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(28, 42); this.dtpFrom.Size = new System.Drawing.Size(105, 23);

            this.lblTo.AutoSize = true; this.lblTo.Location = new System.Drawing.Point(140, 46); this.lblTo.Text = "По:";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(162, 42); this.dtpTo.Size = new System.Drawing.Size(105, 23);

            this.btnToday.Location = new System.Drawing.Point(276, 42); this.btnToday.Size = new System.Drawing.Size(70, 26); this.btnToday.Text = "Сегодня";
            this.btnWeek.Location  = new System.Drawing.Point(352, 42); this.btnWeek.Size  = new System.Drawing.Size(70, 26); this.btnWeek.Text  = "Неделя";
            this.btnMonth.Location = new System.Drawing.Point(428, 42); this.btnMonth.Size = new System.Drawing.Size(70, 26); this.btnMonth.Text = "Месяц";
            this.btnLoad.Location  = new System.Drawing.Point(506, 42); this.btnLoad.Size  = new System.Drawing.Size(90, 26);  this.btnLoad.Text  = "Загрузить";

            // ── Панель метрик ──
            this.panelStats.Location = new System.Drawing.Point(10, 78);
            this.panelStats.Size = new System.Drawing.Size(980, 70);
            this.panelStats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Карточка 1
            this.lblTotalCaption.AutoSize = true; this.lblTotalCaption.Location = new System.Drawing.Point(20, 10); this.lblTotalCaption.Text = "Всего за период"; this.lblTotalCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalVal.AutoSize = true; this.lblTotalVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold); this.lblTotalVal.Location = new System.Drawing.Point(20, 28); this.lblTotalVal.Text = "—";

            // Карточка 2
            this.lblAvgCaption.AutoSize = true; this.lblAvgCaption.Location = new System.Drawing.Point(220, 10); this.lblAvgCaption.Text = "Среднее в день"; this.lblAvgCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblAvgVal.AutoSize = true; this.lblAvgVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold); this.lblAvgVal.Location = new System.Drawing.Point(220, 28); this.lblAvgVal.Text = "—";

            // Карточка 3
            this.lblMaxCaption.AutoSize = true; this.lblMaxCaption.Location = new System.Drawing.Point(420, 10); this.lblMaxCaption.Text = "Максимум за день"; this.lblMaxCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblMaxVal.AutoSize = true; this.lblMaxVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold); this.lblMaxVal.Location = new System.Drawing.Point(420, 28); this.lblMaxVal.Text = "—";

            // Карточка 4
            this.lblViolCaption.AutoSize = true; this.lblViolCaption.Location = new System.Drawing.Point(640, 10); this.lblViolCaption.Text = "Нарушений доступа"; this.lblViolCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblViolVal.AutoSize = true; this.lblViolVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold); this.lblViolVal.Location = new System.Drawing.Point(640, 28); this.lblViolVal.Text = "—";

            this.panelStats.Controls.Add(this.lblTotalCaption); this.panelStats.Controls.Add(this.lblTotalVal);
            this.panelStats.Controls.Add(this.lblAvgCaption);   this.panelStats.Controls.Add(this.lblAvgVal);
            this.panelStats.Controls.Add(this.lblMaxCaption);   this.panelStats.Controls.Add(this.lblMaxVal);
            this.panelStats.Controls.Add(this.lblViolCaption);  this.panelStats.Controls.Add(this.lblViolVal);

            // ── Панель графиков ──
            this.panelCharts.Location = new System.Drawing.Point(10, 158);
            this.panelCharts.Size = new System.Drawing.Size(980, 480);
            this.panelCharts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // panelBar (левый большой)
            this.panelBar.Location = new System.Drawing.Point(0, 0);
            this.panelBar.Size = new System.Drawing.Size(580, 480);
            this.panelBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.panelBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblBarTitle.AutoSize = true; this.lblBarTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBarTitle.Location = new System.Drawing.Point(8, 6); this.lblBarTitle.Text = "Посещаемость по дням";

            this.chartBar.Location = new System.Drawing.Point(0, 26);
            this.chartBar.Size = new System.Drawing.Size(578, 450);
            this.chartBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            this.panelBar.Controls.Add(this.lblBarTitle);
            this.panelBar.Controls.Add(this.chartBar);

            // panelRight (правая колонка)
            this.panelRight.Location = new System.Drawing.Point(588, 0);
            this.panelRight.Size = new System.Drawing.Size(392, 480);
            this.panelRight.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            // panelPie (верхний правый)
            this.panelPie.Location = new System.Drawing.Point(0, 0);
            this.panelPie.Size = new System.Drawing.Size(392, 235);
            this.panelPie.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblPieTitle.AutoSize = true; this.lblPieTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPieTitle.Location = new System.Drawing.Point(8, 6); this.lblPieTitle.Text = "Категории визитов";

            this.chartPie.Location = new System.Drawing.Point(0, 26);
            this.chartPie.Size = new System.Drawing.Size(390, 206);
            this.chartPie.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            this.panelPie.Controls.Add(this.lblPieTitle);
            this.panelPie.Controls.Add(this.chartPie);

            // panelLine (нижний правый)
            this.panelLine.Location = new System.Drawing.Point(0, 243);
            this.panelLine.Size = new System.Drawing.Size(392, 237);
            this.panelLine.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblLineTitle.AutoSize = true; this.lblLineTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLineTitle.Location = new System.Drawing.Point(8, 6); this.lblLineTitle.Text = "Активность по часам";

            this.chartLine.Location = new System.Drawing.Point(0, 26);
            this.chartLine.Size = new System.Drawing.Size(390, 208);
            this.chartLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            this.panelLine.Controls.Add(this.lblLineTitle);
            this.panelLine.Controls.Add(this.chartLine);

            this.panelRight.Controls.Add(this.panelPie);
            this.panelRight.Controls.Add(this.panelLine);
            this.panelCharts.Controls.Add(this.panelBar);
            this.panelCharts.Controls.Add(this.panelRight);

            // ── Form ──
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFrom); this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);   this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnToday); this.Controls.Add(this.btnWeek);
            this.Controls.Add(this.btnMonth); this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelCharts);
            this.Name = "FormAnalytics";
            this.Text = "Аналитика посещаемости";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            ((System.ComponentModel.ISupportInitialize)(this.chartBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPie)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLine)).EndInit();
            this.panelStats.ResumeLayout(false); this.panelStats.PerformLayout();
            this.panelCharts.ResumeLayout(false);
            this.panelBar.ResumeLayout(false); this.panelBar.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelPie.ResumeLayout(false); this.panelPie.PerformLayout();
            this.panelLine.ResumeLayout(false); this.panelLine.PerformLayout();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFrom; private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;   private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnLoad, btnToday, btnWeek, btnMonth;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblTotalCaption, lblTotalVal;
        private System.Windows.Forms.Label lblAvgCaption,   lblAvgVal;
        private System.Windows.Forms.Label lblMaxCaption,   lblMaxVal;
        private System.Windows.Forms.Label lblViolCaption,  lblViolVal;
        private System.Windows.Forms.Panel panelCharts;
        private System.Windows.Forms.Panel panelBar;
        private System.Windows.Forms.Label lblBarTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBar;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelPie;
        private System.Windows.Forms.Label lblPieTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPie;
        private System.Windows.Forms.Panel panelLine;
        private System.Windows.Forms.Label lblLineTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLine;
    }
}
