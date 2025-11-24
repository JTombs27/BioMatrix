///
///    Experimented By : Ozesh Thapa
///    Email: dablackscarlet@gmail.com
///
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using System.Linq;
using BioMetrixCore.models;
using System.Data.Entity;
using System.Threading;
using System.IO;
using System.Drawing.Printing;
using CrystalDecisions.CrystalReports.Engine;

namespace BioMetrixCore
{
    public partial class Master : Form
    {
        DeviceManipulator manipulator = new DeviceManipulator();
        DeviceManipulator manipulator2 = new DeviceManipulator();
        ICollection<MachineInfo> lstMachineInfo;
        ICollection<MachineInfo> lstMachineInfo_filltered;
        public ZkemClient objZkeeper;
        public ZkemClient objZkeeper2;

        private bool isDeviceConnected = false;
      

        HRIS_BTHEntities db_bth = new HRIS_BTHEntities();
        HRIS_DTREntities db_dtr = new HRIS_DTREntities();

        private CancellationTokenSource cancellationTokenSource;
        

        public class BioMachine
        {
            public string Machine { get; set; }
            public string IP { get; set; }
            public int? Port { get; set; }
            public int Number { get; set; }
            public int? ExtractType { get; set; }
        }
        private List<BioMachine> machines;

        public bool IsDeviceConnected
        {
            get { return isDeviceConnected; }
            set
            {
                isDeviceConnected = value;
                if (isDeviceConnected)
                {
                    ShowStatusBar("The device is connected !!", true);
                    btnConnect.Text = "Disconnect";
                    ToggleControls(true);
                }
                else
                {
                    ShowStatusBar("The device is diconnected !!", true);
                    objZkeeper.Disconnect();
                    btnConnect.Text = "Connect";
                    ToggleControls(false);
                }
            }
        }


        private void ToggleControls(bool value)
        {
            btnBeep.Enabled                 = true;//value;
            btnDownloadFingerPrint.Enabled  = false;//value;
            btnPowerOff.Enabled             = false;//value;
            btnRestartDevice.Enabled        = false;//value;
            btnGetDeviceTime.Enabled        = false;//value;
            btnEnableDevice.Enabled         = false;//value;
            btnDisableDevice.Enabled        = false;//value;
            btnGetAllUserID.Enabled         = false;//value;
            btnUploadUserInfo.Enabled       = false;//value;

            btnPullData.Enabled = value;
            tbxMachineNumber.Enabled = !value;
            tbxPort.Enabled = !value;
            tbxDeviceIP.Enabled = !value;

        }

        public Master()
        {
            InitializeComponent();
            ToggleControls(false);
            ShowStatusBar(string.Empty, true);
            DisplayEmpty();
            showMachines();
        }



        //private async Task<HttpResponseMessage> PostXAsync()
        //{
        //    string apiUrl = "http://hris.dvodeoro.local/cSSPDS/PrimeTrainingAPI"; // Replace with your API URL
        //                                                                          // Values to send
        //    var data = new List<personnel_learnanddevt_tbl>
        //    {
        //        new personnel_learnanddevt_tbl { seq_no = 1, action = "approved", conducted_by = "PHRMDO", created_by = "U2092", created_dttm=DateTime.Now, empl_id = "2092", ldnf_number = "test", learn_devt_from = "2024-11-11", learn_devt_title = "Test From Runing Bio", learn_devt_to = "2024-11-11", learn_devt_type="Technical", no_of_hrs = 8, participants_id = "TEST XXX", user_toke= "U2092L1nkoE4P3Uj8YKSJl50Q73URZD7AZx" }
        //    };
        //    using (HttpClient client = new HttpClient())
        //    {
        //        try
        //        {
        //            apiUrl = "https://hris.dvodeoro.ph/cSSPDS/PrimeTrainingAPI";

        //            string jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);
        //            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
        //            // Send POST request and get response
        //            HttpResponseMessage response = await client.PostAsync(apiUrl, content);
        //            //HttpResponseMessage response = await client.GetAsync(apiUrl);

        //            // Check if request was successful
        //            if (response.IsSuccessStatusCode)
        //            {
        //                Console.WriteLine("Values sent successfully.");
        //            }
        //            else
        //            {
        //                Console.WriteLine("Error occurred: " + response.StatusCode);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine("Exception occurred: " + ex.Message);
        //        }
        //    }
        //    throw new NotImplementedException();
        //}




