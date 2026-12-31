using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using System.IO;

namespace EMR_Win.UI
{
    public partial class Consultation : Form
    {
        public WaveIn waveSource = null;
        public WaveFileWriter waveFile = null;

        private WaveOut player;

        string srcFolderPath;
        string srcFilePath;
        string DestFolderPath;
        string DestFilePath;

        bool chkPause = false;

        WaveFileReader waveReader;

        DataTable dtConsultTmp;
        BindingSource bsConsultTmp;

        DataTable dtMedicationTmp;
        BindingSource bsMedicationTmp;

        DataTable dtAllergies;
        BindingSource bsAllergies;

        DataTable dtRiskFactor;
        BindingSource bsRiskFactor;

        DataTable dtRelative;
        BindingSource bsRelative;

        DataTable dtLifeStyle;
        BindingSource bsLifeStyle;

        DataTable dtLabHis;
        DataTable dtLabTestHis;

        DataTable dtCurMedication;
        BindingSource bsCurMedication;

        DataTable dtPInfection;
        BindingSource bsPInfection;

        DataTable dtDocument;
        BindingSource bsDocument;

        DataTable dtVaccination;
        BindingSource bsVaccination;
        DateTimePicker dtpVaccinationGrid;
        private bool _isSettingVaccinDate = false;

        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_KEYDOWN = 0x0100;

        private int _vaccinRowIndex = -1;
        private int _vaccinColIndex = -1;
        private bool _cancelVaccinDate = false;

        private bool _isCalendarOpen = false;

        void waveSource_DataAvailable(object sender, WaveInEventArgs e)
        {
            if (waveFile != null)
            {
                waveFile.Write(e.Buffer, 0, e.BytesRecorded);
                waveFile.Flush();
            }
        }

        void waveSource_RecordingStopped(object sender, StoppedEventArgs e)
        {
            if (waveSource != null)
            {
                waveSource.Dispose();
                waveSource = null;
            }

            if (waveFile != null)
            {
                waveFile.Dispose();
                waveFile = null;
            }

            btnRecord.Enabled = true;
        }

        public void playSound(int deviceNumber)
        {
            if (chkPause == true)
            {
                chkPause = false;
                player.Play();
            }
            else
            {
                chkPause = true;
                disposeWave();// stop previous sounds before starting

                waveReader = new NAudio.Wave.WaveFileReader(txtCurFilePath.Text);
                var waveOut = new NAudio.Wave.WaveOut();
                //waveOut.DeviceNumber = deviceNumber;
                player = waveOut;
                player.Init(waveReader);
                player.Play();
            }
        }

        public void disposeWave()
        {
            if (player != null)
            {
                if (player.PlaybackState == NAudio.Wave.PlaybackState.Playing)
                {
                    player.Stop();
                    player.Dispose();
                    player = null;
                }
            }
            if (waveReader != null)
            {
                waveReader.Dispose();
                waveReader = null;
            }
        }

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gradientHeader.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gradientHeader.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gradientHeader.Angle = 90f;

                // gPanelInfo
                gPanelObservation.Color1 = Color.Azure;
                gPanelObservation.Color2 = Color.CadetBlue;
                gPanelObservation.Angle = 90f;

                gPanelConsultation.Color1 = Color.Azure;
                gPanelConsultation.Color2 = Color.CadetBlue;
                gPanelConsultation.Angle = 90f;

                gradientPanelLabResult.Color1 = Color.Azure;
                gradientPanelLabResult.Color2 = Color.CadetBlue;
                gradientPanelLabResult.Angle = 90f;

                gradientPanelInvest.Color1 = Color.Azure;
                gradientPanelInvest.Color2 = Color.CadetBlue;
                gradientPanelInvest.Angle = 90f;

                gradientPanelDoc.Color1 = Color.Azure;
                gradientPanelDoc.Color2 = Color.CadetBlue;
                gradientPanelDoc.Angle = 90f;

                gradientPanelMedication.Color1 = Color.Azure;
                gradientPanelMedication.Color2 = Color.CadetBlue;
                gradientPanelMedication.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Consultation()
        {
            InitializeComponent();
            Customize_Theme();

            this.txtHeight.TextChanged += txtHeight_TextChanged;
            this.txtWeight.TextChanged += txtWeight_TextChanged;
        }

        private void Consultation_Load(object sender, EventArgs e)
        {
            tabConsultation.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabConsultation.DrawItem += tabConsultation_DrawItem;

            tabRegistrationHis.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabRegistrationHis.DrawItem += tabRegistrationHis_DrawItem;

            Default_Load();
            Load_Detail();
            Bind_Data();
            Search_Patient_Info();
            Search_Visit_Info();
            Load_Recording();
        }

        private void Default_Load()
        {
            string strTmp = "";
            strTmp = UtilitySystem.Sys_PatientID.ToString();
            strTmp = strTmp == "" ? "0" : strTmp;
            this.txtPatientID.Text = strTmp;
            strTmp = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + txtPatientID.Text);
            strTmp = strTmp == "" ? "0" : strTmp;
            UtilitySystem.Sys_SelectedRegNo = strTmp;
            this.txtRegNo.Text = strTmp;
            strTmp = UtilitySql.fExecSql("Select Admission_ID From Patient Where PatientID=" + txtPatientID.Text);
            strTmp = strTmp == "" ? "0" : strTmp;
            this.txtAdmissionID.Text = strTmp;

            srcFolderPath = Environment.CurrentDirectory + "\\Recordings\\Temp\\";
            DestFolderPath = UtilitySystem.Sys_RecordingFolderPath + txtRegNo.Text + "\\" + txtConsultNo.Text + "\\";

            if (!Directory.Exists(@srcFolderPath))
            {
                Directory.CreateDirectory(@srcFolderPath);
            }
            if (!Directory.Exists(@DestFolderPath))
            {
                Directory.CreateDirectory(@DestFolderPath);
            }

            srcFilePath = srcFolderPath + "temp.wav";

