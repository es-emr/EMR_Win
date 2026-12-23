using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Windows.Forms.DataVisualization.Charting;
using System.Text.RegularExpressions;

namespace EMR_Win.UI.PD
{
    public partial class Treatment_Chart : Form
    {
        int _patientId;
        DataTable dtEntry;
        BindingSource bsEntry;

        private Chart chartDiabetes;
        private Title emptyNoticeTitle;

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelHeader.Angle = 90f;

                // gPanelBody
                gPanelBody.Color1 = Color.Azure;
                gPanelBody.Color2 = Color.CadetBlue;
                gPanelBody.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Treatment_Chart()
        {
            InitializeComponent();
            Default_Load();
            Init_Chart();
        }

        public Treatment_Chart(int patientId)
        {
            InitializeComponent();
            Default_Load();
            Init_Chart();
            _patientId = patientId;
            Load_Entry(_patientId);
        }

        private void Init_Chart()
        {
            chartDiabetes = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            ChartArea area = new ChartArea("MainArea")
            {
                BackColor = Color.WhiteSmoke
            };
            area.AxisX.Title = "Date / DC Date";
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.Title = "Order Count";
            area.AxisY.Interval = 1;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            chartDiabetes.ChartAreas.Add(area);

            Legend legend = new Legend("MainLegend")
            {
                Docking = Docking.Top,
                Alignment = StringAlignment.Center,
                Font = new Font("Pyidaungsu", 10F, FontStyle.Bold)
            };
            chartDiabetes.Legends.Add(legend);

            Title title = new Title("Treatment Chart", Docking.Top, new Font("Pyidaungsu", 13F, FontStyle.Bold), Color.DarkSlateGray);
            chartDiabetes.Titles.Add(title);

            tabPage2.Controls.Clear();
            tabPage2.Controls.Add(chartDiabetes);

            emptyNoticeTitle = new Title(
                "No treatment orders found. Enter Regular Order or Stat Order on Page 1.",
                Docking.Top,
                new Font("Pyidaungsu", 10F, FontStyle.Italic),
                Color.Gray)
            {
                Visible = false
            };
            chartDiabetes.Titles.Add(emptyNoticeTitle);

            // Auto-refresh chart when switching to Page 2
            tabCtrlBody.SelectedIndexChanged -= TabCtrlBody_SelectedIndexChanged;
            tabCtrlBody.SelectedIndexChanged += TabCtrlBody_SelectedIndexChanged;
        }

