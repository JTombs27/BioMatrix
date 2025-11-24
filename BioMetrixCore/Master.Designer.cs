namespace BioMetrixCore
{
    partial class Master
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Master));
            this.tbxDeviceIP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxPort = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnPingDevice = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbxMachineNumber = new System.Windows.Forms.TextBox();
            this.btnBeep = new System.Windows.Forms.Button();
            this.btnDownloadFingerPrint = new System.Windows.Forms.Button();
            this.btnPullData = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.btnPowerOff = new System.Windows.Forms.Button();
            this.btnRestartDevice = new System.Windows.Forms.Button();
            this.btnGetDeviceTime = new System.Windows.Forms.Button();
            this.btnEnableDevice = new System.Windows.Forms.Button();
            this.btnDisableDevice = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGetAllUserID = new System.Windows.Forms.Button();
            this.btnUploadUserInfo = new System.Windows.Forms.Button();
            this.lblDeviceInfo = new System.Windows.Forms.Label();
            this.txtb_search_cats = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_date_from = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_date_to = new System.Windows.Forms.DateTimePicker();
            this.check_add_datefilter = new System.Windows.Forms.CheckBox();
            this.dataGridMachine = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.btnSyncHRIS = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_bio_location = new System.Windows.Forms.Label();
            this.check_auto_sync = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.schedGroup = new System.Windows.Forms.GroupBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.sched1 = new System.Windows.Forms.DateTimePicker();
            this.sched3 = new System.Windows.Forms.DateTimePicker();
            this.sched4 = new System.Windows.Forms.DateTimePicker();
            this.sched2 = new System.Windows.Forms.DateTimePicker();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMachine)).BeginInit();
            this.schedGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbxDeviceIP
            // 
            this.tbxDeviceIP.Location = new System.Drawing.Point(379, 135);
            this.tbxDeviceIP.Name = "tbxDeviceIP";
            this.tbxDeviceIP.Size = new System.Drawing.Size(143, 22);
            this.tbxDeviceIP.TabIndex = 0;
            this.tbxDeviceIP.Text = "192.168.160.230";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(309, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Device IP";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(309, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Port";
            // 
            // tbxPort
            // 
            this.tbxPort.Location = new System.Drawing.Point(379, 160);
            this.tbxPort.MaxLength = 6;
            this.tbxPort.Name = "tbxPort";
            this.tbxPort.Size = new System.Drawing.Size(41, 22);
            this.tbxPort.TabIndex = 2;
            this.tbxPort.Text = "4370";
            this.tbxPort.TextChanged += new System.EventHandler(this.tbxPort_TextChanged);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(525, 134);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(69, 23);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Visible = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnPingDevice
            // 
            this.btnPingDevice.Location = new System.Drawing.Point(525, 160);
            this.btnPingDevice.Name = "btnPingDevice";
            this.btnPingDevice.Size = new System.Drawing.Size(69, 23);
            this.btnPingDevice.TabIndex = 5;
            this.btnPingDevice.Text = "Ping Device";
            this.btnPingDevice.UseVisualStyleBackColor = true;
            this.btnPingDevice.Click += new System.EventHandler(this.btnPingDevice_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location = new System.Drawing.Point(382, 186);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.lblStatus.Size = new System.Drawing.Size(38, 25);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "label3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(421, 163);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Machine #:";
            // 
            // tbxMachineNumber
            // 
            this.tbxMachineNumber.Location = new System.Drawing.Point(483, 160);
            this.tbxMachineNumber.MaxLength = 3;
            this.tbxMachineNumber.Name = "tbxMachineNumber";
            this.tbxMachineNumber.Size = new System.Drawing.Size(39, 22);
            this.tbxMachineNumber.TabIndex = 8;
            this.tbxMachineNumber.Text = "230";
            this.tbxMachineNumber.TextChanged += new System.EventHandler(this.tbxMachineNumber_TextChanged);
            // 
            // btnBeep
            // 
            this.btnBeep.Location = new System.Drawing.Point(322, 378);
            this.btnBeep.Name = "btnBeep";
            this.btnBeep.Size = new System.Drawing.Size(65, 48);
            this.btnBeep.TabIndex = 5;
            this.btnBeep.Text = "Print";
            this.btnBeep.UseVisualStyleBackColor = true;
            this.btnBeep.Click += new System.EventHandler(this.btnBeep_Click);
            // 
            // btnDownloadFingerPrint
            // 
            this.btnDownloadFingerPrint.Location = new System.Drawing.Point(322, 215);
            this.btnDownloadFingerPrint.Name = "btnDownloadFingerPrint";
            this.btnDownloadFingerPrint.Size = new System.Drawing.Size(133, 48);
            this.btnDownloadFingerPrint.TabIndex = 9;
            this.btnDownloadFingerPrint.Text = "Get All User Info";
            this.btnDownloadFingerPrint.UseVisualStyleBackColor = true;
            this.btnDownloadFingerPrint.Click += new System.EventHandler(this.btnDownloadFingerPrint_Click);
            // 
            // btnPullData
            // 
            this.btnPullData.Location = new System.Drawing.Point(458, 215);
            this.btnPullData.Name = "btnPullData";
            this.btnPullData.Size = new System.Drawing.Size(133, 48);
            this.btnPullData.TabIndex = 10;
            this.btnPullData.Text = "Get Log Data";
            this.btnPullData.UseVisualStyleBackColor = true;
            this.btnPullData.Click += new System.EventHandler(this.btnPullData_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Control;
            this.pnlHeader.Controls.Add(this.label10);
            this.pnlHeader.Controls.Add(this.pictureBox2);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1389, 62);
            this.pnlHeader.TabIndex = 712;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label10.Location = new System.Drawing.Point(13, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(215, 13);
            this.label10.TabIndex = 909;
            this.label10.Text = "Provincial Government Of Davao de Oro";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::BioMetrixCore.Properties.Resources.bp_white_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(1324, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(65, 55);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(116)))), ((int)(((byte)(116)))));
            this.lblHeader.Location = new System.Drawing.Point(12, 13);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(306, 19);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "BIOMETRIC MANAGEMENT PROGRAM";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::BioMetrixCore.Properties.Resources.ddo_logo_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(1253, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(65, 55);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.AllowUserToOrderColumns = true;
            this.dgvRecords.AllowUserToResizeColumns = false;
            this.dgvRecords.AllowUserToResizeRows = false;
            this.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecords.Location = new System.Drawing.Point(0, 0);
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.Size = new System.Drawing.Size(780, 479);
            this.dgvRecords.TabIndex = 883;
            // 
            // btnPowerOff
            // 
            this.btnPowerOff.Location = new System.Drawing.Point(458, 378);
            this.btnPowerOff.Name = "btnPowerOff";
            this.btnPowerOff.Size = new System.Drawing.Size(65, 48);
            this.btnPowerOff.TabIndex = 885;
            this.btnPowerOff.Text = "Power Off";
            this.btnPowerOff.UseVisualStyleBackColor = true;
            this.btnPowerOff.Click += new System.EventHandler(this.btnPowerOff_Click);
            // 
            // btnRestartDevice
            // 
            this.btnRestartDevice.Location = new System.Drawing.Point(390, 378);
            this.btnRestartDevice.Name = "btnRestartDevice";
            this.btnRestartDevice.Size = new System.Drawing.Size(65, 48);
            this.btnRestartDevice.TabIndex = 886;
            this.btnRestartDevice.Text = "Restart Device";
            this.btnRestartDevice.UseVisualStyleBackColor = true;
            this.btnRestartDevice.Click += new System.EventHandler(this.btnRestartDevice_Click);
            // 
            // btnGetDeviceTime
            // 
            this.btnGetDeviceTime.Location = new System.Drawing.Point(458, 324);
            this.btnGetDeviceTime.Name = "btnGetDeviceTime";
            this.btnGetDeviceTime.Size = new System.Drawing.Size(133, 48);
            this.btnGetDeviceTime.TabIndex = 887;
            this.btnGetDeviceTime.Text = "Get Device Time";
            this.btnGetDeviceTime.UseVisualStyleBackColor = true;
            this.btnGetDeviceTime.Click += new System.EventHandler(this.btnGetDeviceTime_Click);
            // 
            // btnEnableDevice
            // 
            this.btnEnableDevice.Location = new System.Drawing.Point(458, 269);
            this.btnEnableDevice.Name = "btnEnableDevice";
            this.btnEnableDevice.Size = new System.Drawing.Size(133, 48);
            this.btnEnableDevice.TabIndex = 889;
            this.btnEnableDevice.Text = "Enable Device";
            this.btnEnableDevice.UseVisualStyleBackColor = true;
            this.btnEnableDevice.Click += new System.EventHandler(this.btnEnableDevice_Click);
            // 
            // btnDisableDevice
            // 
            this.btnDisableDevice.Location = new System.Drawing.Point(526, 378);
            this.btnDisableDevice.Name = "btnDisableDevice";
            this.btnDisableDevice.Size = new System.Drawing.Size(65, 48);
            this.btnDisableDevice.TabIndex = 890;
            this.btnDisableDevice.Text = "Disable Device";
            this.btnDisableDevice.UseVisualStyleBackColor = true;
            this.btnDisableDevice.Click += new System.EventHandler(this.btnDisableDevice_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.dgvRecords);
            this.panel1.Controls.Add(this.flowLayoutPanel1);
            this.panel1.Location = new System.Drawing.Point(597, 110);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(780, 479);
            this.panel1.TabIndex = 891;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(780, 0);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // btnGetAllUserID
            // 
            this.btnGetAllUserID.Location = new System.Drawing.Point(322, 269);
            this.btnGetAllUserID.Name = "btnGetAllUserID";
            this.btnGetAllUserID.Size = new System.Drawing.Size(133, 48);
            this.btnGetAllUserID.TabIndex = 892;
            this.btnGetAllUserID.Text = "Get All User ID";
            this.btnGetAllUserID.UseVisualStyleBackColor = true;
            this.btnGetAllUserID.Click += new System.EventHandler(this.btnGetAllUserID_Click);
            // 
            // btnUploadUserInfo
            // 
            this.btnUploadUserInfo.Location = new System.Drawing.Point(322, 324);
            this.btnUploadUserInfo.Name = "btnUploadUserInfo";
            this.btnUploadUserInfo.Size = new System.Drawing.Size(133, 48);
            this.btnUploadUserInfo.TabIndex = 893;
            this.btnUploadUserInfo.Text = "Upload User Info";
            this.btnUploadUserInfo.UseVisualStyleBackColor = true;
            this.btnUploadUserInfo.Click += new System.EventHandler(this.btnUploadUserInfo_Click);
            // 
            // lblDeviceInfo
            // 
            this.lblDeviceInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDeviceInfo.Location = new System.Drawing.Point(138, 92);
            this.lblDeviceInfo.Name = "lblDeviceInfo";
            this.lblDeviceInfo.Size = new System.Drawing.Size(447, 18);
            this.lblDeviceInfo.TabIndex = 892;
            this.lblDeviceInfo.Text = "Device Info : --";
            // 
            // txtb_search_cats
            // 
            this.txtb_search_cats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtb_search_cats.Location = new System.Drawing.Point(1274, 84);
            this.txtb_search_cats.Name = "txtb_search_cats";
            this.txtb_search_cats.Size = new System.Drawing.Size(100, 23);
            this.txtb_search_cats.TabIndex = 894;
            this.txtb_search_cats.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtb_search_cats_KeyPress);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1200, 84);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 23);
            this.label4.TabIndex = 895;
            this.label4.Text = "Search ID:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_date_from
            // 
            this.txt_date_from.CustomFormat = "yyyy-MM-dd";
            this.txt_date_from.Enabled = false;
            this.txt_date_from.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txt_date_from.Location = new System.Drawing.Point(671, 85);
            this.txt_date_from.Name = "txt_date_from";
            this.txt_date_from.Size = new System.Drawing.Size(101, 22);
            this.txt_date_from.TabIndex = 896;
            this.txt_date_from.ValueChanged += new System.EventHandler(this.txt_date_to_ValueChanged);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(600, 78);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 32);
            this.label5.TabIndex = 897;
            this.label5.Text = "Date From:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(802, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(30, 32);
            this.label6.TabIndex = 899;
            this.label6.Text = "To :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_date_to
            // 
            this.txt_date_to.CustomFormat = "yyyy-MM-dd";
            this.txt_date_to.Enabled = false;
            this.txt_date_to.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txt_date_to.Location = new System.Drawing.Point(838, 85);
            this.txt_date_to.Name = "txt_date_to";
            this.txt_date_to.Size = new System.Drawing.Size(96, 22);
            this.txt_date_to.TabIndex = 898;
            this.txt_date_to.ValueChanged += new System.EventHandler(this.txt_date_to_ValueChanged);
            // 
            // check_add_datefilter
            // 
            this.check_add_datefilter.AutoSize = true;
            this.check_add_datefilter.Location = new System.Drawing.Point(944, 88);
            this.check_add_datefilter.Name = "check_add_datefilter";
            this.check_add_datefilter.Size = new System.Drawing.Size(84, 17);
            this.check_add_datefilter.TabIndex = 900;
            this.check_add_datefilter.Text = "Apply Filter";
            this.check_add_datefilter.UseVisualStyleBackColor = true;
            this.check_add_datefilter.CheckedChanged += new System.EventHandler(this.check_add_datefilter_CheckedChanged);
            // 
            // dataGridMachine
            // 
            this.dataGridMachine.AllowUserToAddRows = false;
            this.dataGridMachine.AllowUserToDeleteRows = false;
            this.dataGridMachine.AllowUserToResizeRows = false;
            this.dataGridMachine.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridMachine.Location = new System.Drawing.Point(12, 110);
            this.dataGridMachine.Name = "dataGridMachine";
            this.dataGridMachine.ReadOnly = true;
            this.dataGridMachine.Size = new System.Drawing.Size(291, 479);
            this.dataGridMachine.TabIndex = 0;
            this.dataGridMachine.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridMachine_CellContentDoubleClick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(11, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(109, 13);
            this.label7.TabIndex = 901;
            this.label7.Text = "Biometric Machines";
            // 
            // btnSyncHRIS
            // 
            this.btnSyncHRIS.Location = new System.Drawing.Point(458, 433);
            this.btnSyncHRIS.Name = "btnSyncHRIS";
            this.btnSyncHRIS.Size = new System.Drawing.Size(133, 43);
            this.btnSyncHRIS.TabIndex = 902;
            this.btnSyncHRIS.Text = "Sync To HRIS";
            this.btnSyncHRIS.UseVisualStyleBackColor = true;
            this.btnSyncHRIS.Click += new System.EventHandler(this.btnSyncHRIS_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(309, 191);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 13);
            this.label9.TabIndex = 904;
            this.label9.Text = "BIO Status: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(309, 111);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 13);
            this.label8.TabIndex = 905;
            this.label8.Text = "Location:";
            // 
            // lbl_bio_location
            // 
            this.lbl_bio_location.AutoSize = true;
            this.lbl_bio_location.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bio_location.Location = new System.Drawing.Point(376, 111);
            this.lbl_bio_location.Name = "lbl_bio_location";
            this.lbl_bio_location.Size = new System.Drawing.Size(57, 13);
            this.lbl_bio_location.TabIndex = 906;
            this.lbl_bio_location.Text = "Select Bio";
            // 
            // check_auto_sync
            // 
            this.check_auto_sync.AutoSize = true;
            this.check_auto_sync.Location = new System.Drawing.Point(322, 485);
            this.check_auto_sync.Name = "check_auto_sync";
            this.check_auto_sync.Size = new System.Drawing.Size(142, 17);
            this.check_auto_sync.TabIndex = 907;
            this.check_auto_sync.Text = "Auto Extract/HRIS Sync";
            this.check_auto_sync.UseVisualStyleBackColor = true;
            this.check_auto_sync.MouseCaptureChanged += new System.EventHandler(this.Check_auto_sync_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(322, 433);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 43);
            this.button1.TabIndex = 908;
            this.button1.Text = "Show Auto Sync Log";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // schedGroup
            // 
            this.schedGroup.Controls.Add(this.label14);
            this.schedGroup.Controls.Add(this.label13);
            this.schedGroup.Controls.Add(this.label12);
            this.schedGroup.Controls.Add(this.label11);
            this.schedGroup.Controls.Add(this.sched1);
            this.schedGroup.Controls.Add(this.sched3);
            this.schedGroup.Controls.Add(this.sched4);
            this.schedGroup.Controls.Add(this.sched2);
            this.schedGroup.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.schedGroup.Location = new System.Drawing.Point(322, 507);
            this.schedGroup.Name = "schedGroup";
            this.schedGroup.Size = new System.Drawing.Size(269, 82);
            this.schedGroup.TabIndex = 909;
            this.schedGroup.TabStop = false;
            this.schedGroup.Text = "Auto Sync Option";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(150, 53);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(30, 13);
            this.label14.TabIndex = 10;
            this.label14.Text = "4th :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 53);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(30, 13);
            this.label13.TabIndex = 9;
            this.label13.Text = "3rd :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(148, 26);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(33, 13);
            this.label12.TabIndex = 8;
            this.label12.Text = "2nd :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 13);
            this.label11.TabIndex = 7;
            this.label11.Text = "1st :";
            // 
            // sched1
            // 
            this.sched1.CustomFormat = "hh:mm tt";
            this.sched1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.sched1.Location = new System.Drawing.Point(49, 21);
            this.sched1.Name = "sched1";
            this.sched1.ShowUpDown = true;
            this.sched1.Size = new System.Drawing.Size(81, 22);
            this.sched1.TabIndex = 6;
            // 
            // sched3
            // 
            this.sched3.CustomFormat = "hh:mm tt";
            this.sched3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.sched3.Location = new System.Drawing.Point(49, 49);
            this.sched3.Name = "sched3";
            this.sched3.ShowUpDown = true;
            this.sched3.Size = new System.Drawing.Size(81, 22);
            this.sched3.TabIndex = 5;
            // 
            // sched4
            // 
            this.sched4.CustomFormat = "hh:mm tt";
            this.sched4.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.sched4.Location = new System.Drawing.Point(182, 49);
            this.sched4.Name = "sched4";
            this.sched4.ShowUpDown = true;
            this.sched4.Size = new System.Drawing.Size(81, 22);
            this.sched4.TabIndex = 4;
            // 
            // sched2
            // 
            this.sched2.CustomFormat = "hh:mm tt";
            this.sched2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.sched2.Location = new System.Drawing.Point(182, 21);
            this.sched2.Name = "sched2";
            this.sched2.ShowUpDown = true;
            this.sched2.Size = new System.Drawing.Size(81, 22);
            this.sched2.TabIndex = 3;
            // 
            // Master
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1389, 602);
            this.Controls.Add(this.schedGroup);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.check_auto_sync);
            this.Controls.Add(this.lbl_bio_location);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnSyncHRIS);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dataGridMachine);
            this.Controls.Add(this.check_add_datefilter);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_date_to);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtb_search_cats);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnUploadUserInfo);
            this.Controls.Add(this.btnPingDevice);
            this.Controls.Add(this.txt_date_from);
            this.Controls.Add(this.tbxPort);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxMachineNumber);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnPowerOff);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbxDeviceIP);
            this.Controls.Add(this.btnRestartDevice);
            this.Controls.Add(this.btnDisableDevice);
            this.Controls.Add(this.btnEnableDevice);
            this.Controls.Add(this.btnBeep);
            this.Controls.Add(this.btnGetDeviceTime);
            this.Controls.Add(this.btnGetAllUserID);
            this.Controls.Add(this.btnPullData);
            this.Controls.Add(this.btnDownloadFingerPrint);
            this.Controls.Add(this.lblDeviceInfo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(615, 425);
            this.Name = "Master";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HRIS Biometric Device Managment";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMachine)).EndInit();
            this.schedGroup.ResumeLayout(false);
            this.schedGroup.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbxDeviceIP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnPingDevice;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbxMachineNumber;
        private System.Windows.Forms.Button btnBeep;
        private System.Windows.Forms.Button btnDownloadFingerPrint;
        private System.Windows.Forms.Button btnPullData;
        private System.Windows.Forms.Panel pnlHeader;
        public System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Button btnPowerOff;
        private System.Windows.Forms.Button btnRestartDevice;
        private System.Windows.Forms.Button btnGetDeviceTime;
        private System.Windows.Forms.Button btnEnableDevice;
        private System.Windows.Forms.Button btnDisableDevice;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lblDeviceInfo;
        private System.Windows.Forms.Button btnGetAllUserID;
        private System.Windows.Forms.Button btnUploadUserInfo;
        private System.Windows.Forms.TextBox txtb_search_cats;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker txt_date_from;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker txt_date_to;
        private System.Windows.Forms.CheckBox check_add_datefilter;
        private System.Windows.Forms.DataGridView dataGridMachine;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnSyncHRIS;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_bio_location;
        private System.Windows.Forms.CheckBox check_auto_sync;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox schedGroup;
        private System.Windows.Forms.DateTimePicker sched1;
        private System.Windows.Forms.DateTimePicker sched3;
        private System.Windows.Forms.DateTimePicker sched4;
        private System.Windows.Forms.DateTimePicker sched2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
    }
}

