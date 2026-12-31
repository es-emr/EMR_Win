using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EMR_Win.UI.PD
{
    public partial class Gastroscopy_Form : Form
    {
        Medical_Record_Document _parent;
        int _docId;

        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;
        private Medical_Record_GI frmMedicalRecordGI;
        bool _skip = false;

        public Gastroscopy_Form()
        {
            InitializeComponent();
            lblTitle.Tag = "1";
        }

        public Gastroscopy_Form(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _parent = parent;
            _docId = docId;
        }

        public Gastroscopy_Form(int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Gastroscopy_EditInsert", 0, docId, UtilitySystem.Sys_UserID);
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

        public Gastroscopy_Form(Medical_Record_GI frmMedicalRecordGI)
        {
            this.frmMedicalRecordGI = frmMedicalRecordGI;
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.CadetBlue; //Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.Azure; //Color.FromArgb(255, 255, 255);  // #82DCD4
                panelTop.Angle = 260f;

                // panelBody
                panelBody.Color1 = Color.Azure;
                panelBody.Color2 = Color.CadetBlue;
                panelBody.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Gastroscopy_Form_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Customize_Theme();
            Default_Load();
            if (_docId > 0)
            {
                Load_Entry(_docId);
            }
            else
            {
                btnAdd_Click(sender, e);
            }
            _skip = false;
        }

        private void Default_Load() 
        {
            _skip = true;
            this.cboEndoscopist.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Endoscopist,0)<>0 Order By Person_Name", 0);
            this.cboEndoscopist.ValueMember = "Person_ID";
            this.cboEndoscopist.DisplayMember = "Person_Name";

            this.cboAssistant.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Assistant,0)<>0 Order By Person_Name", 0);
            this.cboAssistant.ValueMember = "Person_ID";
            this.cboAssistant.DisplayMember = "Person_Name";

            this.cboOesophagusType.DataSource = UtilitySql.GetDataTable("Select OesophagusTypeID, Name From (Select 0 As OesophagusTypeID, '' As Name, 0 As SortNo Union All Select OesophagusTypeID, Name, SortNo From Oesophagus_Type Where IsNull(Active,0)<>0)Tmp Order By SortNo, Name", 0);
            this.cboOesophagusType.ValueMember = "OesophagusTypeID";
            this.cboOesophagusType.DisplayMember = "Name";

            this.cboOesophagusSubType.DataSource = UtilitySql.GetDataTable("Select OesophagusTypeDetID, Name From (Select 0 As OesophagusTypeDetID, '' As Name, 0 As SortNo Union All Select OesophagusTypeDetID, Name, SortNo From Oesophagus_Type_Det Where IsNull(Active,0)<>0)Tmp Order By SortNo, Name", 0);
            this.cboOesophagusSubType.ValueMember = "OesophagusTypeDetID";
            this.cboOesophagusSubType.DisplayMember = "Name";

            this.cboStomachType.DataSource = UtilitySql.GetDataTable("Select StomachTypeID, Name From (Select 0 As StomachTypeID, '' As Name, 0 As SortNo Union All Select StomachTypeID, Name, SortNo From Stomach_Type Where IsNull(Active,0)<>0)Tmp Order By SortNo, Name", 0);
            this.cboStomachType.ValueMember = "StomachTypeID";
            this.cboStomachType.DisplayMember = "Name";

            this.cboStomachSubType.DataSource = UtilitySql.GetDataTable("Select StomachTypeDetID, Name From (Select 0 As StomachTypeDetID, '' As Name, 0 As SortNo Union All Select StomachTypeDetID, Name, SortNo From Stomach_Type_Det Where IsNull(Active,0)<>0)Tmp Order By SortNo, Name", 0);
            this.cboStomachSubType.ValueMember = "StomachTypeDetID";
            this.cboStomachSubType.DisplayMember = "Name";

            this.cboDuodenumType.DataSource = UtilitySql.GetDataTable("Select DuodenumTypeID, Name From (Select 0 As DuodenumTypeID, '' As Name, 0 As SortNo Union All Select DuodenumTypeID, Name, SortNo From Duodenum_Type Where IsNull(Active,0)<>0)Tmp Order By SortNo, Name", 0);
            this.cboDuodenumType.ValueMember = "DuodenumTypeID";
            this.cboDuodenumType.DisplayMember = "Name";

            this.cboDuodenumSubType.DataSource = UtilitySql.GetDataTable("Select DuodenumTypeDetID, Name From (Select 0 As DuodenumTypeDetID, '' As Name, 0 As SortNo Union All Select DuodenumTypeDetID, Name, SortNo From Duodenum_Type_Det Where IsNull(Active,0)<>0)Tmp Order By SortNo, Name", 0);
            this.cboDuodenumSubType.ValueMember = "DuodenumTypeDetID";
            this.cboDuodenumSubType.DisplayMember = "Name";

            UtilitySql.FillCombo(cboSuggest, "SuggestID", "SuggestName", "Select SuggestID, Name As SuggestName From Suggest Order By Name");

            dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp = new BindingSource();
            bsEntryTmp.DataSource = dtEntryTmp;

            Bind_Data();

            //btnUpDown_Click(null, null);
        }

        private void Bind_Data()
        {
            this.chkUpdated.DataBindings.Add("Checked", bsEntryTmp, "Updated", true);
            this.txtPatientID.DataBindings.Add("Text", bsEntryTmp, "PatientID", true);
            this.txtDocID.DataBindings.Add("Text", bsEntryTmp, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntryTmp, "DocNo", true);
            this.txtWard.DataBindings.Add("Text", bsEntryTmp, "WardName", true);
            this.dtpDocDT.DataBindings.Add("Value", bsEntryTmp, "DocTime", true);

            this.txtEndoscopist.DataBindings.Add("Text", bsEntryTmp, "Endoscopist", true);
            this.cboEndoscopist.DataBindings.Add("SelectedValue", bsEntryTmp, "EndoscopistID", true);
            this.txtAssistant.DataBindings.Add("Text", bsEntryTmp, "Assistant", true);
            this.cboAssistant.DataBindings.Add("SelectedValue", bsEntryTmp, "AssistantID", true);

            this.rdoDone.DataBindings.Add("checked", bsEntryTmp, "Done", true);
            this.rdoNotDone.DataBindings.Add("checked", bsEntryTmp, "Not_Done", true);
            this.chkAntrum.DataBindings.Add("checked", bsEntryTmp, "Antrum", true);
            this.chkBody.DataBindings.Add("checked", bsEntryTmp, "Body", true);
            this.rdoPositive.DataBindings.Add("checked", bsEntryTmp, "Positive", true);
            this.rdoNegative.DataBindings.Add("checked", bsEntryTmp, "Negative", true);

            this.rtxtIndication.DataBindings.Add("Text", bsEntryTmp, "Indication", true);
            this.chkMidazolam.DataBindings.Add("checked", bsEntryTmp, "Inj_Midazolam", true);
            this.chkFentanyl.DataBindings.Add("checked", bsEntryTmp, "Inj_Fentanyl", true);
            this.chkPropofol.DataBindings.Add("checked", bsEntryTmp, "IV_Propofol", true);
            this.chkLocalSpray.DataBindings.Add("checked", bsEntryTmp, "Local_Spray", true);
            this.chkOther.DataBindings.Add("checked", bsEntryTmp, "PreMed_Other", true);
            this.txtOther.DataBindings.Add("Text", bsEntryTmp, "PreMed_Other_Desp", true);

            this.rtxtConsent.DataBindings.Add("Text", bsEntryTmp, "Consent", true);
            this.rtxtProcedure.DataBindings.Add("Text", bsEntryTmp, "Procedures", true);

            this.cboOesophagusType.DataBindings.Add("SelectedValue", bsEntryTmp, "OesophagusTypeID", true);
            this.cboOesophagusSubType.DataBindings.Add("SelectedValue", bsEntryTmp, "OesophagusTypeDetID", true);
            this.rtxtOesophagus.DataBindings.Add("Text", bsEntryTmp, "Oesophagus", true);

            this.cboStomachType.DataBindings.Add("SelectedValue", bsEntryTmp, "StomachTypeID", true);
            this.cboStomachSubType.DataBindings.Add("SelectedValue", bsEntryTmp, "StomachTypeDetID", true);
            this.rtxtStomach.DataBindings.Add("Text", bsEntryTmp, "Stomach", true);

            this.cboDuodenumType.DataBindings.Add("SelectedValue", bsEntryTmp, "DuodenumTypeID", true);
            this.cboDuodenumSubType.DataBindings.Add("SelectedValue", bsEntryTmp, "DuodenumTypeDetID", true);
            this.rtxtDuodenum.DataBindings.Add("Text", bsEntryTmp, "Duodenum", true);

            this.txtFindingOther.DataBindings.Add("Text", bsEntryTmp, "Finding_Other", true);

            this.rtxtDiagnosis.DataBindings.Add("Text", bsEntryTmp, "Diagnosis", true);
            this.txtBiopsiesSite.DataBindings.Add("Text", bsEntryTmp, "Biopsy_Desp", true);
            this.rtxtTherapeuticProcedure.DataBindings.Add("Text", bsEntryTmp, "Therapeutic_Procedure", true);
            this.txtComplication.DataBindings.Add("Text", bsEntryTmp, "Complication", true);
            this.rtxtFollowup.DataBindings.Add("Text", bsEntryTmp, "Follow_Up", true);
        }

        private void Reload_Data()
        {
            dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_Tmp Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;
            if (this.txtDocID.Text != "")
            {
                LoadImagesFromDatabase();
            }

            if (dtEntryTmp.Rows.Count == 0)
            {
                panelBody.Enabled = false;
            }
            else
            {
                panelBody.Enabled = true;
            }
        }

        private void LoadImagesFromDatabase()
        {
            // 1. Initialize components
            ImageList myImageList = new ImageList();
            myImageList.ImageSize = new Size(64, 64); // Customize size
            myImageList.ColorDepth = ColorDepth.Depth32Bit;

            lstPhoto.Items.Clear();

            lstPhoto.LargeImageList = myImageList;
            lstPhoto.View = View.LargeIcon;

            // 2. Fetch from Database
            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, Description, Photo FROM PD_Photo_Gastroscopy_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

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

                        string strFCount = UtilitySql.fExecSql("Select Count(*) From PD_Photo_Gastroscopy_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID);
                        this.lbFileCount.Text = strFCount + " file(s) selected.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading images: " + ex.Message);
                    }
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

                    fileSr = lstPhoto.Items.Count;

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
            //UtilitySql.ExecSql("Delete From PD_Photo_Gastroscopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            string connectionString = UtilitySql.Sql_CnnStr;
            // The query returns the new ID of the inserted row
            string query = "INSERT INTO PD_Photo_Gastroscopy_Tmp (DocID, DocTypeID, DocDate, DocNo, ConsultID, PatientID, " +
                        " PhotoSr, Description, Photo, MultiSelected, MainSelected, UserID, Updated) " +
                        " VALUES (@DocID, @DocTypeID, @DocDate, @DocNo, @ConsultID, @PatientID, " +
                        " @PhotoSr, @Description, @Photo, @MultiSelected, @MainSelected, @UserID, @Updated)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                    command.Parameters.AddWithValue("@DocTypeID", 100);
                    command.Parameters.AddWithValue("@DocDate", this.dtpDocDT.Value.ToString("dd-MMM-yyyy"));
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }

            int vNewID = 0;

            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.vTID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_Photo_Gastroscopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_Gastroscopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_Gastroscopy_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, DocDate, DocTime, PatientID, UserID, Updated) " +
                            " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 100, " + vNewID + ", '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_Gastroscopy_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Gastroscopy_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bsEntryTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM PD_Gastroscopy_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

                string docId = this.txtDocID.Text;
                if (string.IsNullOrEmpty(docId) && bsEntryTmp.Current is DataRowView row)
                {
                    docId = row["DocID"].ToString();
                }

                UtilitySql.AppendProcedure("PD_Gastroscopy_Confirm", 0, docId, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) as return1 From PD_Gastroscopy Where DocID = " + this.txtDocID.Text)) == 0)
            {
                MessageBox.Show("You need to fill complete data and save this entry first!", "Need To Confirm", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            UtilitySql.AppendProcedure("PD_Gastroscopy_Print", this.txtDocID.Text, UtilitySystem.Sys_UserID);

            EMR_Win.Reports.Report_Viewer rptPrint = new EMR_Win.Reports.Report_Viewer("PD_Gastroscopy_Print");
            rptPrint.ShowDialog();
        }

        private void Gastroscopy_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void txtEndoscopist_DoubleClick(object sender, EventArgs e)
        {
            this.cboEndoscopist.Visible = true;
            this.cboEndoscopist.Focus();
            this.txtEndoscopist.Visible = false;
        }

        private void lbEndoscopist_DoubleClick(object sender, EventArgs e)
        {
            this.txtEndoscopist.Visible = true;
            this.txtEndoscopist.Focus();
            this.cboEndoscopist.Visible = false;
        }

        private void cboEndoscopist_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboEndoscopist.Text != "")
            {
                this.txtEndoscopist.Text = this.cboEndoscopist.Text;
            }
            this.txtEndoscopist.Visible = true;
            this.txtEndoscopist.Focus();
            this.cboEndoscopist.Visible = false;
        }

        private void txtAssistant_DoubleClick(object sender, EventArgs e)
        {
            this.cboAssistant.Visible = true;
            this.cboAssistant.Focus();
            this.txtAssistant.Visible = false;
        }

        private void lbAssistant_DoubleClick(object sender, EventArgs e)
        {
            this.txtAssistant.Visible = true;
            this.txtAssistant.Focus();
            this.cboAssistant.Visible = false;
        }

        private void cboAssistant_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboAssistant.Text != "")
            {
                this.txtAssistant.Text = this.cboAssistant.Text;
            }
            this.txtAssistant.Visible = true;
            this.txtAssistant.Focus();
            this.cboAssistant.Visible = false;
        }

        private void cboOesophagusType_SelectedValueChanged(object sender, EventArgs e)
        {
            string strOesophagusTypeID = "0";
            if ((this.cboOesophagusType.Text != "") && (this.cboOesophagusType.SelectedValue.ToString() != "System.Data.DataRowView"))
            {
                strOesophagusTypeID = this.cboOesophagusType.SelectedValue.ToString();
                strOesophagusTypeID = strOesophagusTypeID != "" ? strOesophagusTypeID : "0";

                this.cboOesophagusSubType.DataSource = UtilitySql.GetDataTable("Select OesophagusTypeDetID, Name From (Select 0 As OesophagusTypeDetID, '' As Name, 0 As SortNo Union All Select OesophagusTypeDetID, Name, SortNo From Oesophagus_Type_Det Where IsNull(Active,0)<>0 And OesophagusTypeID=" + strOesophagusTypeID + ")Tmp Order By SortNo, Name", 0);
                this.cboOesophagusSubType.ValueMember = "OesophagusTypeDetID";
                this.cboOesophagusSubType.DisplayMember = "Name";

                if (this.cboOesophagusType.Text != "")
                {
                    this.rtxtOesophagus.Text = this.cboOesophagusType.Text;
                }
            }
        }

        private void cboOesophagusSubType_SelectedValueChanged(object sender, EventArgs e)
        {
            string strOesophagusTypeDetID = "0";
            if ((this.cboOesophagusSubType.Text != "") && (this.cboOesophagusSubType.SelectedValue.ToString() != "System.Data.DataRowView"))
            {
                strOesophagusTypeDetID = this.cboOesophagusSubType.SelectedValue.ToString();
                strOesophagusTypeDetID = strOesophagusTypeDetID != "" ? strOesophagusTypeDetID : "0";
                string strDesp = UtilitySql.fExecSql("Select isnull(Description,'') From Oesophagus_Type_Det Where IsNull(Active,0)<>0 And OesophagusTypeDetID=" + strOesophagusTypeDetID);
                strDesp = strDesp != "" ? strDesp : this.cboOesophagusSubType.Text;
                if (strDesp != "")
                {
                    this.rtxtOesophagus.Text = strDesp;
                }
            }
        }

        private void cboStomachType_SelectedValueChanged(object sender, EventArgs e)
        {
            string strStomachTypeID = "0";
            if ((this.cboStomachType.Text != "") && (this.cboStomachType.SelectedValue.ToString() != "System.Data.DataRowView"))
            {
                strStomachTypeID = this.cboStomachType.SelectedValue.ToString();
                strStomachTypeID = strStomachTypeID != "" ? strStomachTypeID : "0";
            }

            this.cboStomachSubType.DataSource = UtilitySql.GetDataTable("Select StomachTypeDetID, Name From (Select 0 As StomachTypeDetID, '' As Name, 0 As SortNo Union All Select StomachTypeDetID, Name, SortNo From Stomach_Type_Det Where IsNull(Active,0)<>0 And StomachTypeID=" + strStomachTypeID + ")Tmp Order By SortNo, Name", 0);
            this.cboStomachSubType.ValueMember = "StomachTypeDetID";
            this.cboStomachSubType.DisplayMember = "Name";

            if (this.cboStomachType.Text != "")
            {
                this.rtxtStomach.Text = this.cboStomachType.Text;
            }
        }

        private void cboStomachSubType_SelectedValueChanged(object sender, EventArgs e)
        {
            string strStomachTypeDetID = "0";
            if ((this.cboStomachSubType.Text != "") && (this.cboStomachSubType.SelectedValue.ToString() != "System.Data.DataRowView"))
            {
                strStomachTypeDetID = this.cboStomachSubType.SelectedValue.ToString();
                strStomachTypeDetID = strStomachTypeDetID != "" ? strStomachTypeDetID : "0";
                string strDesp = UtilitySql.fExecSql("Select isnull(Description,'') From Stomach_Type_Det Where IsNull(Active,0)<>0 And StomachTypeDetID=" + strStomachTypeDetID);
                strDesp = strDesp != "" ? strDesp : this.cboStomachSubType.Text;
                if (strDesp != "")
                {
                    this.rtxtStomach.Text = strDesp;
                }
            }
        }

        private void cboDuodenumType_SelectedValueChanged(object sender, EventArgs e)
        {
            string strDuodenumTypeID = "0";
            if ((this.cboDuodenumType.Text != "") && (this.cboDuodenumType.SelectedValue.ToString() != "System.Data.DataRowView"))
            {
                strDuodenumTypeID = this.cboDuodenumType.SelectedValue.ToString();
                strDuodenumTypeID = strDuodenumTypeID != "" ? strDuodenumTypeID : "0";

                this.cboDuodenumSubType.DataSource = UtilitySql.GetDataTable("Select DuodenumTypeDetID, Name From (Select 0 As DuodenumTypeDetID, '' As Name, 0 As SortNo Union All Select DuodenumTypeDetID, Name, SortNo From Duodenum_Type_Det Where IsNull(Active,0)<>0 And DuodenumTypeID=" + strDuodenumTypeID + ")Tmp Order By SortNo, Name", 0);
                this.cboDuodenumSubType.ValueMember = "DuodenumTypeDetID";
                this.cboDuodenumSubType.DisplayMember = "Name";

                if (this.cboDuodenumType.Text != "")
                {
                    this.rtxtDuodenum.Text = this.cboDuodenumType.Text;
                }
            }
        }

        private void cboDuodenumSubType_SelectedValueChanged(object sender, EventArgs e)
        {
            string strDuodenumTypeDetID = "0";
            if ((this.cboDuodenumSubType.Text != "") && (this.cboDuodenumSubType.SelectedValue.ToString() != "System.Data.DataRowView"))
            {
                strDuodenumTypeDetID = this.cboDuodenumSubType.SelectedValue.ToString();
                strDuodenumTypeDetID = strDuodenumTypeDetID != "" ? strDuodenumTypeDetID : "0";
                string strDesp = UtilitySql.fExecSql("Select isnull(Description,'') From Duodenum_Type_Det Where IsNull(Active,0)<>0 And DuodenumTypeDetID=" + strDuodenumTypeDetID);
                strDesp = strDesp != "" ? strDesp : this.cboDuodenumSubType.Text;
                if (strDesp != "")
                {
                    this.rtxtDuodenum.Text = strDesp;
                }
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
                this.splitContainerBody.SplitterDistance = 0;
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\up-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "1";
                this.splitContainerBody.SplitterDistance = 145;
            }
        }

        private void lstPhoto_MouseClick(object sender, MouseEventArgs e)
        {
            if (lstPhoto.SelectedIndices.Count > 0)
            {
                int iPhotoIndex = lstPhoto.SelectedIndices[0];
                int iDocID = this.txtDocID.Text != "" ? Convert.ToInt32(this.txtDocID.Text) : 0;
                int iDocTypeID = 100;
                Form frmPopup = new Photo_Viewer(iDocID, iDocTypeID, iPhotoIndex);
                frmPopup.ShowDialog();
            }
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

                btnAdd_Click(sender, e);
            }
        }

        private void Gastroscopy_Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void rtxtFollowup_DoubleClick(object sender, EventArgs e)
        {
            this.cboSuggest.Visible = true;
            this.cboSuggest.Focus();
            this.rtxtFollowup.Visible = false;
        }

        private void cboSuggest_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_skip) { return; }
            if (this.cboSuggest.Text != "")
            {
                this.rtxtFollowup.Text += UtilitySql.fExecSql("Select Description From Suggest Where SuggestID=" + cboSuggest.SelectedValue.ToString());
            }
            this.rtxtFollowup.Visible = true;
            this.rtxtFollowup.Focus();
            this.cboSuggest.Visible = false;
        }

        private void lblSuggest_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to clear this suggest?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                this.rtxtFollowup.Text = null;
            }
        }
    }
}
