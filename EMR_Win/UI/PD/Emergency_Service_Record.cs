using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EMR_Win.UI.PD
{
    public partial class Emergency_Service_Record : Form
    {
        Medical_Record_Document _parent;
        int _docId;
        DataTable dtEntry;
        BindingSource bsEntry;

        private readonly Dictionary<string, TextBox> comaScaleBoxes = new Dictionary<string, TextBox>();
        private readonly Dictionary<string, TextBox> physicalExamBoxes = new Dictionary<string, TextBox>();

        private readonly (string Label, string Prefix)[] comaScaleRows = new[]
        {
            ("PUPILS - SIZE mm (RT)", "Pupils_Size_RT"),
            ("PUPILS - SIZE mm (LT)", "Pupils_Size_LT"),
            ("PUPILS - REACTION (RT)", "Pupils_Reaction_RT"),
            ("PUPILS - REACTION (LT)", "Pupils_Reaction_LT"),
            ("CONSCIOUS - CLEAR", "ConLvl_Clear"),
            ("CONSCIOUS - DROWSY", "ConLvl_Drowsy"),
            ("CONSCIOUS - STUPOROUS", "ConLvl_Stuporous"),
            ("CONSCIOUS - SEMI-COMATOSE", "ConLvl_SemiComatose"),
            ("CONSCIOUS - COMATOSE", "ConLvl_Comatose"),
            ("EYES OPEN - SPONTANEOUSLY (4)", "Coma_Eyes_Spontaneously"),
            ("EYES OPEN - TO VERBAL CMD (3)", "Coma_Eyes_ToVervalCmd"),
            ("EYES OPEN - TO PAIN (2)", "Coma_Eyes_ToPain"),
            ("EYES OPEN - NO RESPONSE (1)", "Coma_Eyes_NoResponse"),
            ("MOTOR - OBEYS (6)", "Coma_Motor_Obeys"),
            ("MOTOR - LOCALIZES PAIN (5)", "Coma_Motor_LocalPain"),
            ("MOTOR - FLEXION WITHDRAWAL (4)", "Coma_Motor_FlexionWithdrawl"),
            ("MOTOR - FLEXION DECORTICATE (3)", "Coma_Motor_FlexionDecorticate"),
            ("MOTOR - EXT DECEREBRATE (2)", "Coma_Motor_ExtDecerebrate"),
            ("MOTOR - NO RESPONSE (1)", "Coma_Motor_NoResponse"),
            ("VERBAL - ORIENTED (5)", "Coma_Verbal_Oriented"),
            ("VERBAL - CONFUSED (4)", "Coma_Verbal_Confused"),
            ("VERBAL - INAPPROPRIATE (3)", "Coma_Verbal_InAppropriate"),
            ("VERBAL - INCOMPREHENSIBLE (2)", "Coma_Verbal_InComprehensible"),
            ("VERBAL - NO RESPONSE (1)", "Coma_Verbal_NoResponse"),
            ("TOTAL", "Total")
        };

        private readonly (string Label, string Prefix)[] physicalExamRows = new[]
        {
            ("General condition", "GeneralCond"),
            ("Mentality", "Mentality"),
            ("Head", "Head"),
            ("Conjunctiva", "conjunctiva"),
            ("Sclera", "sclera"),
            ("Pupils", "pupils"),
            ("ENT", "ENT"),
            ("Neck", "Neck"),
            ("Chest & Lungs", "Chest"),
            ("Heart", "Heart"),
            ("Abdomen", "Abdomen"),
            ("Back & spine", "Back"),
            ("Extremities", "Extremities"),
            ("Exogenitalia", "Exogenitalia"),
            ("Rectodigital exam", "Rectodigital"),
            ("Neurological", "Neurological"),
            ("Exam", "exam"),
            ("Cranial nerve", "cranialnerve"),
            ("Sensory", "sensory"),
            ("Motor", "motor"),
            ("Reflexes", "reflexes"),
            ("Meningeal s.", "meningeal"),
            ("Cerebellar s.", "cerebellar"),
            ("Gait", "gait")
        };

        public void Customize_Theme()
        {
            try
            {
                gPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelHeader.Angle = 90f;

                gPanelBody.Color1 = Color.Azure;
                gPanelBody.Color2 = Color.CadetBlue;
                gPanelBody.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Emergency_Service_Record()
        {
            InitializeComponent();
            BuildComaScaleGrid();
            BuildPhysicalExamRows();
        }

        public Emergency_Service_Record(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            BuildComaScaleGrid();
            BuildPhysicalExamRows();
            _parent = parent;
            _docId = docId;
        }

        public Emergency_Service_Record(int docId)
        {
            InitializeComponent();
            BuildComaScaleGrid();
            BuildPhysicalExamRows();
            _docId = docId;
        }

        private void BuildComaScaleGrid()
        {
            tabPage2.SuspendLayout();
            tabPage2.Controls.Clear();
            comaScaleBoxes.Clear();

            int startX = 270;
            int startY = 34;
            int colWidth = 92;
            int rowHeight = 29;

            for (int col = 1; col <= 10; col++)
            {
                Label lblCol = new Label
                {
                    Text = col.ToString(),
                    Font = new Font("Pyidaungsu", 9.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(startX + (col - 1) * colWidth, 6),
                    Size = new Size(colWidth - 6, 24)
                };
                tabPage2.Controls.Add(lblCol);
            }

            for (int r = 0; r < comaScaleRows.Length; r++)
            {
                int y = startY + r * rowHeight;
                bool shaded = (r % 2 == 1) && r < comaScaleRows.Length - 1;
                Color rowBg = shaded ? Color.FromArgb(234, 244, 243) : Color.White;

                Label lblRow = new Label
                {
                    Text = comaScaleRows[r].Label,
                    Font = new Font("Pyidaungsu", 9F, r == comaScaleRows.Length - 1 ? FontStyle.Bold : FontStyle.Regular),
                    Location = new Point(10, y + 3),
                    Size = new Size(255, 24)
                };
                tabPage2.Controls.Add(lblRow);

                for (int col = 1; col <= 10; col++)
                {
                    string fieldKey = comaScaleRows[r].Prefix + col;
                    TextBox tb = new TextBox
                    {
                        Name = "txt" + fieldKey,
                        Font = new Font("Pyidaungsu", 9.5F),
                        BackColor = rowBg,
                        Location = new Point(startX + (col - 1) * colWidth, y),
                        Size = new Size(colWidth - 6, 26)
                    };
                    tabPage2.Controls.Add(tb);
                    comaScaleBoxes[fieldKey] = tb;
                }
            }

            tabPage2.ResumeLayout();
        }

        private void BuildPhysicalExamRows()
        {
            tabPage3.SuspendLayout();
            physicalExamBoxes.Clear();

            for (int i = 0; i < physicalExamRows.Length; i++)
            {
                bool isRightCol = i >= 12;
                int rowIndex = isRightCol ? i - 12 : i;
                int x = isRightCol ? 660 : 20;
                int y = 42 + rowIndex * 38;
                Color bg = (rowIndex % 2 == 1) ? Color.FromArgb(234, 244, 243) : Color.White;

                string keyN = physicalExamRows[i].Prefix + "_N";
                string keyPos = physicalExamRows[i].Prefix + "_Positive";

                Label lbl = new Label
                {
                    AutoSize = true,
                    Location = new Point(x, y + 3),
                    Text = physicalExamRows[i].Label
                };

                TextBox txtN = new TextBox
                {
                    Name = "txt" + keyN,
                    BackColor = bg,
                    Location = new Point(x + 170, y),
                    Size = new Size(80, 31),
                    TabIndex = i * 2
                };

                TextBox txtPos = new TextBox
                {
                    Name = "txt" + keyPos,
                    BackColor = bg,
                    Location = new Point(x + 260, y),
                    Size = new Size(340, 31),
                    TabIndex = i * 2 + 1
                };

                tabPage3.Controls.Add(lbl);
                tabPage3.Controls.Add(txtN);
                tabPage3.Controls.Add(txtPos);

                physicalExamBoxes[keyN] = txtN;
                physicalExamBoxes[keyPos] = txtPos;
            }

            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Emergency_Service_Record_EditInsert", docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void lblTitle_DoubleClick(object sender, EventArgs e)
        {
            if (lblTitle.Tag == "1")
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(false);
                }
                lblTitle.Tag = "2";
                lblTitle.Text = ">> " + lblTitle.Text.Substring(3);
            }
            else
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(true);
                }
                lblTitle.Tag = "1";
                lblTitle.Text = "<< " + lblTitle.Text.Substring(3);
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

        private void btnUpDown_Click(object sender, EventArgs e)
        {
            string vImgPath = "";
            if (this.btnUpDown.Tag.ToString() == "1")
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\down-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "2";
                this.splitContainerBody.SplitterDistance = 85;
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\up-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "1";
                this.splitContainerBody.SplitterDistance = 105;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            int fileSr = 0;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // 1. Enable multiple file selection
                openFileDialog.Multiselect = true;
                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select Photos to Upload";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Ensure the ListView's ImageList is initialized before starting the loop
                    if (lstPhoto.LargeImageList == null)
                    {
                        ImageList myImageList = new ImageList();
                        myImageList.ImageSize = new Size(64, 64);
                        myImageList.ColorDepth = ColorDepth.Depth32Bit;
                        lstPhoto.LargeImageList = myImageList;
                        lstPhoto.View = View.LargeIcon;
                    }

                    int successCount = 0;

                    // 2. Loop through all selected file paths
                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        fileSr++;

                        try
                        {
                            string fileName = Path.GetFileName(filePath);

                            // 3. Read file into a byte array
                            byte[] imageBytes = File.ReadAllBytes(filePath);

                            // 4. Save to DB (Uses the same SaveImageToDatabase method from earlier)
                            int newId = SaveImageToDatabase(fileSr, fileName, imageBytes);

                            // 5. Convert bytes back to an Image object for visual cache
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                Image uploadedImage = Image.FromStream(ms);

                                // Add image to ImageList using its unique DB ID as the key
                                lstPhoto.LargeImageList.Images.Add(newId.ToString(), uploadedImage);

                                // 6. Create and append the new item to the ListView
                                ListViewItem newItem = new ListViewItem(fileName);
                                newItem.ImageKey = newId.ToString();
                                newItem.Tag = newId; // Stores DB ID for easy access later

                                lstPhoto.Items.Add(newItem);
                            }

                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            // Log or show error for the specific failed image, then continue with the rest
                            MessageBox.Show($"Failed to upload {Path.GetFileName(filePath)}. Error: {ex.Message}");
                        }
                    }

                    if (successCount > 0)
                    {
                        MessageBox.Show($"{successCount} photo(s) saved and added successfully!");
                    }
                }
            }
        }

        private int SaveImageToDatabase(int fileSr, string fileName, byte[] imageBytes)
        {
            UtilitySql.ExecSql("Delete From PD_Photo_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            string connectionString = UtilitySql.Sql_CnnStr;
            // The query returns the new ID of the inserted row
            string query = "INSERT INTO PD_Photo_Tmp (DocID, DocTypeID, DocDate, DocNo, ConsultID, PatientID, " +
                        " PhotoSr, Description, Photo, MultiSelected, MainSelected, UserID, Updated) " +
                        " VALUES (@DocID, @DocTypeID, @DocDate, @DocNo, @ConsultID, @PatientID, " +
                        " @PhotoSr, @Description, @Photo, @MultiSelected, @MainSelected, @UserID, @Updated)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                    command.Parameters.AddWithValue("@DocTypeID", 2);
                    command.Parameters.AddWithValue("@DocDate", this.dtpDocDate.Value.ToString("dd-MMM-yyyy"));
                    command.Parameters.AddWithValue("@DocNo", this.txtDocNo.Text);
                    command.Parameters.AddWithValue("@ConsultID", 0);
                    command.Parameters.AddWithValue("@PatientID", this.txtPatientID.Text);
                    command.Parameters.AddWithValue("@PhotoSr", fileSr);
                    command.Parameters.AddWithValue("@Description", fileName);
                    command.Parameters.AddWithValue("@Photo", imageBytes);
                    command.Parameters.AddWithValue("@MultiSelected", 1);
                    command.Parameters.AddWithValue("@MainSelected", 0);
                    command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                    command.Parameters.AddWithValue("@Updated", 1);

                    connection.Open();
                    // Execute and return the newly generated primary key ID
                    //return (int)command.ExecuteScalar();
                    command.ExecuteScalar();
                    return 1;
                }
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (this.txtDocID.Text != "")
            {
                LoadImagesFromDatabase();
            }
        }

        private void LoadImagesFromDatabase()
        {
            lstPhoto.Items.Clear();

            // 1. Initialize components
            ImageList myImageList = new ImageList();
            myImageList.ImageSize = new Size(64, 64); // Customize size
            myImageList.ColorDepth = ColorDepth.Depth32Bit;

            lstPhoto.LargeImageList = myImageList;
            lstPhoto.View = View.LargeIcon;

            // 2. Fetch from Database
            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, Description, Photo FROM PD_Photo_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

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

                            while (reader.Read())
                            {
                                string name = reader["Description"].ToString();

                                // Check if the image cell is not null
                                if (reader["Photo"] != DBNull.Value)
                                {
                                    byte[] imageBytes = (byte[])reader["Photo"];

                                    // Convert byte array to Image object
                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        Image img = Image.FromStream(ms);
                                        myImageList.Images.Add(img);
                                    }

                                    // 3. Add item to ListView referencing the current image index
                                    ListViewItem item = new ListViewItem(name, imageIndex);
                                    lstPhoto.Items.Add(item);

                                    imageIndex++; // Increment index for the next photo
                                }
                            }
                        }

                        string strFCount = UtilitySql.fExecSql("Select Count(*) From PD_Photo_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID);
                        this.lbFileCount.Text = strFCount + " file(s) selected.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading images: " + ex.Message);
                    }
                }
            }
        }

        private void Emergency_Service_Record_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            if (_docId > 0)
            {
                Load_Entry(_docId);
            }
            else
            {
                btnNew_Click(null, null);
            }
        }

        private void Default_Load()
        {
            lblTitle.Tag = "1";
            this.btnUpDown.Tag = "1";
            btnUpDown_Click(null, null);

            Reload_List();

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Emergency_Service_Record_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;

            Bind_Data();
            Reload_Data();
        }

        private void Bind_Data()
        {
            // Header bindings
            this.txtDocID.DataBindings.Add("Text", bsEntry, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntry, "DocNo", true);
            this.dtpDocDate.DataBindings.Add("Value", bsEntry, "DocDate", true);
            this.txtCreateUser.DataBindings.Add("Text", bsEntry, "CreateUser", true);
            this.txtCreateDT.DataBindings.Add("Text", bsEntry, "CreateDT", true);
            this.txtBedNo.DataBindings.Add("Text", bsEntry, "BedNo", true);
            this.cboDoctor.DataBindings.Add("SelectedValue", bsEntry, "DoctorID", true);
            this.txtUserID.DataBindings.Add("Text", bsEntry, "UserID", true);
            this.chkUpdated.DataBindings.Add("Checked", bsEntry, "Updated", true);

            // Page 1 bindings
            this.dtpEMRDocDateTime.DataBindings.Add("Value", bsEntry, "DocTime", true);
            this.txtEMRDiagnosis.DataBindings.Add("Text", bsEntry, "TentativeDiagnosis", true);
            this.txtEMRChiefComplaint.DataBindings.Add("Text", bsEntry, "ChiefComplaint", true);
            this.txtEMRPresentIllness.DataBindings.Add("Text", bsEntry, "PresentIllness", true);
            this.txtEMRPastHistory.DataBindings.Add("Text", bsEntry, "PastHistory", true);
            this.optERSOPD.DataBindings.Add("Checked", bsEntry, "PastHistoryTypeOPD", true);
            this.optEMRAdmission.DataBindings.Add("Checked", bsEntry, "PastHistoryTypeAdminssion", true);
            this.cboEMRArrivalBy.DataBindings.Add("Text", bsEntry, "ArrivalBy", true);
            this.cboEMRSendBy.DataBindings.Add("Text", bsEntry, "SendBy", true);

            this.txtEMRTime1.DataBindings.Add("Text", bsEntry, "Time1", true);
            this.txtEMRBT1.DataBindings.Add("Text", bsEntry, "BT1", true);
            this.txtEMRPR1.DataBindings.Add("Text", bsEntry, "PR1", true);
            this.txtEMRRR1.DataBindings.Add("Text", bsEntry, "RR1", true);
            this.txtEMRBP1.DataBindings.Add("Text", bsEntry, "BP1", true);

            this.txtEMRTime2.DataBindings.Add("Text", bsEntry, "Time2", true);
            this.txtEMRBT2.DataBindings.Add("Text", bsEntry, "BT2", true);
            this.txtEMRPR2.DataBindings.Add("Text", bsEntry, "PR2", true);
            this.txtEMRRR2.DataBindings.Add("Text", bsEntry, "RR2", true);
            this.txtEMRBP2.DataBindings.Add("Text", bsEntry, "BP2", true);

            this.txtEMRTime3.DataBindings.Add("Text", bsEntry, "Time3", true);
            this.txtEMRBT3.DataBindings.Add("Text", bsEntry, "BT3", true);
            this.txtEMRPR3.DataBindings.Add("Text", bsEntry, "PR3", true);
            this.txtEMRRR3.DataBindings.Add("Text", bsEntry, "RR3", true);
            this.txtEMRBP3.DataBindings.Add("Text", bsEntry, "BP3", true);

            this.txtEMRCTXrayFindings.DataBindings.Add("Text", bsEntry, "CTXrayFindings", true);
            this.txtEMRTreatmentOrder.DataBindings.Add("Text", bsEntry, "TreatmentOrder", true);
            this.cboEMROutCome.DataBindings.Add("Text", bsEntry, "OutComeID", true);
            this.txtEMRTimeOut.DataBindings.Add("Text", bsEntry, "TimeOut", true);

            // Page 2 bindings (all 250 Coma Scale cells)
            foreach (var kvp in comaScaleBoxes)
            {
                kvp.Value.DataBindings.Add("Text", bsEntry, kvp.Key, true);
            }

            // Page 3 bindings (all 48 Physical Exam boxes)
            foreach (var kvp in physicalExamBoxes)
            {
                kvp.Value.DataBindings.Add("Text", bsEntry, kvp.Key, true);
            }
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Emergency_Service_Record_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry.DataSource = dtEntry;
        }

        private void chkAllDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllDoctor.Checked)
            {
                UtilitySql.FillCombo(this.cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            }
            else
            {
                UtilitySql.FillCombo(this.cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 And Dept_ID=" + UtilitySystem.Sys_DeptID + " Order By Person_Name");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if ((bsEntry.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;

            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_Emergency_Service_Record_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_Emergency_Service_Record_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(DocID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into PD_Emergency_Service_Record_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, DocDate, DocTime, CreateUser, CreateDT, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 2, " + vNewID + ", '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_Emergency_Service_Record_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Emergency_Service_Record_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();

            txtDocID.Text = vNewID.ToString();

            this.cboDoctor.SelectedIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this document?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + this.txtDocID.Text);
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }
                btnNew_Click(sender, e);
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

                case "Save / Close":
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

                bsEntry.EndEdit();

                UtilitySql.SaveData("SELECT * FROM PD_Emergency_Service_Record_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                string docId = this.txtDocID.Text;
                if (string.IsNullOrEmpty(docId) && bsEntry.Current is DataRowView row)
                {
                    docId = row["DocID"].ToString();
                }

                UtilitySql.AppendProcedure("PD_Emergency_Service_Record_Confirm", docId, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSign_Click(object sender, EventArgs e)
        {
            Signature_Canvas cv = new Signature_Canvas();
            cv.ShowDialog();

            if (File.Exists(@"C:\EMR\Tmp\sign_001.bmp"))
            {
                this.chkSignature.Checked = true;
            }
        }

        private void Emergency_Service_Record_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void Emergency_Service_Record_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsEntry.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }
        }
    }
}