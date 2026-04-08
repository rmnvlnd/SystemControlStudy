using System;
using System.Windows.Forms;

namespace SystemControlStudy
{
    public partial class FormRegisterUser : Form
    {
        public FormRegisterUser()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
            btnSave.Click += Save_Click;
            this.AcceptButton = btnSave;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            { MessageBox.Show("Заполните обязательные поля (*).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (txtPassword.Text != txtConfirm.Text)
            { MessageBox.Show("Пароли не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                int roleId = cmbRole.SelectedIndex == 0 ? 2 : 1;
                DatabaseHelper.RegisterUser(txtLogin.Text.Trim(), txtPassword.Text,
                    txtFullName.Text.Trim(), "", roleId, txtPost.Text.Trim());
                MessageBox.Show("Пользователь добавлен!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
