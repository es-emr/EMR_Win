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

namespace EMR_Win.UI.Setting
{
    public partial class Setting_System : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_System()
        {
            InitializeComponent();
        }

        private void btnClearDB_Click(object sender, EventArgs e)
        {
            //if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            //{
                //UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, UtilitySystem.Sys_UserID);
                //MessageBox.Show("Complete.", UtilitySystem.Msg_Title);                
            //}
            Form frmPopup = new Setting_System_ClearData(3);
            frmPopup.ShowDialog();
        }

        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            //if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            //{
                //UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, UtilitySystem.Sys_UserID);
                //MessageBox.Show("Complete.", UtilitySystem.Msg_Title);
            //}
            Form frmPopup = new Setting_System_ClearData(2);
            frmPopup.ShowDialog();
        }

        private void btnClearSetting_Click(object sender, EventArgs e)
        {
            //if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            //{
                //UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, UtilitySystem.Sys_UserID);
                //MessageBox.Show("Complete.", UtilitySystem.Msg_Title);                
            //}
            Form frmPopup = new Setting_System_ClearData(1);
            frmPopup.ShowDialog();
        }

        private void btnUpdateLastID_Click(object sender, EventArgs e)
        {
            UtilitySql.AppendProcedure("Utility_UpdateLastID", UtilitySystem.Sys_UserID);
            MessageBox.Show("Complete.", UtilitySystem.Msg_Title);
        }

        private void Setting_System_Load(object sender, EventArgs e)
        {
            Default_Load();
            Bind_Data();
            Load_Photo();
        }

        private void Default_Load()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From System_Setting", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
        }

        private void Bind_Data()
        {
            this.txtTitle.DataBindings.Add("Text", bsSetup, "Title", true);
            this.txtOrgName.DataBindings.Add("Text", bsSetup, "OrgName", true);
            this.txtOrgShort.DataBindings.Add("Text", bsSetup, "OrgShort", true);
            this.txtAddress.DataBindings.Add("Text", bsSetup, "Address", true);
            this.txtPhone.DataBindings.Add("Text", bsSetup, "Phone", true);
            this.txtEmail.DataBindings.Add("Text", bsSetup, "Email", true);
            this.txtScanFolderPath.DataBindings.Add("Text", bsSetup, "ScanFolderPath", true);
            this.txtLogoPath.DataBindings.Add("Text", bsSetup, "LogoPath", true);
            this.txtLogoBannerPath.DataBindings.Add("Text", bsSetup, "LogoBannerPath", true);
        }

        private void Load_Photo()
        {
            string vLogoPath="", vBannerPath="";

            this.picLogo.BackgroundImage = null;
            this.picBanner.BackgroundImage = null;

            vLogoPath = txtLogoPath.Text;
            vBannerPath = txtLogoBannerPath.Text;

            if (vLogoPath != "")
            {
                if (!File.Exists(vLogoPath))
                {
                    //MessageBox.Show("This picture is no longer existed in source path!", "Picture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                    this.picLogo.BackgroundImage = null;
                }
                else
                {
                    this.picLogo.BackgroundImage = new Bitmap(vLogoPath);
                }
            }
            else
            {
                this.picLogo.BackgroundImage = null;
            }

            if (vBannerPath != "")
            {
                if (!File.Exists(vBannerPath))
                {
                    //MessageBox.Show("This picture is no longer existed in source path!", "Picture", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    this.picBanner.BackgroundImage = null;
                }
                else
                {
                    this.picBanner.BackgroundImage = new Bitmap(vBannerPath);
                }
            }
            else
            {
                this.picBanner.BackgroundImage = null;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("SELECT * FROM System_Setting", dtSetup);

            this.Invalidate();

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBrowseLogo_Click(object sender, EventArgs e)
        {
            string vFilePath = "", vFileName = "";
            var tmpPath = new OpenFileDialog();
            
            picLogo.BackgroundImage = null;

            tmpPath.Title = "Logo Image";
            tmpPath.Filter = "bmp, jpeg, png files(*.bmp, *.jpg, *.png)|*.bmp; *.jpg; *.jpeg; *.png;";
            if (tmpPath.ShowDialog() == DialogResult.OK)
            {
                picLogo.BackgroundImage = new Bitmap(tmpPath.FileName);

                try
                {
                    if (!File.Exists(tmpPath.FileName))
                    {
                        MessageBox.Show("File not found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        vFilePath = Path.GetDirectoryName(tmpPath.FileName);
                        vFileName = Path.GetFileName(tmpPath.FileName);

                        this.txtLogoPath.Text = tmpPath.FileName;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnBrowseBanner_Click(object sender, EventArgs e)
        {
            string vFilePath = "", vFileName = "";
            var tmpPath = new OpenFileDialog();

            picBanner.BackgroundImage = null;

            tmpPath.Title = "Logo Banner Image";
            tmpPath.Filter = "bmp, jpeg, png files(*.bmp, *.jpg, *.png)|*.bmp; *.jpg; *.jpeg; *.png;";
            if (tmpPath.ShowDialog() == DialogResult.OK)
            {
                picBanner.BackgroundImage = new Bitmap(tmpPath.FileName);

                try
                {
                    if (!File.Exists(tmpPath.FileName))
                    {
                        MessageBox.Show("File not found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        vFilePath = Path.GetDirectoryName(tmpPath.FileName);
                        vFileName = Path.GetFileName(tmpPath.FileName);

                        this.txtLogoBannerPath.Text = tmpPath.FileName;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnBrowseScan_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.Description = "Scan Folder Path";
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                this.txtScanFolderPath.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
