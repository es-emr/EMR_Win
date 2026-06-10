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
            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtSearchPatient.Text = UtilitySystem.Sys_SelectedRegNo;

            this.dgvVisitConsult.AutoGenerateColumns = false;

            UtilitySql.FillDgvCombo(this.dgVisitCboDoctor, "Person_ID", "Person_Name", "Select * From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillDgvCombo(this.dgVisitCboPatientType, "PatientType", "Name", "Select * From Patient_Type Order By Name");

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Consult_His Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            imageSliderPhoto.CaptionOpacity = 200;
            imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Button\\New.jpg", "Default", Color.Maroon);
            //txtInterval.Text = "10000";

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

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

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
                this.lblPatientName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
                UtilitySystem.Sys_PatientName = this.lblPatientName.Text;
                string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);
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

                Fill_Tree();
            }
            else
            {
                MessageBox.Show("Text box is empty");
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form frmHome = new EMR_Win.UI.frmHomeImaging();
            frmHome.ShowDialog();
            this.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Form frmReg = new EMR_Win.UI.Registration();
            frmReg.ShowDialog();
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
    }
}