        /// <summary>
        /// Your Events will reach here if implemented
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="actionType"></param>
        private void RaiseDeviceEvent(object sender, string actionType)
        {
            switch (actionType)
            {
                case UniversalStatic.acx_Disconnect:
                    {
                        ShowStatusBar("The device is switched off", true);
                        DisplayEmpty();
                        btnConnect.Text = "Connect";
                        ToggleControls(false);
                        break;
                    }

                default:
                    break;
            }

        }

        private void RaiseDeviceEvent2(object sender, string actionType)
        {
            switch (actionType)
            {
                case UniversalStatic.acx_Disconnect:
                    {
                        //ShowStatusBar("The device is switched off", true);
                        //DisplayEmpty();
                        //btnConnect.Text = "Connect";
                        //ToggleControls(false);
                        break;
                    }

                default:
                    break;
            }

        }

        private void showMachines()
        {
            using (var context = new HRIS_DTREntities())
            {
                machines = context.bio_machine_info_tbl
                 .Where(e => e.ip_address != "")  // Filter condition
                 .OrderBy(e => e.bio_location)   // Order the results
                 .Select(e => new BioMachine
                 {
                    // Map database fields to BioMachine properties
                    Machine = e.bio_location,
                     IP = e.ip_address,
                     Port = e.port_number,
                     Number = e.MachineNumber,
                     ExtractType = e.extract_type
                 })
                 .ToList();
                BindToGridViewMachine(machines);
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                ShowStatusBar(string.Empty, true);
                
                string ipAddress = tbxDeviceIP.Text.Trim();
                string port = tbxPort.Text.Trim();
                if (ipAddress == string.Empty || port == string.Empty)
                    throw new Exception("The Device IP Address and Port is mandotory !!");

                int portNumber = Int32.Parse(port);
                if (!int.TryParse(port, out portNumber))
                    throw new Exception("Not a valid port number");

                bool isValidIpA = UniversalStatic.ValidateIP(ipAddress);
                if (!isValidIpA)
                    throw new Exception("The Device IP is invalid !!");

                isValidIpA = UniversalStatic.PingTheDevice(ipAddress);
                if (!isValidIpA)
                    throw new Exception("The device at " + ipAddress + ":" + port + " did not respond!!");

                objZkeeper = new ZkemClient(RaiseDeviceEvent);   
                IsDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

                if (IsDeviceConnected)
                {
                    string deviceInfo = manipulator.FetchDeviceInfo(objZkeeper, int.Parse(tbxMachineNumber.Text.Trim()));
                    lblDeviceInfo.Text = deviceInfo;
                }

            }
            catch (Exception ex)
            {
                ShowStatusBar(ex.Message, false);
            }
            this.Cursor = Cursors.Default;

        }


        public void ShowStatusBar(string message, bool type)
        {
            if (message.Trim() == string.Empty)
            {
                lblStatus.Visible = false;
                return;
            }

            lblStatus.Visible = true;
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.White;

            if (type)
                lblStatus.BackColor = Color.FromArgb(79, 208, 154);
            else
                lblStatus.BackColor = Color.FromArgb(230, 112, 134);
        }


        private void btnPingDevice_Click(object sender, EventArgs e)
        {
            ShowStatusBar(string.Empty, true);

            string ipAddress = tbxDeviceIP.Text.Trim();

            bool isValidIpA = UniversalStatic.ValidateIP(ipAddress);
            if (!isValidIpA)
                throw new Exception("The Device IP is invalid !!");

            isValidIpA = UniversalStatic.PingTheDevice(ipAddress);
            if (isValidIpA)
                ShowStatusBar("The device is active", true);
            else
                ShowStatusBar("Could not read any response", false);
        }

        private void btnGetAllUserID_Click(object sender, EventArgs e)
        {
            try
            {
                ICollection<UserIDInfo> lstUserIDInfo = manipulator.GetAllUserID(objZkeeper, int.Parse(tbxMachineNumber.Text.Trim()));

                if (lstUserIDInfo != null && lstUserIDInfo.Count > 0)
                {
                    BindToGridView(lstUserIDInfo);
                    ShowStatusBar(lstUserIDInfo.Count + " records found !!", true);
                }
                else
                {
                    DisplayEmpty();
                    DisplayListOutput("No records found");
                }

            }
            catch (Exception ex)
            {
                DisplayListOutput(ex.Message);
            }

        }

