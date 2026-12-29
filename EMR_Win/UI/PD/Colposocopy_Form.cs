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
    public partial class Colposocopy_Form : Form
    {
        int _docId;
        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;
        private Medical_Record_GI frmMedicalRecordGI;

        public Colposocopy_Form()
        {
            InitializeComponent();
        }

        public Colposocopy_Form(Medical_Record_GI frmMedicalRecordGI)
        {
            InitializeComponent();
            this.frmMedicalRecordGI = frmMedicalRecordGI;
        }

        public Colposocopy_Form(int docId)
        {
            InitializeComponent();
            _docId = docId;
            Load_Entry(_docId);
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Colposcopy_EditInsert", 0, docId, UtilitySystem.Sys_UserID);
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void Colposocopy_Form_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Customize_Theme();
            Default_Load();
            Bind_Data();
            Reload_Data();
        }

        private void Default_Load()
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
        }

        private void Bind_Data()
        {
            // Header / Hidden fields
            this.txtDocID.DataBindings.Add("Text", bsEntryTmp, "DocID", true);
            this.txtPatientID.DataBindings.Add("Text", bsEntryTmp, "PatientID", true);
            this.chkUpdated.DataBindings.Add("Checked", bsEntryTmp, "Updated", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntryTmp, "DocNo", true);
            this.txtWard.DataBindings.Add("Text", bsEntryTmp, "WardName", true);
            this.dtpDocDT.DataBindings.Add("Value", bsEntryTmp, "DocDate", true);
            this.txtEndoscopist.DataBindings.Add("Text", bsEntryTmp, "Endoscopist", true);
            this.cboEndoscopist.DataBindings.Add("SelectedValue", bsEntryTmp, "EndoscopistID", true);
            this.txtAssistant.DataBindings.Add("Text", bsEntryTmp, "Assistant", true);
            this.cboAssistant.DataBindings.Add("SelectedValue", bsEntryTmp, "AssistantID", true);

            // Consent, Preparation, Procedure
            this.richTextBoxColpConsent.DataBindings.Add("Text", bsEntryTmp, "Consent", true);
            this.richTextBoxColpPreparation.DataBindings.Add("Text", bsEntryTmp, "Preparation", true);
            this.richTextBoxColpProcedure.DataBindings.Add("Text", bsEntryTmp, "Procedure", true);

            // Findings
            this.optColpCervix_Sat.DataBindings.Add("Checked", bsEntryTmp, "Cervix_Sat", true);
            this.optColpCervix_Nonsat.DataBindings.Add("Checked", bsEntryTmp, "Cervix_NonSat", true);
            this.txtColpCervix_Desp.DataBindings.Add("Text", bsEntryTmp, "Cervix_Desp", true);
            this.txtColpVaginal_Wall.DataBindings.Add("Text", bsEntryTmp, "Vaginal_Wall", true);
            this.txtColpOthers.DataBindings.Add("Text", bsEntryTmp, "Others", true);
            this.txtColpDiagnosis.DataBindings.Add("Text", bsEntryTmp, "DIAGNOSIS", true);
            this.txtColpComments.DataBindings.Add("Text", bsEntryTmp, "COMMENTS", true);
            this.txtColpInstrument.DataBindings.Add("Text", bsEntryTmp, "Instrument", true);
            this.txtColpIndication.DataBindings.Add("Text", bsEntryTmp, "Indication", true);

            // Anaesthesia
            this.chkColpNA.DataBindings.Add("Checked", bsEntryTmp, "Anae_NA", true);
            this.chkColpLocal.DataBindings.Add("Checked", bsEntryTmp, "Anae_Local", true);
            this.chkColpSpinal.DataBindings.Add("Checked", bsEntryTmp, "Anae_Spinal", true);
            this.chkColpSedation.DataBindings.Add("Checked", bsEntryTmp, "Anae_Sedation", true);
            this.chkColpGA.DataBindings.Add("Checked", bsEntryTmp, "Anae_GA", true);
            this.chkColpOthers.DataBindings.Add("Checked", bsEntryTmp, "Anae_Others", true);

            // Intervention
            this.optColpBiopsy_YES.DataBindings.Add("Checked", bsEntryTmp, "Biopsy_YES", true);
            this.optColpBiopsy_NO.DataBindings.Add("Checked", bsEntryTmp, "Biopsy_NO", true);
            this.optColpLLETZ_YES.DataBindings.Add("Checked", bsEntryTmp, "LLETZ_YES", true);
            this.optColpLLETX_NO.DataBindings.Add("Checked", bsEntryTmp, "LLETZ_NO", true);
            this.optColpTissue_HPE_YES.DataBindings.Add("Checked", bsEntryTmp, "HPE_YES", true);
            this.optColpTissue_HPE_NO.DataBindings.Add("Checked", bsEntryTmp, "HPE_NO", true);
            this.txtColpAdditional_Procedure.DataBindings.Add("Text", bsEntryTmp, "Additional_Procedure", true);
            this.txtColpFollow_Up.DataBindings.Add("Text", bsEntryTmp, "Follow_Up", true);
        }

        private void Reload_Data()
        {
            dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;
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

            UtilitySql.ExecSql("Delete From PD_Photo_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_Colposcopy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            lstPhoto.Items.Clear();

            UtilitySql.ExecSql("Insert Into PD_Colposcopy_Tmp (DeptID, BranchID, DocID, DocNo, DocDate, DocTime, PatientID, UserID, Updated) " +
                            " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", 'CP-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bsEntryTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM PD_Colposcopy_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

                UtilitySql.AppendProcedure("PD_Colposcopy_Confirm", 0, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();
                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Colposocopy_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void LoadImagesFromDatabase()
        {
            lstPhoto.Items.Clear();

            ImageList myImageList = new ImageList();
            myImageList.ImageSize = new Size(64, 64);
            myImageList.ColorDepth = ColorDepth.Depth32Bit;

            lstPhoto.LargeImageList = myImageList;
            lstPhoto.View = View.LargeIcon;

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, Description, Photo FROM PD_Photo_Colposcopy_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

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
                    command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                    command.Parameters.AddWithValue("@DocTypeID", 102); // Colposcopy DocTypeID အတိုင်း ပြန်ညှိပါ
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
                    return Convert.ToInt32(command.ExecuteScalar());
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
                int iDocID = this.txtDocID.Text != "" ? Convert.ToInt32(this.txtDocID.Text) : 0;
                int iDocTypeID = 102; // Colposcopy DocTypeID အတိုင်း ပြန်ညှိပါ
                Form frmPopup = new Photo_Viewer(iDocID, iDocTypeID, iPhotoIndex);
                frmPopup.ShowDialog();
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
    }
}
