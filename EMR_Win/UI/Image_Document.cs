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
using WIA;
using System.IO;
using System.Drawing.Imaging;
using System.Data.SqlClient;

namespace EMR_Win.UI
{
    public partial class Image_Document : Form
    {
        private bool _imagesLoaded = false;
        private bool _syncing = false;
        private bool _isSyncing = false;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        public Image_Document()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                panelTop.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Image_Document_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load()
        {
            this.cboDocType.DataSource = UtilitySql.GetDataTable("Select Category_ID, CategoryDesp From Category Where IsNull(Active,0)<>0 Order By CategoryDesp", 0);
            this.cboDocType.ValueMember = "Category_ID";
            this.cboDocType.DisplayMember = "CategoryDesp";

            if (UtilitySystem.Sys_DocTypeID > 0)
            {
                this.cboDocType.SelectedValue = UtilitySystem.Sys_DocTypeID;
            }

            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtRegNo.Text = UtilitySystem.Sys_SelectedRegNo;

            this.dgvVisitConsult.AutoGenerateColumns = false;

            imageSliderPhoto.CaptionOpacity = 200;
            imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Button\\New.jpg", UtilitySystem.Sys_DocTypeID, "Default", Color.Maroon);
            //txtInterval.Text = "10000";

            if (this.txtPatientID.Text != "")
            {
                UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);
                UtilitySystem.Sys_SelectedRegNo = txtRegNo.Text;
                Search_Patient(UtilitySystem.Sys_PatientID);
            }
            else
            {
                Fill_Tree();
            }
        }

