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
        private const int DocTypeID = 61;

        Medical_Record_Document _parent;
        int _docId;
        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;
        private bool _isLoading = false;
        private bool _isDirty = false;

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
            if (lblTitle.Text.Length <= 3) return;

            if (lblTitle.Tag != null && lblTitle.Tag.ToString() == "1")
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
                CreateNewEntry(false); // Form စဖွင့်ချိန် Save Changes? မမေးစေရန်
            }
        }

        private void Default_Load()
        {
            _isLoading = true;
            try
            {
                string sqlDoctor = "Select 0 As Person_ID, '' As Person_Name Union Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name";

                this.cboANAdmittedBy.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
                this.cboANAdmittedBy.ValueMember = "Person_ID";
                this.cboANAdmittedBy.DisplayMember = "Person_Name";

                this.cboANSpecialIncharge.DataSource = UtilitySql.GetDataTable(sqlDoctor, 0);
                this.cboANSpecialIncharge.ValueMember = "Person_ID";
                this.cboANSpecialIncharge.DisplayMember = "Person_Name";

                dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_OGDS_Tmp Where DocTypeID=" + DocTypeID + " And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                bsEntryTmp = new BindingSource();
                bsEntryTmp.DataSource = dtEntryTmp;

                Bind_Data();
            }
            finally
            {
                _isLoading = false;
            }
        }

        private int GetCurrentInt(string columnName)
        {
            DataRowView drv = bsEntryTmp != null ? bsEntryTmp.Current as DataRowView : null;
            if (drv != null && drv.Row.Table.Columns.Contains(columnName) && drv[columnName] != DBNull.Value)
            {
                return Convert.ToInt32(drv[columnName]);
            }
            return 0;
        }

        private void Bind_Data()
        {
            // Header
            this.chkUpdated.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Updated", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.txtDocID.DataBindings.Add("Text", bsEntryTmp, "DocID", true);
            this.txtAdmissionID.DataBindings.Add("Text", bsEntryTmp, "AdmissionID", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtPatientRegNo.DataBindings.Add("Text", bsEntryTmp, "RegNo", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtPatientBedNo.DataBindings.Add("Text", bsEntryTmp, "BedNo", true, DataSourceUpdateMode.OnPropertyChanged);
            this.dtpDate.DataBindings.Add(new Binding("Value", bsEntryTmp, "DocDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Now));
            this.dtpTime.DataBindings.Add(new Binding("Value", bsEntryTmp, "DocTime", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Now));

            // Referred By / Anaesthesia / Instrument / Indication
            this.txtOGDSReferred_By.DataBindings.Add("Text", bsEntryTmp, "Referredby", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtInjBus.DataBindings.Add("Text", bsEntryTmp, "Inj_Buscopenmg", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtInjDZ.DataBindings.Add("Text", bsEntryTmp, "Inj_DZmg", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtInjFen.DataBindings.Add("Text", bsEntryTmp, "Inj_Fentanmicrog", true, DataSourceUpdateMode.OnPropertyChanged);
            this.chkOGDSNoSed.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Ana_Nosedat", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.chkOGDSSed.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Ana_Sedat", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.txtOGDSInstrument.DataBindings.Add("Text", bsEntryTmp, "Instrument", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSIndication.DataBindings.Add("Text", bsEntryTmp, "Indication", true, DataSourceUpdateMode.OnPropertyChanged);

            // Findings
            this.txtOGDSEsophagus.DataBindings.Add("Text", bsEntryTmp, "Esophagus", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSEsophago.DataBindings.Add("Text", bsEntryTmp, "Esophago_cm", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSFundus.DataBindings.Add("Text", bsEntryTmp, "Fundus", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSBody.DataBindings.Add("Text", bsEntryTmp, "Body", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSAntrum.DataBindings.Add("Text", bsEntryTmp, "Antrum", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSPylorus.DataBindings.Add("Text", bsEntryTmp, "Pylorus", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSDuodenum.DataBindings.Add("Text", bsEntryTmp, "Duodenum", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSothers.DataBindings.Add("Text", bsEntryTmp, "Others", true, DataSourceUpdateMode.OnPropertyChanged);

            // Intervention
            this.optOGDSCLO_YES.DataBindings.Add(new Binding("Checked", bsEntryTmp, "CLO_YES", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optOGDSCLO_NO.DataBindings.Add(new Binding("Checked", bsEntryTmp, "CLO_NO", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optOGDSResult_Positive.DataBindings.Add(new Binding("Checked", bsEntryTmp, "TestPos", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optOGDSResult_Negative.DataBindings.Add(new Binding("Checked", bsEntryTmp, "TestNega", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optOGDSResult_PENDING.DataBindings.Add(new Binding("Checked", bsEntryTmp, "TestPending", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optOGDSBiopsy_YES.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Biopsy_YES", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.optOGDSBiopsy_NO.DataBindings.Add(new Binding("Checked", bsEntryTmp, "Biopsy_NO", true, DataSourceUpdateMode.OnPropertyChanged, false));
            this.txtOGDSBiopsy_Desp.DataBindings.Add("Text", bsEntryTmp, "Biopsy_Desp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSAdditional_Procedure.DataBindings.Add("Text", bsEntryTmp, "Additional_Procedure", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSDiagnosis.DataBindings.Add("Text", bsEntryTmp, "DIAGNOSIS", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSComments.DataBindings.Add("Text", bsEntryTmp, "COMMENTS", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOGDSFollow_Up.DataBindings.Add("Text", bsEntryTmp, "Follow_Up", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void DtEntryTmp_ColumnChanged(object sender, DataColumnChangeEventArgs e)
        {
            if (_isLoading) return;
            if (e.Column.ColumnName == "Updated") return;

            _isDirty = true;
            if (e.Row.Table.Columns.Contains("Updated"))
            {
                e.Row["Updated"] = true;
            }
        }

        private void Reload_Data()
        {
            _isLoading = true;
            try
            {
                if (dtEntryTmp != null)
                {
                    dtEntryTmp.ColumnChanged -= DtEntryTmp_ColumnChanged;
                }

                dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_OGDS_Tmp Where DocTypeID=" + DocTypeID + " And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                if (dtEntryTmp != null)
                {
                    dtEntryTmp.ColumnChanged += DtEntryTmp_ColumnChanged;
                }

                if (bsEntryTmp == null)
                {
                    bsEntryTmp = new BindingSource();
                }
                bsEntryTmp.DataSource = dtEntryTmp;
                _isDirty = false;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();

                DataRowView drv = bsEntryTmp != null ? bsEntryTmp.Current as DataRowView : null;
                if (drv == null)
                {
                    MessageBox.Show("No record to save.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int docId = GetCurrentInt("DocID");
                if (docId <= 0)
                {
                    MessageBox.Show("DocID is empty.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _isLoading = true;
                try
                {
                    if (drv.Row.Table.Columns.Contains("Updated"))
                    {
                        drv["Updated"] = false;
                    }
                    bsEntryTmp.EndEdit();
                }
                finally
                {
                    _isLoading = false;
                }

                UtilitySql.SaveData("Select * From PD_OGDS_Tmp Where DocTypeID=" + DocTypeID + " And UserID=" + UtilitySystem.Sys_UserID, dtEntryTmp);

                UtilitySql.AppendProcedure("PD_OGDS_Confirm", 0, docId, UtilitySystem.Sys_UserID);

                Reload_Data();

                this.Invalidate();
                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            CreateNewEntry(true);
        }

        private void CreateNewEntry(bool askToSave)
        {
            if (askToSave && bsEntryTmp != null && bsEntryTmp.Count > 0 && _isDirty)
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
            _docId = vNewID;

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_OGDS_Tmp Where DocTypeID=" + DocTypeID + " And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_OGDS_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, PatientID, DocDate, DocTime, UserID, Deleted, Updated) " +
                               "Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + DocTypeID + ", " + vNewID + ", '" + vDocNo + "', " + UtilitySystem.Sys_PatientID + ", cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", 0, 0)");

            UtilitySql.ExecSql("Update PD_OGDS_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
                                " From PD_OGDS_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
                                " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int docId = GetCurrentInt("DocID");
            if (docId <= 0)
            {
                MessageBox.Show("Pls select entry first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure to delete this document?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + docId);
                UtilitySql.ExecSql("Delete From PD_OGDS_Tmp Where DocTypeID=" + DocTypeID + " And UserID=" + UtilitySystem.Sys_UserID);

                if (dtEntryTmp != null)
                {
                    dtEntryTmp.Clear();
                }

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }

                CreateNewEntry(false);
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
            if ((bsEntryTmp != null) && (bsEntryTmp.Count > 0) && _isDirty)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }
    }
}