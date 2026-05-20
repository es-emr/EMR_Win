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
    public partial class frmMedicalRecordGI : Form
    {
        BindingSource bsEGD;
        DataTable dtEGD;

        BindingSource bsColono;
        DataTable dtColono;

        BindingSource bsERCP;
        DataTable dtERCP;

        BindingSource bsDBE;
        DataTable dtDBE;

        BindingSource bsEUS;
        DataTable dtEUS;

        public frmMedicalRecordGI()
        {
            InitializeComponent();
        }

        private void frmMedicalRecordGI_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            this.lblTitle.Text = UtilitySql.fExecSql("Select Title From System_Setting");

            this.lbName.Visible = false;
            this.lbGenderAge.Visible = false;

            this.dgvEGD.AutoGenerateColumns = false;
            this.dgvColono.AutoGenerateColumns = false;
            this.dgvERCP.AutoGenerateColumns = false;
            this.dgvDBE.AutoGenerateColumns = false;
            this.dgvEUS.AutoGenerateColumns = false;

            bsEGD = new BindingSource();
            dtEGD = new DataTable();

            dtEGD = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEGD.DataSource = dtEGD;
            dgvEGD.DataSource = bsEGD;

            bsColono = new BindingSource();
            dtColono = new DataTable();

            dtColono = UtilitySql.GetDataTable("Select * From PD_Colonoscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsColono.DataSource = dtColono;
            dgvColono.DataSource = bsColono;

            bsERCP = new BindingSource();
            dtERCP = new DataTable();

            dtERCP = UtilitySql.GetDataTable("Select * From PD_ERCP_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsERCP.DataSource = dtERCP;
            dgvERCP.DataSource = bsERCP;

            bsDBE = new BindingSource();
            dtDBE = new DataTable();

            dtDBE = UtilitySql.GetDataTable("Select * From PD_DBE_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsDBE.DataSource = dtDBE;
            dgvDBE.DataSource = bsDBE;

            bsEUS = new BindingSource();
            dtEUS = new DataTable();

            dtEUS = UtilitySql.GetDataTable("Select * From PD_EUS_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEUS.DataSource = dtEUS;
            dgvEUS.DataSource = bsEUS;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lbPatient_DoubleClick(object sender, EventArgs e)
        {
            this.txtPatient.Text = "";
            this.txtPatientID.Text = "0";
            this.txtDocID.Text = "0";
        }

        private void btnPatientSearch_Click(object sender, EventArgs e)
        {
            txtPatientID.Text = UtilitySql.fExecSql("Select PatientID From Patient Where RegNo='" + txtPatient.Text + "'");
            txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
            UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);

            if (this.txtPatientID.Text != "0")
            {
                int iPatientID = Convert.ToInt32(txtPatientID.Text);
                Search_Patient(iPatientID);
            }
            else
            {
                MessageBox.Show("Patient record not found!", UtilitySystem.Msg_Title);
                return;
            }
        }

        private void Search_Patient(int iPatientID) {
            this.lbName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
            UtilitySystem.Sys_PatientName = this.lbName.Text;
            string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);
            string strGender = UtilitySql.fExecSql("Select GenderName From Gender Where GenderID=" + strSex);
            string strAge = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + iPatientID);
            string strGA = strGender + " / " + strAge + " Yrs";
            this.lbGenderAge.Text = strGA;

            this.lbName.Visible = true;
            this.lbGenderAge.Visible = true;

            dtEGD = UtilitySql.GetDataTable("Select * From PD_Gastroscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEGD.DataSource = dtEGD;
            dgvEGD.DataSource = bsEGD;
            dgvEGD.Invalidate();
            dgvEGD.Refresh();

            dtColono = UtilitySql.GetDataTable("Select * From PD_Colonoscopy_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsColono.DataSource = dtColono;
            dgvColono.DataSource = bsColono;
            dgvColono.Invalidate();
            dgvColono.Refresh();

            dtERCP = UtilitySql.GetDataTable("Select * From PD_ERCP_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsERCP.DataSource = dtERCP;
            dgvERCP.DataSource = bsERCP;
            dgvERCP.Invalidate();
            dgvERCP.Refresh();

            dtDBE = UtilitySql.GetDataTable("Select * From PD_DBE_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsDBE.DataSource = dtDBE;
            dgvDBE.DataSource = bsDBE;
            dgvDBE.Invalidate();
            dgvDBE.Refresh();

            dtEUS = UtilitySql.GetDataTable("Select * From PD_EUS_List Where PatientID = " + UtilitySystem.Sys_PatientID + " Order By DocDate Desc, DocNo Desc", fillOptions.normal);
            bsEUS.DataSource = dtEUS;
            dgvEUS.DataSource = bsEUS;
            dgvEUS.Invalidate();
            dgvEUS.Refresh();
        }
    }
}
