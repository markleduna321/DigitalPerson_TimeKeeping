namespace UareUSampleCSharp
{
    partial class IdentifyUser
    {
        private System.ComponentModel.IContainer components = null;
        internal System.Windows.Forms.Button btnBack;
        internal System.Windows.Forms.TextBox txtIdentifyUser;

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
            this.btnBack = new System.Windows.Forms.Button();
            this.txtIdentifyUser = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(276, 229);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // txtIdentifyUser
            // 
            this.txtIdentifyUser.Location = new System.Drawing.Point(12, 10);
            this.txtIdentifyUser.Multiline = true;
            this.txtIdentifyUser.Name = "txtIdentifyUser";
            this.txtIdentifyUser.Size = new System.Drawing.Size(339, 213);
            this.txtIdentifyUser.TabIndex = 5;
            // 
            // IdentifyUser
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(354, 262);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.txtIdentifyUser);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
#if !WindowsCE
            this.MaximumSize = new System.Drawing.Size(374, 312);
            this.MinimumSize = new System.Drawing.Size(374, 312);
            this.ClientSize = new System.Drawing.Size(374, 312);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
#endif
            this.Name = "IdentifyUser";
            this.Text = "Identify User";
            this.Load += new System.EventHandler(this.IdentifyUser_Load);
            this.Closed += new System.EventHandler(this.IdentifyUser_Closed);
            this.ResumeLayout(false);
        }
    }
}
