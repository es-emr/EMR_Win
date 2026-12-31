using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using WIA;
using System.IO;
using System.Drawing.Imaging;
using System.Net.WebSockets;
using System.Net.Http;

namespace EMR_Win.UI.PD
{
    public partial class Medical_Discharge_Record : Form
    {
        Medical_Record_Document _parent;
        Medical_Record_Document_SSC _parentSSC;

        private EMR_Win.Controls.GradientPanel gradientPanelTab1;

        private bool _imagesLoaded = false;
        private bool _syncing = false;
        private bool _isSyncing = false;

        int _docId;

        DataTable dtEntryTmp;
        BindingSource bsEntryTmp;

        DataTable dtEntryDetTmp;
        BindingSource bsEntryDetTmp;

        private void SetupTab1Gradient()
        {
            if (gradientPanelTab1 == null)
            {
                gradientPanelTab1 = new EMR_Win.Controls.GradientPanel();
                gradientPanelTab1.Name = "gradientPanelTab1";
                gradientPanelTab1.Dock = DockStyle.Fill;
                gradientPanelTab1.Color1 = Color.Azure;
                gradientPanelTab1.Color2 = Color.CadetBlue;
                gradientPanelTab1.Angle = 90f;

                tabImage.Controls.Remove(panelFillSlider);
                tabImage.Controls.Remove(panelLeft);
                tabImage.Controls.Remove(panelFillList);

                gradientPanelTab1.Controls.Add(panelFillSlider);
                gradientPanelTab1.Controls.Add(panelLeft);
                gradientPanelTab1.Controls.Add(panelFillList);

                tabImage.Controls.Add(gradientPanelTab1);
                gradientPanelTab1.SendToBack();
            }
        }

