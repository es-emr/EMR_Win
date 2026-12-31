using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WIA;
using System.IO;
using System.Drawing.Imaging;
using System.Windows.Forms.DataVisualization.Charting;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace EMR_Win.UI.PD
{
    public partial class Treatment_Chart : Form
    {
        Medical_Record_Document _parent;
        private bool _imagesLoaded = false;
        private bool _syncing = false;
        private bool _isSyncing = false;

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

        public Treatment_Chart(Medical_Record_Document parent, int patientId)
        {
            InitializeComponent();
            Default_Load();
            Init_Chart();
            _parent = parent;
            _patientId = patientId;
        }

        public Treatment_Chart(int patientId)
        {
            InitializeComponent();
            Default_Load();
            Init_Chart();
            _patientId = patientId;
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

        public void Load_Entry(int patientId)
        {
            UtilitySql.AppendProcedure("PD_Treatment_Chart_ByPatient_EditInsert", dtpFrom.Value.ToString("dd-MMM-yyyy"), dtpTo.Value.ToString("dd-MMM-yyyy"), patientId, UtilitySystem.Sys_UserID);
            txtPatientID.Text = patientId.ToString();
            txtUserID.Text = UtilitySystem.Sys_UserID.ToString();
            chkUpdated.Checked = false;
        }

        private void lblTitle_DoubleClick(object sender, EventArgs e)
        {
            if (lblTitle.Tag == "1")
            {
                _parent.Left_Show_Hide(false);
                lblTitle.Tag = "2";
            }
            else
            {
                _parent.Left_Show_Hide(true);
                lblTitle.Tag = "1";
            }
        }

        private void lblTitle_MouseHover(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Underline);
        }

        private void lblTitle_MouseLeave(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Bold);
        }

        private void Treatment_Chart_Load(object sender, EventArgs e)
        {
            //imageSliderPhoto.ImageChanged += imageSliderPhoto_ImageChanged;
            Customize_Theme();
            Default_Load();
            
            if (_patientId > 0)
            {
                Load_Entry(_patientId);
            }
        }

        private void Default_Load()
        {
            lblTitle.Tag = "1";
            txtDocTypeID.Text = "5";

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
                UtilitySql.SaveData("SELECT * FROM PD_Treatment_Chart_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                string patientId = this.txtPatientID.Text;
                if (string.IsNullOrEmpty(patientId) && bsEntry.Current is DataRowView row)
                {
                    patientId = row["PatientID"].ToString();
                }

                UtilitySql.ExecSql("Update PD_Treatment_Chart_Tmp Set DeptID=" + UtilitySystem.Sys_DeptID + ", BranchID=" + UtilitySystem.Sys_BranchID + " Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.AppendProcedure("PD_Treatment_Chart_ByPatient_Confirm", patientId, UtilitySystem.Sys_UserID);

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

                string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
                DocShort = DocShort == "" ? "D" : DocShort;
                string vDocNo = DocShort + "-" + vNewID;
                txtDocNo.Text = vDocNo;
                dgvEntry[5, vRowIndex].Value = vDocNo;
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

        private void imageSliderPhoto_ImageChanged(object sender, ImageChangedEventArgs e)
        {
            if (_syncing)
                return;

            _syncing = true;
            try
            {
                lblPage.Tag = (e.PageIndex + 1).ToString();
                lblPage.Text = "# " + (e.PageIndex + 1).ToString();

                this.cboDocType.SelectedValue = e.DocTypeID;

                if (e.PageIndex >= 0 && e.PageIndex < lstPhoto.Items.Count)
                {
                    if (lstPhoto.SelectedIndices.Count == 0 || lstPhoto.SelectedIndices[0] != e.PageIndex)
                    {
                        lstPhoto.SelectedItems.Clear();
                        lstPhoto.Items[e.PageIndex].Selected = true;
                        lstPhoto.Items[e.PageIndex].Focused = true;
                        lstPhoto.EnsureVisible(e.PageIndex);
                    }

                    this.txtDescription.Text = lstPhoto.Items[e.PageIndex].Text;
                }
                else
                {
                    this.txtDescription.Text = e.Caption;
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private void btnSaveImage_Click(object sender, EventArgs e)
        {
            try
            {
                int fileSr = 0;
                if ((this.lblPage.Text != "") && (this.lblPage.Text != "Page Index"))
                {
                    fileSr = Convert.ToInt32(this.lblPage.Tag);
                }

                string fileName = this.txtDescription.Text;

                Image image = (Image)imageSliderPhoto.CurrentImage;

                byte[] bmpBytes;
                if (image == null)
                {
                    return;
                }
                else
                {
                    bmpBytes = UtilitySystem.ImageToByteArray(image);
                }

                int newId = SaveImageToDatabase(fileSr, fileName, bmpBytes, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to upload {this.txtDescription.Text}. Error: {ex.Message}");
            }

            MessageBox.Show("Temporary Saving Image Complete.", UtilitySystem.Msg_Title);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            int fileSr = 0;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select Photos to Upload";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (lstPhoto.LargeImageList == null)
                    {
                        ImageList myImageList = new ImageList();
                        myImageList.ImageSize = new Size(64, 64);
                        myImageList.ColorDepth = ColorDepth.Depth32Bit;
                        lstPhoto.LargeImageList = myImageList;
                        lstPhoto.View = View.LargeIcon;
                    }

                    int successCount = 0;

                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        fileSr++;

                        try
                        {
                            string fileName = Path.GetFileName(filePath);
                            byte[] imageBytes = File.ReadAllBytes(filePath);

                            // ဒီနေရာမှာ ပုံအကြီးတွေကိုပါ ချုံ့ပြီး (SaveImageToDatabase ထဲတွင်) သိမ်းမည်
                            int newId = SaveImageToDatabase(fileSr, fileName, imageBytes, true);

                            // Database သို့ save ပြီးသောပုံကို ပြန်ယူ၍ List တွင်ပြမည်
                            using (MemoryStream ms = new MemoryStream(GetImageBytesFromDB(newId)))
                            {
                                Image uploadedImage = Image.FromStream(ms);
                                lstPhoto.LargeImageList.Images.Add(newId.ToString(), uploadedImage);

                                ListViewItem newItem = new ListViewItem(fileName);
                                newItem.ImageKey = newId.ToString();
                                newItem.Tag = newId;

                                lstPhoto.Items.Add(newItem);
                            }

                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Failed to upload {Path.GetFileName(filePath)}. Error: {ex.Message}");
                        }
                    }

                    LoadImagesFromDatabase_ImageSlider();

                    if (successCount > 0)
                    {
                        MessageBox.Show($"{successCount} photo(s) saved and added successfully!");
                    }
                }
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ScanAndUpload();
        }

        private void btnScanCZUR_Click(object sender, EventArgs e)
        {
            ScanAndUpload_CZUR();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            Image image = (Image)imageSliderPhoto.CurrentImage;

            if (image == null)
            {
                MessageBox.Show("No image available to export.");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Export Image File";

                // JPEG ကို ပထမဆုံးထားမည် (Default)
                saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";
                saveFileDialog.DefaultExt = "jpg";
                saveFileDialog.FilterIndex = 1;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap bitmapCopy = new Bitmap(image))
                    {
                        if (saveFileDialog.FilterIndex == 1) // JPEG format
                        {
                            var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                            var encParams = new EncoderParameters(1);

                            // Export ထုတ်ချိန်တွင်လည်း ဖိုင်ဆိုဒ်မကြီးစေရန် Quality ကို ထိန်းထားမည်
                            encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 80L);
                            bitmapCopy.Save(saveFileDialog.FileName, jpgEncoder, encParams);
                        }
                        else if (saveFileDialog.FilterIndex == 2) // PNG
                        {
                            bitmapCopy.Save(saveFileDialog.FileName, ImageFormat.Png);
                        }
                        else // BMP
                        {
                            bitmapCopy.Save(saveFileDialog.FileName, ImageFormat.Bmp);
                        }
                    }

                    MessageBox.Show("Image exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDeleteImg_Click(object sender, EventArgs e)
        {
            int targetPhotoSr = -1;
            if (lstPhoto.SelectedIndices.Count > 0)
            {
                targetPhotoSr = lstPhoto.SelectedIndices[0] + 1;
            }
            else
            {
                targetPhotoSr = imageSliderPhoto.CurrentIndex + 1;
            }

            if (targetPhotoSr <= 0)
            {
                MessageBox.Show("ဖျက်ရန် ပုံကို ရွေးချယ်ထားခြင်း မရှိပါ။", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("ပုံကို အမှန်တကယ် ဖျက်မှာ သေချာပါသလား?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                string query = $"Delete From PD_Photo_MedicalDischargeRecord_Tmp Where DocID={txtDocID.Text} And UserID={UtilitySystem.Sys_UserID} And PhotoSr={targetPhotoSr}";

                UtilitySql.ExecSql(query);

                DataTable dtRemaining = UtilitySql.GetDataTable($"Select PhotoID From PD_Photo_MedicalDischargeRecord_Tmp Where DocID={txtDocID.Text} And UserID={UtilitySystem.Sys_UserID} Order By PhotoID", 0);
                int newSr = 1;
                foreach (DataRow row in dtRemaining.Rows)
                {
                    UtilitySql.ExecSql($"Update PD_Photo_MedicalDischargeRecord_Tmp Set PhotoSr={newSr} Where PhotoID={row["PhotoID"]}");
                    newSr++;
                }

                MessageBox.Show("Delete Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnReload_Click(null, null);
            }
        }

        // Database မှ ပုံကို Byte ပြန်ဆွဲထုတ်ရန် Helper Method
        private byte[] GetImageBytesFromDB(int fileSr)
        {
            using (SqlConnection connection = new SqlConnection(UtilitySql.Sql_CnnStr))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT Photo FROM PD_Photo_MedicalDischargeRecord_Tmp WHERE DocID=@DocID AND PhotoSr=@PhotoSr AND UserID=@UserID", connection))
                {
                    command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                    command.Parameters.AddWithValue("@PhotoSr", fileSr);
                    command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                    return (byte[])command.ExecuteScalar();
                }
            }
        }

        // Browse မှ ပုံများကို Database တွင် မသိမ်းမီ နေရာမစားစေရန် Resize ဖြင့်ချုံ့ပေးမည့် Method
        private Bitmap ResizeImage(Bitmap image, int maxWidth)
        {
            if (image.Width <= maxWidth) return image;

            int newWidth = maxWidth;
            int newHeight = (int)(image.Height * ((float)newWidth / image.Width));

            Bitmap newImage = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }

        private int SaveImageToDatabase(int fileSr, string fileName, byte[] imageBytes, bool bNew)
        {
            byte[] jpgBytes;

            int iDocTypeID = this.cboDocType.SelectedValue != null ? Convert.ToInt32(this.cboDocType.SelectedValue.ToString()) : 106;
            string strDesp = this.txtDescription.Text != "" ? this.txtDescription.Text : fileName;

            using (var msIn = new MemoryStream(imageBytes))
            using (var bmp = new Bitmap(msIn))
            {
                // Browse ကနေရွေးလိုက်တဲ့ ပုံကြီးတွေကို Database မှာ နေရာမစားစေရန် အလိုအလျောက်ချုံ့မည် (Max Width 1600)
                using (Bitmap processedBmp = ResizeImage(bmp, 1600))
                using (var msOut = new MemoryStream())
                {
                    processedBmp.SetResolution(100, 100);
                    var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    var encParams = new EncoderParameters(1);
                    encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 70L); // Quality ကို 70 ဖြင့်သိမ်းမည်
                    processedBmp.Save(msOut, jpgEncoder, encParams);
                    jpgBytes = msOut.ToArray();
                }
            }

            string connectionString = UtilitySql.Sql_CnnStr;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                if (bNew)
                {
                    fileSr = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID)) + 1;

                    string queryInsert = "INSERT INTO PD_Photo_MedicalDischargeRecord_Tmp (DocID, DocTypeID, DocDate, DocNo, ConsultID, PatientID, " +
                                " PhotoSr, Description, Photo, MultiSelected, MainSelected, UserID, Updated) " +
                                " VALUES (@DocID, @DocTypeID, @DocDate, @DocNo, @ConsultID, @PatientID, " +
                                " @PhotoSr, @Description, @Photo, @MultiSelected, @MainSelected, @UserID, @Updated)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                        command.Parameters.AddWithValue("@DocTypeID", iDocTypeID);
                        command.Parameters.AddWithValue("@DocDate", DateTime.Today.ToString("dd-MMM-yyyy"));
                        command.Parameters.AddWithValue("@DocNo", this.txtDocNo.Text);
                        command.Parameters.AddWithValue("@ConsultID", UtilitySystem.Sys_ConsultID);
                        command.Parameters.AddWithValue("@PatientID", this.txtPatientID.Text);
                        command.Parameters.AddWithValue("@PhotoSr", fileSr);
                        command.Parameters.AddWithValue("@Description", strDesp);
                        command.Parameters.AddWithValue("@Photo", jpgBytes);
                        command.Parameters.AddWithValue("@MultiSelected", 0);
                        command.Parameters.AddWithValue("@MainSelected", 1);
                        command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                        command.Parameters.AddWithValue("@Updated", 1);

                        command.ExecuteNonQuery();
                    }
                }
                else
                {
                    string queryUpdate = "UPDATE PD_Photo_MedicalDischargeRecord_Tmp SET Description = @Description, DocTypeID = @DocTypeID, Updated = 1 " +
                                         "WHERE UserID = @UserID AND DocID = @DocID AND PhotoSr = @PhotoSr";

                    using (SqlCommand command = new SqlCommand(queryUpdate, connection))
                    {
                        command.Parameters.AddWithValue("@Description", strDesp);
                        command.Parameters.AddWithValue("@DocTypeID", iDocTypeID);
                        command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                        command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                        command.Parameters.AddWithValue("@PhotoSr", fileSr);

                        command.ExecuteNonQuery();
                    }
                }
            }
            return fileSr;
        }

        private void ScanAndUpload()
        {
            byte[] jpgBytes;

            try
            {
                //WIA.CommonDialog dialog = new WIA.CommonDialog();

                //// Use correct JPEG GUID format
                //const string wiaFormatJPEG = "{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}";

                //ImageFile image = dialog.ShowAcquireImage(
                //    WiaDeviceType.ScannerDeviceType,
                //    WiaImageIntent.ColorIntent,
                //    WiaImageBias.MinimizeSize,
                //    wiaFormatJPEG,
                //    false, true, false);

                DeviceManager manager = new DeviceManager();
                DeviceInfo scannerInfo = null;

                // Get first scanner
                foreach (DeviceInfo info in manager.DeviceInfos)
                {
                    if (info.Type == WiaDeviceType.ScannerDeviceType)
                    {
                        scannerInfo = info;
                        break;
                    }
                }

                if (scannerInfo == null)
                {
                    MessageBox.Show("No scanner found.");
                    return;
                }

                Device device = scannerInfo.Connect();
                Item item = device.Items[1];

                // WIA property IDs
                const int WIA_HORIZONTAL_DPI = 6147;
                const int WIA_VERTICAL_DPI = 6148;
                const int WIA_HORIZONTAL_EXTENT = 6151;
                const int WIA_VERTICAL_EXTENT = 6152;

                //// Set resolution to 100 DPI
                //item.Properties[WIA_HORIZONTAL_DPI].set_Value(100);
                //item.Properties[WIA_VERTICAL_DPI].set_Value(100);

                //// Optional: set scan area size (in pixels)
                //// Example: 8.27 x 11.69 in (A4) at 100 DPI
                //item.Properties[WIA_HORIZONTAL_EXTENT].set_Value(827);
                //item.Properties[WIA_VERTICAL_EXTENT].set_Value(1169);

                try
                {
                    bool hFound = false;
                    bool vFound = false;

                    foreach (Property prop in item.Properties)
                    {
                        if (prop.PropertyID == WIA_HORIZONTAL_DPI)
                        {
                            prop.set_Value(100);
                            hFound = true;
                        }

                        if (prop.PropertyID == WIA_VERTICAL_DPI)
                        {
                            prop.set_Value(100);
                            vFound = true;
                        }

                        if (prop.PropertyID == WIA_HORIZONTAL_EXTENT)
                        {
                            prop.set_Value(827);
                            vFound = true;
                        }

                        if (prop.PropertyID == WIA_VERTICAL_EXTENT)
                        {
                            prop.set_Value(1169);
                            vFound = true;
                        }
                    }

                    //MessageBox.Show($"H-DPI found: {hFound}, V-DPI found: {vFound}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                // Transfer as JPEG
                const string WIA_FORMAT_JPEG = "{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}";

                ImageFile image = (ImageFile)item.Transfer(WIA_FORMAT_JPEG);

                if (image == null)
                {
                    return;
                }
                else
                {
                    byte[] bmpBytes = (byte[])image.FileData.get_BinaryData();

                    using (var msIn = new MemoryStream(bmpBytes))
                    using (var bmp = new Bitmap(msIn))
                    using (var msOut = new MemoryStream())
                    {
                        // keep 100 DPI
                        bmp.SetResolution(100, 100);

                        // save as JPEG with quality 85
                        var jpgEncoder = ImageCodecInfo.GetImageEncoders()
                            .First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                        var encParams = new EncoderParameters(1);
                        encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L);

                        bmp.Save(msOut, jpgEncoder, encParams);

                        jpgBytes = msOut.ToArray();

                        // save jpgBytes to SQL Server VARBINARY(MAX)
                    }
                }

                string tempPath = Path.Combine(Path.GetTempPath(), "scan.jpg");

                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
                image.SaveFile(tempPath);

                byte[] bytes = File.ReadAllBytes(tempPath);

                string fileName = Guid.NewGuid() + ".jpg";

                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    Image uploadedImage = Image.FromStream(ms);

                    // Add image to ImageList using its unique DB ID as the key
                    lstPhoto.LargeImageList.Images.Add(1.ToString(), uploadedImage);

                    // 6. Create and append the new item to the ListView
                    ListViewItem newItem = new ListViewItem(fileName);
                    newItem.ImageKey = 1.ToString();
                    newItem.Tag = 1; // Stores DB ID for easy access later

                    lstPhoto.Items.Add(newItem);
                }

                this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                int docId = Convert.ToInt32(this.txtDocID.Text);
                string NewDocID = "0";

                if (docId == 0)
                {
                    Object[] paramTran = { "DocID", NewDocID };
                    UtilitySql.ReturnProcedure("GetLastID", paramTran);
                    NewDocID = paramTran[1].ToString();
                    UtilitySystem.Sys_DocID = Convert.ToInt32(NewDocID);
                    this.txtDocID.Text = NewDocID;
                    docId = Convert.ToInt32(NewDocID);
                }

                int docTypeId = this.cboDocType.SelectedValue != null ? Convert.ToInt32(this.cboDocType.SelectedValue.ToString()) : Convert.ToInt32(this.txtDocTypeID.Text);
                int consultId = UtilitySystem.Sys_ConsultID;
                int patientId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select PatientID From PD_Photo_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "),0)"));

                //dUtil.ExecSql("Delete From PD_Photo_Tmp Where UserID=" + userId + " And DocID=" + docId);
                //UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                int procedureId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Procedure_ID) From Category_Procedures Where Category_ID=" + docTypeId + "), 0)"));
                int labelId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Label_ID) From Procedures_Label Where Procedure_ID=" + procedureId + "), 0)"));

                int photoSr = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));

                string strDesp = this.txtDescription.Text != "" ? this.txtDescription.Text : fileName;

                photoSr++;

                using (SqlConnection con = new SqlConnection(UtilitySql.Sql_CnnStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO PD_Photo_MedicalDischargeRecord_Tmp
                    (DocID, DocTypeID, ConsultID, PatientID, PhotoSr, Procedure_ID, Label_ID, Description, Photo, MultiSelected, MainSelected, UserID, Updated)
                    VALUES
                    (@DocID, @DocTypeID, @ConsultID, @PatientID, @PhotoSr, @Procedure_ID, @Label_ID, @Desc, @Photo, 0, 1, @UserID, 1)", con);

                    cmd.Parameters.AddWithValue("@DocID", docId);
                    cmd.Parameters.AddWithValue("@DocTypeID", docTypeId);
                    cmd.Parameters.AddWithValue("@ConsultID", consultId);
                    cmd.Parameters.AddWithValue("@PatientID", patientId);
                    cmd.Parameters.AddWithValue("@PhotoSr", photoSr);
                    cmd.Parameters.AddWithValue("@Procedure_ID", procedureId);
                    cmd.Parameters.AddWithValue("@Label_ID", labelId);
                    cmd.Parameters.AddWithValue("@Desc", strDesp);
                    cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = jpgBytes;
                    cmd.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);

                    cmd.ExecuteNonQuery();

                }

                LoadImagesFromDatabase_ImageSlider();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scan failed: " + ex.Message);
            }
        }

        private void ScanAndUpload_CZUR()
        {
            using (Scanner_Preview previewForm = new Scanner_Preview())
            {
                if (previewForm.ShowDialog() == DialogResult.OK)
                {
                    byte[] jpgBytes = previewForm.CapturedJpgBytes;
                    string customDescription = previewForm.CapturedDescription;
                    int customDocTypeID = previewForm.CapturedDocTypeID;

                    try
                    {
                        this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                        int docId = Convert.ToInt32(this.txtDocID.Text);
                        string NewDocID = "0";

                        if (docId == 0)
                        {
                            Object[] paramTran = { "DocID", NewDocID };
                            UtilitySql.ReturnProcedure("GetLastID", paramTran);
                            NewDocID = paramTran[1].ToString();
                            UtilitySystem.Sys_DocID = Convert.ToInt32(NewDocID);
                            this.txtDocID.Text = NewDocID;
                            docId = Convert.ToInt32(NewDocID);
                        }

                        int consultId = UtilitySystem.Sys_ConsultID;
                        int patientId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select PatientID From PD_Photo_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "),0)"));

                        int procedureId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Procedure_ID) From Category_Procedures Where Category_ID=" + customDocTypeID + "), 0)"));
                        int labelId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Label_ID) From Procedures_Label Where Procedure_ID=" + procedureId + "), 0)"));

                        int photoSr = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));

                        photoSr++;

                        using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(UtilitySql.Sql_CnnStr))
                        {
                            con.Open();
                            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(@"
                            INSERT INTO PD_Photo_MedicalDischargeRecord_Tmp
                            (DocID, DocTypeID, ConsultID, PatientID, PhotoSr, Procedure_ID, Label_ID, Description, Photo, MultiSelected, MainSelected, UserID, Updated)
                            VALUES
                            (@DocID, @DocTypeID, @ConsultID, @PatientID, @PhotoSr, @Procedure_ID, @Label_ID, @Desc, @Photo, 0, 1, @UserID, 1)", con);

                            cmd.Parameters.AddWithValue("@DocID", docId);
                            cmd.Parameters.AddWithValue("@DocTypeID", customDocTypeID);
                            cmd.Parameters.AddWithValue("@ConsultID", consultId);
                            cmd.Parameters.AddWithValue("@PatientID", patientId);
                            cmd.Parameters.AddWithValue("@PhotoSr", photoSr);
                            cmd.Parameters.AddWithValue("@Procedure_ID", procedureId);
                            cmd.Parameters.AddWithValue("@Label_ID", labelId);
                            cmd.Parameters.AddWithValue("@Desc", customDescription);
                            cmd.Parameters.Add("@Photo", System.Data.SqlDbType.VarBinary).Value = jpgBytes;
                            cmd.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);

                            cmd.ExecuteNonQuery();
                        }

                        LoadImagesFromDatabase();
                        LoadImagesFromDatabase_ImageSlider();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Save Error: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void LoadImagesFromDatabase()
        {
            lstPhoto.Items.Clear();
            lstPhoto.BeginUpdate();

            ImageList myImageList = new ImageList();
            myImageList.ImageSize = new Size(64, 64);
            myImageList.ColorDepth = ColorDepth.Depth32Bit;
            lstPhoto.LargeImageList = myImageList;

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, DocTypeID, Description, Photo FROM PD_Photo_MedicalDischargeRecord_Tmp WHERE DocID=" + txtDocID.Text + " AND UserID=" + UtilitySystem.Sys_UserID;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int imageIndex = 0;
                        while (reader.Read())
                        {
                            string name = reader["Description"].ToString();

                            if (reader["Photo"] != DBNull.Value)
                            {
                                byte[] imageBytes = (byte[])reader["Photo"];

                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                using (Image fullImg = Image.FromStream(ms))
                                {
                                    Image thumb = fullImg.GetThumbnailImage(64, 64, () => false, IntPtr.Zero);
                                    myImageList.Images.Add(thumb);
                                }

                                ListViewItem item = new ListViewItem(name, imageIndex);
                                lstPhoto.Items.Add(item);
                                imageIndex++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading images: " + ex.Message);
                }
                finally
                {
                    lstPhoto.EndUpdate();
                }
            }
        }

        private void LoadImagesFromDatabase_ImageSlider()
        {
            imageSliderPhoto.ClearImages();

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, PhotoSr, DocID, DocTypeID, Description, Photo FROM PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int imageIndex = 0;
                            int iDocTypeID = 0;

                            string firstCaption = "";
                            string firstDocType = "";
                            string firstPage = "";

                            while (reader.Read())
                            {
                                string page = reader["PhotoSr"].ToString();
                                string name = reader["Description"].ToString();

                                if (reader["Photo"] != DBNull.Value)
                                {
                                    iDocTypeID = Convert.ToInt32(reader["DocTypeID"].ToString());

                                    if (imageIndex == 0)
                                    {
                                        firstPage = page;
                                        firstCaption = name;
                                        firstDocType = iDocTypeID.ToString();
                                    }

                                    byte[] imageBytes = (byte[])reader["Photo"];

                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        Image img = Image.FromStream(ms);
                                        imageSliderPhoto.AddImage(img, iDocTypeID, name, Color.Maroon);
                                    }

                                    imageIndex++;
                                }
                            }

                            if (imageIndex > 0)
                            {
                                _syncing = true;

                                this.lblPage.Tag = firstPage;
                                this.lblPage.Text = "# " + firstPage;
                                this.txtDescription.Text = firstCaption;
                                this.cboDocType.SelectedValue = firstDocType;

                                _syncing = false;
                            }
                        }

                        imageSliderPhoto.Refresh();
                        
                        int iFCount = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));
                        this.lblFileCount.Text = iFCount.ToString();
                        if (iFCount > 1)
                        {
                            this.lbFileCountDesp.Text = " files uploaded.";
                        }
                        else
                        {
                            this.lbFileCountDesp.Text = " file uploaded.";
                        }

                        if (lstPhoto.Items.Count > 0)
                        {
                            int lastIndex = lstPhoto.Items.Count - 1;
                            lstPhoto.SelectedItems.Clear();
                            lstPhoto.Items[lastIndex].Selected = true;
                            lstPhoto.Items[lastIndex].Focused = true;
                            lstPhoto.EnsureVisible(lastIndex);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading images: " + ex.Message);
                    }
                }
            }
        }

        private void dgvEntry_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtDocID.Text = dgvEntry[4, dgvEntry.CurrentRow.Index].Value.ToString();
            txtDocNo.Text = "D-" + txtDocID.Text;
        }
    }
}
