using System;
using System.Windows.Forms;

namespace SystemControlStudy
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            btnLogin.Click    += (s, e) => DoLogin();
            btnRegister.Click += (s, e) => MessageBox.Show("Для регистрации обратитесь к администратору.", "Регистрация");
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
        }

        private void DoLogin()
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            { ShowError("Заполните все поля"); return; }

            try
            {
                var user = DatabaseHelper.Login(txtLogin.Text.Trim(), txtPassword.Text);
                if (user == null)
                {
                    ShowError("Неверный логин или пароль");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Program.CurrentUser = user;
                this.Hide();

                if (user.RoleName == "Администратор")
                {
                    var form = new FormAdmin();
                    form.FormClosed += (s, ev) => this.Close();
                    form.Show();
                }
                else
                {
                    var form = new FormGuard();
                    form.FormClosed += (s, ev) => this.Close();
                    form.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД:\n\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text    = "⚠ " + msg;
            lblError.Visible = true;
        }
    }
}
