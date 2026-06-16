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

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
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

            TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            ColorNodes(nodeParent, Color.MediumVioletRed, Color.DodgerBlue);

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By Category_ID", fillOptions.normal);

            dtTreeChild = new DataTable();

            //TreeNode nodeSummray = trvDoc.Nodes.Add("p-0", "Summary Form");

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
                Form ChildForm = new frmMedicalDischargeRecord();
                ChildForm.MdiParent = this;
                ChildForm.Dock = DockStyle.Fill;
                ChildForm.Show();
                ChildForm.WindowState = FormWindowState.Maximized;
            }
        }

        private void lbPatient_DoubleClick(object sender, EventArgs e)
        {
            this.txtSearchPatient.Text = "";
            this.txtPatientID.Text = "0";
            this.txtDocID.Text = "0";
        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            if (this.txtSearchPatient.Text != "0")
            {
                txtPatientID.Text = UtilitySql.fExecSql("Select PatientID From Patient Where RegNo='" + txtSearchPatient.Text + "'");
                txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
                UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);
                UtilitySystem.Sys_SelectedRegNo = txtSearchPatient.Text;
                Search_Patient(UtilitySystem.Sys_PatientID);
            }
        }

        private void Search_Patient(int iPatientID)
        {
            if (iPatientID > 0)
            {
                //this.lblPatientName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
                //UtilitySystem.Sys_PatientName = this.lblPatientName.Text;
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
                //this.lblGender.Text = strGA;
                //this.lblAge.Text = strAge;
                //this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                //this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                //this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);

                dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsVisit.DataSource = dtVisit;
                dgvVisitConsult.DataSource = bsVisit;
                dgvVisitConsult.Invalidate();
                dgvVisitConsult.Refresh();

                //Search_Summary();

                Fill_Tree();
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form Main = new EMR_Win.UI.frmHomeGI();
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
                Set_Entry_Form();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }
    }
}
