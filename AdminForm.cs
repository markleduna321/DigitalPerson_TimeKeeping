using System;
using System.Windows.Forms;
using DPUruNet;

namespace BiometricApp
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            // load users initially
            LoadUsers();
        }

        public void LoadUsers()
        {
            try
            {
                dgvUsers.Rows.Clear();
                var users = BiometricApp.Data.Repository.GetAllUsers();
                foreach (var u in users)
                {
                    dgvUsers.Rows.Add(u.Id, u.EmployeeNumber, u.FullName, u.Position, u.Department, u.Status, u.LastSeen);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load users: " + ex.Message);
            }
        }

        // alias for RefreshUsers requested
        public void RefreshUsers()
        {
            LoadUsers();
        }

        private void btnEnrollFingerprint_Click(object sender, EventArgs e)
        {
            // require a selected user in grid to enroll
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a user first.", "Enroll", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dgvUsers.SelectedRows[0];
            var userId = Convert.ToInt64(row.Cells[0].Value);
            var empNo = row.Cells[1].Value?.ToString();

            try
            {
                // Use the shared SDK host so enrolled templates are available to the identification flow
                var sample = SampleHost.Instance;

                // Ask the user to choose a reader first
                var readerSel = new UareUSampleCSharp.ReaderSelection();
                readerSel.Sender = sample;
                readerSel.ShowDialog();

                // If user didn't pick a reader in the dialog, try to pick the first available reader automatically.
                if (sample.CurrentReader == null)
                {
                    try
                    {
                        var readers = ReaderCollection.GetReaders();
                        if (readers != null && readers.Count > 0)
                        {
                            sample.CurrentReader = readers[0];
                        }
                        else
                        {
                            MessageBox.Show("No readers available. Enrollment cancelled.", "Enroll", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to select reader: " + ex.Message, "Enroll", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Start the enrollment form in admin mode and pass the employee number so Enrollment will attach the template
                var enroll = new UareUSampleCSharp.Enrollment();
                enroll._sender = sample;
                enroll.UseAdminFlow = true;
                enroll.TargetEmployeeNumber = empNo ?? string.Empty;
                enroll.TargetUserId = userId;
                // also set the note box for visibility
                try { enroll.txtEnroll.Text = empNo ?? string.Empty; } catch { }

                enroll.ShowDialog();

                // keep shared sample host alive so in-memory enrollments remain available

                // refresh list to reflect enrolled status
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Enrollment error: " + ex.Message);
            }
        }
        private void btnSync_Click(object sender, EventArgs e)
        {
            // open sync dialog
            using (var dlg = new SyncForm())
            {
                dlg.ShowDialog(this);
            }
        }
    }
}
