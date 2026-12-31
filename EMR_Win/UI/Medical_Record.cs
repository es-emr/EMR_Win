using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;



namespace EMR_Win.UI
{
    public partial class Medical_Record : Form
    {

        int count = 0;

        BindingSource bsVisit;
        DataTable dtVisit;

        BindingSource bsMedication;
        DataTable dtMedication;

        BindingSource bsLabResult;
        DataTable dtLabResult;

        BindingSource bsVaccination;
        DataTable dtVaccination;

        BindingSource bsAllergies;
        DataTable dtAllergies;

        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        public Medical_Record()
        {
            InitializeComponent();
        }

        public Medical_Record(int iPatientID)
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

        private void Medical_Record_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load()
        {
            this.picLogo.BackgroundImage = Image.FromFile(UtilitySystem.LogoPath);

            Load_Setting();
            Load_Buttons(false);

            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;

            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();
            this.txtConsultID.Text = UtilitySystem.Sys_ConsultID.ToString();

            if (iPatientID > 0)
            {
                txtSearchPatient.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + this.txtPatientID.Text);
            }

            this.dgvVisitConsult.AutoGenerateColumns = false;
            this.dgvMedication.AutoGenerateColumns = false;
            this.dgvVaccination.AutoGenerateColumns = false;
            this.dgvAllergies.AutoGenerateColumns = false;
            this.dgvLabResult.AutoGenerateColumns = false;

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            bsEntryTmp = new BindingSource();
            dtEntryTmp = new DataTable();

            string sqlConsultTmp =
                "Select c.*, " +
                "LTRIM(RTRIM(ISNULL(di.Doctor_initial_name, '') + ' ' + ISNULL(p.Person_Name, ''))) As DoctorFullName, " +
                "ISNULL(ds.Doctor_Special_Name, '') As Doctor_Special_Name " +
                "From Consult_Tmp c " +
                "Left Join Person p On c.DoctorID = p.Person_ID " +
                "Left Join Doctor_Initial di On p.Doctor_initial_id = di.Doctor_initial_id " +
                "Left Join Doctor_Special ds On p.Doctor_Special_ID = ds.Doctor_Special_ID " +
                "Where c.UserID=" + UtilitySystem.Sys_UserID;

            dtEntryTmp = UtilitySql.GetDataTable(sqlConsultTmp, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;

            bsMedication = new BindingSource();
            dtMedication = new DataTable();

            string sqlMedication =
                    "Select med.*, " +
                    "ISNULL(m.Medicine_Name, '') As Medicine, " +
                    "ISNULL(t.Type_Name, '') As Type " +
                    "From Medication med " +
                    "Left Join Medicine m On med.MedicineID = m.Medicine_ID " +
                    "Left Join Medicine_Type t On med.Medicine_Type_ID = t.Type_id " +
                    "Where med.PatientID=" + iPatientID + " And ISNULL(med.Deleted, 0)=0";

            dtMedication = UtilitySql.GetDataTable(sqlMedication, fillOptions.normal);
            bsMedication.DataSource = dtMedication;
            dgvMedication.DataSource = bsMedication;

            bsVaccination = new BindingSource();
            dtVaccination = new DataTable();

            dtVaccination = UtilitySql.GetDataTable(
                                "Select * From Vaccination Where PatientID=" + iPatientID + " And isnull(Deleted, 0)=0 Order By VaccinationDateTime Desc",
                                fillOptions.normal);
            bsVaccination.DataSource = dtVaccination;
            dgvVaccination.DataSource = bsVaccination;

            bsAllergies = new BindingSource();
            dtAllergies = new DataTable();

            dtAllergies = UtilitySql.GetDataTable("Select * From Patient_Allergy Where PatientID=" + iPatientID, fillOptions.normal);
            bsAllergies.DataSource = dtAllergies;
            dgvAllergies.DataSource = bsAllergies;

            bsLabResult = new BindingSource();
            dtLabResult = new DataTable();

            dtLabResult = UtilitySql.GetDataTable("Select * From Lab_Test_Result Where Patient_ID=" + iPatientID + " Order By Sr", fillOptions.normal);
            bsLabResult.DataSource = dtVisit;
            dgvLabResult.DataSource = bsVisit;

            if (this.txtSearchPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
            }
            else
            {
                Fill_Tree();
            }

            if (UtilitySystem.Sys_UserGroup == 3)
            {
                this.btnSetting.Enabled = false;
            }

            Bind_Data();
        }

        private void Reload_Data()
        {
            string sqlConsultTmp =
                        "Select c.*, " +
                        "LTRIM(RTRIM(ISNULL(di.Doctor_initial_name, '') + ' ' + ISNULL(p.Person_Name, ''))) As DoctorFullName, " +
                        "ISNULL(ds.Doctor_Special_Name, '') As Doctor_Special_Name " +
                        "From Consult_Tmp c " +
                        "Left Join Person p On c.DoctorID = p.Person_ID " +
                        "Left Join Doctor_Initial di On p.Doctor_initial_id = di.Doctor_initial_id " +
                        "Left Join Doctor_Special ds On p.Doctor_Special_ID = ds.Doctor_Special_ID " +
                        "Where c.UserID=" + UtilitySystem.Sys_UserID;

            dtEntryTmp = UtilitySql.GetDataTable(sqlConsultTmp, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;

            Load_BMI_Condition();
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

        public void Fill_Tree()
        {
            this.txtPatientID.Text = this.txtPatientID.Text != "" ? this.txtPatientID.Text : "0";
            this.trvDoc.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);
            nodeParent.ForeColor = Color.DodgerBlue;

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By CategoryDesp", fillOptions.normal);

            dtTreeChild = new DataTable();

            //TreeNode nodeSummray = trvDoc.Nodes.Add("p-0", "Summary Form");
            TreeNode nodeChild;

            bool templateExist = false;
            foreach (DataRow parent in dtTreeParent.Rows)
            {
                templateExist = Convert.ToBoolean(parent["TemplateExist"]);

                nodeParent = trvDoc.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());
                if (templateExist)
                {
                    nodeParent.ForeColor = Color.MediumVioletRed;
                }

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From EMR_IMG..[PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text +
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeChild = nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                    nodeChild.ForeColor = Color.DarkBlue;
                }

                dtTreeChild = UtilitySql.GetDataTable("Select DocID, DocDate, DocNo " +
                                                    " From [Patient_Documents] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text +
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeChild = nodeParent.Nodes.Add("d-" + child["DocID"].ToString(), child["DocNo"].ToString());
                    nodeChild.ForeColor = Color.DarkGreen;
                }
            }

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            //ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

            trvDoc.ExpandAll();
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
                    // alternate colors for the next node
                    if (nextColor == firstColor)
                        ColorNodes(childNode, secondColor, firstColor);
                    else
                        ColorNodes(childNode, firstColor, secondColor);
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Form frmMain = new EMR_Win.UI.Report_Main();
            frmMain.ShowDialog();
        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            if ((this.txtSearchPatient.Text != "0") && (this.txtSearchPatient.Text != ""))
            {
                string regNo = txtSearchPatient.Text.Trim().Replace("'", "''");
                txtPatientID.Text = UtilitySql.fExecSql("Select PatientID From Patient Where RegNo='" + regNo + "'");
                txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
                UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);
                UtilitySystem.Sys_SelectedRegNo = txtSearchPatient.Text;

                int iPatientID = Convert.ToInt32(txtPatientID.Text);
                Search_Patient(iPatientID);
            }
            else
            {
                UtilitySystem.ChkSkip = true;
                Form frm = new Patient_Browser();
                frm.ShowDialog();
                if (!UtilitySystem.ChkSkip)
                {
                    this.txtSearchPatient.Text = UtilitySql.fExecSql("Select Max(RegNo) From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);
                    UtilitySystem.ChkSkip = true;
                    btnPatientSearch_Click(null, null);
                }
            }
        }

        private void Search_Patient(int iPatientID)
        {
            if (iPatientID > 0)
            {
                this.lblPatientName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
                UtilitySystem.Sys_PatientName = this.lblPatientName.Text;
                string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);

                string vImgPath = "";
                if (strSex == "1")
                {
                    vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Male.png";
                }
                else
                {
                    vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Female.png";
                }
                this.picPatientImg.BackgroundImage = new Bitmap(vImgPath);

                string strGender = UtilitySql.fExecSql("Select GenderName From Gender Where GenderID=" + strSex);

                string strAge = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + iPatientID);
                string strUPregNo = UtilitySql.fExecSql("Select U_PREG_NO From Patient Where PatientID=" + iPatientID);
                string strUAdmissionID = UtilitySql.fExecSql("Select ADMISSION_ID From Patient Where PatientID= " + iPatientID);
                string strConsultID = UtilitySql.fExecSql("Select Max(ConsultID) From Visit_His Where PatientID= " + iPatientID);

                string strGA = strGender + " / " + strAge + " Yrs";
                this.lblGender.Text = strGA;
                this.lblAge.Text = strAge;
                this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);
                //this.richTextDiagnosis.Text = UtilitySql.fExecSql("Select Diagnosis From Consult_His Where ConsultID=" + iPatientID);
                //this.richTextHOPI.Text = UtilitySql.fExecSql("Select HOPI From Consult_His Where PatientID=" + iPatientID);

                DataTable dtRFD = UtilitySql.GetDataTable("Select rfd.DiseaseID, d.Name From Risk_Factors_Diseases rfd Join Disease d On rfd.DiseaseID=d.DiseaseID Where rfd.PatientID=" + iPatientID, 0);
                
                string strDName="";
                foreach (DataRow dr in dtRFD.Rows)
                {
                    strDName = strDName != "" ? strDName + ", " : strDName;
                    strDName = strDName + (dr["Name"] != DBNull.Value ? dr["Name"].ToString() : "");
                }
                this.richTextPrevHistory.Text = strDName;

                DataTable dtRelatives = UtilitySql.GetDataTable("Select Cancer, Tuberculosis, Diabetes, HighBloodPressure, HeartProblems, Stroke, Epilepsy, MentalIllness, Suicide, Other From History_Relative Where PatientID=" + iPatientID, 0);

