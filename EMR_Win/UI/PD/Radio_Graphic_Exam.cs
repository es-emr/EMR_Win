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
using System.Data.SqlClient;

namespace EMR_Win.UI.PD
{
    public partial class Radiographic_Exam : Form
    {
        Medical_Record_Document _parent;
        int _docId;
        DataTable dtEntry;
        BindingSource bsEntry;
        private Chart chartExams;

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

        public Radiographic_Exam()
        {
            InitializeComponent();
            Initialize_Chart();
        }

        public Radiographic_Exam(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            Initialize_Chart();
            _parent = parent;
            _docId = docId;
        }

        public Radiographic_Exam(int docId)
        {
            InitializeComponent();
            Initialize_Chart();
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Radiographic_Exam_EditInsert", docId, UtilitySystem.Sys_UserID);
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
                this.splitContainerBody.SplitterDistance = 170;
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\up-arrow-2.png";
                this.btnUpDown.BackgroundImage = new Bitmap(vImgPath);
                this.btnUpDown.Tag = "1";
                this.splitContainerBody.SplitterDistance = 270;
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
                    command.Parameters.AddWithValue("@DocTypeID", 74);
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

        private void Radiographic_Exam_Load(object sender, EventArgs e)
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

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Radiographic_Exam_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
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
            this.txtAccessionNo.DataBindings.Add("Text", bsEntry, "BedNo", true);
            this.txtDoctorID.DataBindings.Add("Text", bsEntry, "DoctorID", true);
            this.cboPhysician.DataBindings.Add("SelectedValue", bsEntry, "Physician", true);
            this.txtUserID.DataBindings.Add("Text", bsEntry, "UserID", true);
            this.chkUpdated.DataBindings.Add("Checked", bsEntry, "Updated", true);

            this.txtProcedure.DataBindings.Add("Text", bsEntry, "Procedure", true);
            this.txtAdditionalProcedure.DataBindings.Add("Text", bsEntry, "Additional_Procedure", true);
            this.txtComment.DataBindings.Add("Text", bsEntry, "Comment", true);
            this.txtRemark.DataBindings.Add("Text", bsEntry, "Remark", true);

            // Chest
            this.chkChestAP.DataBindings.Add("Checked", bsEntry, "Chest_AP", true);
            this.txtChestAPDesp.DataBindings.Add("Text", bsEntry, "Chest_AP_Desp", true);
            this.chkChestPA.DataBindings.Add("Checked", bsEntry, "Chest_PA", true);
            this.txtChestPADesp.DataBindings.Add("Text", bsEntry, "Chest_PA_Desp", true);
            this.chkChestLateral.DataBindings.Add("Checked", bsEntry, "Chest_Lateral", true);
            this.txtChestLateralDesp.DataBindings.Add("Text", bsEntry, "Chest_Lateral_Desp", true);

            // Abdomen
            this.chkAbdomenKUB.DataBindings.Add("Checked", bsEntry, "Abdomen_KUB", true);
            this.txtAbdomenKUBDesp.DataBindings.Add("Text", bsEntry, "Abdomen_KUB_Desp", true);
            this.chkAbdomenGUD.DataBindings.Add("Checked", bsEntry, "Abdomen_GUD", true);
            this.txtAbdomenGUDDesp.DataBindings.Add("Text", bsEntry, "Abdomen_GUD_Desp", true);
            this.chkAbdomenLateral.DataBindings.Add("Checked", bsEntry, "Abdomen_Lateral", true);
            this.txtAbdomenLateralDesp.DataBindings.Add("Text", bsEntry, "Abdomen_Lateral_Desp", true);

            // Upper Limb
            this.chkFingerAP.DataBindings.Add("Checked", bsEntry, "Finger_AP", true);
            this.txtFingerAPDesp.DataBindings.Add("Text", bsEntry, "Finger_AP_Desp", true);
            this.chkFingerLateral.DataBindings.Add("Checked", bsEntry, "Finger_Lateral", true);
            this.txtFingerLateralDesp.DataBindings.Add("Text", bsEntry, "Finger_Lateral_Desp", true);
            this.chkHandAP.DataBindings.Add("Checked", bsEntry, "Hand_AP", true);
            this.txtHandAPDesp.DataBindings.Add("Text", bsEntry, "Hand_AP_Desp", true);
            this.chkHandOblique.DataBindings.Add("Checked", bsEntry, "Hand_Oblique", true);
            this.txtHandObliqueDesp.DataBindings.Add("Text", bsEntry, "Hand_Oblique_Desp", true);
            this.chkWristAP.DataBindings.Add("Checked", bsEntry, "Wrist_AP", true);
            this.txtWristAPDesp.DataBindings.Add("Text", bsEntry, "Wrist_AP_Desp", true);
            this.chkForearmAP.DataBindings.Add("Checked", bsEntry, "Forearm_AP", true);
            this.txtForearmAPDesp.DataBindings.Add("Text", bsEntry, "Forearm_AP_Desp", true);
            this.chkForearmLateral.DataBindings.Add("Checked", bsEntry, "Forearm_Lateral", true);
            this.txtForearmLateralDesp.DataBindings.Add("Text", bsEntry, "Forearm_Lateral_Desp", true);
            this.chkElbowAP.DataBindings.Add("Checked", bsEntry, "Elbow_AP", true);
            this.txtElbowAPDesp.DataBindings.Add("Text", bsEntry, "Elbow_AP_Desp", true);
            this.chkElbowLateral.DataBindings.Add("Checked", bsEntry, "Elbow_Lateral", true);
            this.txtElbowLateralDesp.DataBindings.Add("Text", bsEntry, "Elbow_Lateral_Desp", true);
            this.chkHumerusAP.DataBindings.Add("Checked", bsEntry, "Humerus_AP", true);
            this.txtHumerusAPDesp.DataBindings.Add("Text", bsEntry, "Humerus_AP_Desp", true);
            this.chkHumerusLateral.DataBindings.Add("Checked", bsEntry, "Humerus_Lateral", true);
            this.txtHumerusLateralDesp.DataBindings.Add("Text", bsEntry, "Humerus_Lateral_Desp", true);
            this.chkShoulderAP.DataBindings.Add("Checked", bsEntry, "Shoulder_AP", true);
            this.txtShoulderAPDesp.DataBindings.Add("Text", bsEntry, "Shoulder_AP_Desp", true);
            this.chkShoulderLateral.DataBindings.Add("Checked", bsEntry, "Shoulder_Lateral", true);
            this.txtShoulderLateralDesp.DataBindings.Add("Text", bsEntry, "Shoulder_Lateral_Desp", true);
            this.chkScapulaAP.DataBindings.Add("Checked", bsEntry, "Scapula_AP", true);
            this.txtScapulaAPDesp.DataBindings.Add("Text", bsEntry, "Scapula_AP_Desp", true);
            this.chkScapulaOblique.DataBindings.Add("Checked", bsEntry, "Scapula_Oblique", true);
            this.txtScapulaObliqueDesp.DataBindings.Add("Text", bsEntry, "Scapula_Oblique_Desp", true);

            // Lower Limb
            this.chkToesAP.DataBindings.Add("Checked", bsEntry, "Toes_AP", true);
            this.txtToesAPDesp.DataBindings.Add("Text", bsEntry, "Toes_AP_Desp", true);
            this.chkToesLateral.DataBindings.Add("Checked", bsEntry, "Toes_Lateral", true);
            this.txtToesLateralDesp.DataBindings.Add("Text", bsEntry, "Toes_Lateral_Desp", true);
            this.chkFootAP.DataBindings.Add("Checked", bsEntry, "Foot_AP", true);
            this.txtFootAPDesp.DataBindings.Add("Text", bsEntry, "Foot_AP_Desp", true);
            this.chkFootOblique.DataBindings.Add("Checked", bsEntry, "Foot_Oblique", true);
            this.txtFootObliqueDesp.DataBindings.Add("Text", bsEntry, "Foot_Oblique_Desp", true);
            this.chkCalcaneus.DataBindings.Add("Checked", bsEntry, "Calcaneus", true);
            this.txtCalcaneusDesp.DataBindings.Add("Text", bsEntry, "Calcaneus_Desp", true);
            this.chkAnkleAP.DataBindings.Add("Checked", bsEntry, "Ankle_AP", true);
            this.txtAnkleAPDesp.DataBindings.Add("Text", bsEntry, "Ankle_AP_Desp", true);
            this.chkAnkleLateral.DataBindings.Add("Checked", bsEntry, "Ankle_Lateral", true);
            this.txtAnkleLateralDesp.DataBindings.Add("Text", bsEntry, "Ankle_Lateral_Desp", true);
            this.chkLegAP.DataBindings.Add("Checked", bsEntry, "Leg_AP", true);
            this.txtLegAPDesp.DataBindings.Add("Text", bsEntry, "Leg_AP_Desp", true);
            this.chkLegLateral.DataBindings.Add("Checked", bsEntry, "Leg_Lateral", true);
            this.txtLegLateralDesp.DataBindings.Add("Text", bsEntry, "Leg_Lateral_Desp", true);
            this.chkKneeAP.DataBindings.Add("Checked", bsEntry, "Knee_AP", true);
            this.txtKneeAPDesp.DataBindings.Add("Text", bsEntry, "Knee_AP_Desp", true);
            this.chkKneeLateral.DataBindings.Add("Checked", bsEntry, "Knee_Lateral", true);
            this.txtKneeLateralDesp.DataBindings.Add("Text", bsEntry, "Knee_Lateral_Desp", true);
            this.chkFemurAP.DataBindings.Add("Checked", bsEntry, "Femur_AP", true);
            this.txtFemurAPDesp.DataBindings.Add("Text", bsEntry, "Femur_AP_Desp", true);
            this.chkFemurLateral.DataBindings.Add("Checked", bsEntry, "Femur_Lateral", true);
            this.txtFemurLateralDesp.DataBindings.Add("Text", bsEntry, "Femur_Lateral_Desp", true);
            this.chkHipAP.DataBindings.Add("Checked", bsEntry, "Hip_AP", true);
            this.txtHipAPDesp.DataBindings.Add("Text", bsEntry, "Hip_AP_Desp", true);
            this.chkHipLateral.DataBindings.Add("Checked", bsEntry, "Hip_Lateral", true);
            this.txtHipLateralDesp.DataBindings.Add("Text", bsEntry, "Hip_Lateral_Desp", true);
            this.chkPelvisAP.DataBindings.Add("Checked", bsEntry, "Pelvis_AP", true);
            this.txtPelvisAPDesp.DataBindings.Add("Text", bsEntry, "Pelvis_AP_Desp", true);
            this.chkPelvisLateral.DataBindings.Add("Checked", bsEntry, "Pelvis_Lateral", true);
            this.txtPelvisLateralDesp.DataBindings.Add("Text", bsEntry, "Pelvis_Lateral_Desp", true);
            this.chkPelvisFlogLeg.DataBindings.Add("Checked", bsEntry, "Pelvis_Flogleg", true);
            this.txtPelvisFlogLegDesp.DataBindings.Add("Text", bsEntry, "Pelvis_Flogleg_Desp", true);
            this.chkPatellaKnee.DataBindings.Add("Checked", bsEntry, "Patella_Knee", true);
            this.txtPatellaKneeDesp.DataBindings.Add("Text", bsEntry, "Patella_Knee_Desp", true);
            this.chkSacroiliacAP.DataBindings.Add("Checked", bsEntry, "Sacroiliac_AP", true);
            this.txtSacroiliacAPDesp.DataBindings.Add("Text", bsEntry, "Sacroiliac_AP_Desp", true);

            // Skull
            this.chkMandibleAP.DataBindings.Add("Checked", bsEntry, "Mandible_AP", true);
            this.txtMandibleAPDesp.DataBindings.Add("Text", bsEntry, "Mandible_AP_Desp", true);
            this.chkMandibleOblique.DataBindings.Add("Checked", bsEntry, "Mandible_Oblique", true);
            this.txtMandibleObliqueDesp.DataBindings.Add("Text", bsEntry, "Mandible_Oblique_Desp", true);
            this.chkSkullAP.DataBindings.Add("Checked", bsEntry, "Skull_AP", true);
            this.txtSkullAPDesp.DataBindings.Add("Text", bsEntry, "Skull_AP_Desp", true);
            this.chkSkullPA.DataBindings.Add("Checked", bsEntry, "Skull_PA", true);
            this.txtSkullPADesp.DataBindings.Add("Text", bsEntry, "Skull_PA_Desp", true);
            this.chkSkullLateral.DataBindings.Add("Checked", bsEntry, "Skull_Lateral", true);
            this.txtSkullLateralDesp.DataBindings.Add("Text", bsEntry, "Skull_Lateral_Desp", true);
            this.chkNasalLateral.DataBindings.Add("Checked", bsEntry, "Nasal_Lateral", true);
            this.txtNasalLateralDesp.DataBindings.Add("Text", bsEntry, "Nasal_Lateral_Desp", true);

            // Vertebral Column
            this.chkCervicleAP.DataBindings.Add("Checked", bsEntry, "Cervicle_AP", true);
            this.txtCervicleAPDesp.DataBindings.Add("Text", bsEntry, "Cervicle_AP_Desp", true);
            this.chkCervicleLateral.DataBindings.Add("Text", bsEntry, "Cervicle_Lateral", true);
            this.txtCervicleLateralDesp.DataBindings.Add("Text", bsEntry, "Cervicle_Lateral_Desp", true);
            this.chkCervicleOpenMouth.DataBindings.Add("Text", bsEntry, "Cervicle_Open_Mouth", true);
            this.txtCervicleOpenMouthDesp.DataBindings.Add("Text", bsEntry, "Cervicle_Open_Mouth_Desp", true);
            this.chkLumberAP.DataBindings.Add("Checked", bsEntry, "Lumber_AP", true);
            this.txtLumberAPDesp.DataBindings.Add("Text", bsEntry, "Lumber_AP_Desp", true);
            this.chkLumberLateral.DataBindings.Add("Checked", bsEntry, "Lumber_Lateral", true);
            this.txtLumberLateralDesp.DataBindings.Add("Text", bsEntry, "Lumber_Lateral_Desp", true);
            this.chkThoracicAP.DataBindings.Add("Checked", bsEntry, "Thoracic_AP", true);
            this.txtThoracicAPDesp.DataBindings.Add("Text", bsEntry, "Thoracic_AP_Desp", true);
            this.chkThoracicLateral.DataBindings.Add("Checked", bsEntry, "Thoracic_Lateral", true);
            this.txtThoracicLateralDesp.DataBindings.Add("Text", bsEntry, "Thoracic_Lateral_Desp", true);
            this.chkThoracolumberAP.DataBindings.Add("Checked", bsEntry, "Thoracolumber_AP", true);
            this.txtThoracolumberAPDesp.DataBindings.Add("Text", bsEntry, "Thoracolumber_AP_Desp", true);
            this.chkThoracolumberLateral.DataBindings.Add("Text", bsEntry, "Thoracolumber_Lateral", true);
            this.txtThoracolumberLateralDesp.DataBindings.Add("Text", bsEntry, "Thoracolumber_Lateral_Desp", true);
            this.chkSacrumAP.DataBindings.Add("Checked", bsEntry, "Sacrum_AP", true);
            this.txtSacrumAPDesp.DataBindings.Add("Text", bsEntry, "Sacrum_AP_Desp", true);
            this.chkSacrumLateral.DataBindings.Add("Text", bsEntry, "Sacrum_Lateral", true);
            this.txtSacrumLateralDesp.DataBindings.Add("Text", bsEntry, "Sacrum_Lateral_Desp", true);
            this.chkCoccyxAP.DataBindings.Add("Checked", bsEntry, "Coccyx_AP", true);
            this.txtCoccyxAPDesp.DataBindings.Add("Text", bsEntry, "Coccyx_AP_Desp", true);
            this.chkCoccyxLateral.DataBindings.Add("Text", bsEntry, "Coccyx_Lateral", true);
            this.txtCoccyxLateralDesp.DataBindings.Add("Text", bsEntry, "Coccyx_Lateral_Desp", true);

            // Special
            this.chkBarriumSwallow.DataBindings.Add("Checked", bsEntry, "Barrium_Swallow", true);
            this.txtBarriumSwallowDesp.DataBindings.Add("Text", bsEntry, "Barrium_Swallow_Desp", true);
            this.chkBarriumMeal.DataBindings.Add("Text", bsEntry, "Barrium_Meal", true);
            this.txtBarriumMealDesp.DataBindings.Add("Text", bsEntry, "Barrium_Meal_Desp", true);
            this.chkBarriumMealFollow.DataBindings.Add("Checked", bsEntry, "Barrium_Meal_Follow", true);
            this.txtBarriumMealFollowDesp.DataBindings.Add("Text", bsEntry, "Barrium_Meal_Follow_Desp", true);
            this.chkIntraVenusUrogram.DataBindings.Add("Checked", bsEntry, "Intra_Venus_Urogram", true);
            this.txtIntraVenusUrogramDesp.DataBindings.Add("Text", bsEntry, "Intra_Venus_Urogram_Desp", true);
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboPhysician, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Radiographic_Exam_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry.DataSource = dtEntry;
            Load_Chart();
        }

