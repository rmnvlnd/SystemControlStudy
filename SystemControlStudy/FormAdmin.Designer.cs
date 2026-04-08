namespace SystemControlStudy
{
    partial class FormAdmin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnBlockUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnChangePass = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colUId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colULogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colURole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUPost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colULast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabZones = new System.Windows.Forms.TabPage();
            this.btnZoneOpen = new System.Windows.Forms.Button();
            this.btnZoneRestrict = new System.Windows.Forms.Button();
            this.btnZoneLock = new System.Windows.Forms.Button();
            this.dgvZones = new System.Windows.Forms.DataGridView();
            this.colZId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZLevel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.btnRefreshLog = new System.Windows.Forms.Button();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.colLTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLMsg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabAnalytics = new System.Windows.Forms.TabPage();
            this.btnOpenAnalytics = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            this.tabControl.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.tabZones.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.tabAnalytics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Text = "Панель администратора";

            // btnExit
            this.btnExit.Location = new System.Drawing.Point(880, 10);
            this.btnExit.Size = new System.Drawing.Size(80, 28);
            this.btnExit.Text = "Выйти";
            this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            // tabControl
            this.tabControl.Location = new System.Drawing.Point(12, 48);
            this.tabControl.Size = new System.Drawing.Size(960, 530);
            this.tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabControl.TabPages.AddRange(new System.Windows.Forms.TabPage[] { this.tabUsers, this.tabZones, this.tabLog, this.tabAnalytics });

            // ── tabUsers ──
            this.tabUsers.Text = "Пользователи";
            this.tabUsers.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnAddUser, this.btnBlockUser, this.btnDeleteUser, this.btnChangePass, this.dgvUsers });

            this.btnAddUser.Location = new System.Drawing.Point(6, 8); this.btnAddUser.Size = new System.Drawing.Size(100, 26); this.btnAddUser.Text = "Добавить";
            this.btnBlockUser.Location = new System.Drawing.Point(114, 8); this.btnBlockUser.Size = new System.Drawing.Size(120, 26); this.btnBlockUser.Text = "Заблокировать";
            this.btnDeleteUser.Location = new System.Drawing.Point(242, 8); this.btnDeleteUser.Size = new System.Drawing.Size(90, 26); this.btnDeleteUser.Text = "Удалить";
            this.btnChangePass.Location = new System.Drawing.Point(340, 8); this.btnChangePass.Size = new System.Drawing.Size(130, 26); this.btnChangePass.Text = "Сменить пароль";

            this.dgvUsers.Location = new System.Drawing.Point(0, 42);
            this.dgvUsers.Size = new System.Drawing.Size(954, 455);
            this.dgvUsers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvUsers.AllowUserToAddRows = false; this.dgvUsers.ReadOnly = true;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.MultiSelect = false; this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colUId, this.colUName, this.colULogin, this.colURole, this.colUPost, this.colULast, this.colUStatus });
            this.colUId.Name = "colUId"; this.colUId.HeaderText = "#"; this.colUId.FillWeight = 5;
            this.colUName.Name = "colUName"; this.colUName.HeaderText = "ФИО"; this.colUName.FillWeight = 22;
            this.colULogin.Name = "colULogin"; this.colULogin.HeaderText = "Логин"; this.colULogin.FillWeight = 12;
            this.colURole.Name = "colURole"; this.colURole.HeaderText = "Роль"; this.colURole.FillWeight = 12;
            this.colUPost.Name = "colUPost"; this.colUPost.HeaderText = "Пост"; this.colUPost.FillWeight = 14;
            this.colULast.Name = "colULast"; this.colULast.HeaderText = "Последний вход"; this.colULast.FillWeight = 16;
            this.colUStatus.Name = "colUStatus"; this.colUStatus.HeaderText = "Статус"; this.colUStatus.FillWeight = 10;

            // ── tabZones ──
            this.tabZones.Text = "Зоны доступа";
            this.tabZones.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnZoneOpen, this.btnZoneRestrict, this.btnZoneLock, this.dgvZones });

            this.btnZoneOpen.Location = new System.Drawing.Point(6, 8); this.btnZoneOpen.Size = new System.Drawing.Size(90, 26); this.btnZoneOpen.Text = "Открыть";
            this.btnZoneRestrict.Location = new System.Drawing.Point(104, 8); this.btnZoneRestrict.Size = new System.Drawing.Size(100, 26); this.btnZoneRestrict.Text = "Ограничить";
            this.btnZoneLock.Location = new System.Drawing.Point(212, 8); this.btnZoneLock.Size = new System.Drawing.Size(110, 26); this.btnZoneLock.Text = "Заблокировать";

            this.dgvZones.Location = new System.Drawing.Point(0, 42);
            this.dgvZones.Size = new System.Drawing.Size(954, 455);
            this.dgvZones.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvZones.AllowUserToAddRows = false; this.dgvZones.ReadOnly = true;
            this.dgvZones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvZones.MultiSelect = false; this.dgvZones.RowHeadersVisible = false;
            this.dgvZones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvZones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colZId, this.colZName, this.colZDesc, this.colZFloor, this.colZLevel });
            this.colZId.Name = "colZId"; this.colZId.HeaderText = "#"; this.colZId.FillWeight = 5;
            this.colZName.Name = "colZName"; this.colZName.HeaderText = "Название"; this.colZName.FillWeight = 22;
            this.colZDesc.Name = "colZDesc"; this.colZDesc.HeaderText = "Описание"; this.colZDesc.FillWeight = 30;
            this.colZFloor.Name = "colZFloor"; this.colZFloor.HeaderText = "Этаж"; this.colZFloor.FillWeight = 14;
            this.colZLevel.Name = "colZLevel"; this.colZLevel.HeaderText = "Уровень доступа"; this.colZLevel.FillWeight = 16;

            // ── tabLog ──
            this.tabLog.Text = "Журнал событий";
            this.tabLog.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnRefreshLog, this.dgvLog });

            this.btnRefreshLog.Location = new System.Drawing.Point(6, 8); this.btnRefreshLog.Size = new System.Drawing.Size(90, 26); this.btnRefreshLog.Text = "Обновить";

            this.dgvLog.Location = new System.Drawing.Point(0, 42);
            this.dgvLog.Size = new System.Drawing.Size(954, 455);
            this.dgvLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvLog.AllowUserToAddRows = false; this.dgvLog.ReadOnly = true;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colLTime, this.colLType, this.colLMsg, this.colLUser });
            this.colLTime.Name = "colLTime"; this.colLTime.HeaderText = "Время"; this.colLTime.FillWeight = 14;
            this.colLType.Name = "colLType"; this.colLType.HeaderText = "Тип"; this.colLType.FillWeight = 10;
            this.colLMsg.Name = "colLMsg"; this.colLMsg.HeaderText = "Сообщение"; this.colLMsg.FillWeight = 50;
            this.colLUser.Name = "colLUser"; this.colLUser.HeaderText = "Пользователь"; this.colLUser.FillWeight = 14;

            // ── tabAnalytics ──
            this.tabAnalytics.Text = "Аналитика";
            this.tabAnalytics.Controls.Add(this.btnOpenAnalytics);
            this.btnOpenAnalytics.Location = new System.Drawing.Point(300, 200);
            this.btnOpenAnalytics.Size = new System.Drawing.Size(260, 40);
            this.btnOpenAnalytics.Text = "Открыть аналитику посещаемости";
            this.btnOpenAnalytics.Font = new System.Drawing.Font("Segoe UI", 11F);

            // lblStatus
            this.lblStatus.AutoSize = false;
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblStatus.Location = new System.Drawing.Point(12, 590);
            this.lblStatus.Size = new System.Drawing.Size(960, 20);
            this.lblStatus.Text = "Готово";

            // FormAdmin
            this.ClientSize = new System.Drawing.Size(984, 622);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.lblStatus);
            this.Name = "FormAdmin";
            this.Text = "Панель администратора";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this.tabControl.ResumeLayout(false);
            this.tabUsers.ResumeLayout(false);
            this.tabZones.ResumeLayout(false);
            this.tabLog.ResumeLayout(false);
            this.tabAnalytics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnBlockUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnChangePass;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colULogin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colURole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUPost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colULast;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUStatus;
        private System.Windows.Forms.TabPage tabZones;
        private System.Windows.Forms.Button btnZoneOpen;
        private System.Windows.Forms.Button btnZoneRestrict;
        private System.Windows.Forms.Button btnZoneLock;
        private System.Windows.Forms.DataGridView dgvZones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZFloor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZLevel;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.Button btnRefreshLog;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLMsg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLUser;
        private System.Windows.Forms.TabPage tabAnalytics;
        private System.Windows.Forms.Button btnOpenAnalytics;
        private System.Windows.Forms.Label lblStatus;
    }
}