        private void TabCtrlBody_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabCtrlBody.SelectedTab == tabPage2)
            {
                this.Validate();
                dgvEntry.EndEdit();
                if (bsEntry != null) bsEntry.EndEdit();
                Load_Chart();
            }
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Treatment_Chart_ByPatient_EditInsert", dtpFrom.Value.ToString("dd-MMM-yyyy"), dtpTo.Value.ToString("dd-MMM-yyyy"), _patientId, UtilitySystem.Sys_UserID);
            txtPatientID.Text = _patientId.ToString();
            txtUserID.Text = UtilitySystem.Sys_UserID.ToString();
            chkUpdated.Checked = false;
        }

        private void Treatment_Chart_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            Reload_Data();
        }

        private void Default_Load()
        {
            dtpFrom.Value = Convert.ToDateTime("1-Jan-" + DateTime.Today.Year.ToString());
            dtpTo.Value = Convert.ToDateTime("31-Dec-" + DateTime.Today.Year.ToString());

            Reload_List();

            dgvEntry.AutoGenerateColumns = false;
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Treatment_Chart_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;
            dgvEntry.DataSource = bsEntry;
        }

        private void Reload_List()
        {
            UtilitySql.FillDgvCombo(colDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Treatment_Chart_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry.DataSource = dtEntry;
            dgvEntry.DataSource = bsEntry;

            Load_Chart();
        }

        private DateTime? GetPointDateTime(DataRow row)
        {
            bool hasDate = row["DocDate"] != DBNull.Value;
            bool hasTime = row["DocTime"] != DBNull.Value;

            if (hasDate && hasTime)
            {
                return Convert.ToDateTime(row["DocDate"]).Date
                    .Add(Convert.ToDateTime(row["DocTime"]).TimeOfDay);
            }
            if (hasDate)
            {
                return Convert.ToDateTime(row["DocDate"]);
            }
            if (hasTime)
            {
                return Convert.ToDateTime(row["DocTime"]);
            }
            return null;
        }

        private DateTime? TryParseTreatmentDate(object value)
        {
            if (value == null || value == DBNull.Value) return null;
            if (value is DateTime dt) return dt.Date;

            string text = value.ToString().Trim();
            if (string.IsNullOrEmpty(text)) return null;

            if (DateTime.TryParse(text, out DateTime parsed))
                return parsed.Date;

            return null;
        }

        private void Load_Chart()
        {
            if (chartDiabetes == null || dtEntry == null) return;

            ChartArea area = chartDiabetes.ChartAreas["MainArea"];
            chartDiabetes.Series.Clear();

            area.AxisX.Minimum = double.NaN;
            area.AxisX.Maximum = double.NaN;
            area.AxisX.LabelStyle.Format = "";
            area.AxisX.IntervalType = DateTimeIntervalType.Auto;

            var activeRows = dtEntry.AsEnumerable()
                .Where(r => r.RowState != DataRowState.Deleted)
                .Select(r =>
                {
                    string regularOrder = r["RegularOrder"] == DBNull.Value ? "" : r["RegularOrder"].ToString().Trim();
                    string statOrder = r["StatOrder"] == DBNull.Value ? "" : r["StatOrder"].ToString().Trim();
                    DateTime? orderDate = TryParseTreatmentDate(r["Date"])
                                          ?? TryParseTreatmentDate(r["DCDate"])
                                          ?? TryParseTreatmentDate(r["DocDate"]);
                    DateTime? dcDate = TryParseTreatmentDate(r["DCDate"]);

                    return new
                    {
                        Row = r,
                        OrderDate = orderDate,
                        DCDate = dcDate,
                        RegularOrder = regularOrder,
                        StatOrder = statOrder
                    };
                })
                .Where(x => x.OrderDate.HasValue && (!string.IsNullOrEmpty(x.RegularOrder) || !string.IsNullOrEmpty(x.StatOrder)))
                .OrderBy(x => x.OrderDate.Value)
                .ToList();

            Series sRegular = new Series("Regular Order")
            {
                ChartType = SeriesChartType.Column,
                IsXValueIndexed = true,
                Color = Color.SteelBlue,
                IsValueShownAsLabel = true,
                Font = new Font("Pyidaungsu", 9F, FontStyle.Bold)
            };

            Series sStat = new Series("Stat Order")
            {
                ChartType = SeriesChartType.Column,
                IsXValueIndexed = true,
                Color = Color.DarkOrange,
                IsValueShownAsLabel = true,
                Font = new Font("Pyidaungsu", 9F, FontStyle.Bold)
            };

            var grouped = activeRows.GroupBy(x => x.OrderDate.Value).OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                DateTime dtKey = group.Key;
                string xLabel = dtKey.ToString("dd-MMM");

                var regularItems = group
                    .Where(x => !string.IsNullOrEmpty(x.RegularOrder))
                    .ToList();

                var statItems = group
                    .Where(x => !string.IsNullOrEmpty(x.StatOrder))
                    .ToList();

                int regIdx = sRegular.Points.AddXY(xLabel, regularItems.Count);
                DataPoint regPt = sRegular.Points[regIdx];
                regPt.IsEmpty = (regularItems.Count == 0);
                if (regularItems.Count > 0)
                {
                    string details = string.Join("\n• ", regularItems.Select(x =>
                        x.DCDate.HasValue
                            ? $"{x.RegularOrder} (DC: {x.DCDate.Value:dd-MMM-yyyy})"
                            : x.RegularOrder));
                    regPt.ToolTip = $"Regular Order ({dtKey:dd-MMM-yyyy})\n• {details}";
                }

                int statIdx = sStat.Points.AddXY(xLabel, statItems.Count);
                DataPoint statPt = sStat.Points[statIdx];
                statPt.IsEmpty = (statItems.Count == 0);
                if (statItems.Count > 0)
                {
                    string details = string.Join("\n• ", statItems.Select(x =>
                        x.DCDate.HasValue
                            ? $"{x.StatOrder} (DC: {x.DCDate.Value:dd-MMM-yyyy})"
                            : x.StatOrder));
                    statPt.ToolTip = $"Stat Order ({dtKey:dd-MMM-yyyy})\n• {details}";
                }
            }

            if (activeRows.Count > 0)
            {
                chartDiabetes.Series.Add(sRegular);
                chartDiabetes.Series.Add(sStat);
                area.AxisX.Interval = sRegular.Points.Count <= 20 ? 1 : 0;
            }
            else
            {
                area.AxisX.Interval = 0;
            }

            if (emptyNoticeTitle != null)
            {
                emptyNoticeTitle.Visible = (activeRows.Count == 0);
            }

            area.RecalculateAxesScale();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vID = dgvEntry.CurrentRow.Cells["colDocID"].Value != DBNull.Value ? dgvEntry.CurrentRow.Cells["colDocID"].Value.ToString() : "0";
            if (vID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this current row?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From PD_Treatment_Chart_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + vID);

                    Reload_Data();
                }
            }
            else
            {
                MessageBox.Show("Pls select row first!");
                return;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnSave, new Point(0, btnSave.Height));
        }

        private void ctxMenuOptions_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string selectedText = e.ClickedItem.Text;

            switch (selectedText)
            {
                case "Save":
                    Save_Entry();
                    break;

                case "Save && Close":
                    Save_Entry();
                    this.Close();
                    break;

                case "Close":
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void Save_Entry()
        {
            try
            {
                txtCreateUser.Text = string.IsNullOrEmpty(txtCreateUser.Text) ? UtilitySystem.Sys_UserID.ToString() : txtCreateUser.Text;
                txtCreateDT.Text = string.IsNullOrEmpty(txtCreateDT.Text) ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") : txtCreateDT.Text;

                this.Validate();

                dgvEntry.EndEdit();
                bsEntry.EndEdit();
                if (dtEntry.Rows.Count > 0)
                {
                    this.txtDocID.Text = dtEntry.Rows[0]["DocID"].ToString();
                }
                UtilitySql.SaveData("SELECT * FROM PD_Treatment_Chart_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                UtilitySql.ExecSql("Update PD_Treatment_Chart_Tmp Set DeptID=" + UtilitySystem.Sys_DeptID + ", BranchID=" + UtilitySystem.Sys_BranchID + " Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.AppendProcedure("PD_Treatment_Chart_ByPatient_Confirm", this.txtPatientID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEntry_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvEntry_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;

            //PatientID
            if (dgvEntry[0, vRowIndex].Value == DBNull.Value)
                dgvEntry[0, vRowIndex].Value = Convert.ToInt32(txtPatientID.Text);

            //RegNo
            if (dgvEntry[1, vRowIndex].Value == DBNull.Value)
                dgvEntry[1, vRowIndex].Value = UtilitySystem.Sys_SelectedRegNo;

            //UserID
            if (dgvEntry[2, vRowIndex].Value == DBNull.Value)
                dgvEntry[2, vRowIndex].Value = UtilitySystem.Sys_UserID;

            //Updated
            if (dgvEntry[3, vRowIndex].Value == DBNull.Value)
                dgvEntry[3, vRowIndex].Value = 1;

            //DocID
            if (dgvEntry[4, vRowIndex].Value == DBNull.Value)
            {
                //New DocID
                int vNewID = 0;
                Object[] param = { "DocID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());
                dgvEntry[4, vRowIndex].Value = vNewID;
                txtDocID.Text = vNewID.ToString();
                dgvEntry[5, vRowIndex].Value = "D-" + txtDocID.Text;
            }

            //DocTypeID
            if (dgvEntry[6, vRowIndex].Value == DBNull.Value)
            {
                dgvEntry[6, vRowIndex].Value = 5;
            }

            //DocDate
            if (dgvEntry[7, vRowIndex].Value == DBNull.Value)
            {
                dgvEntry[7, vRowIndex].Value = DateTime.Today.ToString("dd-MMM-yyyy");
            }

            //DocTime
            if (dgvEntry[8, vRowIndex].Value == DBNull.Value)
            {
                dgvEntry[8, vRowIndex].Value = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");
            }

            //DCDate
            if (dgvEntry[10, vRowIndex].Value == DBNull.Value)
            {
                dgvEntry[10, vRowIndex].Value = DateTime.Today.ToString("dd-MMM-yyyy");
            }

            //Date
            if (dgvEntry[11, vRowIndex].Value == DBNull.Value)
            {
                dgvEntry[11, vRowIndex].Value = DateTime.Today.ToString("dd-MMM-yyyy");
            }
        }

        private void dgvEntry_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) { return; }
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }

            if (dgvEntry.Columns[e.ColumnIndex].Name == "colDocDate")
            {
                var dateCell = dgvEntry.Rows[e.RowIndex].Cells["colDocDate"].Value;
                var timeCell = dgvEntry.Rows[e.RowIndex].Cells["colDocTime"].Value;

                if (dateCell == null || dateCell == DBNull.Value) { return; }

                DateTime newDate;
                if (dateCell is DateTime dtDate)
                {
                    newDate = dtDate;
                }
                else if (!DateTime.TryParse(dateCell.ToString(), out newDate))
                {
                    return;
                }

                // Keep existing time if Doc Time already has a value; otherwise use current time
                TimeSpan timePart = DateTime.Now.TimeOfDay;
                if (timeCell is DateTime dtTime)
                {
                    timePart = dtTime.TimeOfDay;
                }
                else if (timeCell != null && timeCell != DBNull.Value &&
                         DateTime.TryParse(timeCell.ToString(), out DateTime existingTime))
                {
                    timePart = existingTime.TimeOfDay;
                }

                dgvEntry.Rows[e.RowIndex].Cells["colDocTime"].Value = newDate.Date.Add(timePart);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            UtilitySql.AppendProcedure("PD_Treatment_Chart_ByPatient_EditInsert", dtpFrom.Value.ToString("dd-MMM-yyyy"), dtpTo.Value.ToString("dd-MMM-yyyy"), _patientId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void tabCtrlBody_TabIndexChanged(object sender, EventArgs e)
        {
            Load_Chart();
        }
    }
}