        private void lblTitle_DoubleClick(object sender, EventArgs e)
        {
            if (lblTitle.Tag == "1")
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(false);
                }
                lblTitle.Tag = "2";
            }
            else
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(true);
                }
                lblTitle.Tag = "1";
            }
        }

        private void lblTitle_MouseHover(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Underline);
        }

        private void lblTitle_MouseLeave(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Bold);
        }

        public Medical_Discharge_Record()
        {
            InitializeComponent();

            MdiClient mdiClient = Controls.OfType<MdiClient>().FirstOrDefault();
            if (mdiClient != null)
            {
                var property = typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                property?.SetValue(mdiClient, true, null);
            }
        }

        public Medical_Discharge_Record(Medical_Record_Document parent, int docId)
        {
            InitializeComponent();
            _parent = parent;
            _docId = docId;
        }

        public Medical_Discharge_Record(int docId)
        {
            InitializeComponent();
            _docId = docId;
        }

        public Medical_Discharge_Record(Medical_Record_Document_SSC parent)
        {
            InitializeComponent();
            _parentSSC = parent;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        public void Customize_Theme()
        {
            try
            {
                gradientPanelTop.Color1 = Color.CadetBlue;
                gradientPanelTop.Color2 = Color.Azure;
                gradientPanelTop.Angle = 260f;

                gPanelFill.Color1 = Color.Azure;
                gPanelFill.Color2 = Color.CadetBlue;
                gPanelFill.Angle = 90f;

                gPanelFillMainContent.Color1 = Color.Azure;
                gPanelFillMainContent.Color2 = Color.CadetBlue;
                gPanelFillMainContent.Angle = 90f;

                tabControlBody.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void tabPage2_Click(object sender, EventArgs e) { }

        private void lstPhoto_MouseClick(object sender, MouseEventArgs e) { }

        private void frmMedicalDischargeRecord_Load(object sender, EventArgs e)
        {
            tabControlBody.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControlBody.DrawItem += tabControlBody_DrawItem;

            imageSliderPhoto.ImageChanged += imageSliderPhoto_ImageChanged;

            foreach (TabPage tab in tabControlBody.TabPages)
            {
                bool dummy = tab.Handle == IntPtr.Zero;
            }

            SetupTab1Gradient();

            gPanelFill.SuspendLayout();

            gradientPanelTop.SuspendLayout();

            this.WindowState = FormWindowState.Maximized;
            Customize_Theme();

            EnableTransparentControls(this);

            Default_Load();
            
            if (_docId > 0)
            {
                Load_Entry(_docId);
            }
            else
            {
                btnAdd_Click(sender, e);
            }

            gPanelFill.ResumeLayout();
            gradientPanelTop.ResumeLayout();
        }

        private void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_EditInsert", UtilitySystem.Sys_ConsultID, docId, UtilitySystem.Sys_UserID);
            Reload_Data();
        }

        private void MakeTabPagesTransparent(TabControl tabControl)
        {
            foreach (TabPage page in tabControl.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = Color.Transparent;

                EnableTransparentControls(page);
            }
        }

        private void EnableTransparentControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label || c is CheckBox || c is RadioButton)
                {
                    c.BackColor = Color.Transparent;
                }
                else if (c is Panel && !(c is EMR_Win.Controls.GradientPanel))
                {
                    c.BackColor = Color.Transparent;
                }

                if (c.HasChildren)
                {
                    EnableTransparentControls(c);
                }
            }
        }

        private void Default_Load()
        {
            lblTitle.Tag = "1";
            string vImgPath = UtilitySystem.Sys_ImagePath + @"\Button\down-arrow-2.png";

            this.txtDocTypeID.Text = "106";

            this.lbRegNo.Text = "R/N: " + UtilitySystem.Sys_SelectedRegNo;
            this.lblPatientName.Text = "Name: ";

            this.cboDocType.DataSource = UtilitySql.GetDataTable("Select Category_ID, CategoryDesp From Category Where IsNull(Active,0)<>0 Order By CategoryDesp", 0);
            this.cboDocType.ValueMember = "Category_ID";
            this.cboDocType.DisplayMember = "CategoryDesp";

            this.cboTypeOperation.DataSource = UtilitySql.GetDataTable("Select Procedure_ID, Procedure_Name From [Procedures] Where IsNull(Active,0)<>0 Order By Procedure_Name", 0);
            this.cboTypeOperation.ValueMember = "Procedure_ID";
            this.cboTypeOperation.DisplayMember = "Procedure_Name";

            this.cboOrganisationUnit.DataSource = UtilitySql.GetDataTable("Select N'10.01. ရွှေဂုံတိုင်ပုဂ္ဂလိကဆေးရုံ' As OrgName", 0);
            this.cboOrganisationUnit.ValueMember = "OrgName";
            this.cboOrganisationUnit.DisplayMember = "OrgName";

            this.cboState.DataSource = UtilitySql.GetDataTable("Select StateDivisionID, Name From State_Division Order By Name", 0);
            this.cboState.ValueMember = "StateDivisionID";
            this.cboState.DisplayMember = "Name";

            this.cboMState.DataSource = UtilitySql.GetDataTable("Select StateDivisionID, Name From State_Division Order By Name", 0);
            this.cboMState.ValueMember = "StateDivisionID";
            this.cboMState.DisplayMember = "Name";

            this.cboTownship.DataSource = UtilitySql.GetDataTable("Select TownshipID, Name From Township Order By Name", 0);
            this.cboTownship.ValueMember = "TownshipID";
            this.cboTownship.DisplayMember = "Name";

            this.cboMTownship.DataSource = UtilitySql.GetDataTable("Select TownshipID, Name From Township Order By Name", 0);
            this.cboMTownship.ValueMember = "TownshipID";
            this.cboMTownship.DisplayMember = "Name";

            this.cboConsultants.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Endoscopist,0)<>0 Order By Person_Name", 0);
            this.cboConsultants.ValueMember = "Person_ID";
            this.cboConsultants.DisplayMember = "Person_Name";

            this.cboDischargeMO.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Endoscopist,0)<>0 Order By Person_Name", 0);
            this.cboDischargeMO.ValueMember = "Person_ID";
            this.cboDischargeMO.DisplayMember = "Person_Name";

            this.cboCertifiedDoctor.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where IsNull(Is_Endoscopist,0)<>0 Order By Person_Name", 0);
            this.cboCertifiedDoctor.ValueMember = "Person_ID";
            this.cboCertifiedDoctor.DisplayMember = "Person_Name";

            dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryTmp = new BindingSource();
            bsEntryTmp.DataSource = dtEntryTmp;

            dtEntryDetTmp = UtilitySql.GetDataTable("Select * From PD_MDR_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsEntryDetTmp = new BindingSource();
            bsEntryDetTmp.DataSource = dtEntryDetTmp;
        }

        private void Bind_Data()
        {
            this.chkUpdated.DataBindings.Add("Checked", bsEntryTmp, "Updated", true);

            this.txtMName.DataBindings.Add("Text", bsEntryTmp, "PatientName", true);
            this.txtMRegNo.DataBindings.Add("Text", bsEntryTmp, "RN", true);

            this.cboMTownship.DataBindings.Add("SelectedValue", bsEntryDetTmp, "TownshipID", true);
            this.cboMState.DataBindings.Add("SelectedValue", bsEntryDetTmp, "StateDivisionID", true);
            this.txtMAdmissionNo.DataBindings.Add("Text", bsEntryDetTmp, "RegNo", true);

            this.rdoMMale.DataBindings.Add("Checked", bsEntryDetTmp, "Sex_M", true);
            this.rdoMFemale.DataBindings.Add("Checked", bsEntryDetTmp, "Sex_F", true);

            this.rdoMAge1.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange1", true);
            this.rdoMAge2.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange2", true);
            this.rdoMAge3.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange3", true);
            this.rdoMAge4.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange4", true);

            this.txtMAgeYear.DataBindings.Add("Text", bsEntryDetTmp, "Age", true);

            this.dtpMAdmDate.DataBindings.Add("Value", bsEntryDetTmp, "AdmissionDate", true);
            this.dtpMDischargeDate.DataBindings.Add("Value", bsEntryDetTmp, "DischargeDate", true);
            this.txtMPDiagnosis.DataBindings.Add("Text", bsEntryDetTmp, "PDiagnosis", true);
            this.txtMPDiagnosisCode.DataBindings.Add("Text", bsEntryDetTmp, "PCode", true);
            this.txtMPDiagnosisCodeText.DataBindings.Add("Text", bsEntryDetTmp, "PCodeText", true);

            this.txtMCod1a.DataBindings.Add("Text", bsEntryDetTmp, "COD", true);
            this.txtMCod1aCode.DataBindings.Add("Text", bsEntryDetTmp, "COD1aCode", true);
            this.txtMCod1aCodeText.DataBindings.Add("Text", bsEntryDetTmp, "COD1aCodeText", true);

            this.txtPatientID.DataBindings.Add("Text", bsEntryTmp, "PatientID", true);
            this.txtPName.DataBindings.Add("Text", bsEntryTmp, "PatientName", true);

            this.txtConsultID.DataBindings.Add("Text", bsEntryTmp, "ConsultID", true);
            this.txtDocID.DataBindings.Add("Text", bsEntryTmp, "DocID", true);
            this.txtDocNo.DataBindings.Add("Text", bsEntryTmp, "DocNo", true);
            this.dtpDocDT.DataBindings.Add("Value", bsEntryTmp, "DocTime", true);
            this.txtDocDate.DataBindings.Add("Text", bsEntryTmp, "DocDate", true);

            this.txtRoom.DataBindings.Add("Text", bsEntryTmp, "RoomNo", true);

            this.txtRN.DataBindings.Add("Text", bsEntryTmp, "RN", true);

            this.txtAge.DataBindings.Add("Text", bsEntryTmp, "Age", true);

            this.richTextBoxAddress.DataBindings.Add("Text", bsEntryTmp, "Address", true);
            this.txtPhNo.DataBindings.Add("Text", bsEntryTmp, "PhNum", true);

            this.chkGeneralMedical.DataBindings.Add("Checked", bsEntryTmp, "SpecGeneralMedical", true);
            this.chkGeneralSurgical.DataBindings.Add("Checked", bsEntryTmp, "SpecGeneralSurgical", true);
            this.chkObstetric.DataBindings.Add("Checked", bsEntryTmp, "SpecObstetric", true);
            this.chkPaediatric.DataBindings.Add("Checked", bsEntryTmp, "SpecPaediatric", true);
            this.chkOthers.DataBindings.Add("Checked", bsEntryTmp, "SpecOthers", true);

            this.txtConsultants.DataBindings.Add("Text", bsEntryTmp, "Consultant", true);
            this.txtDOA.DataBindings.Add("Value", bsEntryTmp, "DOA", true);
            this.txtDOD.DataBindings.Add("Value", bsEntryTmp, "DOD", true);
            this.chkDC.DataBindings.Add("Checked", bsEntryTmp, "TypeDC", true);
            this.chkDR.DataBindings.Add("Checked", bsEntryTmp, "TypeDR", true);
            this.chkTransferred.DataBindings.Add("Checked", bsEntryTmp, "TypeTransferred", true);

            this.chkRecovered.DataBindings.Add("Checked", bsEntryTmp, "DCRecovered", true);
            this.chkImproved.DataBindings.Add("Checked", bsEntryTmp, "DCImproved", true);
            this.chkNotImproved.DataBindings.Add("Checked", bsEntryTmp, "DCNotImproved", true);
            this.chkDied.DataBindings.Add("Checked", bsEntryTmp, "DCDied", true);

            this.txtPrinciple.DataBindings.Add("Text", bsEntryTmp, "PrincipleDiagnosis", true);
            this.chkInvestOther.DataBindings.Add("Checked", bsEntryTmp, "InvestOther", true);
            this.chkInvestSSC.DataBindings.Add("Checked", bsEntryTmp, "InvestSSC", true);
            this.chkImageOther.DataBindings.Add("Checked", bsEntryTmp, "ImageOther", true);
            this.chkSSC.DataBindings.Add("Checked", bsEntryTmp, "ImageSSC", true);
            this.cboTypeOperation.DataBindings.Add("SelectedValue", bsEntryTmp, "TypeOfOperation", true);
            this.dtOperationDate.DataBindings.Add("Value", bsEntryTmp, "DateOfOperation", true);
            this.txtBiopsy.DataBindings.Add("Text", bsEntryTmp, "BiopsyResults", true);
            this.txtObstetrics.DataBindings.Add("Text", bsEntryTmp, "ObstericsAndGynecology", true);
            this.txtNeonate.DataBindings.Add("Text", bsEntryTmp, "NeonateAndPaediatric", true);
            this.txtDrugs1.DataBindings.Add("Text", bsEntryTmp, "FirstDrug", true);
            this.txtDrugs2.DataBindings.Add("Text", bsEntryTmp, "SecondDrug", true);
            this.txtDrugs3.DataBindings.Add("Text", bsEntryTmp, "ThirdDrug", true);
            this.txtDrugs4.DataBindings.Add("Text", bsEntryTmp, "FourthDrug", true);
            this.txtDrugs5.DataBindings.Add("Text", bsEntryTmp, "FifthDrug", true);
            this.txtDrugs6.DataBindings.Add("Text", bsEntryTmp, "SixthDrug", true);
            this.txtDrugs7.DataBindings.Add("Text", bsEntryTmp, "SeventhDrug", true);

            this.txtInjection1.DataBindings.Add("Text", bsEntryTmp, "FirstInjection", true);
            this.txtInjection2.DataBindings.Add("Text", bsEntryTmp, "SecondInjection", true);
            this.txtInjection3.DataBindings.Add("Text", bsEntryTmp, "ThirdInjection", true);
            this.txtInjection4.DataBindings.Add("Text", bsEntryTmp, "FourthInjection", true);
            this.txtInjection5.DataBindings.Add("Text", bsEntryTmp, "FifthInjection", true);
            this.txtInjection6.DataBindings.Add("Text", bsEntryTmp, "SixthInjection", true);

            this.txtBlood1.DataBindings.Add("Text", bsEntryTmp, "FirstBloodTransfusion", true);
            this.txtBlood2.DataBindings.Add("Text", bsEntryTmp, "SecondBloodTransfusion", true);
            this.txtBlood3.DataBindings.Add("Text", bsEntryTmp, "ThirdBloodTransfusion", true);

            this.richTextBoxCase.DataBindings.Add("Text", bsEntryTmp, "CaseSummary", true);
            this.cboDischargeMO.DataBindings.Add("SelectedValue", bsEntryTmp, "DischargeMOName", true);
            this.txtDischargeSAMA.DataBindings.Add("Text", bsEntryTmp, "Sama", true);

            this.dtExpiredDate.DataBindings.Add("Value", bsEntryTmp, "ExpiredDate", true);
            this.dtExpiredTime.DataBindings.Add("Value", bsEntryTmp, "ExpiredTime", true);

            this.richTextBoxCofDeath.DataBindings.Add("Text", bsEntryTmp, "CauseOfDeath", true);

            this.cboCertifiedDoctor.DataBindings.Add("SelectedValue", bsEntryTmp, "CertifiedDoctorName", true);
            this.txtCertifiedDoctorSAMA.DataBindings.Add("Text", bsEntryTmp, "CertifiedDoctorSama", true);

            this.lblFileCount.DataBindings.Add("Text", bsEntryTmp, "PhotoCount", true);

            this.dtpEventDate.DataBindings.Add("Value", bsEntryDetTmp, "EventDate", true);
            this.cboOrganisationUnit.DataBindings.Add("SelectedValue", bsEntryDetTmp, "OrgUnit", true);

            this.cboTownship.DataBindings.Add("SelectedValue", bsEntryDetTmp, "TownshipID", true);
            this.cboState.DataBindings.Add("SelectedValue", bsEntryDetTmp, "StateDivisionID", true);

            this.txtAdmissionNo.DataBindings.Add("Text", bsEntryDetTmp, "RegNo", true);

            this.rdoMale.DataBindings.Add("Checked", bsEntryDetTmp, "Sex_M", true);
            this.rdoFemale.DataBindings.Add("Checked", bsEntryDetTmp, "Sex_F", true);

            this.rdoAge1.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange1", true);
            this.rdoAge2.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange2", true);
            this.rdoAge3.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange3", true);
            this.rdoAge4.DataBindings.Add("Checked", bsEntryDetTmp, "AgeRange4", true);

            this.txtAgeYear.DataBindings.Add("Text", bsEntryDetTmp, "Age", true);

            this.dtpAdmission.DataBindings.Add("Value", bsEntryDetTmp, "AdmissionDate", true);
            this.dtpDischarge.DataBindings.Add("Value", bsEntryDetTmp, "DischargeDate", true);

            this.richTextBoxDiagnosis.DataBindings.Add("Text", bsEntryDetTmp, "PDiagnosis", true);
            this.txtPCode.DataBindings.Add("Text", bsEntryDetTmp, "PCode", true);
            this.txtPCodeText.DataBindings.Add("Text", bsEntryDetTmp, "PCodeText", true);

            this.richTextBoxComorbid1.DataBindings.Add("Text", bsEntryDetTmp, "C1Diagnosis", true);
            this.txtC1Code.DataBindings.Add("Text", bsEntryDetTmp, "C1Code", true);
            this.txtC1CodeText.DataBindings.Add("Text", bsEntryDetTmp, "C1CodeText", true);
            this.richTextBoxComorbid2.DataBindings.Add("Text", bsEntryDetTmp, "C2Diagnosis", true);
            this.txtC2Code.DataBindings.Add("Text", bsEntryDetTmp, "C2Code", true);
            this.txtC2CodeText.DataBindings.Add("Text", bsEntryDetTmp, "C2CodeText", true);
            this.richTextBoxCauseofInjury.DataBindings.Add("Text", bsEntryDetTmp, "ExternalCauseInjury", true);

            this.richTextBoxDiseasetoDeath.DataBindings.Add("Text", bsEntryDetTmp, "COD", true);
            this.txtCOD1aCode.DataBindings.Add("Text", bsEntryDetTmp, "COD1aCode", true);
            this.txtCOD1aCodeText.DataBindings.Add("Text", bsEntryDetTmp, "COD1aCodeText", true);
            this.txtCOD1a.DataBindings.Add("Text", bsEntryDetTmp, "COD1aTime", true);

            this.richTextBoxCOD1b.DataBindings.Add("Text", bsEntryDetTmp, "COD1bAntecedent", true);
            this.txtCOD1bCode.DataBindings.Add("Text", bsEntryDetTmp, "COD1bCode", true);
            this.txtCOD1bCodeText.DataBindings.Add("Text", bsEntryDetTmp, "COD1bCodeText", true);
            this.txtCOD1b.DataBindings.Add("Text", bsEntryDetTmp, "COD1bTime", true);

            this.richTextBoxCOD1c.DataBindings.Add("Text", bsEntryDetTmp, "COD1cAntecedent", true);
            this.txtCOD1cCode.DataBindings.Add("Text", bsEntryDetTmp, "COD1cCode", true);
            this.txtCOD1cCodeText.DataBindings.Add("Text", bsEntryDetTmp, "COD1cCodeText", true);
            this.txtCOD1c.DataBindings.Add("Text", bsEntryDetTmp, "COD1cTime", true);

            this.richTextBoxCod1d.DataBindings.Add("Text", bsEntryDetTmp, "COD1dAntecedent", true);
            this.txtCOD1dCode.DataBindings.Add("Text", bsEntryDetTmp, "COD1dCode", true);
            this.txtCOD1dCodeText.DataBindings.Add("Text", bsEntryDetTmp, "COD1dCodeText", true);
            this.txtCod1d.DataBindings.Add("Text", bsEntryDetTmp, "COD1dTime", true);

            this.richTextBoxCODPartII.DataBindings.Add("Text", bsEntryDetTmp, "COD2Condition", true);
            this.txtCOD2Code.DataBindings.Add("Text", bsEntryDetTmp, "COD2Code", true);
            this.txtCOD2CodeText.DataBindings.Add("Text", bsEntryDetTmp, "COD2CodeText", true);
            this.txtCodPartII.DataBindings.Add("Text", bsEntryDetTmp, "COD2Time", true);
        }

        private void Reload_Data()
        {
            _isSyncing = true;
            try
            {
                dtEntryTmp = UtilitySql.GetDataTable("Select * From PD_MedicalDischargeRecord_Tmp Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                bsEntryTmp.DataSource = dtEntryTmp;

                dtEntryDetTmp = UtilitySql.GetDataTable("Select * From PD_MDR_Detail_Tmp Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                bsEntryDetTmp.DataSource = dtEntryDetTmp;

                bsEntryTmp.ResetBindings(false);
                bsEntryDetTmp.ResetBindings(false);
            }
            finally
            {
                _isSyncing = false;
            }

            this.lbRegNo.Text = "R/N: " + this.txtRN.Text;
            this.lbPatientName.Text = "Name: " + this.txtPName.Text;

            if (this.txtDocID.Text != "")
            {
                LoadImagesFromDatabase();
                LoadImagesFromDatabase_ImageSlider();
            }

            Check_Noti();

            if ((dtEntryTmp.Rows.Count == 0) && (dtEntryDetTmp.Rows.Count == 0))
            {
                gPanelFill.Enabled = false;
            }
            else
            {
                gPanelFill.Enabled = true;
            }

            this.txtDocDate.Text = UtilitySql.fExecSql("Select DocDate From PD_MedicalDischargeRecord Where DocID=" + this.txtDocID.Text);
        }

        private void LoadImagesFromDatabase()
        {
            lstPhoto.Items.Clear();
            lstPhoto.BeginUpdate();

            ImageList myImageList = new ImageList();
            myImageList.ImageSize = new Size(64, 64);
            myImageList.ColorDepth = ColorDepth.Depth32Bit;
            lstPhoto.LargeImageList = myImageList;

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, DocID, DocTypeID, Description, Photo FROM PD_Photo_MedicalDischargeRecord_Tmp WHERE DocID=" + txtDocID.Text + " AND UserID=" + UtilitySystem.Sys_UserID;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int imageIndex = 0;
                        while (reader.Read())
                        {
                            string name = reader["Description"].ToString();

                            if (reader["Photo"] != DBNull.Value)
                            {
                                byte[] imageBytes = (byte[])reader["Photo"];

                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                using (Image fullImg = Image.FromStream(ms))
                                {
                                    Image thumb = fullImg.GetThumbnailImage(64, 64, () => false, IntPtr.Zero);
                                    myImageList.Images.Add(thumb);
                                }

                                ListViewItem item = new ListViewItem(name, imageIndex);
                                lstPhoto.Items.Add(item);
                                imageIndex++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading images: " + ex.Message);
                }
                finally
                {
                    lstPhoto.EndUpdate();
                }
            }
        }

        private void LoadImagesFromDatabase_ImageSlider()
        {
            imageSliderPhoto.ClearImages();

            string connectionString = UtilitySql.Sql_CnnStr;
            string query = "SELECT PhotoID, PhotoSr, DocID, DocTypeID, Description, Photo FROM PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int imageIndex = 0;
                            int iDocTypeID = 0;

                            string firstCaption = "";
                            string firstDocType = "";
                            string firstPage = "";

                            while (reader.Read())
                            {
                                string page = reader["PhotoSr"].ToString();
                                string name = reader["Description"].ToString();

                                if (reader["Photo"] != DBNull.Value)
                                {
                                    iDocTypeID = Convert.ToInt32(reader["DocTypeID"].ToString());

                                    if (imageIndex == 0)
                                    {
                                        firstPage = page;
                                        firstCaption = name;
                                        firstDocType = iDocTypeID.ToString();
                                    }

                                    byte[] imageBytes = (byte[])reader["Photo"];

                                    using (MemoryStream ms = new MemoryStream(imageBytes))
                                    {
                                        Image img = Image.FromStream(ms);
                                        imageSliderPhoto.AddImage(img, iDocTypeID, name, Color.Maroon);
                                    }

                                    imageIndex++;
                                }
                            }

                            if (imageIndex > 0)
                            {
                                _syncing = true;

                                this.lblPage.Tag = firstPage;
                                this.lblPage.Text = "# " + firstPage;
                                this.txtDescription.Text = firstCaption;
                                this.cboDocType.SelectedValue = firstDocType;

                                _syncing = false;
                            }
                        }

                        imageSliderPhoto.Refresh();
                        Check_Noti();

                        int iFCount = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));
                        this.lblFileCount.Text = iFCount.ToString();
                        if (iFCount > 1)
                        {
                            this.lbFileCountDesp.Text = " files uploaded.";
                        }
                        else
                        {
                            this.lbFileCountDesp.Text = " file uploaded.";
                        }

                        if (lstPhoto.Items.Count > 0)
                        {
                            int lastIndex = lstPhoto.Items.Count - 1;
                            lstPhoto.SelectedItems.Clear();
                            lstPhoto.Items[lastIndex].Selected = true;
                            lstPhoto.Items[lastIndex].Focused = true;
                            lstPhoto.EnsureVisible(lastIndex);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading images: " + ex.Message);
                    }
                }
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (this.txtDocID.Text != "")
            {
                LoadImagesFromDatabase();
                LoadImagesFromDatabase_ImageSlider();
            }
        }

        private void Check_Noti()
        {
            this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";

            if (chkInvestOther.Checked)
            {
                if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp " +
                                    " Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + this.txtDocID.Text + " And DocTypeID=107")) == 0)
                {
                    this.lbNotiLab.Visible = true;
                }
                else
                {
                    this.lbNotiLab.Visible = false;
                }
            }

            if (chkImageOther.Checked)
            {
                if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp " +
                                    " Where UserID=" + UtilitySystem.Sys_UserID + " And DocID=" + this.txtDocID.Text + " And DocTypeID=108")) == 0)
                {
                    this.lbNotiImaging.Visible = true;
                }
                else
                {
                    this.lbNotiImaging.Visible = false;
                }
            }
        }

        private void ScanAndUpload()
        {
            byte[] jpgBytes;

            try
            {
                //WIA.CommonDialog dialog = new WIA.CommonDialog();

                //// Use correct JPEG GUID format
                //const string wiaFormatJPEG = "{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}";

                //ImageFile image = dialog.ShowAcquireImage(
                //    WiaDeviceType.ScannerDeviceType,
                //    WiaImageIntent.ColorIntent,
                //    WiaImageBias.MinimizeSize,
                //    wiaFormatJPEG,
                //    false, true, false);

                DeviceManager manager = new DeviceManager();
                DeviceInfo scannerInfo = null;

                // Get first scanner
                foreach (DeviceInfo info in manager.DeviceInfos)
                {
                    if (info.Type == WiaDeviceType.ScannerDeviceType)
                    {
                        scannerInfo = info;
                        break;
                    }
                }

                if (scannerInfo == null)
                {
                    MessageBox.Show("No scanner found.");
                    return;
                }

                Device device = scannerInfo.Connect();
                Item item = device.Items[1];

                // WIA property IDs
                const int WIA_HORIZONTAL_DPI = 6147;
                const int WIA_VERTICAL_DPI = 6148;
                const int WIA_HORIZONTAL_EXTENT = 6151;
                const int WIA_VERTICAL_EXTENT = 6152;

                //// Set resolution to 100 DPI
                //item.Properties[WIA_HORIZONTAL_DPI].set_Value(100);
                //item.Properties[WIA_VERTICAL_DPI].set_Value(100);

                //// Optional: set scan area size (in pixels)
                //// Example: 8.27 x 11.69 in (A4) at 100 DPI
                //item.Properties[WIA_HORIZONTAL_EXTENT].set_Value(827);
                //item.Properties[WIA_VERTICAL_EXTENT].set_Value(1169);

                try
                {
                    bool hFound = false;
                    bool vFound = false;

                    foreach (Property prop in item.Properties)
                    {
                        if (prop.PropertyID == WIA_HORIZONTAL_DPI)
                        {
                            prop.set_Value(100);
                            hFound = true;
                        }

                        if (prop.PropertyID == WIA_VERTICAL_DPI)
                        {
                            prop.set_Value(100);
                            vFound = true;
                        }

                        if (prop.PropertyID == WIA_HORIZONTAL_EXTENT)
                        {
                            prop.set_Value(827);
                            vFound = true;
                        }

                        if (prop.PropertyID == WIA_VERTICAL_EXTENT)
                        {
                            prop.set_Value(1169);
                            vFound = true;
                        }
                    }

                    //MessageBox.Show($"H-DPI found: {hFound}, V-DPI found: {vFound}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                // Transfer as JPEG
                const string WIA_FORMAT_JPEG = "{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}";

                ImageFile image = (ImageFile)item.Transfer(WIA_FORMAT_JPEG);

                if (image == null)
                {
                    return;
                }
                else
                {
                    byte[] bmpBytes = (byte[])image.FileData.get_BinaryData();

                    using (var msIn = new MemoryStream(bmpBytes))
                    using (var bmp = new Bitmap(msIn))
                    using (var msOut = new MemoryStream())
                    {
                        // keep 100 DPI
                        bmp.SetResolution(100, 100);

                        // save as JPEG with quality 85
                        var jpgEncoder = ImageCodecInfo.GetImageEncoders()
                            .First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                        var encParams = new EncoderParameters(1);
                        encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L);

                        bmp.Save(msOut, jpgEncoder, encParams);

                        jpgBytes = msOut.ToArray();

                        // save jpgBytes to SQL Server VARBINARY(MAX)
                    }
                }

                string tempPath = Path.Combine(Path.GetTempPath(), "scan.jpg");

                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
                image.SaveFile(tempPath);

                byte[] bytes = File.ReadAllBytes(tempPath);

                string fileName = Guid.NewGuid() + ".jpg";

                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    Image uploadedImage = Image.FromStream(ms);

                    // Add image to ImageList using its unique DB ID as the key
                    lstPhoto.LargeImageList.Images.Add(1.ToString(), uploadedImage);

                    // 6. Create and append the new item to the ListView
                    ListViewItem newItem = new ListViewItem(fileName);
                    newItem.ImageKey = 1.ToString();
                    newItem.Tag = 1; // Stores DB ID for easy access later

                    lstPhoto.Items.Add(newItem);
                }

                this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                int docId = Convert.ToInt32(this.txtDocID.Text);
                string NewDocID = "0";

                if (docId == 0)
                {
                    Object[] paramTran = { "DocID", NewDocID };
                    UtilitySql.ReturnProcedure("GetLastID", paramTran);
                    NewDocID = paramTran[1].ToString();
                    UtilitySystem.Sys_DocID = Convert.ToInt32(NewDocID);
                    this.txtDocID.Text = NewDocID;
                    docId = Convert.ToInt32(NewDocID);
                }

                int docTypeId = this.cboDocType.SelectedValue != null ? Convert.ToInt32(this.cboDocType.SelectedValue.ToString()) : Convert.ToInt32(this.txtDocTypeID.Text);
                int consultId = UtilitySystem.Sys_ConsultID;
                int patientId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select PatientID From PD_Photo_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "),0)"));

                //dUtil.ExecSql("Delete From PD_Photo_Tmp Where UserID=" + userId + " And DocID=" + docId);
                //UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                int procedureId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Procedure_ID) From Category_Procedures Where Category_ID=" + docTypeId + "), 0)"));
                int labelId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Label_ID) From Procedures_Label Where Procedure_ID=" + procedureId + "), 0)"));

                int photoSr = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));

                string strDesp = this.txtDescription.Text != "" ? this.txtDescription.Text : fileName;

                photoSr++;

                using (SqlConnection con = new SqlConnection(UtilitySql.Sql_CnnStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO PD_Photo_MedicalDischargeRecord_Tmp
                    (DocID, DocTypeID, ConsultID, PatientID, PhotoSr, Procedure_ID, Label_ID, Description, Photo, MultiSelected, MainSelected, UserID, Updated)
                    VALUES
                    (@DocID, @DocTypeID, @ConsultID, @PatientID, @PhotoSr, @Procedure_ID, @Label_ID, @Desc, @Photo, 0, 1, @UserID, 1)", con);

                    cmd.Parameters.AddWithValue("@DocID", docId);
                    cmd.Parameters.AddWithValue("@DocTypeID", docTypeId);
                    cmd.Parameters.AddWithValue("@ConsultID", consultId);
                    cmd.Parameters.AddWithValue("@PatientID", patientId);
                    cmd.Parameters.AddWithValue("@PhotoSr", photoSr);
                    cmd.Parameters.AddWithValue("@Procedure_ID", procedureId);
                    cmd.Parameters.AddWithValue("@Label_ID", labelId);
                    cmd.Parameters.AddWithValue("@Desc", strDesp);
                    cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = jpgBytes;
                    cmd.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);

                    cmd.ExecuteNonQuery();

                }

                LoadImagesFromDatabase_ImageSlider();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scan failed: " + ex.Message);
            }
        }

        private void ScanAndUpload_CZUR()
        {
            using (Scanner_Preview previewForm = new Scanner_Preview())
            {
                if (previewForm.ShowDialog() == DialogResult.OK)
                {
                    byte[] jpgBytes = previewForm.CapturedJpgBytes;
                    string customDescription = previewForm.CapturedDescription;
                    int customDocTypeID = previewForm.CapturedDocTypeID;

                    try
                    {
                        this.txtDocID.Text = this.txtDocID.Text != "" ? this.txtDocID.Text : "0";
                        int docId = Convert.ToInt32(this.txtDocID.Text);
                        string NewDocID = "0";

                        if (docId == 0)
                        {
                            Object[] paramTran = { "DocID", NewDocID };
                            UtilitySql.ReturnProcedure("GetLastID", paramTran);
                            NewDocID = paramTran[1].ToString();
                            UtilitySystem.Sys_DocID = Convert.ToInt32(NewDocID);
                            this.txtDocID.Text = NewDocID;
                            docId = Convert.ToInt32(NewDocID);
                        }

                        int consultId = UtilitySystem.Sys_ConsultID;
                        int patientId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select PatientID From PD_Photo_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "),0)"));

                        int procedureId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Procedure_ID) From Category_Procedures Where Category_ID=" + customDocTypeID + "), 0)"));
                        int labelId = Convert.ToInt32(UtilitySql.fExecSql("Select isnull((Select Min(Label_ID) From Procedures_Label Where Procedure_ID=" + procedureId + "), 0)"));

                        int photoSr = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where DocID=" + txtDocID.Text + " And UserID=" + UtilitySystem.Sys_UserID));

                        photoSr++;

                        using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(UtilitySql.Sql_CnnStr))
                        {
                            con.Open();
                            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(@"
                            INSERT INTO PD_Photo_MedicalDischargeRecord_Tmp
                            (DocID, DocTypeID, ConsultID, PatientID, PhotoSr, Procedure_ID, Label_ID, Description, Photo, MultiSelected, MainSelected, UserID, Updated)
                            VALUES
                            (@DocID, @DocTypeID, @ConsultID, @PatientID, @PhotoSr, @Procedure_ID, @Label_ID, @Desc, @Photo, 0, 1, @UserID, 1)", con);

                            cmd.Parameters.AddWithValue("@DocID", docId);
                            cmd.Parameters.AddWithValue("@DocTypeID", customDocTypeID);
                            cmd.Parameters.AddWithValue("@ConsultID", consultId);
                            cmd.Parameters.AddWithValue("@PatientID", patientId);
                            cmd.Parameters.AddWithValue("@PhotoSr", photoSr);
                            cmd.Parameters.AddWithValue("@Procedure_ID", procedureId);
                            cmd.Parameters.AddWithValue("@Label_ID", labelId);
                            cmd.Parameters.AddWithValue("@Desc", customDescription);
                            cmd.Parameters.Add("@Photo", System.Data.SqlDbType.VarBinary).Value = jpgBytes;
                            cmd.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);

                            cmd.ExecuteNonQuery();
                        }

                        LoadImagesFromDatabase();
                        LoadImagesFromDatabase_ImageSlider();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Save Error: " + ex.Message, "Error");
                    }
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            int fileSr = 0;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select Photos to Upload";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (lstPhoto.LargeImageList == null)
                    {
                        ImageList myImageList = new ImageList();
                        myImageList.ImageSize = new Size(64, 64);
                        myImageList.ColorDepth = ColorDepth.Depth32Bit;
                        lstPhoto.LargeImageList = myImageList;
                        lstPhoto.View = View.LargeIcon;
                    }

                    int successCount = 0;

                    foreach (string filePath in openFileDialog.FileNames)
                    {
                        fileSr++;

                        try
                        {
                            string fileName = Path.GetFileName(filePath);
                            byte[] imageBytes = File.ReadAllBytes(filePath);

                            // ဒီနေရာမှာ ပုံအကြီးတွေကိုပါ ချုံ့ပြီး (SaveImageToDatabase ထဲတွင်) သိမ်းမည်
                            int newId = SaveImageToDatabase(fileSr, fileName, imageBytes, true);

                            // Database သို့ save ပြီးသောပုံကို ပြန်ယူ၍ List တွင်ပြမည်
                            using (MemoryStream ms = new MemoryStream(GetImageBytesFromDB(newId)))
                            {
                                Image uploadedImage = Image.FromStream(ms);
                                lstPhoto.LargeImageList.Images.Add(newId.ToString(), uploadedImage);

                                ListViewItem newItem = new ListViewItem(fileName);
                                newItem.ImageKey = newId.ToString();
                                newItem.Tag = newId;

                                lstPhoto.Items.Add(newItem);
                            }

                            successCount++;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Failed to upload {Path.GetFileName(filePath)}. Error: {ex.Message}");
                        }
                    }

                    LoadImagesFromDatabase_ImageSlider();

                    if (successCount > 0)
                    {
                        MessageBox.Show($"{successCount} photo(s) saved and added successfully!");
                    }
                }
            }
        }

        // Database မှ ပုံကို Byte ပြန်ဆွဲထုတ်ရန် Helper Method
        private byte[] GetImageBytesFromDB(int fileSr)
        {
            using (SqlConnection connection = new SqlConnection(UtilitySql.Sql_CnnStr))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT Photo FROM PD_Photo_MedicalDischargeRecord_Tmp WHERE DocID=@DocID AND PhotoSr=@PhotoSr AND UserID=@UserID", connection))
                {
                    command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                    command.Parameters.AddWithValue("@PhotoSr", fileSr);
                    command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                    return (byte[])command.ExecuteScalar();
                }
            }
        }

        // Browse မှ ပုံများကို Database တွင် မသိမ်းမီ နေရာမစားစေရန် Resize ဖြင့်ချုံ့ပေးမည့် Method
        private Bitmap ResizeImage(Bitmap image, int maxWidth)
        {
            if (image.Width <= maxWidth) return image;

            int newWidth = maxWidth;
            int newHeight = (int)(image.Height * ((float)newWidth / image.Width));

            Bitmap newImage = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }

        private int SaveImageToDatabase(int fileSr, string fileName, byte[] imageBytes, bool bNew)
        {
            byte[] jpgBytes;

            int iDocTypeID = this.cboDocType.SelectedValue != null ? Convert.ToInt32(this.cboDocType.SelectedValue.ToString()) : 106;
            string strDesp = this.txtDescription.Text != "" ? this.txtDescription.Text : fileName;

            using (var msIn = new MemoryStream(imageBytes))
            using (var bmp = new Bitmap(msIn))
            {
                // Browse ကနေရွေးလိုက်တဲ့ ပုံကြီးတွေကို Database မှာ နေရာမစားစေရန် အလိုအလျောက်ချုံ့မည် (Max Width 1600)
                using (Bitmap processedBmp = ResizeImage(bmp, 1600))
                using (var msOut = new MemoryStream())
                {
                    processedBmp.SetResolution(100, 100);
                    var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    var encParams = new EncoderParameters(1);
                    encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 70L); // Quality ကို 70 ဖြင့်သိမ်းမည်
                    processedBmp.Save(msOut, jpgEncoder, encParams);
                    jpgBytes = msOut.ToArray();
                }
            }

            string connectionString = UtilitySql.Sql_CnnStr;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                if (bNew)
                {
                    fileSr = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID)) + 1;

                    string queryInsert = "INSERT INTO PD_Photo_MedicalDischargeRecord_Tmp (DocID, DocTypeID, DocDate, DocNo, ConsultID, PatientID, " +
                                " PhotoSr, Description, Photo, MultiSelected, MainSelected, UserID, Updated) " +
                                " VALUES (@DocID, @DocTypeID, @DocDate, @DocNo, @ConsultID, @PatientID, " +
                                " @PhotoSr, @Description, @Photo, @MultiSelected, @MainSelected, @UserID, @Updated)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                        command.Parameters.AddWithValue("@DocTypeID", iDocTypeID);
                        command.Parameters.AddWithValue("@DocDate", this.dtpDocDT.Value.ToString("dd-MMM-yyyy"));
                        command.Parameters.AddWithValue("@DocNo", this.txtDocNo.Text);
                        command.Parameters.AddWithValue("@ConsultID", UtilitySystem.Sys_ConsultID);
                        command.Parameters.AddWithValue("@PatientID", this.txtPatientID.Text);
                        command.Parameters.AddWithValue("@PhotoSr", fileSr);
                        command.Parameters.AddWithValue("@Description", strDesp);
                        command.Parameters.AddWithValue("@Photo", jpgBytes);
                        command.Parameters.AddWithValue("@MultiSelected", 0);
                        command.Parameters.AddWithValue("@MainSelected", 1);
                        command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                        command.Parameters.AddWithValue("@Updated", 1);

                        command.ExecuteNonQuery();
                    }
                }
                else
                {
                    string queryUpdate = "UPDATE PD_Photo_MedicalDischargeRecord_Tmp SET Description = @Description, DocTypeID = @DocTypeID, Updated = 1 " +
                                         "WHERE UserID = @UserID AND DocID = @DocID AND PhotoSr = @PhotoSr";

                    using (SqlCommand command = new SqlCommand(queryUpdate, connection))
                    {
                        command.Parameters.AddWithValue("@Description", strDesp);
                        command.Parameters.AddWithValue("@DocTypeID", iDocTypeID);
                        command.Parameters.AddWithValue("@UserID", UtilitySystem.Sys_UserID);
                        command.Parameters.AddWithValue("@DocID", this.txtDocID.Text);
                        command.Parameters.AddWithValue("@PhotoSr", fileSr);

                        command.ExecuteNonQuery();
                    }
                }
            }
            return fileSr;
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

            UtilitySystem.Sys_DocID = vNewID;

            string DocShort = UtilitySql.fExecSql("Select ShortCode From Category Where Category_ID=" + UtilitySystem.Sys_DocTypeID);
            DocShort = DocShort == "" ? "D" : DocShort;
            string vDocNo = DocShort + "-" + vNewID;

            UtilitySql.ExecSql("Delete From PD_Photo_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From PD_MDR_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_MedicalDischargeRecord_Tmp (DeptID, BranchID, ConsultID, DocID, DocTypeID, DocNo, DocDate, DocTime, PatientID, UserID, Updated) " +
                            " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", " + UtilitySystem.Sys_ConsultID + ", " + vNewID + ", 106, '" + vDocNo + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_MedicalDischargeRecord_Tmp Set RegNo=p.RegNo, PatientName=p.Patient_Name, GenderID=p.Sex, GenderName=Case When p.Sex=1 Then 'Male' Else 'Female' End, " +
                            " Age=p.Age, Address=p.Address, PhNum=p.Phone From PD_MedicalDischargeRecord_Tmp tmp Join Patient p On tmp.PatientID=p.PatientID Where tmp.UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into PD_MDR_Detail_Tmp (DeptID, BranchID, OrgUnit, ConsultID, DocID, DocTypeID, DocNo, DocDate, DocTime, PatientID, UserID, Updated) " +
                            " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + ", N'10.01. ရွှေဂုံတိုင်ပုဂ္ဂလိကဆေးရုံ', " + UtilitySystem.Sys_ConsultID + ", " + vNewID + ", 106, 'M-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySql.ExecSql("Update PD_MDR_Detail_Tmp Set RegNo=p.RegNo, Age=p.Age, Sex=p.Sex, Sex_M = Case When p.Sex=1 Then 1 Else 0 End, Sex_F = Case When p.Sex=2 Then 1 Else 0 End, " +
                            " AgeRangeID=Case When p.Age >=1 Then 1 When isnull(p.Age,0)<1 And isnull(p.Age_Month,0)>0 Then 2 " +
                            " When isnull(p.Age,0)=0 And isnull(p.Age_Month,0)<=1 Then 3 Else 4 End, " +
                            " AgeRange1=Case When p.Age >=1 Then 1 Else 0 End, AgeRange2=Case When isnull(p.Age,0)<1 And isnull(p.Age_Month,0)>0 Then 1 Else 0 End, AgeRange3=Case When isnull(p.Age,0)=0 And isnull(p.Age_Month,0)<=1 Then 1 Else 0 End, " +
                            " AgeRange4=Case When isnull(p.Age,0)=0 And isnull(p.Age_Day,0)=0 And isnull(p.Age_Month,0)=0 Then 1 Else 0 End " +
                            " From PD_MDR_Detail_Tmp tmp Join Patient p On tmp.PatientID=p.PatientID Where tmp.UserID=" + UtilitySystem.Sys_UserID);

            Reload_Data();

            this.txtDocID.Text = vNewID.ToString();

            this.txtPName.Text = UtilitySystem.Sys_PatientName;
            this.txtRN.Text = UtilitySystem.Sys_SelectedRegNo;

            this.txtAge.Text = UtilitySql.fExecSql("Select Age from Patient where PatientID=" + UtilitySystem.Sys_PatientID);
            this.txtAge.Text = txtAge.Text != "" ? txtAge.Text : "0";

            this.richTextBoxAddress.Text = UtilitySql.fExecSql("Select Address from Patient where PatientID=" + UtilitySystem.Sys_PatientID);

            this.txtPhNo.Text = UtilitySql.fExecSql("Select Phone from Patient where PatientID=" + UtilitySystem.Sys_PatientID);
            this.txtMRegNo.Text = UtilitySystem.Sys_SelectedRegNo;
            this.txtMAgeYear.Text = UtilitySql.fExecSql("Select Age from Patient where PatientID=" + UtilitySystem.Sys_PatientID);
            this.txtMAgeYear.Text = txtAge.Text != "" ? txtAge.Text : "0";

            string strTownship = UtilitySql.fExecSql("Select isnull(TSP_ID,0) from Patient where PatientID=" + UtilitySystem.Sys_PatientID);
            if (!string.IsNullOrEmpty(strTownship) && int.TryParse(strTownship, out int tspId) && tspId > 0)
            {
                this.cboMTownship.SelectedValue = tspId;
                string strState = UtilitySql.fExecSql("Select isnull(StateDivisionID, 0) from Township where TownshipID=" + tspId);

                if (int.TryParse(strState, out int stateId))
                {
                    this.cboState.SelectedValue = stateId;
                }
            }
            else
            {
                this.cboMTownship.SelectedIndex = -1;
                this.cboState.SelectedIndex = -1;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bsEntryTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM PD_MedicalDischargeRecord_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

                bsEntryDetTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM PD_MDR_Detail_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryDetTmp);

                UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_Confirm", UtilitySystem.Sys_ConsultID, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }
                else
                {
                    _parentSSC.Load_Patient_Document();
                }

                this.Invalidate();

                Reload_Data();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ctxMenuPrint.Show(btnPrint, new Point(0, btnPrint.Height));
        }

        private void ctxMenuPrint_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) as return1 From PD_MedicalDischargeRecord Where DocID = " + this.txtDocID.Text)) == 0)
            {
                MessageBox.Show("You need to fill complete data and save this entry first!", "Need To Confirm", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string selectedText = e.ClickedItem.Text;

            if (this.txtDocDate.Text == "")
            {
                this.txtDocDate.Text = this.dtpDocDT.Value.ToString("dd-MMM-yyyy");
            }

            bsEntryTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM PD_MedicalDischargeRecord_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryTmp);

            bsEntryDetTmp.EndEdit();
            UtilitySql.SaveData("SELECT * FROM PD_MDR_Detail_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtEntryDetTmp);

            this.Invalidate();

            switch (selectedText)
            {
                case "Medical Discharge Record Print":
                    UtilitySql.AppendProcedure("PD_MedicalDischargeRecord_Print", Convert.ToDateTime(this.txtDocDate.Text).ToString("dd-MMM-yyyy"), Convert.ToDateTime(this.txtDocDate.Text).ToString("dd-MMM-yyyy"), "", this.txtDocNo.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                    EMR_Win.Reports.Report_Viewer rptPrint = new EMR_Win.Reports.Report_Viewer("PD_MedicalDischargeRecord_Print");
                    rptPrint.ShowDialog();
                    break;

                case "Basic Info && Discharge Detail Print":
                    UtilitySql.AppendProcedure("PD_MDR_Detail_Print", Convert.ToDateTime(this.txtDocDate.Text).ToString("dd-MMM-yyyy"), Convert.ToDateTime(this.txtDocDate.Text).ToString("dd-MMM-yyyy"), "", this.txtDocNo.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                    EMR_Win.Reports.Report_Viewer rptPrint2 = new EMR_Win.Reports.Report_Viewer("PD_Discharge_Detail_Print");
                    rptPrint2.ShowDialog();
                    break;

                case "Medical Certificate of Cause of Death Print":
                    UtilitySql.AppendProcedure("PD_MDR_Detail_Print", Convert.ToDateTime(this.txtDocDate.Text).ToString("dd-MMM-yyyy"), Convert.ToDateTime(this.txtDocDate.Text).ToString("dd-MMM-yyyy"), "", this.txtDocNo.Text, this.txtDocID.Text, UtilitySystem.Sys_UserID);

                    EMR_Win.Reports.Report_Viewer rptPrint3 = new EMR_Win.Reports.Report_Viewer("PD_COD_Print");
                    rptPrint3.ShowDialog();
                    break;

                default:
                    MessageBox.Show("Unknown option clicked.");
                    break;
            }
        }

        private void frmMedicalDischargeRecord_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((bsEntryTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void txtConsultants_DoubleClick(object sender, EventArgs e)
        {
            this.cboConsultants.Visible = true;
            this.cboConsultants.Focus();
            this.txtConsultants.Visible = false;
        }

        private void lblConsultants_DoubleClick(object sender, EventArgs e)
        {
            this.txtConsultants.Visible = true;
            this.txtConsultants.Focus();
            this.cboConsultants.Visible = false;
        }

        private void cboConsultants_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboConsultants.Text != "")
            {
                if (this.txtConsultants.Text == "")
                {
                    this.txtConsultants.Text = this.cboConsultants.Text;
                }
                else
                {
                    this.txtConsultants.Text = this.txtConsultants.Text + ", " + this.cboConsultants.Text;
                }
            }
            this.txtConsultants.Visible = true;
            this.txtConsultants.Focus();
            this.cboConsultants.Visible = false;
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ScanAndUpload();
        }

        // --- Export ထုတ်ရာတွင် ဖိုင်ဆိုဒ်မကြီးစေရန် ဤနေရာကို အသစ်ပြင်ဆင်ထားပါသည် ---
        private void btnExport_Click(object sender, EventArgs e)
        {
            Image image = (Image)imageSliderPhoto.CurrentImage;

            if (image == null)
            {
                MessageBox.Show("No image available to export.");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Export Image File";

                // JPEG ကို ပထမဆုံးထားမည် (Default)
                saveFileDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";
                saveFileDialog.DefaultExt = "jpg";
                saveFileDialog.FilterIndex = 1;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (Bitmap bitmapCopy = new Bitmap(image))
                    {
                        if (saveFileDialog.FilterIndex == 1) // JPEG format
                        {
                            var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                            var encParams = new EncoderParameters(1);

                            // Export ထုတ်ချိန်တွင်လည်း ဖိုင်ဆိုဒ်မကြီးစေရန် Quality ကို ထိန်းထားမည်
                            encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 80L);
                            bitmapCopy.Save(saveFileDialog.FileName, jpgEncoder, encParams);
                        }
                        else if (saveFileDialog.FilterIndex == 2) // PNG
                        {
                            bitmapCopy.Save(saveFileDialog.FileName, ImageFormat.Png);
                        }
                        else // BMP
                        {
                            bitmapCopy.Save(saveFileDialog.FileName, ImageFormat.Bmp);
                        }
                    }

                    MessageBox.Show("Image exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDeleteImg_Click(object sender, EventArgs e)
        {
            int targetPhotoSr = -1;
            if (lstPhoto.SelectedIndices.Count > 0)
            {
                targetPhotoSr = lstPhoto.SelectedIndices[0] + 1;
            }
            else
            {
                targetPhotoSr = imageSliderPhoto.CurrentIndex + 1;
            }

            if (targetPhotoSr <= 0)
            {
                MessageBox.Show("ဖျက်ရန် ပုံကို ရွေးချယ်ထားခြင်း မရှိပါ။", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("ပုံကို အမှန်တကယ် ဖျက်မှာ သေချာပါသလား?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                string query = $"Delete From PD_Photo_MedicalDischargeRecord_Tmp Where DocID={txtDocID.Text} And UserID={UtilitySystem.Sys_UserID} And PhotoSr={targetPhotoSr}";

                UtilitySql.ExecSql(query);

                DataTable dtRemaining = UtilitySql.GetDataTable($"Select PhotoID From PD_Photo_MedicalDischargeRecord_Tmp Where DocID={txtDocID.Text} And UserID={UtilitySystem.Sys_UserID} Order By PhotoID", 0);
                int newSr = 1;
                foreach (DataRow row in dtRemaining.Rows)
                {
                    UtilitySql.ExecSql($"Update PD_Photo_MedicalDischargeRecord_Tmp Set PhotoSr={newSr} Where PhotoID={row["PhotoID"]}");
                    newSr++;
                }

                MessageBox.Show("Delete Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnReload_Click(null, null);
            }
        }

        private void cboState_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboState.SelectedIndex < 0 || this.cboState.SelectedValue == null || this.cboState.SelectedValue is DataRowView)
                return;

            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                cboMState.SelectedValue = cboState.SelectedValue;

                string vStateDivisionID = this.cboState.SelectedValue.ToString();
                DataTable dtTownship = UtilitySql.GetDataTable("Select TownshipID, Name From Township Where StateDivisionID=" + vStateDivisionID + " Order By Name", 0);

                this.cboTownship.DataSource = dtTownship;
                this.cboTownship.ValueMember = "TownshipID";
                this.cboTownship.DisplayMember = "Name";

                this.cboMTownship.DataSource = dtTownship.Copy();
                this.cboMTownship.ValueMember = "TownshipID";
                this.cboMTownship.DisplayMember = "Name";
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void lblPrincipalDiagnosisCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtPCode.Text = UtilitySystem.Sys_SelectedText;
                this.txtPCodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");

                this.txtMPDiagnosisCode.Text = this.txtPCode.Text;
                this.txtMPDiagnosisCodeText.Text = this.txtPCodeText.Text;

                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbC1Code_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtC1Code.Text = UtilitySystem.Sys_SelectedText;
                this.txtC1CodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbC2Code_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtC2Code.Text = UtilitySystem.Sys_SelectedText;
                this.txtC2CodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbCOD1aCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtCOD1aCode.Text = UtilitySystem.Sys_SelectedText;
                this.txtCOD1aCodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");

                this.txtMCod1aCode.Text = this.txtCOD1aCode.Text;
                this.txtMCod1aCodeText.Text = this.txtCOD1aCodeText.Text;

                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbCOD1bCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtCOD1bCode.Text = UtilitySystem.Sys_SelectedText;
                this.txtCOD1bCodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbCOD1cCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtCOD1cCode.Text = UtilitySystem.Sys_SelectedText;
                this.txtCOD1cCodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbCOD1dCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtCOD1dCode.Text = UtilitySystem.Sys_SelectedText;
                this.txtCOD1dCodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbCODPart2Code_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtCOD2Code.Text = UtilitySystem.Sys_SelectedText;
                this.txtCOD2CodeText.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void txtPCodeText_DoubleClick(object sender, EventArgs e)
        {
            lblPrincipalDiagnosisCode_DoubleClick(null, null);
        }

        private void txtC1CodeText_DoubleClick(object sender, EventArgs e)
        {
            lbC1Code_DoubleClick(null, null);
        }

        private void txtC2CodeText_DoubleClick(object sender, EventArgs e)
        {
            lbC2Code_DoubleClick(null, null);
        }

        private void txtCOD1aCodeText_DoubleClick(object sender, EventArgs e)
        {
            lbCOD1aCode_DoubleClick(null, null);
        }

        private void txtCOD1bCodeText_DoubleClick(object sender, EventArgs e)
        {
            lbCOD1bCode_DoubleClick(null, null);
        }

        private void txtCOD1cCodeText_DoubleClick(object sender, EventArgs e)
        {
            lbCOD1cCode_DoubleClick(null, null);
        }

        private void txtCOD1dCodeText_DoubleClick(object sender, EventArgs e)
        {
            lbCOD1dCode_DoubleClick(null, null);
        }

        private void txtCOD2CodeText_DoubleClick(object sender, EventArgs e)
        {
            lbCODPart2Code_DoubleClick(null, null);
        }

        private void chkInvestOther_CheckedChanged(object sender, EventArgs e)
        {
            Check_Noti();
        }

        private void chkInvestSSC_CheckedChanged(object sender, EventArgs e)
        {
            Check_Noti();
        }

        private void chkImageOther_CheckedChanged(object sender, EventArgs e)
        {
            Check_Noti();
        }

        private void chkSSC_CheckedChanged(object sender, EventArgs e)
        {
            Check_Noti();
        }

        private void btnSaveImage_Click(object sender, EventArgs e)
        {
            try
            {
                int fileSr = 0;
                if ((this.lblPage.Text != "") && (this.lblPage.Text != "Page Index"))
                {
                    fileSr = Convert.ToInt32(this.lblPage.Tag);
                }

                string fileName = this.txtDescription.Text;

                Image image = (Image)imageSliderPhoto.CurrentImage;

                byte[] bmpBytes;
                if (image == null)
                {
                    return;
                }
                else
                {
                    bmpBytes = UtilitySystem.ImageToByteArray(image);
                }

                int newId = SaveImageToDatabase(fileSr, fileName, bmpBytes, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to upload {this.txtDescription.Text}. Error: {ex.Message}");
            }

            MessageBox.Show("Temporary Saving Image Complete.", UtilitySystem.Msg_Title);
        }

        private void imageSliderPhoto_LeftButtonClicked(object sender, EventArgs e) { }

        private void imageSliderPhoto_RightButtonClicked(object sender, EventArgs e) { }

        private void imageSliderPhoto_ImageChanged(object sender, ImageChangedEventArgs e)
        {
            if (_syncing)
                return;

            _syncing = true;
            try
            {
                lblPage.Tag = (e.PageIndex + 1).ToString();
                lblPage.Text = "# " + (e.PageIndex + 1).ToString();

                this.cboDocType.SelectedValue = e.DocTypeID;

                if (e.PageIndex >= 0 && e.PageIndex < lstPhoto.Items.Count)
                {
                    if (lstPhoto.SelectedIndices.Count == 0 || lstPhoto.SelectedIndices[0] != e.PageIndex)
                    {
                        lstPhoto.SelectedItems.Clear();
                        lstPhoto.Items[e.PageIndex].Selected = true;
                        lstPhoto.Items[e.PageIndex].Focused = true;
                        lstPhoto.EnsureVisible(e.PageIndex);
                    }

                    this.txtDescription.Text = lstPhoto.Items[e.PageIndex].Text;
                }
                else
                {
                    this.txtDescription.Text = e.Caption;
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private void txtPrinciple_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtPCode.Text = UtilitySystem.Sys_SelectedText;
                this.txtPrinciple.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void tabControlBody_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlBody.SelectedTab == tabImage && !_imagesLoaded)
            {
                if (!string.IsNullOrEmpty(txtDocID.Text))
                {
                    LoadImagesFromDatabase();
                    LoadImagesFromDatabase_ImageSlider();
                    _imagesLoaded = true;
                }
            }
        }

        private void lstPhoto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncing)
                return;

            if (lstPhoto.SelectedIndices.Count == 0)
                return;

            int selectedIndex = lstPhoto.SelectedIndices[0];

            if (imageSliderPhoto.CurrentIndex != selectedIndex)
            {
                imageSliderPhoto.ShowImage(selectedIndex);
            }
        }

        private void txtMPDiagnosisCodeText_DoubleClick(object sender, EventArgs e)
        {
            lblPrincipalDiagnosisCode_DoubleClick(null, null);
        }

        private void txtMCod1aCodeText_DoubleClick(object sender, EventArgs e)
        {
            lbCOD1aCode_DoubleClick(null, null);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete? This will be deleted to all content and photos with this document!", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                string strDocID = this.txtDocID.Text;
                string strConsultID = this.txtConsultID.Text != "" ? this.txtConsultID.Text : "0";

                UtilitySql.ExecSql("Delete From Consult_His Where ConsultID=" + strConsultID);
                UtilitySql.ExecSql("Delete From Patient_Documents Where DocID=" + strDocID);
                UtilitySql.ExecSql("Delete From EMR_Img..PD_Photo Where DocID=" + strDocID);
                UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord Where DocID=" + strDocID);
                UtilitySql.ExecSql("Delete From PD_MDR_Detail Where DocID=" + strDocID);
                UtilitySql.ExecSql("Delete From PD_MedicalDischargeRecord_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Delete From PD_MDR_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                MessageBox.Show("Delete Complete.", UtilitySystem.Msg_Title);

                this.txtDocID.Text = "0";

                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Fill_Tree();
                }
                else
                {
                    _parentSSC.Load_Patient_Document();
                }

                Reload_Data();
            }
        }

        private void btnCollapse_Click(object sender, EventArgs e)
        {
            btnExpand.Visible = true;
            btnExpand.Focus();
            btnCollapse.Visible = false;

            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(false);
            }
            if (_parentSSC != null && !_parentSSC.IsDisposed && _parentSSC.IsHandleCreated)
            {
                _parentSSC.panelLeft.Width = 0;
            }
        }

        private void btnExpand_Click(object sender, EventArgs e)
        {
            btnCollapse.Visible = true;
            btnCollapse.Focus();
            btnExpand.Visible = false;

            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
            if (_parentSSC != null && !_parentSSC.IsDisposed && _parentSSC.IsHandleCreated)
            {
                _parentSSC.panelLeft.Width = 380;
            }
        }

        private void cboMState_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboMState.SelectedIndex < 0 || this.cboMState.SelectedValue == null || this.cboMState.SelectedValue is DataRowView)
                return;

            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                cboState.SelectedValue = cboMState.SelectedValue;

                string vStateDivisionID = this.cboMState.SelectedValue.ToString();
                DataTable dtTownship = UtilitySql.GetDataTable("Select TownshipID, Name From Township Where StateDivisionID=" + vStateDivisionID + " Order By Name", 0);

                this.cboMTownship.DataSource = dtTownship;
                this.cboMTownship.ValueMember = "TownshipID";
                this.cboMTownship.DisplayMember = "Name";

                this.cboTownship.DataSource = dtTownship.Copy();
                this.cboTownship.ValueMember = "TownshipID";
                this.cboTownship.DisplayMember = "Name";
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void cboMTownship_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboMTownship.SelectedValue == null) { return; }
            else if (this.cboMTownship.SelectedValue.ToString() == "System.Data.DataRowView") { return; }

            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.cboTownship.SelectedValue = this.cboMTownship.SelectedValue;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void cboTownship_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboTownship.SelectedValue == null) { return; }
            else if (this.cboTownship.SelectedValue.ToString() == "System.Data.DataRowView") { return; }

            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.cboMTownship.SelectedValue = this.cboTownship.SelectedValue;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void dtpMAdmDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtDOA.Value = this.dtpMAdmDate.Value;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void dtpMDischargeDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtDOD.Value = this.dtpMDischargeDate.Value;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtDOA_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.dtpMAdmDate.Value = this.txtDOA.Value;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtDOD_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.dtpMDischargeDate.Value = this.txtDOD.Value;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtMRegNo_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtRN.Text = this.txtMRegNo.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtRN_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtMRegNo.Text = this.txtRN.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtMName_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtPName.Text = this.txtMName.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtPName_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtMName.Text = this.txtPName.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMMale_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMale.Checked = this.rdoMMale.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMale_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMMale.Checked = this.rdoMale.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoFemale.Checked = this.rdoMFemale.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMFemale.Checked = this.rdoFemale.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMAge1_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoAge1.Checked = this.rdoMAge1.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoAge1_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMAge1.Checked = this.rdoAge1.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMAge2_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoAge2.Checked = this.rdoMAge2.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoAge2_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMAge2.Checked = this.rdoAge2.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMAge3_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoAge3.Checked = this.rdoMAge3.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoAge3_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMAge3.Checked = this.rdoAge3.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoMAge4_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoAge4.Checked = this.rdoMAge4.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void rdoAge4_CheckedChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.rdoMAge4.Checked = this.rdoMAge4.Checked;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtMAgeYear_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtAgeYear.Text = this.txtMAgeYear.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtAgeYear_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtMAgeYear.Text = this.txtAgeYear.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtMPDiagnosis_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.richTextBoxDiagnosis.Text = this.txtMPDiagnosis.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void richTextBoxDiagnosis_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtMPDiagnosis.Text = this.richTextBoxDiagnosis.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtMCod1a_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.richTextBoxDiseasetoDeath.Text = this.txtMCod1a.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void richTextBoxDiseasetoDeath_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtMCod1a.Text = this.richTextBoxDiseasetoDeath.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtMAdmissionNo_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtAdmissionNo.Text = this.txtMAdmissionNo.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void txtAdmissionNo_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing) return;

            _isSyncing = true;
            try
            {
                this.txtMAdmissionNo.Text = this.txtAdmissionNo.Text;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void tabControlBody_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabCtrl = sender as TabControl;
            TabPage tabPage = tabCtrl.TabPages[e.Index];
            Rectangle tabBounds = tabCtrl.GetTabRect(e.Index);

            bool isSelected = (e.State == DrawItemState.Selected);

            Color textColor = isSelected ? Color.DarkGreen : Color.Black;
            Color backColor = isSelected ? Color.White : SystemColors.Control;

            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, tabBounds);
            }

            FontStyle style = isSelected ? FontStyle.Bold : FontStyle.Regular;

            string tabCaption = tabPage.Text.Replace("&&", "&");
            tabCaption = tabCaption.Replace("&", "&&");

            using (Font tabFont = new Font(e.Font, style))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    tabCaption,
                    tabFont,
                    tabBounds,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }
        }

        private void btnScanCZUR_Click(object sender, EventArgs e)
        {
            ScanAndUpload_CZUR();
        }

        private void dtpDocDT_ValueChanged(object sender, EventArgs e)
        {
            this.txtDocDate.Text = this.dtpDocDT.Value.ToString("dd-MMM-yyyy");
        }

        private void Medical_Discharge_Record_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
            {
                _parent.Left_Show_Hide(true);
            }
        }
    }
}