                string strRelatives = "";
                foreach (DataRow dr in dtRelatives.Rows)
                {
                    if (dr["Cancer"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Cancer: " + dr["Cancer"].ToString();
                    }
                    if (dr["Tuberculosis"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Tuberculosis: " + dr["Tuberculosis"].ToString();
                    }
                    if (dr["Diabetes"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Diabetes: " + dr["Diabetes"].ToString();
                    }
                    if (dr["HighBloodPressure"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "High Blood Pressure: " + dr["HighBloodPressure"].ToString();
                    }
                    if (dr["HeartProblems"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Heart Problems: " + dr["HeartProblems"].ToString();
                    }
                    if (dr["Stroke"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Stroke: " + dr["Stroke"].ToString();
                    }
                    if (dr["Epilepsy"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Epilepsy: " + dr["Epilepsy"].ToString();
                    }
                    if (dr["MentalIllness"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Mental Illness: " + dr["MentalIllness"].ToString();
                    }
                    if (dr["Suicide"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Suicide: " + dr["Suicide"].ToString();
                    }
                    if (dr["Other"] != DBNull.Value)
                    {
                        strRelatives = strRelatives != "" ? strRelatives + ", " : "";
                        strRelatives = "Other: " + dr["Other"].ToString();
                    }
                }
                this.richTextRelatives.Text = strRelatives;

                DataTable dtLife = UtilitySql.GetDataTable(
                         "Select Status_Name From (" +
                         "Select Case When Tobacco=1 Then 'Tobacco : Current' When Tobacco=2 Then 'Tobacco : Quit (' + ISNULL(CONVERT(varchar(10), TobaccoQuitDate, 103), '') + ')' When Tobacco=3 Then 'Tobacco: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         " Union Select Case When Coffee=1 Then 'Coffee : Current' When Coffee=2 Then 'Coffee : Quit (' + ISNULL(CONVERT(varchar(10), CoffeeQuitDate, 103), '') + ')' When Coffee=3 Then 'Coffee: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         " Union Select Case When Alcohol=1 Then 'Alcohol : Current' When Alcohol=2 Then 'Alcohol : Quit (' + ISNULL(CONVERT(varchar(10), AlcoholQuitDate, 103), '') + ')' When Alcohol=3 Then 'Alcohol: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         " Union Select Case When RecreationalDrugs=1 Then 'Recreational Drugs : Current' When RecreationalDrugs=2 Then 'Recreational Drugs : Quit (' + ISNULL(CONVERT(varchar(10), RecreationalDrugsQuitDate, 103), '') + ')' When RecreationalDrugs=3 Then 'Recreational Drugs: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         " Union Select Case When Counseling=1 Then 'Counseling : Current' When Counseling=2 Then 'Counseling : Quit (' + ISNULL(CONVERT(varchar(10), CounselingQuitDate, 103), '') + ')' When Counseling=3 Then 'Counseling: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         " Union Select Case When ExercisePatterns=1 Then 'Exercise Patterns : Current' When ExercisePatterns=2 Then 'Exercise Patterns : Quit (' + ISNULL(CONVERT(varchar(10), ExercisePatternsQuitDate, 103), '') + ')' When ExercisePatterns=3 Then 'Exercise Patterns: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         " Union Select Case When HazardousActivities=1 Then 'Hazardous Activities : Current' When HazardousActivities=2 Then 'Hazardous Activities : Quit (' + ISNULL(CONVERT(varchar(10), HazardousActivitiesQuitDate, 103), '') + ')' When HazardousActivities=3 Then 'HazardousActivities: Never' Else Null End As Status_Name From History_LifeStyle Where PatientID=" + iPatientID +
                         ") Tmp Where Status_Name is not null", 0);

                string strLife = "";
                foreach (DataRow dr in dtLife.Rows)
                {
                    strLife = strLife != "" ? strLife + ", " : "";
                    strLife = strLife + dr["Status_Name"].ToString();
                }
                this.richTextLifeStyle.Text = strLife;

                //this.richTextTreatment.Text = UtilitySql.fExecSql("Select Treatment From Consult_His Where PatientID=" + iPatientID);
                //this.richTextNote.Text = UtilitySql.fExecSql("Select Note From Consult_His Where PatientID=" + iPatientID);
                //this.richTextReferTo.Text = UtilitySql.fExecSql("Select ReferTo From Consult_His Where PatientID=" + iPatientID);

                this.richTextDiagnosis.Text = "";
                this.richTextHOPI.Text = "";
                //this.richTextPrevHistory.Text = "";
                this.richTextTreatment.Text = "";
                this.richTextNote.Text = "";
                this.richTextReferTo.Text = "";

                this.txtUPregNo.Text = strUPregNo.ToString();
                this.txtAdmissionID.Text = strUAdmissionID.ToString();
                this.txtConsultID.Text = strConsultID.ToString();

                //dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                //bsVisit.DataSource = dtVisit;
                //dgvVisitConsult.DataSource = bsVisit;
                //dgvVisitConsult.Invalidate();
                //dgvVisitConsult.Refresh();

                dtVisit = UtilitySql.GetDataTable(
                                    "Select * From Visit_His Where PatientID=" + UtilitySystem.Sys_PatientID + " And DeptID=" + UtilitySystem.Sys_DeptID + " And isnull(Deleted,0)=0 Order By ConsultID Asc",
                                    fillOptions.normal);
                bsVisit.DataSource = dtVisit;
                dgvVisitConsult.DataSource = bsVisit;
                dgvVisitConsult.Invalidate();
                dgvVisitConsult.Refresh();

                if (dtVisit.Rows.Count > 0)
                {
                    int lastRowIndex = dtVisit.Rows.Count - 1;

                    dgvVisitConsult.ClearSelection();
                    dgvVisitConsult.Rows[lastRowIndex].Selected = true;
                    dgvVisitConsult.CurrentCell = dgvVisitConsult.Rows[lastRowIndex].Cells["dgVisitTxtCTime"];

                    string lastConsultID = dgvVisitConsult.Rows[lastRowIndex].Cells["dgVisitTxtConsultID"].Value?.ToString() ?? "0";
                    this.txtConsultID.Text = lastConsultID;
                    UtilitySystem.Sys_ConsultID = Convert.ToInt32(lastConsultID);

                    UtilitySql.AppendProcedure("Consult_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);
                    Reload_Data();
                }
                else
                {
                    this.txtConsultID.Text = "0";
                    UtilitySystem.Sys_ConsultID = 0;
                    UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                    Reload_Data();
                    //clearFunction();
                }

                string sqlMedication =
                        "Select med.*, " +
                        "ISNULL(m.Medicine_Name, '') As Medicine, " +
                        "ISNULL(t.Type_Name, '') As Type " +
                        "From Medication med " +
                        "Left Join Medicine m On med.MedicineID = m.Medicine_ID " +
                        "Left Join Medicine_Type t On med.Medicine_Type_ID = t.Type_id " +
                        "Where med.PatientID=" + UtilitySystem.Sys_PatientID + " And ISNULL(med.Deleted, 0)=0";

                dtMedication = UtilitySql.GetDataTable(sqlMedication, fillOptions.normal);
                bsMedication.DataSource = dtMedication;
                dgvMedication.DataSource = bsMedication;
                dgvMedication.Invalidate();
                dgvMedication.Refresh();

                DataTable dtInf = UtilitySql.GetDataTable(
                    "Select i.Name From Patient_Infection pi " +
                    "Join Infection i On pi.InfectionID = i.InfectionID " +
                    "Where pi.PatientID=" + iPatientID + " And isnull(pi.Deleted, 0) = 0", 0);

                string strInf = "";
                foreach (DataRow dr in dtInf.Rows)
                {
                    string name = dr["Name"] != DBNull.Value ? dr["Name"].ToString().Trim() : "";
                    if (!string.IsNullOrEmpty(name))
                    {
                        strInf = strInf != "" ? strInf + ", " + name : name;
                    }
                }
                this.lblInfection.Text = "Infection:(" + strInf + ")";

                dtVaccination = UtilitySql.GetDataTable(
                                    "Select * From Vaccination Where PatientID=" + UtilitySystem.Sys_PatientID + " And isnull(Deleted, 0)=0 Order By VaccinationDateTime Desc",
                                    fillOptions.normal);
                bsVaccination.DataSource = dtVaccination;
                dgvVaccination.DataSource = bsVaccination;

                dtAllergies = UtilitySql.GetDataTable(
                                "Select pa.*, ISNULL(s.SeverityName, '') As SeverityName " +
                                "From Patient_Allergy pa " +
                                "Left Join Severity s On pa.SeverityID = s.SeverityID " +
                                "Where pa.PatientID=" + UtilitySystem.Sys_PatientID + " And isnull(pa.Deleted,0)=0",
                                fillOptions.normal);
                bsAllergies.DataSource = dtAllergies;
                dgvAllergies.DataSource = bsAllergies;
                dgvAllergies.Invalidate();
                dgvAllergies.Refresh();

                dtLabResult = UtilitySql.GetDataTable("Select * From Lab_Test_Result Where Patient_ID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsLabResult.DataSource = dtLabResult;
                dgvLabResult.DataSource = bsLabResult;
                dgvLabResult.Invalidate();
                dgvLabResult.Refresh();

                Fill_Tree();

                Load_BMI_Condition();

                Load_Buttons(true);
            }
            else
            {
                MessageBox.Show("Patient Not Found!");
            }

        }

        private void Load_Buttons(bool vStatus)
        {
            btnAddScan.Enabled = vStatus;
            btnAddDoc.Enabled = vStatus;
            btnPrint.Enabled = vStatus;
            btnTrashBin.Enabled = vStatus;
        }

        private void Load_BMI_Condition()
        {
            string strHeight = "", strWeight = "", strBMI = "", strBMICondition = "";
            decimal dHeight = 0, dWeight = 0, dBMI = 0;

            if (bsEntryTmp.Count == 0)
            {
                strHeight = UtilitySql.fExecSql("Select Height From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);
                dHeight = strHeight == "" ? 0 : Convert.ToDecimal(strHeight);
                lblHeightData.Text = strHeight;
                strWeight = UtilitySql.fExecSql("Select Body_Weight From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);
                dWeight = strWeight == "" ? 0 : Convert.ToDecimal(strWeight);
                lblWeightData.Text = strWeight;
                strBMI = UtilitySql.fExecSql("Select dbo.Calculate_BMI(" + dHeight + ", " + dWeight + ")");
                dBMI = strBMI == "" ? Convert.ToDecimal(strBMI) : 0;
                lblBMIData.Text = strBMI;
                strBMICondition = UtilitySql.fExecSql("Select dbo.Calculate_BMI_Condition(" + dHeight + ", " + dWeight + ")");
                lblBMICondition.Text = strBMICondition;
            }

            if (lblBMICondition.Text.Contains("Over"))
            {
                lblBMICondition.ForeColor = Color.DarkRed;
            }
            else if (lblBMICondition.Text.Contains("Under"))
            {
                lblBMICondition.ForeColor = Color.DarkBlue;
            }
            else
            {
                lblBMICondition.ForeColor = Color.DarkGreen;
            }
        }

        private void dgvVisitConsult_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVisitConsult.SelectedRows == null) return;
            if (dgvVisitConsult.SelectedRows.ToString() == "{NewItemPlaceholder}") return;

            //string strDocID = this.dgvVisitConsult[0, e.RowIndex].Value.ToString();
            //int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;
            //this.txtDocID.Text = strDocID;
            //var _Select = (DataClass.Consult_His)dgvVisitConsult.SelectedItem;

            //if ((txtSearchPatient.Text == "" && PatientID.ToString() != "") || (_Select.PatientID != UtilitySystem.Sys_SelectedPatientID))
            {
                //UtilitySystem.Sys_SelectedPatientID = _Select.PatientID;
                //txtPatientID.Text = _Select.PatientID.ToString();

                //MongoDatabase md = cn.database();
                //MongoCollection<DataClass.Patient> colPatient = md.GetCollection<Patient>("patient");
                //txtPatient.Text = colPatient.FindAll().Where(p => p.PATIENTID == _Select.PatientID).ToList().Single().REGNO;

                //PatientInfo_Search(false);
            }

            //if (_Select.ConsultID.ToString() == "" || _Select.ConsultID == 0)
            //{
            //    UtilitySystem.Sys_SelectedConsultID = 0;
            //    UtilitySystem.Sys_SelectedConsultNo = 0;
            //}
            //else
            //{
            //    UtilitySystem.Sys_SelectedConsultID = _Select.ConsultID;
            //    UtilitySystem.Sys_SelectedConsultNo = _Select.ConsultNo;
            //}
            //UtilitySystem.Sys_SelectedID = UtilitySystem.Sys_SelectedConsultID;

            //txtConsultID.Text = UtilitySystem.Sys_SelectedConsultID.ToString();

            //UtilitySystem.Sys_DeptID = (UtilitySystem.Sys_DeptID != 0) ? UtilitySystem.Sys_DeptID : 1;
            //Fill_Tree();

            //Search_Detail_Visit();

            //UtilitySystem.Sys_SelectedID = 0;
            //UtilitySystem.Sys_SelectedValue = 0;
            //UtilitySystem.Sys_SelectedText = "";
            //UtilitySystem.Sys_Short = "";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = txtSearchPatient.Text;
            UtilitySystem.Sys_SelectedPatientID = Convert.ToInt64(txtPatientID.Text);
            UtilitySystem.Sys_SelectedRegNo = Convert.ToString(lblPatientRegNo);
            //UtilitySystem.Sys_SelectedAdmissionID = Convert.ToInt64(txtad);
            UtilitySystem.Sys_SelectedUCode = lblUCode.Text;

            if (UtilitySystem.Sys_SelectedPatientID == 0)
            {
                if (UtilitySystem.Sys_ChkEntry == false) { return; }
            }

            Registration window = new Registration();
            window.ShowDialog();

            if (UtilitySystem.Sys_SelectedPatientID == 0)
            {
                txtSearchPatient.Text = "";
                //clearFunction();
                return;
            }
            else
            {
                if (txtSearchPatient.Text == "")
                {
                    txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;
                }
            }

            if ((txtSearchPatient.Text == "") || (txtSearchPatient.Text == "0"))
            {
                txtSearchPatient.Text = "";
                //clearFunction();

                UtilitySystem.Sys_SelectedText = "";
                UtilitySystem.Sys_SelectedID = 0;

                return;
            }
            else
            {
                btnSearch_Click(sender, e);

                UtilitySystem.Sys_SelectedText = "";
                UtilitySystem.Sys_SelectedID = 0;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PatientInfo_Search(true);
        }

        public void PatientInfo_Search(bool chkVisit)
        {
            bool chkFind = false;
            if (txtSearchPatient.Text == "")
            {


                Registration window = new Registration();
                window.ShowDialog();

                if ((string.IsNullOrEmpty(UtilitySystem.Sys_SelectedUPregNo) ? "-9" : UtilitySystem.Sys_SelectedUPregNo) != "-9")
                {
                    lblPatientRegNo.Text = UtilitySystem.Sys_SelectedRegNo;
                    txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;
                    chkFind = true;
                }

                if ((string.IsNullOrEmpty(UtilitySystem.Sys_SelectedPatientID.ToString()) ? "0" : UtilitySystem.Sys_SelectedPatientID.ToString()) != "0")
                {
                    txtSearchPatient.Text = UtilitySystem.Sys_SelectedPatientID.ToString();
                    chkFind = true;
                }

                if ((string.IsNullOrEmpty(UtilitySystem.Sys_SelectedAdmissionID.ToString()) ? "0" : UtilitySystem.Sys_SelectedAdmissionID.ToString()) != "0")
                {
                    txtAdmissionID.Text = UtilitySystem.Sys_SelectedAdmissionID.ToString();
                    chkFind = true;
                }

                if ((string.IsNullOrEmpty(UtilitySystem.Sys_SelectedUCode.ToString()) ? "0" : UtilitySystem.Sys_SelectedUCode.ToString()) != "0")
                {
                    lblUCode.Text = UtilitySystem.Sys_SelectedUCode.ToString();
                    chkFind = true;
                }

                UtilitySystem.Sys_SelectedID = 0;

                if (UtilitySystem.ChkSkip == false)
                {
                    if ((txtSearchPatient.Text == "") || (txtSearchPatient.Text == "0"))
                    {
                        MessageBox.Show("Pls fill Patient ID!");
                        txtSearchPatient.Text = "";
                        clearFunction();
                        return;
                    }
                }
                else
                {
                    UtilitySystem.ChkSkip = false;
                    if ((txtSearchPatient.Text == "") || (txtSearchPatient.Text == "0"))
                    {
                        txtSearchPatient.Text = "";
                        clearFunction();
                        return;
                    }
                }
            }

            UtilitySystem.Sys_SelectedText = txtSearchPatient.Text;

            string connectionString = UtilitySql.Sql_CnnStr;



            using (SqlConnection cmd = new SqlConnection(connectionString))
            {
                cmd.Open();

                string query = "SELECT * FROM patient WHERE REGNO = @RegNo";
                using (SqlCommand command = new SqlCommand(query, cmd))
                {
                    command.Parameters.AddWithValue("@RegNo", txtSearchPatient.Text);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {

                        if (reader.Read())
                        {

                            txtSearchPatient.Text = reader["REGNO"].ToString();

                        }
                        else
                        {

                            MessageBox.Show("Patient not found!");
                        }
                    }
                }
            }



            long vID;
            Int64.TryParse(txtSearchPatient.Text, out vID);

            int count = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();


                string query = "SELECT COUNT(*) FROM patient WHERE REGNO = @Regno OR U_PREG_NO = @upregno OR UCode = @ucode";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@Regno", txtSearchPatient.Text);
                    cmd.Parameters.AddWithValue("@upregno", txtUPregNo.Text);
                    cmd.Parameters.AddWithValue("@ucode", lblUCode.Text);


                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }



            if (vID != 0)
            {
                if (count < 1)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // SQL query checking if vID matches PATIENTID OR ADMISSION_ID
                        string query = "SELECT COUNT(*) FROM patient WHERE PATIENTID = @vID OR ADMISSION_ID = @vID";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@vID", vID);

                            // Execute scalar to get the matching number of records directly
                            count = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                }
            }

            if (count < 1)
            {
                if (UtilitySystem.Sys_AutoLink_iCare == true)
                {
                    try
                    {
                        OracleSearch();
                        //Oracle_Search_Lab_His();
                    }
                    catch (InvalidOperationException i)
                    {
                        MessageBox.Show("Patient Not Found!");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Patient Not Found!");
                    clearFunction();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Select all columns for the matching registration number
                    string query = "SELECT PATIENTID, REGNO, U_PREG_NO, ADMISSION_ID, UCode FROM patient WHERE REGNO = @RegNo";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RegNo", txtSearchPatient.Text);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // 2. Instead of a foreach loop, 'if (reader.Read())' gets the matching record directly
                            if (reader.Read())
                            {
                                // Populate global SysUtility variables directly from database columns
                                UtilitySystem.Sys_SelectedPatientID = Convert.ToInt64(reader["PATIENTID"]);
                                UtilitySystem.Sys_SelectedRegNo = reader["REGNO"].ToString();
                                UtilitySystem.Sys_SelectedUPregNo = reader["U_PREG_NO"].ToString();
                                UtilitySystem.Sys_SelectedAdmissionID = Convert.ToInt64(reader["ADMISSION_ID"]);
                                UtilitySystem.Sys_SelectedUCode = reader["UCode"].ToString();
                            }
                        }
                    }
                }

                txtSearchPatient.Text = UtilitySystem.Sys_SelectedPatientID.ToString();
                lblPatientRegNo.Text = UtilitySystem.Sys_SelectedRegNo;
                txtUPregNo.Text = UtilitySystem.Sys_SelectedUPregNo;
                txtAdmissionID.Text = UtilitySystem.Sys_SelectedAdmissionID.ToString();
                lblUCode.Text = UtilitySystem.Sys_SelectedUCode;

                clearFunction();

                Search();

                if (chkVisit == true)
                {
                    VisitGridSearch();

                    //lblPrevHis_MouseUp(null, null);
                }
            }
        }

        public void clearFunction()
        {
            txtSearchPatient.Text = "";
            lblPatientRegNo.Text = "";
            txtUPregNo.Text = "";
            txtAdmissionID.Text = "";
            lblUCode.Text = "";
            txtConsultID.Text = "0";
            UtilitySystem.Sys_SelectedConsultID = 0;
            txtPatientID.Text = "0";

            UtilitySystem.Sys_SelectedRegNo = "";
            UtilitySystem.Sys_SelectedUPregNo = "";
            UtilitySystem.Sys_SelectedAdmissionID = 0;
            UtilitySystem.Sys_SelectedUCode = "";
            UtilitySystem.Sys_PatientID = 0;
            UtilitySystem.Sys_PatientName = "";
            UtilitySystem.Sys_SelectedConsultID = 0;
            UtilitySystem.Sys_ConsultID = 0;

            this.lblPatientName.Text = "";
            UtilitySystem.Sys_PatientName = "";
            string strSex = "2";

            string vImgPath = "";
            if (strSex == "1")
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Male.png";
            }
            else
            {
                vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Female.png";
            }
            this.picPatientImg.BackgroundImage = new Bitmap(vImgPath);

            this.lblGender.Text = "";
            this.lblAge.Text = "";
            this.lblPatientRegNo.Text = "";
            this.lblUCode.Text = "";
            this.lblAddress.Text = "";
            this.richTextDiagnosis.Text = "";
            this.richTextHOPI.Text = "";
            this.richTextTreatment.Text = "";
            this.richTextNote.Text = "";
            this.txtUPregNo.Text = "";
            this.txtAdmissionID.Text = "";
            this.txtConsultID.Text = "";

            this.lblDDate.Text = null;
            this.lblDoctorName.Text = null;

            this.lblSpecialist.Text = null;

            this.lblVitalDate.Text = null;
            this.lblPulseData.Text = null;
            this.lblTempData.Text = null;
            this.lblRespData.Text = null;
            this.lblHeightData.Text = null;
            this.lblWeightData.Text = null;
            this.lblBMIData.Text = null;
            this.lblBloodData1.Text = null;
            this.lblBloodData2.Text = null;
            this.lblBMICondition.Text = null;
            this.lblRBSData.Text = null;
            this.lblGCSData.Text = null;

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID=0", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;
            dgvVisitConsult.Invalidate();
            dgvVisitConsult.Refresh();

            dtMedication = UtilitySql.GetDataTable("Select * From Medication Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
            bsMedication.DataSource = dtMedication;
            dgvMedication.DataSource = bsMedication;
            dgvMedication.Invalidate();
            dgvMedication.Refresh();
        }

        public void OracleSearch()
        {

            //Oracle.ManagedDataAccess.Client.OracleConnection conn = new Oracle.ManagedDataAccess.Client.OracleConnection(oradb.Connection());
            //conn.Open();
            //OracleCommand cmd = new OracleCommand();
            //cmd.Connection = conn;
            ////cmd.CommandText = "select a.u_admission_id,a.admission_id,a.u_preg_no,p.patient_name, a.u_admission_id, p.age, p.sex,p.father_name,"
            ////                    + "a. admission_date,a.admission_date,a.discharge_date,pp.address,d.doctor_name "
            ////                    + "from admitted_patient a "
            ////                    + "join patient p on a.preg_no = p.preg_no "
            ////                    + "join patient_personal pp on a.preg_no = pp.preg_no "
            ////                    + "join doctors d on a.doctor_id = d.doctor_id "
            ////                    + "where a.u_preg_no = :para";

            //cmd.CommandText = " select p.preg_no,p.reg_date,p.patient_name,p.age, p.sex,p.body_weight,p.blood_group,p.date_of_birth,p.u_preg_no,"
            //                    + " p.spouse_name,p.city_id,p.reg_time,p.opd_no,p.doctor_id,p.visit_id,p.deposit,p.father_name,null as age_month,null as age_day,null as dis_id,null as dis_date,null as vlg_id,null as tsp_id,null as email,null as admission_id,null as u_admission_id,"
            //                    + " pp.address,pp.NRC_CITY_CODE,pp.NRC_TSP_ID,pp.NRC_CITIZEN_ID,pp.NRC_NO,pp.nrc,pp.married,null as village,pp.tsp_id as township,pp.phone,pp.height,pp.r_address,pp.r_phone,null as city, p.passport_no, p.nation_id "
            //                    + " from patient p "
            //                    + " left join patient_personal pp on p.preg_no = pp.preg_no "
            //                    + " where p.U_Preg_No = :para";
            //cmd.CommandType = CommandType.Text;

            //cmd.Parameters.Add(new OracleParameter("para", txtPatient.Text));
            //OracleDataReader dr = cmd.ExecuteReader();

            //dr.Read();

            //var vpreg_no = dr["preg_no"].ToString();

            //var vreg_date = dr["reg_date"].ToString();
            //var vPname = dr["patient_name"].ToString();

            //var vage = "";
            //if (FormSetting.IsNull(dr["date_of_birth"], "") != "")
            //    vage = SysUtility.Calculate_Age_Year(Convert.ToDateTime(dr["date_of_birth"].ToString())).ToString();
            //else
            //    vage = dr["Age"].ToString();

            //var vsex = dr["sex"].ToString();
            //var vbodyweight = dr["body_weight"].ToString();


            //var vblood = dr["blood_group"].ToString();
            //var vdob = dr["date_of_birth"].ToString();
            //var vu_preg_no = dr["u_preg_no"].ToString();


            //var vspouse_name = dr["spouse_name"].ToString();
            //var vcity_id = dr["city_id"].ToString();
            //var vreg_time = dr["reg_time"].ToString();


            //var vopd_no = dr["opd_no"].ToString();
            //var vdoctorid = dr["doctor_id"].ToString();
            //var vVisitid = dr["visit_id"].ToString();

            //var vdeposit = dr["deposit"].ToString();
            //var vfather = dr["father_name"].ToString();

            //var vagemonth = "";
            //if (FormSetting.IsNull(dr["date_of_birth"], "") != "")
            //    vagemonth = SysUtility.Calculate_Age_Month(Convert.ToDateTime(dr["date_of_birth"].ToString())).ToString();

            //var vageday = "";
            //if (FormSetting.IsNull(dr["date_of_birth"], "") != "")
            //    vageday = SysUtility.Calculate_Age_Day(Convert.ToDateTime(dr["date_of_birth"].ToString())).ToString();

            //var vdisid = dr["dis_id"].ToString();
            //var vdisdate = dr["dis_date"].ToString();

            //var vVlgid = dr["vlg_id"].ToString();
            //var vtspid = dr["tsp_id"].ToString();
            //var vemail = dr["email"].ToString();

            //var vadmissionid = dr["admission_id"].ToString();
            //var vreg_no = dr["admission_id"].ToString();
            //var vpatient_id = dr["admission_id"].ToString();
            //var vuadmissionid = dr["u_admission_id"].ToString();
            //var vaddress = dr["address"].ToString();

            //Int32 vNRC_CITY_CODE = Convert.ToInt32(FormSetting.IsNull(dr["NRC_CITY_CODE"].ToString(), "0"));
            //Int32 vNRC_TSP_ID = Convert.ToInt32(FormSetting.IsNull(dr["NRC_TSP_ID"].ToString(), "0"));
            //Int32 vNRC_CITIZEN_ID = Convert.ToInt32(FormSetting.IsNull(dr["NRC_NO"].ToString(), "0"));
            //String vNRC_NO = FormSetting.IsNull(dr["NRC_CITY_CODE"].ToString(), "");
            //var vnrc = dr["nrc"].ToString();

            //var vmarried = dr["married"].ToString();
            //var vvlg = dr["village"].ToString();
            //var vtsp = dr["township"].ToString();
            //var vphone = dr["phone"].ToString();

            //var vheight = dr["height"].ToString();
            //var vr_address = dr["r_address"].ToString();
            //var vr_phone = dr["r_phone"].ToString();
            //var vcity = dr["city"].ToString();
            //var vpassport = dr["passport_no"].ToString();
            //var vnation = dr["nation_id"].ToString();

            //dr.Dispose();
            //cmd.Dispose();

            //conn.Dispose();

            //string vVillageData;
            //if (vVlgid == "" || vVlgid == null)
            //{
            //    vVillageData = vvlg;
            //}

            //else
            //{
            //    vVillageData = vVlgid;
            //}

            //string vTspData;
            //if (vtspid == "" || vtspid == null)
            //{
            //    vTspData = vtsp;
            //}
            //else
            //{
            //    vTspData = vtspid;
            //}

            //string vCityData;
            //if (vcity_id == "" || vcity_id == null)
            //{
            //    vCityData = vcity;
            //}
            //else
            //{
            //    vCityData = vcity_id;
            //}

            //MongoDatabase md = cn.database();

            //MongoCollection<DataClass.Sequence> collectionSeq = md.GetCollection<DataClass.Sequence>("Sequence");
            //var patient = collectionSeq.FindAll();

            //long patid;
            //var initPat = (from p in collectionSeq.AsQueryable<DataClass.Sequence>()
            //               select p);
            //if (initPat.ToList().Count() > 0)
            //{
            //    patid = Convert.ToInt64(initPat.Max(p => p.PATIENTID)) + 1;
            //}
            //else
            //{
            //    patid = 1;
            //}

            //DataClass.Sequence Seq = cn.cnSequence().FindOne();
            //var querySeq = Query<DataClass.Sequence>.EQ(mb => mb._id, Seq._id);
            //var UpdSeq = new DataClass.Sequence
            //{
            //    _id = Seq._id,
            //    AllergyID = Seq.AllergyID,
            //    AllergyCategoryID = Seq.AllergyCategoryID,
            //    CityId = Seq.CityId,
            //    ConsultID = Seq.ConsultID,
            //    ConsultNo = Seq.ConsultNo,
            //    ConsultType = Seq.ConsultType,
            //    Country_id = Seq.Country_id,
            //    NATION_ID = Seq.NATION_ID,
            //    DeptID = Seq.DeptID,
            //    Diagnosis_ID = Seq.Diagnosis_ID,
            //    DiseaseID = Seq.DiseaseID,
            //    Doctor_initial_id = Seq.Doctor_initial_id,
            //    Doctor_Special_ID = Seq.Doctor_Special_ID,
            //    ExamID = Seq.ExamID,
            //    Generic_id = Seq.Generic_id,
            //    VaccinationID = Seq.VaccinationID,
            //    MedicationID = Seq.MedicationID,
            //    Medicine_ID = Seq.Medicine_ID,
            //    Brand_Id = Seq.Brand_Id,
            //    Chemical_id = Seq.Chemical_id,
            //    Type_id = Seq.Type_id,
            //    P_Allergy_ID = Seq.P_Allergy_ID,
            //    DocID = Seq.DocID,
            //    ReactionID = Seq.ReactionID,
            //    SeverityID = Seq.SeverityID,
            //    TownshipID = Seq.TownshipID,
            //    StateDivisionID = Seq.StateDivisionID,
            //    VillageId = Seq.VillageId,
            //    category_id = Seq.category_id,
            //    Doctor_ID = Seq.Doctor_ID,
            //    PREG_NO = Seq.PREG_NO,
            //    PATIENTID = patid,
            //    REGNO = Seq.REGNO,
            //    ADMISSION_ID = Seq.ADMISSION_ID,
            //    LAB_CLASS_ID = Seq.LAB_CLASS_ID,
            //    LAB_TEST_CODE = Seq.LAB_TEST_CODE,
            //    RESULT_CODE = Seq.RESULT_CODE,
            //    LAB_ID = Seq.LAB_ID,
            //    Userid = Seq.Userid,
            //    InfectionID = Seq.InfectionID,
            //    E_LAB_ID = Seq.E_LAB_ID,
            //    CitizenType = Seq.CitizenType
            //};
            //var replacement = Update<DataClass.Sequence>.Replace(UpdSeq);
            //cn.cnSequence().Update(querySeq, replacement);


            //MongoCollection<DataClass.Patient> collection = md.GetCollection<DataClass.Patient>("patient");
            //var rPatient = new DataClass.Patient()
            //{
            //    ADMISSION_ID = Convert.ToInt64(FormSetting.IsNull(vadmissionid, "0")),
            //    PATIENTID = patid,
            //    REGNO = vu_preg_no,
            //    UCode = "",
            //    PREG_NO = FormSetting.IsNull(vpreg_no, ""),
            //    U_PREG_NO = FormSetting.IsNull(vu_preg_no, ""),
            //    PATIENT_NAME = FormSetting.IsNull(vPname, ""),
            //    SEX = FormSetting.IsNull(vsex, ""),

            //    AGE = FormSetting.IsNull(Convert.ToString(vage), ""),
            //    AGE_MONTH = FormSetting.IsNull(Convert.ToString(vagemonth), ""),
            //    AGE_DAY = FormSetting.IsNull(Convert.ToString(vageday), ""),
            //    FATHER_NAME = FormSetting.IsNull(vfather, ""),
            //    REG_DATE = Convert.ToDateTime(FormSetting.IsNull(vreg_date, DateTime.Today.ToString("dd-MMM-yyyy"))).ToString("dd-MMM-yyyy"),
            //    BODY_WEIGHT = FormSetting.IsNullDecimal(vbodyweight, 0),
            //    BLOOD_GROUP = FormSetting.IsNull(vblood, ""),
            //    DATE_OF_BIRTH = Convert.ToDateTime(FormSetting.IsNull(vdob, DateTime.Today.ToString("dd-MMM-yyyy"))),
            //    SPOUSE_NAME = FormSetting.IsNull(vspouse_name, ""),

            //    CITY_ID = FormSetting.IsNull(Convert.ToString(vCityData), ""),
            //    REG_TIME = Convert.ToDateTime(FormSetting.IsNull(vreg_time, DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"))).ToString("dd-MMM-yyyy hh:mm:ss tt"),
            //    DOCTOR_ID = FormSetting.IsNull(vdoctorid, ""),
            //    TSP_ID = "", //TSP_ID = FormSetting.IsNull(vTspData, ""),
            //    PASSPORT_NO = FormSetting.IsNull(vpassport, ""),
            //    NATION_ID = FormSetting.IsNull(vnation, ""),
            //    EMAIL = FormSetting.IsNull(vemail, ""),
            //    VLG_ID = FormSetting.IsNull(vVillageData, ""),
            //    HEIGHT = FormSetting.IsNullDecimal(vheight, 0),
            //    PHONE = FormSetting.IsNull(vphone, ""),
            //    ADDRESS = FormSetting.IsNull(vaddress, ""),
            //    R_ADDRESS = FormSetting.IsNull(vr_address, ""),

            //    NRC_StateDivisionID = 0,
            //    NRC_TownshipID = 0,
            //    NRC_CitizenType = 0,
            //    NRC_RegNo = "",
            //    NRC = FormSetting.IsNull(vnrc, ""),

            //    MARRIED = FormSetting.IsNull(vmarried, ""),
            //    //ALLERGY = FormSetting.IsNull(txtAllergies.Text, "")

            //};
            //cn.cnPatient().Insert(rPatient);
        }

        private void Search()
        {
            if (txtSearchPatient.Text.Length > 0)
            {
                string queryPatient = "SELECT * FROM patient";
                string queryCategory = "SELECT * FROM category";
                string queryAllergy = "SELECT * FROM Allegies";
                string queryAllergy_Category = "SELECT * FROM Allergy_Category";
                string queryDoctor = "SELECT * FROM doctor";
                string queryDoctorInitial = "SELECT * FROM Doctor_Initial";
                string queryDoctorSpecial = "SELECT * FROM Doctor_Special";
                string queryMedicine = "SELECT * FROM Medicine";

                string queryReaction = "SELECT * FROM Reaction";
                string querySeverity = "SELECT * FROM Severity";
                string queryConsultHis = "SELECT * FROM Consult_His";
                string queryMedication = "SELECT * FROM Medication";

                string queryPatientDoc = "SELECT * FROM Patient_Documents";
                string queryPDProgressNote = "SELECT * FROM Patient_Documents";
                string queryPDTreatmentChart = "SELECT * FROM Patient_Documents";
                string queryPDAdmissionNote = "SELECT * FROM Patient_Documents";
                string queryPDEmergencyServiceRecord = "SELECT * FROM Patient_Documents";
                string queryPDSummary = "SELECT * FROM Patient_Documents";
                string queryPDPreOperationCheckList = "SELECT * FROM Patient_Documents";
                string queryPDAnaestheticRecordSheet = "SELECT * FROM Patient_Documents";
                string queryPDOperationNote = "SELECT * FROM Patient_Documents";
                string queryPDDiabetesControlChart = "SELECT * FROM Patient_Documents";
                string queryRiskFactorsDiseases = "SELECT * FROM Risk_Factors_Diseases";
                string queryDisease = "SELECT * FROM Disease";


                Fill_Tree();



                string connectionString = UtilitySql.Sql_CnnStr;

                DataTable patients = new DataTable();
                DataTable Medication = new DataTable();
                DataTable doctors = new DataTable();
                DataTable doctorspecial = new DataTable();
                DataTable doctorinitial = new DataTable();
                DataTable cHis = new DataTable();
                DataTable riskdiseases = new DataTable();
                DataTable patientInfections = new DataTable();
                DataTable patientAllergies = new DataTable();


                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("", conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {

                            cmd.CommandText = "SELECT * FROM patient WHERE PATIENTID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(patients);


                            cmd.CommandText = "SELECT * FROM medication WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(Medication);


                            cmd.CommandText = "SELECT * FROM doctor";
                            cmd.Parameters.Clear();
                            adapter.Fill(doctors);


                            cmd.CommandText = "SELECT * FROM doctor_special";
                            adapter.Fill(doctorspecial);


                            cmd.CommandText = "SELECT * FROM doctor_initial";
                            adapter.Fill(doctorinitial);


                            cmd.CommandText = "SELECT * FROM consult_his WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(cHis);


                            cmd.CommandText = "SELECT * FROM risk_factors_diseases WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(riskdiseases);
                        }
                    }
                }

                string strDisease = "";

                // Use this ONLY if the .Document line above tells you it doesn't exist
                richTextHOPI.Clear(); // Clears old text

                foreach (DataRow rdisease in riskdiseases.Rows)
                {
                    if (rdisease != null)
                    {
                        string strDiseases = rdisease["Name"].ToString();

                        if (strDisease.Contains("(Specify)") == false)
                        {
                            richTextHOPI.AppendText(strDisease + Environment.NewLine);
                        }
                        else
                        {
                            richTextHOPI.AppendText(rdisease["Name"].ToString() + Environment.NewLine);
                        }
                    }
                }

                if (patients.Rows.Count > 0)
                {

                    DataRow ptns = patients.Rows[0];

                    count += 1;


                    lblSearchPatient.Text = ptns["PATIENT_NAME"].ToString();
                    lblPatientRegNo.Text = txtSearchPatient.Text;
                    lblUCode.Text = "(" + lblUCode.Text + ")";

                    string gender = ptns["SEX"].ToString();
                    lblGender.Text = gender;


                    if (gender == "M")
                    {
                        picPatientImg.Image = Image.FromFile(@"Images\Common\Patient_Male.png");
                    }
                    else
                    {
                        picPatientImg.Image = Image.FromFile(@"Images\Common\Patient_Female.png");
                    }


                    lblAge.Text = ptns["AGE"].ToString();
                    lblAddress.Text = ptns["ADDRESS"].ToString();


                    DataRow ptns2 = patients.Rows[0];
                    count += 1;


                    string docInitial = ptns2["Doctor_initial_name"]?.ToString() ?? "";
                    string docName = ptns2["Doctor_Name"]?.ToString() ?? "";
                    string docSpecial = ptns2["Doctor_Special_Name"]?.ToString() ?? "";


                    string fullDoctorName = $"{docInitial} {docName}".Trim();

                    // 3. Update the UI Labels
                    if (!string.IsNullOrWhiteSpace(docName))
                    {
                        lblDoctorName.Text = fullDoctorName;

                    }
                    else
                    {
                        lblDoctorName.Text = "";

                    }

                    if (!string.IsNullOrWhiteSpace(docSpecial))
                    {
                        lblSpecialist.Text = docSpecial;

                    }
                    else
                    {
                        lblSpecialist.Text = "";

                    }
                }


                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();


                    using (SqlCommand cmd = new SqlCommand("", conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {

                            cmd.CommandText = "SELECT * FROM patient WHERE PATIENTID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(patients);


                            cmd.CommandText = @"
                                                SELECT pi.*, i.Name AS InfectionName 
                                                FROM Patient_Infection pi
                                                INNER JOIN Infection i ON pi.InfectionID = i.InfectionID 
                                                WHERE pi.PatientID = @PatientID";

                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(patientInfections);
                        }
                    }

                    List<string> infectionList = new List<string>();

                    foreach (DataRow rPi in patientInfections.Rows)
                    {
                        if (rPi != null)
                        {
                            string infectionName = rPi["InfectionName"]?.ToString() ?? "";

                            if (!string.IsNullOrWhiteSpace(infectionName))
                            {
                                infectionList.Add(infectionName);
                            }
                        }
                    }


                    string strInfection = string.Join(", ", infectionList);


                    if (!string.IsNullOrWhiteSpace(strInfection))
                    {
                        lblInfection.Text = "Infections: (" + strInfection + ")";
                    }
                    else
                    {
                        lblInfection.Text = "Infections: ()";
                    }





                }
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("", conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            cmd.CommandText = "SELECT * FROM Patient_Allergy WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(patientAllergies);
                        }
                    }
                }


                if (patientAllergies.Rows.Count > 0)
                {
                    // In WPF, assigning the DefaultView of a DataTable to the ItemsSource 
                    // automatically populates and updates the DataGrid columns!
                    dgvAllergies.DataSource = patientAllergies.DefaultView;
                }
                else
                {
                    // Clear the grid if the patient has no registered allergies
                    dgvAllergies.DataSource = null;
                }


                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("", conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            cmd.CommandText = "SELECT * FROM Medication WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(Medication);
                        }
                    }
                }


                if (Medication.Rows.Count > 0)
                {

                    dgvMedication.DataSource = Medication.DefaultView;
                }
                else
                {

                    dgvMedication.DataSource = null;
                }


            }

            else
            {
                MessageBox.Show("Text Box Is Empty");
            }
        }

        private void VisitGridSearch()
        {
            string connectionString = UtilitySql.Sql_CnnStr;
            DataTable patients = new DataTable();
            DataTable Medication = new DataTable();
            DataTable riskdiseases = new DataTable();
            DataTable patientInfections = new DataTable();
            DataTable patientAllergies = new DataTable();
            DataTable consultHistory = new DataTable();
            DataTable endoscopyHistory = new DataTable();
            DataTable eyeCareHistory = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("", conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {

                        cmd.CommandText = @"
                        SELECT p.*, d.Doctor_Name, di.Doctor_initial_name, ds.Doctor_Special_Name
                        FROM patient p
                        LEFT JOIN doctor d ON p.DOCTOR_ID = d.Doctor_ID
                        LEFT JOIN doctor_initial di ON d.Doctor_initial_id = di.Doctor_initial_id
                        LEFT JOIN doctor_special ds ON d.Doctor_Special_ID = ds.Doctor_Special_ID
                        WHERE p.REGNO = @SearchText OR p.U_PREG_NO = @SearchText OR p.UCode = @SearchText";

                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@SearchText", txtSearchPatient.Text);
                        adapter.Fill(patients);

                        if (patients.Rows.Count > 0)
                        {
                            long.TryParse(patients.Rows[0]["PATIENTID"].ToString(), out long searchPatientID);


                            cmd.CommandText = "SELECT * FROM medication WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(Medication);


                            cmd.CommandText = @"
                            SELECT rd.*, d.Name AS DiseaseName 
                            FROM risk_factors_diseases rd
                            INNER JOIN disease_master d ON rd.DiseaseID = d.DiseaseID 
                            WHERE rd.PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(riskdiseases);


                            cmd.CommandText = @"
                            SELECT pi.*, i.Name AS InfectionName 
                            FROM Patient_Infection pi
                            INNER JOIN Infection i ON pi.InfectionID = i.InfectionID 
                            WHERE pi.PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(patientInfections);


                            cmd.CommandText = "SELECT * FROM Patient_Allergy WHERE PatientID = @PatientID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(patientAllergies);


                            cmd.CommandText = @"
                            SELECT * FROM consult_his 
                            WHERE PatientID = @PatientID 
                              AND ConsultType IN (1, 2, 3, 4, 5)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(consultHistory);
                        }
                    }

                }



                using (SqlCommand cmd = new SqlCommand("", conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        if (patients.Rows.Count > 0)
                        {

                            cmd.CommandText = @"
                                        SELECT * FROM consult_his 
                                        WHERE PatientID = @PatientID 
                                          AND ConsultType IN (1, 2, 3, 4, 5)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(consultHistory);


                            cmd.CommandText = @"
                                        SELECT * FROM consult_his 
                                        WHERE PatientID = @PatientID 
                                          AND ConsultType = 6";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", txtSearchPatient.Text);
                            adapter.Fill(endoscopyHistory);
                        }
                    }
                }

                dgvVisitConsult.DataSource = consultHistory.DefaultView;

                if (endoscopyHistory.Rows.Count > 0)
                {
                    dgvVisitConsult.DataSource = endoscopyHistory.DefaultView;
                }
                else
                {
                    dgvVisitConsult.DataSource = null;
                }
                using (SqlCommand cmd = new SqlCommand("", conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        if (patients.Rows.Count > 0)
                        {
                            long.TryParse(patients.Rows[0]["PATIENTID"].ToString(), out long searchPatientID);


                            cmd.CommandText = "SELECT * FROM consult_his WHERE PatientID = @PatientID AND ConsultType IN (1, 2, 3, 4, 5)";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", searchPatientID);
                            adapter.Fill(consultHistory);


                            cmd.CommandText = "SELECT * FROM consult_his WHERE PatientID = @PatientID AND ConsultType = 6";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", searchPatientID);
                            adapter.Fill(endoscopyHistory);


                            cmd.CommandText = "SELECT * FROM consult_his WHERE PatientID = @PatientID AND ConsultType = 7";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@PatientID", searchPatientID);
                            adapter.Fill(eyeCareHistory);

                            dgvVisitConsult.DataSource = consultHistory.DefaultView;
                        }
                    }
                }
            }
        }