        private void Initialize_Chart()
        {
            chartExams = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Pyidaungsu", 10F, FontStyle.Bold);
            area.AxisY.Title = "Selected Exams";
            area.AxisY.Interval = 1;
            area.AxisY.Minimum = 0;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartExams.ChartAreas.Add(area);

            Title title = new Title("Radiographic Exam Summary by Region", Docking.Top,
                new Font("Pyidaungsu", 14F, FontStyle.Bold), Color.FromArgb(40, 80, 120));
            chartExams.Titles.Add(title);

            Series series = new Series("Exam Count")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Font = new Font("Pyidaungsu", 10F, FontStyle.Bold),
                Color = Color.FromArgb(75, 178, 249),
                BorderWidth = 1
            };
            chartExams.Series.Add(series);

            this.tabPage8.Controls.Clear();
            this.tabPage8.Controls.Add(chartExams);

            // Refresh automatically whenever the user clicks the Chart tab
            this.tabCtrlBody.SelectedIndexChanged += (s, e) =>
            {
                if (this.tabCtrlBody.SelectedTab == this.tabPage8)
                    Load_Chart();
            };
        }

        private void Load_Chart()
        {
            if (chartExams == null) return;

            var categories = new Dictionary<string, CheckBox[]>
            {
                ["Chest"] = new[]
                {
            chkChestAP, chkChestPA, chkChestLateral
        },
                ["Abdomen"] = new[]
                {
            chkAbdomenKUB, chkAbdomenGUD, chkAbdomenLateral
        },
                ["Upper Limb"] = new[]
                {
            chkFingerAP, chkFingerLateral, chkHandAP, chkHandOblique, chkWristAP,
            chkForearmAP, chkForearmLateral, chkElbowAP, chkElbowLateral,
            chkHumerusAP, chkHumerusLateral, chkShoulderAP, chkShoulderLateral,
            chkScapulaAP, chkScapulaOblique
        },
                ["Lower Limb"] = new[]
                {
            chkToesAP, chkToesLateral, chkFootAP, chkFootOblique, chkCalcaneus,
            chkAnkleAP, chkAnkleLateral, chkLegAP, chkLegLateral,
            chkKneeAP, chkKneeLateral, chkFemurAP, chkFemurLateral,
            chkHipAP, chkHipLateral, chkPelvisAP, chkPelvisLateral,
            chkPelvisFlogLeg, chkPatellaKnee, chkSacroiliacAP
        },
                ["Skull"] = new[]
                {
            chkMandibleAP, chkMandibleOblique, chkSkullAP, chkSkullPA,
            chkSkullLateral, chkNasalLateral
        },
                ["Vertebral Column"] = new[]
                {
            chkCervicleAP, chkCervicleLateral, chkCervicleOpenMouth,
            chkLumberAP, chkLumberLateral, chkThoracicAP, chkThoracicLateral,
            chkThoracolumberAP, chkThoracolumberLateral,
            chkSacrumAP, chkSacrumLateral, chkCoccyxAP, chkCoccyxLateral
        },
                ["Special"] = new[]
                {
            chkBarriumSwallow, chkBarriumMeal, chkBarriumMealFollow, chkIntraVenusUrogram
        }
            };

            Series series = chartExams.Series["Exam Count"];
            series.Points.Clear();

            int totalSelected = 0;
            int maxCount = 1;

            foreach (var kvp in categories)
            {
                int count = kvp.Value.Count(chk => chk != null && chk.Checked);
                totalSelected += count;
                if (count > maxCount) maxCount = count;

                int idx = series.Points.AddXY(kvp.Key, count);
                series.Points[idx].ToolTip = $"{kvp.Key}: {count} of {kvp.Value.Length} selected";
            }

            chartExams.ChartAreas["MainArea"].AxisY.Maximum = maxCount + 1;
            chartExams.Titles[0].Text = $"Radiographic Exam Summary (Total Selected: {totalSelected} / 64)";
        }

