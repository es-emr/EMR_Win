using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI.PD
{
    public partial class Progress_Note : Form
    {
        int _docId;

        DataTable dtPDPnTmp;
        BindingSource bsPDPnTmp;

        public Progress_Note()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Progress_Note(int docId)
        {
            InitializeComponent();
            Customize_Theme();
            Default_Load();
            _docId = docId;
            if (_docId > 0)
            {
                Load_Entry(_docId);
            }
            else
            {
                btnNew_Click(null, null);
            }
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Progress_Note_EditInsert", docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gradientPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gradientPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gradientPanelHeader.Angle = 90f;

                // gPanelInfo
                gradientPanelBody.Color1 = Color.Azure;
                gradientPanelBody.Color2 = Color.CadetBlue;
                gradientPanelBody.Angle = 90f;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void Progress_Note_Load(object sender, EventArgs e)
        {
            //Customize_Theme();
            //Default_Load();
        }

        private void Default_Load()
        {
            string sqlDoctor = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name";

            this.cboANAdmittedBy.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANAdmittedBy.ValueMember = "Person_ID";
            this.cboANAdmittedBy.DisplayMember = "Person_Name";

            this.cboANSpecialIncharge.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANSpecialIncharge.ValueMember = "Person_ID";
            this.cboANSpecialIncharge.DisplayMember = "Person_Name";

            this.cboPNSeenBy.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboPNSeenBy.ValueMember = "Person_ID";
            this.cboPNSeenBy.DisplayMember = "Person_Name";

            dtPDPnTmp = UtilitySql.GetDataTable("Select * From PD_Progress_Note_Tmp Where DocTypeID=6 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDPnTmp = new BindingSource();
            bsPDPnTmp.DataSource = dtPDPnTmp;

            Bind_Data();
            Reload_Data();
        }

        public void Bind_Data()
        {
            this.txtDocID.DataBindings.Add("Text", bsPDPnTmp, "DocID", true);
            this.cboANAdmittedBy.DataBindings.Add("SelectedValue", bsPDPnTmp, "AdmittedBy", true);
            this.cboANSpecialIncharge.DataBindings.Add("SelectedValue", bsPDPnTmp, "SpecialIncharge", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsPDPnTmp, "AdmissionID", true);
            this.txtPatientRegNo.DataBindings.Add("Text", bsPDPnTmp, "RegNo", true);
            this.txtPatientBedNo.DataBindings.Add("Text", bsPDPnTmp, "BedNo", true);
            this.dtDate.DataBindings.Add("Value", bsPDPnTmp, "DocDate", true);
            this.dtTime.DataBindings.Add("Value", bsPDPnTmp, "DocTime", true);
            this.richTextBoxPNFinding.DataBindings.Add("Text", bsPDPnTmp, "Finding", true);
            this.cboPNSeenBy.DataBindings.Add("SelectedValue", bsPDPnTmp, "SeenByID", true);
            this.txtPNSeenBy.DataBindings.Add("Text", bsPDPnTmp, "SeenBy", true);
        }

        private void Reload_Data()
        {
            dtPDPnTmp = UtilitySql.GetDataTable("Select * From PD_Progress_Note_Tmp Where DocTypeID=6 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDPnTmp.DataSource = dtPDPnTmp;
        }

        private void btnSaveAn_Click(object sender, EventArgs e)
        {
            bsPDPnTmp.EndEdit();
            UtilitySql.SaveData("Select * From PD_Progress_Note_Tmp Where DocTypeID=6 And UserID=" + UtilitySystem.Sys_UserID, dtPDPnTmp);

            UtilitySql.AppendProcedure("Patient_Documents_Confirm", this.txtDocID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();
            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsPDPnTmp.Count > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSaveAn_Click(null, null);
                }
            }

            int vNewID = 0;
            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From PD_Progress_Note_Tmp Where DocTypeID=6 And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_Progress_Note_Tmp (DeptID, BranchID, DocID, DocNo, DocTypeID, PatientID, DocDate, DocTime, UserID, Deleted) " +
                               "Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", 'D-" + vNewID + "', 6, " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            Reload_Data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vID = txtDocID.Text != "" ? txtDocID.Text : "0";
            if (vID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this entry?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From PD_Progress_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + vID);
                    UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + vID);

                    btnNew_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("Pls select entry first!");
                return;
            }
        }
    }
}
