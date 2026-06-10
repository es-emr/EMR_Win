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
    public partial class frmMedicalRecord : Form
    {
        BindingSource bsVisit;
        DataTable dtVisit;

        BindingSource bsMedication;
        DataTable dtMedication;

        BindingSource bsLabResult;
        DataTable dtLabResult;

        BindingSource bsAllergies;
        DataTable dtAllergies;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;
        public frmMedicalRecord()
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

        private void frmMedicalRecord_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load()
        {
            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = 0;
            this.txtPatientID.Text = iPatientID.ToString();

            this.dgvVisitConsult.AutoGenerateColumns = false;
            this.dgvMedication.AutoGenerateColumns = false;
            this.dgvAllergies.AutoGenerateColumns = false;
            this.dgvLabResult.AutoGenerateColumns = false;

            UtilitySql.FillDgvCombo(this.dgVisitCboPatient, "PatientID", "Patient_Name", "Select * From Patient Where isnull(Deleted,0)=0 Order By Patient_Name");
            UtilitySql.FillDgvCombo(this.dgVisitCboDoctor, "Person_ID", "Person_Name", "Select * From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillDgvCombo(this.dgVisitCboPatientType, "PatientType", "Name", "Select * From Patient_Type Order By Name");

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Consult_His Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            bsMedication = new BindingSource();
            dtMedication = new DataTable();

            dtMedication = UtilitySql.GetDataTable("Select * From Medication Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsMedication.DataSource = dtMedication;
            dgvMedication.DataSource = bsMedication;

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
                this.richTextDiagnosis.Text = UtilitySql.fExecSql("Select Diagnosis From Consult_His Where PatientID=" + iPatientID);
                this.richTextHOPI.Text = UtilitySql.fExecSql("Select HOPI From Consult_His Where PatientID=" + iPatientID);
                this.richTextTreatment.Text = UtilitySql.fExecSql("Select Treatment From Consult_His Where PatientID=" + iPatientID);
                this.richTextNote.Text = UtilitySql.fExecSql("Select Note From Consult_His Where PatientID=" + iPatientID);



                dtVisit = UtilitySql.GetDataTable("Select * From Consult_His Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsVisit.DataSource = dtVisit;
                dgvVisitConsult.DataSource = bsVisit;
                dgvVisitConsult.Invalidate();
                dgvVisitConsult.Refresh();

                dtMedication = UtilitySql.GetDataTable("Select * From Medication Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsMedication.DataSource = dtMedication;
                dgvMedication.DataSource = bsMedication;
                dgvMedication.Invalidate();
                dgvMedication.Refresh();

                dtAllergies = UtilitySql.GetDataTable("Select * From Patient_Allergy Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsAllergies.DataSource = dtAllergies;
                dgvAllergies.DataSource = bsAllergies;
                dgvAllergies.Invalidate();
                dgvAllergies.Refresh();

                dtLabResult = UtilitySql.GetDataTable("Select * From Lab_Test_Result Where Patient_ID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsLabResult.DataSource = dtLabResult;
                dgvLabResult.DataSource = bsLabResult;
                dgvLabResult.Invalidate();
                dgvLabResult.Refresh();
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

        private void btnRegister_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = txtSearchPatient.Text;
            UtilitySystem.Sys_SelectedPatientID = Convert.ToInt64(txtSearchPatient.Text);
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

        private void dgvVisitConsult_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btnPatientRegister_Click(object sender, EventArgs e)
        {
            Form frmReg = new EMR_Win.UI.Registration();
            frmReg.ShowDialog();
        }

        private void btnConsult_Click(object sender, EventArgs e)
        {
            Form frmCon = new EMR_Win.UI.Consultation();
            frmCon.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAddScan_Click(object sender, EventArgs e)
        {
            if (this.txtPatientID.Text == "")
            {
                MessageBox.Show("Pls, Select the patient first!");
                return;
            }
            else
            {
                UtilitySystem.Sys_PatientID = Convert.ToInt32(this.txtPatientID.Text);
                UtilitySystem.Sys_SelectedRegNo = this.txtSearchPatient.Text;
                Form frmPopup = new EMR_Win.UI.frmImage();
                frmPopup.ShowDialog();
            }
        }
    }
}
