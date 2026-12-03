using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace EMR_Win.UI
{
    public partial class ConsultationEyesCare : Form
    {
        DataTable dtConsultTmp;
        BindingSource bsConsultTmp;

        DataTable dtAllergyTmp;
        BindingSource bsAllergyTmp;

        DataTable dtMedicationTmp;
        BindingSource bsMedicationTmp;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_KEYDOWN = 0x0100;

        private int _vaccinRowIndex = -1;
        private int _vaccinColIndex = -1;
        private bool _cancelVaccinDate = false;

        private bool _isCalendarOpen = false;

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gradientHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gradientHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gradientHeader.Angle = 90f;

                // gPanelInfo

                gradientPanelObservation.Color1 = Color.Azure;
                gradientPanelObservation.Color2 = Color.CadetBlue;
                gradientPanelObservation.Angle = 90f;

                gradientPanelVA.Color1 = Color.Azure;
                gradientPanelVA.Color2 = Color.CadetBlue;
                gradientPanelVA.Angle = 90f;

                gradientPanelConsultation.Color1 = Color.Azure;
                gradientPanelConsultation.Color2 = Color.CadetBlue;
                gradientPanelConsultation.Angle = 90f;

                gradientPanelDoc.Color1 = Color.Azure;
                gradientPanelDoc.Color2 = Color.CadetBlue;
                gradientPanelDoc.Angle = 90f;

                gradientPanelMedication.Color1 = Color.Azure;
                gradientPanelMedication.Color2 = Color.CadetBlue;
                gradientPanelMedication.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public ConsultationEyesCare()
        {
            InitializeComponent();
            Customize_Theme();
        }

        private void ConsultationEyesCare_Load(object sender, EventArgs e)
        {
            Default_Load();
            Load_Detail();
            Bind_Data();
            Search_Patient_Info();
            Search_Visit_Info();
        }

        private void Default_Load()
        {
            dgvMedication.AutoGenerateColumns = false;
            dgvAllergies.AutoGenerateColumns = false;

            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();

            UtilitySql.FillCombo(this.cmbDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cmbConsType, "ConsultType", "Name", "Select ConsultType,Name From Consult_Type Order By Name");
            UtilitySql.FillCombo(this.cboPatientType, "PatientType", "Name", "Select PatientType,Name From Patient_Type Order By Name");
            
            dtConsultTmp = UtilitySql.GetDataTable("Select * From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsConsultTmp = new BindingSource();
            bsConsultTmp.DataSource = dtConsultTmp;

            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsMedicationTmp = new BindingSource();
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvMedication.DataSource = bsMedicationTmp;

            Fill_Tree();
        }

        private int GetRowInt(DataRow row, string colName)
        {
            if (row == null || !row.Table.Columns.Contains(colName)) return 0;
            object val = row[colName];
            if (val == null || val == DBNull.Value) return 0;
            return int.TryParse(val.ToString().Trim(), out int result) ? result : 0;
        }

        private void Ensure_Tmp_Row(DataTable dt)
        {
            if (dt == null || dt.Rows.Count > 0) return;

            int patientID = UtilitySystem.Sys_PatientID;
            int userID = UtilitySystem.Sys_UserID;
            string regNo = UtilitySql.fExecSql("Select ISNULL(RegNo,'') From Patient Where PatientID=" + patientID);
            string uCode = UtilitySql.fExecSql("Select ISNULL(UCode,'') From Patient Where PatientID=" + patientID);
            string strAdm = UtilitySql.fExecSql("Select ISNULL(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
            int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

            DataRow row = dt.NewRow();
            if (dt.Columns.Contains("PatientID")) row["PatientID"] = patientID;
            if (dt.Columns.Contains("UserID")) row["UserID"] = userID;
            if (dt.Columns.Contains("RegNo")) row["RegNo"] = regNo;
            if (dt.Columns.Contains("UCode")) row["UCode"] = uCode;
            if (dt.Columns.Contains("AdmissionID")) row["AdmissionID"] = admissionID;
            if (dt.Columns.Contains("Deleted")) row["Deleted"] = false;
            if (dt.Columns.Contains("Edited")) row["Edited"] = false;
            if (dt.Columns.Contains("CreateUser")) row["CreateUser"] = userID;
            if (dt.Columns.Contains("CreateDT")) row["CreateDT"] = DateTime.Now;

            dt.Rows.Add(row);
        }

        public void Load_Detail()
        {
            dtAllergyTmp = UtilitySql.GetDataTable("Select * From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsAllergyTmp = new BindingSource();
            bsAllergyTmp.DataSource = dtAllergyTmp;
            dgvAllergies.DataSource = bsAllergyTmp;
        }

        private void Fill_Tree()
        {
            this.trvDocument.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            TreeNode nodeParent = trvDocument.Nodes.Add(vKey, vText);

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By CategoryDesp", fillOptions.normal);

            dtTreeChild = new DataTable();

            TreeNode nodeSummray = trvDocument.Nodes.Add("p-0", "Summary Form");

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = trvDocument.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From [PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text +
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

            trvDocument.ExpandAll();
        }

        private static bool FindNode(TreeNode n)
        {
            if (n.Nodes.Count == 0)
                return n.Name == noteID.ToString();
            else
            {
                while (n.Nodes.Count > 0)
                {
                    foreach (TreeNode tn in n.Nodes)
                    {
                        if (tn.Name == noteID.ToString())
                            return true;
                        else
                            n = tn;
                    }
                }
                return false;
            }
        }

        protected void ColorNodes(TreeNode root, Color firstColor, Color secondColor)
        {
            root.ForeColor = root.Index % 2 == 0 ? firstColor : secondColor;

            foreach (TreeNode childNode in root.Nodes)
            {
                Color nextColor = childNode.ForeColor = childNode.Index % 2 == 0 ? firstColor : secondColor;

                if (childNode.Nodes.Count > 0)
                {
                    if (nextColor == firstColor)
                        ColorNodes(childNode, secondColor, firstColor);
                    else
                        ColorNodes(childNode, firstColor, secondColor);
                }
            }
        }

        private void Reload_Data()
        {
            dtConsultTmp = UtilitySql.GetDataTable("Select * From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsConsultTmp.DataSource = dtConsultTmp;
            bsConsultTmp.ResetBindings(false);

            if (dtConsultTmp.Rows.Count > 0)
            {
                this.txtConsultID.Text = dtConsultTmp.Rows[0]["ConsultID"].ToString();
                UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);
            }

            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvMedication.DataSource = bsMedicationTmp;

            Fill_Tree();
        }

        private void Bind_Data()
        {
            this.txtConsultID.DataBindings.Add("Text", bsConsultTmp, "ConsultID", true);
            this.txtConsultNo.DataBindings.Add("Text", bsConsultTmp, "ConsultNo", true);

            this.cmbConsType.DataBindings.Add("SelectedValue", bsConsultTmp, "ConsultType", true);
            this.cboPatientType.DataBindings.Add("SelectedValue", bsConsultTmp, "PatientType", true);

            this.cmbDoctor.DataBindings.Add("SelectedValue", bsConsultTmp, "DoctorID", true);

            // Vitals
            

            // Observation
            this.dtpConsultDate.DataBindings.Add("Value", bsConsultTmp, "CDate", true);
            this.dtpConsultTime.DataBindings.Add("Value", bsConsultTmp, "CTime", true);
            this.richTextComplaint.DataBindings.Add("Text", bsConsultTmp, "Complaint", true);
            this.richTextHOPI.DataBindings.Add("Text", bsConsultTmp, "HOPI", true);
            this.richTextBirthHistory.DataBindings.Add("Text", bsConsultTmp, "Birth_His", true);
            this.richTextFamilyHistory.DataBindings.Add("Text", bsConsultTmp, "Family_His", true);
            
            this.richTextMedicalHistory.DataBindings.Add("Text", bsConsultTmp, "Med_His", true);
            this.richTextPastHistory.DataBindings.Add("Text", bsConsultTmp, "POphthalmic_His", true);
            this.richTextDrugHistory.DataBindings.Add("Text", bsConsultTmp, "Drug_His", true);
            this.richTextCurrentMedication.DataBindings.Add("Text", bsConsultTmp, "Current_Med", true);
            this.richTextAllergy.DataBindings.Add("Text", bsConsultTmp, "Allergy", true);

            // Visual Acuity
            this.txtVisualOD.DataBindings.Add("Text", bsConsultTmp, "Visual_OD", true);
            this.txtVisualOS.DataBindings.Add("Text", bsConsultTmp, "Visual_OS", true);
            this.txtVisualPH1.DataBindings.Add("Text", bsConsultTmp, "Visual_PH1", true);
            this.txtVisualPH2.DataBindings.Add("Text", bsConsultTmp, "Visual_PH2", true);
            this.txtIOPOD.DataBindings.Add("Text", bsConsultTmp, "IOP_OD", true);
            this.txtIOPOS.DataBindings.Add("Text", bsConsultTmp, "IOP_OS", true);
            this.txtCCTOD.DataBindings.Add("Text", bsConsultTmp, "CCT_OD", true);
            this.txtCCTOS.DataBindings.Add("Text", bsConsultTmp, "CCT_OS", true);

            this.txtOphExamLidL.DataBindings.Add("Text", bsConsultTmp, "Exam_LidL", true);
            this.txtOphExamLidR.DataBindings.Add("Text", bsConsultTmp, "Exam_LidR", true);
            this.txtConjL.DataBindings.Add("Text", bsConsultTmp, "Exam_ConjunL", true);
            this.txtConjR.DataBindings.Add("Text", bsConsultTmp, "Exam_ConjunR", true);
            this.txtCorneaL.DataBindings.Add("Text", bsConsultTmp, "Exam_CorneaL", true);
            this.txtCorneaR.DataBindings.Add("Text", bsConsultTmp, "Exam_CorneaR", true);
            this.txtACL.DataBindings.Add("Text", bsConsultTmp, "Exam_ACL", true);
            this.txtACR.DataBindings.Add("Text", bsConsultTmp, "Exam_ACR", true);
            this.txtPupilL.DataBindings.Add("Text", bsConsultTmp, "Exam_PupilL", true);
            this.txtPupilR.DataBindings.Add("Text", bsConsultTmp, "Exam_PupilR", true);
            this.txtLensL.DataBindings.Add("Text", bsConsultTmp, "Exam_LensL", true);
            this.txtLensR.DataBindings.Add("Text", bsConsultTmp, "Exam_LensR", true);
            this.txtVitreousL.DataBindings.Add("Text", bsConsultTmp, "Exam_VitreousL", true);
            this.txtVitreousR.DataBindings.Add("Text", bsConsultTmp, "Exam_VitreousR", true);
            this.txtODCDL.DataBindings.Add("Text", bsConsultTmp, "Exam_ODCDL", true);
            this.txtODCDR.DataBindings.Add("Text", bsConsultTmp, "Exam_ODCDR", true);
            this.txtFundusL.DataBindings.Add("Text", bsConsultTmp, "Exam_FundusL", true);
            this.txtFundusR.DataBindings.Add("Text", bsConsultTmp, "Exam_FundusR", true);
            this.txtRefractionL.DataBindings.Add("Text", bsConsultTmp, "Exam_RefractionL", true);
            this.txtRefractionR.DataBindings.Add("Text", bsConsultTmp, "Exam_RefractionR", true);
            this.txtEOML.DataBindings.Add("Text", bsConsultTmp, "Exam_EOML", true);
            this.txtEOMR.DataBindings.Add("Text", bsConsultTmp, "Exam_EOMR", true);

            // Consultation
            this.richTextAssessments.DataBindings.Add("Text", bsConsultTmp, "Orthoptic_Assess", true);
            this.richTextProblems.DataBindings.Add("Text", bsConsultTmp, "Problems", true);
            this.richTextImpression.DataBindings.Add("Text", bsConsultTmp, "Impression", true);
            this.richTextManagePlan.DataBindings.Add("Text", bsConsultTmp, "Manage_Plan", true);
            this.richTextDiagnosis.DataBindings.Add("Text", bsConsultTmp, "Diagnosis", true);

            // Medication
            this.dtVisitDate.DataBindings.Add("Value", bsConsultTmp, "TreatmentDate", true);
            this.dtAppointmentDate.DataBindings.Add("Value", bsConsultTmp, "AppointmentDate", true);
            this.richTextBoxTreatment.DataBindings.Add("Text", bsConsultTmp, "Treatment", true);
            this.richTextBoxSpecial.DataBindings.Add("Text", bsConsultTmp, "Instruction", true);
            this.richTextBoxRefer.DataBindings.Add("Text", bsConsultTmp, "ReferTo", true);
        }

        private void Search_Patient_Info()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();
            this.lblName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblRegNo.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblAge.Text = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + this.txtPatientID.Text);
        }

        private void Search_Visit_Info()
        {
            this.txtConsultID.Text = UtilitySystem.Sys_ConsultID.ToString();
            this.txtConsultNo.Text = UtilitySql.fExecSql("Select ConsultNo From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Vitals

            // Observation
            string strCDate = UtilitySql.fExecSql("Select CDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strCTime = UtilitySql.fExecSql("Select CTime From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strCDate = strCDate != "" ? strCDate : DateTime.Today.ToString("dd/MM/yyyy");
            strCTime = strCTime != "" ? strCTime : DateTime.Now.ToString("dd/MM/yyyy hh:mm");
            this.dtpConsultDate.Value = Convert.ToDateTime(strCDate);
            this.dtpConsultTime.Value = Convert.ToDateTime(strCTime);
            this.richTextComplaint.Text = UtilitySql.fExecSql("Select Complaint From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextHOPI.Text = UtilitySql.fExecSql("Select HOPI From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBirthHistory.Text = UtilitySql.fExecSql("Select Birth_His From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextFamilyHistory.Text = UtilitySql.fExecSql("Select Family_His From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextMedicalHistory.Text = UtilitySql.fExecSql("Select Med_His From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextPastHistory.Text = UtilitySql.fExecSql("Select POphthalmic_His From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextDrugHistory.Text = UtilitySql.fExecSql("Select Drug_His From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextCurrentMedication.Text = UtilitySql.fExecSql("Select Current_Med From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextAllergy.Text = UtilitySql.fExecSql("Select Allergy From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            
            // Visual Acuity
            this.txtVisualOD.Text = UtilitySql.fExecSql("Select Visual_OD From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtVisualOS.Text = UtilitySql.fExecSql("Select Visual_OS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtVisualPH1.Text = UtilitySql.fExecSql("Select Visual_PH1 From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtVisualPH2.Text = UtilitySql.fExecSql("Select Visual_PH2 From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtIOPOD.Text = UtilitySql.fExecSql("Select IOP_OD From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtIOPOS.Text = UtilitySql.fExecSql("Select IOP_OS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtCCTOD.Text = UtilitySql.fExecSql("Select CCT_OD From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtCCTOS.Text = UtilitySql.fExecSql("Select CCT_OS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            this.txtOphExamLidL.Text = UtilitySql.fExecSql("Select Exam_LidL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtOphExamLidR.Text = UtilitySql.fExecSql("Select Exam_LidR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtConjL.Text = UtilitySql.fExecSql("Select Exam_ConjunL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtConjR.Text = UtilitySql.fExecSql("Select Exam_ConjunR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtCorneaL.Text = UtilitySql.fExecSql("Select Exam_CorneaL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtCorneaR.Text = UtilitySql.fExecSql("Select Exam_CorneaR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtACL.Text = UtilitySql.fExecSql("Select Exam_ACL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtACR.Text = UtilitySql.fExecSql("Select Exam_ACR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtPupilL.Text = UtilitySql.fExecSql("Select Exam_PupilL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtPupilR.Text = UtilitySql.fExecSql("Select Exam_PupilR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtLensL.Text = UtilitySql.fExecSql("Select Exam_LensL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtLensR.Text = UtilitySql.fExecSql("Select Exam_LensR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtVitreousL.Text = UtilitySql.fExecSql("Select Exam_VitreousL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtVitreousR.Text = UtilitySql.fExecSql("Select Exam_VitreousR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtODCDL.Text = UtilitySql.fExecSql("Select Exam_ODCDL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtODCDR.Text = UtilitySql.fExecSql("Select Exam_ODCDR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtFundusL.Text = UtilitySql.fExecSql("Select Exam_FundusL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtFundusR.Text = UtilitySql.fExecSql("Select Exam_FundusR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtRefractionL.Text = UtilitySql.fExecSql("Select Exam_RefractionL From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtRefractionR.Text = UtilitySql.fExecSql("Select Exam_RefractionR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtEOML.Text = UtilitySql.fExecSql("Select Exam_EOML From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtEOMR.Text = UtilitySql.fExecSql("Select Exam_EOMR From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Consultation
            this.richTextAssessments.Text = UtilitySql.fExecSql("Select Orthoptic_Assess From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextProblems.Text = UtilitySql.fExecSql("Select Problems From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextImpression.Text = UtilitySql.fExecSql("Select Impression From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextManagePlan.Text = UtilitySql.fExecSql("Select Manage_Plan From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextDiagnosis.Text = UtilitySql.fExecSql("Select Diagnosis From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Medication
            string strTDate = UtilitySql.fExecSql("Select TreatmentDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strADate = UtilitySql.fExecSql("Select AppointmentDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strTDate = strTDate != "" ? strTDate : DateTime.Today.ToString("dd/MM/yyyy");
            strADate = strADate != "" ? strADate : DateTime.Today.ToString("dd/MM/yyyy");
            this.dtVisitDate.Value = Convert.ToDateTime(strTDate);
            this.dtAppointmentDate.Value = Convert.ToDateTime(strADate);
            this.richTextBoxTreatment.Text = UtilitySql.fExecSql("Select Treatment From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxSpecial.Text = UtilitySql.fExecSql("Select Instruction From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxRefer.Text = UtilitySql.fExecSql("Select ReferTo From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if ((bsConsultTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;

            Object[] param = { "ConsultID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(
                "Insert Into Consult_Tmp (ConsultID, ConsultNo, TreatmentDate, AppointmentDate, VitalsDate, VitalsTime, CDate, CTime, PatientID, DeptID, BranchID, UserID, Updated) " +
                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();

            this.cmbDoctor.SelectedIndex = -1;
            this.cmbConsType.SelectedIndex = -1;
            this.cboPatientType.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnSave, new Point(0, btnSave.Height));
        }

        private void Save_Entry()
        {
            try
            {
                this.Validate();

                bsConsultTmp.EndEdit();
                if (dtConsultTmp.Rows.Count > 0)
                {
                    this.txtConsultID.Text = dtConsultTmp.Rows[0]["ConsultID"].ToString();
                }
                UtilitySql.SaveData("SELECT * FROM Consult_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtConsultTmp);

                bsAllergyTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM Patient_Allergy_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtAllergyTmp);

                bsMedicationTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM Medication_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtMedicationTmp);

                UtilitySql.AppendProcedure("Consult_Confirm", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this visit/consult?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Consult Where ConsultID=" + this.txtConsultID.Text);
                UtilitySql.ExecSql("Delete From Medication Where ConsultID=" + this.txtConsultID.Text);

                int vNewID = 0;

                Object[] param = { "ConsultID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
                vNewID = Int32.Parse(param[1].ToString());

                UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Consult_Tmp (ConsultID, ConsultNo, CDate, CTime, PatientID, DeptID, BranchID, UserID, Updated) " +
                                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + UtilitySystem.Sys_UserID + ", 1)");

                Reload_Data();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frm = new Consult_Browser();
            frm.ShowDialog();
            if (!UtilitySystem.ChkSkip)
            {
                UtilitySql.AppendProcedure("Consult_EditInsert", UtilitySystem.Sys_SelectedConsultID, UtilitySystem.Sys_UserID);
                Reload_Data();
                UtilitySystem.ChkSkip = true;
            }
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

        private void panelLabResult_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDocScan_Click(object sender, EventArgs e)
        {
            Form frmPopup = new frmImage();
            frmPopup.ShowDialog();
        }

        private void cmbDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Show_Doctor_Spec();
        }

        private void Show_Doctor_Spec()
        {
            if (this.cmbDoctor.SelectedValue == null || this.cmbDoctor.SelectedValue is DataRowView)
            {
                this.lblSpec.Text = "";
                return;
            }

            if (int.TryParse(this.cmbDoctor.SelectedValue.ToString(), out int doctorID))
            {
                string spec = UtilitySql.fExecSql(
                    "Select ISNULL(ds.Doctor_Special_Name, '') " +
                    "From Person p " +
                    "Left Join Doctor_Special ds On p.Doctor_Special_ID = ds.Doctor_Special_ID " +
                    "Where p.Person_ID=" + doctorID);

                this.lblSpec.Text = spec;
            }
            else
            {
                this.lblSpec.Text = "";
            }
        }

        private void btnEditInfection_Click(object sender, EventArgs e)
        {

        }

        private void btnAddAllergy_Click(object sender, EventArgs e)
        {
            Form frmPoupup = new Registration_Allergies();
            frmPoupup.ShowDialog();

            dtAllergyTmp = UtilitySql.GetDataTable("Select * From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsAllergyTmp.DataSource = dtAllergyTmp;
            dgvAllergies.DataSource = bsAllergyTmp;
        }

        private void btnRemoveAllergy_Click(object sender, EventArgs e)
        {
            var vPAllergyID = dgvAllergies.CurrentRow.Cells["dgvAllergyTxtPAllergyID"].Value != DBNull.Value ? dgvAllergies.CurrentRow.Cells["dgvAllergyTxtPAllergyID"].Value.ToString() : "0";
            if (vPAllergyID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this allergy row?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And MedicationID=" + vPAllergyID);

                    dtAllergyTmp = UtilitySql.GetDataTable("Select * From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsAllergyTmp.DataSource = dtAllergyTmp;
                    dgvAllergies.DataSource = bsAllergyTmp;
                }
            }
            else
            {
                MessageBox.Show("Pls select allergy row first!");
                return;
            }
        }

        private void dgvAllergies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Form frmPoupup = new Registration_Allergies();
            frmPoupup.ShowDialog();
        }
    }
}