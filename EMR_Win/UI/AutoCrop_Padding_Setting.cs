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
    public partial class AutoCrop_Padding_Setting : Form
    {
        public AutoCrop_Padding_Setting()
        {
            InitializeComponent();
        }

        private void AutoCrop_Padding_Setting_Load(object sender, EventArgs e)
        {
            this.txtTop.Text = UtilitySystem.Sys_Top.ToString();
            this.txtLeft.Text = UtilitySystem.Sys_Left.ToString();
            this.txtBottom.Text = UtilitySystem.Sys_Bottom.ToString();
            this.txtRight.Text = UtilitySystem.Sys_Right.ToString();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_Top = Convert.ToInt32(this.txtTop.Text);
            UtilitySystem.Sys_Left = Convert.ToInt32(this.txtLeft.Text);
            UtilitySystem.Sys_Bottom = Convert.ToInt32(this.txtBottom.Text);
            UtilitySystem.Sys_Right = Convert.ToInt32(this.txtRight.Text);
            this.Close();
        }
    }
}
