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
    public partial class frmMedicalRecordDocument : Form
    {
        BindingSource bsVisit;
        DataTable dtVisit;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        public frmMedicalRecordDocument()
        {
            InitializeComponent();
            Default_Load();
        }

        public frmMedicalRecordDocument(int iPatientID, int iConsultID, int iDocID, int iDocTypeID)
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

                UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_EditInsert", this.txtConsultID.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                Set_Entry_Form();
            }
        }

        private void frmMedicalRecordDocument_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            this.WindowState = FormWindowState.Maximized;
            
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
            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;
            this.txtDocTypeID.Text = "105";

            this.dgvVisitConsult.AutoGenerateColumns = false;

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By CDate Desc, ConsultNo Desc", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            if (this.txtSearchPatient.Text != "")
            {
                btnPatientSearch_Click(null, null);
            }
            else
            {
                Fill_Tree();
            }
        }

        private void Fill_Tree()
        {
            this.trvDoc.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            //TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            TreeNode nodeParent;

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By Category_ID", fillOptions.normal);

            dtTreeChild = new DataTable();

            //TreeNode nodeSummray = trvDoc.Nodes.Add("p-0", "Summary Form");

            string strConsultID = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = trvDoc.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select DocID, convert(char(11),DocDate,13) + ' (' + isnull(DocNo,DocID) + ')' As Desp " +
                                                    " From [Patient_Documents] Where ConsultID=" + strConsultID + " And DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text +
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

        private void Set_Entry_Form()
        {

            this.txtDocTypeID.Text = this.txtDocTypeID.Text != "" ? this.txtDocTypeID.Text : "105";

            if (this.txtDocTypeID.Text == "105")
            {
                foreach (Form children in this.MdiChildren)
                {
                    children.Close();
                }
                Form ChildForm = new frmPatientSummaryForm();
                ChildForm.MdiParent = this;
                ChildForm.Dock = DockStyle.Fill;
                ChildForm.Show();
                ChildForm.WindowState = FormWindowState.Maximized;
            }
            else if (this.txtDocTypeID.Text == "106")
            {
                foreach (Form children in this.MdiChildren)
                {
                    children.Close();
                }

                string strPatientID = txtPatientID.Text;
                strPatientID = strPatientID != "" ? strPatientID : "0";
                int iPatientID = Convert.ToInt32(strPatientID);
                Form ChildForm = new frmMedicalDischargeRecord();
                ChildForm.MdiParent = this;
                ChildForm.Dock = DockStyle.Fill;
                ChildForm.Show();
                ChildForm.WindowState = FormWindowState.Maximized;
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

            this.dgvVisitConsult.AutoGenerateColumns = false;

            UtilitySql.ExecSql("Delete From Visit_His_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID= " + UtilitySystem.Sys_PatientID + " Order By CDate Desc, ConsultNo Desc", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            foreach (DataGridViewColumn col in dgvVisitConsult.Columns)
            {
                if (col.DataPropertyName == "ConsultID" || col.HeaderText == "ConsultID" || col.Name == "ConsultID")
                {
                    col.Visible = false;
                    break;
                }
            }
            dgvVisitConsult.Invalidate();
            dgvVisitConsult.Refresh();

            //Search_Summary();

            UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            Fill_Tree();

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

                this.dgvVisitConsult.AutoGenerateColumns = false;

                UtilitySql.ExecSql("Delete From Visit_His_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Visit_His_Tmp (ConsultID, PatientType, PatientTypeName, ConsultType, ConsultTypeName, ConsultNo, Deleted, " +
                                    " CDate, CTime, Diagnosis, Procedure_ID, Procedure_Name, DoctorID, Doctor_Name, PatientID, Patient_Name, UserID) " +
                                    " Select ConsultID, PatientType, PatientTypeName, ConsultType, ConsultTypeName, ConsultNo, Deleted, " +
                                    " CDate, CTime, Diagnosis, Procedure_ID, Procedure_Name, DoctorID, Doctor_Name, PatientID, Patient_Name, " + UtilitySystem.Sys_UserID +
                                    " From Visit_His Where PatientID=" + UtilitySystem.Sys_PatientID + " And isnull(Deleted,0)=0");

                UtilitySql.ExecSql("Insert Into Visit_His_Tmp (ConsultID, PatientType, PatientTypeName, ConsultType, ConsultTypeName, ConsultNo, Deleted, " +
                                    " CDate, CTime, Diagnosis, Procedure_ID, Procedure_Name, DoctorID, Doctor_Name, PatientID, Patient_Name, UserID) " +
                                    " Select ConsultID, PatientType, 'OPD', 1, 'OPD', ConsultNo, 0, " +
                                    " CDate, CTime, null, null, null, DoctorID, null, PatientID, null, " + UtilitySystem.Sys_UserID +
                                    " From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ConsultID=" + UtilitySystem.Sys_ConsultID + " And ConsultID Not In " +
                                    " (Select ConsultID From Visit_His_Tmp Where PatientID=" + UtilitySystem.Sys_PatientID + " And UserID=" + UtilitySystem.Sys_UserID + ")");

                UtilitySql.ExecSql("Update Visit_His_Tmp Set Doctor_Name=p.Person_Name From Visit_His_Tmp t Join Person p On t.DoctorID=p.Person_ID Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID=" + UtilitySystem.Sys_PatientID);
                UtilitySql.ExecSql("Update Visit_His_Tmp Set Patient_Name=p.Patient_Name From Visit_His_Tmp t Join Patient p On t.PatientID=p.PatientID Where UserID=" + UtilitySystem.Sys_UserID + " And t.PatientID=" + UtilitySystem.Sys_PatientID);

                dtVisit = UtilitySql.GetDataTable("Select * From Visit_His_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And PatientID= " + UtilitySystem.Sys_PatientID + " Order By CDate Desc, ConsultNo Desc", fillOptions.normal);
                bsVisit.DataSource = dtVisit; 
                dgvVisitConsult.DataSource = bsVisit;

                foreach (DataGridViewColumn col in dgvVisitConsult.Columns)
                {
                    if (col.DataPropertyName == "ConsultID" || col.HeaderText == "ConsultID" || col.Name == "ConsultID")
                    {
                        col.Visible = false;
                        break;
                    }
                }
                dgvVisitConsult.Invalidate();
                dgvVisitConsult.Refresh();

                //Search_Summary();

                UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                Fill_Tree();
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form Main = new EMR_Win.UI.frmHomeImaging();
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
                    Form frmLogin = new frmLogin();
                    frmLogin.Show();
                    this.Close();
                    break;

                case "Exit":
                    Application.Exit();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void trvDoc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                if ((this.txtSearchPatient.Text == "") || (this.txtPatientID.Text == ""))
                {
                    MessageBox.Show("You've to select patient first!", UtilitySystem.Msg_Title);
                    return;
                }

                this.txtDocTypeID.Text = "0";
                this.txtDocID.Text = "0";

                if (trvDoc.SelectedNode.Text == "Patient Summary Form")
                {
                    this.txtDocTypeID.Text = "105";
                }
                else if (trvDoc.SelectedNode.Text == "Medical Discharge Record")
                {
                    this.txtDocTypeID.Text = "106";
                }
                else
                {
                    this.txtDocTypeID.Text = "106";
                    string eKey = e.Node.Name;
                    if (eKey.StartsWith("c-"))
                    {
                        this.txtDocID.Text = eKey.Substring(2);
                        this.txtConsultID.Text = UtilitySql.fExecSql("Select isnull(ConsultID,0) From PD_MedicalDischargeRecord Where DocID=" + this.txtDocID.Text);
                        this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";
                        UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);

                        UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_EditInsert", this.txtConsultID.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);
                    }
                }
                Set_Entry_Form();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void dgvVisitConsult_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvVisitConsult_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string strConsultID = this.dgvVisitConsult[0, e.RowIndex].Value.ToString();
            int iConsultID = strConsultID != "" ? Convert.ToInt32(strConsultID) : 0;
            this.txtConsultID.Text = iConsultID.ToString();
            this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);

            if (e.ColumnIndex == 7)
            {
                if ((this.txtConsultID.Text != "") && (this.txtConsultID.Text != "0"))
                {
                    if (MessageBox.Show("Are you sure to delete? This will be deleted to all documents and photos with this visit!", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        UtilitySql.ExecSql("Delete From Patient_Documents Where ConsultID=" + this.txtConsultID.Text);
                        UtilitySql.ExecSql("Delete From EMR_Img..PD_Photo Where ConsultID=" + this.txtConsultID.Text);
                        UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord Where ConsultID=" + this.txtConsultID.Text);
                        UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                        UtilitySql.ExecSql("Delete From Consult_His Where ConsultID=" + this.txtConsultID.Text);

                        this.txtDocID.Text = "0";

                        bsVisit.RemoveCurrent();

                        Fill_Tree();
                    }
                    else
                    {
                        Fill_Tree();
                        return;
                    }
                }
            }
            else
            {
                Fill_Tree();
            }            
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Form frmMain = new EMR_Win.UI.frmReport();
            frmMain.ShowDialog();
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            //Form frmSetup = new EMR_Win.UI.Setting.Setting_Medicine();
            //frmSetup.ShowDialog();
            settingMenuStrip.Show(btnSetting, new Point(0, btnSetting.Height));
        }

        private void settingMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string selectedText = e.ClickedItem.Text;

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

                case "Branch":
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

                case "Brand":
                    Form frmsettingBrand = new EMR_Win.UI.Setting.Setting_Medicine_Brand();
                    frmsettingBrand.ShowDialog();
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

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void btnTrashBin_Click(object sender, EventArgs e)
        {
            if (trvDoc.SelectedNode.Text == "Patient Summary Form")
            {
                this.txtDocTypeID.Text = "105";
            }
            else if (trvDoc.SelectedNode.Text == "Medical Discharge Record")
            {
                this.txtDocTypeID.Text = "106";
            }
            else
            {
                this.txtDocTypeID.Text = "106";
                string eKey = trvDoc.SelectedNode.Name;
                if (eKey.StartsWith("c-"))
                {
                    this.txtDocID.Text = eKey.Substring(2);
                    this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                    this.txtConsultID.Text = UtilitySql.fExecSql("Select isnull(ConsultID,0) From PD_MedicalDischargeRecord Where DocID=" + this.txtDocID.Text);
                    this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

                    if ((this.txtDocID.Text != "") && (this.txtDocID.Text != "0"))
                    {
                        if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                        {
                            UtilitySql.ExecSql("Delete From Patient_Documents Where ConsultID=" + this.txtConsultID.Text + " And DocID=" + this.txtDocID.Text);
                            UtilitySql.ExecSql("Delete From EMR_Img..PD_Photo Where ConsultID=" + this.txtConsultID.Text + " And DocID=" + this.txtDocID.Text);
                            UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord Where ConsultID=" + this.txtConsultID.Text + " And DocID=" + this.txtDocID.Text);
                            UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                            this.txtDocID.Text = "0";
                            Fill_Tree();
                        }
                    }
                }
            }
        }

        private void dgvVisitConsult_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            this.txtConsultID.Text = dgvVisitConsult[0, e.Row.Index].Value.ToString();
            this.txtConsultID.Text = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

            if ((this.txtConsultID.Text != "") && (this.txtConsultID.Text != "0"))
            {
                if (MessageBox.Show("Are you sure to delete? This will be deleted to all documents and photos with this visit!", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Patient_Documents Where ConsultID=" + this.txtConsultID.Text);
                    UtilitySql.ExecSql("Delete From EMR_Img..PD_Photo Where ConsultID=" + this.txtConsultID.Text);
                    UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord Where ConsultID=" + this.txtConsultID.Text);
                    UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                    UtilitySql.ExecSql("Delete From Consult_His Where ConsultID=" + this.txtConsultID.Text);

                    this.txtDocID.Text = "0";
                    Fill_Tree();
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
    }
}