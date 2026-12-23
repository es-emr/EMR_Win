using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EMR_Win.UI.PD
{
    public partial class Anaesthetic_Record_Sheet : Form
    {
        int _docId;
        DataTable dtEntry;
        BindingSource bsEntry;

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gPanelHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelHeader.Angle = 90f;

                // gPanelBody
                gPanelBody.Color1 = Color.Azure;
                gPanelBody.Color2 = Color.CadetBlue;
                gPanelBody.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Anaesthetic_Record_Sheet()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Anaesthetic_Record_Sheet(int docId)
        {
            InitializeComponent();
            Customize_Theme();
            Default_Load();

            _docId = docId;
            
            if (_docId > 0)
            {
                Load_Entry(_docId);
            }
            else
            {
                btnNew_Click(null, null);
            }
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Anaesthetic_Record_Sheet_EditInsert", docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void Anaesthetic_Record_Sheet_Load(object sender, EventArgs e)
        {
            //Customize_Theme();
            //Default_Load();
        }

        private void Default_Load()
        {
            Reload_List();

            dtEntry = UtilitySql.GetDataTable("Select * From PD_Anaesthetic_Record_Sheet_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;

            Bind_Data();
            Reload_Data();
        }

        private void Bind_Data()
        {
            this.txtDocID.DataBindings.Add("Text", bsEntry, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntry, "DocNo", true);
            this.dtpDocDate.DataBindings.Add("Value", bsEntry, "DocDate", true);
            this.txtCreateUser.DataBindings.Add("Text", bsEntry, "CreateUser", true);
            this.txtCreateDT.DataBindings.Add("Text", bsEntry, "CreateDT", true);
            this.txtBedNo.DataBindings.Add("Text", bsEntry, "BedNo", true);
            this.cboDoctor.DataBindings.Add("SelectedValue", bsEntry, "DoctorID", true);
            this.txtUserID.DataBindings.Add("Text", bsEntry, "UserID", true);
            this.chkUpdated.DataBindings.Add("Checked", bsEntry, "Updated", true);

            this.txtARSBodyWeight.DataBindings.Add("Text", bsEntry, "BodyWeight", true);
            this.txtARSHeight.DataBindings.Add("Text", bsEntry, "Height", true);
            this.txtARSElective.DataBindings.Add("Text", bsEntry, "Elective", true);
            this.txtARSUrgent.DataBindings.Add("Text", bsEntry, "Urgent", true);
            this.txtARSTheatre.DataBindings.Add("Text", bsEntry, "Theatre", true);
            this.txtARSOpPurposed.DataBindings.Add("Text", bsEntry, "OpPurposed", true);
            this.txtARSOpPerformed.DataBindings.Add("Text", bsEntry, "OpPerformed", true);
            this.txtARSSurgeons.DataBindings.Add("Text", bsEntry, "Surgeons", true);
            this.txtARSAnaesthetists.DataBindings.Add("Text", bsEntry, "Anaesthetists", true);
            this.txtARSDisease.DataBindings.Add("Text", bsEntry, "Disease", true);
            this.txtARSPreOpAssessment.DataBindings.Add("Text", bsEntry, "PreOpAssessment", true);
            this.txtARSPreOpMedications.DataBindings.Add("Text", bsEntry, "PreOpMedications", true);
            this.txtARSInvestigations.DataBindings.Add("Text", bsEntry, "Investigations", true);
            
            this.txtARSAnaestheticNote.DataBindings.Add("Text", bsEntry, "AnaestheticNote", true);
            this.txtARSPreMedications.DataBindings.Add("Text", bsEntry, "PreMedications", true);
            this.optARSGA.DataBindings.Add("Checked", bsEntry, "GA", true);            
            this.optARSLA.DataBindings.Add("Checked", bsEntry, "LA", true);
            this.txtARSETTube_Size.DataBindings.Add("Text", bsEntry, "E_T_Tube_Size", true);
            this.txtARSETTube_Type.DataBindings.Add("Text", bsEntry, "E_T_Tube_Type", true);
            this.txtARSAnaes_Start.DataBindings.Add("Text", bsEntry, "Anaes_Start", true);
            this.txtARSAnaes_Stop.DataBindings.Add("Text", bsEntry, "Anaes_Stop", true);
            this.txtARSSurg_Start.DataBindings.Add("Text", bsEntry, "Surg_Start", true);
            this.txtARSSurg_Stop.DataBindings.Add("Text", bsEntry, "Surg_Stop", true);

            this.txtARSDrug1.DataBindings.Add("Text", bsEntry, "Drug1", true);
            this.txtARSDrug2.DataBindings.Add("Text", bsEntry, "Drug2", true);
            this.txtARSDrug3.DataBindings.Add("Text", bsEntry, "Drug3", true);
            this.txtARSDrug4.DataBindings.Add("Text", bsEntry, "Drug4", true);
            this.txtARSDrug5.DataBindings.Add("Text", bsEntry, "Drug5", true);
            this.txtARSDrug6.DataBindings.Add("Text", bsEntry, "Drug6", true);
            this.txtARSDrug7.DataBindings.Add("Text", bsEntry, "Drug7", true);
            this.txtARSvAgent.DataBindings.Add("Text", bsEntry, "vAgent", true);
            this.txtARSO2N2O.DataBindings.Add("Text", bsEntry, "O2N2O", true);
            this.txtARSTime.DataBindings.Add("Text", bsEntry, "Time", true);
            this.txtARSTemp.DataBindings.Add("Text", bsEntry, "Temp", true);
            this.txtARSCVP.DataBindings.Add("Text", bsEntry, "CVP", true);
            this.txtARSSaO2.DataBindings.Add("Text", bsEntry, "SaO2", true);
            this.txtARSETCO2.DataBindings.Add("Text", bsEntry, "ETCO2", true);
            this.txtARSPAW.DataBindings.Add("Text", bsEntry, "PAW", true);
            this.txtARSFluidsIVI.DataBindings.Add("Text", bsEntry, "FluidsIVI", true);
            this.txtARSIV2.DataBindings.Add("Text", bsEntry, "IV2", true);
            this.txtARSBloodLoss.DataBindings.Add("Text", bsEntry, "BloodLoss", true);
            this.txtARSUrine.DataBindings.Add("Text", bsEntry, "Urine", true);

            this.txtARSTotalIV.DataBindings.Add("Text", bsEntry, "TotalIV", true);
            this.txtARSBlood.DataBindings.Add("Text", bsEntry, "Blood", true);
            this.txtARSColloids.DataBindings.Add("Text", bsEntry, "Colloids", true);
            this.txtARSCrystaloids.DataBindings.Add("Text", bsEntry, "Crystaloids", true);
            this.txtARSTotalBloodLoss.DataBindings.Add("Text", bsEntry, "TotalBloodLoss", true);
            this.txtARSSuction.DataBindings.Add("Text", bsEntry, "Suction", true);
            this.txtARSSwabs.DataBindings.Add("Text", bsEntry, "Swabs", true);
            this.txtARSFleid.DataBindings.Add("Text", bsEntry, "Fleid", true);
            
            this.rdoARSRecovery_Unconscious.DataBindings.Add("Checked", bsEntry, "Recovery_Unconscious", true);
            this.rdoARSRecovery_Reacting.DataBindings.Add("Checked", bsEntry, "Recovery_Reacting", true);
            this.rdoARSRecovery_Alert.DataBindings.Add("Checked", bsEntry, "Recovery_Alert", true);
            this.rdoARSDischarge_Ward.DataBindings.Add("Checked", bsEntry, "Discharge_Ward", true);
            this.rdoARSDischarge_ICU.DataBindings.Add("Checked", bsEntry, "Discharge_ICU", true);
            this.rdoARSDischarge_Others.DataBindings.Add("Checked", bsEntry, "Discharge_Others", true);
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
        }

        private void Reload_Data()
        {
            Reload_List();
            dtEntry = UtilitySql.GetDataTable("Select * From PD_Anaesthetic_Record_Sheet_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntry.DataSource = dtEntry;
        }

        private void chkAllDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllDoctor.Checked)
            {
                UtilitySql.FillCombo(this.cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            }
            else
            {
                UtilitySql.FillCombo(this.cboDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 And Dept_ID=" + UtilitySystem.Sys_DeptID + " Order By Person_Name");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if ((bsEntry.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;

            Object[] param = { "DocID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From PD_Anaesthetic_Record_Sheet_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From PD_Anaesthetic_Record_Sheet_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(DocID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into PD_Anaesthetic_Record_Sheet_Tmp (DeptID, BranchID, DocTypeID, DocID, DocNo, DocDate, DocTime, CreateUser, CreateDT, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", 17, " + vNewID + ", 'D-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();

            this.cboDoctor.SelectedIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this document?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + this.txtDocID.Text);

                btnNew_Click(sender, e);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnSave, new Point(0, btnSave.Height));
        }

        private void ctxMenuOptions_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string selectedText = e.ClickedItem.Text;

            switch (selectedText)
            {
                case "Save":
                    Save_Entry();
                    break;

                case "Save && Close":
                    Save_Entry();
                    this.Close();
                    break;

                case "Close":
                    this.Close();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void Save_Entry()
        {
            try
            {
                txtCreateUser.Text = string.IsNullOrEmpty(txtCreateUser.Text) ? UtilitySystem.Sys_UserID.ToString() : txtCreateUser.Text;
                txtCreateDT.Text = string.IsNullOrEmpty(txtCreateDT.Text) ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") : txtCreateDT.Text;

                this.Validate();

                bsEntry.EndEdit();
                if (dtEntry.Rows.Count > 0)
                {
                    this.txtDocID.Text = dtEntry.Rows[0]["DocID"].ToString();
                }
                UtilitySql.SaveData("SELECT * FROM PD_Anaesthetic_Record_Sheet_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntry);

                UtilitySql.AppendProcedure("PD_Anaesthetic_Record_Sheet_Confirm", this.txtDocID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSign_Click(object sender, EventArgs e)
        {
            Signature_Canvas cv = new Signature_Canvas();
            cv.ShowDialog();

            if (File.Exists(@"C:\EMR\Tmp\sign_001.bmp"))
            {
                this.chkSignature.Checked = true;
            }
        }
    }
}
