namespace BiometricApp
{
    partial class SyncForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblEndpoint;
        private System.Windows.Forms.TextBox txtEndpoint;
        private System.Windows.Forms.Label lblApiKey;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.Button btnPopulate;
        private System.Windows.Forms.DataGridView dgvRemote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblEndpoint = new System.Windows.Forms.Label();
            txtEndpoint = new System.Windows.Forms.TextBox();
            lblApiKey = new System.Windows.Forms.Label();
            txtApiKey = new System.Windows.Forms.TextBox();
            btnFetch = new System.Windows.Forms.Button();
            dgvRemote = new System.Windows.Forms.DataGridView();
            btnPopulate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvRemote).BeginInit();
            SuspendLayout();
            // 
            // lblEndpoint
            // 
            lblEndpoint.Location = new System.Drawing.Point(12, 9);
            lblEndpoint.Size = new System.Drawing.Size(120, 23);
            lblEndpoint.Text = "Endpoint";
            // 
            // txtEndpoint
            // 
            txtEndpoint.Location = new System.Drawing.Point(12, 32);
            txtEndpoint.Size = new System.Drawing.Size(560, 23);
            txtEndpoint.Text = "http://localhost:8000/api/biometric/employees";
            // 
            // lblApiKey
            // 
            lblApiKey.Location = new System.Drawing.Point(12, 64);
            lblApiKey.Size = new System.Drawing.Size(120, 23);
            lblApiKey.Text = "API Key";
            // 
            // txtApiKey
            // 
            txtApiKey.Location = new System.Drawing.Point(12, 88);
            txtApiKey.Size = new System.Drawing.Size(320, 23);
            // 
            // btnFetch
            // 
            btnFetch.Location = new System.Drawing.Point(12, 120);
            btnFetch.Size = new System.Drawing.Size(100, 30);
            btnFetch.Text = "Fetch";
            btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
            // btnPopulate
            btnPopulate.Location = new System.Drawing.Point(122, 120);
            btnPopulate.Size = new System.Drawing.Size(140, 30);
            btnPopulate.Text = "Populate Admin";
            btnPopulate.Click += new System.EventHandler(this.btnPopulate_Click);
            // 
            // dgvRemote
            // 
            dgvRemote.Location = new System.Drawing.Point(12, 160);
            dgvRemote.Size = new System.Drawing.Size(760, 380);
            dgvRemote.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvRemote.ReadOnly = true;
            dgvRemote.RowHeadersVisible = false;
            dgvRemote.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvRemote.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "colId", HeaderText = "ID" },
                new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "colEmpNo", HeaderText = "Employee No" },
                new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "colName", HeaderText = "Full Name" },
                new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "colPosition", HeaderText = "Position" },
                new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "colDept", HeaderText = "Department" }
            });
            // 
            // SyncForm
            // 
            ClientSize = new System.Drawing.Size(800, 560);
            Controls.Add(dgvRemote);
            Controls.Add(btnFetch);
            Controls.Add(btnPopulate);
            Controls.Add(txtApiKey);
            Controls.Add(lblApiKey);
            Controls.Add(txtEndpoint);
            Controls.Add(lblEndpoint);
            // progress label
            lblProgress = new System.Windows.Forms.Label();
            lblProgress.Location = new System.Drawing.Point(280, 120);
            lblProgress.Size = new System.Drawing.Size(320, 30);
            lblProgress.Text = "";
            Controls.Add(lblProgress);
            Name = "SyncForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Sync Data";
            ((System.ComponentModel.ISupportInitialize)dgvRemote).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblProgress;
    }
}
