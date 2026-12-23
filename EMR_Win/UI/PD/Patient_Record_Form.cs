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

namespace EMR_Win.UI.PD
{
    public partial class Patient_Record_Form : Form
    {
        int _docId;
        DataTable dtEntry;
        BindingSource bsEntry;

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelHeader.Angle = 90f;

                // gPanelBody
                gPanelBody.Color1 = Color.Azure;
                gPanelBody.Color2 = Color.CadetBlue;
                gPanelBody.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Patient_Record_Form()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Patient_Record_Form(int docId)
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
            UtilitySql.AppendProcedure("PD_Patient_Record_Form_EditInsert", docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void Patient_Record_Form_Load(object sender, EventArgs e)
        {
            //Customize_Theme();
            //Default_Load();
        }

        private void Default_Load()
        {
            Reload_List();

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;

            Bind_Data();
            Reload_Data();
        }

        private void Bind_Data()
        {
            // Header bindings
            this.txtDocID.DataBindings.Add("Text", bsEntry, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntry, "DocNo", true);
            this.dtpDocDate.DataBindings.Add("Value", bsEntry, "DocDate", true);
            this.txtCreateUser.DataBindings.Add("Text", bsEntry, "CreateUser", true);
            this.txtCreateDT.DataBindings.Add("Text", bsEntry, "CreateDT", true);
            this.txtBedNo.DataBindings.Add("Text", bsEntry, "BedNo", true);
            this.cboDoctor.DataBindings.Add("SelectedValue", bsEntry, "DoctorID", true);
            this.txtUserID.DataBindings.Add("Text", bsEntry, "UserID", true);
            this.chkUpdated.DataBindings.Add("Checked", bsEntry, "Updated", true);

            // Page 1 bindings
            this.txtPresentCO.DataBindings.Add("Text", bsEntry, "PresentCO", true);
            this.txtPastHistory.DataBindings.Add("Text", bsEntry, "PastHistory", true);
            this.txtExam_Temp.DataBindings.Add("Text", bsEntry, "Exam_Temp", true);
            this.txtExam_BP1.DataBindings.Add("Text", bsEntry, "Exam_BP1", true);
            this.txtExam_BP2.DataBindings.Add("Text", bsEntry, "Exam_BP2", true);
            this.txtExam_PR.DataBindings.Add("Text", bsEntry, "Exam_PR", true);
            this.txtExam_Heart.DataBindings.Add("Text", bsEntry, "Exam_Heart", true);
            this.txtExam_Lungs.DataBindings.Add("Text", bsEntry, "Exam_Lungs", true);
            this.txtExam_Abdomen.DataBindings.Add("Text", bsEntry, "Exam_Abdomen", true);
            this.txtExam_Others.DataBindings.Add("Text", bsEntry, "Exam_Others", true);
            this.txtExam_AdmDiagnosis.DataBindings.Add("Text", bsEntry, "Exam_AdmDiagnosis", true);
            this.txtHaematology.DataBindings.Add("Text", bsEntry, "Haematology", true);
            this.txtDiabetesProfile.DataBindings.Add("Text", bsEntry, "DiabetesProfile", true);
            this.txtCardiacProfile.DataBindings.Add("Text", bsEntry, "CardiacProfile", true);
            this.txtRenalProfile.DataBindings.Add("Text", bsEntry, "RenalProfile", true);
            this.txtRenalOtherProfile.DataBindings.Add("Text", bsEntry, "RenalOtherProfile", true);
            this.txtLipidProfile.DataBindings.Add("Text", bsEntry, "LipidProfile", true);
            this.txtLiverProfile.DataBindings.Add("Text", bsEntry, "LiverProfile", true);
            this.txtAutoimmune.DataBindings.Add("Text", bsEntry, "Autoimmune", true);
            this.txtImmunofluorescenceAssay.DataBindings.Add("Text", bsEntry, "ImmunofluorescenceAssay", true);

            // Page 2 bindings
            this.txtIronStudy.DataBindings.Add("Text", bsEntry, "IronStudy", true);
            this.txtScreeningTest.DataBindings.Add("Text", bsEntry, "ScreeningTest", true);
            this.txtRoutineExam.DataBindings.Add("Text", bsEntry, "RoutineExam", true);
            this.txtCultureSensitivity.DataBindings.Add("Text", bsEntry, "CultureSensitivity", true);
            this.txtMolecularDiagnosis.DataBindings.Add("Text", bsEntry, "MolecularDiagnosis", true);
            this.txtTumourMaker.DataBindings.Add("Text", bsEntry, "TumourMaker", true);
            this.txtHormones.DataBindings.Add("Text", bsEntry, "Hormones", true);
            this.txtUrinalysis.DataBindings.Add("Text", bsEntry, "Urinalysis", true);
            this.txtUrinalysisOthers.DataBindings.Add("Text", bsEntry, "UrinalysisOthers", true);
            this.txtImmunoAssay.DataBindings.Add("Text", bsEntry, "ImmunoAssay", true);
            this.txtCytology.DataBindings.Add("Text", bsEntry, "Cytology", true);
            this.txtHistology.DataBindings.Add("Text", bsEntry, "Histology", true);
            this.txtImmunohistochemistry.DataBindings.Add("Text", bsEntry, "Immunohistochemistry", true);
            this.txtOtherTests.DataBindings.Add("Text", bsEntry, "OtherTests", true);
            this.txtImagingUSG.DataBindings.Add("Text", bsEntry, "ImagingUSG", true);
            this.txtImagingXRay.DataBindings.Add("Text", bsEntry, "ImagingXRay", true);
            this.txtImagingCT.DataBindings.Add("Text", bsEntry, "ImagingCT", true);
            this.txtImagingMRI.DataBindings.Add("Text", bsEntry, "ImagingMRI", true);
            this.txtImagingOthers.DataBindings.Add("Text", bsEntry, "ImagingOthers", true);

            // Page 3 bindings
            this.txtECG.DataBindings.Add("Text", bsEntry, "ECG", true);
            this.txtECHO.DataBindings.Add("Text", bsEntry, "ECHO", true);
            this.txtFibroscan.DataBindings.Add("Text", bsEntry, "Fibroscan", true);
            this.txtOtherInvestigations.DataBindings.Add("Text", bsEntry, "OtherInvestigations", true);
            this.txtTypeofOperation.DataBindings.Add("Text", bsEntry, "TypeofOperation", true);
            this.txtPreOPCondition.DataBindings.Add("Text", bsEntry, "PreOPCondition", true);
            this.txtPostOPCondition.DataBindings.Add("Text", bsEntry, "PostOPCondition", true);
            this.txtPatientConditionHospital.DataBindings.Add("Text", bsEntry, "PatientConditionHospital", true);
            this.txtDC_Temp.DataBindings.Add("Text", bsEntry, "DC_Temp", true);
            this.txtDC_BP1.DataBindings.Add("Text", bsEntry, "DC_BP1", true);
            this.txtDC_BP2.DataBindings.Add("Text", bsEntry, "DC_BP2", true);
            this.txtDC_PR.DataBindings.Add("Text", bsEntry, "DC_PR", true);
            this.txtDC_Heart.DataBindings.Add("Text", bsEntry, "DC_Heart", true);
            this.txtDC_Lungs.DataBindings.Add("Text", bsEntry, "DC_Lungs", true);
            this.txtDC_Abdomen.DataBindings.Add("Text", bsEntry, "DC_Abdomen", true);
            this.txtDC_Others.DataBindings.Add("Text", bsEntry, "DC_Others", true);
            this.txtDC_Diagnosis.DataBindings.Add("Text", bsEntry, "DC_Diagnosis", true);
            this.txtTreatmentFollowUp.DataBindings.Add("Text", bsEntry, "TreatmentFollowUp", true);
            this.txtRemark_Transfer.DataBindings.Add("Text", bsEntry, "Remark_Transfer", true);
            this.txtRemark_Expire.DataBindings.Add("Text", bsEntry, "Remark_Expire", true);
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry.DataSource = dtEntry;
        }

        private void chkAllDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllDoctor.Checked)
            {
                UtilitySql.FillCombo(this.cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            }
            else
            {
                UtilitySql.FillCombo(this.cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 And Dept_ID=" + UtilitySystem.Sys_DeptID + " Order By Person_Name");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if ((bsEntry.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;

            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From PD_Patient_Record_Form_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(DocID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into PD_Patient_Record_Form_Tmp (DeptID, BranchID, DocID, DocNo, DocDate, DocTime, CreateUser, CreateDT, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", 'D-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();

            this.cboDoctor.SelectedIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this document?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + this.txtDocID.Text);

                btnNew_Click(sender, e);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnSave, new Point(0, btnSave.Height));
        }

        private void ctxMenuOptions_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string selectedText = e.ClickedItem.Text;

            switch (selectedText)
            {
                case "Save":
                    Save_Entry();
                    break;

                case "Save && Close":
                    Save_Entry();
                    this.Close();
                    break;

                case "Close":
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void Save_Entry()
        {
            try
            {
                txtCreateUser.Text = string.IsNullOrEmpty(txtCreateUser.Text) ? UtilitySystem.Sys_UserID.ToString() : txtCreateUser.Text;
                txtCreateDT.Text = string.IsNullOrEmpty(txtCreateDT.Text) ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") : txtCreateDT.Text;

                this.Validate();

                bsEntry.EndEdit();
                if (dtEntry.Rows.Count > 0)
                {
                    this.txtDocID.Text = dtEntry.Rows[0]["DocID"].ToString();
                }
                UtilitySql.SaveData("SELECT * FROM PD_Patient_Record_Form_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                UtilitySql.AppendProcedure("PD_Patient_Record_Form_Confirm", this.txtDocID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSign_Click(object sender, EventArgs e)
        {
            Signature_Canvas cv = new Signature_Canvas();
            cv.ShowDialog();

            if (File.Exists(@"C:\EMR\Tmp\sign_001.bmp"))
            {
                this.chkSignature.Checked = true;
            }
        }
    }
}
