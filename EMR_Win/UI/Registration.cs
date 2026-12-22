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

        DataTable dtPInfection;
        BindingSource bsPInfection;

        DataTable dtVaccinationTmp;
        BindingSource bsVaccinationTmp;

        DataTable dtDocument;
        BindingSource bsDocument;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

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
            tabRegisteration.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabRegisteration.DrawItem += tabRegisteration_DrawItem;

            Customize_Theme();
            Default_Load();
            Reload_Data();
            Bind_Data();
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

            this.dgvMedHisCboFrequencyUnit.DataSource = UtilitySql.GetDataTable(
                                        "Select FUnit_ID, ISNULL(FUnit_Name, '') As FUnit_Name From Frequency_Unit Where ISNULL(Active, 1) <> 0 Order By FUnit_ID",
                                        fillOptions.normal);
            this.dgvMedHisCboFrequencyUnit.ValueMember = "FUnit_ID";
            this.dgvMedHisCboFrequencyUnit.DisplayMember = "FUnit_Name";

            this.dgvMedHisCboType.DataSource = UtilitySql.GetDataTable("Select 0 As Type_ID, '' As Type_Name Union Select Type_ID, Type_Name From Medicine_Type Order By Type_Name", 0);
            this.dgvMedHisCboType.ValueMember = "Type_ID";
            this.dgvMedHisCboType.DisplayMember = "Type_Name";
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

            // Relative

            this.txtCancer.DataBindings.Add("Text", bsRelative, "Cancer", true);
            this.txtDiabetes.DataBindings.Add("Text", bsRelative, "Diabetes", true);
            this.txtHeartProblems.DataBindings.Add("Text", bsRelative, "HeartProblems", true);
            this.txtEpilepsy.DataBindings.Add("Text", bsRelative, "Epilepsy", true);
            this.txtSuicide.DataBindings.Add("Text", bsRelative, "Suicide", true);
            this.txtTuberculosis.DataBindings.Add("Text", bsRelative, "Tuberculosis", true);
            this.txtHighBloodPressure.DataBindings.Add("Text", bsRelative, "HighBloodPressure", true);
            this.txtStroke.DataBindings.Add("Text", bsRelative, "Stroke", true);
            this.txtMentalIllness.DataBindings.Add("Text", bsRelative, "MentalIllness", true);
            this.txtOtherRelative.DataBindings.Add("Text", bsRelative, "Other", true);

            // LifeStyle

            this.txtTobacco.DataBindings.Add("Text", bsLifeStyle, "TobaccoDesp", true);
            this.txtCoffee.DataBindings.Add("Text", bsLifeStyle, "CoffeeDesp", true);
            this.txtAlcohol.DataBindings.Add("Text", bsLifeStyle, "AlcoholDesp", true);
            this.txtRecreationalDrugs.DataBindings.Add("Text", bsLifeStyle, "RecreationalDrugsDesp", true);
            this.txtCounseling.DataBindings.Add("Text", bsLifeStyle, "CounselingDesp", true);
            this.txtExercisePatterns.DataBindings.Add("Text", bsLifeStyle, "ExercisePatternsDesp", true);
            this.txtHazardousActivities.DataBindings.Add("Text", bsLifeStyle, "HazardousActivitiesDesp", true);
            this.txtSleepPatterns.DataBindings.Add("Text", bsLifeStyle, "SleepPatternsDesp", true);
            this.txtSeatbeltUse.DataBindings.Add("Text", bsLifeStyle, "SeatbeltUseDesp", true);
            this.txtOtherLifeStyle.DataBindings.Add("Text", bsLifeStyle, "Other", true);

            this.txtTobaccoStatus.DataBindings.Add("Text", bsLifeStyle, "Tobacco", true);
            this.txtCoffeeStatus.DataBindings.Add("Text", bsLifeStyle, "Coffee", true);
            this.txtAlcoholStatus.DataBindings.Add("Text", bsLifeStyle, "Alcohol", true);
            this.txtRecreationalDrugsStatus.DataBindings.Add("Text", bsLifeStyle, "RecreationalDrugs", true);
            this.txtCounselingStatus.DataBindings.Add("Text", bsLifeStyle, "Counseling", true);
            this.txtExercisePatternsStatus.DataBindings.Add("Text", bsLifeStyle, "ExercisePatterns", true);
            this.txtHazardousActivitiesStatus.DataBindings.Add("Text", bsLifeStyle, "HazardousActivities", true);

            this.dtpTobacco.DataBindings.Add("Value", bsLifeStyle, "TobaccoQuitDate", true);
            this.dtpCoffee.DataBindings.Add("Value", bsLifeStyle, "CoffeeQuitDate", true);
            this.dtpAlcohol.DataBindings.Add("Value", bsLifeStyle, "AlcoholQuitDate", true);
            this.dtpRDrug.DataBindings.Add("Value", bsLifeStyle, "RecreationalDrugsQuitDate", true);
            this.dtpCounseling.DataBindings.Add("Value", bsLifeStyle, "CounselingQuitDate", true);
            this.dtpExercise.DataBindings.Add("Value", bsLifeStyle, "ExercisePatternsQuitDate", true);
            this.dtpHazard.DataBindings.Add("Value", bsLifeStyle, "HazardousActivitiesQuitDate", true);

            Load_LifeStyle_Status_Check();
        }

        private void Reload_Data()
        {
            dtEntryTmp = UtilitySql.GetDataTable("Select * From Patient_Tmp Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;

            Load_Detail();
        }

        private void Load_Detail()
        {
            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By RegDate, Code", fillOptions.normal);
            bsMedicationTmp = new BindingSource();
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvCurMedication.DataSource = bsMedicationTmp;

            this.lstRiskFactor.DataSource = UtilitySql.GetDataTable("Select rfd.DiseaseID, d.Name From Risk_Factors_Diseases_Tmp rfd Join Disease d On rfd.DiseaseID=d.DiseaseID Where rfd.UserID=" + UtilitySystem.Sys_UserID, 0);
            this.lstRiskFactor.ValueMember = "DiseaseID";
            this.lstRiskFactor.DisplayMember = "Name";

            dtRelative = UtilitySql.GetDataTable("Select * From History_Relative_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsRelative = new BindingSource();
            bsRelative.DataSource = dtRelative;

            //foreach (DataRow drRelative in dtRelative.Rows)
            //{
            //    txtCancer.Text = drRelative["Cancer"] != DBNull.Value ? drRelative["Cancer"].ToString() : "";
            //    txtDiabetes.Text = drRelative["Diabetes"] != DBNull.Value ? drRelative["Diabetes"].ToString() : "";
            //    txtHeartProblems.Text = drRelative["HeartProblems"] != DBNull.Value ? drRelative["HeartProblems"].ToString() : "";
            //    txtEpilepsy.Text = drRelative["Epilepsy"] != DBNull.Value ? drRelative["Epilepsy"].ToString() : "";
            //    txtSuicide.Text = drRelative["Suicide"] != DBNull.Value ? drRelative["Suicide"].ToString() : "";
            //    txtTuberculosis.Text = drRelative["Tuberculosis"] != DBNull.Value ? drRelative["Tuberculosis"].ToString() : "";
            //    txtHighBloodPressure.Text = drRelative["HighBloodPressure"] != DBNull.Value ? drRelative["HighBloodPressure"].ToString() : "";
            //    txtStroke.Text = drRelative["Stroke"] != DBNull.Value ? drRelative["Stroke"].ToString() : "";
            //    txtMentalIllness.Text = drRelative["MentalIllness"] != DBNull.Value ? drRelative["MentalIllness"].ToString() : "";
            //    txtOtherRelative.Text = drRelative["Other"] != DBNull.Value ? drRelative["Other"].ToString() : "";
            //}

            dtLifeStyle = UtilitySql.GetDataTable("Select * From History_Lifestyle_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsLifeStyle = new BindingSource();
            bsLifeStyle.DataSource = dtLifeStyle;

            int vTobacco = 0, vCoffee = 0, vAlcohol = 0, vRecreationalDrugs = 0, vCounseling = 0, vExercisePatterns = 0, vHazardousActivities = 0;
            string vTobaccoQDateStr = "";
            string vCoffeeQDateStr = "";
            string vAlcoholQDateStr = "";
            string vRecreationalDrugsQDateStr = "";
            string vCounselingQDateStr = "";
            string vExercisePatternsQDateStr = "";
            string vHazardousActivitiesQDateStr = "";

            Load_LifeStyle_Status_Check();

            //foreach (DataRow drLife in dtLifeStyle.Rows)
            //{
            //    vTobacco = drLife["Tobacco"] != DBNull.Value ? Convert.ToInt32(drLife["Tobacco"]) : 0;
            //    txtTobacco.Text = drLife["TobaccoDesp"] != DBNull.Value ? drLife["TobaccoDesp"].ToString() : "";
            //    vTobaccoQDateStr = drLife["TobaccoQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["TobaccoQuitDate"]).ToString("dd-MMM-yy") : "";

            //    vCoffee = drLife["Coffee"] != DBNull.Value ? Convert.ToInt32(drLife["Coffee"]) : 0;
            //    txtCoffee.Text = drLife["CoffeeDesp"] != DBNull.Value ? drLife["CoffeeDesp"].ToString() : "";
            //    vCoffeeQDateStr = drLife["CoffeeQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["CoffeeQuitDate"]).ToString("dd-MMM-yy") : "";

            //    vAlcohol = drLife["Alcohol"] != DBNull.Value ? Convert.ToInt32(drLife["Alcohol"]) : 0;
            //    txtAlcohol.Text = drLife["AlcoholDesp"] != DBNull.Value ? drLife["AlcoholDesp"].ToString() : "";
            //    vAlcoholQDateStr = drLife["AlcoholQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["AlcoholQuitDate"]).ToString("dd-MMM-yy") : "";

            //    vRecreationalDrugs = drLife["RecreationalDrugs"] != DBNull.Value ? Convert.ToInt32(drLife["RecreationalDrugs"]) : 0;
            //    txtRecreationalDrugs.Text = drLife["RecreationalDrugsDesp"] != DBNull.Value ? drLife["RecreationalDrugsDesp"].ToString() : "";
            //    vRecreationalDrugsQDateStr = drLife["RecreationalDrugsQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["RecreationalDrugsQuitDate"]).ToString("dd-MMM-yy") : "";

            //    vCounseling = drLife["Counseling"] != DBNull.Value ? Convert.ToInt32(drLife["Counseling"]) : 0;
            //    txtCounseling.Text = drLife["CounselingDesp"] != DBNull.Value ? drLife["CounselingDesp"].ToString() : "";
            //    vCounselingQDateStr = drLife["CounselingQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["CounselingQuitDate"]).ToString("dd-MMM-yy") : "";

            //    vExercisePatterns = drLife["ExercisePatterns"] != DBNull.Value ? Convert.ToInt32(drLife["ExercisePatterns"]) : 0;
            //    txtExercisePatterns.Text = drLife["ExercisePatternsDesp"] != DBNull.Value ? drLife["ExercisePatternsDesp"].ToString() : "";
            //    vExercisePatternsQDateStr = drLife["ExercisePatternsQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["ExercisePatternsQuitDate"]).ToString("dd-MMM-yy") : "";

            //    vHazardousActivities = drLife["HazardousActivities"] != DBNull.Value ? Convert.ToInt32(drLife["HazardousActivities"]) : 0;
            //    txtHazardousActivities.Text = drLife["HazardousActivitiesDesp"] != DBNull.Value ? drLife["HazardousActivitiesDesp"].ToString() : "";
            //    vHazardousActivitiesQDateStr = drLife["HazardousActivitiesQuitDate"] != DBNull.Value ? Convert.ToDateTime(drLife["HazardousActivitiesQuitDate"]).ToString("dd-MMM-yy") : "";

            //    txtSleepPatterns.Text = drLife["SleepPatternsDesp"] != DBNull.Value ? drLife["SleepPatternsDesp"].ToString() : "";
            //    txtSeatbeltUse.Text = drLife["SeatbeltUseDesp"] != DBNull.Value ? drLife["SeatbeltUseDesp"].ToString() : "";
            //    txtOtherLifeStyle.Text = drLife["Other"] != DBNull.Value ? drLife["Other"].ToString() : "";
            //}

            //if (vTobacco == 1) { txtTobaccoStatus.Text = "Current"; }
            //else if (vTobacco == 2) { txtTobaccoStatus.Text = "Quit (" + vTobaccoQDateStr + ")"; }
            //else if (vTobacco == 3) { txtTobaccoStatus.Text = "Never"; }
            //else if (vTobacco == 4) { txtTobaccoStatus.Text = "N/A"; }

            //if (vCoffee == 1) { txtCoffeeStatus.Text = "Current"; }
            //else if (vCoffee == 2) { txtCoffeeStatus.Text = "Quit (" + vCoffeeQDateStr + ")"; }
            //else if (vCoffee == 3) { txtCoffeeStatus.Text = "Never"; }
            //else if (vCoffee == 4) { txtCoffeeStatus.Text = "N/A"; }

            //if (vAlcohol == 1) { txtAlcoholStatus.Text = "Current"; }
            //else if (vAlcohol == 2) { txtAlcoholStatus.Text = "Quit (" + vAlcoholQDateStr + ")"; }
            //else if (vAlcohol == 3) { txtAlcoholStatus.Text = "Never"; }
            //else if (vAlcohol == 4) { txtAlcoholStatus.Text = "N/A"; }

            //if (vRecreationalDrugs == 1) { txtRecreationalDrugsStatus.Text = "Current"; }
            //else if (vRecreationalDrugs == 2) { txtRecreationalDrugsStatus.Text = "Quit (" + vRecreationalDrugsQDateStr + ")"; }
            //else if (vRecreationalDrugs == 3) { txtRecreationalDrugsStatus.Text = "Never"; }
            //else if (vRecreationalDrugs == 4) { txtRecreationalDrugsStatus.Text = "N/A"; }

            //if (vCounseling == 1) { txtCounselingStatus.Text = "Current"; }
            //else if (vCounseling == 2) { txtCounselingStatus.Text = "Quit (" + vCounselingQDateStr + ")"; }
            //else if (vCounseling == 3) { txtCounselingStatus.Text = "Never"; }
            //else if (vCounseling == 4) { txtCounselingStatus.Text = "N/A"; }

            //if (vExercisePatterns == 1) { txtExercisePatternsStatus.Text = "Current"; }
            //else if (vExercisePatterns == 2) { txtExercisePatternsStatus.Text = "Quit (" + vExercisePatternsQDateStr + ")"; }
            //else if (vExercisePatterns == 3) { txtExercisePatternsStatus.Text = "Never"; }
            //else if (vExercisePatterns == 4) { txtExercisePatternsStatus.Text = "N/A"; }

            //if (vHazardousActivities == 1) { txtHazardousActivitiesStatus.Text = "Current"; }
            //else if (vHazardousActivities == 2) { txtHazardousActivitiesStatus.Text = "Quit (" + vHazardousActivitiesQDateStr + ")"; }
            //else if (vHazardousActivities == 3) { txtHazardousActivitiesStatus.Text = "Never"; }
            //else if (vHazardousActivities == 4) { txtHazardousActivitiesStatus.Text = "N/A"; }

            dtAllergyTmp = UtilitySql.GetDataTable("Select * From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsAllergyTmp = new BindingSource();
            bsAllergyTmp.DataSource = dtAllergyTmp;
            dgvAllergies.DataSource = bsAllergyTmp;

            UtilitySql.ExecSql("Delete From Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Patient_Infection_Tmp (PatientID, InfectionID, InfectionName, UserID) " +
                                " Select " + UtilitySystem.Sys_PatientID + ", InfectionID, Name, " + UtilitySystem.Sys_UserID + " From Infection");

            UtilitySql.ExecSql("Update Patient_Infection_Tmp Set Selected=1 From Patient_Infection_Tmp tmp Join Patient_Infection pi On tmp.PatientID=pi.PatientID And tmp.InfectionID=pi.InfectionID Where tmp.UserID=" + UtilitySystem.Sys_UserID);

            dtPInfection = UtilitySql.GetDataTable("SELECT * FROM Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID + " Order By InfectionName", fillOptions.normal);

            if (bsPInfection == null)
            {
                bsPInfection = new BindingSource();
            }
            bsPInfection.DataSource = dtPInfection;

            this.chkLstInfection.DataSource = bsPInfection;
            this.chkLstInfection.DisplayMember = "InfectionName";
            this.chkLstInfection.ValueMember = "InfectionID";

            for (int i = 0; i < dtPInfection.Rows.Count; i++)
            {
                object val = dtPInfection.Rows[i]["Selected"];
                bool isChecked = val != DBNull.Value && Convert.ToInt32(val) == 1;
                this.chkLstInfection.SetItemChecked(i, isChecked);
            }

            dtVaccinationTmp = UtilitySql.GetDataTable("Select * From Vaccination_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsVaccinationTmp = new BindingSource();
            bsVaccinationTmp.DataSource = dtVaccinationTmp;
            dgvVaccination.DataSource = bsVaccinationTmp;

            Fill_Tree();

            string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);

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

        private void Load_LifeStyle_Status_Check()
        {
            int vTobacco = 0, vCoffee = 0, vAlcohol = 0, vRecreationalDrugs = 0, vCounseling = 0, vExercisePatterns = 0, vHazardousActivities = 0;
            
            vTobacco = string.IsNullOrEmpty(txtTobaccoStatus.Text) || string.IsNullOrWhiteSpace(txtTobaccoStatus.Text) ? 0 : Convert.ToInt32(txtTobaccoStatus.Text);
            vCoffee = string.IsNullOrEmpty(txtCoffeeStatus.Text) || string.IsNullOrWhiteSpace(txtCoffeeStatus.Text) ? 0 : Convert.ToInt32(txtCoffeeStatus.Text);
            vAlcohol = string.IsNullOrEmpty(txtAlcoholStatus.Text) || string.IsNullOrWhiteSpace(txtAlcoholStatus.Text) ? 0 : Convert.ToInt32(txtAlcoholStatus.Text);
            vRecreationalDrugs = string.IsNullOrEmpty(txtRecreationalDrugsStatus.Text) || string.IsNullOrWhiteSpace(txtRecreationalDrugsStatus.Text) ? 0 : Convert.ToInt32(txtRecreationalDrugsStatus.Text);
            vCounseling = string.IsNullOrEmpty(txtCounselingStatus.Text) || string.IsNullOrWhiteSpace(txtCounselingStatus.Text) ? 0 : Convert.ToInt32(txtCounselingStatus.Text);
            vExercisePatterns = string.IsNullOrEmpty(txtExercisePatternsStatus.Text) || string.IsNullOrWhiteSpace(txtExercisePatternsStatus.Text) ? 0 : Convert.ToInt32(txtExercisePatternsStatus.Text);
            vHazardousActivities = string.IsNullOrEmpty(txtHazardousActivitiesStatus.Text) || string.IsNullOrWhiteSpace(txtHazardousActivitiesStatus.Text) ? 0 : Convert.ToInt32(txtHazardousActivitiesStatus.Text);

            if (vTobacco == 1) { rdoTCurrent.Checked = true; }
            else if (vTobacco == 2) { rdoTQuit.Checked = true; }
            else if (vTobacco == 3) { rdoTNever.Checked = true; }
            else if (vTobacco == 4) { rdoTNA.Checked = true; }

            if (vCoffee == 1) { rdoCCurrent.Checked = true; }
            else if (vCoffee == 2) { rdoCQuit.Checked = true; }
            else if (vCoffee == 3) { rdoCNever.Checked = true; }
            else if (vCoffee == 4) { rdoCNA.Checked = true; }

            if (vAlcohol == 1) { rdoACurrent.Checked = true; }
            else if (vAlcohol == 2) { rdoAQuit.Checked = true; }
            else if (vAlcohol == 3) { rdoANever.Checked = true; }
            else if (vAlcohol == 4) { rdoANA.Checked = true; }

            if (vRecreationalDrugs == 1) { rdoRCurrent.Checked = true; }
            else if (vRecreationalDrugs == 2) { rdoRQuit.Checked = true; }
            else if (vRecreationalDrugs == 3) { rdoRNever.Checked = true; }
            else if (vRecreationalDrugs == 4) { rdoRNA.Checked = true; }

            if (vCounseling == 1) { rdoGCurrent.Checked = true; }
            else if (vCounseling == 2) { rdoGQuit.Checked = true; }
            else if (vCounseling == 3) { rdoGNever.Checked = true; }
            else if (vCounseling == 4) { rdoGNA.Checked = true; }

            if (vExercisePatterns == 1) { rdoECurrent.Checked = true; }
            else if (vExercisePatterns == 2) { rdoEQuit.Checked = true; }
            else if (vExercisePatterns == 3) { rdoENever.Checked = true; }
            else if (vExercisePatterns == 4) { rdoENA.Checked = true; }

            if (vHazardousActivities == 1) { rdoHCurrent.Checked = true; }
            else if (vHazardousActivities == 2) { rdoHQuit.Checked = true; }
            else if (vHazardousActivities == 3) { rdoHNever.Checked = true; }
            else if (vHazardousActivities == 4) { rdoHNA.Checked = true; }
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
                                                    " From EMR_IMG..[PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + UtilitySystem.Sys_PatientID +
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

            trvDocument.ExpandAll();
        }

        protected void ColorNodes(TreeNode root, Color firstColor, Color secondColor)
        {
            root.ForeColor = root.Index % 2 == 0 ? firstColor : secondColor;

            foreach (TreeNode childNode in root.Nodes)
            {
                Color nextColor = childNode.ForeColor = childNode.Index % 2 == 0 ? firstColor : secondColor;

                if (childNode.Nodes.Count > 0)
                {
                    // alternate colors for the next node
                    if (nextColor == firstColor)
                        ColorNodes(childNode, secondColor, firstColor);
                    else
                        ColorNodes(childNode, firstColor, secondColor);
                }
            }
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
            if (this.txtPatientID.Text == "")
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
                if (dgvCurMedication[6, vRowIndex].Value != DBNull.Value)
                {
                    string vCode = dgvCurMedication[6, vRowIndex].Value.ToString();
                    int vMedicineID = Convert.ToInt32(UtilitySql.fExecSql("Select Medicine_ID From Medicine Where Code='" + vCode + "'"));
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }

            //MedicineID
            if (e.ColumnIndex == 7)
            {
                if (dgvCurMedication[7, vRowIndex].Value != DBNull.Value)
                {
                    int vMedicineID = Convert.ToInt32(dgvCurMedication[7, vRowIndex].Value.ToString());
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }
        }

        private void Default_Medication_Fill(int vRowIndex)
        {
            //PatientID
            if (dgvCurMedication[1, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[1, vRowIndex].Value = Convert.ToInt32(txtPatientID.Text);

            //MedicationID
            if (dgvCurMedication[3, vRowIndex].Value == DBNull.Value)
            {
                //New MedicationID
                int vNewID = 0;
                Object[] param = { "MedicationID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());
                dgvCurMedication[3, vRowIndex].Value = vNewID;
            }

            //UserID
            if (dgvCurMedication[4, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[4, vRowIndex].Value = UtilitySystem.Sys_UserID;

            //Updated
            if (dgvCurMedication[5, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[5, vRowIndex].Value = 1;

            //RegDate
            if (dgvCurMedication[15, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[15, vRowIndex].Value = dtpRegDate.Value.ToString("dd/MMM/yyyy");
        }

        private void Get_Medicine_Info(int vRowIndex, int vMedicineID)
        {
            string vCode = UtilitySql.fExecSql("Select Code From Medicine Where Medicine_ID=" + vMedicineID);
            string vDose = UtilitySql.fExecSql("Select Def_Dose From Medicine Where Medicine_ID=" + vMedicineID);
            string vFrequency = UtilitySql.fExecSql("Select Def_Frequency From Medicine Where Medicine_ID=" + vMedicineID);
            string vFUnit = UtilitySql.fExecSql("Select Def_Frequency_Unit From Medicine Where Medicine_ID=" + vMedicineID);
            string vDay = UtilitySql.fExecSql("Select Def_NumOfDay From Medicine Where Medicine_ID=" + vMedicineID);
            string vSpecification = UtilitySql.fExecSql("Select Def_Specification From Medicine Where Medicine_ID=" + vMedicineID);
            string vType = UtilitySql.fExecSql("Select Type_ID From Medicine Where Medicine_ID=" + vMedicineID);

            //Code
            if (dgvCurMedication[6, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[6, vRowIndex].Value = vCode;

            //Medicine
            if (dgvCurMedication[7, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[7, vRowIndex].Value = vMedicineID;

            //Dose
            if (dgvCurMedication[8, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[8, vRowIndex].Value = vDose;

            //Frequency
            if (dgvCurMedication[9, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[9, vRowIndex].Value = vFrequency;

            //Frequency Unit
            if (dgvCurMedication[10, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[10, vRowIndex].Value = vFUnit;

            //NumOfDay
            if (dgvCurMedication[11, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[11, vRowIndex].Value = vDay;

            //Specification
            if (dgvCurMedication[12, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[12, vRowIndex].Value = vSpecification;

            //Medicine_Type_ID
            if (dgvCurMedication[13, vRowIndex].Value == DBNull.Value)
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

            this.lstRiskFactor.DataSource = UtilitySql.GetDataTable("Select rfd.DiseaseID, d.Name From Risk_Factors_Diseases_Tmp rfd Join Disease d On rfd.DiseaseID=d.DiseaseID Where rfd.UserID=" + UtilitySystem.Sys_UserID + " And rfd.PatientID=" + UtilitySystem.Sys_PatientID, 0);
            this.lstRiskFactor.ValueMember = "DiseaseID";
            this.lstRiskFactor.DisplayMember = "DiseaseName";
        }

        private void btnAddAllergy_Click(object sender, EventArgs e)
        {
            Form frmPoupup = new Registration_Allergies();
            frmPoupup.ShowDialog();

            dtAllergyTmp = UtilitySql.GetDataTable("Select * From Patient_Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsAllergyTmp.DataSource = dtAllergyTmp;
            dgvAllergies.DataSource = bsAllergyTmp;
        }

        private void dgvCurMedication_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            UtilitySystem.Sys_PatientID = txtPatientID.Text != "" ? Convert.ToInt32(txtPatientID.Text) : 0;
            UtilitySystem.Sys_ConsultID = 0;
            UtilitySystem.Sys_SelectedID = 0;

            Form frmPoupup = new Medication_Browser(UtilitySystem.Sys_PatientID, UtilitySystem.Sys_ConsultID, UtilitySystem.Sys_SelectedID);
            frmPoupup.ShowDialog();

            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By RegDate, Code", fillOptions.normal);
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvCurMedication.DataSource = bsMedicationTmp;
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

            //bsRiskFactor.EndEdit();
            //UtilitySql.SaveData("SELECT * FROM Risk_Factors_Diseases_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtRiskFactor);

            bsRelative.EndEdit();
            UtilitySql.SaveData("SELECT * FROM History_Relative_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtRelative);

            bsLifeStyle.EndEdit();
            UtilitySql.SaveData("SELECT * FROM History_Lifestyle_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtLifeStyle);

            bsAllergyTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Patient_Allergy_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtAllergyTmp);

            //bsPInfection.EndEdit();
            //UtilitySql.SaveData("SELECT * FROM Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtPInfection);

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

        private void btnRemoveMed_Click(object sender, EventArgs e)
        {
            var vMedicationID = dgvCurMedication.CurrentRow.Cells["dgvMedHisTxtMedicationID"].Value != DBNull.Value ? dgvCurMedication.CurrentRow.Cells["dgvMedHisTxtMedicationID"].Value.ToString() : "0";
            if (vMedicationID != "0")
            {
                if (MessageBox.Show("Are you sure to remove this current medication row?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And MedicationID=" + vMedicationID);

                    dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By RegDate, Code", fillOptions.normal);
                    //bsMedicationTmp = new BindingSource();
                    bsMedicationTmp.DataSource = dtMedicationTmp;
                    dgvCurMedication.DataSource = bsMedicationTmp;
                }
            }
            else
            {
                MessageBox.Show("Pls select current medication row first!");
                return;
            }
        }

        private void btnRiskFactorDelete_Click(object sender, EventArgs e)
        {
            if (this.lstRiskFactor.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an item to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete the selected risk factor?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            //if (this.lstRiskFactor.DataSource is DataTable dt)
            //{
            //    // SelectedItem is a DataRowView when bound to a DataTable
            //    if (this.lstRiskFactor.SelectedItem is DataRowView rowView)
            //    {
            //        rowView.Row.Delete(); // Marks row as Deleted (or use dt.Rows.Remove(rowView.Row) to remove immediately)
            //    }
            //}

            int diseaseId = Convert.ToInt32(this.lstRiskFactor.SelectedValue);
            UtilitySql.ExecSql("Delete From Risk_Factors_Diseases Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID + " And DiseaseID=" + diseaseId);

            this.lstRiskFactor.DataSource = UtilitySql.GetDataTable("Select rfd.DiseaseID, d.Name From Risk_Factors_Diseases_Tmp rfd Join Disease d On rfd.DiseaseID=d.DiseaseID Where rfd.UserID=" + UtilitySystem.Sys_UserID + " And rfd.PatientID=" + UtilitySystem.Sys_PatientID, 0);
            this.lstRiskFactor.ValueMember = "DiseaseID";
            this.lstRiskFactor.DisplayMember = "DiseaseName";
        }

        private void btnScanDoc_Click(object sender, EventArgs e)
        {
            Form frmPopup = new Image_Document();
            frmPopup.ShowDialog();
        }

        private void btnAddDoc_Click(object sender, EventArgs e)
        {

        }

        private void btnDelDoc_Click(object sender, EventArgs e)
        {

        }

        private void chkLstInfection_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index < 0 || e.Index >= this.chkLstInfection.Items.Count)
            {
                return;
            }

            if (this.chkLstInfection.Items[e.Index] is DataRowView rowView)
            {
                int infectionId = Convert.ToInt32(rowView["InfectionID"]);
                int isSelected = (e.NewValue == CheckState.Checked) ? 1 : 0;

                string sql = "Update Patient_Infection_Tmp Set Selected = " + isSelected +
                             " Where InfectionID = " + infectionId +
                             " And UserID = " + UtilitySystem.Sys_UserID;

                UtilitySql.ExecSql(sql);
            }
        }

        private void rdoTCurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoTCurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoTQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoTNever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set Tobacco=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtTobaccoStatus.Text = iStatus.ToString();
        }

        private void rdoCCurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoCCurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoCQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoCNever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set Coffee=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtCoffeeStatus.Text = iStatus.ToString();
        }

        private void rdoACurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoACurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoAQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoANever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set Alcohol=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtAlcoholStatus.Text = iStatus.ToString();
        }

        private void rdoRCurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoRCurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoRQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoRNever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set RecreationalDrugs=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtRecreationalDrugsStatus.Text = iStatus.ToString();
        }

        private void rdoGCurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoGCurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoGQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoGNever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set Counseling=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtCounselingStatus.Text = iStatus.ToString();
        }

        private void rdoECurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoECurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoEQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoENever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set ExercisePatterns=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtExercisePatternsStatus.Text = iStatus.ToString();
        }

        private void rdoHCurrent_CheckedChanged(object sender, EventArgs e)
        {
            int iStatus = 0;
            if (rdoHCurrent.Checked)
            {
                iStatus = 1;
            }
            else if (rdoHQuit.Checked)
            {
                iStatus = 2;
            }
            else if (rdoHNever.Checked)
            {
                iStatus = 3;
            }
            else
            {
                iStatus = 4;
            }
            //UtilitySql.ExecSql("Update History_LifeStyle_Tmp Set HazardousActivities=" + iStatus + " Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
            txtHazardousActivitiesStatus.Text = iStatus.ToString();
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

        private void lblNew_MouseDown(object sender, MouseEventArgs e)
        {
            lblNew.Font = new Font(lblNew.Font, FontStyle.Bold);
        }

        private void lblNew_MouseHover(object sender, EventArgs e)
        {
            lblNew.Font = new Font(lblNew.Font, FontStyle.Underline);
        }

        private void lblNew_MouseLeave(object sender, EventArgs e)
        {
            lblNew.Font = new Font(lblNew.Font, FontStyle.Regular);
        }

        private void lblNew_MouseUp(object sender, MouseEventArgs e)
        {
            lblNew.Font = new Font(lblNew.Font, FontStyle.Regular);
        }

        private void lblDelete_MouseDown(object sender, MouseEventArgs e)
        {
            lblDelete.Font = new Font(lblDelete.Font, FontStyle.Bold);
        }

        private void lblDelete_MouseHover(object sender, EventArgs e)
        {
            lblDelete.Font = new Font(lblDelete.Font, FontStyle.Underline);
        }

        private void lblDelete_MouseLeave(object sender, EventArgs e)
        {
            lblDelete.Font = new Font(lblDelete.Font, FontStyle.Regular);
        }

        private void lblDelete_MouseUp(object sender, MouseEventArgs e)
        {
            lblDelete.Font = new Font(lblDelete.Font, FontStyle.Regular);
        }

        private void lblPrint_MouseDown(object sender, MouseEventArgs e)
        {
            lblPrint.Font = new Font(lblPrint.Font, FontStyle.Bold);
        }

        private void lblPrint_MouseHover(object sender, EventArgs e)
        {
            lblPrint.Font = new Font(lblPrint.Font, FontStyle.Underline);
        }

        private void lblPrint_MouseLeave(object sender, EventArgs e)
        {
            lblPrint.Font = new Font(lblPrint.Font, FontStyle.Regular);
        }

        private void lblPrint_MouseUp(object sender, MouseEventArgs e)
        {
            lblPrint.Font = new Font(lblPrint.Font, FontStyle.Regular);
        }

        private void lblHistory_MouseDown(object sender, MouseEventArgs e)
        {
            lblHistory.Font = new Font(lblHistory.Font, FontStyle.Bold);
        }

        private void lblHistory_MouseHover(object sender, EventArgs e)
        {
            lblHistory.Font = new Font(lblHistory.Font, FontStyle.Underline);
        }

        private void lblHistory_MouseLeave(object sender, EventArgs e)
        {
            lblHistory.Font = new Font(lblHistory.Font, FontStyle.Regular);
        }

        private void lblHistory_MouseUp(object sender, MouseEventArgs e)
        {
            lblHistory.Font = new Font(lblHistory.Font, FontStyle.Regular);
        }

        private void lblSaveClose_MouseDown(object sender, MouseEventArgs e)
        {
            lblSaveClose.Font = new Font(lblSaveClose.Font, FontStyle.Bold);
        }

        private void lblSaveClose_MouseHover(object sender, EventArgs e)
        {
            lblSaveClose.Font = new Font(lblSaveClose.Font, FontStyle.Underline);
        }

        private void lblSaveClose_MouseLeave(object sender, EventArgs e)
        {
            lblSaveClose.Font = new Font(lblSaveClose.Font, FontStyle.Regular);
        }

        private void lblSaveClose_MouseUp(object sender, MouseEventArgs e)
        {
            lblSaveClose.Font = new Font(lblSaveClose.Font, FontStyle.Regular);
        }

        private void btnGender_Click(object sender, EventArgs e)
        {
            string strSex = cboGender.SelectedIndex > 0 ? cboGender.SelectedValue.ToString() : "2";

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

        private void btnSettingVillage_Click(object sender, EventArgs e)
        {
            Form frmPopup = new EMR_Win.UI.Setting.Setting_Village();
            frmPopup.ShowDialog();

            this.cboVillage.DataSource = UtilitySql.GetDataTable("Select 0 As VillageID, '' As VillageName Union Select VillageID, VillageName From Village Order By VillageName", 0);
            this.cboVillage.ValueMember = "VillageID";
            this.cboVillage.DisplayMember = "VillageName";
        }

        private void btnSettingTownship_Click(object sender, EventArgs e)
        {
            Form frmPopup = new EMR_Win.UI.Setting.Setting_Township();
            frmPopup.ShowDialog();

            this.cboTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union Select TownshipID, Name From Township Order By Name", 0);
            this.cboTownship.ValueMember = "TownshipID";
            this.cboTownship.DisplayMember = "Name";
        }

        private void btnCity_Click(object sender, EventArgs e)
        {
            Form frmPopup = new EMR_Win.UI.Setting.Setting_City();
            frmPopup.ShowDialog();

            this.cboCity.DataSource = UtilitySql.GetDataTable("Select 0 As CityID, '' As CityName Union Select CityID, CityName From City Order By CityName", 0);
            this.cboCity.ValueMember = "CityID";
            this.cboCity.DisplayMember = "CityName";
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            Form frmPopup = new EMR_Win.UI.Setting.Setting_Person();
            frmPopup.ShowDialog();

            this.cboDoctor.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name", 0);
            this.cboDoctor.ValueMember = "Person_ID";
            this.cboDoctor.DisplayMember = "Person_Name";
        }

        private void tabRegisteration_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabCtrl = sender as TabControl;
            TabPage tabPage = tabCtrl.TabPages[e.Index];
            Rectangle tabBounds = tabCtrl.GetTabRect(e.Index);

            bool isSelected = (e.State == DrawItemState.Selected);

            Color textColor = isSelected ? Color.DarkGreen : Color.Black;
            Color backColor = isSelected ? Color.White : SystemColors.Control;

            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, tabBounds);
            }

            FontStyle style = isSelected ? FontStyle.Bold : FontStyle.Regular;

            string tabCaption = tabPage.Text.Replace("&&", "&");
            tabCaption = tabCaption.Replace("&", "&&");

            using (Font tabFont = new Font(e.Font, style))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    tabCaption,
                    tabFont,
                    tabBounds,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }
        }
    }
}
