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
        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;

        DataTable dtMedicationTmp;
        BindingSource bsMedicationTmp;

        DataTable dtRiskFactor;
        BindingSource bsRiskFactor;

        DataTable dtRelative;
        BindingSource bsRelative;

        DataTable dtLifeStyle;
        BindingSource bsLifeStyle;

        DataTable dtAllergyTmp;
        BindingSource bsAllergyTmp;

        DataTable dtInfection;
        BindingSource bsInfection;

        DataTable dtVaccinationTmp;
        BindingSource bsVaccinationTmp;

        DataTable dtDocument;
        BindingSource bsDocument;

        public Registration()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

                // gPanelInfo
                gPanelInfo.Color1 = Color.Azure;
                gPanelInfo.Color2 = Color.CadetBlue;
                gPanelInfo.Angle = 90f;

                gPanelMedication.Color1 = Color.Azure;
                gPanelMedication.Color2 = Color.CadetBlue;
                gPanelMedication.Angle = 90f;

                gPanelHistory.Color1 = Color.Azure;
                gPanelHistory.Color2 = Color.CadetBlue;
                gPanelHistory.Angle = 90f;

                gPanelRelative.Color1 = Color.Azure;
                gPanelRelative.Color2 = Color.CadetBlue;
                gPanelRelative.Angle = 90f;

                gPanelLifeStyle.Color1 = Color.Azure;
                gPanelLifeStyle.Color2 = Color.CadetBlue;
                gPanelLifeStyle.Angle = 90f;

                gPanelAllergy.Color1 = Color.Azure;
                gPanelAllergy.Color2 = Color.CadetBlue;
                gPanelAllergy.Angle = 90f;

                gPanelInfection.Color1 = Color.Azure;
                gPanelInfection.Color2 = Color.CadetBlue;
                gPanelInfection.Angle = 90f;

                gPanelVaccination.Color1 = Color.Azure;
                gPanelVaccination.Color2 = Color.CadetBlue;
                gPanelVaccination.Angle = 90f;

                gPanelDocument.Color1 = Color.Azure;
                gPanelDocument.Color2 = Color.CadetBlue;
                gPanelDocument.Angle = 90f;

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
            Customize_Theme();
            Default_Load();
            Bind_Data();
            Reload_Data();
        }

        private void Default_Load()
        {
            this.cboDoctor.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name", 0);
            this.cboDoctor.ValueMember = "Person_ID";
            this.cboDoctor.DisplayMember = "Person_Name";

            this.cboMarital.DataSource = UtilitySql.GetDataTable("Select 0 As MID, '' As Name Union Select 1 As MID, 'Single' As Name Union Select 2 As MID, 'Married' As Name", 0);
            this.cboMarital.ValueMember = "MID";
            this.cboMarital.DisplayMember = "Name";

            this.cboGender.DataSource = UtilitySql.GetDataTable("Select 0 As GID, '' As Name Union Select 1 As GID, 'Male' As Name Union Select 2 As GID, 'Female' As Name", 0);
            this.cboGender.ValueMember = "GID";
            this.cboGender.DisplayMember = "Name";

            this.cboBlood.DataSource = UtilitySql.GetDataTable("Select '' As Name Union Select 'A' As Name Union Select 'B' As Name Union Select 'AB' As Name Union Select 'O' As Name", 0);
            this.cboBlood.ValueMember = "Name";
            this.cboBlood.DisplayMember = "Name";

            this.cboVillage.DataSource = UtilitySql.GetDataTable("Select 0 As VillageID, '' As VillageName Union Select VillageID, VillageName From Village Order By VillageName", 0);
            this.cboVillage.ValueMember = "VillageID";
            this.cboVillage.DisplayMember = "VillageName";

            this.cboTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union Select TownshipID, Name From Township Order By Name", 0);
            this.cboTownship.ValueMember = "TownshipID";
            this.cboTownship.DisplayMember = "Name";

            this.cboCity.DataSource = UtilitySql.GetDataTable("Select 0 As CityID, '' As CityName Union Select CityID, CityName From City Order By CityName", 0);
            this.cboCity.ValueMember = "CityID";
            this.cboCity.DisplayMember = "CityName";

            this.cboNation.DataSource = UtilitySql.GetDataTable("Select 0 As Nation_ID, '' As Nationality Union Select Nation_ID, Nationality From Nation Order By Nationality", 0);
            this.cboNation.ValueMember = "Nation_ID";
            this.cboNation.DisplayMember = "Nationality";

            this.cboNDiv.DataSource = UtilitySql.GetDataTable("Select 0 As StateDivisionID, '' As Code Union Select StateDivisionID, Code From State_Division Order By Code", 0);
            this.cboNDiv.ValueMember = "StateDivisionID";
            this.cboNDiv.DisplayMember = "Code";

            this.cboNTsp.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Code Union Select TownshipID, Code From Township Order By Code", 0);
            this.cboNTsp.ValueMember = "TownshipID";
            this.cboNTsp.DisplayMember = "Code";

            this.cboNN.DataSource = UtilitySql.GetDataTable("Select 0 As CitizenType, '' As Code Union Select CitizenType, Code From Citizen_Type Order By Code", 0);
            this.cboNN.ValueMember = "CitizenType";
            this.cboNN.DisplayMember = "Code";

            dtEntryTmp = UtilitySql.GetDataTable("Select * From Patient_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp = new BindingSource();
            bsEntryTmp.DataSource = dtEntryTmp;

            this.dgvCurMedication.AutoGenerateColumns = false;
            this.dgvAllergies.AutoGenerateColumns = false;
            this.dgvVaccination.AutoGenerateColumns = false;

            this.dgvMedHisCboMedicine.DataSource = UtilitySql.GetDataTable("Select 0 As Medicine_ID, '' As Medicine_Name Union Select Medicine_ID, Medicine_Name From Medicine Order By Medicine_Name", 0);
            this.dgvMedHisCboMedicine.ValueMember = "Medicine_ID";
            this.dgvMedHisCboMedicine.DisplayMember = "Medicine_Name";

            this.dgvMedHisCboType.DataSource = UtilitySql.GetDataTable("Select 0 As Type_ID, '' As Type_Name Union Select Type_ID, Type_Name From Medicine_Type Order By Type_Name", 0);
            this.dgvMedHisCboType.ValueMember = "Type_ID";
            this.dgvMedHisCboType.DisplayMember = "Type_Name";

            this.lstRiskFactor.DataSource = UtilitySql.GetDataTable("Select rfd.DiseaseID, d.Name From Risk_Factors_Diseases rfd Join Disease d On rfd.DiseaseID=d.DiseaseID Where rfd.PatientID=" + UtilitySystem.Sys_PatientID, 0);
            this.lstRiskFactor.ValueMember = "DiseaseID";
            this.lstRiskFactor.DisplayMember = "DiseaseName";
        }

        private void Bind_Data()
        {
            this.chkDeleted.DataBindings.Add("Checked", bsEntryTmp, "Deleted", true);
            this.txtPatientID.DataBindings.Add("Text", bsEntryTmp, "PatientID", true);
            this.txtRegNo.DataBindings.Add("Text", bsEntryTmp, "REGNO", true);
            this.txtPregNo.DataBindings.Add("Text", bsEntryTmp, "PREG_NO", true);
            this.txtUPregNo.DataBindings.Add("Text", bsEntryTmp, "U_PREG_NO", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsEntryTmp, "ADMISSION_ID", true);
            this.txtUAdmissionID.DataBindings.Add("Text", bsEntryTmp, "U_ADMISSION_ID", true);
            this.txtUCode.DataBindings.Add("Text", bsEntryTmp, "UCode", true);
            this.dtpRegDate.DataBindings.Add("Value", bsEntryTmp, "Reg_Date", true);
            this.dtpRegTime.DataBindings.Add("Value", bsEntryTmp, "Reg_Time", true);

            this.txtPatientName.DataBindings.Add("Text", bsEntryTmp, "PATIENT_NAME", true);
            this.dtpDOB.DataBindings.Add("Value", bsEntryTmp, "DATE_OF_BIRTH", true);
            this.txtAgeY.DataBindings.Add("Text", bsEntryTmp, "AGE", true);
            this.txtAgeM.DataBindings.Add("Text", bsEntryTmp, "AGE_MONTH", true);
            this.txtAgeD.DataBindings.Add("Text", bsEntryTmp, "AGE_DAY", true);

            this.txtFatherName.DataBindings.Add("Text", bsEntryTmp, "FATHER_NAME", true);
            this.cboMarital.DataBindings.Add("SelectedValue", bsEntryTmp, "MARRIED", true);
            this.txtHeight.DataBindings.Add("Text", bsEntryTmp, "HEIGHT", true);
            this.txtWeight.DataBindings.Add("Text", bsEntryTmp, "BODY_WEIGHT", true);
            this.cboBlood.DataBindings.Add("SelectedValue", bsEntryTmp, "BLOOD_GROUP", true);

            this.cboNDiv.DataBindings.Add("SelectedValue", bsEntryTmp, "NRC_StateDivisionID", true);
            this.cboNTsp.DataBindings.Add("SelectedValue", bsEntryTmp, "NRC_TownshipID", true);
            this.cboNN.DataBindings.Add("SelectedValue", bsEntryTmp, "NRC_CitizenType", true);
            this.txtNRCNo.DataBindings.Add("Text", bsEntryTmp, "NRC_RegNo", true);
            this.txtNRC.DataBindings.Add("Text", bsEntryTmp, "NRC", true);
            this.cboGender.DataBindings.Add("SelectedValue", bsEntryTmp, "SEX", true);
            this.txtContactPerson.DataBindings.Add("Text", bsEntryTmp, "CONTACT_PERSON", true);

            this.txtSpouseName.DataBindings.Add("Text", bsEntryTmp, "Spouse_Name", true);
            this.cboVillage.DataBindings.Add("SelectedValue", bsEntryTmp, "VLG_ID", true);
            this.txtContactPhoneNo.DataBindings.Add("Text", bsEntryTmp, "CONTACT_PHONE", true);

            this.txtPhNo.DataBindings.Add("Text", bsEntryTmp, "PHONE", true);
            this.cboTownship.DataBindings.Add("SelectedValue", bsEntryTmp, "TSP_ID", true);
            this.rtxtAddress.DataBindings.Add("Text", bsEntryTmp, "ADDRESS", true);

            this.txtEmail.DataBindings.Add("Text", bsEntryTmp, "Email", true);
            this.cboCity.DataBindings.Add("SelectedValue", bsEntryTmp, "CITY_ID", true);
            this.rtxtTempAddress.DataBindings.Add("Text", bsEntryTmp, "R_ADDRESS", true);

            this.txtPassportNo.DataBindings.Add("Text", bsEntryTmp, "PASSPORT_NO", true);
            this.cboNation.DataBindings.Add("SelectedValue", bsEntryTmp, "NATIOn_ID", true);
        }

        private void Reload_Data()
        {
            dtEntryTmp = UtilitySql.GetDataTable("Select * From Patient_Tmp Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;

            if (this.txtPatientID.Text != "")
            {
                Load_Detail();
            }
        }

        private void Load_Detail()
        {
            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsMedicationTmp = new BindingSource();
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvCurMedication.DataSource = bsMedicationTmp;

            dtAllergyTmp = UtilitySql.GetDataTable("Select * From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsAllergyTmp = new BindingSource();
            bsAllergyTmp.DataSource = dtAllergyTmp;
            dgvAllergies.DataSource = bsAllergyTmp;

            dtVaccinationTmp = UtilitySql.GetDataTable("Select * From Vaccination_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsVaccinationTmp = new BindingSource();
            bsVaccinationTmp.DataSource = dtVaccinationTmp;
            dgvVaccination.DataSource = bsVaccinationTmp;

            string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + this.txtPatientID.Text);

            string vImgPath = "";
            if (strSex == "1")
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Male.png";
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Female.png";
            }
            this.picPatient.BackgroundImage = new Bitmap(vImgPath);
        }

        private void txtNRCNo_TextChanged(object sender, EventArgs e)
        {
            NRC_Generate();
        }

        private void cboNDiv_SelectedValueChanged(object sender, EventArgs e)
        {
            NRC_Generate();
        }

        private void cboNTsp_SelectedValueChanged(object sender, EventArgs e)
        {
            NRC_Generate();
        }

        private void cboNN_SelectedValueChanged(object sender, EventArgs e)
        {
            NRC_Generate();
        }

        private void NRC_Generate()
        {
            string strDiv = "", strTsp = "", strNN = "", strNRC = "";
            if (this.cboNDiv.Text != "")
            {
                strDiv = this.cboNDiv.Text;
            }
            if (this.cboNTsp.Text != "")
            {
                strTsp = this.cboNTsp.Text;
            }
            if (this.cboNN.Text != "")
            {
                strNN = this.cboNN.Text;
            }
            strNRC = strDiv + "/" + strTsp + "(" + strNN + ")" + this.txtNRCNo.Text;

            this.txtNRC.Text = strNRC;
        }

        private void btnSetAge_Click(object sender, EventArgs e)
        {
            Set_Age();
        }

        private void dtpDOB_ValueChanged(object sender, EventArgs e)
        {
            Set_Age();
        }

        private void Set_Age()
        { 
            if (this.dtpDOB.Value != null)
            {
                this.txtAgeY.Text = UtilitySql.fExecSql("Select dbo.DiffMonthDay_Year('" + this.dtpDOB.Value.ToString("dd-MMM-yyyy") + "', getdate())");
                this.txtAgeM.Text = UtilitySql.fExecSql("Select dbo.DiffMonthDay_Month('" + this.dtpDOB.Value.ToString("dd-MMM-yyyy") + "', getdate())");
                this.txtAgeD.Text = UtilitySql.fExecSql("Select dbo.DiffMonthDay('" + this.dtpDOB.Value.ToString("dd-MMM-yyyy") + "', getdate(),3)");
            }
        }

        private void btnSetBirthDate_Click(object sender, EventArgs e)
        {
            Set_DOB();
        }

        private void Set_DOB()
        {
            string strYear = this.txtAgeY.Text != "" ? this.txtAgeY.Text : "0";
            string strMonth = this.txtAgeM.Text != "" ? this.txtAgeM.Text : "0";
            string strDOB = UtilitySql.fExecSql("Select dbo.DiffMonthDay_Date(" + strYear + ", " + strMonth + ")");
            if (strDOB != "")
            {
                this.dtpDOB.Value = Convert.ToDateTime(strDOB);
            }
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            try
            {
                ctxMenuOptions.Show(btnSaveClose, new Point(0, btnSaveClose.Height));                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsEntryTmp.Count > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSaveClose_Click(null, null);
                }
            }

            // New Patient

            int vNewID = 0;

            Object[] param = { "PatientID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.vTID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From Patient_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Patient_Tmp (PatientID, RegNo, Reg_Date, Reg_Time, User_ID, Deleted) " +
                            " Values (" + vNewID + ", 'R" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");
            
            Reload_Data();

            UtilitySystem.Sys_PatientID = Convert.ToInt32(this.txtPatientID.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtPatientID.Text != "")
            {
                MessageBox.Show("Pls, select the patient first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (MessageBox.Show("Are you sure to delete this patient and associated entries?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.AppendProcedure("Patient_Delete", this.txtPatientID.Text, UtilitySystem.Sys_UserID);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) as return1 From Patient Where PatientID = " + this.txtPatientID.Text)) == 0)
            {
                MessageBox.Show("You need to fill complete data and save this patient first!", "Need To Confirm", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            UtilitySql.AppendProcedure("Patient_Info_Print", this.dtpRegDate.Value.ToString("dd-MMM-yyyy"), this.dtpRegDate.Value.ToString("dd-MMM-yyyy"), -9, -9, -9, -9, -9, -9, "", "", "", this.txtPatientID.Text, UtilitySystem.Sys_UserID);

            EMR_Win.Reports.Report_Viewer rptPrint = new EMR_Win.Reports.Report_Viewer("Patient_Info_Print");
            rptPrint.ShowDialog();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frm = new Patient_Browser();
            frm.ShowDialog();
            if (!UtilitySystem.ChkSkip)
            {
                UtilitySql.AppendProcedure("Patient_EditInsert", UtilitySystem.Sys_PatientID, UtilitySystem.Sys_UserID);
                Reload_Data();
                UtilitySystem.ChkSkip = true;
            }
        }

        private void dgvCurMedication_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.Row.Index;
            Default_Medication_Fill(vRowIndex);
        }

        private void dgvCurMedication_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;
            Default_Medication_Fill(vRowIndex);
        }

        private void dgvCurMedication_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;

            //Code
            if (e.ColumnIndex == 6)
            {
                if (dgvCurMedication[6, vRowIndex].Value.ToString() == "")
                {
                    string vCode = dgvCurMedication[6, vRowIndex].Value.ToString();
                    int vMedicineID = Convert.ToInt32(UtilitySql.fExecSql("Select Medicine_ID From Medicine Where Code='" + vCode + "'"));
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }

            //Code
            if (e.ColumnIndex == 7)
            {
                if (dgvCurMedication[7, vRowIndex].Value.ToString() != "")
                {
                    int vMedicineID = Convert.ToInt32(dgvCurMedication[7, vRowIndex].Value.ToString());
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }
        }

        private void Default_Medication_Fill(int vRowIndex)
        {
            //PatientID
            if (dgvCurMedication[1, vRowIndex].Value == null)
                dgvCurMedication[1, vRowIndex].Value = Convert.ToInt32(txtPatientID.Text);

            //MedicationID
            if (dgvCurMedication[3, vRowIndex].Value == null)
            {
                //New MedicationID
                int vNewID = 0;
                Object[] param = { "MedicationID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());
                dgvCurMedication[3, vRowIndex].Value = vNewID;
            }

            //UserID
            if (dgvCurMedication[4, vRowIndex].Value == null)
                dgvCurMedication[4, vRowIndex].Value = UtilitySystem.Sys_UserID;

            //Updated
            if (dgvCurMedication[5, vRowIndex].Value == null)
                dgvCurMedication[5, vRowIndex].Value = 1;
        }

        private void Get_Medicine_Info(int vRowIndex, int vMedicineID)
        {
            string vCode = UtilitySql.fExecSql("Select Code From Medicine Where Medicine_ID=" + vMedicineID);
            string vDose = UtilitySql.fExecSql("Select Def_Dose From Medicine Where Medicine_ID=" + vMedicineID);
            string vFrequency = UtilitySql.fExecSql("Select Def_Frequency From Medicine Where Medicine_ID=" + vMedicineID);
            string vFUnit = UtilitySql.fExecSql("Select Def_Frequency_Unit From Medicine Where Medicine_ID=" + vMedicineID);
            string vDay = UtilitySql.fExecSql("Select Def_NumOfDay From Medicine Where Medicine_ID=" + vMedicineID);
            string vSpecification = UtilitySql.fExecSql("Select Def_Specification From Medicine Where Medicine_ID=" + vMedicineID);
            string vType = UtilitySql.fExecSql("Select Type From Medicine Where Medicine_ID=" + vMedicineID);

            //Code
            if (dgvCurMedication[6, vRowIndex].Value == null)
                dgvCurMedication[6, vRowIndex].Value = vCode;

            //Medicine
            if (dgvCurMedication[7, vRowIndex].Value == null)
                dgvCurMedication[7, vRowIndex].Value = vMedicineID;

            //Dose
            if (dgvCurMedication[8, vRowIndex].Value == null)
                dgvCurMedication[8, vRowIndex].Value = vDose;

            //Frequency
            if (dgvCurMedication[9, vRowIndex].Value == null)
                dgvCurMedication[9, vRowIndex].Value = vFrequency;

            //Frequency Unit
            if (dgvCurMedication[10, vRowIndex].Value == null)
                dgvCurMedication[10, vRowIndex].Value = vFUnit;

            //NumOfDay
            if (dgvCurMedication[11, vRowIndex].Value == null)
                dgvCurMedication[11, vRowIndex].Value = vDay;

            //Specification
            if (dgvCurMedication[12, vRowIndex].Value == null)
                dgvCurMedication[12, vRowIndex].Value = vSpecification;

            //Medicine_Type_ID
            if (dgvCurMedication[13, vRowIndex].Value == null)
                dgvCurMedication[13, vRowIndex].Value = vType;
        }

        private void dgvCurMedication_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvVaccination_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.Row.Index;
            Default_Vaccination_Fill(vRowIndex);
        }

        private void dgvVaccination_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;
            Default_Vaccination_Fill(vRowIndex);
        }

        private void Default_Vaccination_Fill(int vRowIndex)
        {
            //PatientID
            if (dgvVaccination[1, vRowIndex].Value.ToString() == "")
                dgvVaccination[1, vRowIndex].Value = Convert.ToInt32(txtPatientID.Text);

            //VaccinationID
            if (dgvVaccination[3, vRowIndex].Value.ToString() == "")
            {
                //New VaccinationID
                int vNewID = 0;
                Object[] param = { "VaccinationID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());
                dgvVaccination[3, vRowIndex].Value = vNewID;
            }

            //UserID
            if (dgvVaccination[4, vRowIndex].Value.ToString() == "")
                dgvVaccination[4, vRowIndex].Value = UtilitySystem.Sys_UserID;

            //Updated
            if (dgvVaccination[5, vRowIndex].Value.ToString() == "")
                dgvVaccination[5, vRowIndex].Value = 1;
        }

        private void dgvVaccination_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btnRiskFactorAdd_Click(object sender, EventArgs e)
        {
            Form frmPoupup = new Risk_Factor_Disease();
            frmPoupup.ShowDialog();
        }

        private void btnAddAllergy_Click(object sender, EventArgs e)
        {
            Form frmPoupup = new Registration_Allergies();
            frmPoupup.ShowDialog();
        }

        private void dgvCurMedication_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Form frmPoupup = new Medication_Browser();
            frmPoupup.ShowDialog();
        }

        private void dgvAllergies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Form frmPoupup = new Registration_Allergies();
            frmPoupup.ShowDialog();
        }

        private void lblPreHis3_Click(object sender, EventArgs e)
        {

        }

        private void trvDocument_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void Save_Register()
        {
            bsEntryTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Patient_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

            bsMedicationTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Medication_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtMedicationTmp);

            bsAllergyTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Patient_Allergy_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtAllergyTmp);

            bsVaccinationTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Vaccination_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtVaccinationTmp);

            UtilitySql.AppendProcedure("Patient_Confirm", this.txtPatientID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();
        }

        private void ctxMenuOptions_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            // Get the exact text of the clicked option
            string selectedText = e.ClickedItem.Text;

            // Use a switch statement to run different code for each option
            switch (selectedText)
            {
                case "Save":

                    Save_Register();

                    MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    break;

                case "Save && Close":

                    Save_Register();

                    MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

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
    }
}
