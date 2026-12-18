using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class Medication_Browser : Form
    {
        private readonly int _patientID;
        private readonly int _consultID;
        private readonly int _medicineID;

        BindingSource bsList;
        DataTable dtList;

        public Medication_Browser() : this(UtilitySystem.Sys_PatientID, UtilitySystem.Sys_ConsultID, UtilitySystem.Sys_SelectedID)
        {
        }

        public Medication_Browser(int patientID, int consultID, int medicineID)
        {
            InitializeComponent();
            _patientID = patientID;
            _consultID = consultID;
            _medicineID = medicineID;

            this.lblAdd.Click += btnAdd_Click;
            this.lblClose.Click += btnClose_Click;
            this.dgvMedication.CellDoubleClick += dgvMedication_CellClick;
        }

        private void Medication_Browser_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Load_Default();
        }

        private void Customize_Theme()
        {
            try
            {
                gPanelHeader.Color1 = Color.FromArgb(75, 178, 249);
                gPanelHeader.Color2 = Color.FromArgb(130, 220, 212);
                gPanelHeader.Angle = 90f;

                pBLeft.Color1 = Color.Azure;
                pBLeft.Color2 = Color.CadetBlue;
                pBLeft.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private string SafeSql(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = text.Trim();
            if (text.Length > maxLen) text = text.Substring(0, maxLen);
            return text.Replace("'", "''");
        }

        private int GetComboInt(ComboBox cbo)
        {
            if (cbo.SelectedValue == null || cbo.SelectedValue is DataRowView) return 0;
            return int.TryParse(cbo.SelectedValue.ToString(), out int val) ? val : 0;
        }

        private void Load_Default()
        {
            UtilitySystem.ChkSkip = true;

            this.txtMedicineID.Visible = false;
            this.txtMedicineType.Visible = false;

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

            this.cmbType.DataSource = UtilitySql.GetDataTable("Select 0 As Type_ID, '' As Type_Name Union Select Type_id As Type_ID, Type_Name From Medicine_Type Order By Type_Name", fillOptions.normal);
            this.cmbType.ValueMember = "Type_ID";
            this.cmbType.DisplayMember = "Type_Name";

            this.cboFUnit.DataSource = UtilitySql.GetDataTable(
                                        "Select FUnit_ID, ISNULL(FUnit_Name, '') As FUnit_Name From Frequency_Unit Where ISNULL(Active, 1) <> 0 Order By FUnit_ID",
                                        fillOptions.normal);
            this.cboFUnit.ValueMember = "FUnit_ID";
            this.cboFUnit.DisplayMember = "FUnit_Name";

            this.dgvMedication.AutoGenerateColumns = false;
            this.dgvMedication.ReadOnly = true;
            this.dgvMedication.AllowUserToAddRows = false;
            this.dgvMedication.AllowUserToDeleteRows = false;
            this.dgvMedication.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (_medicineID > 0)
            {
                txtCode.Text = UtilitySql.fExecSql("Select Code From Medicine Where Medicine_ID=" + _medicineID);
                btnRefresh_Click(null, null);
            }
            else
            {
                btnClear_Click(null, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(this.txtMedicineID.Text.Trim(), out int vMedicineID) || vMedicineID <= 0)
                {
                    MessageBox.Show("Please select a medicine first.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string vCode = SafeSql(this.txtCode.Text, 10);
                string vDesp = SafeSql(this.txtDesp.Text, 50);
                string vSpecification = SafeSql(this.txtSpecification.Text, 50);
                string vFreqUnit = SafeSql(this.cboFUnit.Text, 50);

                int vDose = int.TryParse(this.txtDose.Text.Trim(), out int d) ? d : 0;
                int vFreq = int.TryParse(this.txtFreq.Text.Trim(), out int f) ? f : 0;
                int vNumOfDay = int.TryParse(this.txtNumOfDay.Text.Trim(), out int n) ? n : 1;
                int vType = int.TryParse(this.txtMedicineType.Text.Trim(), out int t) ? t : 0;

                int vNewID = 0;
                object[] param = { "MedicationID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());

                int vPatientId = _patientID > 0 ? _patientID : UtilitySystem.Sys_PatientID;
                string vRegNo = SafeSql(UtilitySql.fExecSql("Select ISNULL(RegNo, '') From Patient Where PatientID=" + vPatientId), 50);
                string strAdm = UtilitySql.fExecSql("Select ISNULL(ADMISSION_ID, 0) From Patient Where PatientID=" + vPatientId);
                int vAdmNo = int.TryParse(strAdm, out int adm) ? adm : 0;

                // Consultation Medication ရော Current Medication (ConsultID = 0) ပါ Medication_Tmp ထဲ ထည့်ခြင်း
                UtilitySql.ExecSql(
                    "Insert Into Medication_Tmp (MedicationID, MedicineID, Code, Desp, Dose, Frequency, Frequency_Unit, NumOfDay, Specification, Medicine_Type_ID, RegDate, PatientID, RegNo, AdmissionID, ConsultID, Deleted, UserID, Updated) " +
                    "Values (" + vNewID + ", " + vMedicineID + ", N'" + vCode + "', N'" + vDesp + "', " + vDose + ", " + vFreq + ", N'" + vFreqUnit + "', " + vNumOfDay + ", N'" + vSpecification + "', " + vType + ", '" + DateTime.Today.ToString("dd-MMM-yyyy") + "', " + vPatientId + ", N'" + vRegNo + "', " + vAdmNo + ", " + _consultID + ", 0, " + UtilitySystem.Sys_UserID + ", 1)");

                UtilitySystem.ChkSkip = false;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtMedDesc.Text = "";
            if (this.cmbBrand.Items.Count > 0) this.cmbBrand.SelectedIndex = 0;
            if (this.cmbChemical.Items.Count > 0) this.cmbChemical.SelectedIndex = 0;
            if (this.cmbCountry.Items.Count > 0) this.cmbCountry.SelectedIndex = 0;
            if (this.cmbGeneric.Items.Count > 0) this.cmbGeneric.SelectedIndex = 0;
            if (this.cmbType.Items.Count > 0) this.cmbType.SelectedIndex = 0;
            this.chkActive.Checked = true;

            btnRefresh_Click(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string vWhere = this.chkActive.Checked
                ? " Where isnull(Active,1)<>0"
                : " Where isnull(Active,1)=0";

            if (!string.IsNullOrWhiteSpace(this.txtMedDesc.Text))
            {
                string kw = SafeSql(this.txtMedDesc.Text, 50);
                vWhere += " And (Code Like N'%" + kw + "%')";
            }

            if (!string.IsNullOrWhiteSpace(this.txtMedDesc.Text))
            {
                string kw = SafeSql(this.txtMedDesc.Text, 50);
                vWhere += " And (Medicine_Name Like N'%" + kw + "%')";
            }

            int brandID = GetComboInt(this.cmbBrand);
            if (brandID > 0) vWhere += " And Brand_ID = " + brandID;

            int chemicalID = GetComboInt(this.cmbChemical);
            if (chemicalID > 0) vWhere += " And Chemical_ID = " + chemicalID;

            int countryID = GetComboInt(this.cmbCountry);
            if (countryID > 0) vWhere += " And Country_ID = " + countryID;

            int genericID = GetComboInt(this.cmbGeneric);
            if (genericID > 0) vWhere += " And Generic_ID = " + genericID;

            int typeID = GetComboInt(this.cmbType);
            if (typeID > 0) vWhere += " And Type_ID = " + typeID;

            int userID = UtilitySystem.Sys_UserID;

            UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID = " + userID);

            UtilitySql.ExecSql(
                "Insert Into Medicine_Tmp (Active, Brand_ID, Chemical_ID, Code, Country_ID, Def_Bd, Def_Dose, Def_Frequency, Def_Frequency_Unit, Def_NumOfDay, Def_Od, Def_Specification, Generic_ID, Medicine_ID, Medicine_Name, Type_ID, UserID, Updated) " +
                "Select Active, Brand_ID, Chemical_ID, Code, Country_ID, Def_Bd, Def_Dose, Def_Frequency, Def_Frequency_Unit, Def_NumOfDay, Def_Od, Def_Specification, Generic_ID, Medicine_ID, Medicine_Name, Type_ID, " + userID + ", 0 " +
                "From Medicine " + vWhere + " Order By Code, Medicine_Name");

            UtilitySql.ExecSql("Update Medicine_Tmp Set Brand_Name = b.Brand_Name From Medicine_Tmp m Join Medicine_Brand b On m.Brand_ID=b.Brand_ID Where m.UserID=" + userID);
            UtilitySql.ExecSql("Update Medicine_Tmp Set Chemical_Name = c.Chemical_Name From Medicine_Tmp m Join Medicine_Chemical c On m.Chemical_ID=c.Chemical_ID Where m.UserID=" + userID);
            UtilitySql.ExecSql("Update Medicine_Tmp Set Country_Name = c.Country_Name From Medicine_Tmp m Join Country c On m.Country_ID=c.Country_ID Where m.UserID=" + userID);
            UtilitySql.ExecSql("Update Medicine_Tmp Set Generic_Name = g.Generic_Name From Medicine_Tmp m Join Generic g On m.Generic_ID=g.Generic_ID Where m.UserID=" + userID);
            UtilitySql.ExecSql("Update Medicine_Tmp Set Type_Name = t.Type_Name From Medicine_Tmp m Join Medicine_Type t On m.Type_ID=t.Type_id Where m.UserID=" + userID);

            bsList = new BindingSource();
            dtList = UtilitySql.GetDataTable("Select * From Medicine_Tmp Where UserID = " + userID + " Order By Code, Medicine_Name", fillOptions.normal);
            bsList.DataSource = dtList;
            this.dgvMedication.DataSource = bsList;
        }


        private void dgvMedication_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dgvMedication.Rows[e.RowIndex].IsNewRow) return;

            if (this.dgvMedication.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
            {
                this.txtMedicineID.Text = drv["Medicine_ID"] == DBNull.Value ? "" : drv["Medicine_ID"].ToString();
                this.txtMedicineType.Text = drv["Type_ID"] == DBNull.Value ? "0" : drv["Type_ID"].ToString();
                this.txtCode.Text = drv["Code"] == DBNull.Value ? "" : drv["Code"].ToString();
                this.txtDesp.Text = drv["Medicine_Name"] == DBNull.Value ? "" : drv["Medicine_Name"].ToString();
                this.txtDose.Text = drv["Def_Dose"] == DBNull.Value ? "" : drv["Def_Dose"].ToString();
                this.txtFreq.Text = drv["Def_Frequency"] == DBNull.Value ? "" : drv["Def_Frequency"].ToString();
                this.txtNumOfDay.Text = drv["Def_NumOfDay"] == DBNull.Value ? "" : drv["Def_NumOfDay"].ToString();
                this.txtSpecification.Text = drv["Def_Specification"] == DBNull.Value ? "" : drv["Def_Specification"].ToString();

                string defUnit = drv["Def_Frequency_Unit"] == DBNull.Value ? "" : drv["Def_Frequency_Unit"].ToString().Trim();
                if (!string.IsNullOrEmpty(defUnit))
                {
                    int idx = this.cboFUnit.FindStringExact(defUnit);
                    if (idx >= 0) this.cboFUnit.SelectedIndex = idx;
                    else this.cboFUnit.Text = defUnit;
                }
                else if (this.cboFUnit.Items.Count > 0)
                {
                    this.cboFUnit.SelectedIndex = 0;
                }
            }
        }

        private void dgvMedication_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
