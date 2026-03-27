using System;
using System.Drawing;
using System.Windows.Forms;
using DPUruNet;
using System.Threading.Tasks;
using System.IO;
using System.IO;

namespace BiometricApp
{
    public partial class TimeKeeping : Form
    {
        private UareUSampleCSharp.Form_Main _sdkHost;
        private bool _autoIdentifying = false;
        private DateTime _lastMatchTime = DateTime.MinValue;
        private enum SelectedAction { None, In, Break, Back, Out }
        private SelectedAction _selectedAction = SelectedAction.None;
        private System.Threading.CancellationTokenSource _streamCts;
        private bool _streamingPreview = false;

        public TimeKeeping()
        {
            InitializeComponent();
        }

        private void AddLogEntry(DateTime dt, string action, string employeeNumber, string method)
        {
            try
            {
                if (dgvEntries.InvokeRequired)
                {
                    dgvEntries.BeginInvoke(new Action(() => AddLogEntry(dt, action, employeeNumber, method)));
                    return;
                }

                dgvEntries.Rows.Add(dt.ToString("yyyy-MM-dd"), dt.ToString("HH:mm:ss"), action, employeeNumber, method);
            }
            catch { }
        }

        private void ShowPicFingerTextOverlay(string text, Color textColor, int durationMs = 1000)
        {
            try
            {
                if (picFinger.InvokeRequired)
                {
                    picFinger.BeginInvoke(new Action(() => ShowPicFingerTextOverlay(text, textColor, durationMs)));
                    return;
                }

                // create an overlay label inside panelFinger if not exists
                Label overlay = null;
                foreach (Control c in picFinger.Parent.Controls)
                {
                    if (c.Tag != null && c.Tag.ToString() == "fingerOverlay") { overlay = c as Label; break; }
                }
                if (overlay == null)
                {
                    overlay = new Label();
                    overlay.Tag = "fingerOverlay";
                    overlay.AutoSize = false;
                    overlay.TextAlign = ContentAlignment.MiddleCenter;
                    overlay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    overlay.BackColor = Color.FromArgb(200, Color.White);
                    overlay.Bounds = picFinger.Bounds;
                    picFinger.Parent.Controls.Add(overlay);
                    overlay.BringToFront();
                }

                overlay.Text = text;
                overlay.ForeColor = textColor;
                overlay.Visible = true;

                Task.Run(async () => { await Task.Delay(durationMs); try { if (overlay.IsHandleCreated) overlay.BeginInvoke(new Action(() => overlay.Visible = false)); } catch { } });
            }
            catch { }
        }

        private void btnOpenSample_Click(object sender, EventArgs e)
        {
            var sample = new UareUSampleCSharp.Form_Main();
            sample.Show();
        }

        private void TimerClock_Tick(object sender, EventArgs e)
        {
            try
            {
                if (this.lblTime != null)
                {
                    this.lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
                }
            }
            catch { }
        }

        private void picFinger_Click(object sender, EventArgs e)
        {
            // manual click is ignored when auto-identify is enabled
        }

