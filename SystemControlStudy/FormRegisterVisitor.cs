using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SystemControlStudy
{
    public partial class FormRegisterVisitor : Form
    {
        public int NewVisitorId { get; private set; }
        public string VisitorName { get; private set; }

        private List<AccessZone> _zones;

        public FormRegisterVisitor(List<AccessZone> zones)
        {
            _zones = zones ?? new List<AccessZone>();
            InitializeComponent();

            // Заполняем зоны
            cmbDocType.SelectedIndex = 0;
            foreach (var z in _zones) cmbZone.Items.Add(z.Name);
            if (cmbZone.Items.Count > 0) cmbZone.SelectedIndex = 0;

            btnSave.Click += BtnSave_Click;
            this.AcceptButton = btnSave;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFIO.Text))
            { MessageBox.Show("Введите ФИО посетителя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (string.IsNullOrWhiteSpace(cmbPurpose.Text))
            { MessageBox.Show("Укажите цель визита", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                int? zoneId = null;
                if (cmbZone.SelectedIndex >= 0 && cmbZone.SelectedIndex < _zones.Count)
                    zoneId = _zones[cmbZone.SelectedIndex].Id;

                var v = new Visitor
                {
                    FullName     = txtFIO.Text.Trim(),
                    DocType      = cmbDocType.SelectedItem?.ToString() ?? "Паспорт РФ",
                    DocNumber    = txtDocNum.Text.Trim(),
                    VisitPurpose = cmbPurpose.Text.Trim(),
                    Cabinet      = txtCabinet.Text.Trim(),
                    ZoneId       = zoneId,
                    HostEmployee = txtHost.Text.Trim(),
                    RegisteredBy = Program.CurrentUser.Id
                };

                NewVisitorId      = DatabaseHelper.RegisterVisitor(v);
                VisitorName       = v.FullName;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