        private void SearchInGrid(String searchText)
        {
            check_add_datefilter.Enabled = false;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                // If search is empty, display all data
                if (check_add_datefilter.Checked)
                {
                    lstMachineInfo_filltered = lstMachineInfo.Where(item =>
                                           DateTime.Parse(item.DateOnlyRecord).Date >= txt_date_from.Value.Date && // Only compare dates, ignoring time
                                           DateTime.Parse(item.DateOnlyRecord).Date <= txt_date_to.Value.Date // Same for the end date
                                       ).ToList();

                    BindToGridView(lstMachineInfo_filltered);
                }
                else
                {
                    BindToGridView(lstMachineInfo);
                }
            }
            else
            {
                // If search is empty, display all data
                if (check_add_datefilter.Checked)
                {
                    lstMachineInfo_filltered = lstMachineInfo
                                        .Where(item =>
                                            (string.IsNullOrEmpty(searchText) || item.EMPLID.ToString() == searchText) && // Avoid string conversion if searchText is empty
                                            DateTime.Parse(item.DateOnlyRecord).Date >= txt_date_from.Value.Date && // Only compare dates, ignoring time
                                            DateTime.Parse(item.DateOnlyRecord).Date <= txt_date_to.Value.Date // Same for the end date
                                        )
                                        .ToList();
                    BindToGridView(lstMachineInfo_filltered);
                }
                else
                {

                    lstMachineInfo_filltered = lstMachineInfo.Where(item =>
                        item.EMPLID.ToString() == searchText
                    ).ToList();

                    BindToGridView(lstMachineInfo_filltered);
                }

            }
            check_add_datefilter.Enabled = true;
        }
        

        private void btnBeep_Click(object sender, EventArgs e)
        {
            //objZkeeper.Beep(100);
            ReportDocument report = new ReportDocument();
            string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "test.rpt");