        private void chkAllDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllDoctor.Checked)
            {
                UtilitySql.FillCombo(this.cboPhysician, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            }
            else
            {
                UtilitySql.FillCombo(this.cboPhysician, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 And Dept_ID=" + UtilitySystem.Sys_DeptID + " Order By Person_Name");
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

            UtilitySql.ExecSql("Delete From PD_Radiographic_Exam_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From PD_Radiographic_Exam_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(DocID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into PD_Radiographic_Exam_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, DocDate, DocTime, CreateUser, CreateDT, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 74, " + vDocNo + ", '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_Radiographic_Exam_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_Radiographic_Exam_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();

            txtDocID.Text = vNewID.ToString();

            this.cboPhysician.SelectedIndex = -1;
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
                UtilitySql.SaveData("SELECT * FROM PD_Radiographic_Exam_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                string docId = this.txtDocID.Text;
                if (string.IsNullOrEmpty(docId) && bsEntry.Current is DataRowView row)
                {
                    docId = row["DocID"].ToString();
                }

                UtilitySql.AppendProcedure("PD_Radiographic_Exam_Confirm", docId, UtilitySystem.Sys_UserID);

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

        private void cboPhysician_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDoctorID.Text = cboPhysician.SelectedIndex > 0 ? cboPhysician.SelectedValue.ToString() : "0";
        }

        private void tabCtrlBody_TabIndexChanged(object sender, EventArgs e)
        {
            Load_Chart();
        }

        private void btnDocNo_Click(object sender, EventArgs e)
        {

        }

        private void Radiographic_Exam_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void Radiographic_Exam_FormClosing(object sender, FormClosingEventArgs e)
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
