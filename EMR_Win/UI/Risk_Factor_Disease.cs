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
    public partial class Risk_Factor_Disease : Form
    {
        BindingSource bsEntryTmp;
        DataTable dtEntryTmp;

        BindingSource bsEntryDetTmp;
        DataTable dtEntryDetTmp;

        public Risk_Factor_Disease()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Risk_Factor_Disease_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            Reload_Data();
        }

        private void Default_Load()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();

            UtilitySql.ExecSql("Delete From Risk_Factors_Diseases_Tmp Where UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(" Insert Into Risk_Factors_Diseases_Tmp ([PatientID],[ConsultID],[DiseaseID],[DiseaseName],[IsSelected],[Updated],[UserID]) " +
                            " Select " + this.txtPatientID.Text + ",0,[DiseaseID],isnull([Name], ''), 0, 0, " + UtilitySystem.Sys_UserID +
                            " From Disease Where IsNull(Active,0)<>0 Order By Name");

            UtilitySql.ExecSql("Update Risk_Factors_Diseases_Tmp Set IsSelected=1 From Risk_Factors_Diseases_Tmp tmp Join Risk_Factors_Diseases rfd On tmp.PatientID=rfd.PatientID And tmp.DiseaseID=rfd.DiseaseeID " +
                            " Where tmp.PatientID=" + this.txtPatientID.Text + " And UserID=" + UtilitySystem.Sys_UserID);

            dtEntryTmp = UtilitySql.GetDataTable("SELECT * FROM Risk_Factors_Diseases_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID + " Order By DiseaseName", fillOptions.normal);
            bsEntryTmp.DataSource = dtEntryTmp;

            this.chkListLeft.DataSource = bsEntryTmp;
            this.chkListLeft.DisplayMember = "DiseaseName";
            this.chkListLeft.ValueMember = "IsSelected";
            this.chkListLeft.Refresh();

            UtilitySql.ExecSql("Delete From Risk_Factors_Exams_Tmp Where UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(" Insert Into Risk_Factors_Exams_Tmp ([PatientID],[ConsultID],[DiseaseID],[ExamID],[ExamName],[NA],[Date],[Updated],[UserID]) " +
                            " Select " + this.txtPatientID.Text + ",0,null,ExamID,isnull([Name], ''), 1, getdate(), 0, " + UtilitySystem.Sys_UserID +
                            " From Exam_Test Where IsNull(Active,0)<>0 Order By Name");

            this.dgvExam.AutoGenerateColumns = false;

            dtEntryDetTmp = new DataTable();
            dtEntryDetTmp = UtilitySql.GetDataTable("Select * From Risk_Factors_Exams_Tmp Where UserID=" + UtilitySystem.Sys_UserID, 0);
            bsEntryDetTmp = new BindingSource();
            bsEntryDetTmp.DataSource = dtEntryDetTmp;
            this.dgvExam.DataSource = bsEntryDetTmp;
        }

        private void Reload_Data()
        {
            string vDiseaseID = this.txtDiseaseID.Text;
            vDiseaseID = vDiseaseID != "" ? vDiseaseID : "0";
            dtEntryTmp = new DataTable();
            dtEntryTmp = UtilitySql.GetDataTable("Select * From Risk_Factors_Exams_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DiseaseID=" + vDiseaseID, 0);
            bsEntryTmp = new BindingSource();
            bsEntryTmp.DataSource = dtEntryTmp;
            this.dgvExam.DataSource = bsEntryTmp;
        }

        private void chkListLeft_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int getIndex;
            string getValue;

            if (dtEntryTmp.Rows.Count == 0)
                return;

            if (e.NewValue == CheckState.Checked)
            {
                getIndex = e.Index;
                getValue = dtEntryTmp.Rows[getIndex]["DiseaseID"].ToString();
                this.txtDiseaseID.Text = getValue;

                UtilitySql.ExecSql("Update Risk_Factors_Diseases_Tmp Set IsSelected=1, Updated=1 Where DiseaseID=" + getValue + " And UserID=" + UtilitySystem.Sys_UserID);

                //Reload_Data();
            }
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {

        }
    }
}
