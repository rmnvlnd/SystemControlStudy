namespace SystemControlStudy
{
    partial class FormGuard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnNewVisitor = new System.Windows.Forms.Button();
            this.btnIssuePass = new System.Windows.Forms.Button();
            this.btnViewPasses = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dgvVisitors = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurpose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCabinet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.timerRefresh = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitors)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Text = "Кабинет охраны — Текущие посетители";

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 60);
            this.lblSearch.Text = "Поиск:";

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(65, 57);
            this.txtSearch.Size = new System.Drawing.Size(200, 23);

            // btnNewVisitor
            this.btnNewVisitor.Location = new System.Drawing.Point(280, 55);
            this.btnNewVisitor.Size = new System.Drawing.Size(190, 28);
            this.btnNewVisitor.Text = "Зарегистрировать посетителя";

            // btnIssuePass
            this.btnIssuePass.Location = new System.Drawing.Point(478, 55);
            this.btnIssuePass.Size = new System.Drawing.Size(130, 28);
            this.btnIssuePass.Text = "Выдать пропуск";
            this.btnIssuePass.Enabled = false;

            // btnViewPasses
            this.btnViewPasses.Location = new System.Drawing.Point(616, 55);
            this.btnViewPasses.Size = new System.Drawing.Size(140, 28);
            this.btnViewPasses.Text = "Журнал пропусков";

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(764, 55);
            this.btnRefresh.Size = new System.Drawing.Size(90, 28);
            this.btnRefresh.Text = "Обновить";

            // btnExit
            this.btnExit.Location = new System.Drawing.Point(862, 55);
            this.btnExit.Size = new System.Drawing.Size(80, 28);
            this.btnExit.Text = "Выйти";

            // dgvVisitors
            this.dgvVisitors.AllowUserToAddRows = false;
            this.dgvVisitors.AllowUserToDeleteRows = false;
            this.dgvVisitors.ReadOnly = true;
            this.dgvVisitors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVisitors.MultiSelect = false;
            this.dgvVisitors.Location = new System.Drawing.Point(12, 92);
            this.dgvVisitors.Size = new System.Drawing.Size(960, 480);
            this.dgvVisitors.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvVisitors.RowHeadersVisible = false;
            this.dgvVisitors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVisitors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colFIO, this.colTime, this.colPurpose,
                this.colCabinet, this.colPass, this.colStatus });

            this.colId.Name = "colId";           this.colId.HeaderText = "#";            this.colId.FillWeight = 5;
            this.colFIO.Name = "colFIO";          this.colFIO.HeaderText = "ФИО";         this.colFIO.FillWeight = 22;
            this.colTime.Name = "colTime";        this.colTime.HeaderText = "Время";      this.colTime.FillWeight = 10;
            this.colPurpose.Name = "colPurpose";  this.colPurpose.HeaderText = "Цель";    this.colPurpose.FillWeight = 20;
            this.colCabinet.Name = "colCabinet";  this.colCabinet.HeaderText = "Кабинет"; this.colCabinet.FillWeight = 10;
            this.colPass.Name = "colPass";        this.colPass.HeaderText = "Пропуск №";  this.colPass.FillWeight = 14;
            this.colStatus.Name = "colStatus";    this.colStatus.HeaderText = "Статус";   this.colStatus.FillWeight = 10;

            // lblCount
            this.lblCount.AutoSize = false;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblCount.Location = new System.Drawing.Point(12, 580);
            this.lblCount.Size = new System.Drawing.Size(960, 20);
            this.lblCount.Text = "Загрузка...";

            // timerRefresh
            this.timerRefresh.Interval = 30000;

            // FormGuard
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnNewVisitor);
            this.Controls.Add(this.btnIssuePass);
            this.Controls.Add(this.btnViewPasses);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.dgvVisitors);
            this.Controls.Add(this.lblCount);
            this.Name = "FormGuard";
            this.Text = "Кабинет охраны";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnNewVisitor;
        private System.Windows.Forms.Button btnIssuePass;
        private System.Windows.Forms.Button btnViewPasses;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataGridView dgvVisitors;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurpose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCabinet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Timer timerRefresh;
    }
}