        //private void dgvVisitConsult_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    string strConsultID = this.dgvVisitConsult[0, e.RowIndex].Value.ToString();
        //    int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;

        //    this.txtConsultID.Text = strConsultID;

        //    foreach (Form children in this.MdiChildren)
        //    {
        //        children.Close();
        //    }
        //    Form ChildForm = new Consultation();
        //    ChildForm.MdiParent = this;
        //    ChildForm.Dock = DockStyle.Fill;
        //    ChildForm.Show();
        //    ChildForm.WindowState = FormWindowState.Maximized;
        //}



        public void Bind_Data()
        {
            this.richTextDiagnosis.DataBindings.Add("Text", bsEntryTmp, "Diagnosis", true);
            this.richTextHOPI.DataBindings.Add("Text", bsEntryTmp, "HOPI", true);
            //this.richTextPrevHistory.DataBindings.Add("Text", bsEntryTmp, "Med_His", true);
            this.richTextNote.DataBindings.Add("Text", bsEntryTmp, "Note", true);
            this.richTextReferTo.DataBindings.Add("Text", bsEntryTmp, "ReferTo", true);
            this.richTextTreatment.DataBindings.Add("Text", bsEntryTmp, "Treatment", true);
            this.lblDDate.DataBindings.Add("Text", bsEntryTmp, "CDate", true);
            this.lblDoctorName.DataBindings.Add("Text", bsEntryTmp, "DoctorFullName", true);
            this.lblSpecialist.DataBindings.Add("Text", bsEntryTmp, "Doctor_Special_Name", true);

            this.lblVitalDate.DataBindings.Add("Text", bsEntryTmp, "VitalsDate", true);
            this.lblPulseData.DataBindings.Add("Text", bsEntryTmp, "PulseMin", true);
            this.lblTempData.DataBindings.Add("Text", bsEntryTmp, "Temperature", true);
            this.lblRespData.DataBindings.Add("Text", bsEntryTmp, "Respiratory_rate", true);
            this.lblHeightData.DataBindings.Add("Text", bsEntryTmp, "Height", true);
            this.lblWeightData.DataBindings.Add("Text", bsEntryTmp, "Weight", true);
            this.lblBMIData.DataBindings.Add("Text", bsEntryTmp, "BMI", true);
            this.lblBloodData1.DataBindings.Add("Text", bsEntryTmp, "Diastolic_blood_pressure", true);
            this.lblBloodData2.DataBindings.Add("Text", bsEntryTmp, "Systolic_blood_pressure", true);
            this.lblBMICondition.DataBindings.Add("Text", bsEntryTmp, "Condition", true);
            this.lblRBSData.DataBindings.Add("Text", bsEntryTmp, "RBS", true);
            this.lblGCSData.DataBindings.Add("Text", bsEntryTmp, "GCS", true);
        }

