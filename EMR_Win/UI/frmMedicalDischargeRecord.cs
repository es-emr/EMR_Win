using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class frmMedicalDischargeRecord : Form
    {
        public frmMedicalDischargeRecord()
        {
            InitializeComponent();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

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
                int iDocTypeID = 101;
                Form frmPopup = new frmPhoto(iDocID, iDocTypeID, iPhotoIndex);
                frmPopup.ShowDialog();
            }
        }
    }
}