            if (!File.Exists(reportPath))
            {
                throw new FileNotFoundException("Report file not found at: " + reportPath);
            }
            report.Load(reportPath);
            report.PrintToPrinter(1, false, 0, 0);
        }

        private void btnDownloadFingerPrint_Click(object sender, EventArgs e)
        {
            try
            {
                ShowStatusBar(string.Empty, true);

                ICollection<UserInfo> lstFingerPrintTemplates = manipulator.GetAllUserInfo(objZkeeper, int.Parse(tbxMachineNumber.Text.Trim()));
                if (lstFingerPrintTemplates != null && lstFingerPrintTemplates.Count > 0)
                {
                    BindToGridView(lstFingerPrintTemplates);
                    ShowStatusBar(lstFingerPrintTemplates.Count + " records found !!", true);
                }
                else
                    DisplayListOutput("No records found");
            }
            catch (Exception ex)
            {
                DisplayListOutput(ex.Message);
            }

        }


        private void btnPullData_Click(object sender, EventArgs e)
        {
            try
            {
                ShowStatusBar(string.Empty, true);

                lstMachineInfo = manipulator.GetLogData(objZkeeper, int.Parse(tbxMachineNumber.Text.Trim()));

                if (lstMachineInfo != null && lstMachineInfo.Count > 0)
                {
                    //BindToGridView(lstMachineInfo);
                    SearchInGrid(txtb_search_cats.Text.ToString().Trim());
                    ShowStatusBar(lstMachineInfo.Count + " records found !!", true);
                }
                else
                    DisplayListOutput("No records found");
            }
            catch (Exception ex)
            {
                DisplayListOutput(ex.Message);
            }

        }


        private void ClearGrid()
        {
            if (dgvRecords.Controls.Count > 2)
            { dgvRecords.Controls.RemoveAt(2); }


            dgvRecords.DataSource = null;
            dgvRecords.Controls.Clear();
            dgvRecords.Rows.Clear();
            dgvRecords.Columns.Clear();
        }

        private void ClearGrid2()
        {
            if (dataGridMachine.Controls.Count > 2)
            { dataGridMachine.Controls.RemoveAt(2); }


            dataGridMachine.DataSource = null;
            dataGridMachine.Controls.Clear();
            dataGridMachine.Rows.Clear();
            dataGridMachine.Columns.Clear();
        }

        private void BindToGridView(object list)
        {
            ClearGrid();
            dgvRecords.DataSource = list;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.AllowUserToOrderColumns = true;
            UniversalStatic.ChangeGridProperties(dgvRecords);
        }
        private void BindToGridViewMachine(object list)
        {
            ClearGrid2();
            dataGridMachine.DataSource = list;
            dataGridMachine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }



        private void DisplayListOutput(string message)
        {
            if (dgvRecords.Controls.Count > 2)
            { dgvRecords.Controls.RemoveAt(2); }

            ShowStatusBar(message, false);
        }

        private void DisplayEmpty()
        {
            ClearGrid();
            dgvRecords.Controls.Add(new DataEmpty());
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        { UniversalStatic.DrawLineInFooter(pnlHeader, Color.FromArgb(204, 204, 204), 2); }



        private void btnPowerOff_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;

            var resultDia = DialogResult.None;
            resultDia = MessageBox.Show("Do you wish to Power Off the Device ??", "Power Off Device", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultDia == DialogResult.Yes)
            {
                bool deviceOff = objZkeeper.PowerOffDevice(int.Parse(tbxMachineNumber.Text.Trim()));

            }

            this.Cursor = Cursors.Default;
        }

        private void btnRestartDevice_Click(object sender, EventArgs e)
        {

            DialogResult rslt = MessageBox.Show("Do you wish to restart the device now ??", "Restart Device", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rslt == DialogResult.Yes)
            {
                if (objZkeeper.RestartDevice(int.Parse(tbxMachineNumber.Text.Trim())))
                    ShowStatusBar("The device is being restarted, Please wait...", true);
                else
                    ShowStatusBar("Operation failed,please try again", false);
            }

        }

        private void btnGetDeviceTime_Click(object sender, EventArgs e)
        {
            int machineNumber = int.Parse(tbxMachineNumber.Text.Trim());
            int dwYear = 0;
            int dwMonth = 0;
            int dwDay = 0;
            int dwHour = 0;
            int dwMinute = 0;
            int dwSecond = 0;

            bool result = objZkeeper.GetDeviceTime(machineNumber, ref dwYear, ref dwMonth, ref dwDay, ref dwHour, ref dwMinute, ref dwSecond);

            string deviceTime = new DateTime(dwYear, dwMonth, dwDay, dwHour, dwMinute, dwSecond).ToString();
            List<DeviceTimeInfo> lstDeviceInfo = new List<DeviceTimeInfo>();
            lstDeviceInfo.Add(new DeviceTimeInfo() { DeviceTime = deviceTime });
            BindToGridView(lstDeviceInfo);
        }


        private void btnEnableDevice_Click(object sender, EventArgs e)
        {
            // This is of no use since i implemented zkemKeeper the other way
            bool deviceEnabled = objZkeeper.EnableDevice(int.Parse(tbxMachineNumber.Text.Trim()), true);

        }



        private void btnDisableDevice_Click(object sender, EventArgs e)
        {
            // This is of no use since i implemented zkemKeeper the other way
            bool deviceDisabled = objZkeeper.DisableDeviceWithTimeOut(int.Parse(tbxMachineNumber.Text.Trim()), 3000);
        }

        private void tbxPort_TextChanged(object sender, EventArgs e)
        { UniversalStatic.ValidateInteger(tbxPort); }

        private void tbxMachineNumber_TextChanged(object sender, EventArgs e)
        { UniversalStatic.ValidateInteger(tbxMachineNumber); }

        private void btnUploadUserInfo_Click(object sender, EventArgs e)
        {
            // Add you new UserInfo Here and  uncomment the below code
            //List<UserInfo> lstUserInfo = new List<UserInfo>();
            //manipulator.UploadFTPTemplate(objZkeeper, int.Parse(tbxMachineNumber.Text.Trim()), lstUserInfo);
        }

        private void txtb_search_cats_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                SearchInGrid(txtb_search_cats.Text);
            }
        }

        private void check_add_datefilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_add_datefilter.Checked)
            {
                txt_date_from.Enabled = true;
                txt_date_to.Enabled = true;
            }
            else
            {
                txt_date_from.Enabled = false;
                txt_date_to.Enabled = false;
            }
            SearchInGrid(txtb_search_cats.Text);
        }

        private void txt_date_to_ValueChanged(object sender, EventArgs e)
        {
            SearchInGrid(txtb_search_cats.Text);
        }

        private void dataGridMachine_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridMachine.Rows[e.RowIndex];
            ToggleControls(false);
            ShowStatusBar(string.Empty, true);
            DisplayEmpty();
            
            lbl_bio_location.Text   = row.Cells[0].Value.ToString();
            tbxDeviceIP.Text        = row.Cells[1].Value.ToString();
            tbxPort.Text            = row.Cells[2].Value.ToString();
            tbxMachineNumber.Text   = row.Cells[3].Value.ToString();

            try
            {
                this.Cursor = Cursors.WaitCursor;
                ShowStatusBar(string.Empty, true);
                string ipAddress = tbxDeviceIP.Text.Trim();
                string port = tbxPort.Text.Trim();
                if (ipAddress == string.Empty || port == string.Empty)
                    throw new Exception("The Device IP Address and Port is mandotory !!");

                int portNumber = Int32.Parse(port);
                if (!int.TryParse(port, out portNumber))
                    throw new Exception("Not a valid port number");

                bool isValidIpA = UniversalStatic.ValidateIP(ipAddress);
                if (!isValidIpA)
                    throw new Exception("The Device IP is invalid !!");

                isValidIpA = UniversalStatic.PingTheDevice(ipAddress);
                if (!isValidIpA)
                    throw new Exception("The device at " + ipAddress + ":" + port + " did not respond!!");

                objZkeeper = new ZkemClient(RaiseDeviceEvent);
                IsDeviceConnected = objZkeeper.Connect_Net(ipAddress, portNumber);

                if (IsDeviceConnected)
                {
                    string deviceInfo = manipulator.FetchDeviceInfo(objZkeeper, int.Parse(tbxMachineNumber.Text.Trim()));
                    lblDeviceInfo.Text = deviceInfo;
                }

            }
            catch (Exception ex)
            {
                ShowStatusBar(ex.Message, false);
            }
            this.Cursor = Cursors.Default;
        }

        private async void btnSyncHRIS_Click(object sender, EventArgs e)
        {
            try
            {
                if (check_add_datefilter.Checked)
                {
                    DialogResult result = MessageBox.Show(
                        "Are you sure to Sync this data?",
                        "Sync Confirmation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result == DialogResult.Yes)
                    {
                        // Ensure new DbContext instances for each operation
                        using (var db_bth = new HRIS_BTHEntities()) // Replace YourDbContext with the actual type
                        using (var db_dtr = new HRIS_DTREntities()) // Replace YourDbContext with the actual type
                        {
                            // Create and save the process entry
                            var latestProcess = await db_bth.prcmonitor_tbl
                                .OrderByDescending(a => a.prc_nbr)
                                .FirstOrDefaultAsync();
                            prcmonitor_tbl processTable = new prcmonitor_tbl
                            {
                                prc_nbr             = (latestProcess?.prc_nbr ?? 0) + 1,
                                prc_id              = "DTR-SYNC",
                                prc_dttm_begin      = DateTime.Now,
                                prc_dttm_end        = DateTime.Now,
                                prc_runby_user_id   = "SYSADM-BATMAN",
                                prc_parameters      = "",
                                prc_status          = "S"
                            };
                            db_bth.prcmonitor_tbl.Add(processTable);
                            await db_bth.SaveChangesAsync();

                            // Prepare lists for batch processing
                            List<dtr_bio_extract2> toRemove = new List<dtr_bio_extract2>();
                            List<dtr_bio_extract2> toInsert = new List<dtr_bio_extract2>();
                            int x = 0;
                            foreach (var item in lstMachineInfo_filltered)
                            {
                                x++;
                                dtr_bio_extract2 extract = new dtr_bio_extract2
                                {
                                    empl_id = item.EMPLID.ToString().Length <= 4
                                        ? item.EMPLID.ToString("0000")
                                        : item.EMPLID.ToString(),
                                    bio_date        = item.DateOnlyRecord,
                                    bio_time        = item.Time,
                                    bio_terminal    = item.MachineNum.ToString(),
                                    bio_etype       = item.bType,
                                    bio_filler1     = item.bF1,
                                    bio_filler2     = item.bF2,
                                    process_nbr     = processTable.prc_nbr,
                                    uploaded_by     = "SYSADM-BATMAN",
                                    uploaded_dttm = DateTime.Now
                                };

                                // Find existing records for deletion
                                var existingRecord = await db_dtr.dtr_bio_extract2
                                    .Where(a => a.empl_id == extract.empl_id && a.bio_date == extract.bio_date && a.bio_time == extract.bio_time)
                                    .FirstOrDefaultAsync();
                                if (existingRecord != null)
                                {
                                    toRemove.Add(existingRecord);
                                }

                                //db_dtr.dtr_bio_extract2.Add(extract);
                                //db_dtr.SaveChanges();
                                if (x > 1)
                                {
                                    if (extract.empl_id == toInsert[toInsert.Count - 1].empl_id
                                                                       && extract.bio_date == toInsert[toInsert.Count - 1].bio_date
                                                                       && extract.bio_time == toInsert[toInsert.Count - 1].bio_time)

                                    {

                                    }
                                    else
                                    {
                                        toInsert.Add(extract);
                                    }
                                }
                                else {
                                    toInsert.Add(extract);
                                }
                               
                            }

                            // Perform batch delete and insert
                            if (toRemove.Any())
                            {
                                db_dtr.dtr_bio_extract2.RemoveRange(toRemove);
                                await db_dtr.SaveChangesAsync();
                            }

                            if (toInsert.Any())
                            {
                                db_dtr.dtr_bio_extract2.AddRange(toInsert);
                                await db_dtr.SaveChangesAsync();
                            }

                            // Call the stored procedure
                            db_dtr.sp_process_biodata_2dtr_stg2_wrapper( Int32.Parse(processTable.prc_nbr.ToString()), "SYSTEMADMIN");
                            //db_dtr.sp_process_biodata_2dtr_stg_shift2(processTable.prc_nbr, "SYSTEMADMIN");
                            //db_dtr.sp_process_dtr_entries_shift(processTable.prc_nbr, "SYSTEMADMIN");
                            MessageBox.Show("Successfully Synced to HRIS.", "Notice");
                        }
                    }
                    else
                    {
                        MessageBox.Show("No changes were saved.", "Notice");
                    }
                }
                else
                {
                    DialogResult result = MessageBox.Show(
                        "Are you sure to Sync all data without Date Filter?",
                        "Sync Confirmation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        MessageBox.Show("Successfully Synced to HRIS.", "Notice");
                    }
                    else
                    {
                        MessageBox.Show("No changes were saved.", "Notice");
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Check_auto_sync_CheckedChanged(object sender, EventArgs e)
        {
            using (InputPromptForm prompt = new InputPromptForm("Enter your Password:"))
            {
                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    string userInput = prompt.UserInput;
                    if (userInput == "Password1.")
                    {
                        if (check_auto_sync.Checked)
                        {
                            if (cancellationTokenSource == null)
                            {
                                cancellationTokenSource = new CancellationTokenSource();
                                check_auto_sync.Text = "Auto Extract/HRIS Sync (Active)";
                                check_auto_sync.ForeColor = Color.Green;
                                schedGroup.Text = "Auto Sync Option (Active)";
                                schedGroup.ForeColor = Color.Green;
                               
                                sched1.Enabled = false;
                                sched2.Enabled = false;
                                sched3.Enabled = false;
                                sched4.Enabled = false;


                                try
                                {
                                    await RunWatcherLoopAsync(cancellationTokenSource.Token);
                                }
                                catch (OperationCanceledException)
                                {
                                    MessageBox.Show("Watcher loop stopped.");
                                }
                                finally
                                {
                                    cancellationTokenSource.Dispose();
                                    cancellationTokenSource = null;
                                    check_auto_sync.Text = "Auto Extract/HRIS Sync";
                                    check_auto_sync.ForeColor = SystemColors.ControlText;
                                }
                            }
                        }
                        else
                        {
                            cancellationTokenSource.Dispose();
                            cancellationTokenSource = null;
                            check_auto_sync.Text = "Auto Extract/HRIS Sync";
                            check_auto_sync.ForeColor = SystemColors.ControlText;

                            schedGroup.Text = "Auto Sync Option";
                            schedGroup.ForeColor = SystemColors.ControlText;
                            sched1.Enabled = true;
                            sched2.Enabled = true;
                            sched3.Enabled = true;
                            sched4.Enabled = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Password was entered!");
                        check_auto_sync.Checked = false;
                        schedGroup.Text = "Auto Sync Option";
                        schedGroup.ForeColor = SystemColors.ControlText;
                        sched1.Enabled = true;
                        sched2.Enabled = true;
                        sched3.Enabled = true;
                        sched4.Enabled = true;
                    }
                }
                else
                {
                    check_auto_sync.Checked = false;
                    schedGroup.Text = "Auto Sync Option";
                    schedGroup.ForeColor = SystemColors.ControlText;
                    sched1.Enabled = true;
                    sched2.Enabled = true;
                    sched3.Enabled = true;
                    sched4.Enabled = true;
                }
            }
        }

        private async Task RunWatcherLoopAsync(CancellationToken cancellationToken)
        {
            await Task.Run(async () =>
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    DateTime currentTime = DateTime.Now;

                    // Perform the task if the time condition is met
                    if (
                        (currentTime.Hour == sched1.Value.Hour && currentTime.Minute == sched1.Value.Minute)     //1st run
                        || (currentTime.Hour == sched2.Value.Hour && currentTime.Minute == sched2.Value.Minute) //2nd run
                        || (currentTime.Hour == sched3.Value.Hour && currentTime.Minute == sched3.Value.Minute) //3rd run
                        || (currentTime.Hour == sched4.Value.Hour && currentTime.Minute == sched4.Value.Minute) //4th run
                    )
                    {
                        bool isDeviceConnected2 = false;

                        foreach (var machine in machines)
                        {
                            string ipAddress = machine.IP;
                            int portNumber = (int)machine.Port;
                            int machineNumber = machine.Number;
                            using (var db_bth = new HRIS_BTHEntities()) // Replace with actual DbContext
                            using (var db_dtr = new HRIS_DTREntities()) // Replace with actual DbContext
                            {
                                bio_manager_transaction_log transExtract_log = new bio_manager_transaction_log();
                                bio_manager_transaction_log transSync_log = new bio_manager_transaction_log();
                                transExtract_log.bio_location       = machine.Machine;
                                transExtract_log.bio_port           = machine.Port.ToString();
                                transExtract_log.exec_start         = DateTime.Now;
                                transExtract_log.ip_address         = machine.IP;
                                transExtract_log.machine_number     = machine.Number.ToString();
                                transExtract_log.trans_type         = "Extract";
                                transExtract_log.transaction_desr   = "Extracting entries From "+ machine.Machine;

                                objZkeeper2 = new ZkemClient(RaiseDeviceEvent2);
                                if (isDeviceConnected2)
                                {
                                    objZkeeper2.Disconnect();
                                }
                                isDeviceConnected2 = objZkeeper2.Connect_Net(ipAddress, portNumber);
                                if (!isDeviceConnected2)
                                {
                                    transExtract_log.transaction_status = "Failed";
                                    transExtract_log.exec_end           = DateTime.Now;
                                    db_bth.bio_manager_transaction_log.Add(transExtract_log);
                                    await db_bth.SaveChangesAsync();
                                }
                                else if (isDeviceConnected2)
                                {
                                    transExtract_log.transaction_status = "Success";
                                    transExtract_log.exec_end           = DateTime.Now;
                                    db_bth.bio_manager_transaction_log.Add(transExtract_log);
                                    await db_bth.SaveChangesAsync();

                                    transSync_log.bio_location      = machine.Machine;
                                    transSync_log.bio_port          = machine.Port.ToString();
                                    transSync_log.exec_start        = DateTime.Now;
                                    transSync_log.ip_address        = machine.IP;
                                    transSync_log.machine_number    = machine.Number.ToString();
                                   

                                    lstMachineInfo = manipulator2.GetLogData(objZkeeper2, machineNumber);
                                    lstMachineInfo = lstMachineInfo.Where(a =>
                                    {
                                        // Parse the date from the record
                                        DateTime recordDate = DateTime.Parse(a.DateOnlyRecord).Date;

                                        // Get today's date
                                        DateTime today = DateTime.Now.Date;

                                        // Calculate the 'from date'
                                        DateTime fromDate = today.Day == 1
                                            ? new DateTime(today.Year, today.Month, 1).AddDays(-1) // Last day of the previous month
                                            : today;

                                        // Perform the date filtering
                                        return recordDate >= fromDate && recordDate <= today;
                                    }).ToList();

                                    transSync_log.transaction_desr  = "Syncing "+ machine.Machine + " to HRIS the " + lstMachineInfo.Count.ToString()+" number of entries.";
                                    transSync_log.trans_type        = "Sync";
                                    var latestProcess = await db_bth.prcmonitor_tbl
                                            .OrderByDescending(a => a.prc_nbr)
                                            .FirstOrDefaultAsync();

                                        prcmonitor_tbl processTable = new prcmonitor_tbl
                                        {
                                            prc_nbr = (latestProcess?.prc_nbr ?? 0) + 1,
                                            prc_id = "DTR-SYNC",
                                            prc_dttm_begin = DateTime.Now,
                                            prc_dttm_end = DateTime.Now,
                                            prc_runby_user_id = "SYSADM-BATMAN",
                                            prc_parameters = "",
                                            prc_status = "S"
                                        };

                                        db_bth.prcmonitor_tbl.Add(processTable);
                                        await db_bth.SaveChangesAsync();

                                        // Prepare lists for batch processing
                                        List<dtr_bio_extract2> toRemove = new List<dtr_bio_extract2>();
                                        List<dtr_bio_extract2> toInsert = new List<dtr_bio_extract2>();

                                        foreach (var item in lstMachineInfo)
                                        {
                                            dtr_bio_extract2 extract = new dtr_bio_extract2
                                            {
                                                empl_id = item.EMPLID.ToString().Length <= 4
                                                    ? item.EMPLID.ToString("0000")
                                                    : item.EMPLID.ToString(),
                                                bio_date = item.DateOnlyRecord,
                                                bio_time = item.Time,
                                                bio_terminal = tbxMachineNumber.Text,
                                                bio_etype = item.bType,
                                                bio_filler1 = item.bF1,
                                                bio_filler2 = item.bF2,
                                                process_nbr = processTable.prc_nbr,
                                                uploaded_by = "SYSADM-BATMAN",
                                                uploaded_dttm = DateTime.Now
                                            };

                                            // Find existing records for deletion
                                            var existingRecord = await db_dtr.dtr_bio_extract2
                                                .Where(a => a.empl_id == extract.empl_id && a.bio_date == extract.bio_date && a.bio_time == extract.bio_time)
                                                .FirstOrDefaultAsync();

                                            if (existingRecord != null)
                                            {
                                                toRemove.Add(existingRecord);
                                            }

                                            toInsert.Add(extract);
                                        }

                                        // Perform batch delete and insert
                                        if (toRemove.Any())
                                        {
                                            db_dtr.dtr_bio_extract2.RemoveRange(toRemove);
                                            await db_dtr.SaveChangesAsync();
                                        }

                                        if (toInsert.Any())
                                        {
                                            db_dtr.dtr_bio_extract2.AddRange(toInsert);
                                            await db_dtr.SaveChangesAsync();
                                        }

                                        // Call the stored procedure
                                        if (machine.ExtractType == 1 && toInsert.Any())
                                        {
                                            db_dtr.sp_process_biodata_2dtr_stg2(processTable.prc_nbr, "SYSTEMADMIN");
                                            db_dtr.sp_process_biodata_2dtr_stg_shift2(processTable.prc_nbr, "SYSTEMADMIN");
                                        }
                                        else if (machine.ExtractType == 2 && toInsert.Any())
                                        {
                                            db_dtr.sp_process_biodata_2dtr_stg_in2(processTable.prc_nbr, "SYSTEMADMIN");
                                        }
                                        else if (machine.ExtractType == 3 && toInsert.Any())
                                        {
                                            db_dtr.sp_process_biodata_2dtr_stg_out2(processTable.prc_nbr, "SYSTEMADMIN");
                                        }

                                        transSync_log.transaction_status = toInsert.Any() ? "Success":"Skipped";
                                        transSync_log.exec_end           = DateTime.Now;
                                        db_bth.bio_manager_transaction_log.Add(transSync_log);
                                        await db_bth.SaveChangesAsync();
                                }
                            }
                            
                        }

                        // Asynchronously wait for 1 minute (non-blocking delay)
                        await Task.Delay(60000, cancellationToken); // Adjust the interval as needed
                    }
                }
            }, cancellationToken);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SyncLogReport fm = new SyncLogReport();
            fm.ShowDialog();
        }
    }
}
