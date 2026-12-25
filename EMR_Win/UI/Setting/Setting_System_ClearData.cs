using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI.Setting
{
    public partial class Setting_System_ClearData : Form
    {
        int _iType;

        public Setting_System_ClearData()
        {
            InitializeComponent();
        }

        public Setting_System_ClearData(int iType)
        {
            InitializeComponent();
            _iType = iType;
        }

        private void Setting_System_ClearData_Load(object sender, EventArgs e)
        {
            if (_iType== 1)
            {
                this.chkAllSetting.Checked = true;
                chkAllSetting_CheckedChanged(null, null);
            }
            else if (_iType == 2)
            {
                this.chkAllEntry.Checked = true;
                chkAllEntry_CheckedChanged(null, null);
            }
            else if (_iType == 3)
            {
                this.chkAllSetting.Checked = true;
                chkAllSetting_CheckedChanged(null, null);
                this.chkAllEntry.Checked = true;
                chkAllEntry_CheckedChanged(null, null);
            }
            else
            {

            }
        }

        private void chkAllSetting_CheckedChanged(object sender, EventArgs e)
        {
            bool chk = chkAllSetting.Checked;
            this.chkSettingAllergy.Checked = chk;
            this.chkSettingAllergyCategory.Checked = chk;
            this.chkSettingBranch.Checked = chk;
            this.chkSettingCategory.Checked = chk;
            this.chkSettingCity.Checked = chk;
            this.chkSettingDepartment.Checked = chk;
            this.chkSettingDisease.Checked = chk;
            this.chkSettingDoctor.Checked = chk;
            this.chkSettingDType.Checked = chk;
            this.chkSettingExamTest.Checked = chk;
            this.chkSettingInfection.Checked = chk;
            this.chkSettingMedicine.Checked = chk;
            this.chkSettingNation.Checked = chk;
            this.chkSettingOType.Checked = chk;
            this.chkSettingPerson.Checked = chk;
            this.chkSettingPLabel.Checked = chk;
            this.chkSettingProcedure.Checked = chk;
            this.chkSettingSType.Checked = chk;
            this.chkSettingUser.Checked = chk;
            this.chkSettingVillage.Checked = chk;
            this.chkSettingWard.Checked = chk;

        }

        private void chkAllEntry_CheckedChanged(object sender, EventArgs e)
        {
            bool chk = chkAllEntry.Checked;
            this.chkEntryBooking.Checked = chk;
            this.chkEntryPatientDoc.Checked = chk;
            this.chkEntryPatientReg.Checked = chk;
            this.chkEntryPhoto.Checked = chk;
            this.chkEntryVisit.Checked = chk;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to continue? This process cannot be post back!", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2 ) == DialogResult.Yes)
            {
                int iPerson = this.chkSettingPerson.Checked ? 1 : 0;
                int iDoctor = this.chkSettingDoctor.Checked ? 1 : 0;
                int iUser = this.chkSettingUser.Checked ? 1 : 0;
                int iProcedure = this.chkSettingProcedure.Checked ? 1 : 0;
                int iDepartment = this.chkSettingDepartment.Checked ? 1 : 0;
                int iBranch = this.chkSettingBranch.Checked ? 1 : 0;
                int iOType = this.chkSettingOType.Checked ? 1 : 0;
                int iDType = this.chkSettingDType.Checked ? 1 : 0;
                int iSType = this.chkSettingSType.Checked ? 1 : 0;
                int iMedicine = this.chkSettingMedicine.Checked ? 1 : 0;
                int iCategory = this.chkSettingCategory.Checked ? 1 : 0;
                int iPLabel = this.chkSettingPLabel.Checked ? 1 : 0;
                int iWard = this.chkSettingWard.Checked ? 1 : 0;
                int iDisease = this.chkSettingDisease.Checked ? 1 : 0;
                int iAllergyCategory = this.chkSettingAllergyCategory.Checked ? 1 : 0;
                int iAllergy = this.chkSettingAllergy.Checked ? 1 : 0;
                int iInfection = this.chkSettingInfection.Checked ? 1 : 0;
                int iExam = this.chkSettingExamTest.Checked ? 1 : 0;
                int iVillage = this.chkSettingVillage.Checked ? 1 : 0;
                int iCity = this.chkSettingCity.Checked ? 1 : 0;
                int iNation = this.chkSettingNation.Checked ? 1 : 0;
                int iBooking = this.chkEntryBooking.Checked ? 1 : 0;
                int iPatient = this.chkEntryPatientReg.Checked ? 1 : 0;
                int iPatientDoc = this.chkEntryPatientDoc.Checked ? 1 : 0;
                int iPhoto = this.chkEntryPhoto.Checked ? 1 : 0;
                int iVisit = this.chkEntryVisit.Checked ? 1 : 0;

                UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", iPerson, iDoctor, iUser, iProcedure, iDepartment, iBranch,
                    iOType, iDType, iSType, iMedicine, iCategory, iPLabel, iWard,
                    iDisease, iAllergyCategory, iAllergy, iInfection,
                    iExam, iVillage, iCity, iNation,
                    iBooking, iPatient, iPatientDoc, iPhoto, iVisit, UtilitySystem.Sys_UserID);

                MessageBox.Show("Clear Data Running Process Complete.", UtilitySystem.Msg_Title);
            }
        }
    }
}