        //private void btnConsult_Click(object sender, EventArgs e)
        //{
        //    if ((txtSearchPatient.Text == "") || (txtSearchPatient.Text == "0"))
        //    {
        //        MessageBox.Show("Pls fill the patient number first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //        txtSearchPatient.Focus();
        //        return;
        //    }
        //    UtilitySystem.Sys_SelectedText = txtSearchPatient.Text;

        //    UtilitySystem.Sys_SelectedPatientID = Convert.ToInt64(String.IsNullOrEmpty(txtSearchPatient.Text) ? "0" : txtSearchPatient.Text);
        //    UtilitySystem.Sys_SelectedRegNo = String.IsNullOrEmpty(lblPatientRegNo.Text) ? "0" : lblPatientRegNo.Text; UtilitySystem.Sys_SelectedUPregNo = String.IsNullOrEmpty(txtUPregNo.Text) ? "0" : txtUPregNo.Text;
        //    UtilitySystem.Sys_SelectedAdmissionID = Convert.ToInt64(String.IsNullOrEmpty(txtAdmissionID.Text) ? "0" : txtAdmissionID.Text);
        //    UtilitySystem.Sys_SelectedUCode = lblUCode.Text;
        //    UtilitySystem.Sys_SelectedConsultID = 0;

        //    if (UtilitySystem.Sys_SelectedConsultID == 0)
        //    {
        //        if (UtilitySystem.Sys_ChkEntry == false) { return; }
        //    }