            UtilitySql.FillCombo(this.cmbDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cmbConsType, "ConsultType", "Name", "Select ConsultType,Name From Consult_Type Order By Name");
            UtilitySql.FillCombo(this.cboPatientType, "PatientType", "Name", "Select PatientType,Name From Patient_Type Order By Name");
            UtilitySql.FillCombo(this.cboLabDoctor, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(this.cboTechnician, "Person_ID", "Person_Name", "Select Person_ID, Person_Name From Person Order By Person_Name");


            dtConsultTmp = UtilitySql.GetDataTable("Select * From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsConsultTmp = new BindingSource();
            bsConsultTmp.DataSource = dtConsultTmp;

            Init_Medication_Grids();

            this.dataGridAllergies.AutoGenerateColumns = false;
            bsAllergies = new BindingSource();

            Load_Allergies();
            Init_Vaccination_Grid();

            this.lstRiskFactor.SelectionMode = SelectionMode.None;
            bsRiskFactor = new BindingSource();
            Load_Previous_History();

            Fill_Tree();
        }

        private void Load_Recording()
        {
            txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
            txtConsultID.Text = txtConsultID.Text != "" ? txtConsultID.Text : "0";

            DataTable dtRecording = UtilitySql.GetDataTable("Select * From Recording Where PatientID=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text, fillOptions.normal);

            txtCurFile.Text = txtCurFile.Text != "" ? txtCurFile.Text : "1";
            txtFileCount.Text = dtRecording.Rows.Count.ToString();

            btnRecordStop.Visible = false;
            btnStopPlay.Visible = false;
            btnPrevious.Visible = false;
            if (dtRecording.Rows.Count > 1)
            {
                btnPlay.Visible = true;
                btnNext.Visible = true;
            }
            else if (dtRecording.Rows.Count > 0)
            {
                btnPlay.Visible = true;
                btnNext.Visible = false;
            }
            else
            {
                btnPlay.Visible = false;
                btnNext.Visible = false;
            }
        }

        private int GetRowInt(DataRow row, string colName)
        {
            if (row == null || !row.Table.Columns.Contains(colName)) return 0;
            object val = row[colName];
            if (val == null || val == DBNull.Value) return 0;
            return int.TryParse(val.ToString().Trim(), out int result) ? result : 0;
        }

        private void Ensure_Tmp_Row(DataTable dt)
        {
            if (dt == null || dt.Rows.Count > 0) return;

            int patientID = UtilitySystem.Sys_PatientID;
            int userID = UtilitySystem.Sys_UserID;
            string regNo = UtilitySql.fExecSql("Select ISNULL(RegNo,'') From Patient Where PatientID=" + patientID);
            string uCode = UtilitySql.fExecSql("Select ISNULL(UCode,'') From Patient Where PatientID=" + patientID);
            string strAdm = UtilitySql.fExecSql("Select ISNULL(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
            int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

            DataRow row = dt.NewRow();
            if (dt.Columns.Contains("PatientID")) row["PatientID"] = patientID;
            if (dt.Columns.Contains("UserID")) row["UserID"] = userID;
            if (dt.Columns.Contains("RegNo")) row["RegNo"] = regNo;
            if (dt.Columns.Contains("UCode")) row["UCode"] = uCode;
            if (dt.Columns.Contains("AdmissionID")) row["AdmissionID"] = admissionID;
            if (dt.Columns.Contains("Deleted")) row["Deleted"] = false;
            if (dt.Columns.Contains("Edited")) row["Edited"] = false;
            if (dt.Columns.Contains("CreateUser")) row["CreateUser"] = userID;
            if (dt.Columns.Contains("CreateDT")) row["CreateDT"] = DateTime.Now;

            dt.Rows.Add(row);
        }

        public void Load_Detail()
        {
            dtRelative = UtilitySql.GetDataTable("Select * From History_Relative_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            Ensure_Tmp_Row(dtRelative);
            bsRelative = new BindingSource();
            bsRelative.DataSource = dtRelative;

            dtLifeStyle = UtilitySql.GetDataTable("Select * From History_Lifestyle_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            Ensure_Tmp_Row(dtLifeStyle);
            bsLifeStyle = new BindingSource();
            bsLifeStyle.DataSource = dtLifeStyle;

            UtilitySql.ExecSql("Delete From Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(
                "Insert Into Patient_Infection_Tmp (PatientID, InfectionID, InfectionName, Selected, Deleted, CreateUser, CreateDT, UserID) " +
                "Select " + UtilitySystem.Sys_PatientID + ", InfectionID, Name, 0, 0, " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_UserID + " From Infection");

            UtilitySql.ExecSql(
                "Update tmp Set Selected=1 " +
                "From Patient_Infection_Tmp tmp " +
                "Join Patient_Infection pi On tmp.PatientID=pi.PatientID And tmp.InfectionID=pi.InfectionID " +
                "Where tmp.UserID=" + UtilitySystem.Sys_UserID + " And isnull(pi.Deleted,0)=0");

            dtPInfection = UtilitySql.GetDataTable("SELECT * FROM Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID + " Order By InfectionName", fillOptions.normal);

            if (bsPInfection == null)
            {
                bsPInfection = new BindingSource();
            }
            bsPInfection.DataSource = dtPInfection;

            this.chkLstInfection.ItemCheck -= chkLstInfection_ItemCheck;
            this.chkLstInfection.DataSource = bsPInfection;
            this.chkLstInfection.DisplayMember = "InfectionName";
            this.chkLstInfection.ValueMember = "InfectionID";

            for (int i = 0; i < dtPInfection.Rows.Count; i++)
            {
                object val = dtPInfection.Rows[i]["Selected"];
                bool isChecked = val != DBNull.Value && Convert.ToInt32(val) == 1;
                this.chkLstInfection.SetItemChecked(i, isChecked);
            }
            this.chkLstInfection.ItemCheck += chkLstInfection_ItemCheck;
        }

        private void Save_Infection()
        {
            int patientID = UtilitySystem.Sys_PatientID;
            int userID = UtilitySystem.Sys_UserID;

            UtilitySql.ExecSql(
                "Update Patient_Infection_Tmp Set Selected = 0, PatientID = " + patientID +
                " Where UserID = " + userID);

            foreach (object item in this.chkLstInfection.CheckedItems)
            {
                if (item is DataRowView rowView)
                {
                    int infectionId = Convert.ToInt32(rowView["InfectionID"]);
                    UtilitySql.ExecSql(
                        "Update Patient_Infection_Tmp Set Selected = 1, Deleted = 0 " +
                        "Where InfectionID = " + infectionId + " And UserID = " + userID);
                }
            }
        }

        private void Load_Previous_History()
        {
            string sql =
                "Select rfd.DiseaseID, ISNULL(d.Name, '') As DiseaseName " +
                "From Risk_Factors_Diseases rfd " +
                "Join Disease d On rfd.DiseaseID = d.DiseaseID " +
                "Where rfd.PatientID=" + UtilitySystem.Sys_PatientID + " And ISNULL(rfd.Deleted, 0) = 0 " +
                "Order By d.Name";

            dtRiskFactor = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsRiskFactor.DataSource = dtRiskFactor;

            this.lstRiskFactor.DataSource = bsRiskFactor;
            this.lstRiskFactor.DisplayMember = "DiseaseName";
            this.lstRiskFactor.ValueMember = "DiseaseID";
        }

        private void Init_Vaccination_Grid()
        {
            this.dgvVaccination.AutoGenerateColumns = false;
            this.dgvVaccineTxtAppDateTime.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.dgvVaccineTxtVaccinationDateTime.DefaultCellStyle.Format = "dd/MM/yyyy";

            this.dgvVaccineTxtAppDateTime.ReadOnly = true;
            this.dgvVaccineTxtVaccinationDateTime.ReadOnly = true;

            dtpVaccinationGrid = new DateTimePicker();
            dtpVaccinationGrid.Format = DateTimePickerFormat.Custom;
            dtpVaccinationGrid.CustomFormat = "dd/MM/yyyy";
            dtpVaccinationGrid.Font = new Font("Pyidaungsu", 9.5F);
            dtpVaccinationGrid.Visible = false;

            dtpVaccinationGrid.DropDown += (s, e) => { _isCalendarOpen = true; };
            dtpVaccinationGrid.ValueChanged += dtpVaccinationGrid_ValueChanged;
            dtpVaccinationGrid.CloseUp += dtpVaccinationGrid_CloseUp;
            dtpVaccinationGrid.Leave += (s, e) => dtpVaccinationGrid.Visible = false;
            dtpVaccinationGrid.KeyDown += dtpVaccinationGrid_KeyDown;

            this.dgvVaccination.Controls.Add(dtpVaccinationGrid);

            this.dgvVaccination.CellMouseDown -= dgvVaccination_CellMouseDown;
            this.dgvVaccination.CellMouseDown += dgvVaccination_CellMouseDown;
            this.dgvVaccination.Scroll += (s, e) => dtpVaccinationGrid.Visible = false;
            this.dgvVaccination.ColumnWidthChanged += (s, e) => dtpVaccinationGrid.Visible = false;
            this.dgvVaccination.DataError += (s, e) => { e.ThrowException = false; };

            bsVaccination = new BindingSource();
            Load_Vaccination();
        }

        private void Load_Vaccination()
        {
            dtVaccination = UtilitySql.GetDataTable(
                "Select * From Vaccination_Tmp Where UserID=" + UtilitySystem.Sys_UserID +
                " And PatientID=" + UtilitySystem.Sys_PatientID +
                " And isnull(Deleted,0)=0 Order By AutoID",
                fillOptions.normal);
            bsVaccination.DataSource = dtVaccination;
            this.dgvVaccination.DataSource = bsVaccination;
        }

        private bool IsVaccinationDateColumn(int columnIndex)
        {
            if (columnIndex < 0 || columnIndex >= this.dgvVaccination.Columns.Count) return false;
            string colName = this.dgvVaccination.Columns[columnIndex].Name;
            return colName == "dgvVaccineTxtAppDateTime" || colName == "dgvVaccineTxtVaccinationDateTime";
        }

        private void Load_Allergies()
        {
            string sql =
                "Select pa.*, ISNULL(s.SeverityName, '') As SeverityName " +
                "From Patient_Allergy pa " +
                "Left Join Severity s On pa.SeverityID = s.SeverityID " +
                "Where pa.PatientID=" + UtilitySystem.Sys_PatientID + " And isnull(pa.Deleted,0)=0";

            dtAllergies = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsAllergies.DataSource = dtAllergies;
            this.dataGridAllergies.DataSource = bsAllergies;
        }

        private void Fill_Tree()
        {
            this.trvDocument.Nodes.Clear();
            this.trvDoc.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            TreeNode nodeParent = trvDocument.Nodes.Add(vKey, vText);
            TreeNode nodeParent1 = trvDoc.Nodes.Add(vKey, vText);

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By CategoryDesp", fillOptions.normal);

            dtTreeChild = new DataTable();

            TreeNode nodeSummray = trvDocument.Nodes.Add("p-0", "Summary Form");
            TreeNode nodeSummray1 = trvDoc.Nodes.Add("p-0", "Summary Form");

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = trvDocument.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From EMR_IMG..[PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + UtilitySystem.Sys_PatientID +
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent1 = trvDoc.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From EMR_IMG..[PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + UtilitySystem.Sys_PatientID +
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent1.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

            ColorNodes(nodeSummray1, Color.MediumVioletRed, Color.DodgerBlue);

            trvDocument.ExpandAll();
            trvDoc.ExpandAll();
        }

        private static bool FindNode(TreeNode n)
        {
            if (n.Nodes.Count == 0)
                return n.Name == noteID.ToString();
            else
            {
                while (n.Nodes.Count > 0)
                {
                    foreach (TreeNode tn in n.Nodes)
                    {
                        if (tn.Name == noteID.ToString())
                            return true;
                        else
                            n = tn;
                    }
                }
                return false;
            }
        }

        protected void ColorNodes(TreeNode root, Color firstColor, Color secondColor)
        {
            root.ForeColor = root.Index % 2 == 0 ? firstColor : secondColor;

            foreach (TreeNode childNode in root.Nodes)
            {
                Color nextColor = childNode.ForeColor = childNode.Index % 2 == 0 ? firstColor : secondColor;

                if (childNode.Nodes.Count > 0)
                {
                    // alternate colors for the next node
                    if (nextColor == firstColor)
                        ColorNodes(childNode, secondColor, firstColor);
                    else
                        ColorNodes(childNode, firstColor, secondColor);
                }
            }
        }

        private void Reload_Data()
        {
            dtConsultTmp = UtilitySql.GetDataTable("Select * From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsConsultTmp.DataSource = dtConsultTmp;
            bsConsultTmp.ResetBindings(false);

            if (dtConsultTmp.Rows.Count > 0)
            {
                this.txtConsultID.Text = dtConsultTmp.Rows[0]["ConsultID"].ToString();
                UtilitySystem.Sys_ConsultID = Convert.ToInt32(this.txtConsultID.Text);
                txtPatientID.Text = dtConsultTmp.Rows[0]["PatientID"].ToString();

                Search_Patient_Info();
            }

            // --- ဒီနေရာကို ပြင်ပါ ---
            Load_Medication();
            Load_CurMedication();
            // -----------------------

            dtRelative = UtilitySql.GetDataTable("Select * From History_Relative_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            Ensure_Tmp_Row(dtRelative);
            bsRelative.DataSource = dtRelative;
            bsRelative.ResetBindings(false);

            dtLifeStyle = UtilitySql.GetDataTable("Select * From History_Lifestyle_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            Ensure_Tmp_Row(dtLifeStyle);
            bsLifeStyle.DataSource = dtLifeStyle;
            bsLifeStyle.ResetBindings(false);

            Load_LifeStyle_Status_Check();
            Fill_Tree();

            Load_Recording();
        }



        private void Calculate_BMI()
        {
            if (double.TryParse(this.txtHeight.Text.Trim(), out double heightCm) &&
                double.TryParse(this.txtWeight.Text.Trim(), out double weightKg) &&
                heightCm > 0 && weightKg > 0)
            {
                double heightM = heightCm / 100.0;
                double bmi = Math.Round(weightKg / (heightM * heightM), 2);

                this.txtBMI.Text = bmi.ToString("0.00");

                if (bmi < 18.5)
                {
                    this.txtCondition.Text = "Underweight";
                }
                else if (bmi < 25.0)
                {
                    this.txtCondition.Text = "Normal";
                }
                else if (bmi < 30.0)
                {
                    this.txtCondition.Text = "Overweight";
                }
                else
                {
                    this.txtCondition.Text = "Obese";
                }
            }
            else
            {
                this.txtBMI.Text = "";
                this.txtCondition.Text = "";
            }

            if (this.txtBMI.DataBindings["Text"] != null)
            {
                this.txtBMI.DataBindings["Text"].WriteValue();
            }

            if (this.txtCondition.DataBindings["Text"] != null)
            {
                this.txtCondition.DataBindings["Text"].WriteValue();
            }
        }

        private void Bind_Data()
        {
            this.txtConsultID.DataBindings.Add("Text", bsConsultTmp, "ConsultID", true);
            this.txtConsultNo.DataBindings.Add("Text", bsConsultTmp, "ConsultNo", true);
            this.txtCreateUser.DataBindings.Add("Text", bsConsultTmp, "CreateUser", true);
            this.txtCreateDT.DataBindings.Add("Text", bsConsultTmp, "CreateDT", true);

            this.cmbConsType.DataBindings.Add("SelectedValue", bsConsultTmp, "ConsultType", true);
            this.cboPatientType.DataBindings.Add("SelectedValue", bsConsultTmp, "PatientType", true);

            this.cmbDoctor.DataBindings.Add("SelectedValue", bsConsultTmp, "DoctorID", true);

            // Vitals
            this.dtNDate.DataBindings.Add("Value", bsConsultTmp, "VitalsDate", true);
            this.dtNTime.DataBindings.Add("Value", bsConsultTmp, "VitalsTime", true);
            this.txtPulse.DataBindings.Add("Text", bsConsultTmp, "PulseMin", true);
            this.txtTemperature.DataBindings.Add("Text", bsConsultTmp, "Temperature", true);
            this.txtRespiratoryRate.DataBindings.Add("Text", bsConsultTmp, "Respiratory_Rate", true);
            this.txtBloodOxy.DataBindings.Add("Text", bsConsultTmp, "Blood_Oxygen_Substration", true);
            this.txtRBS.DataBindings.Add("Text", bsConsultTmp, "RBS", true);
            this.txtHeight.DataBindings.Add("Text", bsConsultTmp, "Height", true);
            this.txtWeight.DataBindings.Add("Text", bsConsultTmp, "Weight", true);
            this.txtBMI.DataBindings.Add("Text", bsConsultTmp, "BMI", true);
            this.txtCondition.DataBindings.Add("Text", bsConsultTmp, "Condition", true);
            this.txtSystolic.DataBindings.Add("Text", bsConsultTmp, "Systolic_blood_pressure", true);
            this.txtDiastolic.DataBindings.Add("Text", bsConsultTmp, "Diastolic_blood_pressure", true);
            this.txtGCS.DataBindings.Add("Text", bsConsultTmp, "GCS", true);

            // Consult
            this.dtpConsultDate.DataBindings.Add("Value", bsConsultTmp, "CDate", true);
            this.dtpConsultTime.DataBindings.Add("Value", bsConsultTmp, "CTime", true);
            this.richTextBoxComplaint.DataBindings.Add("Text", bsConsultTmp, "Complaint", true);
            this.richTextBoxHOPI.DataBindings.Add("Text", bsConsultTmp, "HOPI", true);
            this.richTextBoxPhyExam.DataBindings.Add("Text", bsConsultTmp, "Physical_Exam", true);
            this.richTextBoxDiagnosis.DataBindings.Add("Text", bsConsultTmp, "Diagnosis", true);
            this.richTextBoxFollowUp.DataBindings.Add("Text", bsConsultTmp, "Note", true);

            // Investigation
            this.richTextBoxInvestigation.DataBindings.Add("Text", bsConsultTmp, "Investigation", true);

            // Medication
            this.dtVisitDate.DataBindings.Add("Value", bsConsultTmp, "TreatmentDate", true);
            this.dtAppointmentDate.DataBindings.Add("Value", bsConsultTmp, "AppointmentDate", true);
            this.richTextBoxTreatment.DataBindings.Add("Text", bsConsultTmp, "Treatment", true);
            this.richTextBoxSpecial.DataBindings.Add("Text", bsConsultTmp, "Instruction", true);
            this.richTextBoxRefer.DataBindings.Add("Text", bsConsultTmp, "ReferTo", true);

            // Relative
            this.txtCancer.DataBindings.Add("Text", bsRelative, "Cancer", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtDiabetes.DataBindings.Add("Text", bsRelative, "Diabetes", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtHeartProblems.DataBindings.Add("Text", bsRelative, "HeartProblems", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtEpilepsy.DataBindings.Add("Text", bsRelative, "Epilepsy", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtSuicide.DataBindings.Add("Text", bsRelative, "Suicide", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtTuberculosis.DataBindings.Add("Text", bsRelative, "Tuberculosis", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtHighBloodPressure.DataBindings.Add("Text", bsRelative, "HighBloodPressure", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtStroke.DataBindings.Add("Text", bsRelative, "Stroke", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtMentalIllness.DataBindings.Add("Text", bsRelative, "MentalIllness", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOtherRelative.DataBindings.Add("Text", bsRelative, "Other", true, DataSourceUpdateMode.OnPropertyChanged);

            // LifeStyle
            this.txtTobacco.DataBindings.Add("Text", bsLifeStyle, "TobaccoDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtCoffee.DataBindings.Add("Text", bsLifeStyle, "CoffeeDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtAlcohol.DataBindings.Add("Text", bsLifeStyle, "AlcoholDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtRecreationalDrugs.DataBindings.Add("Text", bsLifeStyle, "RecreationalDrugsDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtCounseling.DataBindings.Add("Text", bsLifeStyle, "CounselingDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtExercisePatterns.DataBindings.Add("Text", bsLifeStyle, "ExercisePatternsDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtHazardousActivities.DataBindings.Add("Text", bsLifeStyle, "HazardousActivitiesDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtSleepPatterns.DataBindings.Add("Text", bsLifeStyle, "SleepPatternsDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtSeatbeltUse.DataBindings.Add("Text", bsLifeStyle, "SeatbeltUseDesp", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtOtherLifeStyle.DataBindings.Add("Text", bsLifeStyle, "Other", true, DataSourceUpdateMode.OnPropertyChanged);

            this.txtTobaccoStatus.DataBindings.Add("Text", bsLifeStyle, "Tobacco", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtCoffeeStatus.DataBindings.Add("Text", bsLifeStyle, "Coffee", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtAlcoholStatus.DataBindings.Add("Text", bsLifeStyle, "Alcohol", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtRecreationalDrugsStatus.DataBindings.Add("Text", bsLifeStyle, "RecreationalDrugs", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtCounselingStatus.DataBindings.Add("Text", bsLifeStyle, "Counseling", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtExercisePatternsStatus.DataBindings.Add("Text", bsLifeStyle, "ExercisePatterns", true, DataSourceUpdateMode.OnPropertyChanged);
            this.txtHazardousActivitiesStatus.DataBindings.Add("Text", bsLifeStyle, "HazardousActivities", true, DataSourceUpdateMode.OnPropertyChanged);

            this.dtpTobacco.DataBindings.Add("Value", bsLifeStyle, "TobaccoQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);
            this.dtpCoffee.DataBindings.Add("Value", bsLifeStyle, "CoffeeQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);
            this.dtpAlcohol.DataBindings.Add("Value", bsLifeStyle, "AlcoholQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);
            this.dtpRDrug.DataBindings.Add("Value", bsLifeStyle, "RecreationalDrugsQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);
            this.dtpCounseling.DataBindings.Add("Value", bsLifeStyle, "CounselingQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);
            this.dtpExercise.DataBindings.Add("Value", bsLifeStyle, "ExercisePatternsQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);
            this.dtpHazard.DataBindings.Add("Value", bsLifeStyle, "HazardousActivitiesQuitDate", true, DataSourceUpdateMode.OnPropertyChanged, DateTime.Today);

            Load_LifeStyle_Status_Check();
        }

        private void Load_LifeStyle_Status_Check()
        {
            if (dtLifeStyle == null || dtLifeStyle.Rows.Count == 0) return;

            DataRow row = dtLifeStyle.Rows[0];

            SetLifeStyleRadio(GetRowInt(row, "Tobacco"), rdoTCurrent, rdoTQuit, rdoTNever, rdoTNA);
            SetLifeStyleRadio(GetRowInt(row, "Coffee"), rdoCCurrent, rdoCQuit, rdoCNever, rdoCNA);
            SetLifeStyleRadio(GetRowInt(row, "Alcohol"), rdoACurrent, rdoAQuit, rdoANever, rdoANA);
            SetLifeStyleRadio(GetRowInt(row, "RecreationalDrugs"), rdoRCurrent, rdoRQuit, rdoRNever, rdoRNA);
            SetLifeStyleRadio(GetRowInt(row, "Counseling"), rdoGCurrent, rdoGQuit, rdoGNever, rdoGNA);
            SetLifeStyleRadio(GetRowInt(row, "ExercisePatterns"), rdoECurrent, rdoEQuit, rdoENever, rdoENA);
            SetLifeStyleRadio(GetRowInt(row, "HazardousActivities"), rdoHCurrent, rdoHQuit, rdoHNever, rdoHNA);
        }

        private int GetLifeStyleStatus(RadioButton rdoCur, RadioButton rdoQuit, RadioButton rdoNever, RadioButton rdoNA)
        {
            if (rdoCur.Checked) return 1;
            if (rdoQuit.Checked) return 2;
            if (rdoNever.Checked) return 3;
            if (rdoNA.Checked) return 4;
            return 0;
        }

        private void SetLifeStyleRadio(int status, RadioButton rdoCur, RadioButton rdoQuit, RadioButton rdoNever, RadioButton rdoNA)
        {
            if (status == 1) rdoCur.Checked = true;
            else if (status == 2) rdoQuit.Checked = true;
            else if (status == 3) rdoNever.Checked = true;
            else rdoNA.Checked = true;
        }

        private void Sync_LifeStyle_Status()
        {
            if (dtLifeStyle == null || dtLifeStyle.Rows.Count == 0) return;

            DataRow row = dtLifeStyle.Rows[0];
            if (dtLifeStyle.Columns.Contains("Tobacco"))
                row["Tobacco"] = GetLifeStyleStatus(rdoTCurrent, rdoTQuit, rdoTNever, rdoTNA);
            if (dtLifeStyle.Columns.Contains("Coffee"))
                row["Coffee"] = GetLifeStyleStatus(rdoCCurrent, rdoCQuit, rdoCNever, rdoCNA);
            if (dtLifeStyle.Columns.Contains("Alcohol"))
                row["Alcohol"] = GetLifeStyleStatus(rdoACurrent, rdoAQuit, rdoANever, rdoANA);
            if (dtLifeStyle.Columns.Contains("RecreationalDrugs"))
                row["RecreationalDrugs"] = GetLifeStyleStatus(rdoRCurrent, rdoRQuit, rdoRNever, rdoRNA);
            if (dtLifeStyle.Columns.Contains("Counseling"))
                row["Counseling"] = GetLifeStyleStatus(rdoGCurrent, rdoGQuit, rdoGNever, rdoGNA);
            if (dtLifeStyle.Columns.Contains("ExercisePatterns"))
                row["ExercisePatterns"] = GetLifeStyleStatus(rdoECurrent, rdoEQuit, rdoENever, rdoENA);
            if (dtLifeStyle.Columns.Contains("HazardousActivities"))
                row["HazardousActivities"] = GetLifeStyleStatus(rdoHCurrent, rdoHQuit, rdoHNever, rdoHNA);
        }

        private void Search_Patient_Info()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();
            this.lblName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblRegNo.Text = UtilitySql.fExecSql("Select RegNo From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblAge.Text = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + this.txtPatientID.Text);
            this.lblUniqueCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + this.txtPatientID.Text);
        }

        private void Search_Visit_Info()
        {
            this.txtConsultID.Text = UtilitySystem.Sys_ConsultID.ToString();
            this.txtConsultNo.Text = UtilitySql.fExecSql("Select ConsultNo From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Vitals
            string strVDate = UtilitySql.fExecSql("Select VitalsDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strVTime = UtilitySql.fExecSql("Select VitalsTime From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strVDate = strVDate != "" ? strVDate : DateTime.Today.ToString("dd/MM/yyyy");
            strVTime = strVTime != "" ? strVTime : DateTime.Now.ToString("dd/MM/yyyy hh:mm");
            this.dtNDate.Value = Convert.ToDateTime(strVDate);
            this.dtNTime.Value = Convert.ToDateTime(strVTime);
            this.txtPulse.Text = UtilitySql.fExecSql("Select PulseMin From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtTemperature.Text = UtilitySql.fExecSql("Select Temperature From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtRespiratoryRate.Text = UtilitySql.fExecSql("Select Respiratory_Rate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtBloodOxy.Text = UtilitySql.fExecSql("Select Blood_Oxygen_Substration From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtRBS.Text = UtilitySql.fExecSql("Select RBS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtHeight.Text = UtilitySql.fExecSql("Select Height From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtWeight.Text = UtilitySql.fExecSql("Select Weight From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtBMI.Text = UtilitySql.fExecSql("Select BMI From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtCondition.Text = UtilitySql.fExecSql("Select Condition From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtSystolic.Text = UtilitySql.fExecSql("Select Systolic_blood_pressure From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtDiastolic.Text = UtilitySql.fExecSql("Select Diastolic_blood_pressure From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.txtGCS.Text = UtilitySql.fExecSql("Select GCS From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Consult
            string strCDate = UtilitySql.fExecSql("Select CDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strCTime = UtilitySql.fExecSql("Select CTime From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strCDate = strCDate != "" ? strCDate : DateTime.Today.ToString("dd/MM/yyyy");
            strCTime = strCTime != "" ? strCTime : DateTime.Now.ToString("dd/MM/yyyy hh:mm");
            this.dtpConsultDate.Value = Convert.ToDateTime(strCDate);
            this.dtpConsultTime.Value = Convert.ToDateTime(strCTime);
            this.richTextBoxComplaint.Text = UtilitySql.fExecSql("Select Complaint From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxHOPI.Text = UtilitySql.fExecSql("Select HOPI From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxPhyExam.Text = UtilitySql.fExecSql("Select Physical_Exam From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxDiagnosis.Text = UtilitySql.fExecSql("Select Diagnosis From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxFollowUp.Text = UtilitySql.fExecSql("Select Note From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Investigation
            this.richTextBoxInvestigation.Text = UtilitySql.fExecSql("Select Investigation From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);

            // Medication
            string strTDate = UtilitySql.fExecSql("Select TreatmentDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            string strADate = UtilitySql.fExecSql("Select AppointmentDate From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            strTDate = strTDate != "" ? strTDate : DateTime.Today.ToString("dd/MM/yyyy");
            strADate = strADate != "" ? strADate : DateTime.Today.ToString("dd/MM/yyyy");
            this.dtVisitDate.Value = Convert.ToDateTime(strTDate);
            this.dtAppointmentDate.Value = Convert.ToDateTime(strADate);
            this.richTextBoxTreatment.Text = UtilitySql.fExecSql("Select Treatment From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxSpecial.Text = UtilitySql.fExecSql("Select Instruction From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
            this.richTextBoxRefer.Text = UtilitySql.fExecSql("Select ReferTo From Consult_Tmp Where UserID= " + UtilitySystem.Sys_UserID + " And ConsultID=" + this.txtConsultID.Text);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if ((bsConsultTmp.Count > 0) && (this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Save_Entry();
                }
            }

            int vNewID = 0;

            Object[] param = { "ConsultID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(ConsultID, 0) <> 0");

            UtilitySql.ExecSql(
                "Insert Into Consult_Tmp (ConsultID, ConsultNo, TreatmentDate, AppointmentDate, VitalsDate, VitalsTime, CDate, CTime, PatientID, UserID, Updated) " +
                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            Reload_Data();

            this.cmbDoctor.SelectedIndex = -1;
            this.cmbConsType.SelectedIndex = -1;
            this.cboPatientType.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ctxMenuOptions.Show(btnSave, new Point(0, btnSave.Height));
        }

        private void Save_Entry()
        {
            try
            {
                txtCreateUser.Text = string.IsNullOrEmpty(txtCreateUser.Text) ? UtilitySystem.Sys_UserID.ToString() : txtCreateUser.Text;
                txtCreateDT.Text = string.IsNullOrEmpty(txtCreateDT.Text) ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") : txtCreateDT.Text;

                this.Validate();

                bsConsultTmp.EndEdit();
                if (dtConsultTmp.Rows.Count > 0)
                {
                    this.txtConsultID.Text = dtConsultTmp.Rows[0]["ConsultID"].ToString();
                }
                UtilitySql.SaveData("SELECT * FROM Consult_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtConsultTmp);

                bsMedicationTmp.EndEdit();
                UtilitySql.SaveData("SELECT * FROM Medication_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtMedicationTmp);

                bsRelative.EndEdit();
                UtilitySql.SaveData("SELECT * FROM History_Relative_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtRelative);

                bsLifeStyle.EndEdit();
                Sync_LifeStyle_Status();
                bsLifeStyle.EndEdit();
                UtilitySql.SaveData("SELECT * FROM History_Lifestyle_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtLifeStyle);

                Save_Vaccination();
                Save_CurMedication();
                Save_Infection();
                UtilitySql.AppendProcedure("Consult_Confirm", this.txtConsultID.Text, UtilitySystem.Sys_UserID);

                this.Invalidate();

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this visit/consult?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Consult Where ConsultID=" + this.txtConsultID.Text);
                UtilitySql.ExecSql("Delete From Medication Where ConsultID=" + this.txtConsultID.Text);

                int vNewID = 0;

                Object[] param = { "ConsultID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
                vNewID = Int32.Parse(param[1].ToString());

                UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(ConsultID, 0) <> 0");

                UtilitySql.ExecSql("Insert Into Consult_Tmp (ConsultID, ConsultNo, CDate, CTime, PatientID, UserID, Updated) " +
                                " Values (" + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

                Reload_Data();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            Form frm = new Consult_Browser();
            frm.ShowDialog();
            if (!UtilitySystem.ChkSkip)
            {
                UtilitySql.AppendProcedure("Consult_EditInsert", UtilitySystem.Sys_SelectedConsultID, UtilitySystem.Sys_UserID);
                Reload_Data();
                UtilitySystem.ChkSkip = true;
            }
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

        private void panelLabResult_Paint(object sender, PaintEventArgs e)
        {

        }



        private void btnDocScan_Click(object sender, EventArgs e)
        {
            Form frmPopup = new Image_Document();
            frmPopup.ShowDialog();
        }

        private void txtHeight_TextChanged(object sender, EventArgs e)
        {
            Calculate_BMI();
        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            Calculate_BMI();
        }

        private void btnGCS_Click(object sender, EventArgs e)
        {
            using (GCS_Form frm = new GCS_Form())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    this.txtGCS.Text = frm.GcsScore.ToString();

                    if (this.txtGCS.DataBindings["Text"] != null)
                    {
                        this.txtGCS.DataBindings["Text"].WriteValue();
                    }
                }
            }
        }

        private void cmbDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Show_Doctor_Spec();
        }

        private void Show_Doctor_Spec()
        {
            if (this.cmbDoctor.SelectedValue == null || this.cmbDoctor.SelectedValue is DataRowView)
            {
                this.lblSpec.Text = "";
                return;
            }

            if (int.TryParse(this.cmbDoctor.SelectedValue.ToString(), out int doctorID))
            {
                string spec = UtilitySql.fExecSql(
                    "Select ISNULL(ds.Doctor_Special_Name, '') " +
                    "From Person p " +
                    "Left Join Doctor_Special ds On p.Doctor_Special_ID = ds.Doctor_Special_ID " +
                    "Where p.Person_ID=" + doctorID);

                this.lblSpec.Text = spec;
            }
            else
            {
                this.lblSpec.Text = "";
            }
        }

        private void btnAllergiesAdd_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(this.txtPatientID.Text)
                ? UtilitySystem.Sys_PatientID
                : Convert.ToInt32(this.txtPatientID.Text);

            using (Registration_Allergies frm = new Registration_Allergies())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_Allergies();
                }
            }
        }

        private void btnRemoveAllergies_Click(object sender, EventArgs e)
        {
            if (this.dataGridAllergies.CurrentRow == null) return;

            string strAllergyID = this.dataGridAllergies.CurrentRow.Cells["dgvAllergyID"].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(strAllergyID)) return;

            if (MessageBox.Show("Are you sure to delete this allergy?", UtilitySystem.Msg_Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                int patientID = UtilitySystem.Sys_PatientID;
                int userID = UtilitySystem.Sys_UserID;

                UtilitySql.ExecSql(
                    "Update Patient_Allergy Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                    " Where PatientID=" + patientID + " And AllergyID=" + strAllergyID);

                UtilitySql.ExecSql(
                    "Update Patient_Allergy_Detail Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                    " Where PatientID=" + patientID + " And AllergyID=" + strAllergyID);

                Load_Allergies();
            }
        }

        private void dataGridAllergies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dataGridAllergies.Rows[e.RowIndex].IsNewRow) return;

            string strAllergyID = this.dataGridAllergies.Rows[e.RowIndex].Cells["dgvAllergyID"].Value?.ToString() ?? "";
            if (!int.TryParse(strAllergyID, out int allergyID) || allergyID <= 0) return;

            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(this.txtPatientID.Text)
                ? UtilitySystem.Sys_PatientID
                : Convert.ToInt32(this.txtPatientID.Text);

            using (Registration_Allergies frm = new Registration_Allergies(allergyID))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_Allergies();
                }
            }
        }

        private void btnEditInfection_Click(object sender, EventArgs e)
        {

        }

        private void dgvVaccination_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (e.RowIndex < 0 || !IsVaccinationDateColumn(e.ColumnIndex))
            {
                dtpVaccinationGrid.Visible = false;
                return;
            }

            this.dgvVaccination.EndEdit();
            bsVaccination.EndEdit();

            if (e.RowIndex >= this.dgvVaccination.Rows.Count) return;

            _vaccinRowIndex = e.RowIndex;
            _vaccinColIndex = e.ColumnIndex;
            _cancelVaccinDate = false;
            _isCalendarOpen = false;

            this.dgvVaccination.CurrentCell = this.dgvVaccination.Rows[e.RowIndex].Cells[e.ColumnIndex];

            Rectangle rect = this.dgvVaccination.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            dtpVaccinationGrid.Bounds = rect;

            _isSettingVaccinDate = true;
            object cellVal = this.dgvVaccination.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (cellVal != null && cellVal != DBNull.Value && DateTime.TryParse(cellVal.ToString(), out DateTime parsedDate))
            {
                dtpVaccinationGrid.Value = parsedDate;
            }
            else
            {
                dtpVaccinationGrid.Value = DateTime.Today;
            }
            _isSettingVaccinDate = false;

            this.BeginInvoke(new Action(() =>
            {
                if (_vaccinRowIndex < 0 || _vaccinColIndex < 0) return;

                dtpVaccinationGrid.Visible = true;
                dtpVaccinationGrid.Focus();
                PostMessage(dtpVaccinationGrid.Handle, WM_KEYDOWN, (IntPtr)Keys.F4, IntPtr.Zero);
            }));
        }

        private void Apply_Vaccination_Date()
        {
            if (_cancelVaccinDate || _vaccinRowIndex < 0 || _vaccinColIndex < 0) return;
            if (_vaccinRowIndex >= this.dgvVaccination.Rows.Count) return;

            string dataProp = this.dgvVaccination.Columns[_vaccinColIndex].DataPropertyName;
            DateTime picked = dtpVaccinationGrid.Value.Date;

            object valueToSet = (dtVaccination != null && dtVaccination.Columns.Contains(dataProp) &&
                                 dtVaccination.Columns[dataProp].DataType == typeof(DateTime))
                ? (object)picked
                : picked.ToString("dd/MM/yyyy");

            if (this.dgvVaccination.Rows[_vaccinRowIndex].IsNewRow)
            {
                bsVaccination.CancelEdit();
                DataRowView drv = (DataRowView)bsVaccination.AddNew();
                drv["PatientID"] = UtilitySystem.Sys_PatientID;
                drv["Deleted"] = false;
                drv[dataProp] = valueToSet;
                bsVaccination.EndEdit();

                int newIndex = bsVaccination.IndexOf(drv);
                if (newIndex >= 0) _vaccinRowIndex = newIndex;
            }
            else if (this.dgvVaccination.Rows[_vaccinRowIndex].DataBoundItem is DataRowView drv)
            {
                drv[dataProp] = valueToSet;
                bsVaccination.EndEdit();
            }

            if (_vaccinRowIndex >= 0 && _vaccinRowIndex < this.dgvVaccination.Rows.Count)
            {
                this.dgvVaccination.CurrentCell = this.dgvVaccination.Rows[_vaccinRowIndex].Cells[_vaccinColIndex];
            }
            this.dgvVaccination.Refresh();
        }

        private void dtpVaccinationGrid_ValueChanged(object sender, EventArgs e)
        {
            if (_isSettingVaccinDate || _isCalendarOpen) return;
            Apply_Vaccination_Date();
        }

        private void dtpVaccinationGrid_CloseUp(object sender, EventArgs e)
        {
            _isCalendarOpen = false;
            if (!_cancelVaccinDate)
            {
                Apply_Vaccination_Date();
            }
            dtpVaccinationGrid.Visible = false;
        }

        private void dtpVaccinationGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Apply_Vaccination_Date();
                dtpVaccinationGrid.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _cancelVaccinDate = true;
                dtpVaccinationGrid.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void Save_Vaccination()
        {
            if (dtpVaccinationGrid != null) dtpVaccinationGrid.Visible = false;

            this.dgvVaccination.EndEdit();
            bsVaccination.EndEdit();

            int patientID = UtilitySystem.Sys_PatientID;
            string regNo = UtilitySql.fExecSql("Select isnull(RegNo,'') From Patient Where PatientID=" + patientID);
            string uCode = UtilitySql.fExecSql("Select isnull(UCode,'') From Patient Where PatientID=" + patientID);
            string strAdm = UtilitySql.fExecSql("Select isnull(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
            int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

            for (int i = dtVaccination.Rows.Count - 1; i >= 0; i--)
            {
                DataRow row = dtVaccination.Rows[i];
                if (row.RowState == DataRowState.Deleted) continue;

                bool isEmpty =
                    string.IsNullOrWhiteSpace(row["VaccinationName"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["VaccineName"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["Vaccinator"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["VaccinationSite"]?.ToString()) &&
                    string.IsNullOrWhiteSpace(row["Remark"]?.ToString()) &&
                    (row["AppointmentDateTime"] == DBNull.Value || string.IsNullOrWhiteSpace(row["AppointmentDateTime"].ToString())) &&
                    (row["VaccinationDateTime"] == DBNull.Value || string.IsNullOrWhiteSpace(row["VaccinationDateTime"].ToString()));

                if (isEmpty)
                {
                    row.Delete();
                    continue;
                }

                if (row["UserID"] == DBNull.Value) row["UserID"] = UtilitySystem.Sys_UserID;
                if (row["PatientID"] == DBNull.Value) row["PatientID"] = patientID;
                if (row["RegNo"] == DBNull.Value) row["RegNo"] = regNo;
                if (row["UCode"] == DBNull.Value) row["UCode"] = uCode;
                if (row["AdmissionID"] == DBNull.Value) row["AdmissionID"] = admissionID;
                if (row["VaccinationID"] == DBNull.Value) row["VaccinationID"] = 0;
                if (row["Deleted"] == DBNull.Value) row["Deleted"] = false;
            }

            UtilitySql.SaveData(
                    "SELECT * FROM Vaccination_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID +
                    " AND PatientID = " + patientID + " AND isnull(Deleted,0)=0",
                    dtVaccination);

            Load_Vaccination();
        }

        private void btnRemoveVaccin_Click(object sender, EventArgs e)
        {
            if (dtpVaccinationGrid != null) dtpVaccinationGrid.Visible = false;
            if (this.dgvVaccination.CurrentRow == null || this.dgvVaccination.CurrentRow.IsNewRow) return;

            if (MessageBox.Show("Are you sure to delete this vaccination?", UtilitySystem.Msg_Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            if (this.dgvVaccination.CurrentRow.DataBoundItem is DataRowView drv)
            {
                if (drv["AutoID"] != DBNull.Value && Convert.ToInt32(drv["AutoID"]) > 0)
                {
                    int autoID = Convert.ToInt32(drv["AutoID"]);
                    UtilitySql.ExecSql(
                            "Update Vaccination_Tmp Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + UtilitySystem.Sys_UserID +
                            " Where AutoID=" + autoID);

                    drv.Row.Delete();
                    drv.Row.AcceptChanges();
                }
                else
                {
                    bsVaccination.RemoveCurrent();
                }
            }
        }

        private void btnPrevHis_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_PatientID = string.IsNullOrEmpty(this.txtPatientID.Text)
                ? UtilitySystem.Sys_PatientID
                : Convert.ToInt32(this.txtPatientID.Text);

            if (int.TryParse(this.txtConsultID.Text, out int consultID) && consultID > 0)
            {
                UtilitySystem.Sys_ConsultID = consultID;
            }

            using (Risk_Factor_Disease frm = new Risk_Factor_Disease())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_Previous_History();
                }
            }
        }

        private string GetRowStr(DataRowView drv, string colName)
        {
            if (drv == null || !drv.Row.Table.Columns.Contains(colName)) return "";
            object val = drv[colName];
            return (val == null || val == DBNull.Value) ? "" : val.ToString();
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            try
            {
                string uPregNo = this.txtUPregNo.Text.Trim();
                if (string.IsNullOrEmpty(uPregNo))
                {
                    uPregNo = this.lblRegNo.Text.Trim();
                    this.txtUPregNo.Text = uPregNo;
                }

                if (string.IsNullOrEmpty(uPregNo))
                {
                    MessageBox.Show("Please enter U Preg No.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string safeUPregNo = uPregNo.Replace("'", "''");
                string sql =
                    "SELECT LAB_ID, LAB_VOU_NO, BATCH_ID, DOCTOR_ID, TECH_ID, LAB_DATE, LAB_TIME, U_PREG_NO, " +
                    "       LAB_VOU_NO || ' (' || TO_CHAR(LAB_DATE, 'dd/MM/yyyy') || ')' AS DISPLAY_NAME " +
                    "FROM ICARENEW.LAB_HIS " +
                    "WHERE U_PREG_NO = '" + safeUPregNo + "' " +
                    "  AND NVL(IS_DELETED, 0) = 0 " +
                    "ORDER BY LAB_DATE DESC, LAB_ID DESC";

                dtLabHis = UtilityOracle.GetDataTable(sql, fillOptions.normal);

                this.listBoxLabResult.SelectedIndexChanged -= listBoxLabResult_SelectedIndexChanged;
                this.listBoxLabResult.DataSource = null;

                if (dtLabHis == null || dtLabHis.Rows.Count == 0)
                {
                    Clear_Lab_Header();
                    Clear_Lab_Detail(true);
                    this.listBoxLabResult.SelectedIndexChanged += listBoxLabResult_SelectedIndexChanged;
                    MessageBox.Show("No lab records found for this U Preg No.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                this.listBoxLabResult.DataSource = dtLabHis;
                this.listBoxLabResult.DisplayMember = "DISPLAY_NAME";
                this.listBoxLabResult.ValueMember = "LAB_ID";
                this.listBoxLabResult.SelectedIndexChanged += listBoxLabResult_SelectedIndexChanged;

                Show_Selected_Lab_Header();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBoxLabResult_SelectedIndexChanged(object sender, EventArgs e)
        {
            Show_Selected_Lab_Header();
        }

        private void Show_Selected_Lab_Header()
        {
            if (!(this.listBoxLabResult.SelectedItem is DataRowView drv))
            {
                Clear_Lab_Header();
                Clear_Lab_Detail(true);
                return;
            }

            this.txtLabVouNo.Text = GetRowStr(drv, "LAB_VOU_NO");
            this.txtBatchID.Text = GetRowStr(drv, "BATCH_ID");

            if (int.TryParse(GetRowStr(drv, "DOCTOR_ID"), out int docID))
                this.cboLabDoctor.SelectedValue = docID;
            else
                this.cboLabDoctor.SelectedIndex = -1;

            if (int.TryParse(GetRowStr(drv, "TECH_ID"), out int techID))
                this.cboTechnician.SelectedValue = techID;
            else
                this.cboTechnician.SelectedIndex = -1;

            this.txtLabDate.Text = drv["LAB_DATE"] != DBNull.Value && DateTime.TryParse(drv["LAB_DATE"].ToString(), out DateTime labDt)
                ? labDt.ToString("dd/MM/yyyy")
                : "";

            this.txtLabTime.Text = drv["LAB_TIME"] != DBNull.Value && DateTime.TryParse(drv["LAB_TIME"].ToString(), out DateTime labTm)
                ? labTm.ToString("hh:mm tt")
                : "";

            if (long.TryParse(GetRowStr(drv, "LAB_ID"), out long labID))
            {
                Load_Lab_Test_Detail(labID);
            }
            else
            {
                Clear_Lab_Detail(true);
            }
        }

        private void Load_Lab_Test_Detail(long labID)
        {
            string sql =
                "SELECT r.TRAN_ID, r.LAB_ID, r.LAB_TEST_CODE, " +
                "       NVL(t.LAB_TEST_DESP, TO_CHAR(r.LAB_TEST_CODE)) AS LAB_TEST_DESP, " +
                "       r.RESULT_CODE, " +
                "       NVL(c.PRINTED_TEXT, TO_CHAR(r.RESULT_CODE)) AS PRINTED_TEXT, " +
                "       c.UNIT, c.NORMAL, c.HEADING, c.SR, " +
                "       r.RESULT, r.REF_RANGE, r.RUNIT, r.REMARK, r.METHOD " +
                "FROM ICARENEW.LAB_TEST_RESULT_HIS r " +
                "LEFT JOIN ICARENEW.LAB_TEST_CODE t " +
                "       ON r.LAB_TEST_CODE = t.LAB_TEST_CODE " +
                "LEFT JOIN ICARENEW.LAB_TEST_RESULT_CODE c " +
                "       ON r.LAB_TEST_CODE = c.LAB_TEST_CODE " +
                "      AND r.RESULT_CODE = c.RESULT_CODE " +
                "WHERE r.LAB_ID = " + labID + " " +
                "ORDER BY r.LAB_TEST_CODE, c.SR, r.TRAN_ID";

            dtLabTestHis = UtilityOracle.GetDataTable(sql, fillOptions.normal);

            if (dtLabTestHis == null || dtLabTestHis.Rows.Count == 0)
            {
                Clear_Lab_Detail(true);
                return;
            }


            DataTable dtTests = dtLabTestHis.DefaultView.ToTable(true, "LAB_TEST_CODE", "LAB_TEST_DESP");

            this.cboLabTestCode.SelectedIndexChanged -= cboLabTestCode_SelectedIndexChanged;
            this.cboLabTestCode.DataSource = null;
            this.cboLabTestCode.DisplayMember = "LAB_TEST_DESP";
            this.cboLabTestCode.ValueMember = "LAB_TEST_CODE";
            this.cboLabTestCode.DataSource = dtTests;
            this.cboLabTestCode.SelectedIndexChanged += cboLabTestCode_SelectedIndexChanged;

            Bind_Lab_Result_Codes();
        }

        private void Clear_Lab_Header()
        {
            this.txtLabVouNo.Text = "";
            this.txtBatchID.Text = "";
            this.cboLabDoctor.SelectedIndex = -1;
            this.cboTechnician.SelectedIndex = -1;
            this.txtLabDate.Text = "";
            this.txtLabTime.Text = "";
        }



        private void cboLabTestCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            Bind_Lab_Result_Codes();
        }

        private void Bind_Lab_Result_Codes()
        {
            if (dtLabTestHis == null || !(this.cboLabTestCode.SelectedItem is DataRowView selectedTest))
            {
                Clear_Lab_Detail(false);
                return;
            }

            string testCode = GetRowStr(selectedTest, "LAB_TEST_CODE");

            DataTable dtResults = dtLabTestHis.Clone();
            foreach (DataRow row in dtLabTestHis.Rows)
            {
                if ((row["LAB_TEST_CODE"]?.ToString() ?? "") == testCode)
                {
                    dtResults.ImportRow(row);
                }
            }

            this.cboResultCode.SelectedIndexChanged -= cboResultCode_SelectedIndexChanged;
            this.cboResultCode.DataSource = null;
            this.cboResultCode.DisplayMember = "PRINTED_TEXT";
            this.cboResultCode.ValueMember = "RESULT_CODE";
            this.cboResultCode.DataSource = dtResults;
            this.cboResultCode.SelectedIndexChanged += cboResultCode_SelectedIndexChanged;

            Show_Selected_Lab_Detail();
        }

        private void cboResultCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            Show_Selected_Lab_Detail();
        }

        private void Show_Selected_Lab_Detail()
        {
            if (!(this.cboResultCode.SelectedItem is DataRowView drv))
            {
                Clear_Lab_Detail(false);
                return;
            }

            this.txtUnit.Text = GetRowStr(drv, "UNIT");
            this.txtLabNormal.Text = GetRowStr(drv, "NORMAL");
            this.txtHeading.Text = GetRowStr(drv, "HEADING");
            this.txtResult.Text = GetRowStr(drv, "RESULT");
            this.txtRUnit.Text = GetRowStr(drv, "RUNIT");
            this.txtLabRefRange.Text = GetRowStr(drv, "REF_RANGE");
            this.txtRemark.Text = GetRowStr(drv, "REMARK");
            this.txtMethod.Text = GetRowStr(drv, "METHOD");
        }



        private void Clear_Lab_Detail(bool clearTestCombo)
        {
            if (clearTestCombo)
            {
                this.cboLabTestCode.SelectedIndexChanged -= cboLabTestCode_SelectedIndexChanged;
                this.cboLabTestCode.DataSource = null;
                this.cboLabTestCode.Items.Clear();
                this.cboLabTestCode.SelectedIndexChanged += cboLabTestCode_SelectedIndexChanged;
            }

            this.cboResultCode.SelectedIndexChanged -= cboResultCode_SelectedIndexChanged;
            this.cboResultCode.DataSource = null;
            this.cboResultCode.Items.Clear();
            this.cboResultCode.SelectedIndexChanged += cboResultCode_SelectedIndexChanged;

            this.txtUnit.Text = "";
            this.txtLabNormal.Text = "";
            this.txtHeading.Text = "";
            this.txtResult.Text = "";
            this.txtRUnit.Text = "";
            this.txtLabRefRange.Text = "";
            this.txtRemark.Text = "";
            this.txtMethod.Text = "";
        }

        private void Init_Lab_Controls()
        {


            this.cboLabTestCode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboResultCode.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void Load_Medication()
        {
            int consultID = int.TryParse(this.txtConsultID.Text, out int cId) && cId > 0
                ? cId
                : UtilitySystem.Sys_ConsultID;

            string sql =
                "Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(ConsultID, 0) = " + consultID + " And ISNULL(Deleted, 0)=0 " +
                "Order By AutoID";

            dtMedicationTmp = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsMedicationTmp.DataSource = dtMedicationTmp;
            this.dgvMedication.DataSource = bsMedicationTmp;
        }

        private void Load_CurMedication()
        {
            int patientID = UtilitySystem.Sys_PatientID;
            int userID = UtilitySystem.Sys_UserID;
            int consultID = int.TryParse(this.txtConsultID.Text, out int cId) && cId > 0
                ? cId
                : UtilitySystem.Sys_ConsultID;


            string excludeCurrentConsult = consultID > 0
                ? " And ISNULL(ConsultID, 0) <> " + consultID
                : "";

            string sql = "Select * From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(ConsultID, 0) <> " + consultID + " And ISNULL(Deleted, 0)=0 " +
                "Order By AutoID";

            dtCurMedication = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsCurMedication.DataSource = dtCurMedication;
            this.dgvCurMedication.DataSource = bsCurMedication;
        }

        private void Save_CurMedication()
        {
            int patientID = UtilitySystem.Sys_PatientID;
            int userID = UtilitySystem.Sys_UserID;

            // dbo.Medication ထဲက ဒီ Patient ရဲ့ Current Medication အဟောင်းကို ဖျက်
            UtilitySql.ExecSql(
                "Delete From Medication Where PatientID=" + patientID + " And ISNULL(ConsultID, 0)=0");

            // Medication_Tmp ထဲက Current Medication (ConsultID = 0) တွေကို dbo.Medication ထဲ သိမ်း
            string sqlSave =
                "Insert Into Medication " +
                "(AdmissionID, Code, ConsultID, Desp, Dose, Frequency, Frequency_Unit, MedicationID, MedicineID, NumOfDay, PatientID, RegNo, Specification, Medicine_Type_ID, Deleted) " +
                "Select AdmissionID, Code, 0, Desp, Dose, Frequency, Frequency_Unit, MedicationID, MedicineID, NumOfDay, PatientID, RegNo, Specification, Medicine_Type_ID, ISNULL(Deleted, 0) " +
                "From Medication_Tmp " +
                "Where UserID=" + userID + " And PatientID=" + patientID + " And ISNULL(ConsultID, 0)=0 And ISNULL(Deleted, 0)=0";

            UtilitySql.ExecSql(sqlSave);
        }



        private void btnRemoveCurMed_Click(object sender, EventArgs e)
        {
            if (this.dgvCurMedication.CurrentRow == null || this.dgvCurMedication.CurrentRow.IsNewRow) return;

            string strMedID = this.dgvCurMedication.CurrentRow.Cells["dgvMedHisTxtMedicationID"].Value?.ToString() ?? "";
            if (!int.TryParse(strMedID, out int medicationID) || medicationID <= 0) return;

            if (MessageBox.Show("Are you sure to remove this current medication?", UtilitySystem.Msg_Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql(
                    "Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(ConsultID, 0)=0 And MedicationID=" + medicationID);
                Load_CurMedication();
            }
        }

        private void btnRemoveMedication_Click(object sender, EventArgs e)
        {
            if (this.dgvMedication.CurrentRow == null || this.dgvMedication.CurrentRow.IsNewRow) return;

            string strMedID = this.dgvMedication.CurrentRow.Cells["dgvMedTxtMedicationID"].Value?.ToString() ?? "";
            if (!int.TryParse(strMedID, out int medicationID) || medicationID <= 0) return;

            if (MessageBox.Show("Are you sure to remove this medication?", UtilitySystem.Msg_Title,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql(
                    "Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And MedicationID=" + medicationID);
                Load_Medication();
            }
        }

        private void Init_Medication_Grids()
        {
            this.dgvMedHisCboMedicine.DataSource = UtilitySql.GetDataTable("Select 0 As Medicine_ID, '' As Medicine_Name Union Select Medicine_ID, Medicine_Name From Medicine Order By Medicine_Name", 0);
            this.dgvMedHisCboMedicine.ValueMember = "Medicine_ID";
            this.dgvMedHisCboMedicine.DisplayMember = "Medicine_Name";

            this.dgvMedHisCboFrequencyUnit.DataSource = UtilitySql.GetDataTable(
                                        "Select FUnit_ID, ISNULL(FUnit_Name, '') As FUnit_Name From Frequency_Unit Where ISNULL(Active, 1) <> 0 Order By FUnit_ID",
                                        fillOptions.normal);
            this.dgvMedHisCboFrequencyUnit.ValueMember = "FUnit_ID";
            this.dgvMedHisCboFrequencyUnit.DisplayMember = "FUnit_Name";

            this.dgvMedHisCboType.DataSource = UtilitySql.GetDataTable("Select 0 As Type_ID, '' As Type_Name Union Select Type_ID, Type_Name From Medicine_Type Order By Type_Name", 0);
            this.dgvMedHisCboType.ValueMember = "Type_ID";
            this.dgvMedHisCboType.DisplayMember = "Type_Name";

            this.dgvMedCboMedicine.DataSource = UtilitySql.GetDataTable("Select 0 As Medicine_ID, '' As Medicine_Name Union Select Medicine_ID, Medicine_Name From Medicine Order By Medicine_Name", 0);
            this.dgvMedCboMedicine.ValueMember = "Medicine_ID";
            this.dgvMedCboMedicine.DisplayMember = "Medicine_Name";

            this.dgvMedCboFrequencyUnit.DataSource = UtilitySql.GetDataTable(
                                        "Select FUnit_ID, ISNULL(FUnit_Name, '') As FUnit_Name From Frequency_Unit Where ISNULL(Active, 1) <> 0 Order By FUnit_ID",
                                        fillOptions.normal);
            this.dgvMedCboFrequencyUnit.ValueMember = "FUnit_ID";
            this.dgvMedCboFrequencyUnit.DisplayMember = "FUnit_Name";

            this.dgvMedHisCboType.DataSource = UtilitySql.GetDataTable("Select 0 As Type_ID, '' As Type_Name Union Select Type_ID, Type_Name From Medicine_Type Order By Type_Name", 0);
            this.dgvMedHisCboType.ValueMember = "Type_ID";
            this.dgvMedHisCboType.DisplayMember = "Type_Name";

            // Consultation Medication Grid
            this.dgvMedication.AutoGenerateColumns = false;

            bsMedicationTmp = new BindingSource();
            Load_Medication();

            // Current Medication Grid (ConsultID = 0)
            this.dgvCurMedication.AutoGenerateColumns = false;

            bsCurMedication = new BindingSource();
            Load_CurMedication();
        }

        private void chkLstInfection_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index < 0 || e.Index >= this.chkLstInfection.Items.Count)
            {
                return;
            }

            if (this.chkLstInfection.Items[e.Index] is DataRowView rowView)
            {
                int infectionId = Convert.ToInt32(rowView["InfectionID"]);
                int isSelected = (e.NewValue == CheckState.Checked) ? 1 : 0;

                string sql = "Update Patient_Infection_Tmp Set Selected = " + isSelected +
                             " Where InfectionID = " + infectionId +
                             " And UserID = " + UtilitySystem.Sys_UserID;

                UtilitySql.ExecSql(sql);
            }
        }

        private void dgvCurMedication_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0" || this.txtConsultID.Text == "" || this.txtConsultID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;
            Default_CurMedication_Fill(vRowIndex);
        }

        private void Default_CurMedication_Fill(int vRowIndex)
        {
            //PatientID
            if (dgvCurMedication[1, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[1, vRowIndex].Value = Convert.ToInt32(txtPatientID.Text);

            //ConsultID
            if (dgvCurMedication[2, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[2, vRowIndex].Value = 0;

            //MedicationID
            if (dgvCurMedication[3, vRowIndex].Value == DBNull.Value)
            {
                //New MedicationID
                int vNewID = 0;
                Object[] param = { "MedicationID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());
                dgvCurMedication[3, vRowIndex].Value = vNewID;
            }

            //UserID
            if (dgvCurMedication[4, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[4, vRowIndex].Value = UtilitySystem.Sys_UserID;

            //Updated
            if (dgvCurMedication[5, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[5, vRowIndex].Value = 1;

            //RegDate
            if (dgvCurMedication[14, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[14, vRowIndex].Value = dtpConsultDate.Value.ToString("dd/MMM/yyyy");
        }

        private void Get_CurMedicine_Info(int vRowIndex, int vMedicineID)
        {
            string vCode = UtilitySql.fExecSql("Select Code From Medicine Where Medicine_ID=" + vMedicineID);
            string vDose = UtilitySql.fExecSql("Select Def_Dose From Medicine Where Medicine_ID=" + vMedicineID);
            string vFrequency = UtilitySql.fExecSql("Select Def_Frequency From Medicine Where Medicine_ID=" + vMedicineID);
            string vFUnit = UtilitySql.fExecSql("Select Def_Frequency_Unit From Medicine Where Medicine_ID=" + vMedicineID);
            string vDay = UtilitySql.fExecSql("Select Def_NumOfDay From Medicine Where Medicine_ID=" + vMedicineID);
            string vSpecification = UtilitySql.fExecSql("Select Def_Specification From Medicine Where Medicine_ID=" + vMedicineID);
            string vType = UtilitySql.fExecSql("Select Type_ID From Medicine Where Medicine_ID=" + vMedicineID);

            //Code
            if (dgvCurMedication[6, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[6, vRowIndex].Value = vCode;

            //Medicine
            if (dgvCurMedication[7, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[7, vRowIndex].Value = vMedicineID;

            //Dose
            if (dgvCurMedication[8, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[8, vRowIndex].Value = vDose;

            //Frequency
            if (dgvCurMedication[9, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[9, vRowIndex].Value = vFrequency;

            //Frequency Unit
            if (dgvCurMedication[10, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[10, vRowIndex].Value = vFUnit;

            //NumOfDay
            if (dgvCurMedication[11, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[11, vRowIndex].Value = vDay;

            //Specification
            if (dgvCurMedication[12, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[12, vRowIndex].Value = vSpecification;

            //Medicine_Type_ID
            if (dgvCurMedication[13, vRowIndex].Value == DBNull.Value)
                dgvCurMedication[13, vRowIndex].Value = vType;
        }

        private void dgvCurMedication_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;

            //Code
            if (e.ColumnIndex == 6)
            {
                if (dgvCurMedication[6, vRowIndex].Value != DBNull.Value)
                {
                    string vCode = dgvCurMedication[6, vRowIndex].Value.ToString();
                    int vMedicineID = Convert.ToInt32(UtilitySql.fExecSql("Select Medicine_ID From Medicine Where Code='" + vCode + "'"));
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }

            //MedicineID
            if (e.ColumnIndex == 7)
            {
                if (dgvCurMedication[7, vRowIndex].Value != DBNull.Value)
                {
                    int vMedicineID = Convert.ToInt32(dgvCurMedication[7, vRowIndex].Value.ToString());
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }
        }

        private void dgvCurMedication_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int patientID = int.TryParse(this.txtPatientID.Text, out int pId) && pId > 0 ? pId : UtilitySystem.Sys_PatientID;
            int consultID = int.TryParse(this.txtConsultID.Text, out int cId) && cId > 0 ? cId : UtilitySystem.Sys_ConsultID;

            if (consultID <= 0)
            {
                MessageBox.Show("Please create or select a consultation first.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Medication_Browser frm = new Medication_Browser(patientID, consultID, 0))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_CurMedication();
                }
            }
        }

        private void dgvCurMedication_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvMedication_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int patientID = int.TryParse(this.txtPatientID.Text, out int pId) && pId > 0 ? pId : UtilitySystem.Sys_PatientID;
            int consultID = int.TryParse(this.txtConsultID.Text, out int cId) && cId > 0 ? cId : UtilitySystem.Sys_ConsultID;

            if (consultID <= 0)
            {
                MessageBox.Show("Please create or select a consultation first.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Medication_Browser frm = new Medication_Browser(patientID, consultID, 0))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    Load_Medication();
                }
            }
        }

        private void dgvMedication_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0" || this.txtConsultID.Text == "" || this.txtConsultID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;
            Default_Medication_Fill(vRowIndex);
        }

        private void Default_Medication_Fill(int vRowIndex)
        {
            //PatientID
            if (dgvMedication[1, vRowIndex].Value == DBNull.Value)
                dgvMedication[1, vRowIndex].Value = Convert.ToInt32(txtPatientID.Text);

            //ConsultID
            if (dgvMedication[2, vRowIndex].Value == DBNull.Value)
                dgvMedication[2, vRowIndex].Value = Convert.ToInt32(txtConsultID.Text);

            //MedicationID
            if (dgvMedication[3, vRowIndex].Value == DBNull.Value)
            {
                //New MedicationID
                int vNewID = 0;
                Object[] param = { "MedicationID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                vNewID = Convert.ToInt32(param[1].ToString());
                dgvMedication[3, vRowIndex].Value = vNewID;
            }

            //UserID
            if (dgvMedication[4, vRowIndex].Value == DBNull.Value)
                dgvMedication[4, vRowIndex].Value = UtilitySystem.Sys_UserID;

            //Updated
            if (dgvMedication[5, vRowIndex].Value == DBNull.Value)
                dgvMedication[5, vRowIndex].Value = 1;

            //RegDate
            if (dgvMedication[14, vRowIndex].Value == DBNull.Value)
                dgvMedication[14, vRowIndex].Value = dtpConsultDate.Value.ToString("dd/MMM/yyyy");
        }

        private void Get_Medicine_Info(int vRowIndex, int vMedicineID)
        {
            string vCode = UtilitySql.fExecSql("Select Code From Medicine Where Medicine_ID=" + vMedicineID);
            string vDose = UtilitySql.fExecSql("Select Def_Dose From Medicine Where Medicine_ID=" + vMedicineID);
            string vFrequency = UtilitySql.fExecSql("Select Def_Frequency From Medicine Where Medicine_ID=" + vMedicineID);
            string vFUnit = UtilitySql.fExecSql("Select Def_Frequency_Unit From Medicine Where Medicine_ID=" + vMedicineID);
            string vDay = UtilitySql.fExecSql("Select Def_NumOfDay From Medicine Where Medicine_ID=" + vMedicineID);
            string vSpecification = UtilitySql.fExecSql("Select Def_Specification From Medicine Where Medicine_ID=" + vMedicineID);
            string vType = UtilitySql.fExecSql("Select Type_ID From Medicine Where Medicine_ID=" + vMedicineID);

            //Code
            if (dgvMedication[6, vRowIndex].Value == DBNull.Value)
                dgvMedication[6, vRowIndex].Value = vCode;

            //Medicine
            if (dgvMedication[7, vRowIndex].Value == DBNull.Value)
                dgvMedication[7, vRowIndex].Value = vMedicineID;

            //Dose
            if (dgvMedication[8, vRowIndex].Value == DBNull.Value)
                dgvMedication[8, vRowIndex].Value = vDose;

            //Frequency
            if (dgvMedication[9, vRowIndex].Value == DBNull.Value)
                dgvMedication[9, vRowIndex].Value = vFrequency;

            //Frequency Unit
            if (dgvMedication[10, vRowIndex].Value == DBNull.Value)
                dgvMedication[10, vRowIndex].Value = vFUnit;

            //NumOfDay
            if (dgvMedication[11, vRowIndex].Value == DBNull.Value)
                dgvMedication[11, vRowIndex].Value = vDay;

            //Specification
            if (dgvMedication[12, vRowIndex].Value == DBNull.Value)
                dgvMedication[12, vRowIndex].Value = vSpecification;

            //Medicine_Type_ID
            if (dgvMedication[13, vRowIndex].Value == DBNull.Value)
                dgvMedication[13, vRowIndex].Value = vType;
        }

        private void dgvMedication_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (this.txtPatientID.Text == "" || this.txtPatientID.Text == "0") { return; }
            int vRowIndex = e.RowIndex;

            //Code
            if (e.ColumnIndex == 6)
            {
                if (dgvMedication[6, vRowIndex].Value != DBNull.Value)
                {
                    string vCode = dgvMedication[6, vRowIndex].Value.ToString();
                    int vMedicineID = Convert.ToInt32(UtilitySql.fExecSql("Select Medicine_ID From Medicine Where Code='" + vCode + "'"));
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }

            //MedicineID
            if (e.ColumnIndex == 7)
            {
                if (dgvMedication[7, vRowIndex].Value != DBNull.Value)
                {
                    int vMedicineID = Convert.ToInt32(dgvMedication[7, vRowIndex].Value.ToString());
                    Get_Medicine_Info(vRowIndex, vMedicineID);
                }
            }
        }

        private void dgvMedication_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            try
            {
                btnRecord.Enabled = false;
                btnRecordStop.Visible = true;
                btnRecordStop.Enabled = true;

                waveSource = new WaveIn();
                waveSource.WaveFormat = new WaveFormat(44100, 1);

                waveSource.DataAvailable += new EventHandler<WaveInEventArgs>(waveSource_DataAvailable);
                waveSource.RecordingStopped += new EventHandler<StoppedEventArgs>(waveSource_RecordingStopped);

                waveFile = new WaveFileWriter(srcFilePath, waveSource.WaveFormat);

                srcFolderPath = Environment.CurrentDirectory + "\\Recordings\\Temp\\";

                if (!Directory.Exists(@srcFolderPath))
                {
                    Directory.CreateDirectory(@srcFolderPath);
                }

                waveSource.StartRecording();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Media Device Missing!", UtilitySystem.Msg_Title);
                return;
            }
        }

        private void btnRecordStop_Click(object sender, EventArgs e)
        {
            try
            {
                btnRecordStop.Enabled = false;

                waveSource.StopRecording();

                DestFolderPath = UtilitySystem.Sys_RecordingFolderPath + txtRegNo.Text + "\\" + txtConsultNo.Text + "\\";

                if (!Directory.Exists(@DestFolderPath))
                {
                    Directory.CreateDirectory(@DestFolderPath);
                }

                string sName = DateTime.Now.ToString("yyyyMMddhhmmss") + ".wav";

                DestFilePath = DestFolderPath + sName;

                System.IO.File.Copy(srcFilePath, DestFilePath, true);

                //Save Recording Logically
                //txtCreateUser.Text = string.IsNullOrEmpty(txtCreateUser.Text) ? UtilitySystem.Sys_UserID.ToString() : txtCreateUser.Text;
                //txtCreateDT.Text = string.IsNullOrEmpty(txtCreateDT.Text) ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") : txtCreateDT.Text;

                UtilitySql.ExecSql("Insert Into Recording (PatientID, RegNo, AdmissionID, ConsultID, ConsultNo, " +
                    " FileName, FilePath, CreateUser, CreateDT, EditUser, EditDT) " +
                    " Values (" + txtPatientID.Text + ", '" + txtRegNo.Text + "', " + txtAdmissionID.Text + ", " + txtConsultID.Text + ", '" + txtConsultNo.Text + "', " +
                    " '" + sName + "', '" + DestFolderPath + "', " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_UserID + ", getdate())");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Media Device Missing!", UtilitySystem.Msg_Title);
                return;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            DataTable dtRecording = UtilitySql.GetDataTable("Select * From Recording Where PatientID=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text, fillOptions.normal);

            txtCurFile.Text = txtCurFile.Text != "" ? txtCurFile.Text : "1";

            int i = 1;
            foreach (DataRow vRecord in dtRecording.Rows)
            {
                if (i == Convert.ToInt32(txtCurFile.Text))
                {
                    txtCurFileName.Text = vRecord["FileName"].ToString();
                    txtCurFilePath.Text = vRecord["FilePath"].ToString();
                    break;
                }
            }

            try
            {
                btnStopPlay.Visible = true;
                //imgPlay.ImageSource = new BitmapImage(new Uri("/EMR;component/Images/Button/PauseRoundBlue_MR.png", UriKind.Relative));
                if (chkPause == false)
                {
                    //imgPlay.ImageSource = new BitmapImage(new Uri("/EMR;component/Images/Button/PauseRoundBlue_MR.png", UriKind.Relative));
                    btnPlay.Tag = " ";
                    playSound(0);
                    btnStopPlay.Visible = false;
                }
                else
                {
                    chkPause = false;
                    //imgPlay.ImageSource = new BitmapImage(new Uri("/EMR;component/Images/Button/PlayRoundBlue_MR.png", UriKind.Relative));
                    btnPlay.Tag = " ";
                    if (player != null)
                    {
                        if (btnPlay.Tag == "  ")
                        {
                            player.Pause();
                        }
                        else
                        {
                            player.Resume();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                chkPause = false;
                btnStopPlay.Visible = false;
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnStopPlay_Click(object sender, EventArgs e)
        {
            try
            {
                if (player != null)
                {
                    chkPause = false;
                    //imgPlay.ImageSource = new BitmapImage(new Uri("/EMR;component/Images/Button/PlayRoundBlue_MR.png", UriKind.Relative));
                    btnPlay.Tag = " ";
                    // begin playback & record
                    player.Stop();
                    disposeWave();
                    btnPlay.Focus();
                    btnStopPlay.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            DataTable dtRecording = UtilitySql.GetDataTable("Select * From Recording Where PatientID=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text, fillOptions.normal);

            txtCurFile.Text = txtCurFile.Text != "" ? txtCurFile.Text : "1";
            txtFileCount.Text = dtRecording.Rows.Count.ToString();

            int i = 1;
            foreach (DataRow vRecord in dtRecording.Rows)
            {
                if (i > Convert.ToInt32(txtCurFile.Text))
                {
                    if (txtCurFileName.Text != vRecord["FileName"].ToString())
                    {
                        txtCurFileName.Text = vRecord["FileName"].ToString();
                        txtCurFilePath.Text = vRecord["FilePath"].ToString();
                        txtCurFile.Text = i.ToString();
                        break;
                    }
                }
                if (i == Convert.ToInt32(txtFileCount.Text))
                {
                    btnNext.Visible = false;
                }
                i++;
            }
            btnPrevious.Visible = true;

            btnStopPlay.Visible = true;

            try
            {
                //imgPlay.ImageSource = new BitmapImage(new Uri("/EMR;component/Images/Button/PauseRoundBlue_MR.png", UriKind.Relative));
                btnPlay.Tag = "  ";
                chkPause = false;

                playSound(0);
                btnStopPlay.Visible = false;
            }
            catch (Exception ex)
            {
                Load_Recording();
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            DataTable dtRecording = UtilitySql.GetDataTable("Select * From Recording Where PatientID=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text, fillOptions.normal);

            txtCurFile.Text = txtCurFile.Text != "" ? txtCurFile.Text : "1";
            txtFileCount.Text = dtRecording.Rows.Count.ToString();

            int i = 1;
            foreach (DataRow vRecord in dtRecording.Rows)
            {
                if (i == Convert.ToInt32(txtCurFile.Text) - 1)
                {
                    if (txtCurFileName.Text != vRecord["FileName"].ToString())
                    {
                        txtCurFileName.Text = vRecord["FileName"].ToString();
                        txtCurFilePath.Text = vRecord["FilePath"].ToString();
                        txtCurFile.Text = i.ToString();
                        break;
                    }
                }
                if (i == 1)
                {
                    btnPrevious.Visible = false;
                }
                i++;
            }
            btnNext.Visible = true;
            btnStopPlay.Visible = true;
            try
            {
                //imgPlay.ImageSource = new BitmapImage(new Uri("/EMR;component/Images/Button/PauseRoundBlue_MR.png", UriKind.Relative));
                btnPlay.Tag = "  ";
                chkPause = false;
                playSound(0);
                btnStopPlay.Visible = false;
            }
            catch (Exception ex)
            {
                Load_Recording();
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnMoreRecord_Click(object sender, EventArgs e)
        {
            txtPatientID.Text = txtPatientID.Text != "" ? txtPatientID.Text : "0";
            txtRegNo.Text = txtRegNo.Text != "" ? txtRegNo.Text : "0";
            txtConsultID.Text = txtConsultID.Text != "" ? txtConsultID.Text : "0";
            txtConsultNo.Text = txtConsultNo.Text != "" ? txtConsultNo.Text : "0";
            UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);
            UtilitySystem.Sys_SelectedRegNo = txtRegNo.Text;
            UtilitySystem.Sys_SelectedConsultID = Convert.ToInt32(txtConsultID.Text);
            UtilitySystem.Sys_SelectedConsultNo = txtConsultNo.Text;

            WinRecorder popup = new WinRecorder();
            popup.ShowDialog();

            Load_Recording();
        }

        private void lblChiefComplaint_MouseHover(object sender, EventArgs e)
        {
            lblChiefComplaint.Font = new Font(lblChiefComplaint.Font, FontStyle.Underline);
        }

        private void lblHOPI_MouseHover(object sender, EventArgs e)
        {
            lblHOPI.Font = new Font(lblHOPI.Font, FontStyle.Underline);
        }

        private void lblPhysicalExam_MouseHover(object sender, EventArgs e)
        {
            lblPhysicalExam.Font = new Font(lblPhysicalExam.Font, FontStyle.Underline);
        }

        private void lblDiagnosis_MouseHover(object sender, EventArgs e)
        {
            lblDiagnosis.Font = new Font(lblDiagnosis.Font, FontStyle.Underline);
        }

        private void lblNoteTCAFollow_MouseHover(object sender, EventArgs e)
        {
            lblNoteTCAFollow.Font = new Font(lblNoteTCAFollow.Font, FontStyle.Underline);
        }

        private void lblInvestigation_MouseHover(object sender, EventArgs e)
        {
            lblInvestigation.Font = new Font(lblInvestigation.Font, FontStyle.Underline);
        }

        private void lblTreatment_MouseHover(object sender, EventArgs e)
        {
            lblTreatment.Font = new Font(lblTreatment.Font, FontStyle.Underline);
        }

        private void lblSpecial_MouseHover(object sender, EventArgs e)
        {
            lblSpecial.Font = new Font(lblSpecial.Font, FontStyle.Underline);
        }

        private void lblChiefComplaint_MouseLeave(object sender, EventArgs e)
        {
            lblChiefComplaint.Font = new Font(lblChiefComplaint.Font, FontStyle.Bold);
        }

        private void lblHOPI_MouseLeave(object sender, EventArgs e)
        {
            lblHOPI.Font = new Font(lblHOPI.Font, FontStyle.Bold);
        }

        private void lblPhysicalExam_MouseLeave(object sender, EventArgs e)
        {
            lblPhysicalExam.Font = new Font(lblPhysicalExam.Font, FontStyle.Bold);
        }

        private void lblDiagnosis_MouseLeave(object sender, EventArgs e)
        {
            lblDiagnosis.Font = new Font(lblDiagnosis.Font, FontStyle.Bold);
        }

        private void lblNoteTCAFollow_MouseLeave(object sender, EventArgs e)
        {
            lblNoteTCAFollow.Font = new Font(lblNoteTCAFollow.Font, FontStyle.Bold);
        }

        private void lblInvestigation_MouseLeave(object sender, EventArgs e)
        {
            lblInvestigation.Font = new Font(lblInvestigation.Font, FontStyle.Bold);
        }

        private void lblTreatment_MouseLeave(object sender, EventArgs e)
        {
            lblTreatment.Font = new Font(lblTreatment.Font, FontStyle.Bold);
        }

        private void lblSpecial_MouseLeave(object sender, EventArgs e)
        {
            lblSpecial.Font = new Font(lblSpecial.Font, FontStyle.Bold);
        }

        private void lblChiefComplaint_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxComplaint.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(1);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxComplaint.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxComplaint.Text = selectedText;
                richTextBoxComplaint.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblHOPI_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxHOPI.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(2);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxHOPI.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxHOPI.Text = selectedText;
                richTextBoxHOPI.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblPhysicalExam_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxPhyExam.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(3);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxPhyExam.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxPhyExam.Text = selectedText;
                richTextBoxPhyExam.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblDiagnosis_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxDiagnosis.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(4);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxDiagnosis.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxDiagnosis.Text = selectedText;
                richTextBoxDiagnosis.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblNoteTCAFollow_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxFollowUp.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(5);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxFollowUp.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxFollowUp.Text = selectedText;
                richTextBoxFollowUp.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblInvestigation_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxInvestigation.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(6);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxInvestigation.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxInvestigation.Text = selectedText;
                richTextBoxInvestigation.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblTreatment_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxTreatment.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(7);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxTreatment.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxTreatment.Text = selectedText;
                richTextBoxTreatment.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblSpecial_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = richTextBoxSpecial.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(7);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = richTextBoxSpecial.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                richTextBoxSpecial.Text = selectedText;
                richTextBoxSpecial.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void richTextBoxComplaint_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxComplaint.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Chief Complaint :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=1 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',1)");
                    }
                }
            }
        }

        private void richTextBoxHOPI_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxHOPI.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "History of Present Illness :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=2 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',2)");
                    }
                }
            }
        }

        private void richTextBoxPhyExam_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxPhyExam.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Physical Exam :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=3 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',3)");
                    }
                }
            }
        }

        private void richTextBoxDiagnosis_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxDiagnosis.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Diagnosis :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=4 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',4)");
                    }
                }
            }
        }

        private void richTextBoxFollowUp_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxFollowUp.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Note / TCA / Follow Up :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=5 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',5)");
                    }
                }
            }
        }

        private void richTextBoxInvestigation_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxInvestigation.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Investigation :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=6 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',6)");
                    }
                }
            }
        }

        private void richTextBoxTreatment_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxTreatment.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Treatment :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=7 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',7)");
                    }
                }
            }
        }

        private void richTextBoxSpecial_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = richTextBoxSpecial.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Special :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=8 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',8)");
                    }
                }
            }
        }

        private void tabConsultation_DrawItem(object sender, DrawItemEventArgs e)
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

        private void tabRegistrationHis_DrawItem(object sender, DrawItemEventArgs e)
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

        private void chkAllDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllDoctor.Checked)
            {
                UtilitySql.FillCombo(this.cmbDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            }
            else
            {
                UtilitySql.FillCombo(this.cmbDoctor, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 And Dept_ID=" + UtilitySystem.Sys_DeptID + " Order By Person_Name");
            }
        }
    }
}