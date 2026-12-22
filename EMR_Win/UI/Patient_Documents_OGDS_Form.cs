using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win
{


    public partial class Patient_Documents_OGDS_Form : Form
    {
        DataTable dtPDOGDSTmp;
        BindingSource bsPDPDOGDSTmp;

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gradientPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gradientPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gradientPanelHeader.Angle = 90f;

                // gPanelInfo
                gradientPanelBody.Color1 = Color.Azure;
                gradientPanelBody.Color2 = Color.CadetBlue;
                gradientPanelBody.Angle = 90f;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Patient_Documents_OGDS_Form()
        {
            InitializeComponent();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Patient_Documents_OGDS_Form_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            Reload_Data();
            Bind_Data();
        }

        private void Default_Load()
        {
            string sqlDoctor = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name";

            this.cboANAdmittedBy.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANAdmittedBy.ValueMember = "Person_ID";
            this.cboANAdmittedBy.DisplayMember = "Person_Name";

            this.cboANSpecialIncharge.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
            this.cboANSpecialIncharge.ValueMember = "Person_ID";
            this.cboANSpecialIncharge.DisplayMember = "Person_Name";

            dtPDOGDSTmp = UtilitySql.GetDataTable("Select * From PD_OGDS_Form_Tmp Where DocTypeID= 61 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDPDOGDSTmp = new BindingSource();
            bsPDPDOGDSTmp.DataSource = dtPDOGDSTmp;
        }

        private void Bind_Data()
        {
            // Header
            this.txtDocID.DataBindings.Add("Text", bsPDPDOGDSTmp, "DocID", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsPDPDOGDSTmp, "AdmissionID", true);
            this.txtPatientRegNo.DataBindings.Add("Text", bsPDPDOGDSTmp, "RegNo", true);
            this.txtPatientBedNo.DataBindings.Add("Text", bsPDPDOGDSTmp, "BedNo", true);
            this.dtpDate.DataBindings.Add("Value", bsPDPDOGDSTmp, "DocDate", true);
            this.dtpTime.DataBindings.Add("Value", bsPDPDOGDSTmp, "DocTime", true);

            // Referred By / Anaesthesia / Instrument / Indication
            this.txtOGDSReferred_By.DataBindings.Add("Text", bsPDPDOGDSTmp, "Referredby", true);
            this.txtInjBus.DataBindings.Add("Text", bsPDPDOGDSTmp, "Inj_Buscopenmg", true);       // Inj Buscopen (mg)
            this.txtInjDZ.DataBindings.Add("Text", bsPDPDOGDSTmp, "Inj_DZmg", true);            // Inj DZ (mg)
            this.txtInjFen.DataBindings.Add("Text", bsPDPDOGDSTmp, "Inj_Fentanmicrog", true);    // Inj Fentanyl
            this.chkOGDSNoSed.DataBindings.Add("Checked", bsPDPDOGDSTmp, "Ana_Nosedat", true);
            this.chkOGDSSed.DataBindings.Add("Checked", bsPDPDOGDSTmp, "Ana_Sedat", true);
            this.txtOGDSInstrument.DataBindings.Add("Text", bsPDPDOGDSTmp, "Instrument", true);
            this.txtOGDSIndication.DataBindings.Add("Text", bsPDPDOGDSTmp, "Indication", true);

            // Findings
            this.txtOGDSEsophagus.DataBindings.Add("Text", bsPDPDOGDSTmp, "Esophagus", true);            // Esophagus
            this.txtOGDSEsophago.DataBindings.Add("Text", bsPDPDOGDSTmp, "Esophago_cm", true);          // Junction at (cm)
            this.txtOGDSFundus.DataBindings.Add("Text", bsPDPDOGDSTmp, "Fundus", true);               // Fundus
            this.txtOGDSBody.DataBindings.Add("Text", bsPDPDOGDSTmp, "Body", true);                 // Body
            this.txtOGDSAntrum.DataBindings.Add("Text", bsPDPDOGDSTmp, "Antrum", true);               // Antrum
            this.txtOGDSPylorus.DataBindings.Add("Text", bsPDPDOGDSTmp, "Pylorus", true);              // Pylorus
            this.txtOGDSDuodenum.DataBindings.Add("Text", bsPDPDOGDSTmp, "Duodenum", true);             // Duodenum
            this.txtOGDSothers.DataBindings.Add("Text", bsPDPDOGDSTmp, "Others", true);               // Others

            // Intervention
            this.optOGDSCLO_YES.DataBindings.Add("Checked", bsPDPDOGDSTmp, "CLO_YES", true);
            this.optOGDSCLO_NO.DataBindings.Add("Checked", bsPDPDOGDSTmp, "CLO_NO", true);
            this.optOGDSResult_Positive.DataBindings.Add("Checked", bsPDPDOGDSTmp, "TestPos", true);
            this.optOGDSResult_Negative.DataBindings.Add("Checked", bsPDPDOGDSTmp, "TestNega", true);
            this.optOGDSResult_PENDING.DataBindings.Add("Checked", bsPDPDOGDSTmp, "TestPending", true);
            this.optOGDSBiopsy_YES.DataBindings.Add("Checked", bsPDPDOGDSTmp, "Biopsy_YES", true);
            this.optOGDSBiopsy_NO.DataBindings.Add("Checked", bsPDPDOGDSTmp, "Biopsy_NO", true);
            this.txtOGDSBiopsy_Desp.DataBindings.Add("Text", bsPDPDOGDSTmp, "Biopsy_Desp", true);
            this.txtOGDSAdditional_Procedure.DataBindings.Add("Text", bsPDPDOGDSTmp, "Additional_Procedure", true);
            this.txtOGDSDiagnosis.DataBindings.Add("Text", bsPDPDOGDSTmp, "DIAGNOSIS", true);
            this.txtOGDSComments.DataBindings.Add("Text", bsPDPDOGDSTmp, "COMMENTS", true);
            this.txtOGDSFollow_Up.DataBindings.Add("Text", bsPDPDOGDSTmp, "Follow_Up", true);
        }

        private void Reload_Data()
        {
            dtPDOGDSTmp = UtilitySql.GetDataTable("Select * From PD_OGDS_Form_Tmp Where DocTypeID=61 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsPDPDOGDSTmp.DataSource = dtPDOGDSTmp;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsPDPDOGDSTmp.EndEdit();
            UtilitySql.SaveData("Select * From PD_OGDS_Form_Tmp Where DocTypeID=61 And UserID=" + UtilitySystem.Sys_UserID, dtPDOGDSTmp);

            UtilitySql.AppendProcedure("Patient_Documents_Confirm", this.txtDocID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();
            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsPDPDOGDSTmp.Count > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }

            int vNewID = 0;
            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From PD_OGDS_Form_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_OGDS_Form_Tmp (DocID, DocTypeID, PatientID, DocDate, DocTime, UserID, Deleted) " +
                               "Values (" + vNewID + ", 3, " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            Reload_Data();
        }
    }
}
