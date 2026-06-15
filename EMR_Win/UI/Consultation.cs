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
    public partial class Consultation : Form
    {

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                //gradientPanel1.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                //panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                //panelTop.Angle = 90f;

                //// panelBody
                //panelBody.Color1 = Color.Azure;
                //panelBody.Color2 = Color.CadetBlue;
                //panelBody.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        public Consultation()
        {
            Customize_Theme();
            InitializeComponent();
        }

        private void tabRelative_Click(object sender, EventArgs e)
        {

        }

        private void txtCancer_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDiabetes_Click(object sender, EventArgs e)
        {

        }

        private void txtDiabetes_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCancer_Click(object sender, EventArgs e)
        {

        }

        private void lblHProblem_Click(object sender, EventArgs e)
        {

        }

        private void txtHProblems_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEpilepsy_Click(object sender, EventArgs e)
        {

        }

        private void txtEpilepsy_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSucide_Click(object sender, EventArgs e)
        {

        }

        private void txtSucide_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabTub_Click(object sender, EventArgs e)
        {

        }

        private void txtTuberculosis_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblHighBloodP_Click(object sender, EventArgs e)
        {

        }

        private void txtHighBloodPre_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblStroke_Click(object sender, EventArgs e)
        {

        }

        private void txtStroke_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMentalIll_Click(object sender, EventArgs e)
        {

        }

        private void txtMentalIll_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblOtherRelative_Click(object sender, EventArgs e)
        {

        }

        private void txtOtherRelative_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCoffee_Click(object sender, EventArgs e)
        {

        }

        private void lblDocument_Click(object sender, EventArgs e)
        {

        }
    }
}
