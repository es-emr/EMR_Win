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

namespace EMR_Win.UI
{
    public partial class frmPatientSummaryForm : Form
    {
        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;
        private frmMedicalRecordGI frmMedicalRecordGI;

        public frmPatientSummaryForm()
        {
            InitializeComponent();
        }

        public frmPatientSummaryForm(frmMedicalRecordGI frmMedicalRecordGI)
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
            Customize_Theme();
            Default_Load();
            Bind_Data();
            Reload_Data();
        }

        private void Default_Load() 
        {
            
        }

        private void Bind_Data()
        {
            
        }

        private void Reload_Data()
        {
            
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

            int vNewID = 0;

            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.vTID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From PD_Photo_DBE_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From PD_DBE_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_DBE_Tmp (DocID, DocNo, DocDate, DocTime, PatientID, UserID, Updated) " +
                            " Values (" + vNewID + ", 'D-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bsEntryTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM PD_DBE_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

                UtilitySql.AppendProcedure("PD_DBE_Confirm", 0, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) as return1 From PD_DBE Where DocID = " + this.txtDocID.Text)) == 0)
            {
                MessageBox.Show("You need to fill complete data and save this entry first!", "Need To Confirm", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            UtilitySql.AppendProcedure("PD_DBE_Print", this.txtDocID.Text, UtilitySystem.Sys_UserID);

            //EMR_Win.Reports.Report_Viewer rptPrint = new EMR_Win.Reports.Report_Viewer("PD_DBE_Multi");
            //rptPrint.ShowDialog();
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
    }
}
