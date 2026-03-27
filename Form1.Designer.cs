namespace BiometricApp
{
    partial class TimeKeeping
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnOpenSample;
        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnBreak;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.DataGridView dgvEntries;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Button btnLogin;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timerClock = new System.Windows.Forms.Timer(components);
            panelBanner = new Panel();
            lblTime = new Label();
            btnOut = new Button();
            btnBreak = new Button();
            btnBack = new Button();
            btnIn = new Button();
            dgvEntries = new DataGridView();
            label1 = new Label();
            panelFinger = new Panel();
            picFinger = new PictureBox();
            groupInfo = new Panel();
            CompanyLogo = new PictureBox();
            picAvatar = new PictureBox();
            lblID = new Label();
            lblName = new Label();
            lblStatus = new Label();
            panel1 = new Panel();
            button1 = new Button();
            btnLogin = new Button();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colLocation = new DataGridViewTextBoxColumn();
            colMethod = new DataGridViewTextBoxColumn();
            panelBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEntries).BeginInit();
            panelFinger.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFinger).BeginInit();
            groupInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CompanyLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += TimerClock_Tick;
            // 
            // panelBanner
            // 
            panelBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelBanner.BackColor = Color.FromArgb(45, 45, 45);
            panelBanner.Controls.Add(lblTime);
            panelBanner.Location = new Point(12, 12);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(996, 271);
            panelBanner.TabIndex = 0;
            // 
            // lblTime
            // 
            lblTime.Dock = DockStyle.Fill;
            lblTime.Font = new Font("Segoe UI", 100F, FontStyle.Bold);
            lblTime.ForeColor = Color.White;
            lblTime.Location = new Point(0, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(996, 271);
            lblTime.TabIndex = 0;
            lblTime.Text = "00:00:00 PM";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            lblTime.Click += lblTime_Click;
            // 
            // btnOut
            // 
            btnOut.BackColor = Color.LightGray;
            btnOut.FlatAppearance.BorderSize = 0;
            btnOut.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOut.ForeColor = Color.Black;
            btnOut.Location = new Point(667, 581);
            btnOut.Margin = new Padding(10);
            btnOut.Name = "btnOut";
            btnOut.Size = new Size(136, 102);
            btnOut.TabIndex = 3;
            btnOut.Text = "OUT";
            btnOut.UseVisualStyleBackColor = false;
            btnOut.Click += BtnOut_Click;
            // 
            // btnBreak
            // 
            btnBreak.BackColor = Color.LightGray;
            btnBreak.FlatAppearance.BorderSize = 0;
            btnBreak.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBreak.ForeColor = Color.Black;
            btnBreak.Location = new Point(359, 581);
            btnBreak.Margin = new Padding(10);
            btnBreak.Name = "btnBreak";
            btnBreak.Size = new Size(130, 102);
            btnBreak.TabIndex = 1;
            btnBreak.Text = "Break";
            btnBreak.UseVisualStyleBackColor = false;
            btnBreak.Click += BtnBreak_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightGray;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.Black;
            btnBack.Location = new Point(509, 581);
            btnBack.Margin = new Padding(10);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(138, 101);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += BtnBack_Click;
            // 
            // btnIn
            // 
            btnIn.BackColor = Color.LightGray;
            btnIn.FlatAppearance.BorderSize = 0;
            btnIn.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIn.ForeColor = Color.Black;
            btnIn.Location = new Point(214, 581);
            btnIn.Margin = new Padding(10);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(125, 102);
            btnIn.TabIndex = 0;
            btnIn.Text = "IN";
            btnIn.UseVisualStyleBackColor = false;
            btnIn.Click += BtnIn_Click;
            // 
            // dgvEntries
            // 
            dgvEntries.AllowUserToAddRows = false;
            dgvEntries.AllowUserToDeleteRows = false;
            dgvEntries.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvEntries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEntries.Columns.AddRange(new DataGridViewColumn[] { colDate, colTime, colAction, colLocation, colMethod });
            dgvEntries.Location = new Point(12, 716);
            dgvEntries.Name = "dgvEntries";
            dgvEntries.ReadOnly = true;
            dgvEntries.RowHeadersVisible = false;
            dgvEntries.Size = new Size(996, 237);
            dgvEntries.TabIndex = 5;
            dgvEntries.CellContentClick += dgvEntries_CellContentClick;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(12, 956);
            label1.Name = "label1";
            label1.Size = new Size(380, 30);
            label1.TabIndex = 6;
            label1.Text = "Status : Last Sync 5h ago.";
            // 
            // panelFinger
            // 
            panelFinger.BackColor = SystemColors.ActiveBorder;
            panelFinger.BorderStyle = BorderStyle.FixedSingle;
            panelFinger.Controls.Add(picFinger);
            panelFinger.Location = new Point(685, 306);
            panelFinger.Name = "panelFinger";
            panelFinger.Size = new Size(220, 233);
            panelFinger.TabIndex = 1;
            // 
            // picFinger
            // 
            picFinger.BackColor = Color.White;
            picFinger.BorderStyle = BorderStyle.Fixed3D;
            picFinger.Location = new Point(16, 22);
            picFinger.Name = "picFinger";
            picFinger.Size = new Size(187, 180);
            picFinger.SizeMode = PictureBoxSizeMode.Zoom;
            picFinger.TabIndex = 0;
            picFinger.TabStop = false;
            picFinger.Click += picFinger_Click;
            // 
            // groupInfo
            // 
            groupInfo.BackColor = SystemColors.ActiveBorder;
            groupInfo.BorderStyle = BorderStyle.FixedSingle;
            groupInfo.Controls.Add(CompanyLogo);
            groupInfo.Controls.Add(picAvatar);
            groupInfo.Controls.Add(lblID);
            groupInfo.Controls.Add(lblName);
            groupInfo.Controls.Add(lblStatus);
            groupInfo.Location = new Point(105, 306);
            groupInfo.Name = "groupInfo";
            groupInfo.Size = new Size(574, 233);
            groupInfo.TabIndex = 0;
            // 
            // CompanyLogo
            // 
            CompanyLogo.BorderStyle = BorderStyle.FixedSingle;
            CompanyLogo.Location = new Point(188, 13);
            CompanyLogo.Name = "CompanyLogo";
            CompanyLogo.Size = new Size(370, 108);
            CompanyLogo.TabIndex = 4;
            CompanyLogo.TabStop = false;
            // 
            // picAvatar
            // 
            picAvatar.BorderStyle = BorderStyle.FixedSingle;
            picAvatar.Location = new Point(12, 13);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(160, 201);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            // 
            // lblID
            // 
            lblID.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblID.Location = new Point(178, 124);
            lblID.Name = "lblID";
            lblID.Size = new Size(380, 30);
            lblID.TabIndex = 1;
            lblID.Text = "ID #: ";
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblName.Location = new Point(178, 154);
            lblName.Name = "lblName";
            lblName.Size = new Size(380, 30);
            lblName.TabIndex = 2;
            lblName.Text = "Name : ";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStatus.Location = new Point(178, 184);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(380, 30);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status : ";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Location = new Point(1023, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(869, 941);
            panel1.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLogin.Location = new Point(1802, 959);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(90, 30);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += BtnLogin_Click;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colTime
            // 
            colTime.HeaderText = "Time";
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "Action";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // colLocation
            // 
            colLocation.HeaderText = "Employee ID";
            colLocation.Name = "colLocation";
            colLocation.ReadOnly = true;
            // 
            // colMethod
            // 
            colMethod.HeaderText = "Method";
            colMethod.Name = "colMethod";
            colMethod.ReadOnly = true;
            // 
            // TimeKeeping
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1904, 1041);
            Controls.Add(btnLogin);
            Controls.Add(panel1);
            Controls.Add(btnOut);
            Controls.Add(groupInfo);
            Controls.Add(btnBreak);
            Controls.Add(panelFinger);
            Controls.Add(btnBack);
            Controls.Add(btnIn);
            Controls.Add(label1);
            Controls.Add(panelBanner);
            Controls.Add(dgvEntries);
            Font = new Font("Segoe UI", 9F);
            Name = "TimeKeeping";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            FormClosed += TimeKeeping_FormClosed;
            Load += TimeKeeping_Load;
            panelBanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEntries).EndInit();
            panelFinger.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picFinger).EndInit();
            groupInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CompanyLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Panel panelFinger;
        private PictureBox picFinger;
        private Panel groupInfo;
        private PictureBox picAvatar;
        private Label lblID;
        private Label lblName;
        private Label lblStatus;
        private PictureBox CompanyLogo;
        private Panel panel1;
        private Button button1;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colLocation;
        private DataGridViewTextBoxColumn colMethod;
    }
}
