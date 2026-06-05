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
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

                // panelLeft
                gPanelInfo.Color1 = Color.Azure;
                gPanelInfo.Color2 = Color.CadetBlue;
                gPanelInfo.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void tabDocuments_Click(object sender, EventArgs e)
        {

        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }
    }
}
