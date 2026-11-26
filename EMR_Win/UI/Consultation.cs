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
    public partial class Consultation : Form
    {
        DataTable dtConsultTmp;
        BindingSource bsConsultTmp;

        DataTable dtMedicationTmp;
        BindingSource bsMedicationTmp;

        DataTable dtAllergies;
        BindingSource bsAllergies;

        DataTable dtVaccination;
        BindingSource bsVaccination;
        DateTimePicker dtpVaccinationGrid;
        private bool _isSettingVaccinDate = false;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_KEYDOWN = 0x0100;

        private int _vaccinRowIndex = -1;
        private int _vaccinColIndex = -1;
        private bool _cancelVaccinDate = false;

        private bool _isCalendarOpen = false;

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                //gradientPanel1.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                //panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                //panelTop.Angle = 90f;

                //// panelBody
                //panelBody.Color1 = Color.Azure;
                //panelBody.Color2 = Color.CadetBlue;
                //panelBody.Angle = 90f;

                // gPanelTop
                gradientHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gradientHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gradientHeader.Angle = 90f;

                // gPanelInfo
                gradientPanel2.Color1 = Color.Azure;
                gradientPanel2.Color2 = Color.CadetBlue;
                gradientPanel2.Angle = 90f;

                gradientPanel3.Color1 = Color.Azure;
                gradientPanel3.Color2 = Color.CadetBlue;
                gradientPanel3.Angle = 90f;

                gradientPanelLabResult.Color1 = Color.Azure;
                gradientPanelLabResult.Color2 = Color.CadetBlue;
                gradientPanelLabResult.Angle = 90f;

                gradientPanelInvest.Color1 = Color.Azure;
                gradientPanelInvest.Color2 = Color.CadetBlue;
                gradientPanelInvest.Angle = 90f;

                gradientPanelDoc.Color1 = Color.Azure;
                gradientPanelDoc.Color2 = Color.CadetBlue;
                gradientPanelDoc.Angle = 90f;

                gradientPanelMedication.Color1 = Color.Azure;
                gradientPanelMedication.Color2 = Color.CadetBlue;
                gradientPanelMedication.Angle = 90f;

                //gPanelHistory.Color1 = Color.Azure;
                //gPanelHistory.Color2 = Color.CadetBlue;
                //gPanelHistory.Angle = 90f;

                //gPanelRelative.Color1 = Color.Azure;
                //gPanelRelative.Color2 = Color.CadetBlue;
                //gPanelRelative.Angle = 90f;

                //gPanelLifeStyle.Color1 = Color.Azure;
                //gPanelLifeStyle.Color2 = Color.CadetBlue;
                //gPanelLifeStyle.Angle = 90f;

                //gPanelAllergy.Color1 = Color.Azure;
                //gPanelAllergy.Color2 = Color.CadetBlue;
                //gPanelAllergy.Angle = 90f;

                //gPanelInfection.Color1 = Color.Azure;
                //gPanelInfection.Color2 = Color.CadetBlue;
                //gPanelInfection.Angle = 90f;

                //gPanelVaccination.Color1 = Color.Azure;
                //gPanelVaccination.Color2 = Color.CadetBlue;
                //gPanelVaccination.Angle = 90f;

                //gPanelDocument.Color1 = Color.Azure;
                //gPanelDocument.Color2 = Color.CadetBlue;
                //gPanelDocument.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        public Consultation()
        {
            InitializeComponent();
            Customize_Theme();

            this.txtHeight.TextChanged += txtHeight_TextChanged;
            this.txtWeight.TextChanged += txtWeight_TextChanged;
            this.cmbDoctor.SelectedIndexChanged += cmbDoctor_SelectedIndexChanged;

            //this.btnAllergiesAdd.Click += btnAllergiesAdd_Click;
            //this.btnRemoveAllergies.Click += btnRemoveAllergies_Click;
            //this.dataGridAllergies.CellDoubleClick += dataGridAllergies_CellDoubleClick;

        }

        private void Consultation_Load(object sender, EventArgs e)
        {
            Default_Load();
            Bind_Data();
            Search_Patient_Info();
            Search_Visit_Info();
        }

        private void Default_Load()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();

            UtilitySql.FillCombo(this.cmbDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cmbConsType, "ConsultType", "Name", "Select ConsultType,Name From Consult_Type Order By Name");
            UtilitySql.FillCombo(this.cboPatientType, "PatientType", "Name", "Select PatientType,Name From Patient_Type Order By Name");

            dtConsultTmp = UtilitySql.GetDataTable("Select * From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsConsultTmp = new BindingSource();
            bsConsultTmp.DataSource = dtConsultTmp;

            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsMedicationTmp = new BindingSource();
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvMedication.DataSource = bsMedicationTmp;


            //this.dgvTxtAdmissionID.DataPropertyName = "AdmissionID";
            //this.dgvTxtPAllergyID.DataPropertyName = "PAllergyID";
            //this.dgvAllergyID.DataPropertyName = "AllergyID";
            //this.dgvTxtAllergy.DataPropertyName = "Allergy";
            //this.dgvTxtReaction.DataPropertyName = "Reaction";
            //this.dgvCboSeverity.DataPropertyName = "Severity";
            //this.dgvTxtRemark.DataPropertyName = "Remark";
            //this.dgvTxtEntryDate.DataPropertyName = "EntryDate";
            //this.dgvTxtEntryUser.DataPropertyName = "EntryUser";
            this.dataGridAllergies.AutoGenerateColumns = false;

            bsAllergies = new BindingSource();


            Load_Allergies();
            Init_Vaccination_Grid();

            Fill_Tree();
        }

        private void Init_Vaccination_Grid()
        {
            this.dgvVaccination.AutoGenerateColumns = false;
            this.dgvVaccineTxtAppDateTime.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.dgvVaccineTxtVaccinationDateTime.DefaultCellStyle.Format = "dd/MM/yyyy";

            this.dgvVaccineTxtAppDateTime.ReadOnly = true;
            this.dgvVaccineTxtVaccinationDateTime.ReadOnly = true;

            dtpVaccinationGrid = new DateTimePicker();
            dtpVaccinationGrid.Format = DateTimePickerFormat.Custom;
            dtpVaccinationGrid.CustomFormat = "dd/MM/yyyy";
            dtpVaccinationGrid.Font = new Font("Pyidaungsu", 9.5F);
            dtpVaccinationGrid.Visible = false;

            dtpVaccinationGrid.ValueChanged += dtpVaccinationGrid_ValueChanged;
            dtpVaccinationGrid.CloseUp += dtpVaccinationGrid_CloseUp;
            dtpVaccinationGrid.Leave += (s, e) => dtpVaccinationGrid.Visible = false;
            dtpVaccinationGrid.KeyDown += dtpVaccinationGrid_KeyDown;

            this.dgvVaccination.Controls.Add(dtpVaccinationGrid);

            this.dgvVaccination.CellMouseDown += dgvVaccination_CellMouseDown;
            this.dgvVaccination.Scroll += (s, e) => dtpVaccinationGrid.Visible = false;
            this.dgvVaccination.ColumnWidthChanged += (s, e) => dtpVaccinationGrid.Visible = false;
            this.dgvVaccination.DataError += (s, e) => { e.ThrowException = false; };

            bsVaccination = new BindingSource();
            Load_Vaccination();
        }

        private void Load_Vaccination()
        {
            dtVaccination = UtilitySql.GetDataTable(
                "Select * From Vaccination Where PatientID=" + UtilitySystem.Sys_PatientID + " And isnull(Deleted,0)=0 Order By AutoID",
                fillOptions.normal);
            bsVaccination.DataSource = dtVaccination;
            this.dgvVaccination.DataSource = bsVaccination;
        }

        private bool IsVaccinationDateColumn(int columnIndex)
        {
            if (columnIndex < 0 || columnIndex >= this.dgvVaccination.Columns.Count) return false;
            string colName = this.dgvVaccination.Columns[columnIndex].Name;
            return colName == "dgvVaccineTxtAppDateTime" || colName == "dgvVaccineTxtVaccinationDateTime";
        }

        private void Load_Allergies()
        {
            string sql =
                "Select pa.*, ISNULL(s.SeverityName, '') As SeverityName " +
                "From Patient_Allergy pa " +
                "Left Join Severity s On pa.SeverityID = s.SeverityID " +
                "Where pa.PatientID=" + UtilitySystem.Sys_PatientID + " And isnull(pa.Deleted,0)=0";

            dtAllergies = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsAllergies.DataSource = dtAllergies;
            this.dataGridAllergies.DataSource = bsAllergies;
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

        private void Reload_Data()
        {
            dtConsultTmp = UtilitySql.GetDataTable("Select * From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsConsultTmp.DataSource = dtConsultTmp;
            bsConsultTmp.ResetBindings(false);

            if (dtConsultTmp.Rows.Count > 0)
            {
                this.txtConsultID.Text = dtConsultTmp.Rows[0]["ConsultID"].ToString();
                UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);
            }

            dtMedicationTmp = UtilitySql.GetDataTable("Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsMedicationTmp.DataSource = dtMedicationTmp;
            dgvMedication.DataSource = bsMedicationTmp;

            Fill_Tree();
        }

        private void Calculate_BMI()
        {
            if (double.TryParse(this.txtHeight.Text.Trim(), out double heightCm) &&
                double.TryParse(this.txtWeight.Text.Trim(), out double weightKg) &&
                heightCm > 0 && weightKg > 0)
            {
                double heightM = heightCm / 100.0;
                double bmi = Math.Round(weightKg / (heightM * heightM), 2);

                this.txtBMI.Text = bmi.ToString("0.00");

                
                if (bmi < 18.5)
                {
                    this.txtCondition.Text = "Underweight";
                }
                else if (bmi < 25.0)
                {
                    this.txtCondition.Text = "Normal";
                }
                else if (bmi < 30.0)
                {
                    this.txtCondition.Text = "Overweight";
                }
                else
                {
                    this.txtCondition.Text = "Obese";
                }
            }
            else
            {
                this.txtBMI.Text = "";
                this.txtCondition.Text = "";
            }

            
            if (this.txtBMI.DataBindings["Text"] != null)
            {
                this.txtBMI.DataBindings["Text"].WriteValue();
            }

            if (this.txtCondition.DataBindings["Text"] != null)
            {
                this.txtCondition.DataBindings["Text"].WriteValue();
            }
        }

        private void Bind_Data()
        {
            this.txtConsultID.DataBindings.Add("Text", bsConsultTmp, "ConsultID", true);
            this.txtConsultNo.DataBindings.Add("Text", bsConsultTmp, "ConsultNo", true);

            this.cmbConsType.DataBindings.Add("SelectedValue", bsConsultTmp, "ConsultType", true);
            this.cboPatientType.DataBindings.Add("SelectedValue", bsConsultTmp, "PatientType", true);

            this.cmbDoctor.DataBindings.Add("SelectedValue", bsConsultTmp, "DoctorID", true);

            // Vitals
            this.dtNDate.DataBindings.Add("Value", bsConsultTmp, "VitalsDate", true);
            this.dtNTime.DataBindings.Add("Value", bsConsultTmp, "VitalsTime", true);
            this.txtPulse.DataBindings.Add("Text", bsConsultTmp, "PulseMin", true);
            this.txtTemperature.DataBindings.Add("Text", bsConsultTmp, "Temperature", true);
            this.txtRespiratoryRate.DataBindings.Add("Text", bsConsultTmp, "Respiratory_Rate", true);
            this.txtBloodOxy.DataBindings.Add("Text", bsConsultTmp, "Blood_Oxygen_Substration", true);
            this.txtRBS.DataBindings.Add("Text", bsConsultTmp, "RBS", true);
            this.txtHeight.DataBindings.Add("Text", bsConsultTmp, "Height", true);
            this.txtWeight.DataBindings.Add("Text", bsConsultTmp, "Weight", true);
            this.txtBMI.DataBindings.Add("Text", bsConsultTmp, "BMI", true);
            this.txtCondition.DataBindings.Add("Text", bsConsultTmp, "Condition", true);
            this.txtSystolic.DataBindings.Add("Text", bsConsultTmp, "Systolic_blood_pressure", true);
            this.txtDiastolic.DataBindings.Add("Text", bsConsultTmp, "Diastolic_blood_pressure", true);
            this.txtGCS.DataBindings.Add("Text", bsConsultTmp, "GCS", true);

            //Consult
            this.dtpConsultDate.DataBindings.Add("Value", bsConsultTmp, "CDate", true);
            this.dtpConsultTime.DataBindings.Add("Value", bsConsultTmp, "CTime", true);
            this.richTextBoxComplaint.DataBindings.Add("Text", bsConsultTmp, "Complaint", true);
            this.richTextBoxHOPI.DataBindings.Add("Text", bsConsultTmp, "HOPI", true);
            this.richTextBoxPhyExam.DataBindings.Add("Text", bsConsultTmp, "Physical_Exam", true);
            this.richTextBoxDiagnosis.DataBindings.Add("Text", bsConsultTmp, "Diagnosis", true);
            this.richTextBoxFollowUp.DataBindings.Add("Text", bsConsultTmp, "Note", true);

            //Investigation
            this.richTextBoxInvestigation.DataBindings.Add("Text", bsConsultTmp, "Investigation", true);

            //Medication
            this.dtVisitDate.DataBindings.Add("Value", bsConsultTmp, "TreatmentDate", true);
            this.dtAppointmentDate.DataBindings.Add("Value", bsConsultTmp, "AppointmentDate", true);
            this.richTextBoxTreatment.DataBindings.Add("Text", bsConsultTmp, "Treatment", true);
            this.richTextBoxSpecial.DataBindings.Add("Text", bsConsultTmp, "Instruction", true);
            this.richTextBoxRefer.DataBindings.Add("Text", bsConsultTmp, "ReferTo", true);
        }

        private void Search_Patient_Info()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();
            this.lblName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblRegNo.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblAge.Text = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblUniqueCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + this.txtPatientID.Text);
        }

        private void Search_Visit_Info()
        {
            this.txtConsultID.Text = UtilitySystem.Sys_ConsultID.ToString();
            this.txtConsultNo.Text = UtilitySql.fExecSql("Select ConsultNo From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Vitals
            string strVDate = UtilitySql.fExecSql("Select VitalsDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strVTime = UtilitySql.fExecSql("Select VitalsTime From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strVDate = strVDate != "" ? strVDate : DateTime.Today.ToString("dd/MM/yyyy");
            strVTime = strVTime != "" ? strVTime : DateTime.Now.ToString("dd/MM/yyyy hh:mm");
            this.dtNDate.Value = Convert.ToDateTime(strVDate);
            this.dtNTime.Value = Convert.ToDateTime(strVTime);
            this.txtPulse.Text = UtilitySql.fExecSql("Select PulseMin From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtTemperature.Text = UtilitySql.fExecSql("Select Temperature From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtRespiratoryRate.Text = UtilitySql.fExecSql("Select Respiratory_Rate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtBloodOxy.Text = UtilitySql.fExecSql("Select Blood_Oxygen_Substration From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtRBS.Text = UtilitySql.fExecSql("Select RBS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtHeight.Text = UtilitySql.fExecSql("Select Height From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtWeight.Text = UtilitySql.fExecSql("Select Weight From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtBMI.Text = UtilitySql.fExecSql("Select BMI From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtCondition.Text = UtilitySql.fExecSql("Select Condition From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtSystolic.Text = UtilitySql.fExecSql("Select Systolic_blood_pressure From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtDiastolic.Text = UtilitySql.fExecSql("Select Diastolic_blood_pressure From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtGCS.Text = UtilitySql.fExecSql("Select GCS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            //Consult
            string strCDate = UtilitySql.fExecSql("Select CDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strCTime = UtilitySql.fExecSql("Select CTime From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strCDate = strCDate != "" ? strCDate : DateTime.Today.ToString("dd/MM/yyyy");
            strCTime = strCTime != "" ? strCTime : DateTime.Now.ToString("dd/MM/yyyy hh:mm");
            this.dtpConsultDate.Value = Convert.ToDateTime(strCDate);
            this.dtpConsultTime.Value = Convert.ToDateTime(strCTime);
            this.richTextBoxComplaint.Text = UtilitySql.fExecSql("Select Complaint From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxHOPI.Text = UtilitySql.fExecSql("Select HOPI From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxPhyExam.Text = UtilitySql.fExecSql("Select Physical_Exam From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxDiagnosis.Text = UtilitySql.fExecSql("Select Diagnosis From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxFollowUp.Text = UtilitySql.fExecSql("Select Note From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            //Investigation
            this.richTextBoxInvestigation.Text = UtilitySql.fExecSql("Select Investigation From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            //Medication
            string strTDate = UtilitySql.fExecSql("Select TreatmentDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strADate = UtilitySql.fExecSql("Select AppointmentDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strTDate = strTDate != "" ? strTDate : DateTime.Today.ToString("dd/MM/yyyy");
            strADate = strADate != "" ? strADate : DateTime.Today.ToString("dd/MM/yyyy");
            this.dtVisitDate.Value = Convert.ToDateTime(strTDate);
            this.dtAppointmentDate.Value = Convert.ToDateTime(strADate);
            this.richTextBoxTreatment.Text = UtilitySql.fExecSql("Select Treatment From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxSpecial.Text = UtilitySql.fExecSql("Select Instruction From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxRefer.Text = UtilitySql.fExecSql("Select ReferTo From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if ((bsConsultTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;

            Object[] param = { "ConsultID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(
                "Insert Into Consult_Tmp (ConsultID, ConsultNo, TreatmentDate, AppointmentDate, VitalsDate, VitalsTime, CDate, CTime, PatientID, UserID, Updated) " +
                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();

            
            this.cmbDoctor.SelectedIndex = -1;
            this.cmbConsType.SelectedIndex = -1;
            this.cboPatientType.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnSave, new Point(0, btnSave.Height));
        }

        private void Save_Entry()
        {
            try
            {
                bsConsultTmp.EndEdit();

                if (dtConsultTmp.Rows.Count > 0)
                {
                    this.txtConsultID.Text = dtConsultTmp.Rows[0]["ConsultID"].ToString();
                }

                UtilitySql.SaveData("SELECT * FROM Consult_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtConsultTmp);

                bsMedicationTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM Medication_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtMedicationTmp);

                //bsAllergies.EndEdit();
                //UtilitySql.SaveData("SELECT * FROM Patient_Allergy WHERE PatientID = " + UtilitySystem.Sys_PatientID, dtAllergies);

                Save_Vaccination();

                UtilitySql.AppendProcedure("Consult_Confirm", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this visit/consult?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Consult Where ConsultID=" + this.txtConsultID.Text);
                UtilitySql.ExecSql("Delete From Medication Where ConsultID=" + this.txtConsultID.Text);

                int vNewID = 0;

                Object[] param = { "ConsultID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
                vNewID = Int32.Parse(param[1].ToString());

                UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Consult_Tmp (ConsultID, ConsultNo, CDate, CTime, PatientID, UserID, Updated) " +
                                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

                Reload_Data();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frm = new Consult_Browser();
            frm.ShowDialog();
            if (!UtilitySystem.ChkSkip)
            {
                UtilitySql.AppendProcedure("Consult_EditInsert", UtilitySystem.Sys_SelectedConsultID, UtilitySystem.Sys_UserID);
                Reload_Data();
                UtilitySystem.ChkSkip = true;
            }
        }

        private void ctxMenuOptions_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            // Get the exact text of the clicked option
            string selectedText = e.ClickedItem.Text;

            // Use a switch statement to run different code for each option
            switch (selectedText)
            {
                case "Save":
                    Save_Entry();
                    break;

                case "Save && Close":
                    Save_Entry();
                    this.Close();
                    break;

                case "Close":
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void panelLabResult_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvLabTestResult_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDocScan_Click(object sender, EventArgs e)
        {
            Form frmPopup = new frmImage();
            frmPopup.ShowDialog();
        }

        private void txtHeight_TextChanged(object sender, EventArgs e)
        {
            Calculate_BMI();
        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            Calculate_BMI();
        }

        private void btnGCS_Click(object sender, EventArgs e)
        {
            using (frmGCS frm = new frmGCS())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    
                    this.txtGCS.Text = frm.GcsScore.ToString();

                    
                    if (this.txtGCS.DataBindings["Text"] != null)
                    {
                        this.txtGCS.DataBindings["Text"].WriteValue();
                    }
                }
            }
        }

        private void cmbDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Show_Doctor_Spec();
        }

        private void Show_Doctor_Spec()
        {
            
            if (this.cmbDoctor.SelectedValue == null || this.cmbDoctor.SelectedValue is DataRowView)
            {
                this.lblSpec.Text = "";
                return;
            }

            if (int.TryParse(this.cmbDoctor.SelectedValue.ToString(), out int doctorID))
            {
                string spec = UtilitySql.fExecSql(
                    "Select ISNULL(ds.Doctor_Special_Name, '') " +
                    "From Person p " +
                    "Left Join Doctor_Special ds On p.Doctor_Special_ID = ds.Doctor_Special_ID " +
                    "Where p.Person_ID=" + doctorID);

                this.lblSpec.Text = spec;
            }
            else
            {
                this.lblSpec.Text = "";
            }
        }

        private void btnAllergiesAdd_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(this.txtPatientID.Text)
                ? UtilitySystem.Sys_PatientID
                : Convert.ToInt32(this.txtPatientID.Text);

            using (Registration_Allergies frm = new Registration_Allergies())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_Allergies();
                }
            }
        }

        private void btnRemoveAllergies_Click(object sender, EventArgs e)
        {
            if (this.dataGridAllergies.CurrentRow == null) return;

            string strAllergyID = this.dataGridAllergies.CurrentRow.Cells["dgvAllergyID"].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(strAllergyID)) return;

            if (MessageBox.Show("Are you sure to delete this allergy?", UtilitySystem.Msg_Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                int patientID = UtilitySystem.Sys_PatientID;
                int userID = UtilitySystem.Sys_UserID;

                UtilitySql.ExecSql(
                    "Update Patient_Allergy Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                    " Where PatientID=" + patientID + " And AllergyID=" + strAllergyID);

                UtilitySql.ExecSql(
                    "Update Patient_Allergy_Detail Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                    " Where PatientID=" + patientID + " And AllergyID=" + strAllergyID);

                Load_Allergies();
            }
        }

        private void dataGridAllergies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dataGridAllergies.Rows[e.RowIndex].IsNewRow) return;

            string strAllergyID = this.dataGridAllergies.Rows[e.RowIndex].Cells["dgvAllergyID"].Value?.ToString() ?? "";
            if (!int.TryParse(strAllergyID, out int allergyID) || allergyID <= 0) return;

            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(this.txtPatientID.Text)
                ? UtilitySystem.Sys_PatientID
                : Convert.ToInt32(this.txtPatientID.Text);

            using (Registration_Allergies frm = new Registration_Allergies(allergyID))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_Allergies();
                }
            }
        }

        private void btnEditInfection_Click(object sender, EventArgs e)
        {

        }



        private void dgvVaccination_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (e.RowIndex < 0 || !IsVaccinationDateColumn(e.ColumnIndex))
            {
                dtpVaccinationGrid.Visible = false;
                return;
            }

            this.dgvVaccination.EndEdit();
            bsVaccination.EndEdit();

            if (e.RowIndex >= this.dgvVaccination.Rows.Count) return;

            _vaccinRowIndex = e.RowIndex;
            _vaccinColIndex = e.ColumnIndex;
            _cancelVaccinDate = false;
            _isCalendarOpen = false;

            this.dgvVaccination.CurrentCell = this.dgvVaccination.Rows[e.RowIndex].Cells[e.ColumnIndex];

            Rectangle rect = this.dgvVaccination.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            dtpVaccinationGrid.Bounds = rect;

            _isSettingVaccinDate = true;
            object cellVal = this.dgvVaccination.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (cellVal != null && cellVal != DBNull.Value && DateTime.TryParse(cellVal.ToString(), out DateTime parsedDate))
            {
                dtpVaccinationGrid.Value = parsedDate;
            }
            else
            {
                dtpVaccinationGrid.Value = DateTime.Today;
            }
            _isSettingVaccinDate = false;

            this.BeginInvoke(new Action(() =>
            {
                if (_vaccinRowIndex < 0 || _vaccinColIndex < 0) return;

                dtpVaccinationGrid.Visible = true;
                dtpVaccinationGrid.Focus();
                PostMessage(dtpVaccinationGrid.Handle, WM_KEYDOWN, (IntPtr)Keys.F4, IntPtr.Zero);
            }));
        }

        private void Apply_Vaccination_Date()
        {
            if (_cancelVaccinDate || _vaccinRowIndex < 0 || _vaccinColIndex < 0) return;
            if (_vaccinRowIndex >= this.dgvVaccination.Rows.Count) return;

            string dataProp = this.dgvVaccination.Columns[_vaccinColIndex].DataPropertyName;
            DateTime picked = dtpVaccinationGrid.Value.Date;

            object valueToSet = (dtVaccination != null && dtVaccination.Columns.Contains(dataProp) &&
                                 dtVaccination.Columns[dataProp].DataType == typeof(DateTime))
                ? (object)picked
                : picked.ToString("dd/MM/yyyy");

            if (this.dgvVaccination.Rows[_vaccinRowIndex].IsNewRow)
            {
                bsVaccination.CancelEdit();
                DataRowView drv = (DataRowView)bsVaccination.AddNew();
                drv["PatientID"] = UtilitySystem.Sys_PatientID;
                drv["Deleted"] = false;
                drv[dataProp] = valueToSet;
                bsVaccination.EndEdit();

                int newIndex = bsVaccination.IndexOf(drv);
                if (newIndex >= 0) _vaccinRowIndex = newIndex;
            }
            else if (this.dgvVaccination.Rows[_vaccinRowIndex].DataBoundItem is DataRowView drv)
            {
                drv[dataProp] = valueToSet;
                bsVaccination.EndEdit();
            }

            if (_vaccinRowIndex >= 0 && _vaccinRowIndex < this.dgvVaccination.Rows.Count)
            {
                this.dgvVaccination.CurrentCell = this.dgvVaccination.Rows[_vaccinRowIndex].Cells[_vaccinColIndex];
            }
            this.dgvVaccination.Refresh();
        }

        private void dtpVaccinationGrid_ValueChanged(object sender, EventArgs e)
        {
            // Calendar ပွင့်နေတုန်း လပြောင်းရွေးနေရင် ကြိုမထည့်သေးဘဲ CloseUp မှ တစ်ခါတည်း ထည့်ခြင်း
            if (_isSettingVaccinDate || _isCalendarOpen) return;
            Apply_Vaccination_Date();
        }

        private void dtpVaccinationGrid_CloseUp(object sender, EventArgs e)
        {
            _isCalendarOpen = false;
            if (!_cancelVaccinDate)
            {
                Apply_Vaccination_Date();
            }
            dtpVaccinationGrid.Visible = false;
        }

        private void dtpVaccinationGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Apply_Vaccination_Date();
                dtpVaccinationGrid.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _cancelVaccinDate = true;
                dtpVaccinationGrid.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void Save_Vaccination()
        {
            if (dtpVaccinationGrid != null) dtpVaccinationGrid.Visible = false;

            this.dgvVaccination.EndEdit();
            bsVaccination.EndEdit();

            int patientID = UtilitySystem.Sys_PatientID;
            string regNo = UtilitySql.fExecSql("Select isnull(RegNo,'') From Patient Where PatientID=" + patientID);
            string uCode = UtilitySql.fExecSql("Select isnull(UCode,'') From Patient Where PatientID=" + patientID);
            string strAdm = UtilitySql.fExecSql("Select isnull(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
            int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

            for (int i = dtVaccination.Rows.Count - 1; i >= 0; i--)
            {
                DataRow row = dtVaccination.Rows[i];
                if (row.RowState == DataRowState.Deleted) continue;

                bool isEmpty =
                    string.IsNullOrWhiteSpace(row["VaccinationName"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["VaccineName"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["Vaccinator"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["VaccinationSite"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["Remark"]?.ToString()) &&
                    (row["AppointmentDateTime"] == DBNull.Value || string.IsNullOrWhiteSpace(row["AppointmentDateTime"].ToString())) &&
                    (row["VaccinationDateTime"] == DBNull.Value || string.IsNullOrWhiteSpace(row["VaccinationDateTime"].ToString()));

                if (isEmpty)
                {
                    row.Delete();
                    continue;
                }

                if (row["PatientID"] == DBNull.Value) row["PatientID"] = patientID;
                if (row["RegNo"] == DBNull.Value) row["RegNo"] = regNo;
                if (row["UCode"] == DBNull.Value) row["UCode"] = uCode;
                if (row["AdmissionID"] == DBNull.Value) row["AdmissionID"] = admissionID;
                if (row["VaccinationID"] == DBNull.Value) row["VaccinationID"] = 0;
                if (row["Deleted"] == DBNull.Value) row["Deleted"] = false;
            }

            UtilitySql.SaveData(
                "SELECT * FROM Vaccination WHERE PatientID = " + patientID + " AND isnull(Deleted,0)=0",
                dtVaccination);

            Load_Vaccination();
        }

        private void btnRemoveVaccin_Click(object sender, EventArgs e)
        {
            if (dtpVaccinationGrid != null) dtpVaccinationGrid.Visible = false;
            if (this.dgvVaccination.CurrentRow == null || this.dgvVaccination.CurrentRow.IsNewRow) return;

            if (MessageBox.Show("Are you sure to delete this vaccination?", UtilitySystem.Msg_Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            if (this.dgvVaccination.CurrentRow.DataBoundItem is DataRowView drv)
            {
                if (drv["AutoID"] != DBNull.Value && Convert.ToInt32(drv["AutoID"]) > 0)
                {
                    int autoID = Convert.ToInt32(drv["AutoID"]);
                    UtilitySql.ExecSql(
                        "Update Vaccination Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + UtilitySystem.Sys_UserID +
                        " Where AutoID=" + autoID);

                    drv.Row.Delete();
                    drv.Row.AcceptChanges();
                }
                else
                {
                    bsVaccination.RemoveCurrent();
                }
            }
        }

       
    }
}