        //    Consultation window = new Consultation();
        //    window.ShowDialog();

        //    btnSearch_Click(null, null);

        //    UtilitySystem.Sys_SelectedConsultID = 0;
        //    UtilitySystem.Sys_SelectedValue = 0;
        //    UtilitySystem.Sys_SelectedText = "";
        //    UtilitySystem.Sys_Short = "";
        //}

        private void btnConsult_Click(object sender, EventArgs e)
        {
            if (this.txtPatientID.Text == "")
            {
                MessageBox.Show("You've to select patient first!", UtilitySystem.Msg_Title);
                return;
            }

            this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            if (this.txtConsultID.Text == "0")
            {
                int vNewID = 0;

                Object[] param = { "ConsultID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);

                vNewID = Int32.Parse(param[1].ToString());

                UtilitySystem.Sys_ConsultID = vNewID;
                this.txtConsultID.Text = UtilitySystem.Sys_ConsultID.ToString();

                UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Consult_Tmp (ConsultID, ConsultNo, TreatmentDate, AppointmentDate, VitalsDate, VitalsTime, CDate, CTime, PatientID, DeptID, BranchID, UserID, Updated) " +
                                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + UtilitySystem.Sys_UserID + ", 1)");
            }
            else
            {
                UtilitySql.AppendProcedure("Consult_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);
            }

            UtilitySystem.Sys_PatientID = Convert.ToInt32(this.txtPatientID.Text);
            UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);

            Consultation window = new Consultation();
            window.ShowDialog();

            Search_Patient(UtilitySystem.Sys_PatientID);
        }

