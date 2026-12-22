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
    public partial class Medical_Record_GI : Form
    {
        BindingSource bsEGD;
        DataTable dtEGD;

        BindingSource bsColono;
        DataTable dtColono;

        BindingSource bsERCP;
        DataTable dtERCP;

        BindingSource bsDBE;
        DataTable dtDBE;

        BindingSource bsEUS;
        DataTable dtEUS;

        public Medical_Record_GI()
        {
            InitializeComponent();
            Default_Load();
        }

        public Medical_Record_GI(int iPatientID, int iDocID, int iDocTypeID)
        {
            InitializeComponent();
            Default_Load();
            this.txtPatient.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + iPatientID);
            if (this.txtPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
                this.lbName.Visible = true;
                this.lbGenderAge.Visible = true;

                this.txtDocID.Text = iDocID.ToString();
                this.txtDocTypeID.Text = iDocTypeID.ToString();

                if (iDocTypeID == 100)
                {
                    this.tabCtrlDoc.SelectedIndex = 0;
                }
                else if (iDocTypeID == 101)
                {
                    this.tabCtrlDoc.SelectedIndex = 1;
                }
                else if (iDocTypeID == 102)
                {
                    this.tabCtrlDoc.SelectedIndex = 2;
                }
                else if (iDocTypeID == 103)
                {
                    this.tabCtrlDoc.SelectedIndex = 3;
                }
                else if (iDocTypeID == 104)
                {
                    this.tabCtrlDoc.SelectedIndex = 4;
                }

                Set_Entry_Form();
            }
        }

        private void Medical_Record_GI_Load(object sender, EventArgs e)
        {
            tabCtrlDoc.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabCtrlDoc.DrawItem += tabCtrlDoc_DrawItem;

            Customize_Theme();
            Default_Load();
            Set_Entry_Form();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                panelTop.Angle = 90f;

                // panelLeft
                panelLeft.Color1 = Color.Azure;
                panelLeft.Color2 = Color.CadetBlue;
                panelLeft.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Default_Load()
        {
            this.picLogo.BackgroundImage = Image.FromFile(UtilitySystem.LogoPath);

            Load_Setting();

            this.lblTitle.Text = UtilitySql.fExecSql("Select Title From System_Setting");

            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();
            if (this.txtPatientID.Text != "")
            {
                this.txtPatient.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + this.txtPatientID.Text);
            }

            if (this.txtPatient.Text == "")
            {
                this.lbName.Visible = false;
                this.lbGenderAge.Visible = false;
            }

            this.dgvEGD.AutoGenerateColumns = false;
            this.dgvColono.AutoGenerateColumns = false;
            this.dgvERCP.AutoGenerateColumns = false;
            this.dgvDBE.AutoGenerateColumns = false;
            this.dgvEUS.AutoGenerateColumns = false;

            bsEGD = new BindingSource();
            dtEGD = new DataTable();

            dtEGD = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEGD.DataSource = dtEGD;
            dgvEGD.DataSource = bsEGD;

            bsColono = new BindingSource();
            dtColono = new DataTable();

            dtColono = UtilitySql.GetDataTable("Select * From PD_Colonoscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsColono.DataSource = dtColono;
            dgvColono.DataSource = bsColono;

            bsERCP = new BindingSource();
            dtERCP = new DataTable();

            dtERCP = UtilitySql.GetDataTable("Select * From PD_ERCP_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsERCP.DataSource = dtERCP;
            dgvERCP.DataSource = bsERCP;

            bsDBE = new BindingSource();
            dtDBE = new DataTable();

            dtDBE = UtilitySql.GetDataTable("Select * From PD_DBE_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsDBE.DataSource = dtDBE;
            dgvDBE.DataSource = bsDBE;

            bsEUS = new BindingSource();
            dtEUS = new DataTable();

            dtEUS = UtilitySql.GetDataTable("Select * From PD_EUS_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEUS.DataSource = dtEUS;
            dgvEUS.DataSource = bsEUS;

            if (this.txtPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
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

        private void lbPatient_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Clear Patient Info?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                Clear_Data();
            }
        }

        private void Clear_Data()
        {
            this.txtPatient.Text = "";
            this.txtPatientID.Text = "0";
            this.txtDocID.Text = "0";
            UtilitySystem.Sys_PatientID = 0;
            UtilitySystem.Sys_SelectedRegNo = "";

            this.lbName.Text = "";
            UtilitySystem.Sys_PatientName = "";
            string strSex = "2";
            strSex = strSex != "" ? strSex : "0";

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

            this.lbGenderAge.Text = "";

            this.lbName.Visible = true;
            this.lbGenderAge.Visible = true;

            this.dgvEGD.AutoGenerateColumns = false;
            this.dgvColono.AutoGenerateColumns = false;
            this.dgvERCP.AutoGenerateColumns = false;
            this.dgvDBE.AutoGenerateColumns = false;
            this.dgvEUS.AutoGenerateColumns = false;

            dtEGD = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEGD.DataSource = dtEGD;
            dgvEGD.DataSource = bsEGD;
            dgvEGD.Invalidate();
            dgvEGD.Refresh();

            dtColono = UtilitySql.GetDataTable("Select * From PD_Colonoscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsColono.DataSource = dtColono;
            dgvColono.DataSource = bsColono;
            dgvColono.Invalidate();
            dgvColono.Refresh();

            dtERCP = UtilitySql.GetDataTable("Select * From PD_ERCP_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsERCP.DataSource = dtERCP;
            dgvERCP.DataSource = bsERCP;
            dgvERCP.Invalidate();
            dgvERCP.Refresh();

            dtDBE = UtilitySql.GetDataTable("Select * From PD_DBE_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsDBE.DataSource = dtDBE;
            dgvDBE.DataSource = bsDBE;
            dgvDBE.Invalidate();
            dgvDBE.Refresh();

            dtEUS = UtilitySql.GetDataTable("Select * From PD_EUS_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEUS.DataSource = dtEUS;
            dgvEUS.DataSource = bsEUS;
            dgvEUS.Invalidate();
            dgvEUS.Refresh();
        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            txtPatientID.Text = UtilitySql.fExecSql("Select PatientID From Patient Where RegNo='" + txtPatient.Text + "'");
            txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
            UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);

            if (this.txtPatientID.Text != "0")
            {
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
                    this.txtPatient.Text = UtilitySql.fExecSql("Select Max(RegNo) From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);
                    UtilitySystem.ChkSkip = true;
                    btnPatientSearch_Click(null, null);
                }
            }
        }

        private void Search_Patient(int iPatientID) {
            this.lbName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
            UtilitySystem.Sys_PatientName = this.lbName.Text;
            string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);
            strSex = strSex != "" ? strSex : "0";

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
            this.lbGenderAge.Text = strGA;

            this.lbName.Visible = true;
            this.lbGenderAge.Visible = true;

            this.dgvEGD.AutoGenerateColumns = false;
            this.dgvColono.AutoGenerateColumns = false;
            this.dgvERCP.AutoGenerateColumns = false;
            this.dgvDBE.AutoGenerateColumns = false;
            this.dgvEUS.AutoGenerateColumns = false;

            dtEGD = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEGD.DataSource = dtEGD;
            dgvEGD.DataSource = bsEGD;
            dgvEGD.Invalidate();
            dgvEGD.Refresh();

            dtColono = UtilitySql.GetDataTable("Select * From PD_Colonoscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsColono.DataSource = dtColono;
            dgvColono.DataSource = bsColono;
            dgvColono.Invalidate();
            dgvColono.Refresh();

            dtERCP = UtilitySql.GetDataTable("Select * From PD_ERCP_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsERCP.DataSource = dtERCP;
            dgvERCP.DataSource = bsERCP;
            dgvERCP.Invalidate();
            dgvERCP.Refresh();

            dtDBE = UtilitySql.GetDataTable("Select * From PD_DBE_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsDBE.DataSource = dtDBE;
            dgvDBE.DataSource = bsDBE;
            dgvDBE.Invalidate();
            dgvDBE.Refresh();

            dtEUS = UtilitySql.GetDataTable("Select * From PD_EUS_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEUS.DataSource = dtEUS;
            dgvEUS.DataSource = bsEUS;
            dgvEUS.Invalidate();
            dgvEUS.Refresh();
        }

        private void tabCtrlDoc_TabIndexChanged(object sender, EventArgs e)
        {
            tabChange();
        }

        private void Set_Entry_Form() {
            try
            {
                btnPatientSearch.Focus();

                this.txtDocTypeID.Text = this.txtDocTypeID.Text != "" ? this.txtDocTypeID.Text : "100";

                if (this.txtDocTypeID.Text == "100")
                {
                    foreach (Form children in this.MdiChildren)
                    {
                        children.Close();
                    }
                    Form ChildForm = new EMR_Win.UI.PD.Gastroscopy_Form();
                    ChildForm.MdiParent = this;
                    ChildForm.Dock = DockStyle.Fill;
                    ChildForm.Show();
                    ChildForm.WindowState = FormWindowState.Maximized;
                }
                else if (this.txtDocTypeID.Text == "101")
                {
                    foreach (Form children in this.MdiChildren)
                    {
                        children.Close();
                    }
                    Form ChildForm = new EMR_Win.UI.PD.Colonoscopy_Form();
                    ChildForm.MdiParent = this;
                    ChildForm.Dock = DockStyle.Fill;
                    ChildForm.Show();
                    ChildForm.WindowState = FormWindowState.Maximized;
                }
                else if (this.txtDocTypeID.Text == "102")
                {
                    foreach (Form children in this.MdiChildren)
                    {
                        children.Close();
                    }
                    Form ChildForm = new EMR_Win.UI.PD.ERCP_Form();
                    ChildForm.MdiParent = this;
                    ChildForm.Dock = DockStyle.Fill;
                    ChildForm.Show();
                    ChildForm.WindowState = FormWindowState.Maximized;
                }
                else if (this.txtDocTypeID.Text == "103")
                {
                    foreach (Form children in this.MdiChildren)
                    {
                        children.Close();
                    }
                    Form ChildForm = new EMR_Win.UI.PD.DBE_Form();
                    ChildForm.MdiParent = this;
                    ChildForm.Dock = DockStyle.Fill;
                    ChildForm.Show();
                    ChildForm.WindowState = FormWindowState.Maximized;
                }
                else if (this.txtDocTypeID.Text == "104")
                {
                    foreach (Form children in this.MdiChildren)
                    {
                        children.Close();
                    }
                    Form ChildForm = new EMR_Win.UI.PD.EUS_Form();
                    ChildForm.MdiParent = this;
                    ChildForm.Dock = DockStyle.Fill;
                    ChildForm.Show();
                    ChildForm.WindowState = FormWindowState.Maximized;
                }
            }
            catch(Exception ex)
            {
                
            }
        }

        private void dgvEGD_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strDocID = this.dgvEGD[0, e.RowIndex].Value.ToString();
            int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;
            this.txtDocID.Text = strDocID;

            UtilitySql.AppendProcedure("PD_Gastroscopy_EditInsert", 0, iDocID, UtilitySystem.Sys_UserID);

            Set_Entry_Form();
        }

        private void dgvColono_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strDocID = this.dgvColono[0, e.RowIndex].Value.ToString();
            int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;
            this.txtDocID.Text = strDocID;

            UtilitySql.AppendProcedure("PD_Colonoscopy_EditInsert", 0, iDocID, UtilitySystem.Sys_UserID);

            Set_Entry_Form();
        }

        private void dgvERCP_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strDocID = this.dgvERCP[0, e.RowIndex].Value.ToString();
            int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;
            this.txtDocID.Text = strDocID;

            UtilitySql.AppendProcedure("PD_ERCP_EditInsert", 0, iDocID, UtilitySystem.Sys_UserID);

            Set_Entry_Form();
        }

        private void dgvDBE_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strDocID = this.dgvDBE[0, e.RowIndex].Value.ToString();
            int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;
            this.txtDocID.Text = strDocID;

            UtilitySql.AppendProcedure("PD_DBE_EditInsert", 0, iDocID, UtilitySystem.Sys_UserID);

            Set_Entry_Form();
        }

        private void dgvEUS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string strDocID = this.dgvEUS[0, e.RowIndex].Value.ToString();
            int iDocID = strDocID != "" ? Convert.ToInt32(strDocID) : 0;
            this.txtDocID.Text = strDocID;

            UtilitySql.AppendProcedure("PD_EUS_EditInsert", 0, iDocID, UtilitySystem.Sys_UserID);

            Set_Entry_Form();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form Main = new EMR_Win.UI.Home_GI();
            Main.Show();
            this.Close();
        }

        private void lbRegister_Click(object sender, EventArgs e)
        {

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

        private void btnDocSearch_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frm = new Consult_Browser();
            frm.ShowDialog();
            if (!UtilitySystem.ChkSkip)
            {
                this.txtPatient.Text = UtilitySql.fExecSql("Select Max(RegNo) From Patient Where PatientID=" + UtilitySystem.Sys_PatientID);
                UtilitySystem.ChkSkip = true;
                btnPatientSearch_Click(null, null);
            }
        }

        private void tabCtrlDoc_Validated(object sender, EventArgs e)
        {
            tabChange();
        }

        private void tabChange()
        {
            if (this.tabCtrlDoc.SelectedIndex == 0)
            {
                this.txtDocTypeID.Text = "100";
            }
            else if (this.tabCtrlDoc.SelectedIndex == 1)
            {
                this.txtDocTypeID.Text = "101";
            }
            else if (this.tabCtrlDoc.SelectedIndex == 2)
            {
                this.txtDocTypeID.Text = "102";
            }
            else if (this.tabCtrlDoc.SelectedIndex == 3)
            {
                this.txtDocTypeID.Text = "103";
            }
            else if (this.tabCtrlDoc.SelectedIndex == 4)
            {
                this.txtDocTypeID.Text = "104";
            }
            Set_Entry_Form();
        }

        private void tabCtrlDoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            tabChange();
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {

        }

        private void lbHome_MouseDown(object sender, MouseEventArgs e)
        {
            lbHome.Font = new Font(lbHome.Font, FontStyle.Bold);
        }

        private void lbHome_MouseUp(object sender, MouseEventArgs e)
        {
            lbHome.Font = new Font(lbHome.Font, FontStyle.Regular);
        }

        private void lbRegister_MouseDown(object sender, MouseEventArgs e)
        {
            lbRegister.Font = new Font(lbRegister.Font, FontStyle.Bold);
        }

        private void lbRegister_MouseUp(object sender, MouseEventArgs e)
        {
            lbRegister.Font = new Font(lbRegister.Font, FontStyle.Regular);
        }

        private void lbBooking_MouseDown(object sender, MouseEventArgs e)
        {
            lbBooking.Font = new Font(lbBooking.Font, FontStyle.Bold);
        }

        private void lbBooking_MouseUp(object sender, MouseEventArgs e)
        {
            lbBooking.Font = new Font(lbBooking.Font, FontStyle.Bold);
        }

        private void lbSetting_MouseDown(object sender, MouseEventArgs e)
        {
            lbSetting.Font = new Font(lbSetting.Font, FontStyle.Bold);
        }

        private void lbSetting_MouseUp(object sender, MouseEventArgs e)
        {
            lbSetting.Font = new Font(lbSetting.Font, FontStyle.Regular);
        }

        private void lbReport_MouseDown(object sender, MouseEventArgs e)
        {
            lbReport.Font = new Font(lbReport.Font, FontStyle.Bold);
        }

        private void lbReport_MouseUp(object sender, MouseEventArgs e)
        {
            lbReport.Font = new Font(lbReport.Font, FontStyle.Regular);
        }

        private void lbExit_MouseDown(object sender, MouseEventArgs e)
        {
            lbExit.Font = new Font(lbExit.Font, FontStyle.Bold);
        }

        private void lbExit_MouseUp(object sender, MouseEventArgs e)
        {
            lbExit.Font = new Font(lbExit.Font, FontStyle.Regular);
        }

        private void lbHome_MouseHover(object sender, EventArgs e)
        {
            lbHome.Font = new Font(lbHome.Font, FontStyle.Underline);
        }

        private void lbHome_MouseLeave(object sender, EventArgs e)
        {
            lbHome.Font = new Font(lbHome.Font, FontStyle.Regular);
        }

        private void lbRegister_MouseHover(object sender, EventArgs e)
        {
            lbRegister.Font = new Font(lbRegister.Font, FontStyle.Underline);
        }

        private void lbRegister_MouseLeave(object sender, EventArgs e)
        {
            lbRegister.Font = new Font(lbRegister.Font, FontStyle.Regular);
        }

        private void lbBooking_MouseHover(object sender, EventArgs e)
        {
            lbBooking.Font = new Font(lbBooking.Font, FontStyle.Underline);
        }

        private void lbBooking_MouseLeave(object sender, EventArgs e)
        {
            lbBooking.Font = new Font(lbBooking.Font, FontStyle.Regular);
        }

        private void lbReport_MouseHover(object sender, EventArgs e)
        {
            lbReport.Font = new Font(lbReport.Font, FontStyle.Underline);
        }

        private void lbReport_MouseLeave(object sender, EventArgs e)
        {
            lbReport.Font = new Font(lbReport.Font, FontStyle.Regular);
        }

        private void lbSetting_MouseHover(object sender, EventArgs e)
        {
            lbSetting.Font = new Font(lbSetting.Font, FontStyle.Underline);
        }

        private void lbSetting_MouseLeave(object sender, EventArgs e)
        {
            lbSetting.Font = new Font(lbSetting.Font, FontStyle.Regular);
        }

        private void lbExit_MouseHover(object sender, EventArgs e)
        {
            lbExit.Font = new Font(lbExit.Font, FontStyle.Underline);
        }

        private void lbExit_MouseLeave(object sender, EventArgs e)
        {
            lbExit.Font = new Font(lbExit.Font, FontStyle.Regular);
        }

        private void tabCtrlDoc_DrawItem(object sender, DrawItemEventArgs e)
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
