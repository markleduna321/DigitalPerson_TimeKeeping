namespace BiometricApp
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnSync;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnEnrollFingerprint;

        private void InitializeComponent()
        {
            panelTop = new Panel();
            btnSync = new Button();
            btnGenerateReport = new Button();
            btnManageUsers = new Button();
            btnImport = new Button();
            btnExport = new Button();
            btnSettings = new Button();
            dgvUsers = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colEmpNo = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colDept = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colLastSeen = new DataGridViewTextBoxColumn();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelTop.Controls.Add(btnSync);
            panelTop.Controls.Add(btnGenerateReport);
            panelTop.Controls.Add(btnManageUsers);
            panelTop.Controls.Add(btnImport);
            panelTop.Controls.Add(btnExport);
            panelTop.Controls.Add(btnSettings);
            // create enroll button instance before adding
            btnEnrollFingerprint = new Button();
            panelTop.Controls.Add(btnEnrollFingerprint);

            // wire up enroll click
            btnEnrollFingerprint.Click += new System.EventHandler(this.btnEnrollFingerprint_Click);
            panelTop.Location = new Point(12, 12);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1164, 48);
            panelTop.TabIndex = 0;
            // 
            // btnSync
            // 
            btnSync.Location = new Point(6, 8);
            btnSync.Name = "btnSync";
            btnSync.Size = new Size(110, 32);
            btnSync.TabIndex = 0;
            btnSync.Text = "Sync Data";
            btnSync.UseVisualStyleBackColor = true;
            btnSync.Click += new System.EventHandler(this.btnSync_Click);
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(122, 8);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(140, 32);
            btnGenerateReport.TabIndex = 1;
            btnGenerateReport.Text = "Generate Report";
            btnGenerateReport.UseVisualStyleBackColor = true;
            // 
            // btnManageUsers
            // 
            btnManageUsers.Location = new Point(268, 8);
            btnManageUsers.Name = "btnManageUsers";
            btnManageUsers.Size = new Size(120, 32);
            btnManageUsers.TabIndex = 2;
            btnManageUsers.Text = "Manage Users";
            btnManageUsers.UseVisualStyleBackColor = true;
            // 
            // btnImport
            // 
            btnImport.Location = new Point(394, 8);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(90, 32);
            btnImport.TabIndex = 3;
            btnImport.Text = "Import";
            btnImport.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(490, 8);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(90, 32);
            btnExport.TabIndex = 4;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(586, 8);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(110, 32);
            btnSettings.TabIndex = 5;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;

            // btnEnrollFingerprint
            btnEnrollFingerprint.Location = new Point(706, 8);
            btnEnrollFingerprint.Name = "btnEnrollFingerprint";
            btnEnrollFingerprint.Size = new Size(140, 32);
            btnEnrollFingerprint.TabIndex = 6;
            btnEnrollFingerprint.Text = "Enroll Fingerprint";
            btnEnrollFingerprint.UseVisualStyleBackColor = true;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colId, colEmpNo, colName, colDept, colStatus, colLastSeen });
            dgvUsers.Location = new Point(12, 72);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            // make it easy to select a user by clicking a row
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.Size = new Size(1164, 560);
            dgvUsers.TabIndex = 1;
            // 
            // colId
            // 
            colId.FillWeight = 10F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colEmpNo
            // 
            colEmpNo.FillWeight = 20F;
            colEmpNo.HeaderText = "Employee No";
            colEmpNo.Name = "colEmpNo";
            colEmpNo.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 30F;
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colDept
            // 
            colDept.FillWeight = 20F;
            colDept.HeaderText = "Department";
            colDept.Name = "colDept";
            colDept.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 10F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colLastSeen
            // 
            colLastSeen.FillWeight = 20F;
            colLastSeen.HeaderText = "Last Seen";
            colLastSeen.Name = "colLastSeen";
            colLastSeen.ReadOnly = true;
            // 
            // AdminForm
            // 
            ClientSize = new Size(1200, 700);
            Controls.Add(dgvUsers);
            Controls.Add(panelTop);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin";
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colEmpNo;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colDept;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colLastSeen;
    }
}
