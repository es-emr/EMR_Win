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
    public partial class Home : Form
    {
        BindingSource bsDocument;
        DataTable dtDocument;
        BindingSource bsPatient;
        DataTable dtPatient;
        BindingSource bsAppointment;
        DataTable dtAppointment;

        public Home()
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

                // panelFilter
                panelFilter.Color1 = Color.Azure;
                panelFilter.Color2 = Color.CadetBlue;
                panelFilter.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Home_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            btnSearch_Click(null, null);
        }

        private void Default_Load()
        {
            Load_Setting();

            this.picLogo.BackgroundImage = Image.FromFile(UtilitySystem.LogoPath);

            if (chkAll.Checked)
            {
                chkAll_CheckedChanged(null, null);
            }
            else
            {
                this.dtpStartDate.Value = DateTime.Today;
                this.dtpEndDate.Value = DateTime.Today;
            }

            this.lblTitle.Text = "Electronic Medical Record (" + UtilitySql.fExecSql("Select Short From Department Where DeptID=" + UtilitySystem.Sys_DeptID) + ")";

            this.cboFilAge.DataSource = UtilitySql.GetDataTable("Select AgeRangeID, Desp From Age_Range Order By AgeRangeID", 0);
            this.cboFilAge.ValueMember = "AgeRangeID";
            this.cboFilAge.DisplayMember = "Desp";

            this.cboFilDoctor.DataSource = UtilitySql.GetDataTable("Select 0 As Person_ID, '' As Person_Name Union All Select Person_ID, Person_Name From Person Where isnull(Is_Doctor,0)<>0 And isnull(Active,0)<>0 Order By Person_Name", 0);
            this.cboFilDoctor.ValueMember = "Person_ID";
            this.cboFilDoctor.DisplayMember = "Person_Name";

            this.cboFilStateDivision.DataSource = UtilitySql.GetDataTable("Select 0 As StateDivsionID, '' As Name Union All Select StateDivisionID, Name From State_Division Order By Name", 0);
            this.cboFilStateDivision.ValueMember = "StateDivsionID";
            this.cboFilStateDivision.DisplayMember = "Name";

            this.cboFilTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union All Select TownshipID, Name From Township Order By Name", 0);
            this.cboFilTownship.ValueMember = "TownshipID";
            this.cboFilTownship.DisplayMember = "Name";

            this.dgvDocument.AutoGenerateColumns = false;
            this.dgvPatient.AutoGenerateColumns = false;
            this.dgvAppointment.AutoGenerateColumns = false;

            btnSearch.Focus();

            if (UtilitySystem.Sys_DeptID == 2)
            {                
                rdoByDocument.Checked = true;

                gboxByType.Visible = false;
                groupBoxStatus.Visible = true;

                dgvPatient.Visible = false;
                dgvDocument.Visible = true;

                bsPatient = new BindingSource();
                dtPatient = new DataTable();

                dtPatient = UtilitySql.GetDataTable("Select * From Patient_List_Tmp Where User_ID=" + UtilitySystem.Sys_UserID + " Order By REG_DATE, REGNO, U_ADMISSION_ID", fillOptions.normal);
                bsPatient.DataSource = dtPatient;
                dgvPatient.DataSource = bsPatient;

                bsDocument = new BindingSource();
                dtDocument = new DataTable();

                dtDocument = UtilitySql.GetDataTable("Select * From PD_All_List_Tmp Where UserID = " + UtilitySystem.Sys_UserID + " Order By DocDate, DocNo", fillOptions.normal);
                bsDocument.DataSource = dtDocument;
                dgvDocument.DataSource = bsDocument;

                UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.fExecSql("Delete From PD_MedicalDischargeRecord_Tmp where UserID= " + UtilitySystem.Sys_UserID);
                UtilitySql.fExecSql("Delete From PD_MDR_Detail_Tmp where UserID= " + UtilitySystem.Sys_UserID);
            }
            else if (UtilitySystem.Sys_DeptID == 6)
            {
                rdoByRegister.Checked = true;

                gboxByType.Visible = true;
                groupBoxStatus.Visible = false;

                this.lblICDCode.Visible = false;
                this.txtFilICDCode.Visible = false;

                this.lblName.Left = dtpEndDate.Left;
                this.txtFilPatientName.Left = dtpEndDate.Left;
                this.txtFilPatientName.Width = this.txtFilPatientName.Width + 110;

                dgvPatient.Visible = true;
                dgvDocument.Visible = false;
                dgvAppointment.Visible = false;

                bsPatient = new BindingSource();
                dtPatient = new DataTable();

                dtPatient = UtilitySql.GetDataTable("Select * From Patient_List_Tmp Where User_ID=" + UtilitySystem.Sys_UserID + " Order By REG_DATE, REGNO, U_ADMISSION_ID", fillOptions.normal);
                bsPatient.DataSource = dtPatient;
                dgvPatient.DataSource = bsPatient;

                bsDocument = new BindingSource();
                dtDocument = new DataTable();

                dtDocument = UtilitySql.GetDataTable("Select * From PD_All_List_Tmp Where UserID = " + UtilitySystem.Sys_UserID + " Order By DocDate, DocNo", fillOptions.normal);
                bsDocument.DataSource = dtDocument;
                dgvDocument.DataSource = bsDocument;
            }
            else
            {
                rdoByRegister.Checked = true;

                gboxByType.Visible = true;
                groupBoxStatus.Visible = false;

                this.lblICDCode.Visible = false;
                this.txtFilICDCode.Visible = false;

                this.lblName.Left = dtpEndDate.Left;
                this.txtFilPatientName.Left = dtpEndDate.Left;
                this.txtFilPatientName.Width = this.txtFilPatientName.Width + 110;

                dgvPatient.Visible = true;
                dgvDocument.Visible = false;
                dgvAppointment.Visible = false;

                bsPatient = new BindingSource();
                dtPatient = new DataTable();

                dtPatient = UtilitySql.GetDataTable("Select * From Patient_List_Tmp Where User_ID=" + UtilitySystem.Sys_UserID + " Order By REG_DATE, REGNO, U_ADMISSION_ID", fillOptions.normal);
                bsPatient.DataSource = dtPatient;
                dgvPatient.DataSource = bsPatient;

                bsAppointment = new BindingSource();
                dtAppointment = new DataTable();

                dtAppointment = UtilitySql.GetDataTable("Select * From Appointment_View Order By AppDate, AppTime, RegNo, PatientName", fillOptions.normal);
                bsAppointment.DataSource = dtAppointment;
                dgvAppointment.DataSource = bsAppointment;

                //this.dgvBooking.AutoGenerateColumns = false;

                //bsBooking = new BindingSource();
                //dtBooking = new DataTable();

                //dtBooking = UtilitySql.GetDataTable("Select * From Booking_Tmp Where User_ID = " + UtilitySystem.Sys_UserID + " Order By Appoint_Date, BranchID, DeptID, Book_ID", fillOptions.normal);
                //bsBooking.DataSource = dtBooking;
                //dgvBooking.DataSource = bsBooking;
            }

            if (UtilitySystem.Sys_UserGroup== 3)
            {
                this.btnSetting.Enabled = false;
            }
        }

        private void Load_Setting()
        {
            this.tspMenuAllergy.Enabled = UtilitySystem.Setting_Allergy;
            this.tspMenuBranch.Enabled = UtilitySystem.Setting_Branch;
            this.tspMenuChemical.Enabled = UtilitySystem.Setting_Chemical;
            this.tspMenuCity.Enabled = UtilitySystem.Setting_City;
            this.tspMenuDepartment.Enabled = UtilitySystem.Setting_Department;
            this.tspMenuDisease.Enabled = UtilitySystem.Setting_Disease;
            this.tspMenuDocCategory.Enabled = UtilitySystem.Setting_Document_Category;
            this.tspMenuDoctorInitial.Enabled = UtilitySystem._Setting_Doctor_Initial;
            this.tspMenuDoctorSpecial.Enabled = UtilitySystem._Setting_Doctor_Special;
            this.tspMenuDType.Enabled = UtilitySystem.Setting_Duodenum_Type;
            this.tspMenuGeneric.Enabled = UtilitySystem.Setting_Generic;
            this.tspMenuInfection.Enabled = UtilitySystem.Setting_Infection;
            this.tspMenuLabTestCode.Enabled = UtilitySystem.Setting_Lab_Test_Code;
            this.tspMenuLabTestResultCode.Enabled = UtilitySystem.Setting_Lab_Test_Result_Code;
            this.tspMenuMedicine.Enabled = UtilitySystem.Setting_Medicine;
            this.tspMenuBrand.Enabled = UtilitySystem.Setting_Brand;
            this.tspMenuMedicineType.Enabled = UtilitySystem.Setting_Medicine_Type;
            this.tspMenuNation.Enabled = UtilitySystem.Setting_Nation;
            this.tspMenuOType.Enabled = UtilitySystem.Setting_Oesophagus_Type;
            this.tspMenuPerson.Enabled = UtilitySystem.Setting_Person;
            this.tspMenuPLabel.Enabled = UtilitySystem.Setting_Procedure_Label;
            this.tspMenuProcedure.Enabled = UtilitySystem.Setting_Procedure;
            this.tspMenuState.Enabled = UtilitySystem.Setting_State_Division;
            this.tspMenuSType.Enabled = UtilitySystem.Setting_Stomach_Type;
            this.tspMenuSuggest.Enabled = UtilitySystem.Setting_Suggest;
            this.tspMenuSystem.Enabled = UtilitySystem.Setting_System;
            this.tspMenuTownship.Enabled = UtilitySystem.Setting_Township;
            this.tspMenuTProcedure.Enabled = UtilitySystem.Setting_Therapeutic_Procedure;
            this.tspMenuUser.Enabled = UtilitySystem.Setting_User;
            this.tspMenuVillage.Enabled = UtilitySystem.Setting_Village;

            if ((!UtilitySystem.Setting_System) && (!UtilitySystem.Setting_Department) && (!UtilitySystem.Setting_Branch))
            {
                this.tspMSystem.Enabled = false;
            }

            if ((!UtilitySystem.Setting_Person) && (!UtilitySystem.Setting_User) && (!UtilitySystem.Setting_Doctor_Initial) && (!UtilitySystem.Setting_Doctor_Special))
            {
                this.tspMPerson.Enabled = false;
            }

            if ((!UtilitySystem.Setting_Medicine) && (!UtilitySystem.Setting_Medicine_Type) && (!UtilitySystem.Setting_Chemical) && (!UtilitySystem.Setting_Generic) && (!UtilitySystem.Setting_Medicine_Type))
            {
                this.tspMMedicine.Enabled = false;
            }

            if ((!UtilitySystem.Setting_Document_Category) && (!UtilitySystem.Setting_Procedure) && (!UtilitySystem.Setting_Procedure_Label) && (!UtilitySystem.Setting_Oesophagus_Type) && (!UtilitySystem.Setting_Duodenum_Type) && (!UtilitySystem.Setting_Stomach_Type) && (!UtilitySystem.Setting_Therapeutic_Procedure) && (!UtilitySystem.Setting_Suggest))
            {
                this.tspMDiagnosis.Enabled = false;
            }

            if ((!UtilitySystem.Setting_Lab_Test_Code) && (!UtilitySystem.Setting_Lab_Test_Result_Code))
            {
                this.tspMLab.Enabled = false;
            }

            if ((!UtilitySystem.Setting_Village) && (!UtilitySystem.Setting_Township) && (!UtilitySystem.Setting_City) && (!UtilitySystem.Setting_Nation))
            {
                this.tspMLocation.Enabled = false;
            }

            RegisterMenuEvents(settingMenuStrip.Items);
        }

        private void RegisterMenuEvents(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                // Only attach to items that perform actions (skip pure divider lines)
                if (item is ToolStripMenuItem menuItem)
                {
                    menuItem.Click += MenuItem_Click;

                    // If this item contains sub-items, process them recursively
                    if (menuItem.HasDropDownItems)
                    {
                        RegisterMenuEvents(menuItem.DropDownItems);
                    }
                }
            }
        }

        private void MenuItem_Click(object sender, EventArgs e)
        {
            ToolStripItem clickedItem = sender as ToolStripItem;
            if (clickedItem == null) return;

            // Ignore parent items that only exist to expand sub-menus
            if (clickedItem is ToolStripMenuItem parentMenu && parentMenu.HasDropDownItems)
            {
                return;
            }

            string selectedText = clickedItem.Text;

            switch (selectedText)
            {
                case "System":
                    Form frmSetting1 = new EMR_Win.UI.Setting.Setting_System();
                    frmSetting1.ShowDialog();
                    break;

                case "User":
                    Form frmSetting2 = new EMR_Win.UI.Setting.Setting_User();
                    frmSetting2.ShowDialog();
                    break;

                case "Hospital (Branch)":
                    Form frmSetting3 = new EMR_Win.UI.Setting.Setting_Branch();
                    frmSetting3.ShowDialog();
                    break;

                case "Department":
                    Form frmSetting4 = new EMR_Win.UI.Setting.Setting_Department();
                    frmSetting4.ShowDialog();
                    break;

                case "Person":
                    Form frmSetting5 = new EMR_Win.UI.Setting.Setting_Person();
                    frmSetting5.ShowDialog();
                    break;

                case "Medicine":
                    Form frmSetting6 = new EMR_Win.UI.Setting.Setting_Medicine();
                    frmSetting6.ShowDialog();
                    break;

                case "Chemical":
                    Form frmSettingChemical = new EMR_Win.UI.Setting.Setting_Chemical();
                    frmSettingChemical.ShowDialog();
                    break;

                case "Document Category":
                    Form frmSetting7 = new EMR_Win.UI.Setting.Setting_Category();
                    frmSetting7.ShowDialog();
                    break;

                case "Disease":
                    Form frmSetting8 = new EMR_Win.UI.Setting.Setting_Disease();
                    frmSetting8.ShowDialog();
                    break;

                case "Allergy":
                    Form frmSetting9 = new EMR_Win.UI.Setting.Setting_Allergy();
                    frmSetting9.ShowDialog();
                    break;

                case "Infection":
                    Form frmSetting10 = new EMR_Win.UI.Setting.Setting_Infection();
                    frmSetting10.ShowDialog();
                    break;

                case "ICD Code":
                    Form frmSettingicd = new EMR_Win.UI.Setting.Setting_ICD_Code();
                    frmSettingicd.ShowDialog();
                    break;

                case "Lab Test Code":
                    Form frmSetting11 = new EMR_Win.UI.Setting.Setting_Lab_Test_Code();
                    frmSetting11.ShowDialog();
                    break;

                case "Lab Test Result Code":
                    Form frmSetting12 = new EMR_Win.UI.Setting.Setting_Lab_Test_Result_Code();
                    frmSetting12.ShowDialog();
                    break;

                case "Procedure":
                    Form frmSetting13 = new EMR_Win.UI.Setting.Setting_Procedures();
                    frmSetting13.ShowDialog();
                    break;

                case "Procedure Label":
                    Form frmSetting14 = new EMR_Win.UI.Setting.Setting_Procedures_Label();
                    frmSetting14.ShowDialog();
                    break;

                case "Oesophagus Type":
                    Form frmSetting15 = new EMR_Win.UI.Setting.Setting_Oesophagus_Type();
                    frmSetting15.ShowDialog();
                    break;

                case "Duodenum Type":
                    Form frmSetting16 = new EMR_Win.UI.Setting.Setting_Duodenum_Type();
                    frmSetting16.ShowDialog();
                    break;

                case "Stomach Type":
                    Form frmSetting17 = new EMR_Win.UI.Setting.Setting_Stomach_Type();
                    frmSetting17.ShowDialog();
                    break;

                case "Therapeutic Procedure":
                    Form frmSetting18 = new EMR_Win.UI.Setting.Setting_Therapeutic_Procedure();
                    frmSetting18.ShowDialog();
                    break;

                case "Suggest":
                    Form frmSetting19 = new EMR_Win.UI.Setting.Setting_Suggest();
                    frmSetting19.ShowDialog();
                    break;

                case "Village":
                    Form frmSetting20 = new EMR_Win.UI.Setting.Setting_Village();
                    frmSetting20.ShowDialog();
                    break;

                case "Township":
                    Form frmSetting21 = new EMR_Win.UI.Setting.Setting_Township();
                    frmSetting21.ShowDialog();
                    break;

                case "City":
                    Form frmSetting22 = new EMR_Win.UI.Setting.Setting_City();
                    frmSetting22.ShowDialog();
                    break;

                case "State / Division":
                    Form frmSetting23 = new EMR_Win.UI.Setting.Setting_State_Division();
                    frmSetting23.ShowDialog();
                    break;

                case "Nation":
                    Form frmSetting24 = new EMR_Win.UI.Setting.Setting_Nation();
                    frmSetting24.ShowDialog();
                    break;

                case "Generic":
                    Form frmSetting25 = new EMR_Win.UI.Setting.Setting_Generics();
                    frmSetting25.ShowDialog();
                    break;

                case "Medicine Type":
                    Form frmSetting26 = new EMR_Win.UI.Setting.Setting_Medicine_Type();
                    frmSetting26.ShowDialog();
                    break;

                case "Doctor Initial":
                    Form frmSetting27 = new EMR_Win.UI.Setting.Setting_Initial();
                    frmSetting27.ShowDialog();
                    break;

                case "Doctor Special":
                    Form frmSetting28 = new EMR_Win.UI.Setting.Setting_Special();
                    frmSetting28.ShowDialog();
                    break;

                case "Brand":
                    Form frmSetting29 = new EMR_Win.UI.Setting.Setting_Medicine_Brand();
                    frmSetting29.ShowDialog();
                    break;

                case "Prefix":
                    Form frmSetting30 = new EMR_Win.UI.Setting.Setting_Prefix();
                    frmSetting30.ShowDialog();
                    break;

                case "Dental Procedure":
                    Form frmSetting31 = new EMR_Win.UI.Setting.Setting_Dental_Procedure();
                    frmSetting31.ShowDialog();
                    break;

                case "Dental Diagnosis":
                    Form frmSetting32 = new EMR_Win.UI.Setting.Setting_Dental_Diagnosis();
                    frmSetting32.ShowDialog();
                    break;

                default:
                    //MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtFilPatientName.Text = "";
            this.txtFilRegNo.Text = "";
            this.txtFilAdmissionNo.Text = "";
            this.txtFilDocNo.Text = "";
            this.txtFilDiagnosis.Text = "";
            this.cboFilAge.Text = "";
            this.cboFilDoctor.Text = "";
            this.txtFilICDCode.Text = "";
            this.rdoAll.Checked = true;
            this.txtFilFatherName.Text = "";
            this.txtFilNRC.Text = "";
            this.cboFilStateDivision.Text = "";
            this.cboFilTownship.Text = "";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string strWhere = "";
            
            strWhere = " Where AppDate Between '" + dtpStartDate.Value.ToString("dd-MMM-yyyy") + "' And '" + dtpEndDate.Value.ToString("dd-MMM-yyyy") + "'";

            if (this.txtFilPatientName.Text != "")
            {
                strWhere = strWhere + " And PatientName Like N'" + txtFilPatientName.Text + "'";
            }
            if (this.txtFilRegNo.Text != "")
            {
                strWhere = strWhere + " And RegNo='" + txtFilRegNo.Text + "'";
            }
            if (this.txtFilPhone.Text != "")
            {
                strWhere = strWhere + " And ContactPhone Like '" + txtFilPhone.Text + "'";
            }
            if (this.txtFilDiagnosis.Text != "")
            {
                strWhere = strWhere + " And DiagName Like '" + txtFilDiagnosis.Text + "'";
            }
            if (this.cboFilAge.Text != "")
            {
                switch (cboFilAge.SelectedValue)
                {
                    case 1: // Year (Age 1 year and above)
                        strWhere = strWhere + " And Age >= 1";
                        break;

                    default:
                        break;
                }
            }            
            if (this.cboFilDoctor.Text != "")
            {
                strWhere = strWhere + " And EndoscopistID = " + cboFilDoctor.SelectedValue.ToString();
            }

            string vStart = dtpStartDate.Value.ToString("dd-MMM-yyyy");
            string vEnd = dtpEndDate.Value.ToString("dd-MMM-yyyy");
            string vRegNo = (this.txtFilRegNo.Text.Trim() != "") ? this.txtFilRegNo.Text.Trim() : "";
            string vAdmissionNo = (this.txtFilAdmissionNo.Text.Trim() != "") ? this.txtFilAdmissionNo.Text.Trim() : "";
            string vDocNo = (this.txtFilDocNo.Text.Trim() != "") ? this.txtFilDocNo.Text.Trim() : "";
            string vName = (this.txtFilPatientName.Text.Trim() != "") ? this.txtFilPatientName.Text.Trim() : "";
            string vAge = (this.cboFilAge.Text.Trim() != "") ? this.cboFilAge.SelectedValue.ToString() : "-9";
            string vPhone = (this.txtFilPhone.Text.Trim() != "") ? this.txtFilPhone.Text.Trim() : "";
            string vFather = (this.txtFilFatherName.Text.Trim() != "") ? this.txtFilFatherName.Text.Trim() : "";
            string vNRC = (this.txtFilNRC.Text.Trim() != "") ? this.txtFilNRC.Text.Trim() : "";
            string vDoctor = (this.cboFilDoctor.Text.Trim() != "") ? this.cboFilDoctor.SelectedValue.ToString() : "-9";
            string vICDCode = (this.txtFilICDCode.Text.Trim() != "") ? this.txtFilICDCode.Text.ToString() : "-9";            
            string vDiagnosis = (this.txtFilDiagnosis.Text.Trim() != "") ? this.txtFilDiagnosis.Text.Trim() : "";

            string vStateDivision = (this.cboFilStateDivision.Text.Trim() != "") ? this.cboFilStateDivision.SelectedValue.ToString() : "0";
            string vTownship = (this.cboFilTownship.Text.Trim() != "") ? this.cboFilTownship.SelectedValue.ToString() : "0";

            int vStatus = -9;

            if (rdoDisRecovered.Checked)
            {
                vStatus = 1;
            }
            else if (rdoDisImproved.Checked)
            {
                vStatus = 2;
            }
            else if (rdoDisNotImproved.Checked)
            {
                vStatus = 3;
            }
            else if (rdoExpire.Checked)
            {
                vStatus = 4;
            }
            else
            {
                vStatus = -9;
            }

            if (rdoByRegister.Checked)
            {
                //vFather, vNRC, vStateDivision, vTownship, vICDCode, vStatus
                //UtilitySql.AppendProcedure("Patient_List_Search", vStart, vEnd,vRegNo, vAdmissionNo, vName, vAge, vPhone, vDoctor, -9, vDiagnosis, -9, 0, UtilitySystem.Sys_UserID, UtilitySystem.Sys_DeptID, vFather, vNRC, vStateDivision, vTownship, vICDCode);
                UtilitySql.AppendProcedure("Patient_List_Search", vStart, vEnd, vRegNo, vAdmissionNo, vName, vAge, vPhone, vDoctor, -9, vDiagnosis, -9, 0, UtilitySystem.Sys_UserID, -9, vFather, vNRC, vStateDivision, vTownship, vICDCode);

                dtPatient = UtilitySql.GetDataTable("Select * From Patient_List_Tmp Where User_ID = " + UtilitySystem.Sys_UserID + " Order By REG_DATE, REGNO, U_ADMISSION_ID", fillOptions.normal);
                bsPatient.DataSource = dtPatient;
                dgvPatient.DataSource = bsPatient;
                dgvPatient.Visible = true;
                dgvAppointment.Visible = false;
                dgvDocument.Visible = false;
                //dgvPatient.Invalidate();
                //dgvPatient.Refresh();
            }
            else if (rdoByDocument.Checked)
            {
                UtilitySql.AppendProcedure("Document_Search", vStart, vEnd, vDocNo, vRegNo, vAdmissionNo, vName, vAge, vPhone, vFather, vNRC, vStateDivision, vTownship, vDoctor, vICDCode, vDiagnosis, vStatus, UtilitySystem.Sys_DeptID, UtilitySystem.Sys_UserID);

                dtDocument = UtilitySql.GetDataTable("Select * From PD_All_List_Tmp Where UserID = " + UtilitySystem.Sys_UserID + " Order By DocDate, DocNo", fillOptions.normal);
                bsDocument.DataSource = dtDocument;
                dgvDocument.DataSource = bsDocument;
                dgvPatient.Visible = false;
                dgvAppointment.Visible = false;
                dgvDocument.Visible = true;
            }
            else if(rdoByAppointment.Checked)
            {
                dtAppointment = UtilitySql.GetDataTable("Select * From Appointment_View " + strWhere + " Order By AppDate, AppTime, RegNo, PatientName", fillOptions.normal);
                bsAppointment.DataSource = dtAppointment;
                dgvAppointment.DataSource = bsAppointment;
                dgvAppointment.Visible = true;
                dgvPatient.Visible = false;
                dgvDocument.Visible = false;
                //dgvAppointment.Invalidate();
                //dgvAppointment.Refresh();
            }
            
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frmNext = new EMR_Win.UI.Home_Next();
            frmNext.ShowDialog();

            if (!UtilitySystem.ChkSkip)
            {
                if (UtilitySystem.Sys_DeptID == 5)
                {
                    Form frmMain = new EMR_Win.UI.Medical_Record_Dental();
                    frmMain.Show();
                    frmMain.Focus();
                    this.Hide();
                }
                else if (UtilitySystem.Sys_DeptID == 2)
                {
                    Form frmMain = new EMR_Win.UI.Medical_Record_Document_SSC();
                    frmMain.Show();
                    frmMain.Focus();
                    this.Hide();
                }
                else
                {
                    Form frmMain = new EMR_Win.UI.Medical_Record_Document();
                    frmMain.Show();
                    frmMain.Focus();
                    this.Hide();
                }
            }
        }

        private void dgvDocument_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strConsultID = this.dgvDocument[0, e.RowIndex].Value.ToString();
            int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;

            UtilitySystem.Sys_ConsultID = iConsultID;

            string strDocID = this.dgvDocument[1, e.RowIndex].Value.ToString();
            int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;

            string strDocTypeID = this.dgvDocument[2, e.RowIndex].Value.ToString();
            int iDocTypeID = strDocTypeID != "" ? Convert.ToInt32(strDocTypeID) : 0;

            string strPatientID = this.dgvDocument[3, e.RowIndex].Value.ToString();
            strPatientID = strPatientID != "" ? strPatientID : "0";
            int iPatientID = Convert.ToInt32(strPatientID);

            if (strDocTypeID == "106")
            {
                UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID = " + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Delete From PD_MDR_Detail_Tmp Where UserID = " + UtilitySystem.Sys_UserID);

                UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_EditInsert", iConsultID, iDocID, UtilitySystem.Sys_UserID);

                this.Hide();
                Form frmMain = new EMR_Win.UI.Medical_Record_Document_SSC(iPatientID, iConsultID, iDocID, iDocTypeID);
                frmMain.Show();
            }
            else
            {
                UtilitySql.AppendProcedure("PD_EditInsert", iConsultID, iDocID, UtilitySystem.Sys_UserID);

                this.Hide();
                Form frmMain = new EMR_Win.UI.Medical_Record_Document(iPatientID, iConsultID, iDocID, iDocTypeID);
                frmMain.Show();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            //Form Main = new EMR_Win.UI.Home();
            //Main.Show();
            //this.Close();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Form frmMain = new EMR_Win.UI.Report_Main();
            frmMain.ShowDialog();
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            //Form frmSetup = new EMR_Win.UI.Setting.Setting_Medicine();
            //frmSetup.ShowDialog();
            settingMenuStrip.Show(btnSetting, new Point(0, btnSetting.Height));
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnExit, new Point(0, btnExit.Height));
        }

        private void ctxMenuOptions_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            // Get the exact text of the clicked option
            string selectedText = e.ClickedItem.Text;

            // Use a switch statement to run different code for each option
            switch (selectedText)
            {
                case "Logout":
                    UtilitySql.Unlock_User();
                    Application.Restart();
                    break;

                case "Exit":
                    UtilitySql.Unlock_User();
                    Application.Exit();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkAll.Checked)
            {
                this.dtpStartDate.Value = Convert.ToDateTime("01-Jan-2000");
                this.dtpEndDate.Value = Convert.ToDateTime("31-Dec-" + DateTime.Today.Year.ToString());
            }
            else
            {
                this.dtpStartDate.Value = DateTime.Today;
                this.dtpEndDate.Value = DateTime.Today;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // New Patient

            int vNewID = 0;

            Object[] param = { "PatientID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.vTID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From Patient_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Patient_Tmp (PatientID, RegNo, Reg_Date, Reg_Time, User_ID, Deleted) " +
                            " Values (" + vNewID + ", 'R" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            Form frm = new Registration();
            frm.ShowDialog();
        }

        private void txtFilICDCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtFilICDCode.Text = UtilitySystem.Sys_SelectedText;
                //this.txtFilICDCodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void cboFilStateDivision_SelectedValueChanged(object sender, EventArgs e)
        {
            if ((this.cboFilStateDivision.Text != "0") && (this.cboFilStateDivision.Text != "") && (this.cboFilStateDivision.Text != "System.Data.DataRowView"))
            {
                this.cboFilTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union All Select TownshipID, Name From Township Where StateDivisionID=" + this.cboFilStateDivision.SelectedValue.ToString() + " Order By Name", 0);
                this.cboFilTownship.ValueMember = "TownshipID";
                this.cboFilTownship.DisplayMember = "Name";
            }
            else
            {
                this.cboFilTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union All Select TownshipID, Name From Township Order By Name", 0);
                this.cboFilTownship.ValueMember = "TownshipID";
                this.cboFilTownship.DisplayMember = "Name";
            }
        }

        private void lblRegNo_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilRegNo.Text = "";
        }

        private void lbName_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilPatientName.Text = "";
        }

        private void lbAge_DoubleClick(object sender, EventArgs e)
        {
            this.cboFilAge.Text = "";
        }

        private void lbPhone_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilPhone.Text = "";
        }

        private void lbDoctor_DoubleClick(object sender, EventArgs e)
        {
            this.cboFilDoctor.Text = "";
        }

        private void lbICDCode_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilICDCode.Text = "";
        }

        private void lbDocNo_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilDocNo.Text = "";
        }

        private void lbNRC_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilNRC.Text = "";
        }

        private void lbFather_DoubleClick(object sender, EventArgs e)
        {
            this.txtFilFatherName.Text = "";
        }

        private void lbState_DoubleClick(object sender, EventArgs e)
        {
            this.cboFilStateDivision.Text = "";
        }

        private void lbTownship_DoubleClick(object sender, EventArgs e)
        {
            this.cboFilTownship.Text = "";
        }

        private void dgvPatient_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strPatientID = this.dgvPatient[0, e.RowIndex].Value != DBNull.Value ? this.dgvPatient[0, e.RowIndex].Value.ToString() : "0";
            strPatientID = strPatientID != "" ? strPatientID : "0";
            int iPatientID = Convert.ToInt32(strPatientID);
            UtilitySystem.Sys_PatientID = iPatientID;
            UtilitySystem.Sys_SelectedPatientID = iPatientID;

            string strConsultID = UtilitySql.fExecSql("Select Max(ConsultID) From Consult_His Where PatientID=" + iPatientID);
            int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;

            UtilitySystem.Sys_ConsultID = iConsultID;

            this.Hide();

            if (UtilitySystem.Sys_DeptID == 5)
            {
                Form frmMain = new EMR_Win.UI.Medical_Record_Dental(iPatientID, iConsultID);
                frmMain.Show();
            }
            else if (UtilitySystem.Sys_DeptID == 6)
            {
                Form frmMain = new EMR_Win.UI.Medical_Record_Document(iPatientID, iConsultID, 0, 0);
                frmMain.Show();
            }
            else
            {
                Form frmMain = new EMR_Win.UI.Medical_Record(iPatientID);
                frmMain.Show();
            }
        }

        private void dgvAppointment_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            UtilitySystem.Sys_SelectedID = dgvAppointment[0, e.RowIndex].Value != DBNull.Value ? Convert.ToInt32(dgvAppointment[0, e.RowIndex].Value) : 0;
            btnNew_Click(sender, e);
        }

        private void gboxByType_Validated(object sender, EventArgs e)
        {
            btnSearch.Focus();
            if (rdoByRegister.Checked)
            {
                this.lblRegNo.Visible = true;
                this.txtFilRegNo.Visible = true;
                this.lblDocNo.Visible = false;
                this.txtFilDocNo.Visible = false;

                this.lblAdmNo.Visible = true;
                this.txtFilAdmissionNo.Visible = true;
                this.lblNRC.Visible = true;
                this.txtFilNRC.Visible = true;
                this.lblICDCode.Visible = false;
                this.txtFilICDCode.Visible = false;
                this.lblFather.Visible = true;
                this.txtFilFatherName.Visible = true;
                this.lblState.Visible = true;
                this.cboFilStateDivision.Visible = true;
                this.lblTownship.Visible = true;
                this.cboFilTownship.Visible = true;

                this.dgvPatient.Visible = true;
                this.dgvDocument.Visible = false;
                this.dgvAppointment.Visible = false;
            }
            else if (rdoByDocument.Checked)
            {
                this.lblRegNo.Visible = true;
                this.txtFilRegNo.Visible = true;
                this.lblDocNo.Visible = false;
                this.txtFilDocNo.Visible = false;

                this.lblAdmNo.Visible = true;
                this.txtFilAdmissionNo.Visible = true;
                this.lblNRC.Visible = true;
                this.txtFilNRC.Visible = true;
                this.lblICDCode.Visible = false;
                this.txtFilICDCode.Visible = false;
                this.lblFather.Visible = true;
                this.txtFilFatherName.Visible = true;
                this.lblState.Visible = true;
                this.cboFilStateDivision.Visible = true;
                this.lblTownship.Visible = true;
                this.cboFilTownship.Visible = true;

                this.dgvPatient.Visible = false;
                this.dgvDocument.Visible = true;
                this.dgvAppointment.Visible = false;
            }
            else if (rdoByAppointment.Checked)
            {
                this.lblRegNo.Visible = false;
                this.txtFilRegNo.Visible = false;
                this.lblDocNo.Visible = false;
                this.txtFilDocNo.Visible = false;

                this.lblAdmNo.Visible = false;
                this.txtFilAdmissionNo.Visible = false;
                this.lblNRC.Visible = false;
                this.txtFilNRC.Visible = false;
                this.lblICDCode.Visible = false;
                this.txtFilICDCode.Visible = false;
                this.lblFather.Visible = false;
                this.txtFilFatherName.Visible = false;
                this.lblState.Visible = false;
                this.cboFilStateDivision.Visible = false;
                this.lblTownship.Visible = false;
                this.cboFilTownship.Visible = false;


                this.dgvPatient.Visible = false;
                this.dgvDocument.Visible = false;
                this.dgvAppointment.Visible = true;
            }
            //btnSearch_Click(sender, e);
        }
    }
}
