using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class frmMedicationEntry : Form
    {
        private readonly int _patientID;
        private readonly int _consultID;

        private DataTable dtMedication;
        private BindingSource bsMedication;

        public frmMedicationEntry()
            : this(UtilitySystem.Sys_PatientID, UtilitySystem.Sys_ConsultID)
        {
        }

        public frmMedicationEntry(int patientID, int consultID)
        {
            InitializeComponent();
            _patientID = patientID;
            _consultID = consultID;
        }

        private void frmMedicationEntry_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Load_Default();
            Load_Medication();
        }

        private void Customize_Theme()
        {
            try
            {
                gPanelHeader.Color1 = Color.FromArgb(75, 178, 249);
                gPanelHeader.Color2 = Color.FromArgb(130, 220, 212);
                gPanelHeader.Angle = 90f;

                gPanelBody.Color1 = Color.Azure;
                gPanelBody.Color2 = Color.CadetBlue;
                gPanelBody.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void Load_Default()
        {
            UtilitySystem.ChkSkip = true;

            this.dgvMedication.AutoGenerateColumns = false;
            this.dgvMedication.AllowUserToAddRows = false;
            this.dgvMedication.AllowUserToDeleteRows = false;
            this.dgvMedication.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.colMedicationID.DataPropertyName = "MedicationID";
            this.colMedicineID.DataPropertyName = "MedicineID";
            this.colCode.DataPropertyName = "Code";
            this.colDesp.DataPropertyName = "Desp";
            this.colDose.DataPropertyName = "Dose";
            this.colFrequency.DataPropertyName = "Frequency";
            this.colFrequencyUnit.DataPropertyName = "Frequency_Unit";
            this.colNumOfDay.DataPropertyName = "NumOfDay";
            this.colSpecification.DataPropertyName = "Specification";
            this.colMedicineTypeID.DataPropertyName = "Medicine_Type_ID";
            this.colPatientID.DataPropertyName = "PatientID";
            this.colRegNo.DataPropertyName = "RegNo";
            this.colAdmissionID.DataPropertyName = "AdmissionID";
            this.colConsultID.DataPropertyName = "ConsultID";
            this.colDeleted.DataPropertyName = "Deleted";
        }

        private void Load_Medication()
        {
            int vConsultId = _consultID > 0 ? _consultID : UtilitySystem.Sys_ConsultID;

            string sql =
                "Select MedicationID, MedicineID, ISNULL(Code, '') As Code, ISNULL(Desp, '') As Desp, " +
                "       ISNULL(Dose, 0) As Dose, ISNULL(Frequency, 0) As Frequency, " +
                "       ISNULL(Frequency_Unit, '') As Frequency_Unit, ISNULL(NumOfDay, 1) As NumOfDay, " +
                "       ISNULL(Specification, '') As Specification, ISNULL(Medicine_Type_ID, 0) As Medicine_Type_ID, " +
                "       ISNULL(PatientID, 0) As PatientID, ISNULL(RegNo, '') As RegNo, " +
                "       ISNULL(AdmissionID, 0) As AdmissionID, ISNULL(ConsultID, 0) As ConsultID, " +
                "       ISNULL(Deleted, 0) As Deleted " +
                "From Medication_Tmp " +
                "Where ISNULL(Deleted, 0) = 0 And ConsultID = " + vConsultId + " " +
                "Order By MedicationID";

            dtMedication = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsMedication = new BindingSource();
            bsMedication.DataSource = dtMedication;
            this.dgvMedication.DataSource = bsMedication;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int vPatientId = _patientID > 0 ? _patientID : UtilitySystem.Sys_PatientID;
                int vConsultId = _consultID > 0 ? _consultID : UtilitySystem.Sys_ConsultID;

                UtilitySystem.Sys_PatientID = vPatientId;
                UtilitySystem.Sys_ConsultID = vConsultId;

                using (Medication_Browser frmBrowser = new Medication_Browser())
                {
                    frmBrowser.ShowDialog(this);
                    Load_Medication();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = false;
            this.Close();
        }
    }
}