        private void BtnIn_Click(object sender, EventArgs e)
        {
            // select IN action and provide visual feedback
            _selectedAction = SelectedAction.In;
            btnIn.BackColor = Color.FromArgb(80, 200, 100);
            btnBreak.BackColor = Color.LightGray;
            btnBack.BackColor = Color.LightGray;
            btnOut.BackColor = Color.LightGray;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new LoginForm())
                {
                    var result = dlg.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        var admin = new AdminForm();
                        admin.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        private void BtnBreak_Click(object sender, EventArgs e)
        {
            _selectedAction = SelectedAction.Break;
            btnIn.BackColor = Color.LightGray;
            btnBreak.BackColor = Color.LightBlue;
            btnBack.BackColor = Color.LightGray;
            btnOut.BackColor = Color.LightGray;
        }
        private void BtnBack_Click(object sender, EventArgs e)
        {
            _selectedAction = SelectedAction.Back;
            btnIn.BackColor = Color.LightGray;
            btnBreak.BackColor = Color.LightGray;
            btnBack.BackColor = Color.LightBlue;
            btnOut.BackColor = Color.LightGray;
        }
        private void BtnOut_Click(object sender, EventArgs e)
        {
            _selectedAction = SelectedAction.Out;
            btnIn.BackColor = Color.LightGray;
            btnBreak.BackColor = Color.LightGray;
            btnBack.BackColor = Color.LightGray;
            btnOut.BackColor = Color.Orange;
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void TimeKeeping_Load(object sender, EventArgs e)
        {
            // ensure login button is positioned correctly after layout
            try
            {
                if (this.btnLogin != null && this.panelBanner != null)
                {
                    // place login button at bottom-right corner with 10px margin
                    btnLogin.Location = new Point(this.ClientSize.Width - btnLogin.Width - 10, this.ClientSize.Height - btnLogin.Height - 10);
                    btnLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                    btnLogin.BringToFront();
                }
            }
            catch { }

            // start automatic identification capture
            try
            {
                _sdkHost = SampleHost.Instance;
                // attempt to open reader and start capture
                if (_sdkHost.OpenReader())
                {
                    _autoIdentifying = _sdkHost.StartCaptureAsync(this.OnCapturedFromSdk);
                    // try to start live preview streaming if supported
                    try
                    {
                        StartLivePreview();
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void StartLivePreview()
        {
            if (_sdkHost == null || _sdkHost.CurrentReader == null) return;
            var reader = _sdkHost.CurrentReader;
            var rType = reader.GetType();

            // check capabilities for a streaming flag if available
            try
            {
                var capsProp = rType.GetProperty("Capabilities");
                if (capsProp != null)
                {
                    var caps = capsProp.GetValue(reader);
                    if (caps != null)
                    {
                        var canStreamProp = caps.GetType().GetProperty("CanStream") ?? caps.GetType().GetProperty("CanStreamImages");
                        if (canStreamProp != null)
                        {
                            var val = canStreamProp.GetValue(caps);
                            if (val is bool b && !b)
                            {
                                return; // not supported
                            }
                        }
                    }
                }
            }
            catch { }

            // try StartStreaming method
            var startMethod = rType.GetMethod("StartStreaming") ?? rType.GetMethod("BeginStream") ?? rType.GetMethod("StartStream");
            var stopMethod = rType.GetMethod("StopStreaming") ?? rType.GetMethod("EndStream") ?? rType.GetMethod("StopStream");
            var getFrameMethod = rType.GetMethod("GetStreamImage") ?? rType.GetMethod("GetStreamFrame") ?? rType.GetMethod("GetStreamingImage") ?? rType.GetMethod("GetStreamData");

            if (startMethod == null || getFrameMethod == null) return;

            try
            {
                startMethod.Invoke(reader, null);
            }
            catch { }

            _streamCts = new System.Threading.CancellationTokenSource();
            var ct = _streamCts.Token;
            _streamingPreview = true;

            Task.Run(async () =>
            {
                while (!ct.IsCancellationRequested)
                {
                    try
                    {
                        var frame = getFrameMethod.Invoke(reader, null);
                        if (frame != null)
                        {
                            // frame might be Fid, CaptureResult, byte[] or object with Views
                            Bitmap bmp = null;
                            var fidUtilsType = typeof(BiometricApp.Utils.FidUtils);
                            try
                            {
                                // if CaptureResult
                                var frType = frame.GetType();
                                if (frType.Name.Contains("CaptureResult") || frType.Name.Contains("Capture"))
                                {
                                    var dataProp = frType.GetProperty("Data");
                                    var fidObj = dataProp?.GetValue(frame);
                                    if (fidObj != null) bmp = BiometricApp.Utils.FidUtils.CreateBitmapFromFid(fidObj);
                                }
                                else if (frame is byte[] arr)
                                {
                                    // cannot know dimensions, skip
                                }
                                else
                                {
                                    // try treat as Fid
                                    bmp = BiometricApp.Utils.FidUtils.CreateBitmapFromFid(frame);
                                }
                            }
                            catch { }

                            if (bmp != null)
                            {
                                if (picFinger.InvokeRequired) picFinger.BeginInvoke(new Action(() => picFinger.Image = bmp));
                                else picFinger.Image = bmp;
                            }
                        }
                    }
                    catch { }
                    await Task.Delay(120, ct);
                }
            }, ct);
        }

        private void StopLivePreview()
        {
            try
            {
                _streamCts?.Cancel();
            }
            catch { }
            _streamingPreview = false;
            // try to stop reader streaming
            try
            {
                if (_sdkHost?.CurrentReader != null)
                {
                    var r = _sdkHost.CurrentReader;
                    var stop = r.GetType().GetMethod("StopStreaming") ?? r.GetType().GetMethod("EndStream") ?? r.GetType().GetMethod("StopStream");
                    stop?.Invoke(r, null);
                }
            }
            catch { }
        }

        private async void FlashPicFinger(Color c, int ms = 600)
        {
            try
            {
                if (picFinger.InvokeRequired)
                {
                    picFinger.BeginInvoke(new Action(() => picFinger.BackColor = c));
                }
                else picFinger.BackColor = c;

                await System.Threading.Tasks.Task.Delay(ms);

                // small debounce to avoid repeated matches showing rapidly
                await System.Threading.Tasks.Task.Delay(150);

                if (picFinger.InvokeRequired)
                {
                    picFinger.BeginInvoke(new Action(() => picFinger.BackColor = Color.White));
                }
                else picFinger.BackColor = Color.White;
            }
            catch { }
        }

        private void OnCapturedFromSdk(CaptureResult captureResult)
        {
            try
            {
                if (_sdkHost == null) return;
                // reference utils namespace
                var _ = BiometricApp.Utils.FidUtils.CreateBitmapFromFid; 
                if (!_sdkHost.CheckCaptureResult(captureResult)) return;

                // If no action selected, notify user via picFinger and do not proceed
                if (_selectedAction == SelectedAction.None)
                {
                    try
                    {
                        // flash and show message inside picFinger
                        FlashPicFinger(Color.Red, 800);
                        ShowPicFingerTextOverlay("Please select action", Color.Red, 1200);
                    }
                    catch { }
                    return;
                }

                var resultConversion = DPUruNet.FeatureExtraction.CreateFmdFromFid(captureResult.Data, DPUruNet.Constants.Formats.Fmd.ANSI);
                if (resultConversion.ResultCode != DPUruNet.Constants.ResultCode.DP_SUCCESS)
                {
                    _sdkHost.Reset = true;
                    return;
                }

                // (no live snapshot) — we will show static status images for match / no-match instead of raw snapshots

                // identify against in-memory templates
                var enrolledFmds = _sdkHost.Fmds.Values.ToArray();
                if (enrolledFmds.Length == 0)
                {
                    // flash to indicate no enrolled
                    FlashPicFinger(Color.LightGray, 400);
                    UpdateGroupInfo(null, null, "No enrolled users");
                    return;
                }

                // cooldown: prevent handling more captures while flashing
                if (_lastMatchTime != DateTime.MinValue && (DateTime.UtcNow - _lastMatchTime).TotalMilliseconds < 2000)
                {
                    return;
                }

                int thresholdScore = 0x7fffffff * 1 / 100000;
                var identifyResult = DPUruNet.Comparison.Identify(resultConversion.Data, 0, enrolledFmds, thresholdScore, enrolledFmds.Length);
                if (identifyResult.ResultCode != DPUruNet.Constants.ResultCode.DP_SUCCESS)
                {
                    _sdkHost.Reset = true;
                    UpdateGroupInfo(null, null, "Error");
                    return;
                }

                int matchIndex = -1;
                if (identifyResult.Indexes != null)
                {
                    object indexesObj = identifyResult.Indexes;
                    if (indexesObj is int[] arr && arr.Length > 0) matchIndex = arr[0];
                    else if (indexesObj is int[][] arr2 && arr2.Length > 0 && arr2[0].Length > 0) matchIndex = arr2[0][0];
                    else
                    {
                        try
                        {
                            var enumObj = (System.Collections.IEnumerable)indexesObj;
                            var en = enumObj.GetEnumerator();
                            if (en.MoveNext())
                            {
                                var first = en.Current;
                                if (first is int i) matchIndex = i;
                                else if (first is int[] a && a.Length > 0) matchIndex = a[0];
                            }
                        }
                        catch { }
                    }
                }

                if (matchIndex >= 0 && matchIndex < _sdkHost.Fmds.Count)
                {
                    var key = _sdkHost.Fmds.ElementAt(matchIndex).Key;
                    string name = _sdkHost.Names.ContainsKey(key) ? _sdkHost.Names[key] : "(unknown)";
                    long dbUserId = _sdkHost.UserIds.ContainsKey(key) ? _sdkHost.UserIds[key] : 0;
                    // update UI: show employee_id (db user id)
                    // apply cooldown: ignore matches for 2 seconds after a successful match
                    UpdateGroupInfo(dbUserId > 0 ? dbUserId.ToString() : key.ToString(), name, "Enrolled");
                    // show registered image for match
                    try
                    {
                        var img = BiometricApp.Resources.EmbeddedImages.GetMatchImage();
                        if (img != null)
                        {
                            if (picFinger.InvokeRequired) picFinger.BeginInvoke(new Action(() => picFinger.Image = img));
                            else picFinger.Image = img;
                        }
                    }
                    catch { }

                    _lastMatchTime = DateTime.UtcNow;

                    // If an action was selected, add a log entry and clear selection
                    try
                    {
                        if (_selectedAction != SelectedAction.None)
                        {
                            string actionName = _selectedAction.ToString().ToUpper();
                            string empNo = string.Empty;
                            try { empNo = BiometricApp.Data.Repository.GetUserById(dbUserId)?.EmployeeNumber ?? string.Empty; } catch { }
                            AddLogEntry(DateTime.Now, actionName, empNo, "Fingerprint");

                            // reset selection and button colors
                            _selectedAction = SelectedAction.None;
                            if (this.InvokeRequired)
                            {
                                this.BeginInvoke(new Action(() =>
                                {
                                    // reset all action buttons to neutral
                                    btnIn.BackColor = Color.LightGray;
                                    btnBreak.BackColor = Color.LightGray;
                                    btnBack.BackColor = Color.LightGray;
                                    btnOut.BackColor = Color.LightGray;
                                }));
                            }
                            else
                            {
                                // reset all action buttons to neutral
                                btnIn.BackColor = Color.LightGray;
                                btnBreak.BackColor = Color.LightGray;
                                btnBack.BackColor = Color.LightGray;
                                btnOut.BackColor = Color.LightGray;
                            }
                        }
                    }
                    catch { }

                    FlashPicFinger(Color.LightGreen, 600);
                }
                else
                {
                    UpdateGroupInfo(null, null, "No match");
                    try
                    {
                        var img = BiometricApp.Resources.EmbeddedImages.GetNoMatchImage();
                        if (img != null)
                        {
                            if (picFinger.InvokeRequired) picFinger.BeginInvoke(new Action(() => picFinger.Image = img));
                            else picFinger.Image = img;
                        }
                    }
                    catch { }
                    FlashPicFinger(Color.LightSalmon, 500);
                }
            }
            catch { }
        }

        private void UpdateGroupInfo(string id, string name, string status)
        {
            try
            {
                if (groupInfo.InvokeRequired)
                {
                    groupInfo.BeginInvoke(new Action(() =>
                    {
                        lblID.Text = "ID #: " + (id ?? "");
                        lblName.Text = "Name : " + (name ?? "");
                        lblStatus.Text = "Status : " + (status ?? "");
                    }));
                }
                else
                {
                    lblID.Text = "ID #: " + (id ?? "");
                    lblName.Text = "Name : " + (name ?? "");
                    lblStatus.Text = "Status : " + (status ?? "");
                }
            }
            catch { }
        }

        private void TimeKeeping_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (_sdkHost != null) { StopLivePreview(); _sdkHost.CancelCaptureAndCloseReader(null); }
            }
            catch { }
        }

        private void dgvEntries_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
