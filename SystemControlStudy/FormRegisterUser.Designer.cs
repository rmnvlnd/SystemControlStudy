namespace SystemControlStudy
{
    partial class FormRegisterUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblPost = new System.Windows.Forms.Label();
            this.txtPost = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblFullName.AutoSize = true; this.lblFullName.Location = new System.Drawing.Point(12, 15); this.lblFullName.Text = "ФИО *:";
            this.txtFullName.Location = new System.Drawing.Point(140, 12); this.txtFullName.Size = new System.Drawing.Size(220, 23);

            this.lblLogin.AutoSize = true; this.lblLogin.Location = new System.Drawing.Point(12, 48); this.lblLogin.Text = "Логин *:";
            this.txtLogin.Location = new System.Drawing.Point(140, 45); this.txtLogin.Size = new System.Drawing.Size(220, 23);

            this.lblPassword.AutoSize = true; this.lblPassword.Location = new System.Drawing.Point(12, 81); this.lblPassword.Text = "Пароль *:";
            this.txtPassword.Location = new System.Drawing.Point(140, 78); this.txtPassword.Size = new System.Drawing.Size(220, 23); this.txtPassword.UseSystemPasswordChar = true;

            this.lblConfirm.AutoSize = true; this.lblConfirm.Location = new System.Drawing.Point(12, 114); this.lblConfirm.Text = "Подтверждение *:";
            this.txtConfirm.Location = new System.Drawing.Point(140, 111); this.txtConfirm.Size = new System.Drawing.Size(220, 23); this.txtConfirm.UseSystemPasswordChar = true;

            this.lblRole.AutoSize = true; this.lblRole.Location = new System.Drawing.Point(12, 147); this.lblRole.Text = "Роль:";
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Location = new System.Drawing.Point(140, 144); this.cmbRole.Size = new System.Drawing.Size(220, 23);
            this.cmbRole.Items.AddRange(new object[] { "Охранник", "Администратор" });

            this.lblPost.AutoSize = true; this.lblPost.Location = new System.Drawing.Point(12, 180); this.lblPost.Text = "Пост / Отдел:";
            this.txtPost.Location = new System.Drawing.Point(140, 177); this.txtPost.Size = new System.Drawing.Size(220, 23);

            this.btnSave.Location = new System.Drawing.Point(140, 216); this.btnSave.Size = new System.Drawing.Size(120, 30); this.btnSave.Text = "Сохранить";
            this.btnCancel.Location = new System.Drawing.Point(268, 216); this.btnCancel.Size = new System.Drawing.Size(90, 30); this.btnCancel.Text = "Отмена"; this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.ClientSize = new System.Drawing.Size(380, 265);
            this.Controls.Add(this.lblFullName); this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblLogin); this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPassword); this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirm); this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblRole); this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblPost); this.Controls.Add(this.txtPost);
            this.Controls.Add(this.btnSave); this.Controls.Add(this.btnCancel);
            this.Name = "FormRegisterUser"; this.Text = "Добавить пользователя";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.CancelButton = this.btnCancel;
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblFullName; private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblLogin; private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword; private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm; private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblRole; private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblPost; private System.Windows.Forms.TextBox txtPost;
        private System.Windows.Forms.Button btnSave; private System.Windows.Forms.Button btnCancel;
    }
}
