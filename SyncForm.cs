using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BiometricApp
{
    public partial class SyncForm : Form
    {
        public SyncForm()
        {
            InitializeComponent();
        }

        private async void btnFetch_Click(object sender, EventArgs e)
        {
            try
            {
                btnFetch.Enabled = false;
                dgvRemote.Rows.Clear();

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("X-API-KEY", txtApiKey.Text);

                    var uri = txtEndpoint.Text.Trim();
                    var resp = await client.GetAsync(uri);
                    resp.EnsureSuccessStatusCode();

                    var json = await resp.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var employees = JsonSerializer.Deserialize<List<EmployeeDto>>(json, options);

                    if (employees != null)
                    {
                        // filter employees: show only those not already in local DB
                        var existing = BiometricApp.Data.Repository.GetEmployeeNumbers();
                        foreach (var emp in employees)
                        {
                            if (!existing.Contains(emp.EmployeeNumber))
                            {
                                dgvRemote.Rows.Add(emp.Id, emp.EmployeeNumber, emp.FullName, emp.Position, emp.Department);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fetch error: " + ex.Message);
            }
            finally
            {
                btnFetch.Enabled = true;
            }
        }

        private void btnPopulate_Click(object sender, EventArgs e)
        {
            // perform populate asynchronously to avoid blocking UI
            PopulateAsync();
        }

        private async void PopulateAsync()
        {
            try
            {
                btnPopulate.Enabled = false;
                btnFetch.Enabled = false;
                lblProgress.Text = "Populating users...";

                // collect employees shown in dgvRemote
                var list = new List<EmployeeDto>();
                foreach (System.Windows.Forms.DataGridViewRow row in dgvRemote.Rows)
                {
                    if (row.IsNewRow) continue;
                    var emp = new EmployeeDto
                    {
                        Id = Convert.ToInt32(row.Cells[0].Value),
                        EmployeeNumber = row.Cells[1].Value?.ToString(),
                        FullName = row.Cells[2].Value?.ToString(),
                        Position = row.Cells[3].Value?.ToString(),
                        Department = row.Cells[4].Value?.ToString()
                    };
                    list.Add(emp);
                }

                await System.Threading.Tasks.Task.Run(() =>
                {
                    BiometricApp.Data.Repository.UpsertUsers(list);
                });

                lblProgress.Text = $"Populated {list.Count} users.";

                // refresh admin form if open
                foreach (Form f in Application.OpenForms)
                {
                    if (f is AdminForm admin)
                    {
                        admin.RefreshUsers();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Populate error: " + ex.Message);
            }
            finally
            {
                btnPopulate.Enabled = true;
                btnFetch.Enabled = true;
                lblProgress.Text = "";
            }
        }
    }

    public class EmployeeDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("employee_number")]
        public string EmployeeNumber { get; set; }

        [JsonPropertyName("full_name")]
        public string FullName { get; set; }

        [JsonPropertyName("position")]
        public string Position { get; set; }

        [JsonPropertyName("department")]
        public string Department { get; set; }
    }
}
