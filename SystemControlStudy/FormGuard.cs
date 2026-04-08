using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SystemControlStudy
{
    public partial class FormGuard : Form
    {
        private List<AccessZone> _zones;
        private int? _lastVisitorId = null;

        public FormGuard()
        {
            InitializeComponent();
            SetupEvents();
        }

        private void SetupEvents()
        {
            this.Load             += FormGuard_Load;
            btnNewVisitor.Click   += BtnNewVisitor_Click;
            btnIssuePass.Click    += BtnIssuePass_Click;
            btnViewPasses.Click   += BtnViewPasses_Click;
            btnRefresh.Click      += (s, e) => LoadVisitors();
            btnExit.Click         += (s, e) => this.Close();
            txtSearch.TextChanged += (s, e) => LoadVisitors();
            dgvVisitors.SelectionChanged += DgvVisitors_SelectionChanged;
            dgvVisitors.CellFormatting   += DgvVisitors_CellFormatting;
            timerRefresh.Tick += (s, e) => LoadVisitors();
            timerRefresh.Start();

            dgvVisitors.ColumnHeadersDefaultCellStyle.BackColor  = System.Drawing.Color.FromArgb(245, 245, 245);
            dgvVisitors.ColumnHeadersDefaultCellStyle.Font       = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            dgvVisitors.ColumnHeadersDefaultCellStyle.ForeColor  = System.Drawing.Color.FromArgb(80, 80, 80);
            dgvVisitors.EnableHeadersVisualStyles                = false;
            dgvVisitors.DefaultCellStyle.SelectionBackColor      = System.Drawing.Color.FromArgb(204, 228, 247);
            dgvVisitors.DefaultCellStyle.SelectionForeColor      = System.Drawing.Color.Black;
        }

        private void FormGuard_Load(object sender, EventArgs e)
        {
            lblTitle.Text = string.Format("Кабинет охраны — Охранник: {0}  |  {1}  |  {2:dd.MM.yyyy}",
                Program.CurrentUser.FullName, Program.CurrentUser.Post, DateTime.Now);
            LoadZones();
            LoadVisitors();
        }

        private void LoadZones()
        {
            try { _zones = DatabaseHelper.GetZones(); }
            catch { _zones = new List<AccessZone>(); }
        }

        private void LoadVisitors()
        {
            try
            {
                var list = DatabaseHelper.GetCurrentVisitors(txtSearch.Text);
                dgvVisitors.Rows.Clear();
                int active = 0, waiting = 0, exited = 0;

                foreach (var v in list)
                {
                    int idx = dgvVisitors.Rows.Add(
                        v.Id, v.FullName,
                        v.RegisteredAt.ToString("HH:mm"),
                        v.VisitPurpose, v.Cabinet,
                        v.PassNumber, v.Status);
                    dgvVisitors.Rows[idx].Tag = v;

                    if (v.Status == "Активен")  active++;
                    if (v.Status == "Ожидает") waiting++;
                    if (v.Status == "Вышел")   exited++;
                }

                lblCount.Text = string.Format(
                    "● БД подключена  |  Охранник: {0}  |  Активных: {1}  Ожидает: {2}  Вышли: {3}  Всего: {4}",
                    Program.CurrentUser.FullName, active, waiting, exited, list.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvVisitors_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != dgvVisitors.Columns["colStatus"].Index || e.Value == null) return;
            switch (e.Value.ToString())
            {
                case "Активен":
                    e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(16, 124, 16);
                    e.CellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
                    break;
                case "Ожидает":
                    e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(122, 92, 0);
                    break;
                case "Вышел":
                    e.CellStyle.ForeColor = System.Drawing.Color.FromArgb(197, 15, 31);
                    break;
            }
        }

        private void DgvVisitors_SelectionChanged(object sender, EventArgs e)
        {
            btnIssuePass.Enabled = dgvVisitors.SelectedRows.Count > 0;
        }

        private void BtnNewVisitor_Click(object sender, EventArgs e)
        {
            var form = new FormRegisterVisitor(_zones);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _lastVisitorId = form.NewVisitorId;
                LoadVisitors();
                MessageBox.Show(
                    string.Format("Посетитель «{0}» зарегистрирован!\nТеперь выдайте пропуск.", form.VisitorName),
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnIssuePass_Click(object sender, EventArgs e)
        {
            int visitorId = 0;
            if (_lastVisitorId.HasValue)
                visitorId = _lastVisitorId.Value;
            else if (dgvVisitors.SelectedRows.Count > 0 &&
                     dgvVisitors.SelectedRows[0].Tag is Visitor v)
                visitorId = v.Id;

            if (visitorId == 0) { MessageBox.Show("Выберите посетителя."); return; }

            try
            {
                int zoneId = (_zones != null && _zones.Count > 0) ? _zones[0].Id : 1;
                string pass = DatabaseHelper.IssuePass(visitorId, zoneId, Program.CurrentUser.Id);
                _lastVisitorId = null;
                LoadVisitors();
                MessageBox.Show("Пропуск " + pass + " успешно выдан!", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewPasses_Click(object sender, EventArgs e)
        {
            new FormPasses().ShowDialog(this);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerRefresh.Stop();
            base.OnFormClosed(e);
        }
    }
}
