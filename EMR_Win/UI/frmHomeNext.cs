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
    public partial class frmHomeNext : Form
    {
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
            int vPatientID = 0;
            int NewTranID = 0;
            string strRegNo = "", strName = "", strGender = "2", strAge = "null", strAgeM = "null", strDoctor = "null", strProcedure = "null", strType = "null";

            Object[] paramTran = { "ConsultID", NewTranID };
            UtilitySql.ReturnProcedure("GetLastID", paramTran);
            NewTranID = Int32.Parse(paramTran[1].ToString());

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
                                " Values (" + vPatientID + ", '" + strRegNo + "', '" + dtpNRegDate.Value.ToString("dd-MMM-yyyy") + "', '" + dtpNRegDate.Value.ToString("dd-MMM-yyyy") + "', " + 
                                " " + strGender + ", " + strAge + ", " + strAgeM + ", '" + dtpNDOB.Value.ToString("dd-MMM-yyyy") + "', " + strDoctor + ", " + strProcedure + ", " + 
                                " '" + dtpNDisDate.Value.ToString("dd-MMM-yyyy") + "', '" + dtpNExpDate.Value.ToString("dd-MMM-yyyy") + "', " + UtilitySystem.Sys_UserID + ", 0)");

                UtilitySql.AppendProcedure("Patient_Confirm", this.txtPatientID.Text, UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Consult_His (PatientID, ConsultID, ConsultNo, CDate, CTime, ConsultType, PatientType, EntryType, " +
                                " DoctorID, Procedure_ID, Edited, Deleted, CreateDT, CreateUser) " +
                                " Values(" + vPatientID + ", " + NewTranID + ", " + NewTranID + ", '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', 1, " + strType + ", 1, " +
                                " " + strDoctor + ", " + strProcedure + ", 0, 0, getdate(), " + UtilitySystem.Sys_UserID + ") ");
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
                                " Sex = " + strGender + ", Age= " + strAge + ", Age_Month=" + strAgeM + ", Date_Of_Birth='" + this.dtpEDOB.Value.ToString("dd-MMM-yyyy") + "', " +
                                " Doctor_ID=" + strDoctor + ", Procedure_ID=" + strProcedure + ", Dis_Date='" + this.dtpEDisDate.Value.ToString("dd-MMM-yyyy") + "', Exp_Date='" + this.dtpEExpDate.Value.ToString("dd-MMM-yyyy") + "' " +
                                " Where PatientID=" + vPatientID);

                UtilitySql.ExecSql("Insert Into Consult_His (PatientID, ConsultID, ConsultNo, CDate, CTime, ConsultType, PatientType, EntryType, " +
                                " DoctorID, Procedure_ID, Edited, Deleted, CreateDT, CreateUser) " +
                                " Values(" + vPatientID + ", " + NewTranID + ", " + NewTranID + ", '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', '" + this.dtpETranDate.Value.ToString("dd-MMM-yyyy") + "', 1, " + strType + ", 1, " +
                                " " + strDoctor + ", " + strProcedure + ", 0, 0, getdate(), " + UtilitySystem.Sys_UserID + ") ");
            }

            UtilitySystem.Sys_PatientID = Convert.ToInt32(vPatientID);
            UtilitySystem.ChkSkip = false;
            this.Close();
        }

        private void frmHomeNext_Load(object sender, EventArgs e)
        {
            UtilitySql.FillCombo(this.cboNDoctor, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cboNProcedure, "Procedure_ID", "Procedure_Name", "Select Procedure_ID, Procedure_Name From Procedure Where IsNull(Active,0)<>0 Order By Procedure_Name");
            UtilitySql.FillCombo(this.cboEDoctor, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Where IsNull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cboEProcedure, "Procedure_ID", "Procedure_Name", "Select Procedure_ID, Procedure_Name From Procedure Where IsNull(Active,0)<>0 Order By Procedure_Name");
        }

        private void txtERegNo_TextChanged(object sender, EventArgs e)
        {
            Search_RegNo();
        }

        private void Search_RegNo()
        {
            this.txtPatientID.Text = UtilitySql.fExecSql("Select Max(PatientID) From Patient Where RegNo='" + this.txtERegNo.Text + "'");
            if (this.txtPatientID.Text != "")
            {
                this.txtEName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID='" + this.txtPatientID.Text);
                string strGender = UtilitySql.fExecSql("Select SEX From Patient Where PatientID='" + this.txtPatientID.Text);
                if (strGender == "1")
                {
                    this.rdoEMale.Checked = true;
                }
                this.txtEAgeY.Text = UtilitySql.fExecSql("Select Age From Patient Where PatientID='" + this.txtPatientID.Text);
                this.txtEAgeM.Text = UtilitySql.fExecSql("Select Age_Month From Patient Where PatientID='" + this.txtPatientID.Text);
                string strDOB = UtilitySql.fExecSql("Select Date_Of_Birth From Patient Where PatientID='" + this.txtPatientID.Text);
                if (strDOB != "")
                {
                    this.dtpEDOB.Value = Convert.ToDateTime(strDOB);
                }
                string strRegDate = UtilitySql.fExecSql("Select REG_DATE From Patient Where PatientID='" + this.txtPatientID.Text);
                if (strRegDate != "")
                {
                    this.dtpERegDate.Value = Convert.ToDateTime(strRegDate);
                }

                this.cboEDoctor.SelectedValue = UtilitySql.fExecSql("Select Doctor_ID From Patient Where PatientID='" + this.txtPatientID.Text);
                this.cboEProcedure.SelectedValue = UtilitySql.fExecSql("Select Procedure_ID From Patient Where PatientID='" + this.txtPatientID.Text);

                string strDisDate = UtilitySql.fExecSql("Select DIS_DATE From Patient Where PatientID='" + this.txtPatientID.Text);
                if (strDisDate != "")
                {
                    this.dtpEDisDate.Value = Convert.ToDateTime(strDisDate);
                }
                string strExpDate = UtilitySql.fExecSql("Select EXP_DATE From Patient Where PatientID='" + this.txtPatientID.Text);
                if (strExpDate != "")
                {
                    this.dtpEExpDate.Value = Convert.ToDateTime(strExpDate);
                }
            }
            else
            {
                MessageBox.Show("Not Found Patient Record!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void txtNAgeY_TextChanged(object sender, EventArgs e)
        {
            string vYear = this.txtNAgeY.Text;
            string vMonth = this.txtNAgeM.Text;
            string vDate = Calculate_DOB(vYear, vMonth);
            this.dtpEDOB.Value = Convert.ToDateTime(vDate);
        }

        private void txtNAgeM_TextChanged(object sender, EventArgs e)
        {
            string vYear = this.txtNAgeY.Text;
            string vMonth = this.txtNAgeM.Text;
            string vDate = Calculate_DOB(vYear, vMonth);
            this.dtpEDOB.Value = Convert.ToDateTime(vDate);
        }

        private void txtEAgeY_TextChanged(object sender, EventArgs e)
        {
            string vYear = this.txtEAgeY.Text;
            string vMonth = this.txtEAgeM.Text;
            string vDate = Calculate_DOB(vYear, vMonth);
            this.dtpEDOB.Value = Convert.ToDateTime(vDate);
        }

        private void txtEAgeM_TextChanged(object sender, EventArgs e)
        {
            string vYear = this.txtEAgeY.Text;
            string vMonth = this.txtEAgeM.Text;
            string vDate = Calculate_DOB(vYear, vMonth);
            this.dtpEDOB.Value = Convert.ToDateTime(vDate);
        }

        private string Calculate_DOB(string vYear, string vMonth)
        {
            vYear = vYear == "" ? "0" : vYear;
            vMonth = vMonth == "" ? "0" : vMonth;

            string vDate = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Date(" + vYear + ", " + vMonth + ")");
            vDate = Convert.ToDateTime(vDate).ToString("yyyy-MM-dd");
            return vDate;
        }

        private void dtpNDOB_ValueChanged(object sender, EventArgs e)
        {
            Object[] param = { "0", "0" };
            param = Calculate_YearMonth(this.dtpNDOB.Value);
            string vYear = param[0].ToString();
            string vMonth = param[1].ToString();
            this.txtNAgeY.Text = vYear;
            this.txtNAgeM.Text = vMonth;
        }

        private void dtpEDOB_ValueChanged(object sender, EventArgs e)
        {
            Object[] param = { "0", "0" };
            param = Calculate_YearMonth(this.dtpEDOB.Value);
            string vYear = param[0].ToString();
            string vMonth = param[1].ToString();
            this.txtEAgeY.Text = vYear;
            this.txtEAgeM.Text = vMonth;
        }

        private Object[] Calculate_YearMonth(DateTime vDate)
        {
            Object[] param = { "0", "0" };
            string vYear = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Year('" + vDate + "',getdate())");
            string vMonth = UtilitySql.fExecSql(" Select dbo.DiffMonthDay_Month('" + vDate + "',getdate())");
            param[0] = vYear;
            param[1] = vMonth;
            return param;
        }
    }
}
