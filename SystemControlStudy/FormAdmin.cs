using System;
using System.Drawing;
using System.Windows.Forms;

namespace SystemControlStudy
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
            SetupEvents();
        }

        private void SetupEvents()
        {
            this.Load            += FormAdmin_Load;
            btnExit.Click        += (s, e) => this.Close();
            btnAddUser.Click     += BtnAddUser_Click;
            btnBlockUser.Click   += BtnBlockUser_Click;
            btnDeleteUser.Click  += BtnDeleteUser_Click;
            btnChangePass.Click  += BtnChangePass_Click;
            btnZoneOpen.Click    += (s, e) => SetZone("open");
            btnZoneRestrict.Click += (s, e) => SetZone("restricted");
            btnZoneLock.Click    += (s, e) => SetZone("locked");
            btnRefreshLog.Click  += (s, e) => LoadLog();
            btnOpenAnalytics.Click += (s, e) => new FormAnalytics().Show();
            tabControl.SelectedIndexChanged += (s, e) => OnTabChanged();

            StyleGrid(dgvUsers);
            StyleGrid(dgvZones);
            StyleGrid(dgvLog);

            dgvUsers.CellFormatting += DgvUsers_CellFormatting;
            dgvZones.CellFormatting += DgvZones_CellFormatting;
            dgvLog.CellFormatting   += DgvLog_CellFormatting;
        }

        private void StyleGrid(DataGridView g)
        {
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            g.EnableHeadersVisualStyles = false;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 228, 247);
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            lblTitle.Text = string.Format("⚙  ПАНЕЛЬ АДМИНИСТРАТОРА  |  {0}", Program.CurrentUser.FullName);
            lblStatus.Text = string.Format("● MySQL: access_control_db  |  Сессия: {0}  |  {1:dd.MM.yyyy HH:mm}",
                Program.CurrentUser.Login, DateTime.Now);
            LoadUsers();
        }

        private void OnTabChanged()
        {
            switch (tabControl.SelectedIndex)
            {
                case 0: LoadUsers(); break;
                case 1: LoadZones(); break;
                case 2: LoadLog();   break;
            }
        }

        // ── Пользователи ──────────────────────────────
        private void LoadUsers()
        {
            try
            {
                dgvUsers.Rows.Clear();
                foreach (var u in DatabaseHelper.GetAllUsers())
                {
                    int idx = dgvUsers.Rows.Add(
                        u.Id, u.FullName, u.Login, u.RoleName, u.Post,
                        u.LastLogin.HasValue ? u.LastLogin.Value.ToString("dd.MM.yyyy HH:mm") : "—",
                        u.IsActive ? "Активен" : "Заблокирован");
                    dgvUsers.Rows[idx].Tag = u;
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void DgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvUsers.Columns["colUStatus"].Index && e.Value != null)
            {
                if (e.Value.ToString() == "Активен")
                    e.CellStyle.ForeColor = Color.FromArgb(16, 124, 16);
                else
                    e.CellStyle.ForeColor = Color.FromArgb(197, 15, 31);
            }
        }

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            new FormRegisterUser().ShowDialog(this);
            LoadUsers();
        }

        private void BtnBlockUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            if (!(dgvUsers.SelectedRows[0].Tag is User u)) return;
            if (u.Id == Program.CurrentUser.Id) { MessageBox.Show("Нельзя заблокировать себя."); return; }
            try { DatabaseHelper.ToggleUserActive(u.Id, false, Program.CurrentUser.Id); LoadUsers(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            if (!(dgvUsers.SelectedRows[0].Tag is User u)) return;
            if (u.Id == Program.CurrentUser.Id) { MessageBox.Show("Нельзя удалить себя."); return; }
            if (MessageBox.Show(string.Format("Удалить пользователя «{0}»?", u.FullName),
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { DatabaseHelper.DeleteUser(u.Id, Program.CurrentUser.Id); LoadUsers(); }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private void BtnChangePass_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            if (!(dgvUsers.SelectedRows[0].Tag is User u)) return;
            string newPass = PromptPassword(string.Format("Новый пароль для {0}:", u.FullName));
            if (string.IsNullOrWhiteSpace(newPass)) return;
            try { DatabaseHelper.ChangePassword(u.Id, newPass, Program.CurrentUser.Id);
                  MessageBox.Show("Пароль изменён.", "Успешно"); }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Зоны ──────────────────────────────────────
        private void LoadZones()
        {
            try
            {
                dgvZones.Rows.Clear();
                foreach (var z in DatabaseHelper.GetZones())
                {
                    int idx = dgvZones.Rows.Add(z.Id, z.Name, z.Description, z.Floor, z.AccessLevel);
                    dgvZones.Rows[idx].Tag = z;
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void DgvZones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvZones.Columns["colZLevel"].Index && e.Value != null)
            {
                switch (e.Value.ToString())
                {
                    case "open":        e.CellStyle.ForeColor = Color.FromArgb(16,124,16);  e.Value = "Открыта"; break;
                    case "restricted":  e.CellStyle.ForeColor = Color.FromArgb(200,100,0);  e.Value = "Ограничена"; break;
                    case "locked":      e.CellStyle.ForeColor = Color.FromArgb(197,15,31);  e.Value = "Заблокирована"; break;
                }
            }
        }

        private void SetZone(string level)
        {
            if (dgvZones.SelectedRows.Count == 0) { MessageBox.Show("Выберите зону."); return; }
            if (!(dgvZones.SelectedRows[0].Tag is AccessZone z)) return;
            try { DatabaseHelper.UpdateZoneLevel(z.Id, level, Program.CurrentUser.Id); LoadZones(); }
            catch (Exception ex) { ShowError(ex); }
        }

        // ── Журнал ────────────────────────────────────
        private void LoadLog()
        {
            try
            {
                dgvLog.Rows.Clear();
                foreach (var entry in DatabaseHelper.GetSystemLog(200))
                    dgvLog.Rows.Add(
                        entry.EventTime.ToString("dd.MM.yyyy HH:mm:ss"),
                        entry.EventType, entry.Message, entry.UserName);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void DgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvLog.Columns["colLType"].Index && e.Value != null)
            {
                switch (e.Value.ToString())
                {
                    case "login":    e.CellStyle.ForeColor = Color.FromArgb(16,124,16);  e.Value = "ВХОД"; break;
                    case "logout":   e.CellStyle.ForeColor = Color.FromArgb(197,15,31);  e.Value = "ВЫХОД"; break;
                    case "register": e.CellStyle.ForeColor = Color.FromArgb(0,120,212);  e.Value = "РЕГИСТР."; break;
                    case "pass_issue": e.CellStyle.ForeColor = Color.FromArgb(0,120,212); e.Value = "ПРОПУСК"; break;
                    case "warning":  e.CellStyle.ForeColor = Color.FromArgb(150,90,0);   e.Value = "ПРЕДУПР."; break;
                    case "system":   e.CellStyle.ForeColor = Color.Gray;                 e.Value = "СИСТЕМА"; break;
                }
            }
        }

        // ── Helpers ───────────────────────────────────
        private string PromptPassword(string prompt)
        {
            var f = new Form { Width = 340, Height = 150, StartPosition = FormStartPosition.CenterParent,
                Text = "Ввод пароля", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            var lbl = new Label { Text = prompt, Dock = DockStyle.Top, Height = 36, Padding = new Padding(10, 8, 0, 0) };
            var tb  = new TextBox { Dock = DockStyle.Top, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10f) };
            var pnl = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 38, FlowDirection = FlowDirection.RightToLeft };
            var ok  = new Button { Text = "ОК", Width = 80, Height = 28, DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(0,120,212), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            ok.FlatAppearance.BorderSize = 0;
            var cx  = new Button { Text = "Отмена", Width = 80, Height = 28, DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat };
            pnl.Controls.AddRange(new Control[] { ok, cx });
            f.Controls.AddRange(new Control[] { pnl, tb, lbl });
            f.AcceptButton = ok; f.CancelButton = cx;
            return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }

        private void ShowError(Exception ex) =>
            MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
