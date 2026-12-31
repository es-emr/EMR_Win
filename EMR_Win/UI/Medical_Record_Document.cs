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
    public partial class Medical_Record_Document : Form
    {
        BindingSource bsDoc;
        DataTable dtDoc;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        private void Set_Entry_Form(int iDocTypeID)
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
                    Form frm2 = new EMR_Win.UI.PD.Emergency_Service_Record(this, UtilitySystem.Sys_DocID);
                    frm2.MdiParent = this;
                    frm2.Dock = DockStyle.Fill;
                    frm2.Show();
                    frm2.WindowState = FormWindowState.Maximized;

                    break;

                case 3:
                    Form frm3 = new EMR_Win.UI.PD.Admission_Note(this, UtilitySystem.Sys_DocID);
                    frm3.MdiParent = this;
                    frm3.Dock = DockStyle.Fill;
                    frm3.Show();
                    frm3.WindowState = FormWindowState.Maximized;

                    break;

                case 5:
                    Form frm5 = new EMR_Win.UI.PD.Treatment_Chart(this, UtilitySystem.Sys_DocID);
                    frm5.MdiParent = this;
                    frm5.Dock = DockStyle.Fill;
                    frm5.Show();
                    frm5.WindowState = FormWindowState.Maximized;

                    break;

                case 6:
                    Form frm6 = new EMR_Win.UI.PD.Progress_Note(this, UtilitySystem.Sys_DocID);
                    frm6.MdiParent = this;
                    frm6.Dock = DockStyle.Fill;
                    frm6.Show();
                    frm6.WindowState = FormWindowState.Maximized;

                    break;

                case 9:
                    Form frm9 = new EMR_Win.UI.PD.Operation_Note(this, UtilitySystem.Sys_DocID);
                    frm9.MdiParent = this;
                    frm9.Dock = DockStyle.Fill;
                    frm9.Show();
                    frm9.WindowState = FormWindowState.Maximized;

                    break;

                case 17:
                    Form frm17 = new EMR_Win.UI.PD.Anaesthetic_Record_Sheet(this, UtilitySystem.Sys_DocID);
                    frm17.MdiParent = this;
                    frm17.Dock = DockStyle.Fill;
                    frm17.Show();
                    frm17.WindowState = FormWindowState.Maximized;

                    break;

                case 18:
                    Form frm18 = new EMR_Win.UI.PD.Pre_Operation_Check_List(this, UtilitySystem.Sys_DocID);
                    frm18.MdiParent = this;
                    frm18.Dock = DockStyle.Fill;
                    frm18.Show();
                    frm18.WindowState = FormWindowState.Maximized;

                    break;

                case 50:
                    Form frm50 = new EMR_Win.UI.PD.Diabetes_Control_Chart(this, UtilitySystem.Sys_PatientID);
                    frm50.MdiParent = this;
                    frm50.Dock = DockStyle.Fill;
                    frm50.Show();
                    frm50.WindowState = FormWindowState.Maximized;

                    break;

                case 61:
                    Form frm61 = new EMR_Win.UI.PD.OGDS_Form(this, UtilitySystem.Sys_DocID);
                    frm61.MdiParent = this;
                    frm61.Dock = DockStyle.Fill;
                    frm61.Show();
                    frm61.WindowState = FormWindowState.Maximized;

                    break;

                case 56:
                case 101:
                    Form frm56 = new EMR_Win.UI.PD.Colonoscopy_Form(this, UtilitySystem.Sys_DocID);
                    frm56.MdiParent = this;
                    frm56.Dock = DockStyle.Fill;
                    frm56.Show();
                    frm56.WindowState = FormWindowState.Maximized;

                    break;

                case 60:
                    Form frm60 = new EMR_Win.UI.PD.Bronchoscopy_Form(this, UtilitySystem.Sys_DocID);
                    frm60.MdiParent = this;
                    frm60.Dock = DockStyle.Fill;
                    frm60.Show();
                    frm60.WindowState = FormWindowState.Maximized;

                    break;

                case 73:
                    Form frm73 = new EMR_Win.UI.PD.RBS_Chart(this, UtilitySystem.Sys_PatientID);
                    frm73.MdiParent = this;
                    frm73.Dock = DockStyle.Fill;
                    frm73.Show();
                    frm73.WindowState = FormWindowState.Maximized;

                    break;

                case 74:
                    Form frm74 = new EMR_Win.UI.PD.Radiographic_Exam(this, UtilitySystem.Sys_DocID);
                    frm74.MdiParent = this;
                    frm74.Dock = DockStyle.Fill;
                    frm74.Show();
                    frm74.WindowState = FormWindowState.Maximized;

                    break;

                case 100:
                    Form frm100 = new EMR_Win.UI.PD.Gastroscopy_Form(this, UtilitySystem.Sys_DocID);
                    frm100.MdiParent = this;
                    frm100.Dock = DockStyle.Fill;
                    frm100.Show();
                    frm100.WindowState = FormWindowState.Maximized;

                    break;

                case 59:
                    Form frm59 = new EMR_Win.UI.PD.Colposcopy_Form(this, UtilitySystem.Sys_DocID);
                    frm59.MdiParent = this;
                    frm59.Dock = DockStyle.Fill;
                    frm59.Show();
                    frm59.WindowState = FormWindowState.Maximized;


                    break;

                case 102:
                    Form frm102 = new EMR_Win.UI.PD.ERCP_Form(this, UtilitySystem.Sys_DocID);
                    frm102.MdiParent = this;
                    frm102.Dock = DockStyle.Fill;
                    frm102.Show();
                    frm102.WindowState = FormWindowState.Maximized;

                    break;

                case 103:
                    Form frm103 = new EMR_Win.UI.PD.DBE_Form(this, UtilitySystem.Sys_DocID);
                    frm103.MdiParent = this;
                    frm103.Dock = DockStyle.Fill;
                    frm103.Show();
                    frm103.WindowState = FormWindowState.Maximized;

                    break;

                case 104:
                    Form frm104 = new EMR_Win.UI.PD.EUS_Form(this, UtilitySystem.Sys_DocID);
                    frm104.MdiParent = this;
                    frm104.Dock = DockStyle.Fill;
                    frm104.Show();
                    frm104.WindowState = FormWindowState.Maximized;

                    break;

                case 105:
                    Form frm105 = new EMR_Win.UI.PD.Patient_Summary_Form(this, UtilitySystem.Sys_DocID);
                    frm105.MdiParent = this;
                    frm105.Dock = DockStyle.Fill;
                    frm105.Show();
                    frm105.WindowState = FormWindowState.Maximized;

                    break;

                case 106:
                    Form frm106 = new EMR_Win.UI.PD.Medical_Discharge_Record(this, UtilitySystem.Sys_DocID);
                    frm106.MdiParent = this;
                    frm106.Dock = DockStyle.Fill;
                    frm106.Show();
                    frm106.WindowState = FormWindowState.Maximized;

                    break;

                case 109:
                    Form frm109 = new EMR_Win.UI.PD.Patient_Record_Form(this, UtilitySystem.Sys_DocID);
                    frm109.MdiParent = this;
                    frm109.Dock = DockStyle.Fill;
                    frm109.Show();
                    frm109.WindowState = FormWindowState.Maximized;

                    break;

                default:
                    break;
            }
        }

        public Medical_Record_Document()
        {
            InitializeComponent();
            Default_Load();
        }

        public Medical_Record_Document(int iPatientID, int iConsultID, int iDocID, int iDocTypeID)
        {
            InitializeComponent();
            Default_Load();
            this.txtSearchPatient.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + iPatientID);
            if (this.txtSearchPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
                this.lbName.Visible = true;
                this.lbGenderAge.Visible = true;

                this.txtDocID.Text = iDocID.ToString();
                this.txtDocTypeID.Text = iDocTypeID.ToString();
                this.txtConsultID.Text = iConsultID.ToString();

                //UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_EditInsert", this.txtConsultID.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                Set_Entry_Form(0);
            }
        }

        private void Medical_Record_Document_Load(object sender, EventArgs e)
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
            this.picLogo.BackgroundImage = Image.FromFile(UtilitySystem.LogoPath);

            Load_Setting();
            Left_Show_Hide(true);

            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;
            this.txtDocTypeID.Text = "105";

            if (this.txtSearchPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
            }

            if (UtilitySystem.Sys_UserGroup == 3)
            {
                this.btnSetting.Enabled = false;
            }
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
            this.txtSearchPatient.Text = "";
            this.txtPatientID.Text = "0";
            this.txtDocID.Text = "0";
            UtilitySystem.Sys_PatientID = 0;
            UtilitySystem.Sys_SelectedRegNo = "";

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

            Fill_Tree();

            //Search_Summary();

            UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            Set_Entry_Form(0);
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

                //this.lblGender.Text = strGA;
                //this.lblAge.Text = strAge;
                //this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                //this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                //this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);

                Fill_Tree();

                //Search_Summary();

                Set_Entry_Form(0);
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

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

        private void Load_Entry(int iDocID)
        {
            this.txtDocTypeID.Text = UtilitySql.fExecSql("Select DocTypeID From Patient_Documents Where DocID=" + iDocID);
            this.txtDocTypeID.Text = this.txtDocTypeID.Text != "" ? this.txtDocTypeID.Text : "0";
            int iDocTypeID = Convert.ToInt32(txtDocTypeID.Text);

            this.txtDocID.Text = iDocID.ToString();

            this.txtConsultID.Text = UtilitySql.fExecSql("Select Max(ConsultID) From Patient_Documents Where DocID=" + this.txtDocID.Text);
            this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";
            UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);

            UtilitySql.AppendProcedure("Paitent_Documents_EditInsert", this.txtConsultID.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);

            Set_Entry_Form(iDocTypeID);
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

        private void btnAddScan_Click(object sender, EventArgs e)
        {
            Form frmPopup = new Image_Document();
            frmPopup.ShowDialog();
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

                Set_Entry_Form(UtilitySystem.Sys_DocTypeID);
            }
            else if ((eKey.StartsWith("c-")) || (eKey.StartsWith("d-")))
            {
                this.txtDocID.Text = eKey.Substring(2);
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

                Set_Entry_Form(UtilitySystem.Sys_DocTypeID);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Print Here
        }

        private void btnTrashBin_Click(object sender, EventArgs e)
        {
            if ((this.txtDocID.Text == "0") || (this.txtDocID.Text == ""))
            {
                MessageBox.Show("Pls select available document to delete first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("Are you sure to delete this document?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.AppendProcedure("PD_Delete", this.txtDocID.Text, UtilitySystem.Sys_UserID);
                MessageBox.Show("Patient document Deleted.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Fill_Tree();
            }
        }

        private void trvDoc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtDocID.Text = "0";

                string eKey = e.Node.Name;
                if ((eKey.StartsWith("c-")) || (eKey.StartsWith("d-")))
                {
                    this.txtDocID.Text = eKey.Substring(2);
                    this.txtDocID.Text = txtDocID.Text != "" ? txtDocID.Text : "0";
                    this.txtDocTypeID.Text = UtilitySql.fExecSql("Select DocTypeID From Patient_Documents Where DocID=" + this.txtDocID.Text);
                    this.txtDocTypeID.Text = txtDocTypeID.Text != "" ? txtDocTypeID.Text : "0";
                    UtilitySystem.Sys_DocID = Convert.ToInt32(this.txtDocID.Text);
                    UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);

                    UtilitySql.AppendProcedure("Paitent_Documents_EditInsert", this.txtDocID.Text, UtilitySystem.Sys_UserID);
                    Set_Entry_Form(UtilitySystem.Sys_DocTypeID);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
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

        private void trvDoc_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtDocID.Text = "0";

                string eKey = trvDoc.SelectedNode.Name;
                if ((eKey.StartsWith("c-")) || (eKey.StartsWith("d-")))
                {
                    this.txtDocID.Text = eKey.Substring(2);
                    this.txtDocID.Text = txtDocID.Text != "" ? txtDocID.Text : "0";
                    this.txtDocTypeID.Text = UtilitySql.fExecSql("Select DocTypeID From Patient_Documents Where DocID=" + this.txtDocID.Text);
                    this.txtDocTypeID.Text = txtDocTypeID.Text != "" ? txtDocTypeID.Text : "0";
                    UtilitySystem.Sys_DocID = Convert.ToInt32(this.txtDocID.Text);
                    UtilitySystem.Sys_DocTypeID = Convert.ToInt32(this.txtDocTypeID.Text);

                    UtilitySql.AppendProcedure("Paitent_Documents_EditInsert", this.txtDocID.Text, UtilitySystem.Sys_UserID);
                    Set_Entry_Form(UtilitySystem.Sys_DocTypeID);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }
    }
}