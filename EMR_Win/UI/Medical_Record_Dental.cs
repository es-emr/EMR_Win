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
    public partial class Medical_Record_Dental : Form
    {
        BindingSource bsVisit;
        DataTable dtVisit;

        public Medical_Record_Dental()
        {
            InitializeComponent();
            Default_Load();
        }

        public Medical_Record_Dental(int iPatientID, int iConsultID)
        {
            InitializeComponent();
            Default_Load();
            this.txtSearchPatient.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + iPatientID);
            if (this.txtSearchPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
                this.lbName.Visible = true;
                this.lbGenderAge.Visible = true;

                this.txtConsultID.Text = iConsultID.ToString();

                UtilitySql.AppendProcedure("Consult_Dental_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

                Set_Entry_Form();
            }
        }

        private void Medical_Record_Dental_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            this.WindowState = FormWindowState.Maximized;

            //DataGridViewImageColumn colDelete = new DataGridViewImageColumn();
            //colDelete.Name = "colDelete";
            //colDelete.HeaderText = "";
            //colDelete.Width = 50;
            //colDelete.Image = Properties.Resources.delete_bin_red;   // 16x16 or 24x24 PNG
            //colDelete.ImageLayout = DataGridViewImageCellLayout.Zoom;

            //dgvDoc.Columns.Add(colDelete);

            Default_Load();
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
            lblStatusUser.Text = $"User: {UtilitySystem.Sys_UserName}";

            this.picLogo.BackgroundImage = Image.FromFile(UtilitySystem.LogoPath);

            Load_Setting();

            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;

            this.dgvVisit.AutoGenerateColumns = false;

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID=" + UtilitySystem.Sys_PatientID + " Order By CDate Desc, ConsultNo", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisit.DataSource = bsVisit;

            if (this.txtSearchPatient.Text != "")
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

        private void Set_Entry_Form()
        {

            //this.txtDocTypeID.Text = this.txtDocTypeID.Text != "" ? this.txtDocTypeID.Text : "106";

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }

            string strPatientID = txtPatientID.Text;
            strPatientID = strPatientID != "" ? strPatientID : "0";
            int iPatientID = Convert.ToInt32(strPatientID);
            Form ChildForm = new Dental_Exam_Entry(this);
            ChildForm.MdiParent = this;
            ChildForm.Dock = DockStyle.Fill;
            ChildForm.Show();
            ChildForm.WindowState = FormWindowState.Maximized;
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
            this.txtSearchPatient.Text = "";
            this.txtPatientID.Text = "0";
            UtilitySystem.Sys_PatientID = 0;
            UtilitySystem.Sys_SelectedRegNo = "";
            UtilitySystem.Sys_ConsultID = 0;
            UtilitySystem.Sys_ConsultNo = "";

            this.lbName.Text = "";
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

            this.lbGenderAge.Text = "";

            this.dgvVisit.AutoGenerateColumns = false;

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID + " Order By CDate Desc, ConsultNo", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisit.DataSource = bsVisit;

            foreach (DataGridViewColumn col in dgvVisit.Columns)
            {
                if (col.DataPropertyName == "ConsultID" || col.HeaderText == "ConsultID" || col.Name == "ConsultID")
                {
                    col.Visible = false;
                    break;
                }
            }
            dgvVisit.Invalidate();
            dgvVisit.Refresh();

            //Search_Summary();

            Set_Entry_Form();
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
                this.lbName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
                UtilitySystem.Sys_PatientName = this.lbName.Text;
                string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);

                string vImgPath = "";
                if (strSex == "1")
                {
                    vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Male.png";
                    UtilitySystem.Sys_SelectedGenderID = 1;
                    UtilitySystem.Sys_SelectedGender = "Male";
                }
                else
                {
                    vImgPath = UtilitySystem.Sys_ImagePath + @"\Common\Patient_Female.png";
                    UtilitySystem.Sys_SelectedGenderID = 2;
                    UtilitySystem.Sys_SelectedGender = "Female";
                }
                this.picPatientImg.BackgroundImage = new Bitmap(vImgPath);

                string strGender = UtilitySql.fExecSql("Select GenderName From Gender Where GenderID=" + strSex);
                string strAge = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + iPatientID);
                string strGA = strGender + " / " + strAge + " Yrs";
                this.lbGenderAge.Text = strGA;

                //this.lblGender.Text = strGA;
                //this.lblAge.Text = strAge;
                //this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                //this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                //this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);

                Load_Patient_Visit();

                //Search_Summary();

                Set_Entry_Form();
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

        }

        public void Load_Patient_Visit() {
            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID + " And DeptID=" + UtilitySystem.Sys_DeptID + " Order By CDate Desc, ConsultNo", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisit.DataSource = bsVisit;

            foreach (DataGridViewColumn col in dgvVisit.Columns)
            {
                if (col.DataPropertyName == "ConsultID" || col.HeaderText == "ConsultID" || col.Name == "ConsultID")
                {
                    col.Visible = false;
                    break;
                }
            }
            dgvVisit.Invalidate();
            dgvVisit.Refresh();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            // Find the existing frmHome instance that was hidden
            Form mainForm = Application.OpenForms["frmHome"];
            if (mainForm != null)
            {
                mainForm.Show();
            }
            else
            {
                // Fallback just in case it was somehow closed
                Form newHome = new EMR_Win.UI.Home();
                newHome.Show();
            }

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

        private void Load_Entry(int iConsultID)
        {
            this.txtConsultID.Text = iConsultID.ToString();
            UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);

            UtilitySql.AppendProcedure("Consult_Dental_EditInsert", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

            Set_Entry_Form();
        }

        private void dgvDoc_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvDoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) { return; }

            string strConsultID = this.dgvVisit[0, e.RowIndex].Value.ToString();
            int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;
            this.txtConsultID.Text = iConsultID.ToString();
            this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            string strConsultNo = this.dgvVisit[1, e.RowIndex].Value.ToString();

            UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);
            UtilitySystem.Sys_ConsultNo = strConsultNo;

            Load_Entry(UtilitySystem.Sys_ConsultID);      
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

        private void dgvDoc_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            this.txtConsultID.Text = dgvVisit[0, e.Row.Index].Value.ToString();
            this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            if ((this.txtConsultID.Text != "") && (this.txtConsultID.Text != "0"))
            {
                if (MessageBox.Show("Are you sure to delete? This will be deleted to all documents and photos with this visit!", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Patient_Documents Where ConsultID=" + this.txtConsultID.Text);
                    UtilitySql.ExecSql("Delete From EMR_Img..PD_Photo Where ConsultID=" + this.txtConsultID.Text);
                    UtilitySql.ExecSql("Delete From Consult_His Where ConsultID=" + this.txtConsultID.Text);

                    this.txtConsultID.Text = "0";
                }
                else
                {
                    e.Cancel = true;
                    return;
                }
            }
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

        public void Load_Appointment_Entry(int AppID)
        {
            UtilitySystem.Sys_SelectedID = AppID;
            txtPatientID.Text = UtilitySql.fExecSql("Select PatientID From Appointment Where AppID=" + AppID);

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }

            string strPatientID = txtPatientID.Text;
            strPatientID = strPatientID != "" ? strPatientID : "0";
            int iPatientID = Convert.ToInt32(strPatientID);

            Form ChildForm = new Appointment_Entry(this);
            ChildForm.MdiParent = this;
            ChildForm.Dock = DockStyle.Fill;
            ChildForm.Show();
            ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }

            panelLeft.Width = 0;
            panelLeft.Visible = false;

            string strPatientID = txtPatientID.Text;
            strPatientID = strPatientID != "" ? strPatientID : "0";
            int iPatientID = Convert.ToInt32(strPatientID);
            Form ChildForm = new Appointment_Calendar(this);
            ChildForm.MdiParent = this;
            ChildForm.Dock = DockStyle.Fill;
            ChildForm.Show();
            ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void lbAppointment_Click(object sender, EventArgs e)
        {
            btnAppointment_Click(sender, e);
        }

        private void lbAppointment_MouseDown(object sender, MouseEventArgs e)
        {
            lbAppointment.Font = new Font(lbExit.Font, FontStyle.Bold);
        }

        private void lbAppointment_MouseHover(object sender, EventArgs e)
        {
            lbAppointment.Font = new Font(lbAppointment.Font, FontStyle.Underline);
        }

        private void lbAppointment_MouseLeave(object sender, EventArgs e)
        {
            lbAppointment.Font = new Font(lbAppointment.Font, FontStyle.Regular);
        }

        private void lbAppointment_MouseUp(object sender, MouseEventArgs e)
        {
            lbAppointment.Font = new Font(lbAppointment.Font, FontStyle.Regular);
        }

        public void Left_Show_Hide(bool vStatus)
        {
            if (vStatus)
            {
                panelLeft.Width = 338;
            }
            else
            {
                panelLeft.Width = 0;
            }
        }
    }
}