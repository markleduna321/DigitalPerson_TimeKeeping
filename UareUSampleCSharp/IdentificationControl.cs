using System;
using System.Windows.Forms;
using DPUruNet;

namespace UareUSampleCSharp
{
    public partial class IdentificationControl : Form
    {
        public Form_Main _sender;
        private const int DPFJ_PROBABILITY_ONE = 0x7fffffff;
        private DPCtlUruNet.IdentificationControl identificationControl;
        
        public IdentificationControl()
        {
            InitializeComponent();
        }

        private void IdentificationControl_Load(object sender, EventArgs e)
        {
            // Ensure BinaryFormatter legacy compatibility is enabled before initializing the control
            try
            {
                System.AppContext.SetSwitch("Switch.System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", true);
            }
            catch { }
            // Diagnostic: show whether the AppContext switch is set at this point
            try
            {
                bool enabled = false;
                System.AppContext.TryGetSwitch("Switch.System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization", out enabled);
                if (!enabled)
                {
                    MessageBox.Show("Diagnostic: BinaryFormatter compatibility switch is NOT enabled at IdentificationControl_Load.\n\nPlease clean+rebuild and ensure the switch is set in Program.Main and runtimeconfig.json.", "Diagnostic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { }
            try
            {
                if (_sender == null)
                {
                    MessageBox.Show("Identification requires a main form reference.");
                    this.Close();
                    return;
                }

                if (_sender.CurrentReader == null)
                {
                    MessageBox.Show("Please select a reader before starting identification.");
                    this.Close();
                    return;
                }

                if (_sender.Fmds == null || _sender.Fmds.Count == 0)
                {
                    MessageBox.Show("No enrolled templates available for identification.");
                    this.Close();
                    return;
                }

                if (identificationControl != null)
                {
                    identificationControl.Reader = _sender.CurrentReader;
                }
                else
                {
                    // See the SDK documentation for an explanation on threshold scores.
                    int thresholdScore = DPFJ_PROBABILITY_ONE * 1 / 100000;

                    identificationControl = new DPCtlUruNet.IdentificationControl(_sender.CurrentReader, _sender.Fmds.Values, thresholdScore, 10, Constants.CapturePriority.DP_PRIORITY_COOPERATIVE);
                    identificationControl.Location = new System.Drawing.Point(3, 3);
                    identificationControl.Name = "identificationControl";
                    identificationControl.Size = new System.Drawing.Size(397, 128);
                    identificationControl.TabIndex = 0;
                    identificationControl.OnIdentify += new DPCtlUruNet.IdentificationControl.FinishIdentification(this.identificationControl_OnIdentify);

                    // Be sure to set the maximum number of matches you want returned.
                    identificationControl.MaximumResult = 10;

                    this.Controls.Add(identificationControl);
                }

                try
                {
                    identificationControl.StartIdentification();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to start identification: " + ex.Message);
                    this.Close();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Identification initialization error: " + ex.Message);
                try { this.Close(); } catch { }
                return;
            }
        }

        private void identificationControl_OnIdentify(DPCtlUruNet.IdentificationControl IdentificationControl, IdentifyResult IdentificationResult)
        {
            // Marshal UI updates onto the UI thread
            Action updateUi = () =>
            {
                try
                {
                    if (IdentificationResult.ResultCode != Constants.ResultCode.DP_SUCCESS)
                    {
                        if (IdentificationResult.Indexes == null)
                        {
                            if (IdentificationResult.ResultCode == Constants.ResultCode.DP_INVALID_PARAMETER)
                            {
                                MessageBox.Show("Warning: Fake finger was detected.");
                            }
                            else if (IdentificationResult.ResultCode == Constants.ResultCode.DP_NO_DATA)
                            {
                                MessageBox.Show("Warning: No finger was detected.");
                            }
                            else
                            {
                                if (_sender.CurrentReader != null)
                                {
                                    _sender.CurrentReader.Dispose();
                                    _sender.CurrentReader = null;
                                }
                            }
                        }
                        else
                        {
                            if (_sender.CurrentReader != null)
                            {
                                _sender.CurrentReader.Dispose();
                                _sender.CurrentReader = null;
                            }

                            MessageBox.Show("Error:  " + IdentificationResult.ResultCode);
                        }
                    }
                    else
                    {
                        _sender.CurrentReader = IdentificationControl.Reader;
                        txtMessage.Text = txtMessage.Text + "OnIdentify:  " + (IdentificationResult.Indexes.Length.Equals(0) ? "No " : "One or more ") + "matches.  Try another finger.\r\n\r\n";
                    }

                    txtMessage.SelectionStart = txtMessage.TextLength;
                    txtMessage.ScrollToCaret();
                }
                catch { }
            };

            if (this.InvokeRequired)
            {
                this.BeginInvoke(updateUi);
            }
            else
            {
                updateUi();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void IdentificationControl_Closed(object sender, EventArgs e)
        {
            try
            {
                if (identificationControl != null)
                {
                    identificationControl.StopIdentification();
                    identificationControl.OnIdentify -= new DPCtlUruNet.IdentificationControl.FinishIdentification(this.identificationControl_OnIdentify);
                    this.Controls.Remove(identificationControl);
                    identificationControl = null;
                }
            }
            catch { }
        }
    }
}
//! @endcond