        private void dgvVisitConsult_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //string strConsultID = this.dgvVisitConsult[0, e.RowIndex].Value.ToString();
            //int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;

            //UtilitySystem.Sys_ConsultID = iConsultID;
            //UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(txtPatientID.Text) ? 0 : Convert.ToInt32(txtPatientID.Text);

            //this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            //UtilitySql.AppendProcedure("Consult_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

            //Consultation window = new Consultation();
            //window.ShowDialog();

            if (e.RowIndex < 0 || this.dgvVisitConsult.Rows[e.RowIndex].IsNewRow) return;

            string strConsultID = this.dgvVisitConsult[0, e.RowIndex].Value?.ToString() ?? "";
            int iConsultID = !string.IsNullOrEmpty(strConsultID) ? Convert.ToInt32(strConsultID) : 0;

            UtilitySystem.Sys_ConsultID = iConsultID;
            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(txtPatientID.Text) ? 0 : Convert.ToInt32(txtPatientID.Text);
            this.txtConsultID.Text = iConsultID.ToString();

            UtilitySql.AppendProcedure("Consult_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

            Consultation window = new Consultation();
            window.ShowDialog();

            Search_Patient(UtilitySystem.Sys_PatientID);

        }

        private void btnPatientRegister_Click(object sender, EventArgs e)
        {
            if (this.txtPatientID.Text != "")
            {
                UtilitySql.AppendProcedure("Patient_EditInsert", this.txtPatientID.Text, UtilitySystem.Sys_UserID);
            }
            else
            {
                UtilitySql.AppendProcedure("Patient_EditInsert", 0, UtilitySystem.Sys_UserID);

                // New Patient

                int vNewID = 0;

                Object[] param = { "PatientID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                UtilitySystem.vTID = Int32.Parse(param[1].ToString());
                vNewID = Int32.Parse(param[1].ToString());

                UtilitySql.ExecSql("Delete From Patient_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Patient_Tmp (PatientID, RegNo, Reg_Date, Reg_Time, User_ID, Deleted) " +
                                " Values (" + vNewID + ", 'R" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");
            }

            Form frm = new Registration();
            frm.ShowDialog();
        }

        private void dgvVisitConsult_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btnAddScan_Click(object sender, EventArgs e)
        {
            string eKey = trvDoc.SelectedNode.Name;
            if (eKey.StartsWith("p-"))
            {
                this.txtDocTypeID.Text = eKey.Substring(2);
                UtilitySystem.Sys_DocID = 0;
                UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);
            }
            else
            {
                var vArray = eKey.Split('-');
                this.txtDocID.Text = vArray[1];
                this.txtDocID.Text = txtDocID.Text != "" ? txtDocID.Text : "0";
                this.txtDocTypeID.Text = UtilitySql.fExecSql("Select DocTypeID From Patient_Documents Where DocID=" + this.txtDocID.Text);
                this.txtDocTypeID.Text = txtDocTypeID.Text != "" ? txtDocTypeID.Text : "0";

                UtilitySystem.Sys_DocID = 0;
                UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);
            }

            Form frmPopup = new Image_Document();
            frmPopup.ShowDialog();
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
                    Form frmLogin = new Login();
                    frmLogin.Show();
                    this.Close();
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

        private void btnSetting_Click(object sender, EventArgs e)
        {
            //Form frmSetup = new EMR_Win.UI.Setting.Setting_Medicine();
            //frmSetup.ShowDialog();
            settingMenuStrip.Show(btnSetting, new Point(0, btnSetting.Height));
        }

        private void btnVisitSearch_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frm = new Consult_Browser();
            frm.ShowDialog();
            if (!UtilitySystem.ChkSkip)
            {
                this.txtSearchPatient.Text = UtilitySql.fExecSql("Select Max(RegNo) From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);
                UtilitySystem.ChkSkip = true;
                btnPatientSearch_Click(null, null);
            }
        }

        private void picLogo_DoubleClick(object sender, EventArgs e)
        {
            clearFunction();
        }

        private void dgvVisitConsult_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //string strConsultID = this.dgvVisitConsult[0, e.RowIndex].Value.ToString();
            //int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;

            //UtilitySystem.Sys_ConsultID = iConsultID;
            //UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(txtPatientID.Text) ? 0 : Convert.ToInt32(txtPatientID.Text);

            //this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            //UtilitySql.AppendProcedure("Consult_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

            //Reload_Data();

            if (e.RowIndex < 0 || this.dgvVisitConsult.Rows[e.RowIndex].IsNewRow) return;

            string strConsultID = this.dgvVisitConsult[0, e.RowIndex].Value?.ToString() ?? "";
            int iConsultID = !string.IsNullOrEmpty(strConsultID) ? Convert.ToInt32(strConsultID) : 0;

            UtilitySystem.Sys_ConsultID = iConsultID;
            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(txtPatientID.Text) ? 0 : Convert.ToInt32(txtPatientID.Text);
            this.txtConsultID.Text = iConsultID.ToString();

            UtilitySql.AppendProcedure("Consult_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void txtSearchPatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnPatientSearch_Click(sender, e);
            }
        }

        private void btnAddDoc_Click(object sender, EventArgs e)
        {
            int vNewID = 0;

            string eKey = trvDoc.SelectedNode.Name;
            if (eKey.StartsWith("p-"))
            {
                //Object[] param = { "DocID", vNewID };
                //UtilitySql.ReturnProcedure("GetLastID", param);
                //vNewID = Int32.Parse(param[1].ToString());

                //UtilitySystem.Sys_DocID = vNewID;
                //txtDocID.Text = vNewID.ToString();

                this.txtDocTypeID.Text = eKey.Substring(2);
                UtilitySystem.Sys_DocID = 0;
                UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);

                Load_Entry_Form(UtilitySystem.Sys_DocTypeID);
            }
            else
            {
                var vArray = eKey.Split('-');
                this.txtDocID.Text = vArray[1];
                this.txtDocID.Text = txtDocID.Text != "" ? txtDocID.Text : "0";
                this.txtDocTypeID.Text = UtilitySql.fExecSql("Select DocTypeID From Patient_Documents Where DocID=" + this.txtDocID.Text);
                this.txtDocTypeID.Text = txtDocTypeID.Text != "" ? txtDocTypeID.Text : "0";

                //Object[] param = { "DocID", vNewID };
                //UtilitySql.ReturnProcedure("GetLastID", param);
                //vNewID = Int32.Parse(param[1].ToString());

                //UtilitySystem.Sys_DocID = vNewID;
                //txtDocID.Text = vNewID.ToString();

                UtilitySystem.Sys_DocID = 0;
                UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);

