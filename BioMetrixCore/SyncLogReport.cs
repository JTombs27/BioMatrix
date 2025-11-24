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

namespace BioMetrixCore
{
    public partial class SyncLogReport : Form
    {
        public SyncLogReport()
        {
            InitializeComponent();
            LoadData();
        }

        private void BindToGridViewMachine(object list)
        {
            ClearGrid2();
            dataGridView1.DataSource = list;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void ClearGrid2()
        {
            if (dataGridView1.Controls.Count > 2)
            { dataGridView1.Controls.RemoveAt(2); }


            dataGridView1.DataSource = null;
            dataGridView1.Controls.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();
        }

        private void LoadData()
        {
            var dateFrom    = txt_date_from.Value;
            var dateTo      = txt_date_to.Value;
            using (HRIS_BTHEntities context = new HRIS_BTHEntities())
            {
                var reports = context.bio_manager_transaction_log
                    .Where(e => DbFunctions.TruncateTime(e.exec_start) >= DbFunctions.TruncateTime(dateFrom)
                             && DbFunctions.TruncateTime(e.exec_start) <= DbFunctions.TruncateTime(dateTo))  // Filter condition
                    .OrderBy(e => e.bio_location)   // Order the results
                    .Select(e => new
                    {
                        // Map database fields to BioMachine properties
                        NUMBER = e.machine_number,
                        MACHINE = e.bio_location,
                        STATUS = e.transaction_status,
                        TRANSTYPE = e.trans_type,
                        EXECDATE = DbFunctions.TruncateTime(e.exec_start),
                        EXECSCHED = e.exec_start,
                        IP = e.ip_address,
                        DESCRIPTION = e.transaction_desr,
                    })
                    .ToList();
                var formattedReports = reports
                            .Select(r => new
                            {
                                r.NUMBER,
                                r.MACHINE,
                                r.STATUS,
                                r.TRANSTYPE,
                                r.EXECDATE,
                                EXECSCHED = r.EXECSCHED.HasValue ? r.EXECSCHED.Value.ToString("hh:mm tt") : "",
                                r.IP,
                                r.DESCRIPTION,
                            })
                            .ToList();


                BindToGridViewMachine(formattedReports);
            }
                
        }


        private void txt_date_to_ValueChanged(object sender, EventArgs e)
        {
            var dateFrom = txt_date_from.Value;
            var dateTo = txt_date_to.Value;
            string filterVal = comboBox1.SelectedItem.ToString();
            using (HRIS_BTHEntities context = new HRIS_BTHEntities())
            {
                if (comboBox1.SelectedItem.ToString() == "All")
                {
                    var reports = context.bio_manager_transaction_log
                  .Where(B => DbFunctions.TruncateTime(B.exec_start) >= DbFunctions.TruncateTime(dateFrom)
                           && DbFunctions.TruncateTime(B.exec_start) <= DbFunctions.TruncateTime(dateTo))  // Filter condition
                  .OrderBy(B => B.bio_location)   // Order the results
                  .Select(B => new
                  {
                      // Map database fields to BioMachine properties
                      NUMBER = B.machine_number,
                      MACHINE = B.bio_location,
                      STATUS = B.transaction_status,
                      TRANSTYPE = B.trans_type,
                      EXECDATE = DbFunctions.TruncateTime(B.exec_start),
                      EXECSCHED = B.exec_start,
                      IP = B.ip_address,
                      DESCRIPTION = B.transaction_desr,
                  })
                  .ToList();
                    var formattedReports = reports
                             .Select(r => new
                             {
                                 r.NUMBER,
                                 r.MACHINE,
                                 r.STATUS,
                                 r.TRANSTYPE,
                                 r.EXECDATE,
                                 EXECSCHED = r.EXECSCHED.HasValue ? r.EXECSCHED.Value.ToString("hh:mm tt") : "",
                                 r.IP,
                                 r.DESCRIPTION,
                             })
                             .ToList();


                    BindToGridViewMachine(formattedReports);
                }
                else
                {
                    var reports = context.bio_manager_transaction_log
                  .Where(B => DbFunctions.TruncateTime(B.exec_start) >= DbFunctions.TruncateTime(dateFrom)
                           && DbFunctions.TruncateTime(B.exec_start) <= DbFunctions.TruncateTime(dateTo)
                           && B.trans_type == filterVal)  // Filter condition
                  .OrderBy(B => B.bio_location)   // Order the results
                  .Select(B => new
                  {
                      // Map database fields to BioMachine properties
                      NUMBER = B.machine_number,
                      MACHINE = B.bio_location,
                      STATUS = B.transaction_status,
                      TRANSTYPE = B.trans_type,
                      EXECDATE = DbFunctions.TruncateTime(B.exec_start),
                      EXECSCHED = B.exec_start,
                      IP = B.ip_address,
                      DESCRIPTION = B.transaction_desr,
                  })
                  .ToList();

                    var formattedReports = reports
                             .Select(r => new
                             {
                                 r.NUMBER,
                                 r.MACHINE,
                                 r.STATUS,
                                 r.TRANSTYPE,
                                 r.EXECDATE,
                                 EXECSCHED = r.EXECSCHED.HasValue ? r.EXECSCHED.Value.ToString("hh:mm tt") : "",
                                 r.IP,
                                 r.DESCRIPTION,
                             })
                             .ToList();


                    BindToGridViewMachine(formattedReports);
                }
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Check if the current column is the "STATUS" column
            if (dataGridView1.Columns[e.ColumnIndex].Name == "STATUS" && e.Value != null)
            {
                string status = e.Value.ToString();

                // Apply conditional formatting
                if (status == "Failed" || status == "Skipped")
                {
                    e.CellStyle.ForeColor = Color.Red; // Text color
                    e.CellStyle.BackColor = Color.LightPink; // Background color (optional)
                }
                else if (status == "Success")
                {
                    e.CellStyle.ForeColor = Color.Green; // Text color
                    e.CellStyle.BackColor = Color.LightGreen; // Background color (optional)
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var dateFrom = txt_date_from.Value;
            var dateTo = txt_date_to.Value;
            string filterVal = comboBox1.SelectedItem.ToString();
            using (HRIS_BTHEntities context = new HRIS_BTHEntities())
            {
                if (comboBox1.SelectedItem.ToString() == "All")
                {
                    var reports = context.bio_manager_transaction_log
                  .Where(B => DbFunctions.TruncateTime(B.exec_start) >= DbFunctions.TruncateTime(dateFrom)
                           && DbFunctions.TruncateTime(B.exec_start) <= DbFunctions.TruncateTime(dateTo))  // Filter condition
                  .OrderBy(B => B.bio_location)   // Order the results
                  .Select(B => new
                  {
                      // Map database fields to BioMachine properties
                      NUMBER = B.machine_number,
                      MACHINE = B.bio_location,
                      STATUS = B.transaction_status,
                      TRANSTYPE = B.trans_type,
                      EXECDATE = DbFunctions.TruncateTime(B.exec_start),
                      EXECSCHED = B.exec_start,
                      IP = B.ip_address,
                      DESCRIPTION = B.transaction_desr,
                  })
                  .ToList();

                    var formattedReports = reports
                             .Select(r => new
                             {
                                 r.NUMBER,
                                 r.MACHINE,
                                 r.STATUS,
                                 r.TRANSTYPE,
                                 r.EXECDATE,
                                 EXECSCHED = r.EXECSCHED.HasValue ? r.EXECSCHED.Value.ToString("hh:mm tt") : "",
                                 r.IP,
                                 r.DESCRIPTION,
                             })
                             .ToList();


                    BindToGridViewMachine(formattedReports);
                }
                else
                {
                    var reports = context.bio_manager_transaction_log
                  .Where(B => DbFunctions.TruncateTime(B.exec_start) >= DbFunctions.TruncateTime(dateFrom)
                           && DbFunctions.TruncateTime(B.exec_start) <= DbFunctions.TruncateTime(dateTo)
                           && B.trans_type == filterVal)  // Filter condition
                  .OrderBy(B => B.bio_location)   // Order the results
                  .Select(B => new
                  {
                      // Map database fields to BioMachine properties
                      NUMBER = B.machine_number,
                      MACHINE = B.bio_location,
                      STATUS = B.transaction_status,
                      TRANSTYPE = B.trans_type,
                      EXECDATE = DbFunctions.TruncateTime(B.exec_start),
                      EXECSCHED = B.exec_start,
                      IP = B.ip_address,
                      DESCRIPTION = B.transaction_desr,
                  })
                  .ToList();
                   var formattedReports = reports
                                                .Select(r => new
                                                {
                                                    r.NUMBER,
                                                    r.MACHINE,
                                                    r.STATUS,
                                                    r.TRANSTYPE,
                                                    r.EXECDATE,
                                                    EXECSCHED = r.EXECSCHED.HasValue ? r.EXECSCHED.Value.ToString("hh:mm tt") : "",
                                                    r.IP,
                                                    r.DESCRIPTION,
                                                })
                                                .ToList();


                    BindToGridViewMachine(formattedReports);
                }
            }
                
          
        }
    }
}
