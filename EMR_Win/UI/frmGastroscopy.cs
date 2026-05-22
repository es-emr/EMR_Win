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
    public partial class frmGastroscopy : Form
    {
        public frmGastroscopy()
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

        private void frmGastroscopy_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load() 
        {
            this.cboEndoscopist.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(IsEndoscopist,0)<>0 Order By Person_Name", 0);
            this.cboEndoscopist.ValueMember = "Person_ID";
            this.cboEndoscopist.DisplayMember = "Person_Name";

            this.cboAssistant.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(IsAssistant,0)<>0 Order By Person_Name", 0);
            this.cboAssistant.ValueMember = "Person_ID";
            this.cboAssistant.DisplayMember = "Person_Name";

            this.cboOesophagusType.DataSource = UtilitySql.GetDataTable("Select OesophagusTypeID, Name From Oesophagus_Type Where IsNull(Active,0)<>0 Order By SortNo, Name", 0);
            this.cboOesophagusType.ValueMember = "OesophagusTypeID";
            this.cboOesophagusType.DisplayMember = "Name";

            this.cboOesophagusSubType.DataSource = UtilitySql.GetDataTable("Select OesophagusTypeDetID, Name From Oesophagus_Type_Det Where IsNull(Active,0)<>0 Order By SortNo, Name", 0);
            this.cboOesophagusSubType.ValueMember = "OesophagusTypeDetID";
            this.cboOesophagusSubType.DisplayMember = "Name";

            this.cboStomachType.DataSource = UtilitySql.GetDataTable("Select OesophagusTypeID, Name From Oesophagus_Type Where IsNull(Active,0)<>0 Order By SortNo, Name", 0);
            this.cboStomachType.ValueMember = "OesophagusTypeID";
            this.cboStomachType.DisplayMember = "Name";

            this.cboStomachSubType.DataSource = UtilitySql.GetDataTable("Select StomachTypeDetID, Name From Oesophagus_Type_Det Where IsNull(Active,0)<>0 Order By SortNo, Name", 0);
            this.cboStomachSubType.ValueMember = "StomachTypeDetID";
            this.cboStomachSubType.DisplayMember = "Name";
        }
    }
}