                Load_Entry_Form(UtilitySystem.Sys_DocTypeID);
            }
        }

        private void Load_Entry_Form(int iDocTypeID)
        {

            this.txtDocTypeID.Text = iDocTypeID.ToString();

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }

            string strPatientID = txtPatientID.Text;
            strPatientID = strPatientID != "" ? strPatientID : "0";
            int iPatientID = Convert.ToInt32(strPatientID);

            UtilitySystem.Sys_DocID = UtilitySystem.Sys_DocID > 0 ? UtilitySystem.Sys_DocID : 0;
            string strConsultID = UtilitySql.fExecSql("Select ConsultID From Patient_Documents Where DocID=" + UtilitySystem.Sys_DocID);
            strConsultID = strConsultID != "" ? strConsultID : "0";
            UtilitySystem.Sys_ConsultID = Convert.ToInt32(strConsultID);

            switch (iDocTypeID)
            {
                case 2:
                    Form frm2 = new EMR_Win.UI.PD.Emergency_Service_Record(UtilitySystem.Sys_DocID);
                    frm2.ShowDialog();
                    frm2.WindowState = FormWindowState.Maximized;

                    break;

                case 3:
                    Form frm3 = new EMR_Win.UI.PD.Admission_Note(UtilitySystem.Sys_DocID);
                    frm3.ShowDialog();
                    frm3.WindowState = FormWindowState.Maximized;

                    break;

                case 5:
                    Form frm5 = new EMR_Win.UI.PD.Treatment_Chart(UtilitySystem.Sys_DocID);
                    frm5.ShowDialog();
                    frm5.WindowState = FormWindowState.Maximized;

                    break;

                case 6:
                    Form frm6 = new EMR_Win.UI.PD.Progress_Note(UtilitySystem.Sys_DocID);
                    frm6.ShowDialog();
                    frm6.WindowState = FormWindowState.Maximized;

                    break;

                case 9:
                    Form frm9 = new EMR_Win.UI.PD.Operation_Note(UtilitySystem.Sys_DocID);
                    frm9.ShowDialog();
                    frm9.WindowState = FormWindowState.Maximized;

                    break;

                case 17:
                    Form frm17 = new EMR_Win.UI.PD.Anaesthetic_Record_Sheet(UtilitySystem.Sys_DocID);
                    frm17.ShowDialog();
                    frm17.WindowState = FormWindowState.Maximized;

                    break;

                case 18:
                    Form frm18 = new EMR_Win.UI.PD.Pre_Operation_Check_List(UtilitySystem.Sys_DocID);
                    frm18.ShowDialog();
                    frm18.WindowState = FormWindowState.Maximized;

                    break;

                case 50:
                    Form frm50 = new EMR_Win.UI.PD.Diabetes_Control_Chart(UtilitySystem.Sys_PatientID);
                    frm50.ShowDialog();
                    frm50.WindowState = FormWindowState.Maximized;

                    break;

                case 56:
                case 101:
                    Form frm56 = new EMR_Win.UI.PD.Colonoscopy_Form(UtilitySystem.Sys_DocID);
                    frm56.ShowDialog();
                    frm56.WindowState = FormWindowState.Maximized;

                    break;

                case 60:
                    Form frm60 = new EMR_Win.UI.PD.Bronchoscopy_Form(UtilitySystem.Sys_DocID);
                    frm60.ShowDialog();
                    frm60.WindowState = FormWindowState.Maximized;

                    break;

                case 73:
                    Form frm73 = new EMR_Win.UI.PD.RBS_Chart(UtilitySystem.Sys_PatientID);
                    frm73.ShowDialog();
                    frm73.WindowState = FormWindowState.Maximized;

                    break;

                case 74:
                    Form frm74 = new EMR_Win.UI.PD.Radiographic_Exam(UtilitySystem.Sys_DocID);
                    frm74.ShowDialog();
                    frm74.WindowState = FormWindowState.Maximized;

                    break;

                case 100:
                    Form frm100 = new EMR_Win.UI.PD.Gastroscopy_Form(UtilitySystem.Sys_DocID);
                    frm100.ShowDialog();
                    frm100.WindowState = FormWindowState.Maximized;

                    break;

                case 59:
                    Form frm59 = new EMR_Win.UI.PD.Colposcopy_Form(UtilitySystem.Sys_DocID);
                    frm59.ShowDialog();
                    frm59.WindowState = FormWindowState.Maximized;


                    break;

                case 102:
                    Form frm102 = new EMR_Win.UI.PD.ERCP_Form(UtilitySystem.Sys_DocID);
                    frm102.ShowDialog();
                    frm102.WindowState = FormWindowState.Maximized;

                    break;

                case 103:
                    Form frm103 = new EMR_Win.UI.PD.DBE_Form(UtilitySystem.Sys_DocID);
                    frm103.ShowDialog();
                    frm103.WindowState = FormWindowState.Maximized;

                    break;

                case 104:
                    Form frm104 = new EMR_Win.UI.PD.EUS_Form(UtilitySystem.Sys_DocID);
                    frm104.ShowDialog();
                    frm104.WindowState = FormWindowState.Maximized;

                    break;

                case 105:
                    Form frm105 = new EMR_Win.UI.PD.Patient_Summary_Form(UtilitySystem.Sys_DocID);
                    frm105.ShowDialog();
                    frm105.WindowState = FormWindowState.Maximized;

                    break;

                case 106:
                    Form frm106 = new EMR_Win.UI.PD.Medical_Discharge_Record(UtilitySystem.Sys_DocID);
                    frm106.ShowDialog();
                    frm106.WindowState = FormWindowState.Maximized;

                    break;

                case 109:
                    Form frm109 = new EMR_Win.UI.PD.Patient_Record_Form(UtilitySystem.Sys_DocID);
                    frm109.ShowDialog();
                    frm109.WindowState = FormWindowState.Maximized;

                    break;

                default:
                    break;
            }
        }

        private void btnTrashBin_Click(object sender, EventArgs e)
        {

        }

        private void lblRegister_MouseDown(object sender, MouseEventArgs e)
        {
            lblRegister.Font = new Font(lblRegister.Font, FontStyle.Bold);
        }

        private void lblRegister_MouseUp(object sender, MouseEventArgs e)
        {
            lblRegister.Font = new Font(lblRegister.Font, FontStyle.Regular);
        }

        private void lblConsult_MouseDown(object sender, MouseEventArgs e)
        {
            lblConsult.Font = new Font(lblConsult.Font, FontStyle.Bold);
        }

        private void lblConsult_MouseUp(object sender, MouseEventArgs e)
        {
            lblConsult.Font = new Font(lblConsult.Font, FontStyle.Regular);
        }

        private void lblReport_MouseDown(object sender, MouseEventArgs e)
        {
            lblReport.Font = new Font(lblReport.Font, FontStyle.Bold);
        }

        private void lblReport_MouseUp(object sender, MouseEventArgs e)
        {
            lblReport.Font = new Font(lblReport.Font, FontStyle.Regular);
        }

        private void lblSetting_MouseDown(object sender, MouseEventArgs e)
        {
            lblSetting.Font = new Font(lblSetting.Font, FontStyle.Bold);
        }

        private void lblSetting_MouseUp(object sender, MouseEventArgs e)
        {
            lblSetting.Font = new Font(lblSetting.Font, FontStyle.Regular);
        }

        private void lblExit_MouseDown(object sender, MouseEventArgs e)
        {
            lblExit.Font = new Font(lblExit.Font, FontStyle.Bold);
        }

        private void lblExit_MouseUp(object sender, MouseEventArgs e)
        {
            lblExit.Font = new Font(lblExit.Font, FontStyle.Regular);
        }

        private void lblRegister_MouseHover(object sender, EventArgs e)
        {
            lblRegister.Font = new Font(lblRegister.Font, FontStyle.Underline);
        }

        private void lblRegister_MouseLeave(object sender, EventArgs e)
        {
            lblRegister.Font = new Font(lblRegister.Font, FontStyle.Regular);
        }

        private void lblConsult_MouseHover(object sender, EventArgs e)
        {
            lblConsult.Font = new Font(lblConsult.Font, FontStyle.Underline);
        }

        private void lblConsult_MouseLeave(object sender, EventArgs e)
        {
            lblConsult.Font = new Font(lblConsult.Font, FontStyle.Regular);
        }

        private void lblReport_MouseHover(object sender, EventArgs e)
        {
            lblReport.Font = new Font(lblReport.Font, FontStyle.Underline);
        }

        private void lblReport_MouseLeave(object sender, EventArgs e)
        {
            lblReport.Font = new Font(lblReport.Font, FontStyle.Regular);
        }

        private void lblSetting_MouseHover(object sender, EventArgs e)
        {
            lblSetting.Font = new Font(lblSetting.Font, FontStyle.Underline);
        }

        private void lblSetting_MouseLeave(object sender, EventArgs e)
        {
            lblSetting.Font = new Font(lblSetting.Font, FontStyle.Regular);
        }

        private void lblExit_MouseHover(object sender, EventArgs e)
        {
            lblExit.Font = new Font(lblExit.Font, FontStyle.Underline);
        }

        private void lblExit_MouseLeave(object sender, EventArgs e)
        {
            lblExit.Font = new Font(lblExit.Font, FontStyle.Regular);
        }

        private void lblHOPI_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            richTextHOPI.Visible = true;
            richTextPrevHistory.Visible = false;
            richTextRelatives.Visible = false;
            lblHOPI.BackColor = Color.MediumTurquoise;
            lblHOPI.ForeColor = Color.Honeydew;
            lblPrevHis.BackColor = Color.Transparent;
            lblPrevHis.ForeColor = Color.Green;
            lblRelatives.BackColor = Color.Transparent;
            lblRelatives.ForeColor = Color.Green;
        }

        private void lblPrevHis_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            richTextHOPI.Visible = false;
            richTextPrevHistory.Visible = true;
            richTextRelatives.Visible = false;
            lblHOPI.BackColor = Color.Transparent;
            lblHOPI.ForeColor = Color.Green;
            lblPrevHis.BackColor = Color.MediumTurquoise;
            lblPrevHis.ForeColor = Color.Honeydew;
            lblRelatives.BackColor = Color.Transparent;
            lblRelatives.ForeColor = Color.Green;
        }

        private void lblRelatives_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            richTextHOPI.Visible = false;
            richTextPrevHistory.Visible = false;
            richTextRelatives.Visible = true;
            lblHOPI.BackColor = Color.Transparent;
            lblHOPI.ForeColor = Color.Green;
            lblPrevHis.BackColor = Color.Transparent;
            lblPrevHis.ForeColor = Color.Green;
            lblRelatives.BackColor = Color.MediumTurquoise;
            lblRelatives.ForeColor = Color.Honeydew;
        }

        private void lblNote_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            richTextNote.Visible = true;
            richTextLifeStyle.Visible = false;
            richTextReferTo.Visible = false;
            lblNote.BackColor = Color.MediumTurquoise;
            lblNote.ForeColor = Color.Honeydew;
            lblLifeStyle.BackColor = Color.Transparent;
            lblLifeStyle.ForeColor = Color.Green;
            lblReferTo.BackColor = Color.Transparent;
            lblReferTo.ForeColor = Color.Green;
        }

        private void lblLifeStyle_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            richTextNote.Visible = false;
            richTextLifeStyle.Visible = true;
            richTextReferTo.Visible = false;
            lblNote.BackColor = Color.Transparent;
            lblNote.ForeColor = Color.Green;
            lblLifeStyle.BackColor = Color.MediumTurquoise;
            lblLifeStyle.ForeColor = Color.Honeydew;
            lblReferTo.BackColor = Color.Transparent;
            lblReferTo.ForeColor = Color.Green;
        }

        private void lblReferTo_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            richTextNote.Visible = false;
            richTextLifeStyle.Visible = false;
            richTextReferTo.Visible = true;
            lblNote.BackColor = Color.Transparent;
            lblNote.ForeColor = Color.Green;
            lblLifeStyle.BackColor = Color.Transparent;
            lblLifeStyle.ForeColor = Color.Green;
            lblReferTo.BackColor = Color.MediumTurquoise;
            lblReferTo.ForeColor = Color.Honeydew;
        }

        private void lblHOPI_MouseDown(object sender, MouseEventArgs e)
        {
            lblHOPI.Font = new Font(lblHOPI.Font, FontStyle.Bold);
        }

        private void lblHOPI_MouseHover(object sender, EventArgs e)
        {
            lblHOPI.Font = new Font(lblHOPI.Font, FontStyle.Underline);
        }

        private void lblHOPI_MouseLeave(object sender, EventArgs e)
        {
            lblHOPI.Font = new Font(lblHOPI.Font, FontStyle.Regular);
        }

        private void lblHOPI_MouseUp(object sender, MouseEventArgs e)
        {
            lblHOPI.Font = new Font(lblHOPI.Font, FontStyle.Regular);
        }

        private void lblPrevHis_MouseDown(object sender, MouseEventArgs e)
        {
            lblPrevHis.Font = new Font(lblPrevHis.Font, FontStyle.Bold);
        }

        private void lblPrevHis_MouseHover(object sender, EventArgs e)
        {
            lblPrevHis.Font = new Font(lblPrevHis.Font, FontStyle.Underline);
        }

        private void lblPrevHis_MouseLeave(object sender, EventArgs e)
        {
            lblPrevHis.Font = new Font(lblPrevHis.Font, FontStyle.Regular);
        }

        private void lblPrevHis_MouseUp(object sender, MouseEventArgs e)
        {
            lblPrevHis.Font = new Font(lblPrevHis.Font, FontStyle.Regular);
        }

        private void lblNote_MouseDown(object sender, MouseEventArgs e)
        {
            lblNote.Font = new Font(lblNote.Font, FontStyle.Bold);
        }

        private void lblNote_MouseHover(object sender, EventArgs e)
        {
            lblNote.Font = new Font(lblNote.Font, FontStyle.Underline);
        }

        private void lblNote_MouseLeave(object sender, EventArgs e)
        {
            lblNote.Font = new Font(lblNote.Font, FontStyle.Regular);
        }

        private void lblNote_MouseUp(object sender, MouseEventArgs e)
        {
            lblNote.Font = new Font(lblNote.Font, FontStyle.Regular);
        }

        private void lblReferTo_MouseDown(object sender, MouseEventArgs e)
        {
            lblReferTo.Font = new Font(lblReferTo.Font, FontStyle.Bold);
        }

        private void lblReferTo_MouseHover(object sender, EventArgs e)
        {
            lblReferTo.Font = new Font(lblReferTo.Font, FontStyle.Underline);
        }

        private void lblReferTo_MouseLeave(object sender, EventArgs e)
        {
            lblReferTo.Font = new Font(lblReferTo.Font, FontStyle.Regular);
        }

        private void lblReferTo_MouseUp(object sender, MouseEventArgs e)
        {
            lblReferTo.Font = new Font(lblReferTo.Font, FontStyle.Regular);
        }

        private void lblChgMetric_Click(object sender, EventArgs e)
        {
            string safeHeight = "", strFeet = "", strInches = "", safeWeight = "";

            if (lblChgMetric.Text == ">> Feet / Lb")
            {
                lblHeight.Text = "Height ( Feet ) :";

                safeHeight = lblHeightData.Text != "" && !(lblHeightData.Text.Contains("x")) ? lblHeightData.Text.Replace("'", "''") : "0";
                lblHeightData.Text = UtilitySql.fExecSql(
                    "SELECT dbo.fn_CmToFeetInches(" + safeHeight + ", 1)");

                lblWeight.Text = "Weight ( Lb ) :";
                safeWeight = lblWeightData.Text != "" && !(lblWeightData.Text.Contains("x")) ? lblWeightData.Text : "0";
                lblWeightData.Text = UtilitySql.fExecSql(
                    "SELECT CAST(dbo.fn_KgToPounds(" + safeWeight + ", 2) As Decimal(5,2))");

                lblChgMetric.Text = ">> Cm / Kg";
            }
            else
            {
                lblHeight.Text = "Height ( Cm ) :";

                safeHeight = lblHeightData.Text != "" && !(lblHeightData.Text.Contains("x")) ? lblHeightData.Text.Replace("'", "''") : "0";
                strFeet = UtilitySql.fExecSql(
                    "SELECT p.Feet FROM (VALUES('" + safeHeight + "')) AS v(DescriptionText) " +
                    "CROSS APPLY dbo.fn_ParseFeetInchesDescription(v.DescriptionText) AS p");

                strInches = UtilitySql.fExecSql(
                    "SELECT p.Inches FROM (VALUES('" + safeHeight + "')) AS v(DescriptionText) " +
                    "CROSS APPLY dbo.fn_ParseFeetInchesDescription(v.DescriptionText) AS p");

                lblHeightData.Text = UtilitySql.fExecSql(
                    "SELECT CAST(dbo.fn_FeetInchesToCm(" + strFeet + ", " + strInches + ", 2) As Decimal(5,2))");

                lblWeight.Text = "Weight ( Kg ) :";
                safeWeight = lblWeightData.Text != "" && !(lblWeightData.Text.Contains("x")) ? lblWeightData.Text : "0";
                lblWeightData.Text = UtilitySql.fExecSql(
                    "SELECT CAST(dbo.fn_PoundsToKg(" + safeWeight + ", 2) As Decimal(5,2))");

                lblChgMetric.Text = ">> Feet / Lb";
            }
        }

        private void lblChgMetric_MouseDown(object sender, MouseEventArgs e)
        {
            lblChgMetric.Font = new Font(lblChgMetric.Font, FontStyle.Bold);
        }

        private void lblChgMetric_MouseHover(object sender, EventArgs e)
        {
            lblChgMetric.Font = new Font(lblChgMetric.Font, FontStyle.Underline);
        }

        private void lblChgMetric_MouseLeave(object sender, EventArgs e)
        {
            lblChgMetric.Font = new Font(lblChgMetric.Font, FontStyle.Regular);
        }

        private void lblChgMetric_MouseUp(object sender, MouseEventArgs e)
        {
            lblChgMetric.Font = new Font(lblChgMetric.Font, FontStyle.Regular);
        }

        private void lblRelatives_MouseDown(object sender, MouseEventArgs e)
        {
            lblRelatives.Font = new Font(lblRelatives.Font, FontStyle.Bold);
        }

        private void lblRelatives_MouseHover(object sender, EventArgs e)
        {
            lblRelatives.Font = new Font(lblRelatives.Font, FontStyle.Underline);
        }

        private void lblRelatives_MouseUp(object sender, MouseEventArgs e)
        {
            lblRelatives.Font = new Font(lblRelatives.Font, FontStyle.Regular);
        }

        private void lblRelatives_MouseLeave(object sender, EventArgs e)
        {
            lblRelatives.Font = new Font(lblRelatives.Font, FontStyle.Regular);
        }

        private void lblLifeStyle_MouseDown(object sender, MouseEventArgs e)
        {
            lblLifeStyle.Font = new Font(lblLifeStyle.Font, FontStyle.Bold);
        }

        private void lblLifeStyle_MouseHover(object sender, EventArgs e)
        {
            lblLifeStyle.Font = new Font(lblLifeStyle.Font, FontStyle.Underline);
        }

        private void lblLifeStyle_MouseLeave(object sender, EventArgs e)
        {
            lblLifeStyle.Font = new Font(lblLifeStyle.Font, FontStyle.Regular);
        }

        private void lblLifeStyle_MouseUp(object sender, MouseEventArgs e)
        {
            lblLifeStyle.Font = new Font(lblLifeStyle.Font, FontStyle.Regular);
        }

        private void lblLabResult_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            dgvLabResult.Visible = true;
            dgvVaccination.Visible = false;
            dgvAllergies.Visible = false;
            lblLabResult.BackColor = Color.MediumTurquoise;
            lblLabResult.ForeColor = Color.Honeydew;
            lblVaccination.BackColor = Color.Transparent;
            lblVaccination.ForeColor = Color.Green;
            lblAllergies.BackColor = Color.Transparent;
            lblAllergies.ForeColor = Color.Green;
        }

        private void lblVaccination_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            dgvLabResult.Visible = false;
            dgvVaccination.Visible = true;
            dgvAllergies.Visible = false;
            lblLabResult.BackColor = Color.Transparent;
            lblLabResult.ForeColor = Color.Green;
            lblVaccination.BackColor = Color.MediumTurquoise;
            lblVaccination.ForeColor = Color.Honeydew;
            lblAllergies.BackColor = Color.Transparent;
            lblAllergies.ForeColor = Color.Green;
        }

        private void lblAllergies_Click(object sender, EventArgs e)
        {
            btnPatientSearch.Focus();
            dgvLabResult.Visible = false;
            dgvVaccination.Visible = false;
            dgvAllergies.Visible = true;
            lblLabResult.BackColor = Color.Transparent;
            lblLabResult.ForeColor = Color.Green;
            lblVaccination.BackColor = Color.Transparent;
            lblVaccination.ForeColor = Color.Green;
            lblAllergies.BackColor = Color.MediumTurquoise;
            lblAllergies.ForeColor = Color.Honeydew;
        }

        private void lblVaccination_MouseDown(object sender, MouseEventArgs e)
        {
            lblVaccination.Font = new Font(lblVaccination.Font, FontStyle.Bold);
        }

        private void lblVaccination_MouseHover(object sender, EventArgs e)
        {
            lblVaccination.Font = new Font(lblVaccination.Font, FontStyle.Underline);
        }

        private void lblVaccination_MouseLeave(object sender, EventArgs e)
        {
            lblVaccination.Font = new Font(lblVaccination.Font, FontStyle.Regular);
        }

        private void lblVaccination_MouseUp(object sender, MouseEventArgs e)
        {
            lblVaccination.Font = new Font(lblVaccination.Font, FontStyle.Regular);
        }

        private void lblAllergies_MouseDown(object sender, MouseEventArgs e)
        {
            lblAllergies.Font = new Font(lblAllergies.Font, FontStyle.Bold);
        }

        private void lblAllergies_MouseHover(object sender, EventArgs e)
        {
            lblAllergies.Font = new Font(lblAllergies.Font, FontStyle.Underline);
        }

        private void lblAllergies_MouseLeave(object sender, EventArgs e)
        {
            lblAllergies.Font = new Font(lblAllergies.Font, FontStyle.Regular);
        }

        private void lblAllergies_MouseUp(object sender, MouseEventArgs e)
        {
            lblAllergies.Font = new Font(lblAllergies.Font, FontStyle.Regular);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void trvDoc_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                //trvDoc_AfterSelect(sender, e);
                contextMenuStripDocument.Show(trvDoc, new Point(e.X, e.Y));
            }
        }

        private void contextMenuStripDocument_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            // Get the exact text of the clicked option
            string selectedText = e.ClickedItem.Text;

            // Use a switch statement to run different code for each option
            switch (selectedText)
            {
                case "New &Scan":
                    btnAddScan_Click(sender, e);
                    break;

                case "New &Document":
                    btnAddDoc_Click(sender, e);
                    break;

                case "&Print":
                    btnPrint_Click(sender, e);
                    break;

                case "&Delete":
                    btnTrashBin_Click(sender, e);
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void trvDoc_DoubleClick(object sender, EventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            if (trvDoc.SelectedNode == null) { return; }

            try
            {
                this.txtDocID.Text = "0";

                string eKey = trvDoc.SelectedNode.Name;
                if (!eKey.StartsWith("p-"))
                {
                    this.txtDocID.Text = eKey.Substring(2);
                    this.txtDocID.Text = txtDocID.Text != "" ? txtDocID.Text : "0";
                    this.txtDocTypeID.Text = UtilitySql.fExecSql("Select DocTypeID From Patient_Documents Where DocID=" + this.txtDocID.Text);
                    this.txtDocTypeID.Text = txtDocTypeID.Text != "" ? txtDocTypeID.Text : "0";
                    UtilitySystem.Sys_DocID = Convert.ToInt32(this.txtDocID.Text);
                    UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);

                    UtilitySql.AppendProcedure("Paitent_Documents_EditInsert", this.txtDocID.Text, UtilitySystem.Sys_UserID);
                    Load_Entry_Form(UtilitySystem.Sys_DocTypeID);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }
    }
}   