        private void Search_Patient(int iPatientID)
        {
            if (iPatientID > 0)
            {
                this.lblPatientName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
                UtilitySystem.Sys_PatientName = this.lblPatientName.Text;
                string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);
                string strGender = UtilitySql.fExecSql("Select GenderName From Gender Where GenderID=" + strSex);
                string strAge = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + iPatientID);
                string strGA = strGender + " / " + strAge + " Yrs";
                this.lblGender.Text = strGA;
                this.lblAge.Text = strAge;
                this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);

                Fill_Tree();
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

        }

        private void Fill_Tree()
        {
            this.trvDoc.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By CategoryDesp", fillOptions.normal);

            dtTreeChild = new DataTable();

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = trvDoc.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From EMR_IMG..[PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text + 
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            trvDoc.ExpandAll();
        }

        private static bool FindNode(TreeNode n)
        {
            if (n.Nodes.Count == 0)
                return n.Name == noteID.ToString();
            else
            {
                while (n.Nodes.Count > 0)
                {
                    foreach (TreeNode tn in n.Nodes)
                    {
                        if (tn.Name == noteID.ToString())
                            return true;
                        else
                            n = tn;
                    }
                }
                return false;
            }
        }

        protected void ColorNodes(TreeNode root, Color firstColor, Color secondColor)
        {
            root.ForeColor = root.Index % 2 == 0 ? firstColor : secondColor;

            foreach (TreeNode childNode in root.Nodes)
            {
                Color nextColor = childNode.ForeColor = childNode.Index % 2 == 0 ? firstColor : secondColor;

                if (childNode.Nodes.Count > 0)
                {
                    // alternate colors for the next node
                    if (nextColor == firstColor)
                        ColorNodes(childNode, secondColor, firstColor);
                    else
                        ColorNodes(childNode, firstColor, secondColor);
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            
        }

        private void rdoScan_CheckedChanged(object sender, EventArgs e)
        {
            Image_Source_Change();
        }

        private void rdoChoose_CheckedChanged(object sender, EventArgs e)
        {
            Image_Source_Change();
        }

        private void Image_Source_Change()
        {
            if (this.rdoScan.Checked)
            {
                this.btnAddScan.Focus();
                this.lblBrowse.Visible = false;
                this.txtBrowse.Visible = false;
                this.btnBrowse.Visible = false;
                
            }
            else
            {
                this.lblBrowse.Visible = true;
                this.txtBrowse.Visible = true;
                this.btnBrowse.Visible = true;
            }
        }

        private void trvDoc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtCategoryID.Text = "0";
                this.txtDocID.Text = "0";

                this.btnAddScan.Focus();

                strNodeKey = trvDoc.SelectedNode.Name;
                strNodeText = trvDoc.SelectedNode.Text;

                if (strNodeKey.StartsWith("p-"))
                {
                    vCategory = strNodeText;
                    GetCategory = Convert.ToInt32(strNodeKey.Substring(2, strNodeKey.Length - 2));
                    this.txtCategoryID.Text = GetCategory.ToString();
                }
                else
                {
                    vDoc = strNodeText;
                    var vArray = strNodeKey.Split('-');
                    GetDoc = Convert.ToInt32(vArray[1]);
                    GetDoc = GetDoc > 0 ? GetDoc : 0;
                    this.txtDocID.Text = GetDoc.ToString();
                    this.txtDocNo.Text = UtilitySql.fExecSql("Select DocNo From EMR_IMG..PD_Photo Where DocID=" + GetDoc);
                    this.txtConsultID.Text = UtilitySql.fExecSql("Select isnull(ConsultID,0) From EMR_IMG..PD_Photo Where DocID=" + GetDoc);
                    UtilitySql.AppendProcedure("PD_Photo_EditInsert", txtConsultID.Text, txtDocID.Text, UtilitySystem.Sys_UserID);
                    LoadImagesFromDatabase_ImageSlider();
                }

                this.lblPhotoTitle.Text = vDoc + " - " + vCategory;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddScan_Click(object sender, EventArgs e)
        {
            ScanAndUpload();
            UtilitySql.AppendProcedure("PD_Photo_Confirm", UtilitySystem.Sys_ConsultID, this.txtDocID.Text, UtilitySystem.Sys_UserID);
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

                this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                int docId = Convert.ToInt32(this.txtDocID.Text);
                string NewDocID = "0";

                Object[] paramTran = { "DocID", NewDocID };
                UtilitySql.ReturnProcedure("GetLastID", paramTran);
                NewDocID = paramTran[1].ToString();
                UtilitySystem.Sys_DocID = Convert.ToInt32(NewDocID);
                this.txtDocID.Text = NewDocID;
                docId = Convert.ToInt32(NewDocID);

                int docTypeId = this.cboDocType.SelectedValue != null ? Convert.ToInt32(this.cboDocType.SelectedValue.ToString()) : UtilitySystem.Sys_DocTypeID;
                int consultId = UtilitySystem.Sys_ConsultID;
                int patientId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select PatientID From PD_Photo_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "),0)"));

                string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + docTypeId);
                DocShort = DocShort == "" ? "I" : DocShort;
                string NewDocNo = DocShort + "-" + NewDocID;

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
                    INSERT INTO PD_Photo_Tmp
                    (DocID, DocNo, DocTypeID, ConsultID, PatientID, PhotoSr, Procedure_ID, Label_ID, Description, Photo, MultiSelected, MainSelected, UserID, Updated)
                    VALUES
                    (@DocID, @DocNo, @DocTypeID, @ConsultID, @PatientID, @PhotoSr, @Procedure_ID, @Label_ID, @Desc, @Photo, 0, 1, @UserID, 1)", con);

                    cmd.Parameters.AddWithValue("@DocID", docId);
                    cmd.Parameters.AddWithValue("@DocNo", NewDocNo);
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

        private void btnSaveToFile_Click(object sender, EventArgs e)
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

            int iDocTypeID = this.cboDocType.SelectedValue != null ? Convert.ToInt32(this.cboDocType.SelectedValue.ToString()) : UtilitySystem.Sys_DocTypeID;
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

                    this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                    int docId = Convert.ToInt32(this.txtDocID.Text);
                    string NewDocID = "0";

                    Object[] paramTran = { "DocID", NewDocID };
                    UtilitySql.ReturnProcedure("GetLastID", paramTran);
                    NewDocID = paramTran[1].ToString();
                    UtilitySystem.Sys_DocID = Convert.ToInt32(NewDocID);
                    this.txtDocID.Text = NewDocID;
                    docId = Convert.ToInt32(NewDocID);

                    string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + iDocTypeID);
                    DocShort = DocShort == "" ? "I" : DocShort;
                    string NewDocNo = DocShort + "-" + NewDocID;

                    string queryInsert = "INSERT INTO PD_Photo_Tmp (DocID, DocTypeID, DocDate, DocNo, ConsultID, PatientID, " +
                                " PhotoSr, Description, Photo, MultiSelected, MainSelected, UserID, Updated) " +
                                " VALUES (@DocID, @DocTypeID, @DocDate, @DocNo, @ConsultID, @PatientID, " +
                                " @PhotoSr, @Description, @Photo, @MultiSelected, @MainSelected, @UserID, @Updated)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@DocID", NewDocID);
                        command.Parameters.AddWithValue("@DocNo", NewDocNo);
                        command.Parameters.AddWithValue("@DocTypeID", iDocTypeID);
                        command.Parameters.AddWithValue("@DocDate", this.dtpDocDT.Value.ToString("dd-MMM-yyyy"));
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

                UtilitySql.AppendProcedure("PD_Photo_Confirm", UtilitySystem.Sys_ConsultID, this.txtDocID.Text, UtilitySystem.Sys_UserID);
            }
            return fileSr;
        }

        private void LoadImagesFromDatabase_ImageSlider()
        {
            imageSliderPhoto.ClearImages();

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, PhotoSr, DocID, DocTypeID, Description, Photo FROM PD_Photo_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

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

                        int iFCount = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));
                        this.lblFileCount.Text = iFCount.ToString();
                        if (iFCount > 1)
                        {
                            this.lbFileCountDesp.Text = " files uploaded.";
                        }
                        else
                        {
                            this.lbFileCountDesp.Text = " file uploaded.";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading images: " + ex.Message);
                    }
                }
            }
        }

        private void btnSaveImage_Click(object sender, EventArgs e)
        {

        }
    }
}
