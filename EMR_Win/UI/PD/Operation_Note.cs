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
    public partial class Operation_Note : Form
    {
        int _docId;
        DataTable dtEntry;
        BindingSource bsEntry;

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

        public Operation_Note()
        {
            InitializeComponent();
        }

        public Operation_Note(int docId)
        {
            InitializeComponent();
            _docId = docId;
            Load_Entry(_docId);
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Operation_Note_EditInsert", docId, UtilitySystem.Sys_UserID);
        }

        private void Operation_Note_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            Reload_Data();
            Bind_Data();
        }

        private void Default_Load()
        {
            string sqlDoctor = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name";
            string sqlAssistant = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Assistant,0)<>0 Order By Person_Name";
            string sqlAnaesthetist = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Anesthetist,0)<>0 Order By Person_Name";

            this.cboANAdmittedBy.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANAdmittedBy.ValueMember = "Person_ID";
            this.cboANAdmittedBy.DisplayMember = "Person_Name";

            this.cboANSpecialIncharge.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANSpecialIncharge.ValueMember = "Person_ID";
            this.cboANSpecialIncharge.DisplayMember = "Person_Name";

            this.cboONSurgeon.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboONSurgeon.ValueMember = "Person_ID";
            this.cboONSurgeon.DisplayMember = "Person_Name";

            this.cboONAssistant.DataSource = UtilitySql.GetDataTable(sqlAssistant, 0);
            this.cboONAssistant.ValueMember = "Person_ID";
            this.cboONAssistant.DisplayMember = "Person_Name";

            this.cboONAnaesthetist.DataSource = UtilitySql.GetDataTable(sqlAnaesthetist, 0);
            this.cboONAnaesthetist.ValueMember = "Person_ID";
            this.cboONAnaesthetist.DisplayMember = "Person_Name";

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Operation_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;
        }

        public void Bind_Data()
        {
            this.txtDocID.DataBindings.Add("Text", bsEntry, "DocID", true);
            this.cboANAdmittedBy.DataBindings.Add("SelectedValue", bsEntry, "AdmittedBy", true);
            this.cboANSpecialIncharge.DataBindings.Add("SelectedValue", bsEntry, "SpecialIncharge", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsEntry, "AdmissionID", true);
            this.txtPatientRegNo.DataBindings.Add("Text", bsEntry, "RegNo", true);
            this.txtPatientBedNo.DataBindings.Add("Text", bsEntry, "BedNo", true);
            this.dtpDate.DataBindings.Add("Value", bsEntry, "DocDate", true);
            this.dtpTime.DataBindings.Add("Value", bsEntry, "DocTime", true);
            this.cboONSurgeon.DataBindings.Add("SelectedValue", bsEntry, "Surgeon", true);
            this.cboONAssistant.DataBindings.Add("SelectedValue", bsEntry, "Assistant", true);
            this.cboONAnaesthetist.DataBindings.Add("SelectedValue", bsEntry, "Anaesthetist", true);
            this.txtONAnaesthesia.DataBindings.Add("Text", bsEntry, "Anesthesia", true);
            this.txtONAnestheOther.DataBindings.Add("Text", bsEntry, "OtherAthe", true);
            this.txtONNurse.DataBindings.Add("Text", bsEntry, "Nurse", true);
            this.txtONPreOpDGNS.DataBindings.Add("Text", bsEntry, "PreOpDiagnosis", true);
            this.txtONPostOpDGNS.DataBindings.Add("Text", bsEntry, "PostOpDiagnosis", true);
            this.txtONPerformed.DataBindings.Add("Text", bsEntry, "Performed", true);
            this.txtONTissue.DataBindings.Add("Text", bsEntry, "TissueRemoved", true);
            this.txtONPathalogy.DataBindings.Add("Text", bsEntry, "Pathalogy", true);
            this.dtpONOperDate.DataBindings.Add("Value", bsEntry, "OperationDate", true);
            this.txtONTimeFrom.DataBindings.Add("Text", bsEntry, "DocTime_From", true);
            this.txtONTimeTo.DataBindings.Add("Text", bsEntry, "DocTime_To", true);
            this.txtONTotalTime.DataBindings.Add("Text", bsEntry, "TotalTime", true);
            this.txtONFindings.DataBindings.Add("Text", bsEntry, "Findings", true);


            if ((!string.IsNullOrEmpty(txtONAnaesthesia.Text)) && (!string.IsNullOrWhiteSpace(txtONAnaesthesia.Text)))
            {
                if (txtONAnaesthesia.Text == "1")
                {
                    optONlocal.Checked = true;
                }
                else if(txtONAnaesthesia.Text == "2")
                {
                    optONspinal.Checked = true;
                }
                else
                {
                    optONgeneral.Checked = true;
                }
            }

            if ((!string.IsNullOrEmpty(txtONPathalogy.Text)) && (!string.IsNullOrWhiteSpace(txtONPathalogy.Text)))
            {
                if ((txtONPathalogy.Text == "0") || (txtONPathalogy.Text.ToUpper() == "FALSE"))
                {
                    optONNo.Checked = true;
                }
                else
                {
                    optONYes.Checked = true;
                }
            }
        }


        private void Reload_Data()
        {
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Operation_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry.DataSource = dtEntry;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsEntry.Count > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }

            int vNewID = 0;
            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From PD_Operation_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_Operation_Note_Tmp (DeptID, BranchID, DocID, DocNo, DocTypeID, PatientID, DocDate, DocTime, UserID, Deleted) " +
                               "Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", 'D-" + vNewID + "', 9, " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            Reload_Data();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsEntry.EndEdit();
            UtilitySql.SaveData("Select * From PD_Operation_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtEntry);

            UtilitySql.AppendProcedure("PD_Operation_Note_Confirm", this.txtDocID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();
            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vID = txtDocID.Text != "" ? txtDocID.Text : "0";
            if (vID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this entry?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From PD_Operation_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + vID);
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

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void optONlocal_CheckedChanged(object sender, EventArgs e)
        {
            if (optONlocal.Checked)
                txtONAnaesthesia.Text = "1";
        }

        private void optONspinal_CheckedChanged(object sender, EventArgs e)
        {
            if (optONspinal.Checked)
                txtONAnaesthesia.Text = "2";
        }

        private void optONgeneral_CheckedChanged(object sender, EventArgs e)
        {
            if (optONgeneral.Checked)
                txtONAnaesthesia.Text = "3";
        }

        private void optONYes_CheckedChanged(object sender, EventArgs e)
        {
            if (optONYes.Checked)
                txtONPathalogy.Text = "1";
        }

        private void optONNo_CheckedChanged(object sender, EventArgs e)
        {
            if (optONNo.Checked)
                txtONPathalogy.Text = "0";
        }
    }
}
