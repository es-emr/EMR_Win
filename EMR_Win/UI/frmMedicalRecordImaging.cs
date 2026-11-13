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
    public partial class frmMedicalRecordImaging : Form
    {
        BindingSource bsVisit;
        DataTable dtVisit;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        public frmMedicalRecordImaging()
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
                panelBody.Color1 = Color.Azure;   // #4BB2F9
                panelBody.Color2 = Color.CadetBlue;  // #82DCD4
                panelBody.Angle = 90f;

                //gPanelLeft.Color1 = Color.Azure;
                //gPanelLeft.Color2 = Color.CadetBlue;
                //gPanelLeft.Angle = 90f;

                //gPanelRightImg.Color1 = Color.Azure;
                //gPanelRightImg.Color2 = Color.CadetBlue;
                //gPanelRightImg.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void frmMedicalRecordImaging_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            this.WindowState = FormWindowState.Maximized;
            Default_Load();
        }

        private void Default_Load()
        {
            this.picLogo.BackgroundImage = Image.FromFile(UtilitySystem.LogoPath);

            Load_Setting();

            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;

            this.dgvVisitConsult.AutoGenerateColumns = false;

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            imageSliderPhoto.CaptionOpacity = 200;
            imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Button\\New.jpg", 0, "Default", Color.Maroon);
            //txtInterval.Text = "10000";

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

                default:
                    //MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void Fill_Tree()
        {
            this.trvDoc.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By CategoryDesp", fillOptions.normal);

            dtTreeChild = new DataTable();

            TreeNode nodeSummray = trvDoc.Nodes.Add("p-0", "Summary Form");

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = trvDoc.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From [PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text + 
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

            ColorNodes(nodeParent, Color.MediumVioletRed, Color.DodgerBlue);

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
            foreach (TreeNode childNode in root.Nodes)
            {
                if (childNode.Nodes.Count > 0)
                {
                    root.ForeColor = secondColor;
                }
                else
                {

                }
            }
        }

        protected void ColorNodes2(TreeNode root, Color firstColor, Color secondColor)
        {
            root.ForeColor = root.Index % 2 == 0 ? firstColor : secondColor;

            foreach (TreeNode childNode in root.Nodes)
            {
                Color nextColor = childNode.ForeColor = childNode.Index % 2 == 0 ? firstColor : secondColor;

                if (childNode.Nodes.Count > 0)
                {
                    // alternate colors for the next node
                    if (nextColor == firstColor)
                        ColorNodes2(childNode, secondColor, firstColor);
                    else
                        ColorNodes2(childNode, firstColor, secondColor);
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Form frmMain = new EMR_Win.UI.frmReport();
            frmMain.ShowDialog();
        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            if ((this.txtSearchPatient.Text != "0") && (this.txtSearchPatient.Text != ""))
            {
                txtPatientID.Text = UtilitySql.fExecSql("Select PatientID From Patient Where RegNo='" + txtSearchPatient.Text + "'");
                txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
                UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);
                UtilitySystem.Sys_SelectedRegNo = txtSearchPatient.Text;                
                Search_Patient(UtilitySystem.Sys_PatientID);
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
                string strGA = strGender + " / " + strAge + " Yrs";
                this.lblGender.Text = strGA;
                this.lblAge.Text = strAge;
                this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);
                
                dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsVisit.DataSource = dtVisit;
                dgvVisitConsult.DataSource = bsVisit;
                dgvVisitConsult.Invalidate();
                dgvVisitConsult.Refresh();

                Search_Summary();

                Fill_Tree();
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

        }

        private void Search_Summary()
        {
            DateTime dtTmp;

            this.txtERegNo.Text = this.txtSearchPatient.Text;

            this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where RegNo='" + this.txtERegNo.Text + "'");
            //if ((this.txtPatientID.Text != "") && (this.txtPatientID.Text != "0"))
            if (this.txtPatientID.Text != "")
            {
                this.txtEName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);

                string strGender = UtilitySql.fExecSql("Select SEX From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strGender == "1")
                {
                    this.rdoEMale.Checked = true;
                }

                this.txtEAgeY.Text = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + this.txtPatientID.Text);
                this.txtEAgeM.Text = UtilitySql.fExecSql("Select Age_Month From Patient Where PatientID=" + this.txtPatientID.Text);

                string strDOB = UtilitySql.fExecSql("Select Date_Of_Birth From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strDOB != "")
                {
                    //this.txtEDOB.Text = Convert.ToDateTime(strDOB).ToString("dd/MM/yyyy");
                    this.txtEDOB.Text = strDOB;
                }

                //if (strDOB != "")
                //{
                //    strDOB = Convert.ToDateTime(strDOB).ToString("dd/MM/yyyy");
                //    dtTmp = Convert.ToDateTime(strDOB);

                //    CultureInfo customCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();

                //    customCulture.Calendar.TwoDigitYearMax = 2026;

                //    if (DateTime.TryParseExact(strDOB.ToString(), "dd/MM/yy", customCulture, DateTimeStyles.None, out dtTmp))
                //    {
                //        this.dtpEDOB.Value = dtTmp;
                //    }
                //    else
                //    {
                //        dtTmp = Convert.ToDateTime("1-Jan-" + DateTime.Today.Year.ToString());
                //        this.dtpEDOB.Value = dtTmp;
                //        if (this.dtpEDOB.Value.Day != 1)
                //        {
                //            this.dtpEDOB.Value = this.dtpEDOB.Value.AddDays(-(DateTime.Today.Day-1));
                //        }
                //        if (this.dtpEDOB.Value.Month != 1)
                //        {
                //            this.dtpEDOB.Value = this.dtpEDOB.Value.AddMonths(-this.dtpEDOB.Value.Month).AddMonths(1);
                //        }

                //        dtTmp = Convert.ToDateTime(strDOB);
                //        int iYear = dtTmp.Year;
                //        int iDiffYear = DateTime.Today.Year - 2000;
                //        string strYear = iYear.ToString();
                //        int iMonth = dtTmp.Month;
                //        string strMonth = dtTmp.Month.ToString();
                //        strMonth = strMonth.Length > 2 ? strMonth : "0" + strMonth;
                //        int iDay = dtTmp.Day;
                //        string strDay = dtTmp.Day.ToString();

                //        //this.dtpEDOB.Value = this.dtpEDOB.Value.AddDays(iDay).AddDays(-1);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddMonths(iMonth).AddMonths(-1);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddYears(-iDiffYear);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddYears(-100);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddYears(iYear);

                //    }
                //}

                string strRegDate = UtilitySql.fExecSql("Select REG_DATE From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strRegDate != "")
                {
                    dtTmp = Convert.ToDateTime(strRegDate);
                    this.dtpERegDate.Value = dtTmp;
                }

                this.cboEDoctor.SelectedValue = UtilitySql.fExecSql("Select Doctor_ID From Patient Where PatientID=" + this.txtPatientID.Text);
                this.cboEProcedure.SelectedValue = UtilitySql.fExecSql("Select Procedure_ID From Patient Where PatientID=" + this.txtPatientID.Text);

                string strDisDate = UtilitySql.fExecSql("Select DIS_DATE From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strDisDate != "")
                {
                    dtTmp = Convert.ToDateTime(strDisDate);
                    this.dtpEDisDate.Value = dtTmp;
                }

                string strExpDate = UtilitySql.fExecSql("Select EXP_DATE From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strExpDate != "")
                {
                    dtTmp = Convert.ToDateTime(strExpDate);
                    this.dtpEExpDate.Value = dtTmp;
                }

                this.txtEName.Enabled = true;
                this.gBoxEGender.Enabled = true;
                this.rdoEMale.Enabled = true;
                this.rdoEFemale.Enabled = true;
                this.txtEAgeY.Enabled = true;
                this.txtEAgeM.Enabled = true;
                //this.dtpEDOB.Enabled = true;
                this.txtEDOB.Enabled = true;
            }
            else
            {
                this.txtEName.Enabled = false;
                this.gBoxEGender.Enabled = false;
                this.rdoEMale.Enabled = false;
                this.rdoEFemale.Enabled = false;
                this.txtEAgeY.Enabled = false;
                this.txtEAgeM.Enabled = false;
                //this.dtpEDOB.Enabled = false;
                this.txtEDOB.Enabled = false;

                MessageBox.Show("Not Found Patient Record!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }
        private void dgvVisitConsult_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVisitConsult.SelectedRows == null) return;
            if (dgvVisitConsult.SelectedRows.ToString() == "{NewItemPlaceholder}") return;
            //var _Select = (DataClass.Consult_His)dataGridVisits.SelectedItem;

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

                if ((UtilitySystem.Sys_SelectedRegNo ?? "-9") != "-9")
                    lblPatientRegNo.Text = UtilitySystem.Sys_SelectedRegNo;
                txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;
                chkFind = true;
            }

            //if ((UtilitySystem.Sys_SelectedRegNo ?? "-9") != "-9")
            //{
            //    txtUPregNo.Text = UtilitySystem.Sys_SelectedUPregNo;
            //    txtPatient.Text = UtilitySystem.Sys_SelectedUPregNo;
            //    chkFind = true;
            //}

            if ((UtilitySystem.Sys_SelectedRegNo ?? "-0") != "-0")
            {
                txtSearchPatient.Text = UtilitySystem.Sys_SelectedPatientID.ToString();
                chkFind = true;
            }

            if ((UtilitySystem.Sys_SelectedRegNo ?? "-0") != "-0")
            {
                //txtAdmissionID.Text = UtilitySystem.Sys_SelectedAdmissionID.ToString();
                //chkFind = true;
            }

            if ((UtilitySystem.Sys_SelectedRegNo ?? "-0") != "-0")
            {
                //txtUCode.Text = UtilitySystem.Sys_SelectedUCode.ToString();
                //chkFind = true;
            }

            //if (chkFind == true)
            //{
            //    btnSearch_Click(sender, e);
            //}

            UtilitySystem.Sys_SelectedID = 0;

            if (UtilitySystem.ChkSkip == false)
            {
                if ((txtSearchPatient.Text == "") || (txtSearchPatient.Text == "0"))
                {
                    MessageBox.Show("Pls fill Patient ID!");
                    txtSearchPatient.Text = "";
                    //clearFunction();
                    return;
                }
            }
            else
            {
                UtilitySystem.ChkSkip = false;
                if ((txtSearchPatient.Text == "") || (txtSearchPatient.Text == "0"))
                {
                    txtSearchPatient.Text = "";
                    //txtSearchPatient();
                    return;
                }
            }

            UtilitySystem.Sys_SelectedText = txtSearchPatient.Text;

            //MongoDatabase md = cn.database();
            // MongoCollection<DataClass.Patient> coll_Patient = md.GetCollection<DataClass.Patient>("patient");

            // var patients = from p in coll_Patient.AsQueryable<DataClass.Patient>()
            //                where p.REGNO == txtPatient.Text
            //                select p;

            long vID;
            Int64.TryParse(txtSearchPatient.Text, out vID);



            //patients = from p in coll_Patient.AsQueryable<DataClass.Patient>()
            //           where (p.REGNO == txtPatient.Text) || (p.U_PREG_NO == txtPatient.Text) || (p.UCode == txtPatient.Text)
            //           select p;

            //count = patients.ToList().Count();

            //if (vID != 0)
            //{
            //    if (count < 1)
            //    {
            //        patients = from p in coll_Patient.AsQueryable<DataClass.Patient>()
            //                   where (p.PATIENTID == vID) || (p.ADMISSION_ID == vID)
            //                   select p;

            //        count = patients.ToList().Count();
            //    }
            //}

            //if (count < 1)
            //{
            //    if (UtilitySystem.Sys_AutoLink_iCare == true)
            //    {
            //        try
            //        {
            //            OracleSearch();
            //            //Oracle_Search_Lab_His();
            //        }
            //        catch (InvalidOperationException i)
            //        {
            //            MessageBox.Show("Patient Not Found!");
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show("Patient Not Found!");
            //        clearFunction();
            //        return;
            //    }
            //    patients = from p in coll_Patient.AsQueryable<DataClass.Patient>()
            //               where p.REGNO == txtPatient.Text
            //               select p;
            //}

            //foreach (var ptns in patients)
            //{
            //    UtilitySystem.Sys_SelectedPatientID = ptns.PATIENTID;
            //    UtilitySystem.Sys_SelectedRegNo = ptns.REGNO;
            //    UtilitySystem.Sys_SelectedUPregNo = ptns.U_PREG_NO;
            //    UtilitySystem.Sys_SelectedAdmissionID = ptns.ADMISSION_ID;
            //    UtilitySystem.Sys_SelectedUCode = ptns.UCode;
            //}

            //txtPatientID.Text = UtilitySystem.Sys_SelectedPatientID.ToString();
            //txtRegNo.Text = UtilitySystem.Sys_SelectedRegNo;
            //txtUPregNo.Text = UtilitySystem.Sys_SelectedUPregNo;
            //txtAdmissionID.Text = UtilitySystem.Sys_SelectedAdmissionID.ToString();
            //txtUCode.Text = UtilitySystem.Sys_SelectedUCode;

            //clearFunction();
            //txtConsultID.Text = "";
            //UtilitySystem.Sys_SelectedConsultID = 0;
            //Search();

            //if (chkVisit == true)
            //{
            //    VisitGridSearch();

            //    lblPrevHistory_MouseUp(null, null);
            //}

        }

        private void rdoScan_CheckedChanged(object sender, EventArgs e)
        {
            Image_Source_Change();
        }

        private void rdoChoose_CheckedChanged(object sender, EventArgs e)
        {
            Image_Source_Change();
        }

        private void Image_Source_Change()
        {
            if (this.rdoScan.Checked)
            {
                this.btnAddScan.Focus();
                this.lblBrowse.Visible = false;
                this.txtBrowse.Visible = false;
                this.btnBrowse.Visible = false;
                
            }
            else
            {
                this.lblBrowse.Visible = true;
                this.txtBrowse.Visible = true;
                this.btnBrowse.Visible = true;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form frmHome = new EMR_Win.UI.frmHome();
            frmHome.ShowDialog();
            this.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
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

        private void trvDoc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtCategoryID.Text = "0";
                this.txtDocID.Text = "0";

                if (trvDoc.SelectedNode.Text == "Summary Form")
                {
                    gPanelRightSummary.Visible = true;
                    btnSaveSummary.Focus();

                    gPanelRightImg.Visible = false;
                }
                else if (trvDoc.SelectedNode.Text == "Medical Discharge Record")
                {
                    //gPanelRightMDR.Visible = true;
                    //btnSaveSummary.Focus();

                    //gPanelRightImg.Visible = false;
                }
                else if (trvDoc.SelectedNode.Text != "" && trvDoc.SelectedNode.Text != "Patient Documents")
                {
                    gPanelRightImg.Visible = true;
                    this.btnAddScan.Focus();

                    gPanelRightSummary.Visible = false;

                    strNodeKey = trvDoc.SelectedNode.Name;
                    strNodeText = trvDoc.SelectedNode.Text;

                    if (strNodeKey.StartsWith("p-"))
                    {
                        vCategory = strNodeText;
                        GetCategory = Convert.ToInt32(strNodeKey.Substring(2, strNodeKey.Length - 2));
                        this.txtCategoryID.Text = GetCategory.ToString();
                    }
                    else if (strNodeKey.StartsWith("c-"))
                    {
                        vDoc = strNodeText;
                        GetDoc = Convert.ToInt32(strNodeKey.Substring(2, strNodeKey.Length - 2));
                        this.txtDocID.Text = GetDoc.ToString();
                    }

                    this.lblPhotoTitle.Text = vDoc + " - " + vCategory;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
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
                    Form frmLogin = new frmLogin();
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

        private void Clear_Data()
        {
            this.txtSearchPatient.Text = "";
            this.txtPatientID.Text = "0";
            this.txtDocID.Text = "0";
            UtilitySystem.Sys_PatientID = 0;
            UtilitySystem.Sys_SelectedRegNo = "";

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

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;
            dgvVisitConsult.Invalidate();
            dgvVisitConsult.Refresh();

            Search_Summary();

            Fill_Tree();
        }

        private void lblSearchPatient_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Clear Patient Info?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                Clear_Data();
            }
        }
    }
}
