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
    public partial class Admission_Note : Form
    {
        int _docId;
        DataTable dtPDAnTmp;
        BindingSource bsPDAnTmp;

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

        public Admission_Note()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Admission_Note(int docId)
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
            UtilitySql.AppendProcedure("PD_Admission_Note_EditInsert", docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void Admission_Note_Load(object sender, EventArgs e)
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

            dtPDAnTmp = UtilitySql.GetDataTable("Select * From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDAnTmp = new BindingSource();
            bsPDAnTmp.DataSource = dtPDAnTmp;

            Bind_Data();
            Reload_Data();
        }



        private void Bind_Data()
        {
            this.txtDocID.DataBindings.Add("Text", bsPDAnTmp, "DocID", true);
            this.cboANAdmittedBy.DataBindings.Add("SelectedValue", bsPDAnTmp, "AdmittedBy", true);
            this.cboANSpecialIncharge.DataBindings.Add("SelectedValue", bsPDAnTmp, "SpecialIncharge", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsPDAnTmp, "AdmissionID", true);
            this.txtPatientRegNo.DataBindings.Add("Text", bsPDAnTmp, "RegNo", true);
            this.txtPatientBedNo.DataBindings.Add("Text", bsPDAnTmp, "BedNo", true);
            this.dtpDate.DataBindings.Add("Value", bsPDAnTmp, "DocDate", true);
            this.dtpTime.DataBindings.Add("Value", bsPDAnTmp, "DocTime", true);
            this.txtANChiefComplaint.DataBindings.Add("Text", bsPDAnTmp, "ChiefComplaint", true);
            this.txtANPresentIllness.DataBindings.Add("Text", bsPDAnTmp, "PresentIllness", true);

            this.chkANPastIllness1.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness1", true);
            this.chkANPastIllness2.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness2", true);
            this.chkANPastIllness3.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness3", true);
            this.chkANPastIllness4.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness4", true);
            this.chkANPastIllness5.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness5", true);
            this.chkANPastIllness6.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness6", true);
            this.chkANPastIllness7.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness7", true);
            this.chkANPastIllness8.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness8", true);
            this.chkANPastIllness9.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness9", true);
            this.chkANPastIllness10.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness10", true);
            this.chkANPastIllness11.DataBindings.Add("Checked", bsPDAnTmp, "PastIllness11", true);

            this.txtANExtremities.DataBindings.Add("Text", bsPDAnTmp, "Extremities", true);
            this.txtANExogenitalia.DataBindings.Add("Text", bsPDAnTmp, "Exogenitalia", true);
            this.txtANSurgicalCond.DataBindings.Add("Text", bsPDAnTmp, "SurgicalCond_XrayFind", true);
            this.txtANImpressions.DataBindings.Add("Text", bsPDAnTmp, "Impressions", true);
            this.txtANGeneralApperance.DataBindings.Add("Text", bsPDAnTmp, "GeneralApperance", true);

            this.txtANDevelopment.DataBindings.Add("Text", bsPDAnTmp, "Development", true);
            this.txtANHeadConjunctiva.DataBindings.Add("Text", bsPDAnTmp, "HeadConjunctiva", true);
            this.txtANMentality.DataBindings.Add("Text", bsPDAnTmp, "Mentality", true);
            this.txtANPupil.DataBindings.Add("Text", bsPDAnTmp, "Pupil", true);
            this.txtANENT.DataBindings.Add("Text", bsPDAnTmp, "ENT", true);
            this.txtANLightReflex.DataBindings.Add("Text", bsPDAnTmp, "LightReflex", true);

            this.txtANNeck_Thyroid.DataBindings.Add("Text", bsPDAnTmp, "Neck_Thyroid", true);
            this.txtANThorax_ChestWall.DataBindings.Add("Text", bsPDAnTmp, "Thorax_ChestWall", true);
            this.txtANThorax_Lungs.DataBindings.Add("Text", bsPDAnTmp, "Thorax_Lungs", true);
            this.txtANAbdomen_Shape.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Shape", true);
            this.txtANAbdomen_Tenderness.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Tenderness", true);

            this.txtANAbdomen_Liver.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Liver", true);
            this.txtANAbdomen_Spleen.DataBindings.Add("Text", bsPDAnTmp, "Abdomen_Spleen", true);
            this.txtANNutrition.DataBindings.Add("Text", bsPDAnTmp, "Nutrition", true);
            this.txtANSclera.DataBindings.Add("Text", bsPDAnTmp, "Sclera", true);
            this.txtANCooperation.DataBindings.Add("Text", bsPDAnTmp, "Cooperation", true);

            this.txtANLymphNode_Breast.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Breast", true);
            this.txtANLymphNode_Heart.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Heart", true);
            this.txtANLymphNode_Scar.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Scar", true);
            this.txtANLymphNode_PalpableMass.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_PalpableMass", true);
            this.txtANLymphNode_Kidney.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Kidney", true);
            this.txtANLymphNode_Others.DataBindings.Add("Text", bsPDAnTmp, "LymphNode_Others", true);
        }

        private void Reload_Data()
        {
            dtPDAnTmp = UtilitySql.GetDataTable("Select * From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDAnTmp.DataSource = dtPDAnTmp;
        }

        private void btnSaveAn_Click(object sender, EventArgs e)
        {
            bsPDAnTmp.EndEdit();
            UtilitySql.SaveData("Select * From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID, dtPDAnTmp);

            UtilitySql.AppendProcedure("PD_Admission_Note_Confirm", this.txtDocID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();
            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsPDAnTmp.Count > 0)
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

            UtilitySql.ExecSql("Delete From PD_Admission_Note_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_Admission_Note_Tmp (DeptID, BranchID, DocID, DocNo, DocTypeID, PatientID, DocDate, DocTime, UserID, Deleted) " +
                               "Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", 'D-" + vNewID + "', 3, " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            Reload_Data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var vID = txtDocID.Text != "" ? txtDocID.Text : "0";
            if (vID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this entry?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From PD_Admission_Note_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + vID);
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
