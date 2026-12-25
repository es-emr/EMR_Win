using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class Registration_Allergies : Form
    {
        private readonly int _editAllergyID = 0;

        private bool _isUpdatingChecks = false;

        DataTable dtReaction;
        BindingSource bsReaction;

        DataTable dtADrug;
        BindingSource bsADrug;

        DataTable dtAFood;
        BindingSource bsAFood;

        DataTable dtAOther;
        BindingSource bsAOther;

        // + ခလုတ် (အသစ်ထည့်ရန်)
        public Registration_Allergies() : this(0)
        {
        }

        // Grid Row Double-Click (ရှိပြီးသား Row တစ်ကြောင်းချင်း ပြန်ဖွင့်ပြင်ရန်)
        public Registration_Allergies(int allergyID)
        {
            InitializeComponent();
            _editAllergyID = allergyID;

            this.chkMild.CheckedChanged += Severity_CheckedChanged;
            this.chkModerate.CheckedChanged += Severity_CheckedChanged;
            this.chkSevere.CheckedChanged += Severity_CheckedChanged;

            this.checkedListBoxDrug.ItemCheck += Allergy_ItemCheck;
            this.checkedListBoxFood.ItemCheck += Allergy_ItemCheck;
            this.checkedListBoxOther.ItemCheck += Allergy_ItemCheck;

        }

        private void Registration_Allergies_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Allergy_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_isUpdatingChecks || e.NewValue != CheckState.Checked) return;

            CheckedListBox current = sender as CheckedListBox;
            if (current == null) return;

            try
            {
                _isUpdatingChecks = true;

                CheckedListBox[] allergyLists =
                {
            this.checkedListBoxDrug,
            this.checkedListBoxFood,
            this.checkedListBoxOther
        };

                foreach (CheckedListBox clb in allergyLists)
                {
                    for (int i = 0; i < clb.Items.Count; i++)
                    {
                        if (clb == current && i == e.Index) continue;

                        if (clb.GetItemChecked(i))
                        {
                            clb.SetItemChecked(i, false);
                        }
                    }
                }
            }
            finally
            {
                _isUpdatingChecks = false;
            }
        }

        private void Severity_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox current = sender as CheckBox;
            if (current == null || !current.Checked) return;

            if (current != this.chkMild) this.chkMild.Checked = false;
            if (current != this.chkModerate) this.chkModerate.Checked = false;
            if (current != this.chkSevere) this.chkSevere.Checked = false;
        }

        private int GetSelectedSeverityID()
        {
            if (this.chkMild.Checked) return 1;
            if (this.chkModerate.Checked) return 2;
            if (this.chkSevere.Checked) return 3;
            return 0;
        }

        private void Default_Load()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();

            // ၁။ Reactions Tmp ဖြည့်ခြင်း (အစမှာ Selected = 0)
            UtilitySql.ExecSql("Delete From Patient_Reaction_Tmp Where UserID = " + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql(
                "Insert Into Patient_Reaction_Tmp ([PatientID],[ReactionID],[ReactionName],[Selected],[Updated],[UserID]) " +
                "Select " + this.txtPatientID.Text + ",[ReactionID],isnull([ReactionName], ''), 0, 0, " + UtilitySystem.Sys_UserID +
                " From Reaction Order By ReactionName");

            // ၂။ Allergies Tmp ဖြည့်ခြင်း (အစမှာ Selected = 0)
            UtilitySql.ExecSql("Delete From Patient_Allergy_Detail_Tmp Where UserID = " + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql(
                "Insert Into Patient_Allergy_Detail_Tmp (P_Allergy_ID,[PatientID],[AllergyCategoryID],[AllergyID],[AllergyName],[Selected],[Updated],[UserID]) " +
                "Select 0," + this.txtPatientID.Text + ",AllergyCategoryID,[AllergyID],isnull([AllergyName], ''), 0, 0, " + UtilitySystem.Sys_UserID +
                " From Allergy Order By AllergyName");

            // ၃။ Row တစ်ကြောင်းကို ပြန်ဖွင့်တာ (Edit Mode) ဆိုမှ အဲဒီ AllergyID တစ်ခုတည်းရဲ့ Data ကို Selected=1 ပေးခြင်း
            if (_editAllergyID > 0)
            {
                UtilitySql.ExecSql(
                    "Update Patient_Reaction_Tmp Set Selected=1 " +
                    "From Patient_Reaction_Tmp tmp " +
                    "Join Patient_Allergy_Detail rfd On tmp.PatientID=rfd.PatientID And tmp.ReactionID=rfd.ReactionID " +
                    "Where tmp.PatientID=" + this.txtPatientID.Text +
                    " And rfd.AllergyID=" + _editAllergyID +
                    " And isnull(rfd.Deleted,0)=0 And tmp.UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql(
                    "Update Patient_Allergy_Detail_Tmp Set Selected=1 " +
                    "Where PatientID=" + this.txtPatientID.Text +
                    " And AllergyID=" + _editAllergyID +
                    " And UserID=" + UtilitySystem.Sys_UserID);
            }

            dtReaction = UtilitySql.GetDataTable("Select * From Patient_Reaction_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By ReactionName", fillOptions.normal);
            bsReaction = new BindingSource { DataSource = dtReaction };

            dtADrug = UtilitySql.GetDataTable("Select * From Patient_Allergy_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And AllergyCategoryID=1 Order By AllergyName", fillOptions.normal);
            bsADrug = new BindingSource { DataSource = dtADrug };

            dtAFood = UtilitySql.GetDataTable("Select * From Patient_Allergy_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And AllergyCategoryID=2 Order By AllergyName", fillOptions.normal);
            bsAFood = new BindingSource { DataSource = dtAFood };

            dtAOther = UtilitySql.GetDataTable("Select * From Patient_Allergy_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And AllergyCategoryID=3 Order By AllergyName", fillOptions.normal);
            bsAOther = new BindingSource { DataSource = dtAOther };

            this.checkedListBoxReaction.DataSource = bsReaction;
            this.checkedListBoxReaction.DisplayMember = "ReactionName";
            this.checkedListBoxReaction.ValueMember = "ReactionID";

            this.checkedListBoxDrug.DataSource = bsADrug;
            this.checkedListBoxDrug.DisplayMember = "AllergyName";
            this.checkedListBoxDrug.ValueMember = "AllergyID";

            this.checkedListBoxFood.DataSource = bsAFood;
            this.checkedListBoxFood.DisplayMember = "AllergyName";
            this.checkedListBoxFood.ValueMember = "AllergyID";

            this.checkedListBoxOther.DataSource = bsAOther;
            this.checkedListBoxOther.DisplayMember = "AllergyName";
            this.checkedListBoxOther.ValueMember = "AllergyID";

            SetCheckedItems(this.checkedListBoxReaction, dtReaction);
            SetCheckedItems(this.checkedListBoxDrug, dtADrug);
            SetCheckedItems(this.checkedListBoxFood, dtAFood);
            SetCheckedItems(this.checkedListBoxOther, dtAOther);

            Load_Severity_And_Remark();
            Select_Allergy_Tab();
        }

        private void SetCheckedItems(CheckedListBox clb, DataTable dt)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                bool isSelected = dt.Rows[i]["Selected"] != DBNull.Value &&
                                  Convert.ToBoolean(dt.Rows[i]["Selected"]);
                clb.SetItemChecked(i, isSelected);
            }
        }

        private void Load_Severity_And_Remark()
        {
            this.chkMild.Checked = false;
            this.chkModerate.Checked = false;
            this.chkSevere.Checked = false;
            this.txtRemark.Text = "";

            if (_editAllergyID <= 0) return;

            DataTable dt = UtilitySql.GetDataTable(
                "Select Top 1 ISNULL(SeverityID, 0) As SeverityID, ISNULL(Remark, '') As Remark " +
                "From Patient_Allergy " +
                "Where PatientID=" + this.txtPatientID.Text +
                " And AllergyID=" + _editAllergyID +
                " And isnull(Deleted,0)=0",
                fillOptions.normal);

            if (dt != null && dt.Rows.Count > 0)
            {
                int severityID = Convert.ToInt32(dt.Rows[0]["SeverityID"]);
                this.chkMild.Checked = (severityID == 1);
                this.chkModerate.Checked = (severityID == 2);
                this.chkSevere.Checked = (severityID == 3);
                this.txtRemark.Text = dt.Rows[0]["Remark"]?.ToString() ?? "";
            }
        }

        private void Select_Allergy_Tab()
        {
            if (_editAllergyID <= 0) return;

            string strCat = UtilitySql.fExecSql("Select AllergyCategoryID From Allergy Where AllergyID=" + _editAllergyID);
            if (int.TryParse(strCat, out int catID))
            {
                if (catID == 1) this.tabAllergies.SelectedTab = this.tabDrug;
                else if (catID == 2) this.tabAllergies.SelectedTab = this.tabFood;
                else if (catID == 3) this.tabAllergies.SelectedTab = this.tabOther;
            }
        }

        private string SafeSql(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.Length > maxLen) text = text.Substring(0, maxLen);
            return text.Replace("'", "''");
        }

        private void CollectCheckedAllergies(CheckedListBox clb, List<KeyValuePair<int, string>> list)
        {
            foreach (object item in clb.CheckedItems)
            {
                if (item is DataRowView drv)
                {
                    int allergyID = Convert.ToInt32(drv["AllergyID"]);
                    string allergyName = drv["AllergyName"]?.ToString() ?? "";
                    list.Add(new KeyValuePair<int, string>(allergyID, allergyName));
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int patientID = Convert.ToInt32(this.txtPatientID.Text);
                int userID = UtilitySystem.Sys_UserID;
                int severityID = GetSelectedSeverityID();
                string remark = SafeSql(this.txtRemark.Text.Trim(), 50);
                string entryDate = DateTime.Now.ToString("dd/MM/yyyy");

                var selectedAllergies = new List<KeyValuePair<int, string>>();
                CollectCheckedAllergies(this.checkedListBoxDrug, selectedAllergies);
                CollectCheckedAllergies(this.checkedListBoxFood, selectedAllergies);
                CollectCheckedAllergies(this.checkedListBoxOther, selectedAllergies);

                if (selectedAllergies.Count == 0)
                {
                    MessageBox.Show("Please select at least one allergy.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedReactionIDs = new List<int>();
                var selectedReactionNames = new List<string>();
                foreach (object item in this.checkedListBoxReaction.CheckedItems)
                {
                    if (item is DataRowView drv)
                    {
                        selectedReactionIDs.Add(Convert.ToInt32(drv["ReactionID"]));
                        selectedReactionNames.Add(drv["ReactionName"]?.ToString() ?? "");
                    }
                }
                string reactionsText = SafeSql(string.Join(", ", selectedReactionNames), 50);

                string regNo = SafeSql(UtilitySql.fExecSql("Select isnull(RegNo,'') From Patient Where PatientID=" + patientID), 50);
                string uCode = SafeSql(UtilitySql.fExecSql("Select isnull(UCode,'') From Patient Where PatientID=" + patientID), 10);
                string strAdm = UtilitySql.fExecSql("Select isnull(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
                int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

                // Edit Mode မှာ အရင် Allergy ကို ဖြုတ်ပြီး အခြားတစ်ခု ပြောင်းရွေးလိုက်ရင် အဟောင်းကို Soft Delete လုပ်ခြင်း
                if (_editAllergyID > 0 && !selectedAllergies.Any(x => x.Key == _editAllergyID))
                {
                    UtilitySql.ExecSql(
                        "Update Patient_Allergy Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                        " Where PatientID=" + patientID + " And AllergyID=" + _editAllergyID);

                    UtilitySql.ExecSql(
                        "Update Patient_Allergy_Detail Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                        " Where PatientID=" + patientID + " And AllergyID=" + _editAllergyID);
                }

                UtilitySql.ExecSql("Delete From Patient_Allergy_Tmp Where UserID=" + userID);

                string strMaxID = UtilitySql.fExecSql("Select isnull(Max(P_Allergy_ID), 0) From Patient_Allergy_Detail");
                int nextDetailID = int.TryParse(strMaxID, out int mId) ? mId : 0;

                foreach (var al in selectedAllergies)
                {
                    int allergyID = al.Key;
                    string allergyName = SafeSql(al.Value, 50);

                    UtilitySql.ExecSql(
                        "Insert Into Patient_Allergy_Tmp (AdmissionID, Allergies, AllergyID, EntryDate, EntryUserID, OtherAllergy, P_Allergy_ID, PatientID, Reactions, RegNo, Remark, SeverityID, UCode, Deleted, UserID) " +
                        "Values (" + admissionID + ", N'" + allergyName + "', " + allergyID + ", '" + entryDate + "', " + userID + ", '', 0, " + patientID + ", N'" + reactionsText + "', '" + regNo + "', N'" + remark + "', " + severityID + ", '" + uCode + "', 0, " + userID + ")");

                    string exists = UtilitySql.fExecSql("Select Count(*) From Patient_Allergy Where PatientID=" + patientID + " And AllergyID=" + allergyID);
                    if (exists != "" && Convert.ToInt32(exists) > 0)
                    {
                        UtilitySql.ExecSql(
                            "Update Patient_Allergy Set Allergies=N'" + allergyName + "', Reactions=N'" + reactionsText + "', SeverityID=" + severityID + ", Remark=N'" + remark + "', EntryDate='" + entryDate + "', EntryUserID=" + userID + ", Deleted=0, DeleteDT=NULL, DeleteUser=NULL " +
                            "Where PatientID=" + patientID + " And AllergyID=" + allergyID);
                    }
                    else
                    {
                        UtilitySql.ExecSql(
                            "Insert Into Patient_Allergy (AdmissionID, Allergies, AllergyID, EntryDate, EntryUserID, OtherAllergy, P_Allergy_ID, PatientID, Reactions, RegNo, Remark, SeverityID, UCode, Deleted) " +
                            "Values (" + admissionID + ", N'" + allergyName + "', " + allergyID + ", '" + entryDate + "', " + userID + ", '', 0, " + patientID + ", N'" + reactionsText + "', '" + regNo + "', N'" + remark + "', " + severityID + ", '" + uCode + "', 0)");
                    }

                    UtilitySql.ExecSql("Delete From Patient_Allergy_Detail Where PatientID=" + patientID + " And AllergyID=" + allergyID);

                    if (selectedReactionIDs.Count > 0)
                    {
                        foreach (int reactionID in selectedReactionIDs)
                        {
                            nextDetailID++;
                            UtilitySql.ExecSql(
                                "Insert Into Patient_Allergy_Detail (AdmissionID, AllergyID, OtherReaction, P_Allergy_ID, PatientID, ReactionID, RegNo, UCode, Deleted) " +
                                "Values (" + admissionID + ", " + allergyID + ", '', " + nextDetailID + ", " + patientID + ", " + reactionID + ", '" + regNo + "', '" + uCode + "', 0)");
                        }
                    }
                    else
                    {
                        nextDetailID++;
                        UtilitySql.ExecSql(
                            "Insert Into Patient_Allergy_Detail (AdmissionID, AllergyID, OtherReaction, P_Allergy_ID, PatientID, ReactionID, RegNo, UCode, Deleted) " +
                            "Values (" + admissionID + ", " + allergyID + ", '', " + nextDetailID + ", " + patientID + ", 0, '" + regNo + "', '" + uCode + "', 0)");
                    }
                }

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}