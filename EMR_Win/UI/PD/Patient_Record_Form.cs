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
using System.Data.SqlClient;

namespace EMR_Win.UI.PD
{
    public partial class Patient_Record_Form : Form
    {
        Medical_Record_Document _parent;
        int _docId;
        DataTable dtEntry;
        BindingSource bsEntry;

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

        public Patient_Record_Form()
        {
            InitializeComponent();
        }

        public Patient_Record_Form(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            _parent = parent;
            _docId = docId;
        }

        public Patient_Record_Form(int docId)
        {
            InitializeComponent();
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Patient_Record_Form_EditInsert", docId, UtilitySystem.Sys_UserID);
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

        private void Patient_Record_Form_Load(object sender, EventArgs e)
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

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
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
            this.txtPresentCO.DataBindings.Add("Text", bsEntry, "PresentCO", true);
            this.txtPastHistory.DataBindings.Add("Text", bsEntry, "PastHistory", true);
            this.txtExam_Temp.DataBindings.Add("Text", bsEntry, "Exam_Temp", true);
            this.txtExam_BP1.DataBindings.Add("Text", bsEntry, "Exam_BP1", true);
            this.txtExam_BP2.DataBindings.Add("Text", bsEntry, "Exam_BP2", true);
            this.txtExam_PR.DataBindings.Add("Text", bsEntry, "Exam_PR", true);
            this.txtExam_Heart.DataBindings.Add("Text", bsEntry, "Exam_Heart", true);
            this.txtExam_Lungs.DataBindings.Add("Text", bsEntry, "Exam_Lungs", true);
            this.txtExam_Abdomen.DataBindings.Add("Text", bsEntry, "Exam_Abdomen", true);
            this.txtExam_Others.DataBindings.Add("Text", bsEntry, "Exam_Others", true);
            this.txtExam_AdmDiagnosis.DataBindings.Add("Text", bsEntry, "Exam_AdmDiagnosis", true);
            this.txtHaematology.DataBindings.Add("Text", bsEntry, "Haematology", true);
            this.txtDiabetesProfile.DataBindings.Add("Text", bsEntry, "DiabetesProfile", true);
            this.txtCardiacProfile.DataBindings.Add("Text", bsEntry, "CardiacProfile", true);
            this.txtRenalProfile.DataBindings.Add("Text", bsEntry, "RenalProfile", true);
            this.txtRenalOtherProfile.DataBindings.Add("Text", bsEntry, "RenalOtherProfile", true);
            this.txtLipidProfile.DataBindings.Add("Text", bsEntry, "LipidProfile", true);
            this.txtLiverProfile.DataBindings.Add("Text", bsEntry, "LiverProfile", true);
            this.txtAutoimmune.DataBindings.Add("Text", bsEntry, "Autoimmune", true);
            this.txtImmunofluorescenceAssay.DataBindings.Add("Text", bsEntry, "ImmunofluorescenceAssay", true);

            // Page 2 bindings
            this.txtIronStudy.DataBindings.Add("Text", bsEntry, "IronStudy", true);
            this.txtScreeningTest.DataBindings.Add("Text", bsEntry, "ScreeningTest", true);
            this.txtRoutineExam.DataBindings.Add("Text", bsEntry, "RoutineExam", true);
            this.txtCultureSensitivity.DataBindings.Add("Text", bsEntry, "CultureSensitivity", true);
            this.txtMolecularDiagnosis.DataBindings.Add("Text", bsEntry, "MolecularDiagnosis", true);
            this.txtTumourMaker.DataBindings.Add("Text", bsEntry, "TumourMaker", true);
            this.txtHormones.DataBindings.Add("Text", bsEntry, "Hormones", true);
            this.txtUrinalysis.DataBindings.Add("Text", bsEntry, "Urinalysis", true);
            this.txtUrinalysisOthers.DataBindings.Add("Text", bsEntry, "UrinalysisOthers", true);
            this.txtImmunoAssay.DataBindings.Add("Text", bsEntry, "ImmunoAssay", true);
            this.txtCytology.DataBindings.Add("Text", bsEntry, "Cytology", true);
            this.txtHistology.DataBindings.Add("Text", bsEntry, "Histology", true);
            this.txtImmunohistochemistry.DataBindings.Add("Text", bsEntry, "Immunohistochemistry", true);
            this.txtOtherTests.DataBindings.Add("Text", bsEntry, "OtherTests", true);
            this.txtImagingUSG.DataBindings.Add("Text", bsEntry, "ImagingUSG", true);
            this.txtImagingXRay.DataBindings.Add("Text", bsEntry, "ImagingXRay", true);
            this.txtImagingCT.DataBindings.Add("Text", bsEntry, "ImagingCT", true);
            this.txtImagingMRI.DataBindings.Add("Text", bsEntry, "ImagingMRI", true);
            this.txtImagingOthers.DataBindings.Add("Text", bsEntry, "ImagingOthers", true);

            // Page 3 bindings
            this.txtECG.DataBindings.Add("Text", bsEntry, "ECG", true);
            this.txtECHO.DataBindings.Add("Text", bsEntry, "ECHO", true);
            this.txtFibroscan.DataBindings.Add("Text", bsEntry, "Fibroscan", true);
            this.txtOtherInvestigations.DataBindings.Add("Text", bsEntry, "OtherInvestigations", true);
            this.txtTypeofOperation.DataBindings.Add("Text", bsEntry, "TypeofOperation", true);
            this.txtPreOPCondition.DataBindings.Add("Text", bsEntry, "PreOPCondition", true);
            this.txtPostOPCondition.DataBindings.Add("Text", bsEntry, "PostOPCondition", true);
            this.txtPatientConditionHospital.DataBindings.Add("Text", bsEntry, "PatientConditionHospital", true);
            this.txtDC_Temp.DataBindings.Add("Text", bsEntry, "DC_Temp", true);
            this.txtDC_BP1.DataBindings.Add("Text", bsEntry, "DC_BP1", true);
            this.txtDC_BP2.DataBindings.Add("Text", bsEntry, "DC_BP2", true);
            this.txtDC_PR.DataBindings.Add("Text", bsEntry, "DC_PR", true);
            this.txtDC_Heart.DataBindings.Add("Text", bsEntry, "DC_Heart", true);
            this.txtDC_Lungs.DataBindings.Add("Text", bsEntry, "DC_Lungs", true);
            this.txtDC_Abdomen.DataBindings.Add("Text", bsEntry, "DC_Abdomen", true);
            this.txtDC_Others.DataBindings.Add("Text", bsEntry, "DC_Others", true);
            this.txtDC_Diagnosis.DataBindings.Add("Text", bsEntry, "DC_Diagnosis", true);
            this.txtTreatmentFollowUp.DataBindings.Add("Text", bsEntry, "TreatmentFollowUp", true);
            this.txtRemark_Transfer.DataBindings.Add("Text", bsEntry, "Remark_Transfer", true);
            this.txtRemark_Expire.DataBindings.Add("Text", bsEntry, "Remark_Expire", true);
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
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

            UtilitySql.ExecSql("Delete From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(DocID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into PD_Patient_Record_Form_Tmp (DeptID, BranchID, DocID, DocNo, DocDate, DocTime, CreateUser, CreateDT, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_Patient_Record_Form_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Patient_Record_Form_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();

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
                UtilitySql.SaveData("SELECT * FROM PD_Patient_Record_Form_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);
                
                string docId = this.txtDocID.Text;
                if (string.IsNullOrEmpty(docId) && bsEntry.Current is DataRowView row)
                {
                    docId = row["DocID"].ToString();
                }

                UtilitySql.AppendProcedure("PD_Patient_Record_Form_Confirm", docId, UtilitySystem.Sys_UserID);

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

        private void btnUpDown_Click(object sender, EventArgs e)
        {
            string vImgPath = "";
            if (this.btnUpDown.Tag.ToString() == "1")
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\down-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "2";
                this.splitContainerBody.SplitterDistance = 75;
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\up-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "1";
                this.splitContainerBody.SplitterDistance = 190;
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
                    command.Parameters.AddWithValue("@DocTypeID", 109);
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

        private void Patient_Record_Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void Patient_Record_Form_FormClosing(object sender, FormClosingEventArgs e)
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
