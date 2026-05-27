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




        }

        private void Default_Load()
        {
            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = 0;

            this.dgvVisitConsult.AutoGenerateColumns = false;
            this.dgvMedication.AutoGenerateColumns = false;
            this.dgvAllergies.AutoGenerateColumns = false;
            this.dgvLabResult.AutoGenerateColumns = false;

            bsVisit = new BindingSource();
            dtVisit = new DataTable();

            dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsVisit.DataSource = dtVisit;
            dgvVisitConsult.DataSource = bsVisit;

            bsMedication = new BindingSource();
            dtMedication = new DataTable();

            dtMedication = UtilitySql.GetDataTable("Select * From Medication Where PatientID=" + iPatientID + " And isnull(Deleted,0)=0", fillOptions.normal);
            bsMedication.DataSource = dtMedication;
            dgvMedication.DataSource = bsMedication;

            bsAllergies = new BindingSource();
            dtAllergies = new DataTable();

            dtAllergies = UtilitySql.GetDataTable("Select * From Patient_Allergy Where Patient_ID=" + iPatientID, fillOptions.normal);
            bsAllergies.DataSource = dtAllergies;
            dgvAllergies.DataSource = bsAllergies;

            bsLabResult = new BindingSource();
            dtLabResult = new DataTable();

            dtLabResult = UtilitySql.GetDataTable("Select * From Lab_Test_Result Where Patient_ID=" + iPatientID + " Order By Sr", fillOptions.normal);
            bsLabResult.DataSource = dtVisit;
            dgvLabResult.DataSource = bsVisit;
        }


        private void btnReport_Click(object sender, EventArgs e)
        {

        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            txtSearchPatient.Text = UtilitySql.fExecSql("Select PatientID From Patient Where RegNo='" + txtSearchPatient.Text + "'");
            txtSearchPatient.Text = txtSearchPatient.Text != "" ? txtSearchPatient.Text : "0";
            UtilitySystem.Sys_PatientID = Convert.ToInt32(txtSearchPatient.Text);

            if (this.txtSearchPatient.Text != "0")
            {
                int iPatientID = Convert.ToInt32(txtSearchPatient.Text);
                Search_Patient(iPatientID);
            }
        }

        private void Search_Patient(int iPatientID)
        {
            if (txtSearchPatient.Text.Length > 0)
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



                dtVisit = UtilitySql.GetDataTable("Select * From Visit_His Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsVisit.DataSource = dtVisit;
                dgvVisitConsult.DataSource = bsVisit;
                dgvVisitConsult.Invalidate();
                dgvVisitConsult.Refresh();

                dtMedication = UtilitySql.GetDataTable("Select * From Medication Where PatientID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
                bsMedication.DataSource = dtMedication;
                dgvMedication.DataSource = bsMedication;
                dgvMedication.Invalidate();
                dgvMedication.Refresh();

                dtAllergies = UtilitySql.GetDataTable("Select * From Patient_Allergy Where Patient_ID= " + UtilitySystem.Sys_PatientID, fillOptions.normal);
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


        private void Search()
        {
            if (txtSearchPatient.Text.Length > 0)
            {
                //char[] splitChar = { ':', '/' };
                //string file = File.ReadAllText(@"C:\Users\Administrator\Desktop\mongoDatabaseName.txt");
                //string[] data = file.Split(splitChar);
                //string host = data[3];
                //string port = data[5];
                //string databaseName = data[1];
                //string con = "mongodb://" + host + ":" + port;
                //MongoClient client = new MongoClient(con);
                //MongoServer server = client.GetServer();

                //MongoDatabase md = cn.database();

                //MongoCollection<DataClass.Patient> coll_Patient = md.GetCollection<DataClass.Patient>("patient");

                //MongoCollection<DataClass.Category> coll_Cat = md.GetCollection<DataClass.Category>("category");
                //MongoCollection<DataClass.Allergy> coll_Allergy = md.GetCollection<DataClass.Allergy>("Allegies");
                //MongoCollection<DataClass.Allergy_Category> coll_AllergyCat = md.GetCollection<DataClass.Allergy_Category>("Allergy_Category");

                //MongoCollection<DataClass.Doctor> coll_Doc = md.GetCollection<DataClass.Doctor>("doctor");
                //MongoCollection<DataClass.Doctor_Initial> coll_DocInit = md.GetCollection<DataClass.Doctor_Initial>("Doctor_Initial");
                //MongoCollection<DataClass.Doctor_Special> coll_DocSpec = md.GetCollection<DataClass.Doctor_Special>("Doctor_Special");

                //MongoCollection<DataClass.Medicine> coll_Medicine = md.GetCollection<DataClass.Medicine>("Medicine");
                //MongoCollection<DataClass.Reaction> coll_Reaction = md.GetCollection<DataClass.Reaction>("Reaction");
                //MongoCollection<DataClass.Severity> coll_Severity = md.GetCollection<DataClass.Severity>("Severity");
                //MongoCollection<DataClass.Consult_His> coll_CHis = md.GetCollection<DataClass.Consult_His>("Consult_His");
                //MongoCollection<DataClass.Medication> coll_Medication = md.GetCollection<DataClass.Medication>("Medication");

                //MongoCollection<DataClass.Patient_Documents> coll_PD = md.GetCollection<DataClass.Patient_Documents>("Patient_Documents");
                //MongoCollection<DataClass.PD_Progress_Note> coll_PD_PN = md.GetCollection<DataClass.PD_Progress_Note>("Patient_Documents");
                //MongoCollection<DataClass.PD_Treatment_Chart> coll_PD_TC = md.GetCollection<DataClass.PD_Treatment_Chart>("Patient_Documents");
                //MongoCollection<DataClass.PD_Admission_Note> coll_PD_AN = md.GetCollection<DataClass.PD_Admission_Note>("Patient_Documents");
                //MongoCollection<DataClass.PD_Emergency_Service_Record> coll_PD_ESR = md.GetCollection<DataClass.PD_Emergency_Service_Record>("Patient_Documents");
                //MongoCollection<DataClass.PD_Summary> coll_PD_SUM = md.GetCollection<DataClass.PD_Summary>("Patient_Documents");
                //MongoCollection<DataClass.PD_PreOperation_Check_List> coll_PD_PreOp = md.GetCollection<DataClass.PD_PreOperation_Check_List>("Patient_Documents");
                //MongoCollection<DataClass.PD_Anaesthetic_Record_Sheet> coll_PD_ARS = md.GetCollection<DataClass.PD_Anaesthetic_Record_Sheet>("Patient_Documents");
                //MongoCollection<DataClass.PD_Operation_Note> coll_PD_ON = md.GetCollection<DataClass.PD_Operation_Note>("Patient_Documents");
                //MongoCollection<DataClass.PD_Diabetes_Control_Chart> coll_PD_DCC = md.GetCollection<DataClass.PD_Diabetes_Control_Chart>("Patient_Documents");
                //MongoCollection<DataClass.Risk_Factors_Diseases> coll_RFD = md.GetCollection<DataClass.Risk_Factors_Diseases>("Risk_Factors_Diseases");
                //MongoCollection<DataClass.Disease> coll_D = md.GetCollection<DataClass.Disease>("Disease");

                //Fill_Tree();

                //var patients = from p in coll_Patient.AsQueryable<DataClass.Patient>()
                //               where p.PATIENTID == Convert.ToInt64(txtPatientID.Text)
                //               select p;

                //var Medication = from medication in coll_Medication.AsQueryable<DataClass.Medication>()
                //                 where medication.PatientID == Convert.ToInt64(txtPatientID.Text)
                //                 select medication;

                //var doctors = from d in coll_Doc.AsQueryable<DataClass.Doctor>()
                //              select d;

                //var doctorspecial = from doctspec in coll_DocSpec.AsQueryable<DataClass.Doctor_Special>()
                //                    select doctspec;

                //var doctorinitial = from doctinit in coll_DocInit.AsQueryable<DataClass.Doctor_Initial>()
                //                    select doctinit;

                //var cHis = from chis in coll_CHis.AsQueryable<DataClass.Consult_His>()
                //           where chis.PatientID == Convert.ToInt64(txtPatientID.Text)
                //           select chis;

                //var riskdiseases = from rfd in coll_RFD.AsQueryable<DataClass.Risk_Factors_Diseases>()
                //                   where rfd.PatientID == Convert.ToInt64(txtPatientID.Text)
                //                   select rfd;

                //string strDisease = "";

                //FlowDocument mcFlowDocHis = new FlowDocument();
                //foreach (var rdisease in riskdiseases)
                //{
                //    if (rdisease != null)
                //    {
                //        Paragraph paraHis = new Paragraph();
                //        strDisease = coll_D.FindAll().ToList().Where(y => y.DiseaseID == rdisease.DiseaseID).Single().Name;
                //        if (strDisease.Contains("(Specify)") == false)
                //            paraHis.Inlines.Add(new Run(strDisease));
                //        else
                //            paraHis.Inlines.Add(new Run(rdisease.OtherDesp));
                //        mcFlowDocHis.Blocks.Add(paraHis);
                //    }
                //}
                //txtHistory.Document = mcFlowDocHis;

                //foreach (var ptns in patients)
                //{
                //    count += 1;
                //    //var query1 = Query<DataClass.Category>.EQ(c => c._id, ptns.CategoryID);
                //    //DataClass.Category category = coll_Cat.FindOne(query1);


                //    //var query2 = Query<DataClass.Document>.EQ(d => d._id, ptns.DocID);
                //    //DataClass.Document document = coll_Allergy.FindOne(query2);
                //    lblSearchPatient.Content = ptns.PATIENT_NAME;
                //    //lblPatientRegNo.Text = txtUPregNo.Text + " / " + txtRegNo.Text;
                //    lblPatientRegNo.Text = txtRegNo.Text;
                //    lblPatientUCode.Text = "(" + txtUCode.Text + ")";

                //    lblGender.Content = ptns.SEX;

                //    if (ptns.SEX == "M")
                //    {
                //        imgPatientIcon.Source = new BitmapImage(new Uri("/EMR;component/Images/Common/Patient_Male.png", UriKind.Relative));
                //    }
                //    else
                //    {
                //        imgPatientIcon.Source = new BitmapImage(new Uri("/EMR;component/Images/Common/Patient_Female.png", UriKind.Relative));
                //    }

                //    lblAge.Content = ptns.AGE.ToString();
                //    lblAddress.Content = ptns.ADDRESS;
                //    //lblAddress.Content = ptns.Address;
                //    //((Consultation)Consultation).lblPatientName.Text = ptns.PatientName;
                //    //((Consultation)Consultation).lblGender.Text = ptns.Sex;
                //    //((Consultation)Consultation).lblAge.Text = ptns.Age.ToString();
                //    //((Consultation)Consultation).lblAddress.Text = ptns.Address;
                //}


                //foreach (var ptns2 in patients)
                //{
                //    count += 1;
                //    var query = Query<DataClass.Patient>.EQ(p => p.PATIENTID, Convert.ToInt64(FormSetting.IsNull(txtPatientID.Text, "0")));
                //    DataClass.Patient patient = coll_Patient.FindOne(query);

                //    var query2 = Query<DataClass.Doctor>.EQ(d => d.Doctor_ID, Convert.ToInt32(FormSetting.IsNull(ptns2.DOCTOR_ID, "0")));
                //    DataClass.Doctor doctor = coll_Doc.FindOne(query2);

                //    if (doctor != null)
                //    {
                //        var query3 = Query<DataClass.Doctor_Special>.EQ(doctspec => doctspec.Doctor_Special_ID, doctor.Doctor_Special_ID.ToString());
                //        DataClass.Doctor_Special doctspeci = coll_DocSpec.FindOne(query3);

                //        var qInit = Query<DataClass.Doctor_Initial>.EQ(doctInit => doctInit.Doctor_initial_id, doctor.Doctor_initial_id.ToString());
                //        DataClass.Doctor_Initial docInit = coll_DocInit.FindOne(qInit);


                //        //var query4 = Query<DataClass.Diagnosis>.EQ(dia => dia.Diagnosis_ID, ptns2.DiagnosisID);
                //        //DataClass.Diagnosis diagnosis = coll_Diagnosis.FindOne(query4);

                //        if (doctor != null)
                //        {
                //            lblDoctorName.Content = FormSetting.IsNull(docInit.Doctor_initial_name + " " + doctor.Doctor_Name, "");
                //            lblECDoctorName.Content = FormSetting.IsNull(docInit.Doctor_initial_name + " " + doctor.Doctor_Name, "");
                //        }
                //        if (doctspeci != null)
                //        {
                //            lblDocSpec.Content = doctspeci.Doctor_Special_Name;
                //            lblECDocSpec.Content = doctspeci.Doctor_Special_Name;
                //        }
                //    }

                //    //FlowDocument mcFlowDoc1 = new FlowDocument();
                //    //Paragraph para1 = new Paragraph();
                //    //para1.Inlines.Add(new Run(diagnosis.Diagnosis_Name));
                //    //mcFlowDoc1.Blocks.Add(para1);
                //    //// Set contents  
                //    //txtDiagnosis.Document = mcFlowDoc1;

                //    //FlowDocument mcFlowDoc2 = new FlowDocument();
                //    //Paragraph para2 = new Paragraph();
                //    //para2.Inlines.Add(new Run(ptns2.Treatment));
                //    //mcFlowDoc2.Blocks.Add(para2);
                //    //// Set contents  
                //    //txtTreatment.Document = mcFlowDoc2;
                //    //((Consultation)Consultation).lblDoctorName.Text = doctor.Doctor_Name;
                //    //((Consultation)Consultation).lblDocSpec.Text = doctspeci.Doctor_Special_Name;                    

                //}

                //    MongoCollection<DataClass.Patient_Infection> coll_PI = md.GetCollection<DataClass.Patient_Infection>("Patient_Infection");
                //    MongoCollection<DataClass.Infection> coll_I = md.GetCollection<DataClass.Infection>("Infection");

                //    var vPi = from pi in coll_PI.AsQueryable<DataClass.Patient_Infection>()
                //              where pi.PatientID == Convert.ToInt64(FormSetting.IsNull(txtPatientID.Text, "0"))
                //              select pi;

                //    string strInfection = "";

                //    foreach (var rPi in vPi)
                //    {
                //        if (rPi != null)
                //        {
                //            if (strInfection == "")
                //                strInfection = coll_I.FindAll().ToList().Where(y => y.InfectionID == rPi.InfectionID).Single().Name;
                //            else
                //                strInfection += "," + coll_I.FindAll().ToList().Where(y => y.InfectionID == rPi.InfectionID).Single().Name;
                //        }
                //    }
                //    lblInfections.Content = "Infections:(" + strInfection + ")";

                //    MongoCollection<DataClass.Patient_Allergy> _allergies = md.GetCollection<Patient_Allergy>("Patient_Allergy");
                //    BindingList<DataClass.Patient_Allergy> blPA = new BindingList<Patient_Allergy>(_allergies.FindAll().Where(y => y.PatientID == Convert.ToInt64(txtPatientID.Text)).ToList());
                //    blPA.RaiseListChangedEvents = true;

                //    if (blPA.Count() > 0)
                //    {
                //        Binding bind = new Binding();
                //        dgvAllergies.DataContext = blPA;
                //        dgvAllergies.SetBinding(DataGrid.ItemsSourceProperty, bind);
                //    }
                //    blPA.ResetBindings();

                //    //FlowDocument mcFlowDoc3 = new FlowDocument();
                //    //Paragraph para3 = new Paragraph();

                //    //foreach (var ptns3 in historys)
                //    //{
                //    //    count += 1;
                //    //    var query5 = Query<DataClass.History>.EQ(his => his.HistoryID, ptns3.HistoryID);
                //    //    DataClass.History history = coll_His.FindOne(query5);

                //    //    para3.Inlines.Add(new Run(history.Name));
                //    //    mcFlowDoc3.Blocks.Add(para3);                    
                //    //}
                //    //// Set contents  
                //    //txtHistory.Document = mcFlowDoc3;

                //    //foreach (var ptns4 in vitals)
                //    //{
                //    //    var query6 = Query<DataClass.Vitals>.EQ(v => v.AdmissionID, ptns4.AdmissionID);
                //    //    DataClass.Vitals vital = coll_Vitals.FindOne(query6);
                //    //    lblPulseData.Content = Convert.ToString(vital.Pulse);
                //    //    lblTemData.Content = Convert.ToString(vital.Temperature);
                //    //    lblPRData.Content = Convert.ToString(vital.Respiratory_rate);
                //    //    lblBloodData1.Content = Convert.ToString(vital.Systolic_blood_pressure);
                //    //    lblBloodData2.Content = Convert.ToString(vital.Diastolic_blood_pressure);
                //    //    lblHeightData.Content = Convert.ToString(vital.Height);
                //    //    lblWeightData.Content = Convert.ToString(vital.Weight);


                //    //}
                //    //foreach (var ptns5 in Medication)
                //    //{
                //    //    var query7 = Query<DataClass.Patient>.EQ(p => p.ADMISSION_ID, ptns5.AdmissionID);
                //    //    DataClass.Patient patient = coll_Patient.FindOne(query7);
                //    //    var query8 = Query<DataClass.Medicine>.EQ(me => me.Medicine_ID, ptns5.MedicineID.ToString());
                //    //    DataClass.Medicine medicine = coll_Medicine.FindOne(query8);

                //    //    List<DataClass.Medication> m = new List<DataClass.Medication>();
                //    //    foreach (DataClass.Medication item in Medication)
                //    //    {
                //    //        m.Add(new DataClass.Medication() { MedicineID = item.MedicineID, bd = item.bd, od = item.od, NumOfDay = item.NumOfDay });
                //    //    }
                //    //    //dataGridMedi.DataSource = v.ToList();
                //    //    dataGridMedication.ItemsSource = m.ToList();
                //    //    dataGridMedication.Columns[0].Visibility = Visibility.Collapsed; // _id
                //    //    dataGridMedication.Columns[1].Visibility = Visibility.Collapsed; // MedicationID

                //    //    dataGridMedication.Columns[6].Visibility = Visibility.Collapsed; // AdmissionID
                //    //    dataGridMedication.Columns[7].Visibility = Visibility.Collapsed; // Date
                //    //}

                //    //Medication
                //    MongoCollection<DataClass.Medication> coll_Med = md.GetCollection<DataClass.Medication>("Medication");
                //    var queryMed = Query<DataClass.Medication>.EQ(p => p.PatientID, Convert.ToInt64(txtPatientID.Text));
                //    //var queryMed = Query.And(Query<DataClass.Medication>.EQ(p => p.PatientID, Convert.ToInt64(FormSetting.IsNull(txtPatientID.Text, "0"))), Query<DataClass.Medication>.EQ(p => p.ConsultID, Convert.ToInt64(FormSetting.IsNull(txtConsultID.Text, "0"))));
                //    BindingList<DataClass.Medication> blMed = new BindingList<Medication>(coll_Med.Find(queryMed).ToList());
                //    blMed.RaiseListChangedEvents = true;

                //    //if (blMed.Count() > 0)
                //    //{
                //    Binding bindMed = new Binding();
                //    dataGridMedication.DataContext = blMed;
                //    dataGridMedication.SetBinding(DataGrid.ItemsSourceProperty, bindMed);
                //    //}
                //    //blMed.ResetBindings();
                //}

                //else
                //{
                //    MessageBox.Show("Text Box Is Empty");
                //}
            }

        }





    }
}
