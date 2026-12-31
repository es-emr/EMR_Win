using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EMR_Win.UI.PD
{
    public partial class Patient_Summary_Form : Form
    {
        Medical_Record_Document _parent;
        int _docId;

        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;
        private Medical_Record_GI frmMedicalRecordGI;

        public Patient_Summary_Form()
        {
            InitializeComponent();
            lblTitle.Tag = "1";
        }

        public Patient_Summary_Form(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _parent = parent;
            _docId = docId;
            Load_Entry(_docId);
        }

        public Patient_Summary_Form(int docId)
        {
            InitializeComponent();
            lblTitle.Tag = "1";
            _docId = docId;
            Load_Entry(_docId);
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Summary_EditInsert", 0, docId, UtilitySystem.Sys_UserID);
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

        public Patient_Summary_Form(Medical_Record_GI frmMedicalRecordGI)
        {
            this.frmMedicalRecordGI = frmMedicalRecordGI;
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.CadetBlue; //Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.Azure; //Color.FromArgb(255, 255, 255);  // #82DCD4
                panelTop.Angle = 260f;

                // panelBody
                //panelBody.Color1 = Color.Azure;
                //panelBody.Color2 = Color.CadetBlue;
                //panelBody.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void frmPatientSummaryForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            UtilitySql.FillCombo(this.cboEDoctor, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cboEProcedure, "Procedure_ID", "Procedure_Name", "Select Procedure_ID, Procedure_Name From [Procedures] Where IsNull(Active,0)<>0 Order By Procedure_Name");
            UtilitySql.FillCombo(this.cboEType, "PatientType", "Name", "Select PatientType, Name From Patient_Type Order By PatientType");
            Customize_Theme();
            Default_Load();
            Bind_Data();
            Reload_Data();
        }

        private void Default_Load() 
        {
            this.txtERegNo.Text = UtilitySystem.Sys_SelectedRegNo;
            Search_RegNo();
        }

        private void Bind_Data()
        {
            
        }

        private void Reload_Data()
        {
            
        }

        private void Search_RegNo()
        {
            DateTime dtTmp;

            this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where RegNo='" + this.txtERegNo.Text + "'");
            if (this.txtPatientID.Text != "")
            {
                this.txtEName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);

                string strGender = UtilitySql.fExecSql("Select SEX From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strGender == "1")
                {
                    this.rdoEMale.Checked = true;
                }

                this.txtEAgeY.Text = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + this.txtPatientID.Text);
                this.txtEAgeM.Text = UtilitySql.fExecSql("Select Age_Month From Patient Where PatientID=" + this.txtPatientID.Text);

                string strDOB = UtilitySql.fExecSql("Select Date_Of_Birth From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strDOB != "")
                {
                    //this.txtEDOB.Text = Convert.ToDateTime(strDOB).ToString("dd/MM/yyyy");
                    this.txtEDOB.Text = strDOB;
                }

                //if (strDOB != "")
                //{
                //    strDOB = Convert.ToDateTime(strDOB).ToString("dd/MM/yyyy");
                //    dtTmp = Convert.ToDateTime(strDOB);

                //    CultureInfo customCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();

                //    customCulture.Calendar.TwoDigitYearMax = 2026;

                //    if (DateTime.TryParseExact(strDOB.ToString(), "dd/MM/yy", customCulture, DateTimeStyles.None, out dtTmp))
                //    {
                //        this.dtpEDOB.Value = dtTmp;
                //    }
                //    else
                //    {
                //        dtTmp = Convert.ToDateTime("1-Jan-" + DateTime.Today.Year.ToString());
                //        this.dtpEDOB.Value = dtTmp;
                //        if (this.dtpEDOB.Value.Day != 1)
                //        {
                //            this.dtpEDOB.Value = this.dtpEDOB.Value.AddDays(-(DateTime.Today.Day-1));
                //        }
                //        if (this.dtpEDOB.Value.Month != 1)
                //        {
                //            this.dtpEDOB.Value = this.dtpEDOB.Value.AddMonths(-this.dtpEDOB.Value.Month).AddMonths(1);
                //        }

                //        dtTmp = Convert.ToDateTime(strDOB);
                //        int iYear = dtTmp.Year;
                //        int iDiffYear = DateTime.Today.Year - 2000;
                //        string strYear = iYear.ToString();
                //        int iMonth = dtTmp.Month;
                //        string strMonth = dtTmp.Month.ToString();
                //        strMonth = strMonth.Length > 2 ? strMonth : "0" + strMonth;
                //        int iDay = dtTmp.Day;
                //        string strDay = dtTmp.Day.ToString();

                //        //this.dtpEDOB.Value = this.dtpEDOB.Value.AddDays(iDay).AddDays(-1);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddMonths(iMonth).AddMonths(-1);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddYears(-iDiffYear);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddYears(-100);
                //        this.dtpEDOB.Value = this.dtpEDOB.Value.AddYears(iYear);

                //    }
                //}

                string strRegDate = UtilitySql.fExecSql("Select REG_DATE From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strRegDate != "")
                {
                    dtTmp = Convert.ToDateTime(strRegDate);
                    this.dtpERegDate.Value = dtTmp;
                }

                this.cboEDoctor.SelectedValue = UtilitySql.fExecSql("Select Doctor_ID From Patient Where PatientID=" + this.txtPatientID.Text);
                this.cboEProcedure.SelectedValue = UtilitySql.fExecSql("Select Procedure_ID From Patient Where PatientID=" + this.txtPatientID.Text);

                string strDisDate = UtilitySql.fExecSql("Select DIS_DATE From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strDisDate != "")
                {
                    dtTmp = Convert.ToDateTime(strDisDate);
                    this.dtpEDisDate.Value = dtTmp;
                    this.chkEDischarge.Checked = true;
                    this.dtpEDisDate.Visible = true;
                    this.lblEDisDate.Visible = true;
                }
                else
                {
                    this.chkEDischarge.Checked = false;
                    this.dtpEDisDate.Visible = false;
                    this.lblEDisDate.Visible = false;
                }

                string strExpDate = UtilitySql.fExecSql("Select EXP_DATE From Patient Where PatientID=" + this.txtPatientID.Text);
                if (strExpDate != "")
                {
                    dtTmp = Convert.ToDateTime(strExpDate);
                    this.dtpEExpDate.Value = dtTmp;
                    this.chkEExpire.Checked = true;
                    this.dtpEExpDate.Visible = true;
                    this.lblEExpDate.Visible = true;
                }
                else
                {
                    this.chkEExpire.Checked = false;
                    this.dtpEExpDate.Visible = false;
                    this.lblEExpDate.Visible = false;
                }

                this.txtEName.Enabled = true;
                this.gBoxEGender.Enabled = true;
                this.rdoEMale.Enabled = true;
                this.rdoEFemale.Enabled = true;
                this.txtEAgeY.Enabled = true;
                this.txtEAgeM.Enabled = true;
                //this.dtpEDOB.Enabled = true;
                this.txtEDOB.Enabled = true;
            }
            else
            {
                this.txtEName.Enabled = false;
                this.gBoxEGender.Enabled = false;
                this.rdoEMale.Enabled = false;
                this.rdoEFemale.Enabled = false;
                this.txtEAgeY.Enabled = false;
                this.txtEAgeM.Enabled = false;
                //this.dtpEDOB.Enabled = false;
                this.txtEDOB.Enabled = false;

                //MessageBox.Show("Not Found Patient Record!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void LoadImagesFromDatabase()
        {
            
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (this.txtDocID.Text != "")
            {
                LoadImagesFromDatabase();
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            int fileSr = 0;

            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }

            //int vNewID = 0;

            //Object[] param = { "DocID", vNewID };
            //UtilitySql.ReturnProcedure("GetLastID", param);
            //UtilitySystem.vTID = Int32.Parse(param[1].ToString());
            //vNewID = Int32.Parse(param[1].ToString());

            //string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            //DocShort = DocShort == "" ? "D" : DocShort;
            //string vDocNo = DocShort + "-" + vNewID;

            //UtilitySql.ExecSql("Delete From PD_Photo_DBE_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            //UtilitySql.ExecSql("Delete From PD_DBE_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            //UtilitySql.ExecSql("Insert Into PD_DBE_Tmp (DeptID, BranchID, DocID, DocNo, DocDate, DocTime, PatientID, UserID, Updated) " +
            //                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + vNewID + ", '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            //UtilitySql.ExecSql("Update PD_DBE_Tmp Set [PatientName]=p.[PATIENT_NAME],[RegNo]=p.[REGNO],[UCode]=p.[UCode],[AdmissionID]=p.[ADMISSION_ID],[UAdmissionID]=p.[U_ADMISSION_ID] " +
            //                    " From PD_DBE_Tmp t Join Patient p On t.PatientID=p.[PATIENTID] " +
            //                    " Where t.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int vPatientID = 0;
                int NewTranID = 0;
                string strRegNo = "", strName = "", strGender = "2", strAge = "null", strAgeM = "null", strDoctor = "null", strProcedure = "null", strType = "null";

                string strPatientID = this.txtPatientID.Text;
                strPatientID = strPatientID != "" ? strPatientID : "0";

                vPatientID = Convert.ToInt32(strPatientID);

                strRegNo = this.txtERegNo.Text;
                strName = this.txtEName.Text;

                if (this.rdoEMale.Checked)
                {
                    strGender = "1";
                }

                if (this.txtEAgeY.Text != "")
                {
                    strAge = this.txtEAgeY.Text;
                }

                if (this.txtEAgeM.Text != "")
                {
                    strAgeM = this.txtEAgeM.Text;
                }

                if (this.cboEDoctor.Text != "")
                {
                    strDoctor = this.cboEDoctor.SelectedValue.ToString();
                }

                if (this.cboEProcedure.Text != "")
                {
                    strProcedure = this.cboEProcedure.SelectedValue.ToString();
                }

                if (this.cboEType.Text != "")
                {
                    strType = this.cboEType.SelectedValue.ToString();
                }

                UtilitySql.ExecSql("Update Patient Set Patient_Name=N'" + strName + "', Reg_Date='" + this.dtpERegDate.Value.ToString("dd-MMM-yyyy") + "', Reg_Time='" + this.dtpERegDate.Value.ToString("dd-MMM-yyyy") + "', " +
                                " Sex = " + strGender + ", Age= " + strAge + ", Age_Month=" + strAgeM + ", Date_Of_Birth='" + Convert.ToDateTime(this.txtEDOB.Text).ToString("dd-MMM-yyyy") + "', " +
                                " Doctor_ID=" + strDoctor + ", Procedure_ID=" + strProcedure + ", Dis_Date='" + this.dtpEDisDate.Value.ToString("dd-MMM-yyyy") + "', Exp_Date='" + this.dtpEExpDate.Value.ToString("dd-MMM-yyyy") + "' " +
                                " Where PatientID=" + vPatientID);

                //UtilitySql.ExecSql("Insert Into Consult_His (PatientID, ConsultID, ConsultNo, CDate, CTime, ConsultType, PatientType, EntryType, " +
                //                " DoctorID, Procedure_ID, Edited, Deleted, CreateDT, CreateUser) " +
                //                " Values(" + vPatientID + ", " + NewTranID + ", " + NewTranID + ", '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', 1, " + strType + ", 1, " +
                //                " " + strDoctor + ", " + strProcedure + ", 0, 0, getdate(), " + UtilitySystem.Sys_UserID + ") ");            

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                //if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                //{
                //    _parent.Fill_Tree();
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (this.txtPatientID.Text == "")
            {
                MessageBox.Show("You need to fill patient first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            UtilitySql.AppendProcedure("Patient_Info_Print", this.txtPatientID.Text, UtilitySystem.Sys_UserID);

            EMR_Win.Reports.Report_Viewer rptPrint = new EMR_Win.Reports.Report_Viewer("Patient_Info_Print");
            rptPrint.ShowDialog();
        }

        private void frmPatientSummaryForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            //{
            //    if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        btnSave_Click(null, null);
            //    }
            //}
        }

        private void chkEDischarge_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkEDischarge.Checked)
            {
                this.dtpEDisDate.Visible = true;
                this.lblEDisDate.Visible = true;
            }
            else
            {
                this.dtpEDisDate.Visible = false;
                this.lblEDisDate.Visible = false;
            }
        }

        private void chkEExpire_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkEExpire.Checked)
            {
                this.dtpEExpDate.Visible = true;
                this.lblEExpDate.Visible = true;
            }
            else
            {
                this.dtpEExpDate.Visible = false;
                this.lblEExpDate.Visible = false;
            }
        }

        private void Patient_Summary_Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }
    }
}
