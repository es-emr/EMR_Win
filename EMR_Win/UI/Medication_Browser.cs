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
    public partial class Medication_Browser : Form
    {
        BindingSource bsList;
        DataTable dtList;

        public Medication_Browser()
        {
            InitializeComponent();
        }

        private void Medication_Browser_Load(object sender, EventArgs e)
        {
            Load_Default();
        }

        private void Load_Default()
        {
            UtilitySystem.ChkSkip = true;

            this.cmbChemical.DataSource = UtilitySql.GetDataTable("Select 0 As Chemical_ID, '' As Chemical_Name Union Select Chemical_ID, Chemical_Name From Medicine_Chemical Order By Chemical_Name", fillOptions.normal);
            this.cmbChemical.ValueMember = "Chemical_ID";
            this.cmbChemical.DisplayMember = "Chemical_Name";

            this.cmbGeneric.DataSource = UtilitySql.GetDataTable("Select 0 As Generic_ID, '' As Generic_Name Union Select Generic_ID, Generic_Name From Generic Order By Generic_Name", fillOptions.normal);
            this.cmbGeneric.ValueMember = "Generic_ID";
            this.cmbGeneric.DisplayMember = "Generic_Name";

            this.cmbBrand.DataSource = UtilitySql.GetDataTable("Select 0 As Brand_ID, '' As Brand_Name Union Select Brand_ID, Brand_Name From Medicine_Brand Order By Brand_Name", fillOptions.normal);
            this.cmbBrand.ValueMember = "Brand_ID";
            this.cmbBrand.DisplayMember = "Brand_Name";

            this.cmbCountry.DataSource = UtilitySql.GetDataTable("Select 0 As Country_ID, '' As Country_Name Union Select Country_ID, Country_Name From Country Order By Country_Name", fillOptions.normal);
            this.cmbCountry.ValueMember = "Country_ID";
            this.cmbCountry.DisplayMember = "Country_Name";

            this.cmbType.DataSource = UtilitySql.GetDataTable("Select 0 As Type_ID, '' As Type_Name Union Select Type_ID, Type_Name From Medicine_Type Order By Type_Name", fillOptions.normal);
            this.cmbType.ValueMember = "Type_ID";
            this.cmbType.DisplayMember = "Type_Name";

            this.cboFUnit.DataSource = UtilitySql.GetDataTable("Select 0 As FUnit_ID, '' As FUnit_Name Union Select FUnit_ID, FUnit_Name From Frequency_Unity Order By FUnit_Name", fillOptions.normal);
            this.cboFUnit.ValueMember = "FUnit_ID";
            this.cboFUnit.DisplayMember = "FUnit_Name";

            this.dgvMedication.AutoGenerateColumns = false;

            btnClear_Click(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var vMedicineID = txtMedicineID.Text;
            var vCode = txtCode.Text;
            var vDesp = txtDesp.Text;
            var vDose = txtDose.Text;
            var vNumOfDay = txtNumOfDay.Text;
            var vFreq = txtFreq.Text;
            var vFreqUnit = cboFUnit.SelectedValue.ToString();
            var vSpecification = txtSpecification.Text;
            var vType = txtMedicineType.Text;

            int vNewID = 0;
            Object[] param = { "MedicationID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            vNewID = Convert.ToInt32(param[1].ToString());

            var vPatientId = UtilitySystem.Sys_SelectedPatientID;
            var vRegNo = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + vPatientId);
            vRegNo = string.IsNullOrEmpty(vRegNo) ? "0" : vRegNo; 
            var vAdmNo = UtilitySql.fExecSql("Select Admission_ID From Patient Where PatientID=" + vPatientId);
            vAdmNo = string.IsNullOrEmpty(vAdmNo) ? "0" : vAdmNo;
            var vConsultID = UtilitySystem.Sys_SelectedConsultID;
            vConsultID = string.IsNullOrEmpty(vConsultID.ToString()) ? 0 : vConsultID;

            UtilitySql.ExecSql("Insert Into Medication_Tmp (MedicationID, MedicineID, Code, Desp, Dose, Frequency, Frequency_Unit, NumOfDay, Specification, Medicine_Type_ID, PatientID, RegNo, AdmissionID, ConsultID, UserID, Updated) " +
                            " Values(" + vNewID + ", " + vMedicineID + ", '" + vCode + "', '" + vDesp + "', " + vDose + ", " + vFreq + ", " + vFreqUnit + ", " + vNumOfDay + ", '" + vSpecification + "', " + vType + ", " + vPatientId + ", " + vRegNo + ", " + vAdmNo + ", " + vConsultID + ", " + UtilitySystem.Sys_UserID + ", 1)");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMedDesc.Text = null;
            cmbBrand.Text = null;
            cmbChemical.Text = null;
            cmbCountry.Text = null;
            cmbGeneric.Text = null;
            cmbType.Text = null;
            chkActive.Checked = true;
            btnRefresh_Click(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string vWhere = "";

            if (chkActive.Checked)
            {
                vWhere = " Where isnull(Active,1)<>0";
            }
            else
            {
                vWhere = " Where isnull(Active,1)=0";
            }

            if (!string.IsNullOrEmpty(txtMedDesc.Text))
            {
                vWhere = vWhere + " And Medicine_Name Like '%" + txtMedDesc.Text + "%'";
            }
            if (!string.IsNullOrEmpty(cmbBrand.Text))
            {
                vWhere = vWhere + " And Brand_ID = " + cmbBrand.SelectedValue.ToString();
            }
            if (!string.IsNullOrEmpty(cmbChemical.Text))
            {
                vWhere = vWhere + " And Chemical_ID = " + cmbChemical.SelectedValue.ToString();
            }
            if (!string.IsNullOrEmpty(cmbCountry.Text))
            {
                vWhere = vWhere + " And Country_ID = " + cmbCountry.SelectedValue.ToString();
            }
            if (!string.IsNullOrEmpty(cmbGeneric.Text))
            {
                vWhere = vWhere + " And Generic_ID = " + cmbGeneric.SelectedValue.ToString();
            }
            if (!string.IsNullOrEmpty(cmbType.Text))
            {
                vWhere = vWhere + " And Type_ID = " + cmbType.SelectedValue.ToString();
            }
            cmbBrand.Text = null;
            cmbChemical.Text = null;
            cmbCountry.Text = null;
            cmbGeneric.Text = null;
            cmbType.Text = null;

            bsList = new BindingSource();
            dtList = new DataTable();

            UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Medicinie_Tmp (Active, Brand_ID, Chemical_ID, Code, Country_ID, Def_Bd, Def_Dose, Def_Frequency, Def_Frequency_Unit, Def_NumOfDay, Def_Od, Def_Specification, Generic_ID, Medicine_ID, Medicine_Name, Type_ID, UserID, Updateed)" +
                            " Select Active, Brand_ID, Chemical_ID, Code, Country_ID, Def_Bd, Def_Dose, Def_Frequency, Def_Frequency_Unit, Def_NumOfDay, Def_Od, Def_Specification, Generic_ID, Medicine_ID, Medicine_Name, Type_ID, " + UtilitySystem.Sys_UserID + ", 0 " +
                            " From Medicine " + vWhere + " Order By Code, Medicine_Name");

            UtilitySql.ExecSql("Update Medicinie_Tmp Set Brand_Name = b.Brand_Name From Medicinie_Tmp m Join Brand b On m.Brand_ID=b.Brand_ID Where m.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Update Medicinie_Tmp Set Chemical_Name = c.Chemical_Name From Medicinie_Tmp m Join Chemical c On m.Chemical_ID=c.Chemical_ID Where m.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Update Medicinie_Tmp Set Country_Name = c.Country_Name From Medicinie_Tmp m Join Country c On m.Country_ID=c.Country_ID Where m.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Update Medicinie_Tmp Set Generic_Name = g.Generic_Name From Medicinie_Tmp m Join Generic g On m.Generic_ID=g.Generic_ID Where m.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Update Medicinie_Tmp Set Type_Name = t.Type_Name From Medicinie_Tmp m Join Medicine_Type t On m.Type_ID=t.Type_ID Where m.UserID=" + UtilitySystem.Sys_UserID);

            dtList = UtilitySql.GetDataTable("Select * From Medicine_Tmp Where UserID = " + UtilitySystem.Sys_UserID + " Order By Code, Medicine_Name", fillOptions.normal);
            bsList.DataSource = dtList;
            dgvMedication.DataSource = bsList;
        }

        private void dgvMedication_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string Medicine_ID = dgvMedication.CurrentRow.Cells["colMedicineID"].Value.ToString();
            string Code = dgvMedication.CurrentRow.Cells["colCode"].Value.ToString();
            string Medicine_Name = dgvMedication.CurrentRow.Cells["colMedicineName"].Value.ToString();
            string Chemical_Name = dgvMedication.CurrentRow.Cells["colChemicalName"].Value.ToString();
            string Generic_Name = dgvMedication.CurrentRow.Cells["colGenericName"].Value.ToString();
            string Brand_Name = dgvMedication.CurrentRow.Cells["colBrandName"].Value.ToString();
            string Country_Name = dgvMedication.CurrentRow.Cells["colCountryName"].Value.ToString();
            string Type_ID = dgvMedication.CurrentRow.Cells["colTypeID"].Value.ToString();
            string Type_Name = dgvMedication.CurrentRow.Cells["colTypeName"].Value.ToString();
            string NumOfDay = dgvMedication.CurrentRow.Cells["colNumOfDay"].Value.ToString();
            
            txtMedicineID.Text = Medicine_ID;
            txtCode.Text = Code;
            txtDesp.Text = Medicine_Name;
            txtNumOfDay.Text = NumOfDay;
        }
    }
}
