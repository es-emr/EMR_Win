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
    public partial class Pre_Operation_Check_List : Form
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

        public Pre_Operation_Check_List()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Pre_Operation_Check_List(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            _parent = parent;
            _docId = docId;
        }

        public Pre_Operation_Check_List(int docId)
        {
            InitializeComponent();
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Pre_Operation_Check_List_EditInsert", docId, UtilitySystem.Sys_UserID);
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
                    command.Parameters.AddWithValue("@DocTypeID", 18);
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

        private void Pre_Operation_Check_List_Load(object sender, EventArgs e)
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

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Pre_Operation_Check_List_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;

            Bind_Data();
            Reload_Data();
        }

        private void Bind_Data()
        {
            this.txtDocID.DataBindings.Add("Text", bsEntry, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntry, "DocNo", true);
            this.dtpDocDate.DataBindings.Add("Value", bsEntry, "DocDate", true);
            this.txtCreateUser.DataBindings.Add("Text", bsEntry, "CreateUser", true);
            this.txtCreateDT.DataBindings.Add("Text", bsEntry, "CreateDT", true);
            this.txtBedNo.DataBindings.Add("Text", bsEntry, "BedNo", true);
            this.cboDoctor.DataBindings.Add("SelectedValue", bsEntry, "DoctorID", true);
            this.txtUserID.DataBindings.Add("Text", bsEntry, "UserID", true);
            this.chkUpdated.DataBindings.Add("Checked", bsEntry, "Updated", true);

            this.ConcentSignY.DataBindings.Add("Checked", bsEntry, "ConcentSignY", true);
            this.ConcentSignN.DataBindings.Add("Checked", bsEntry, "ConcentSignN", true);
            this.HairCleanessY.DataBindings.Add("Checked", bsEntry, "HairCleanessY", true);
            this.HairCleanessN.DataBindings.Add("Checked", bsEntry, "HairCleanessN", true);
            this.NailCutY.DataBindings.Add("Checked", bsEntry, "NailCutY", true);
            this.NailCutN.DataBindings.Add("Checked", bsEntry, "NailCutN", true);
            this.NailsPolishY.DataBindings.Add("Checked", bsEntry, "NailsPolishY", true);
            this.NailsPolishN.DataBindings.Add("Checked", bsEntry, "NailsPolishN", true);
            this.EyeContractY.DataBindings.Add("Checked", bsEntry, "EyeContractY", true);
            this.EyeContractN.DataBindings.Add("Checked", bsEntry, "EyeContractN", true);
            this.PrivatePartShavingY.DataBindings.Add("Checked", bsEntry, "PrivatePartShavingY", true);
            this.PrivatePartShavingN.DataBindings.Add("Checked", bsEntry, "PrivatePartShavingN", true);
            this.OperatingAreaShavingY.DataBindings.Add("Checked", bsEntry, "OperatingAreaShavingY", true);
            this.OperatingAreaShavingN.DataBindings.Add("Checked", bsEntry, "OperatingAreaShavingN", true);
            this.OperatingAreaCleanessY.DataBindings.Add("Checked", bsEntry, "OperatingAreaCleanessY", true);
            this.OperatingAreaCleanessN.DataBindings.Add("Checked", bsEntry, "OperatingAreaCleanessN", true);
            this.OperatingAreaMarkedY.DataBindings.Add("Checked", bsEntry, "OperatingAreaMarkedY", true);
            this.OperatingAreaMarkedN.DataBindings.Add("Checked", bsEntry, "OperatingAreaMarkedN", true);
            this.DrugsAllergyY.DataBindings.Add("Checked", bsEntry, "DrugsAllergyY", true);
            this.DrugsAllergyN.DataBindings.Add("Checked", bsEntry, "DrugsAllergyN", true);
            this.LongTermCortisoneUsedY.DataBindings.Add("Checked", bsEntry, "LongTermCortisoneUsedY", true);
            this.LongTermCortisoneUsedN.DataBindings.Add("Checked", bsEntry, "LongTermCortisoneUsedN", true);
            this.AnaesthetistHadSeenY.DataBindings.Add("Checked", bsEntry, "AnaesthetistHadSeenY", true);
            this.AnaesthetistHadSeenN.DataBindings.Add("Checked", bsEntry, "AnaesthetistHadSeenN", true);
            this.SurgeonSpecialOrderedY.DataBindings.Add("Checked", bsEntry, "SurgeonSpecialOrderedY", true);
            this.SurgeonSpecialOrderedN.DataBindings.Add("Checked", bsEntry, "SurgeonSpecialOrderedN", true);
            this.EnemaStatY.DataBindings.Add("Checked", bsEntry, "EnemaStatY", true);
            this.EnemaStatN.DataBindings.Add("Checked", bsEntry, "EnemaStatN", true);
            this.BowelWashOutY.DataBindings.Add("Checked", bsEntry, "BowelWashOutY", true);
            this.BowelWashOutN.DataBindings.Add("Checked", bsEntry, "BowelWashOutN", true);
            this.GastricTubeInstertionY.DataBindings.Add("Checked", bsEntry, "GastricTubeInstertionY", true);
            this.GastricTubeInstertionN.DataBindings.Add("Checked", bsEntry, "GastricTubeInstertionN", true);
            this.PtsChartY.DataBindings.Add("Checked", bsEntry, "PtsChartY", true);
            this.PtsChartN.DataBindings.Add("Checked", bsEntry, "PtsChartN", true);
            this.PreMedicationGivenY.DataBindings.Add("Checked", bsEntry, "PreMedicationGivenY", true);
            this.PreMedicationGivenN.DataBindings.Add("Checked", bsEntry, "PreMedicationGivenN", true);

            this.txtOmitFeeds6Hr.DataBindings.Add("Text", bsEntry, "OmitFeeds6Hr", true);
            this.txtBodyWeight.DataBindings.Add("Text", bsEntry, "BodyWeight", true);
            this.txtRemark.DataBindings.Add("Text", bsEntry, "Remark", true);
            this.txtTemperature.DataBindings.Add("Text", bsEntry, "Temperature", true);
            this.txtPulseRate.DataBindings.Add("Text", bsEntry, "PulseRate", true);
            this.txtRespiratoryRate.DataBindings.Add("Text", bsEntry, "RespiratoryRate", true);
            this.txtBloodPressure.DataBindings.Add("Text", bsEntry, "BloodPressure", true);
            this.txtCheckedByNurse.DataBindings.Add("Text", bsEntry, "CheckedByNurse", true);
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Pre_Operation_Check_List_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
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

            UtilitySql.ExecSql("Delete From PD_Pre_Operation_Check_List_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From PD_Pre_Operation_Check_List_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(DocID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into PD_Pre_Operation_Check_List_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, DocDate, DocTime, CreateUser, CreateDT, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 18, " + vDocNo + ", '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_Pre_Operation_Check_List_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Pre_Operation_Check_List_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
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
                UtilitySql.SaveData("SELECT * FROM PD_Pre_Operation_Check_List_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                string docId = this.txtDocID.Text;
                if (string.IsNullOrEmpty(docId) && bsEntry.Current is DataRowView row)
                {
                    docId = row["DocID"].ToString();
                }

                UtilitySql.AppendProcedure("PD_Pre_Operation_Check_List_Confirm", docId, UtilitySystem.Sys_UserID);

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

        private void lblNurse_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxComplaint.Text;

            Form frmPerson = new EMR_Win.UI.Person_Selection(7);
            frmPerson.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = txtCheckedByNurse.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                txtCheckedByNurse.Text = selectedText;
                txtCheckedByNurse.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblNurse_MouseHover(object sender, EventArgs e)
        {
            lblNurse.Font = new Font(lblNurse.Font, FontStyle.Underline);
        }

        private void lblNurse_MouseLeave(object sender, EventArgs e)
        {
            lblNurse.Font = new Font(lblNurse.Font, FontStyle.Regular);
        }

        private void btnDocNo_Click(object sender, EventArgs e)
        {

        }

        private void Pre_Operation_Check_List_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void Pre_Operation_Check_List_FormClosing(object sender, FormClosingEventArgs e)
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
