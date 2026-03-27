using System;
using System.Linq;
using System.Windows.Forms;
using DPUruNet;

namespace UareUSampleCSharp
{
    public partial class IdentifyUser : Form
    {
        public Form_Main _sender;

        public IdentifyUser()
        {
            InitializeComponent();
        }

        private void IdentifyUser_Load(object sender, EventArgs e)
        {
            txtIdentifyUser.Text = string.Empty;

            if (!_sender.OpenReader())
            {
                this.Close();
                return;
            }

            if (!_sender.StartCaptureAsync(this.OnCaptured))
            {
                this.Close();
                return;
            }
        }

        private void OnCaptured(CaptureResult captureResult)
        {
            try
            {
                if (!_sender.CheckCaptureResult(captureResult)) return;

                DataResult<Fmd> resultConversion = FeatureExtraction.CreateFmdFromFid(captureResult.Data, Constants.Formats.Fmd.ANSI);
                if (resultConversion.ResultCode != Constants.ResultCode.DP_SUCCESS)
                {
                    _sender.Reset = true;
                    throw new Exception(resultConversion.ResultCode.ToString());
                }

                // try to identify against all enrolled fmds
                var enrolledFmds = _sender.Fmds.Values.ToArray();
                if (enrolledFmds.Length == 0)
                {
                    SendMessage("No enrolled users available.");
                    return;
                }

                int thresholdScore = 0x7fffffff * 1 / 100000;
                IdentifyResult identifyResult = Comparison.Identify(resultConversion.Data, 0, enrolledFmds, thresholdScore, enrolledFmds.Length);
                if (identifyResult.ResultCode != Constants.ResultCode.DP_SUCCESS)
                {
                    _sender.Reset = true;
                    throw new Exception(identifyResult.ResultCode.ToString());
                }

                if (identifyResult.Indexes != null)
                {
                    int matchIndex = -1;
                    object indexesObj = identifyResult.Indexes;
                    // handle either int[] or int[][] or other iterable
                    if (indexesObj is int[] arr)
                    {
                        if (arr.Length > 0) matchIndex = arr[0];
                    }
                    else if (indexesObj is int[][] arr2)
                    {
                        if (arr2.Length > 0 && arr2[0].Length > 0) matchIndex = arr2[0][0];
                    }
                    else
                    {
                        // fallback using non-generic enumerator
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

                    if (matchIndex >= 0 && matchIndex < _sender.Fmds.Count)
                    {
                        var key = _sender.Fmds.ElementAt(matchIndex).Key;
                        string name = _sender.Names.ContainsKey(key) ? _sender.Names[key] : "(unknown)";
                        SendMessage("Identified user: " + name + " (id=" + key + ")");
                    }
                    else
                    {
                        SendMessage("No match found.");
                    }
                }
                else
                {
                    SendMessage("No match found.");
                }
            }
            catch (Exception ex)
            {
                SendMessage("Error: " + ex.Message);
            }
        }

        private void SendMessage(string msg)
        {
            try
            {
                if (this.txtIdentifyUser.InvokeRequired)
                {
                    this.Invoke(new Action(() => { txtIdentifyUser.AppendText(msg + "\r\n\r\n"); }));
                }
                else
                {
                    txtIdentifyUser.AppendText(msg + "\r\n\r\n");
                }
            }
            catch { }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void IdentifyUser_Closed(object sender, EventArgs e)
        {
            _sender.CancelCaptureAndCloseReader(this.OnCaptured);
        }
    }
}
