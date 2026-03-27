using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.ComponentModel;
using DPUruNet;
using System.IO;
using System.Text;

namespace UareUSampleCSharp
{
    public partial class Enrollment : Form
    {
        /// <summary>
        /// Holds the main form with many functions common to all of SDK actions.
        /// </summary>
        public Form_Main _sender;

        // When running under Admin flow, skip the NamePrompt and attach template to the given user
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseAdminFlow { get; set; } = false;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TargetEmployeeNumber { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long TargetUserId { get; set; } = 0;

        List<Fmd> preenrollmentFmds;
        int count;
        Fmd enrolledFmd;


        public Enrollment()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initialize the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Enrollment_Load(object sender, System.EventArgs e)
        {
            txtEnroll.Text = string.Empty;
            preenrollmentFmds = new List<Fmd>();
            count = 0;

            SendMessage(Action.SendMessage, "Place a finger on the reader.");

            if (!_sender.OpenReader())
            {
                this.Close();
            }

            if (!_sender.StartCaptureAsync(this.OnCaptured))
            {
                this.Close();
            }
        }

        /// <summary>
        /// Handler for when a fingerprint is captured.
        /// </summary>
        /// <param name="captureResult">contains info and data on the fingerprint capture</param>
        private void OnCaptured(CaptureResult captureResult)
        {
            try
            {
                // Check capture quality and throw an error if bad.
                if (!_sender.CheckCaptureResult(captureResult)) return;

                count++;

                DataResult<Fmd> resultConversion = FeatureExtraction.CreateFmdFromFid(captureResult.Data, Constants.Formats.Fmd.ANSI);

                SendMessage(Action.SendMessage, "A finger was captured.  \r\nCount:  " + (count));

                if (resultConversion.ResultCode != Constants.ResultCode.DP_SUCCESS)
                {
                    _sender.Reset = true;
                    throw new Exception(resultConversion.ResultCode.ToString());
                }

                preenrollmentFmds.Add(resultConversion.Data);

                if (count >= 4)
                {
                    DataResult<Fmd> resultEnrollment = DPUruNet.Enrollment.CreateEnrollmentFmd(Constants.Formats.Fmd.ANSI, preenrollmentFmds);

                    if (resultEnrollment.ResultCode == Constants.ResultCode.DP_SUCCESS)
                    {
                        enrolledFmd = resultEnrollment.Data;
                        SendMessage(Action.SendMessage, "An enrollment FMD was successfully created.");
                        // If running in admin flow, skip name prompt and attach to target user
                        if (UseAdminFlow)
                        {
                            try
                            {
                                var empNo = (TargetEmployeeNumber ?? string.Empty).Trim();
                                // always add to in-memory enrolls so identification works immediately
                                int id;
                                if (TargetUserId > 0)
                                {
                                    try { _sender.AddEnrolledWithUserId(enrolledFmd, empNo, TargetUserId); } catch { id = _sender.AddEnrolled(enrolledFmd, empNo); }
                                    id = _sender.Fmds.Keys.Max();
                                }
                                else
                                {
                                    id = _sender.AddEnrolled(enrolledFmd, empNo);
                                }
                                SendMessage(Action.SendMessage, "Saved enrollment for: " + empNo + " (id=" + id + ")");

                                // if we can find a matching user in the local DB, persist template and mark enrolled
                                if (!string.IsNullOrEmpty(empNo))
                                {
                                    var userId = BiometricApp.Data.Repository.GetUserIdByEmployeeNumber(empNo);
                                    if (userId > 0)
                                    {
                                try
                                {
                                    byte[] fmdBytes = null;
                                    long savedTemplateId = 0;
                                    string formatUsed = null;
                                    try
                                    {
                                        // Prefer XML serialization provided by SDK
                                        try
                                        {
                                            var xml = DPUruNet.Fmd.SerializeXml(enrolledFmd);
                                            if (!string.IsNullOrEmpty(xml))
                                            {
                                                fmdBytes = Encoding.UTF8.GetBytes(xml);
                                                formatUsed = "XML";
                                            }
                                        }
                                        catch { }

                                        // fallback to probing raw bytes
                                        if (fmdBytes == null)
                                        {
                                            try
                                            {
                                                fmdBytes = BiometricApp.Utils.FmdUtils.ExtractBytes(enrolledFmd);
                                                if (fmdBytes != null) formatUsed = "RAW";
                                            }
                                            catch { }
                                        }
                                    }
                                    catch { }

                                    if (fmdBytes != null)
                                    {
                                        try
                                        {
                                            savedTemplateId = BiometricApp.Data.Repository.SaveTemplate(userId, fmdBytes, formatUsed ?? "RAW");
                                        }
                                        catch { }
                                    }

                                    try { BiometricApp.Data.Repository.MarkUserEnrolledByEmployeeNumber(empNo); } catch { }

                                    // log and notify UI about what was saved
                                    try
                                    {
                                        var logLine = $"{DateTime.UtcNow:o}\temp={empNo}\tuserId={userId}\ttemplateLen={(fmdBytes==null?0:fmdBytes.Length)}\tsavedId={savedTemplateId}\n";
                                        var logPath = Path.Combine(AppContext.BaseDirectory, "template_debug.log");
                                        File.AppendAllText(logPath, logLine);
                                        this.BeginInvoke(new System.Action(() =>
                                        {
                                            MessageBox.Show(this, $"Enrollment stored for {empNo}. Template bytes: {(fmdBytes==null?0:fmdBytes.Length)}.\nIn-memory enroll count: {_sender.Fmds.Count}", "Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }));
                                    }
                                    catch { }
                                }
                                catch { }
                                    }
                                }
                            }
                            catch { }
                        }
                        else
                        {
                            // Prompt for a name and save to main form on the UI thread
                            string name = null;
                            if (this.InvokeRequired)
                            {
                                this.Invoke(new System.Action(() => { name = NamePrompt.ShowDialog("Enter the name for this enrollment:", "Save Enrollment"); }));
                            }
                            else
                            {
                                name = NamePrompt.ShowDialog("Enter the name for this enrollment:", "Save Enrollment");
                            }

                            if (!string.IsNullOrEmpty(name))
                            {
                                int id = _sender.AddEnrolled(enrolledFmd, name);
                                SendMessage(Action.SendMessage, "Saved enrollment as: " + name + " (id=" + id + ")");
                            }
                        }

                        SendMessage(Action.SendMessage, "Place a finger on the reader.");
                        preenrollmentFmds.Clear();
                        count = 0;
                        return;
                    }
                    else if (resultEnrollment.ResultCode == Constants.ResultCode.DP_ENROLLMENT_INVALID_SET)
                    {
                        SendMessage(Action.SendMessage, "Enrollment was unsuccessful.  Please try again.");
                        SendMessage(Action.SendMessage, "Place a finger on the reader.");
                        preenrollmentFmds.Clear();
                        count = 0;
                        return;
                    }
                }

                SendMessage(Action.SendMessage, "Now place the same finger on the reader.");
            }
            catch (Exception ex)
            {
                // Send error message, then close form
                SendMessage(Action.SendMessage, "Error:  " + ex.Message);                
            }  
        }

        /// <summary>
        /// Close window.
        /// </summary>
        private void btnBack_Click(System.Object sender, System.EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Close window.
        /// </summary>
        private void Enrollment_Closed(object sender, System.EventArgs e)
        {
            _sender.CancelCaptureAndCloseReader(this.OnCaptured);
        }

        #region SendMessage
        private enum Action
        {
            SendMessage
        }

        private delegate void SendMessageCallback(Action action, string payload);
        private void SendMessage(Action action, string payload)
        {
            try
            {
                if (this.txtEnroll.InvokeRequired)
                {
                    SendMessageCallback d = new SendMessageCallback(SendMessage);
                    this.Invoke(d, new object[] { action, payload });
                }
                else
                {
                    switch (action)
                    {
                        case Action.SendMessage:
                            txtEnroll.Text += payload + "\r\n\r\n";
                            txtEnroll.SelectionStart = txtEnroll.TextLength;
                            txtEnroll.ScrollToCaret();
                            break;
                    }
                }
            }
            catch (Exception)
            {
            }
        }
        #endregion
    }
}
