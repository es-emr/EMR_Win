using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI.PD
{
    public partial class Colposcopy_Form : Form
    {
        // Colposcopy အတွက် DB ထဲ သတ်မှတ်ထားတဲ့ DocTypeID အမှန်အတိုင်း ပြန်စစ်ထည့်ပါ
        private const int DocTypeID = 59;

        Medical_Record_Document _parent;
        int _docId;
        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;
        private Medical_Record_GI frmMedicalRecordGI;
        private bool _isLoading = false;
        private bool _isDirty = false;

        public Colposcopy_Form()
        {
            InitializeComponent();
            lblTitle.Tag = "1";
        }

        public Colposcopy_Form(Medical_Record_GI frmMedicalRecordGI)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            this.frmMedicalRecordGI = frmMedicalRecordGI;
        }

        public Colposcopy_Form(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _parent = parent;
            _docId = docId;
        }

        public Colposcopy_Form(int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Colposcopy_EditInsert", 0, docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        public void Customize_Theme()
        {
            try
            {
                panelTop.Color1 = Color.CadetBlue;
                panelTop.Color2 = Color.Azure;
                panelTop.Angle = 260f;

                gradientPanelBody.Color1 = Color.Azure;
                gradientPanelBody.Color2 = Color.CadetBlue;
                gradientPanelBody.Angle = 90f;

                foreach (Control ctrl in gradientPanelBody.Controls)
                {
                    if (ctrl is Label)
                    {
                        ctrl.BackColor = Color.Transparent;
                    }
                    else if (ctrl is RadioButton)
                    {
                        RadioButton rb = (RadioButton)ctrl;
                        rb.UseVisualStyleBackColor = false;
                        rb.BackColor = Color.Transparent;
                    }
                    else if (ctrl is CheckBox)
                    {
                        CheckBox chk = (CheckBox)ctrl;
                        chk.UseVisualStyleBackColor = false;
                        chk.BackColor = Color.Transparent;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void Colposcopy_Form_Load(object sender, EventArgs e)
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
                CreateNewEntry(false);
            }
        }

        private void Default_Load()
        {
            _isLoading = true;
            try
            {
                this.cboEndoscopist.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Endoscopist,0)<>0 Order By Person_Name", 0);
                this.cboEndoscopist.ValueMember = "Person_ID";
                this.cboEndoscopist.DisplayMember = "Person_Name";

                this.cboAssistant.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Assistant,0)<>0 Order By Person_Name", 0);
                this.cboAssistant.ValueMember = "Person_ID";
                this.cboAssistant.DisplayMember = "Person_Name";

                dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                bsEntryTmp = new BindingSource();
                bsEntryTmp.DataSource = dtEntryTmp;

                Bind_Data();
            }
            finally
            {
                _isLoading = false;
            }
        }

        private int GetCurrentInt(string columnName)
        {
            DataRowView drv = bsEntryTmp != null ? bsEntryTmp.Current as DataRowView : null;
            if (drv != null && drv[columnName] != DBNull.Value)
            {
                return Convert.ToInt32(drv[columnName]);
            }
            return 0;
        }

        private void Bind_Data()
        {
            // Header / Hidden fields
            this.txtDocID.DataBindings.Add("Text", bsEntryTmp, "DocID", true);
            this.txtPatientID.DataBindings.Add("Text", bsEntryTmp, "PatientID", true);
            this.chkUpdated.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Updated", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.txtDocNo.DataBindings.Add("Text", bsEntryTmp, "DocNo", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtWard.DataBindings.Add("Text", bsEntryTmp, "WardName", true, DataSourceUpdateMode.OnPropertyChanged);
            this.dtpDocDT.DataBindings.Add(new Binding("Value", bsEntryTmp, "DocDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Now));
            this.txtEndoscopist.DataBindings.Add("Text", bsEntryTmp, "Endoscopist", true, DataSourceUpdateMode.OnPropertyChanged);
            this.cboEndoscopist.DataBindings.Add("SelectedValue", bsEntryTmp, "EndoscopistID", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtAssistant.DataBindings.Add("Text", bsEntryTmp, "Assistant", true, DataSourceUpdateMode.OnPropertyChanged);
            this.cboAssistant.DataBindings.Add("SelectedValue", bsEntryTmp, "AssistantID", true, DataSourceUpdateMode.OnPropertyChanged);

            // Consent, Preparation, Procedure
            this.richTextBoxColpConsent.DataBindings.Add("Text", bsEntryTmp, "Consent", true, DataSourceUpdateMode.OnPropertyChanged);
            this.richTextBoxColpPreparation.DataBindings.Add("Text", bsEntryTmp, "Preparation", true, DataSourceUpdateMode.OnPropertyChanged);
            this.richTextBoxColpProcedure.DataBindings.Add("Text", bsEntryTmp, "Procedure", true, DataSourceUpdateMode.OnPropertyChanged);

            // Findings
            this.optColpCervix_Sat.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Cervix_Sat", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optColpCervix_Nonsat.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Cervix_NonSat", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.txtColpCervix_Desp.DataBindings.Add("Text", bsEntryTmp, "Cervix_Desp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpVaginal_Wall.DataBindings.Add("Text", bsEntryTmp, "Vaginal_Wall", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpOthers.DataBindings.Add("Text", bsEntryTmp, "Others", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpDiagnosis.DataBindings.Add("Text", bsEntryTmp, "DIAGNOSIS", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpComments.DataBindings.Add("Text", bsEntryTmp, "COMMENTS", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpInstrument.DataBindings.Add("Text", bsEntryTmp, "Instrument", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpIndication.DataBindings.Add("Text", bsEntryTmp, "Indication", true, DataSourceUpdateMode.OnPropertyChanged);

            // Anaesthesia
            this.chkColpNA.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Anae_NA", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.chkColpLocal.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Anae_Local", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.chkColpSpinal.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Anae_Spinal", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.chkColpSedation.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Anae_Sedation", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.chkColpGA.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Anae_GA", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.chkColpOthers.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Anae_Others", true, DataSourceUpdateMode.OnPropertyChanged, false));

            // Intervention
            this.optColpBiopsy_YES.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Biopsy_YES", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optColpBiopsy_NO.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Biopsy_NO", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optColpLLETZ_YES.DataBindings.Add(new Binding("Checked", bsEntryTmp, "LLETZ_YES", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optColpLLETX_NO.DataBindings.Add(new Binding("Checked", bsEntryTmp, "LLETZ_NO", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optColpTissue_HPE_YES.DataBindings.Add(new Binding("Checked", bsEntryTmp, "HPE_YES", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optColpTissue_HPE_NO.DataBindings.Add(new Binding("Checked", bsEntryTmp, "HPE_NO", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.txtColpAdditional_Procedure.DataBindings.Add("Text", bsEntryTmp, "Additional_Procedure", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtColpFollow_Up.DataBindings.Add("Text", bsEntryTmp, "Follow_Up", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void DtEntryTmp_ColumnChanged(object sender, DataColumnChangeEventArgs e)
        {
            if (_isLoading) return;
            if (e.Column.ColumnName == "Updated") return;

            _isDirty = true;
            if (e.Row.Table.Columns.Contains("Updated"))
            {
                e.Row["Updated"] = true;
            }
        }

        private void Reload_Data()
        {
            _isLoading = true;
            try
            {
                if (dtEntryTmp != null)
                {
                    dtEntryTmp.ColumnChanged -= DtEntryTmp_ColumnChanged;
                }

                dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                if (dtEntryTmp != null)
                {
                    dtEntryTmp.ColumnChanged += DtEntryTmp_ColumnChanged;
                }

                if (bsEntryTmp == null)
                {
                    bsEntryTmp = new BindingSource();
                }
                bsEntryTmp.DataSource = dtEntryTmp;
                _isDirty = false;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CreateNewEntry(true);
        }

        private void CreateNewEntry(bool askToSave)
        {
            if (askToSave && bsEntryTmp != null && bsEntryTmp.Count > 0 && _isDirty)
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
            _docId = vNewID;

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_Photo_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            lstPhoto.Items.Clear();

            string defaultConsent = "Informed consent was obtained from the patient. The patient understood, read and signed the consent form after being explained by \nthe medical officer about the benefits and risks of the procedure.";
            string defaultPreparation = "Vital signs are monitored (Temp, BP, PR, SPO2) and the necessary preparations were done.";
            string defaultProcedure = "The patient was placed in the lithotomy position, cleaned and draped. The appropriate speculum was inserted into the vagina and cervix \nwas clearly seen under visualization. Acetic Acid (5%) was applied for one minute and observed. Then Lugol's iodine solution was \napplied and observed.";

            string sqlInsert =
                "Insert Into PD_Colposcopy_Tmp (" +
                "DeptID, BranchID, ConsultID, DocID, DocTypeID, DocNo, DocDate, DocTime, PatientID, " +
                "Consent, Preparation, [Procedure], " +
                "Cervix_Sat, Cervix_NonSat, Anae_NA, Anae_Local, Anae_Spinal, Anae_Sedation, Anae_GA, Anae_Others, " +
                "Biopsy_YES, Biopsy_NO, LLETZ_YES, LLETZ_NO, HPE_YES, HPE_NO, " +
                "CreateUser, CreateDT, UserID, Updated) " +
                "Values (" +
                UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 0, " + vNewID + ", " + DocTypeID + ", '" + vDocNo + "', " +
                "cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " +
                "N'" + defaultConsent.Replace("'", "''") + "', " +
                "N'" + defaultPreparation.Replace("'", "''") + "', " +
                "N'" + defaultProcedure.Replace("'", "''") + "', " +
                "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, " +
                UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_UserID + ", 0)";

            UtilitySql.ExecSql(sqlInsert);

            UtilitySql.ExecSql("Update PD_Colposcopy_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Colposcopy_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();

                DataRowView drv = bsEntryTmp != null ? bsEntryTmp.Current as DataRowView : null;
                if (drv == null)
                {
                    MessageBox.Show("No record to save.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int docId = GetCurrentInt("DocID");
                int consultId = GetCurrentInt("ConsultID");
                if (docId <= 0)
                {
                    MessageBox.Show("DocID is empty.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _isLoading = true;
                try
                {
                    drv["Endoscopist"] = this.txtEndoscopist.Text;
                    drv["Assistant"] = this.txtAssistant.Text;
                    drv["Updated"] = false;
                    bsEntryTmp.EndEdit();
                }
                finally
                {
                    _isLoading = false;
                }

                UtilitySql.SaveData("SELECT * FROM PD_Colposcopy_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

                UtilitySql.AppendProcedure("PD_Colposcopy_Confirm", consultId, docId, UtilitySystem.Sys_UserID);

                Reload_Data();

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }

                this.Invalidate();
                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Colposcopy_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsEntryTmp != null) && (bsEntryTmp.Count > 0) && _isDirty)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void LoadImagesFromDatabase()
        {
            int docId = GetCurrentInt("DocID");
            if (docId <= 0) return;

            lstPhoto.Items.Clear();

            ImageList myImageList = new ImageList();
            myImageList.ImageSize = new Size(64, 64);
            myImageList.ColorDepth = ColorDepth.Depth32Bit;

            lstPhoto.LargeImageList = myImageList;
            lstPhoto.View = View.LargeIcon;

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, Description, Photo FROM PD_Photo_Colposcopy_Tmp WHERE DocID=@DocID AND UserID=@UserID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocID", docId);
                    command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);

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
                                    {
                                        Image img = Image.FromStream(ms);
                                        myImageList.Images.Add(img);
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
                }
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (GetCurrentInt("DocID") > 0)
            {
                LoadImagesFromDatabase();
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            int docId = GetCurrentInt("DocID");
            if (docId <= 0)
            {
                MessageBox.Show("Please add or select a record first.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                            int newId = SaveImageToDatabase(fileSr, fileName, imageBytes);

                            using (MemoryStream ms = new MemoryStream(imageBytes))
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

                    if (successCount > 0)
                    {
                        MessageBox.Show($"{successCount} photo(s) saved and added successfully!");
                    }
                }
            }
        }

        private int SaveImageToDatabase(int fileSr, string fileName, byte[] imageBytes)
        {
            int docId = GetCurrentInt("DocID");
            int consultId = GetCurrentInt("ConsultID");
            int patientId = GetCurrentInt("PatientID");

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "INSERT INTO PD_Photo_Colposcopy_Tmp (DocID, DocTypeID, DocDate, DocNo, ConsultID, PatientID, " +
                        " PhotoSr, Description, Photo, MultiSelected, MainSelected, UserID, Updated) " +
                        " VALUES (@DocID, @DocTypeID, @DocDate, @DocNo, @ConsultID, @PatientID, " +
                        " @PhotoSr, @Description, @Photo, @MultiSelected, @MainSelected, @UserID, @Updated); " +
                        " SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocID", docId);
                    command.Parameters.AddWithValue("@DocTypeID", DocTypeID);
                    command.Parameters.AddWithValue("@DocDate", this.dtpDocDT.Value.ToString("dd-MMM-yyyy"));
                    command.Parameters.AddWithValue("@DocNo", this.txtDocNo.Text);
                    command.Parameters.AddWithValue("@ConsultID", consultId);
                    command.Parameters.AddWithValue("@PatientID", patientId);
                    command.Parameters.AddWithValue("@PhotoSr", fileSr);
                    command.Parameters.AddWithValue("@Description", fileName);
                    command.Parameters.AddWithValue("@Photo", imageBytes);
                    command.Parameters.AddWithValue("@MultiSelected", 1);
                    command.Parameters.AddWithValue("@MainSelected", 0);
                    command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                    command.Parameters.AddWithValue("@Updated", 1);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : fileSr;
                }
            }
        }

        private void lbEndoscopist_Click(object sender, EventArgs e)
        {
            this.cboEndoscopist.Visible = !this.cboEndoscopist.Visible;
            this.txtEndoscopist.Visible = !this.cboEndoscopist.Visible;
        }

        private void cboEndoscopist_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_isLoading || !this.cboEndoscopist.Visible) return;

            if (this.cboEndoscopist.Text != "")
            {
                this.txtEndoscopist.Text = this.cboEndoscopist.Text;
            }
            this.txtEndoscopist.Visible = true;
            this.txtEndoscopist.Focus();
            this.cboEndoscopist.Visible = false;
        }

        private void cboAssistant_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_isLoading || !this.cboAssistant.Visible) return;

            if (this.cboAssistant.Text != "")
            {
                this.txtAssistant.Text = this.cboAssistant.Text;
            }
            this.txtAssistant.Visible = true;
            this.txtAssistant.Focus();
            this.cboAssistant.Visible = false;
        }

        private void txtEndoscopist_DoubleClick(object sender, EventArgs e)
        {
            this.cboEndoscopist.Visible = true;
            this.cboEndoscopist.Focus();
            this.txtEndoscopist.Visible = false;
        }

        private void txtAssistant_DoubleClick(object sender, EventArgs e)
        {
            this.cboAssistant.Visible = true;
            this.cboAssistant.Focus();
            this.txtAssistant.Visible = false;
        }

        private void lstPhoto_MouseClick(object sender, MouseEventArgs e)
        {
            if (lstPhoto.SelectedIndices.Count > 0)
            {
                int iPhotoIndex = lstPhoto.SelectedIndices[0];
                int iDocID = GetCurrentInt("DocID");
                Form frmPopup = new Photo_Viewer(iDocID, DocTypeID, iPhotoIndex);
                frmPopup.ShowDialog();
            }
        }

        private void btnUpDown_Click(object sender, EventArgs e)
        {
            string vImgPath = "";
            if (this.btnUpDown.Tag != null && this.btnUpDown.Tag.ToString() == "1")
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\down-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "2";
                this.splitContainerBody.SplitterDistance = 50;
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\up-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "1";
                this.splitContainerBody.SplitterDistance = 145;
            }
        }

        private void lblTitle_DoubleClick(object sender, EventArgs e)
        {
            if (lblTitle.Text.Length <= 3) return;

            if (lblTitle.Tag != null && lblTitle.Tag.ToString() == "1")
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

        private void Colposcopy_Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int docId = GetCurrentInt("DocID");
            if (docId > 0)
            {
                if (MessageBox.Show("Are you sure to remove this entry?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.AppendProcedure("PD_Colposcopy_Delete", docId, UtilitySystem.Sys_UserID);

                    if (dtEntryTmp != null)
                    {
                        dtEntryTmp.Clear();
                    }

                    if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                    {
                        _parent.Fill_Tree();
                    }

                    CreateNewEntry(false);
                }
            }
            else
            {
                MessageBox.Show("Pls select entry first!");
            }
        }

        private void optColpCervix_Nonsat_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}