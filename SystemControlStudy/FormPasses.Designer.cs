namespace SystemControlStudy
{
    partial class FormPasses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoad = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurpose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIssued = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(12, 14);
            this.lblFrom.Text = "С:";

            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(30, 10);
            this.dtpFrom.Size = new System.Drawing.Size(110, 23);

            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(150, 14);
            this.lblTo.Text = "По:";

            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(172, 10);
            this.dtpTo.Size = new System.Drawing.Size(110, 23);

            this.btnLoad.Location = new System.Drawing.Point(292, 8);
            this.btnLoad.Size = new System.Drawing.Size(100, 26);
            this.btnLoad.Text = "Загрузить";

            this.dgv.AllowUserToAddRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.RowHeadersVisible = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 44);
            this.dgv.Size = new System.Drawing.Size(880, 400);
            this.dgv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNum, this.colName, this.colPurpose, this.colZone,
                this.colIssued, this.colValid, this.colBy, this.colStatus });

            this.colNum.Name = "colNum";       this.colNum.HeaderText = "Пропуск №";       this.colNum.FillWeight = 12;
            this.colName.Name = "colName";     this.colName.HeaderText = "Посетитель";       this.colName.FillWeight = 18;
            this.colPurpose.Name = "colPurpose"; this.colPurpose.HeaderText = "Цель";        this.colPurpose.FillWeight = 16;
            this.colZone.Name = "colZone";     this.colZone.HeaderText = "Зона";             this.colZone.FillWeight = 12;
            this.colIssued.Name = "colIssued"; this.colIssued.HeaderText = "Выдан";          this.colIssued.FillWeight = 14;
            this.colValid.Name = "colValid";   this.colValid.HeaderText = "Действителен до"; this.colValid.FillWeight = 14;
            this.colBy.Name = "colBy";         this.colBy.HeaderText = "Выдал";              this.colBy.FillWeight = 12;
            this.colStatus.Name = "colStatus"; this.colStatus.HeaderText = "Статус";         this.colStatus.FillWeight = 10;

            this.ClientSize = new System.Drawing.Size(880, 460);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgv);
            this.Name = "FormPasses";
            this.Text = "Журнал пропусков";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurpose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIssued;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
