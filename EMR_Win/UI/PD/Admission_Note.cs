using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace EMR_Win.UI.PD
{
    public partial class Admission_Note : Form
    {
        Medical_Record_Document _parent;
        int _docId;
        DataTable dtPDAnTmp;
        BindingSource bsPDAnTmp;

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gradientPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gradientPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gradientPanelHeader.Angle = 90f;

                // gPanelInfo
                gradientPanelBody.Color1 = Color.Azure;
                gradientPanelBody.Color2 = Color.CadetBlue;
                gradientPanelBody.Angle = 90f;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Admission_Note()
        {
            InitializeComponent();
        }

        public Admission_Note(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            _parent = parent;
            _docId = docId;
        }

        public Admission_Note(int docId)
        {
            InitializeComponent();
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Admission_Note_EditInsert", docId, UtilitySystem.Sys_UserID);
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
                this.splitContainerBody.SplitterDistance = 140;
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\up-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "1";
                this.splitContainerBody.SplitterDistance = 245;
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
                    command.Parameters.AddWithValue("@DocTypeID", 3);
                    command.Parameters.AddWithValue("@DocDate", this.dtpDate.Value.ToString("dd-MMM-yyyy"));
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

        private void Admission_Note_Load(object sender, EventArgs e)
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

            string sqlDoctor = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name";

            this.cboANAdmittedBy.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANAdmittedBy.ValueMember = "Person_ID";
            this.cboANAdmittedBy.DisplayMember = "Person_Name";

            this.cboANSpecialIncharge.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANSpecialIncharge.ValueMember = "Person_ID";
            this.cboANSpecialIncharge.DisplayMember = "Person_Name";

            dtPDAnTmp = UtilitySql.GetDataTable("Select * From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDAnTmp = new BindingSource();
            bsPDAnTmp.DataSource = dtPDAnTmp;

            Bind_Data();
            Reload_Data();
        }

        private void Bind_Data()
        {
            this.chkUpdated.DataBindings.Add("Checked", bsPDAnTmp, "Updated", true);
            this.txtDocID.DataBindings.Add("Text", bsPDAnTmp, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsPDAnTmp, "DocNo", true);
            this.txtPatientID.DataBindings.Add("Text", bsPDAnTmp, "PatientID", true);
            this.cboANAdmittedBy.DataBindings.Add("SelectedValue", bsPDAnTmp, "AdmittedBy", true);
            this.cboANSpecialIncharge.DataBindings.Add("SelectedValue", bsPDAnTmp, "SpecialIncharge", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsPDAnTmp, "AdmissionID", true);
            this.txtPatientRegNo.DataBindings.Add("Text", bsPDAnTmp, "RegNo", true);
            this.txtPatientBedNo.DataBindings.Add("Text", bsPDAnTmp, "BedNo", true);
            this.dtpDate.DataBindings.Add("Value", bsPDAnTmp, "DocDate", true);
            this.dtpTime.DataBindings.Add("Value", bsPDAnTmp, "DocTime", true);
            this.txtANChiefComplaint.DataBindings.Add("Text", bsPDAnTmp, "ChiefComplaint", true);
            this.txtANPresentIllness.DataBindings.Add("Text", bsPDAnTmp, "PresentIllness", true);

            this.chkANPastIllness1.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness1", true);
            this.chkANPastIllness2.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness2", true);
            this.chkANPastIllness3.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness3", true);
            this.chkANPastIllness4.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness4", true);
            this.chkANPastIllness5.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness5", true);
            this.chkANPastIllness6.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness6", true);
            this.chkANPastIllness7.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness7", true);
            this.chkANPastIllness8.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness8", true);
            this.chkANPastIllness9.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness9", true);
            this.chkANPastIllness10.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness10", true);
            this.chkANPastIllness11.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness11", true);

            this.txtANExtremities.DataBindings.Add("Text", bsPDAnTmp, "Extremities", true);
            this.txtANExogenitalia.DataBindings.Add("Text", bsPDAnTmp, "Exogenitalia", true);
            this.txtANSurgicalCond.DataBindings.Add("Text", bsPDAnTmp, "SurgicalCond_XrayFind", true);
            this.txtANImpressions.DataBindings.Add("Text", bsPDAnTmp, "Impressions", true);
            this.txtANGeneralApperance.DataBindings.Add("Text", bsPDAnTmp, "GeneralApperance", true);

            this.txtANDevelopment.DataBindings.Add("Text", bsPDAnTmp, "Development", true);
            this.txtANHeadConjunctiva.DataBindings.Add("Text", bsPDAnTmp, "HeadConjunctiva", true);
            this.txtANMentality.DataBindings.Add("Text", bsPDAnTmp, "Mentality", true);
            this.txtANPupil.DataBindings.Add("Text", bsPDAnTmp, "Pupil", true);
            this.txtANENT.DataBindings.Add("Text", bsPDAnTmp, "ENT", true);
            this.txtANLightReflex.DataBindings.Add("Text", bsPDAnTmp, "LightReflex", true);

            this.txtANNeck_Thyroid.DataBindings.Add("Text", bsPDAnTmp, "Neck_Thyroid", true);
            this.txtANThorax_ChestWall.DataBindings.Add("Text", bsPDAnTmp, "Thorax_ChestWall", true);
            this.txtANThorax_Lungs.DataBindings.Add("Text", bsPDAnTmp, "Thorax_Lungs", true);
            this.txtANAbdomen_Shape.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Shape", true);
            this.txtANAbdomen_Tenderness.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Tenderness", true);

            this.txtANAbdomen_Liver.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Liver", true);
            this.txtANAbdomen_Spleen.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Spleen", true);
            this.txtANNutrition.DataBindings.Add("Text", bsPDAnTmp, "Nutrition", true);
            this.txtANSclera.DataBindings.Add("Text", bsPDAnTmp, "Sclera", true);
            this.txtANCooperation.DataBindings.Add("Text", bsPDAnTmp, "Cooperation", true);

            this.txtANLymphNode_Breast.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Breast", true);
            this.txtANLymphNode_Heart.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Heart", true);
            this.txtANLymphNode_Scar.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Scar", true);
            this.txtANLymphNode_PalpableMass.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_PalpableMass", true);
            this.txtANLymphNode_Kidney.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Kidney", true);
            this.txtANLymphNode_Others.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Others", true);
        }

        private void Reload_Data()
        {
            dtPDAnTmp = UtilitySql.GetDataTable("Select * From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDAnTmp.DataSource = dtPDAnTmp;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsPDAnTmp.Count > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;
            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            vNewID = Int32.Parse(param[1].ToString());

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_Admission_Note_Tmp (DeptID, BranchID, DocID, DocNo, DocTypeID, PatientID, DocDate, DocTime, UserID, Deleted) " +
                               "Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", '" + vDocNo + "', 3, " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            UtilitySql.ExecSql("Update PD_Admission_Note_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Admission_Note_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vID = txtDocID.Text != "" ? txtDocID.Text : "0";
            if (vID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this entry?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From PD_Admission_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + vID);
                    UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + vID);

                    if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                    {
                        _parent.Fill_Tree();
                    }

                    btnNew_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("Pls select entry first!");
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
                bsPDAnTmp.EndEdit();
                UtilitySql.SaveData("Select * From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID, dtPDAnTmp);

                string docId = this.txtDocID.Text;
                if (string.IsNullOrEmpty(docId) && bsPDAnTmp.Current is DataRowView row)
                {
                    docId = row["DocID"].ToString();
                }

                UtilitySql.AppendProcedure("PD_Admission_Note_Confirm", docId, UtilitySystem.Sys_UserID);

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

        private void Admission_Note_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void Admission_Note_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsPDAnTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }
        }
    }
}
