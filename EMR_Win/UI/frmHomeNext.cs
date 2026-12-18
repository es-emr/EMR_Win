using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace EMR_Win.UI
{
    public partial class frmHomeNext : Form
    {
        private bool _isUpdatingDate = false;
        public frmHomeNext()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_MDR_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            int vPatientID = 0;
            int NewTranID = 0;
            string strRegNo = "", strName = "", strGender = "2", strAge = "null", strAgeM = "null", strDoctor = "null", strProcedure = "null", strType = "null";

            if ((this.txtNRegNo.Text == "") && (this.txtPatientID.Text==""))
            {
                MessageBox.Show("You've to create or select patient first!", UtilitySystem.Msg_Title);
                return;
            }

            Object[] paramTran = { "ConsultID", NewTranID };
            UtilitySql.ReturnProcedure("GetLastID", paramTran);
            NewTranID = Int32.Parse(paramTran[1].ToString());
            UtilitySystem.Sys_ConsultID = NewTranID;

            if (this.tabCtrlNext.SelectedTab.Name == "tabN")
            {
                Object[] paramPatient = { "PatientID", vPatientID };
                UtilitySql.ReturnProcedure("GetLastID", paramPatient);
                vPatientID = Int32.Parse(paramPatient[1].ToString());

                strRegNo = this.txtNRegNo.Text;
                strName = this.txtNName.Text;

                if (this.rdoNMale.Checked)
                {
                    strGender = "1";
                }

                if (this.txtNAgeY.Text != "")
                {
                    strAge = this.txtNAgeY.Text;
                }

                if (this.txtNAgeM.Text != "")
                {
                    strAgeM = this.txtNAgeM.Text;
                }

                if (this.cboNDoctor.Text != "")
                {
                    strDoctor = this.cboNDoctor.SelectedValue.ToString();
                }

                if (this.cboNProcedure.Text != "")
                {
                    strProcedure = this.cboNProcedure.SelectedValue.ToString();
                }

                if (this.cboNType.Text != "")
                {
                    strType = this.cboNType.SelectedValue.ToString();
                }

                UtilitySql.ExecSql("Delete From Patient_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Patient_Tmp (PatientID, RegNo, Patient_Name, Reg_Date, Reg_Time, " +
                                " Sex, Age, Age_Month, Date_Of_Birth, Doctor_ID, Procedure_ID, Dis_Date, Exp_Date, User_ID, Deleted) " +
                                " Values (" + vPatientID + ", '" + strRegNo + "', N'" + this.txtNName.Text + "', '" + this.dtpNRegDate.Value.ToString("dd-MMM-yyyy") + "', '" + dtpNRegDate.Value.ToString("dd-MMM-yyyy hh:mm") + "', " + 
                                " " + strGender + ", " + strAge + ", " + strAgeM + ", '" + dtpNDOB.Value.ToString("dd-MMM-yyyy") + "', " + strDoctor + ", " + strProcedure + ", " + 
                                " null, null, " + UtilitySystem.Sys_UserID + ", 0)");

                if (this.chkNDischarge.Checked)
                {
                    UtilitySql.ExecSql("Update Patient_Tmp Set Dis_Date='" + this.dtpNDisDate.Value.ToString("dd-MMM-yyyy") + "' Where PatientID=" + vPatientID + " And User_ID=" + UtilitySystem.Sys_UserID);
                }

                if (this.chkNExpire.Checked)
                {
                    UtilitySql.ExecSql("Update Patient_Tmp Set Exp_Date='" + this.dtpNExpDate.Value.ToString("dd-MMM-yyyy") + "' Where PatientID=" + vPatientID + " And User_ID=" + UtilitySystem.Sys_UserID);
                }

                UtilitySql.AppendProcedure("Patient_Confirm", vPatientID, UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Consult_Tmp (PatientID, ConsultID, ConsultNo, CDate, CTime, ConsultType, PatientType, EntryType, " +
                                " DoctorID, Procedure_ID, Edited, Deleted, CreateDT, CreateUser, UserID, Updated) " +
                                " Values(" + vPatientID + ", " + NewTranID + ", " + NewTranID + ", '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', 1, " + strType + ", 1, " +
                                " " + strDoctor + ", " + strProcedure + ", 0, 0, getdate(), " + UtilitySystem.Sys_UserID + ", " + UtilitySystem.Sys_UserID + ", 0) ");
            }
            else
            {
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
                                " Sex = " + strGender + ", Age= " + strAge + ", Age_Month=" + strAgeM + ", Date_Of_Birth='" + Convert.ToDateTime(this.dtpEDOB.Value).ToString("dd-MMM-yyyy") + "', " +
                                " Doctor_ID=" + strDoctor + ", Procedure_ID=" + strProcedure + ", Dis_Date=null, Exp_Date=null " +
                                " Where PatientID=" + vPatientID);

                if (this.chkEDischarge.Checked)
                {
                    UtilitySql.ExecSql("Update Patient Set Dis_Date='" + this.dtpEDisDate.Value.ToString("dd-MMM-yyyy") + "' Where PatientID=" + vPatientID);
                }

                if (this.chkEExpire.Checked)
                {
                    UtilitySql.ExecSql("Update Patient Set Exp_Date='" + this.dtpEExpDate.Value.ToString("dd-MMM-yyyy") + "' Where PatientID=" + vPatientID);
                }

                UtilitySql.ExecSql("Insert Into Consult_Tmp (PatientID, ConsultID, ConsultNo, CDate, CTime, ConsultType, PatientType, EntryType, " +
                                " DoctorID, Procedure_ID, Edited, Deleted, CreateDT, CreateUser, UserID, Updated) " +
                                " Values(" + vPatientID + ", " + NewTranID + ", " + NewTranID + ", '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', 1, " + strType + ", 1, " +
                                " " + strDoctor + ", " + strProcedure + ", 0, 0, getdate(), " + UtilitySystem.Sys_UserID + ", " + UtilitySystem.Sys_UserID + ", 0) ");
            }

            UtilitySystem.Sys_PatientID = Convert.ToInt32(vPatientID);
            UtilitySystem.Sys_SelectedRegNo = strRegNo;
            UtilitySystem.ChkSkip = false;
            this.Close();
        }

        private void frmHomeNext_Load(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            UtilitySql.FillCombo(this.cboNType, "PatientType", "Name", "Select PatientType, Name From Patient_Type Order By PatientType");
            UtilitySql.FillCombo(this.cboNDoctor, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cboNProcedure, "Procedure_ID", "Procedure_Name", "Select Procedure_ID, Procedure_Name From [Procedures] Where IsNull(Active,0)<>0 Order By Procedure_Name");
            UtilitySql.FillCombo(this.cboEType, "PatientType", "Name", "Select PatientType, Name From Patient_Type Order By PatientType");
            UtilitySql.FillCombo(this.cboEDoctor, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cboEProcedure, "Procedure_ID", "Procedure_Name", "Select Procedure_ID, Procedure_Name From [Procedures] Where IsNull(Active,0)<>0 Order By Procedure_Name");

            dtpNDisDate.CustomFormat = "dd/MM/yyyy";
            dtpNDOB.CustomFormat = "dd/MM/yyyy";
            dtpNExpDate.CustomFormat = "dd/MM/yyyy";
            dtpNRegDate.CustomFormat = "dd/MM/yyyy";
            dtpNTranDate.CustomFormat = "dd/MM/yyyy";

            dtpEDisDate.CustomFormat = "dd/MM/yyyy";
            dtpEDOB.CustomFormat = "dd/MM/yyyy";
            dtpEExpDate.CustomFormat = "dd/MM/yyyy";
            dtpERegDate.CustomFormat = "dd/MM/yyyy";
            dtpETranDate.CustomFormat = "dd/MM/yyyy";

            string vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\SearchBlueRoundCorner.jpg";
            this.btnPatientSearch.BackgroundImage = new Bitmap(vImgPath);

            if (UtilitySystem.Sys_SelectedID > 0)
            {
                Load_App_Patient();
            }
        }

        private void Load_App_Patient()
        {
            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Appointment Where AppID=" + UtilitySystem.Sys_SelectedID)) > 0)
            {
                txtNName.Text = UtilitySql.fExecSql("Select PatientName From Appointment Where AppID=" + UtilitySystem.Sys_SelectedID);
                txtNAgeY.Text = UtilitySql.fExecSql("Select Age From Appointment Where AppID=" + UtilitySystem.Sys_SelectedID);
                txtNAgeY_Validated(null, null);
                string strTmpDate = UtilitySql.fExecSql("Select AppDate From Appointment Where AppID=" + UtilitySystem.Sys_SelectedID);
                strTmpDate = string.IsNullOrEmpty(strTmpDate) ? DateTime.Today.ToString("dd-MMM-yyyy") : strTmpDate;
                dtpNTranDate.Value = Convert.ToDateTime(strTmpDate);
            }

        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            Search_RegNo();
        }

        private void Search_RegNo()
        {
            DateTime dtTmp;

            this.txtPatientID.Text = "";

            if ((!string.IsNullOrEmpty(txtERegNo.Text)) && (!string.IsNullOrWhiteSpace(txtERegNo.Text)))
            {
                this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where RegNo='" + this.txtERegNo.Text + "' Or U_PReg_No='" + this.txtERegNo.Text + "'");
            }
            else if ((!string.IsNullOrEmpty(txtEAdmNo.Text)) && (!string.IsNullOrWhiteSpace(txtEAdmNo.Text)))
            {
                this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where U_Admission_ID='" + this.txtEAdmNo.Text + "'");
            }
            else
            {
                MessageBox.Show("Pls, Fill Reg No./Admission No. First!");
                return;
            }

            if ((this.txtPatientID.Text != "") && (this.txtPatientID.Text != "0"))
            {
                this.txtERegNo.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + this.txtPatientID.Text);
                this.txtEAdmNo.Text = UtilitySql.fExecSql("Select U_Admission_ID From Patient Where PatientID=" + this.txtPatientID.Text);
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
                    //this.txtEDOB.Text = strDOB;
                    this.dtpEDOB.Value = Convert.ToDateTime(strDOB);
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

                string strDoctor = UtilitySql.fExecSql("Select Doctor_ID From Patient Where PatientID=" + this.txtPatientID.Text);
                strDoctor = strDoctor != "" ? strDoctor : "-1";
                this.cboEDoctor.SelectedValue = Convert.ToInt32(strDoctor);
                string strProcedure = UtilitySql.fExecSql("Select Procedure_ID From Patient Where PatientID=" + this.txtPatientID.Text);
                strProcedure = strProcedure != "" ? strProcedure : "-1";
                this.cboEProcedure.SelectedValue = Convert.ToInt32(strProcedure);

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
                this.dtpEDOB.Enabled = true;
                //this.txtEDOB.Enabled = true;
            }
            else
            {
                this.txtEName.Enabled = false;
                this.gBoxEGender.Enabled = false;
                this.rdoEMale.Enabled = false;
                this.rdoEFemale.Enabled = false;
                this.txtEAgeY.Enabled = false;
                this.txtEAgeM.Enabled = false;
                this.dtpEDOB.Enabled = false;
                //this.txtEDOB.Enabled = false;

                MessageBox.Show("Not Found Patient Record!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void txtNAgeY_Validated(object sender, EventArgs e)
        {
            if (_isUpdatingDate) return;

            Object[] currentAge = Calculate_YearMonth_ByDate(this.dtpNDOB.Value);
            if (this.txtNAgeY.Text == currentAge[0].ToString() && this.txtNAgeM.Text == currentAge[1].ToString())
                return;

            _isUpdatingDate = true;
            try
            {
                string vYear = string.IsNullOrWhiteSpace(this.txtNAgeY.Text) ? "0" : this.txtNAgeY.Text;
                string vMonth = string.IsNullOrWhiteSpace(this.txtNAgeM.Text) ? "0" : this.txtNAgeM.Text;

                string vDate = Calculate_DOB_ByText(vYear, vMonth);

                DateTime parsedDate;
                if (DateTime.TryParse(vDate, out parsedDate))
                {
                    this.dtpNDOB.Value = parsedDate;
                }
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }

        private void txtNAgeM_Validated(object sender, EventArgs e)
        {
            if (_isUpdatingDate) return;

            Object[] currentAge = Calculate_YearMonth_ByDate(this.dtpNDOB.Value);
            if (this.txtNAgeY.Text == currentAge[0].ToString() && this.txtNAgeM.Text == currentAge[1].ToString())
                return;

            _isUpdatingDate = true;
            try
            {
                string vYear = string.IsNullOrWhiteSpace(this.txtNAgeY.Text) ? "0" : this.txtNAgeY.Text;
                string vMonth = string.IsNullOrWhiteSpace(this.txtNAgeM.Text) ? "0" : this.txtNAgeM.Text;

                string vDate = Calculate_DOB_ByText(vYear, vMonth);

                DateTime parsedDate;
                if (DateTime.TryParse(vDate, out parsedDate))
                {
                    this.dtpNDOB.Value = parsedDate;
                }
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }

        private void txtEAgeY_Validated(object sender, EventArgs e)
        {
            if (_isUpdatingDate) return;

            // Prevent overwriting the exact date if the age hasn't actually been modified
            Object[] currentAge = Calculate_YearMonth_ByDate(this.dtpEDOB.Value);
            if (this.txtEAgeY.Text == currentAge[0].ToString() && this.txtEAgeM.Text == currentAge[1].ToString())
                return;

            _isUpdatingDate = true;
            try
            {
                string vYear = string.IsNullOrWhiteSpace(this.txtEAgeY.Text) ? "0" : this.txtEAgeY.Text;
                string vMonth = string.IsNullOrWhiteSpace(this.txtEAgeM.Text) ? "0" : this.txtEAgeM.Text;

                string vDate = Calculate_DOB_ByText(vYear, vMonth);

                DateTime parsedDate;
                if (DateTime.TryParse(vDate, out parsedDate))
                {
                    this.dtpEDOB.Value = parsedDate;
                }
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }

        private void txtEAgeM_Validated(object sender, EventArgs e)
        {
            if (_isUpdatingDate) return;

            Object[] currentAge = Calculate_YearMonth_ByDate(this.dtpEDOB.Value);
            if (this.txtEAgeY.Text == currentAge[0].ToString() && this.txtEAgeM.Text == currentAge[1].ToString())
                return;

            _isUpdatingDate = true;
            try
            {
                string vYear = string.IsNullOrWhiteSpace(this.txtEAgeY.Text) ? "0" : this.txtEAgeY.Text;
                string vMonth = string.IsNullOrWhiteSpace(this.txtEAgeM.Text) ? "0" : this.txtEAgeM.Text;

                string vDate = Calculate_DOB_ByText(vYear, vMonth);

                DateTime parsedDate;
                if (DateTime.TryParse(vDate, out parsedDate))
                {
                    this.dtpEDOB.Value = parsedDate;
                }
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }

        private string Calculate_DOB_ByText(string vYear, string vMonth)
        {
            vYear = vYear == "" ? "0" : vYear;
            vMonth = vMonth == "" ? "0" : vMonth;

            string vDate = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Date(" + vYear + ", " + vMonth + ")");
            //vDate = Convert.ToDateTime(vDate).ToString("yyyy-MM-dd");
            return vDate;
        }

        private string Calculate_DOB_ByDate(string vYear, string vMonth)
        {
            vYear = vYear == "" ? "0" : vYear;
            vMonth = vMonth == "" ? "0" : vMonth;

            string vDate = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Date(" + vYear + ", " + vMonth + ")");
            vDate = Convert.ToDateTime(vDate).ToString("yyyy-MM-dd");
            return vDate;
        }

        private void dtpNDOB_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDate) return;
            _isUpdatingDate = true;
            try
            {
                Object[] param = { "0", "0" };
                param = Calculate_YearMonth_ByDate(this.dtpNDOB.Value);
                string vYear = param[0].ToString();
                string vMonth = param[1].ToString();
                this.txtNAgeY.Text = vYear;
                this.txtNAgeM.Text = vMonth;
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }

        private void dtpEDOB_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDate) return;
            _isUpdatingDate = true;
            try
            {
                Object[] param = { "0", "0" };
                param = Calculate_YearMonth_ByDate(this.dtpEDOB.Value);
                string vYear = param[0].ToString();
                string vMonth = param[1].ToString();
                this.txtEAgeY.Text = vYear;
                this.txtEAgeM.Text = vMonth;
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }

        private void txtNDOB_Validated(object sender, EventArgs e)
        {
            //Object[] param = { "0", "0" };
            //param = Calculate_YearMonth_ByText(this.txtNDOB.Text);
            //string vYear = param[0].ToString();
            //string vMonth = param[1].ToString();
            //this.txtNAgeY.Text = vYear;
            //this.txtNAgeM.Text = vMonth;
        }

        private void txtEDOB_Validated(object sender, EventArgs e)
        {
            //Object[] param = { "0", "0" };
            //param = Calculate_YearMonth_ByText(this.txtEDOB.Text);
            //string vYear = param[0].ToString();
            //string vMonth = param[1].ToString();
            //this.txtEAgeY.Text = vYear;
            //this.txtEAgeM.Text = vMonth;
        }

        private Object[] Calculate_YearMonth_ByDate(DateTime vDate)
        {
            Object[] param = { "0", "0" };
            // Format safely for SQL using dd-MMM-yyyy to avoid MM/dd vs dd/MM culture crashes
            string formattedDate = vDate.ToString("dd-MMM-yyyy");
            string vYear = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Year('" + formattedDate + "',getdate())");
            string vMonth = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Month('" + formattedDate + "',getdate())");
            param[0] = vYear;
            param[1] = vMonth;
            return param;
        }

        private Object[] Calculate_YearMonth_ByText(String vDate)
        {
            Object[] param = { "0", "0" };
            DateTime parsedDate;
            if (DateTime.TryParse(vDate, out parsedDate))
            {
                string formattedDate = parsedDate.ToString("dd-MMM-yyyy");
                string vYear = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Year('" + formattedDate + "',getdate())");
                string vMonth = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Month('" + formattedDate + "',getdate())");
                param[0] = vYear;
                param[1] = vMonth;
            }
            return param;
        }

        private void txtNRegNo_Validated(object sender, EventArgs e)
        {
            this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where RegNo='" + this.txtNRegNo.Text + "' Or U_Preg_No='" + this.txtNRegNo.Text + "'");
            if (this.txtPatientID.Text != "")
            {
                string vName = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);
                MessageBox.Show("There is patient name with '" + vName + "' already exist!");
                return;
            }
        }

        private void chkNDischarge_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkNDischarge.Checked)
            {
                this.dtpNDisDate.Visible = true;
                this.lblNDisDate.Visible = true;
            }
            else
            {
                this.dtpNDisDate.Visible = false;
                this.lblNDisDate.Visible = false;
            }
        }

        private void chkNExpire_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkNExpire.Checked)
            {
                this.dtpNExpDate.Visible = true;
                this.lblNExpDate.Visible = true;
            }
            else
            {
                this.dtpNExpDate.Visible = false;
                this.lblNExpDate.Visible = false;
            }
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

        private void txtNAdmNo_Validated(object sender, EventArgs e)
        {
            this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where U_Admission_ID='" + this.txtNAdmNo.Text + "'");
            if (this.txtPatientID.Text != "")
            {
                string vName = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);
                MessageBox.Show("There is patient name with '" + vName + "' already exist!");
                return;
            }
        }

        private void txtERegNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnPatientSearch_Click(null, null);
            }
        }

        private void txtEAdmNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnPatientSearch_Click(null, null);
            }
        }
    }
}
