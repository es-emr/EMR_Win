using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI.PD
{
    public partial class OGDS_Form : Form
    {
        Medical_Record_Document _parent;
        int _docId;
        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;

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

        public OGDS_Form()
        {
            InitializeComponent();
            lblTitle.Tag = "1";
        }

        public OGDS_Form(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _parent = parent;
            _docId = docId;
        }

        public OGDS_Form(int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _docId = docId;
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_OGDS_EditInsert", 0, docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void lblTitle_DoubleClick(object sender, EventArgs e)
        {
            if (lblTitle.Tag == "1")
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(false);
                }
                lblTitle.Tag = "2";
                lblTitle.Text = ">> " + lblTitle.Text.Substring(3);
            }
            else
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(true);
                }
                lblTitle.Tag = "1";
                lblTitle.Text = "<< " + lblTitle.Text.Substring(3);
            }
        }

        private void lblTitle_MouseHover(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Underline);
        }

        private void lblTitle_MouseLeave(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Bold);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void OGDS_Form_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            if (_docId > 0)
            {
                Load_Entry(_docId);
            }
            else
            {
                btnNew_Click(sender, e);
            }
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

            dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_OGDS_Form_Tmp Where DocTypeID= 61 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp = new BindingSource();
            bsEntryTmp.DataSource = dtEntryTmp;

            Bind_Data();
        }

        private void Bind_Data()
        {
            // Header
            this.chkUpdated.DataBindings.Add("Checked", bsEntryTmp, "Updated", true);
            this.txtDocID.DataBindings.Add("Text", bsEntryTmp, "DocID", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsEntryTmp, "AdmissionID", true);
            this.txtPatientRegNo.DataBindings.Add("Text", bsEntryTmp, "RegNo", true);
            this.txtPatientBedNo.DataBindings.Add("Text", bsEntryTmp, "BedNo", true);
            this.dtpDate.DataBindings.Add("Value", bsEntryTmp, "DocDate", true);
            this.dtpTime.DataBindings.Add("Value", bsEntryTmp, "DocTime", true);

            // Referred By / Anaesthesia / Instrument / Indication
            this.txtOGDSReferred_By.DataBindings.Add("Text", bsEntryTmp, "Referredby", true);
            this.txtInjBus.DataBindings.Add("Text", bsEntryTmp, "Inj_Buscopenmg", true);       // Inj Buscopen (mg)
            this.txtInjDZ.DataBindings.Add("Text", bsEntryTmp, "Inj_DZmg", true);            // Inj DZ (mg)
            this.txtInjFen.DataBindings.Add("Text", bsEntryTmp, "Inj_Fentanmicrog", true);    // Inj Fentanyl
            this.chkOGDSNoSed.DataBindings.Add("Checked", bsEntryTmp, "Ana_Nosedat", true);
            this.chkOGDSSed.DataBindings.Add("Checked", bsEntryTmp, "Ana_Sedat", true);
            this.txtOGDSInstrument.DataBindings.Add("Text", bsEntryTmp, "Instrument", true);
            this.txtOGDSIndication.DataBindings.Add("Text", bsEntryTmp, "Indication", true);

            // Findings
            this.txtOGDSEsophagus.DataBindings.Add("Text", bsEntryTmp, "Esophagus", true);            // Esophagus
            this.txtOGDSEsophago.DataBindings.Add("Text", bsEntryTmp, "Esophago_cm", true);          // Junction at (cm)
            this.txtOGDSFundus.DataBindings.Add("Text", bsEntryTmp, "Fundus", true);               // Fundus
            this.txtOGDSBody.DataBindings.Add("Text", bsEntryTmp, "Body", true);                 // Body
            this.txtOGDSAntrum.DataBindings.Add("Text", bsEntryTmp, "Antrum", true);               // Antrum
            this.txtOGDSPylorus.DataBindings.Add("Text", bsEntryTmp, "Pylorus", true);              // Pylorus
            this.txtOGDSDuodenum.DataBindings.Add("Text", bsEntryTmp, "Duodenum", true);             // Duodenum
            this.txtOGDSothers.DataBindings.Add("Text", bsEntryTmp, "Others", true);               // Others

            // Intervention
            this.optOGDSCLO_YES.DataBindings.Add("Checked", bsEntryTmp, "CLO_YES", true);
            this.optOGDSCLO_NO.DataBindings.Add("Checked", bsEntryTmp, "CLO_NO", true);
            this.optOGDSResult_Positive.DataBindings.Add("Checked", bsEntryTmp, "TestPos", true);
            this.optOGDSResult_Negative.DataBindings.Add("Checked", bsEntryTmp, "TestNega", true);
            this.optOGDSResult_PENDING.DataBindings.Add("Checked", bsEntryTmp, "TestPending", true);
            this.optOGDSBiopsy_YES.DataBindings.Add("Checked", bsEntryTmp, "Biopsy_YES", true);
            this.optOGDSBiopsy_NO.DataBindings.Add("Checked", bsEntryTmp, "Biopsy_NO", true);
            this.txtOGDSBiopsy_Desp.DataBindings.Add("Text", bsEntryTmp, "Biopsy_Desp", true);
            this.txtOGDSAdditional_Procedure.DataBindings.Add("Text", bsEntryTmp, "Additional_Procedure", true);
            this.txtOGDSDiagnosis.DataBindings.Add("Text", bsEntryTmp, "DIAGNOSIS", true);
            this.txtOGDSComments.DataBindings.Add("Text", bsEntryTmp, "COMMENTS", true);
            this.txtOGDSFollow_Up.DataBindings.Add("Text", bsEntryTmp, "Follow_Up", true);
        }

        private void Reload_Data()
        {
            dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_OGDS_Form_Tmp Where DocTypeID=61 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsEntryTmp.EndEdit();
            UtilitySql.SaveData("Select * From PD_OGDS_Form_Tmp Where DocTypeID=61 And UserID=" + UtilitySystem.Sys_UserID, dtEntryTmp);

            string docId = this.txtDocID.Text;
            if (string.IsNullOrEmpty(docId) && bsEntryTmp.Current is DataRowView row)
            {
                docId = row["DocID"].ToString();
            }

            UtilitySql.AppendProcedure("Patient_Documents_Confirm", docId, UtilitySystem.Sys_UserID);

            this.Invalidate();
            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Fill_Tree();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (bsEntryTmp.Count > 0)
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

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_OGDS_Form_Tmp Where DocTypeID=3 And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_OGDS_Form_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, PatientID, DocDate, DocTime, UserID, Deleted) " +
                               "Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 3, " + vDocNo + ", '" + vDocNo + "', " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0)");

            Reload_Data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this document?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + this.txtDocID.Text);

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }

                btnNew_Click(sender, e);
            }
        }

        private void OGDS_Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }

        private void OGDS_Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }
    }
}
