using System;
using System.Windows.Forms;

namespace SystemControlStudy
{
    public partial class FormPasses : Form
    {
        public FormPasses()
        {
            InitializeComponent();
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value   = DateTime.Today;
            btnLoad.Click += (s, e) => LoadData();
            dgv.CellFormatting += Dgv_CellFormatting;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgv.Rows.Clear();
                foreach (var p in DatabaseHelper.GetPasses(dtpFrom.Value, dtpTo.Value))
                    dgv.Rows.Add(p.PassNumber, p.VisitorName, p.VisitPurpose, p.ZoneName,
                        p.IssuedAt.ToString("dd.MM.yyyy HH:mm"),
                        p.ValidUntil.ToString("dd.MM.yyyy HH:mm"),
                        p.IssuedByName, p.Status);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgv.Columns["colStatus"].Index && e.Value != null)
            {
                switch (e.Value.ToString())
                {
                    case "active":  e.CellStyle.ForeColor = System.Drawing.Color.Green; e.Value = "Активен"; break;
                    case "used":    e.CellStyle.ForeColor = System.Drawing.Color.Gray;  e.Value = "Использован"; break;
                    case "expired": e.CellStyle.ForeColor = System.Drawing.Color.Red;   e.Value = "Истёк"; break;
                    case "revoked": e.CellStyle.ForeColor = System.Drawing.Color.Red;   e.Value = "Отозван"; break;
                }
            }
        }
    }
}
