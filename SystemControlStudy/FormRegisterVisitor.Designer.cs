namespace SystemControlStudy
{
    partial class FormRegisterVisitor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFIO = new System.Windows.Forms.Label();
            this.txtFIO = new System.Windows.Forms.TextBox();
            this.lblDocType = new System.Windows.Forms.Label();
            this.cmbDocType = new System.Windows.Forms.ComboBox();
            this.lblDocNum = new System.Windows.Forms.Label();
            this.txtDocNum = new System.Windows.Forms.TextBox();
            this.lblPurpose = new System.Windows.Forms.Label();
            this.cmbPurpose = new System.Windows.Forms.ComboBox();
            this.lblCabinet = new System.Windows.Forms.Label();
            this.txtCabinet = new System.Windows.Forms.TextBox();
            this.lblZone = new System.Windows.Forms.Label();
            this.cmbZone = new System.Windows.Forms.ComboBox();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblFIO
            this.lblFIO.AutoSize = true;
            this.lblFIO.Location = new System.Drawing.Point(12, 15);
            this.lblFIO.Text = "Полное ФИО *:";

            // txtFIO
            this.txtFIO.Location = new System.Drawing.Point(160, 12);
            this.txtFIO.Size = new System.Drawing.Size(220, 23);

            // lblDocType
            this.lblDocType.AutoSize = true;
            this.lblDocType.Location = new System.Drawing.Point(12, 50);
            this.lblDocType.Text = "Тип документа:";

            // cmbDocType
            this.cmbDocType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDocType.Location = new System.Drawing.Point(160, 47);
            this.cmbDocType.Size = new System.Drawing.Size(220, 23);
            this.cmbDocType.Items.AddRange(new object[] { "Паспорт РФ", "СНИЛС", "Студенческий", "Удостоверение", "Другой" });

            // lblDocNum
            this.lblDocNum.AutoSize = true;
            this.lblDocNum.Location = new System.Drawing.Point(12, 85);
            this.lblDocNum.Text = "Номер документа:";

            // txtDocNum
            this.txtDocNum.Location = new System.Drawing.Point(160, 82);
            this.txtDocNum.Size = new System.Drawing.Size(220, 23);

            // lblPurpose
            this.lblPurpose.AutoSize = true;
            this.lblPurpose.Location = new System.Drawing.Point(12, 120);
            this.lblPurpose.Text = "Цель визита *:";

            // cmbPurpose
            this.cmbPurpose.Location = new System.Drawing.Point(160, 117);
            this.cmbPurpose.Size = new System.Drawing.Size(220, 23);
            this.cmbPurpose.Items.AddRange(new object[] { "Приёмная комиссия", "Трудоустройство", "Гости", "Родительское собрание", "Встреча с куратором", "Партнёры", "Другое" });

            // lblCabinet
            this.lblCabinet.AutoSize = true;
            this.lblCabinet.Location = new System.Drawing.Point(12, 155);
            this.lblCabinet.Text = "Кабинет:";

            // txtCabinet
            this.txtCabinet.Location = new System.Drawing.Point(160, 152);
            this.txtCabinet.Size = new System.Drawing.Size(220, 23);

            // lblZone
            this.lblZone.AutoSize = true;
            this.lblZone.Location = new System.Drawing.Point(12, 190);
            this.lblZone.Text = "Зона доступа:";

            // cmbZone
            this.cmbZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZone.Location = new System.Drawing.Point(160, 187);
            this.cmbZone.Size = new System.Drawing.Size(220, 23);

            // lblHost
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(12, 225);
            this.lblHost.Text = "Принимающий:";

            // txtHost
            this.txtHost.Location = new System.Drawing.Point(160, 222);
            this.txtHost.Size = new System.Drawing.Size(220, 23);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(160, 265);
            this.btnSave.Size = new System.Drawing.Size(140, 30);
            this.btnSave.Text = "Зарегистрировать";

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(308, 265);
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // Form
            this.ClientSize = new System.Drawing.Size(400, 315);
            this.Controls.Add(this.lblFIO);
            this.Controls.Add(this.txtFIO);
            this.Controls.Add(this.lblDocType);
            this.Controls.Add(this.cmbDocType);
            this.Controls.Add(this.lblDocNum);
            this.Controls.Add(this.txtDocNum);
            this.Controls.Add(this.lblPurpose);
            this.Controls.Add(this.cmbPurpose);
            this.Controls.Add(this.lblCabinet);
            this.Controls.Add(this.txtCabinet);
            this.Controls.Add(this.lblZone);
            this.Controls.Add(this.cmbZone);
            this.Controls.Add(this.lblHost);
            this.Controls.Add(this.txtHost);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "FormRegisterVisitor";
            this.Text = "Регистрация посетителя";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.CancelButton = this.btnCancel;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblFIO;
        private System.Windows.Forms.TextBox txtFIO;
        private System.Windows.Forms.Label lblDocType;
        private System.Windows.Forms.ComboBox cmbDocType;
        private System.Windows.Forms.Label lblDocNum;
        private System.Windows.Forms.TextBox txtDocNum;
        private System.Windows.Forms.Label lblPurpose;
        private System.Windows.Forms.ComboBox cmbPurpose;
        private System.Windows.Forms.Label lblCabinet;
        private System.Windows.Forms.TextBox txtCabinet;
        private System.Windows.Forms.Label lblZone;
        private System.Windows.Forms.ComboBox cmbZone;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
