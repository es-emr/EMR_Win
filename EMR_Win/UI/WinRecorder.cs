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
    public partial class WinRecorder : Form
    {
        public WaveIn waveSource = null;
        public WaveFileWriter waveFile = null;

        private WaveOut player;

        string srcFolderPath;
        string srcFilePath;
        string DestFolderPath;
        string DestFilePath;

        bool chkPause;

        WaveFileReader waveReader;

        DataTable dtRecording;
        BindingSource bsRecording;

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
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

                // gPanelFill
                gPanelFill.Color1 = Color.Azure;
                gPanelFill.Color2 = Color.CadetBlue;
                gPanelFill.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public WinRecorder()
        {
            InitializeComponent();
            Customize_Theme();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void WinRecorder_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            chkPause = false;
            string strTmp = "";
            strTmp = UtilitySystem.Sys_PatientID.ToString();
            strTmp = strTmp == "" ? "0" : strTmp;
            txtPatientID.Text = strTmp;
            strTmp = UtilitySystem.Sys_SelectedRegNo;
            strTmp = strTmp == "" ? "0" : strTmp;
            txtRegNo.Text = strTmp;
            strTmp = UtilitySql.fExecSql("Select Admission_ID From Patient Where PatientID=" + txtPatientID.Text);
            strTmp = strTmp == "" ? "0" : strTmp;
            txtAdmissionID.Text = strTmp;
            strTmp = UtilitySystem.Sys_SelectedConsultID.ToString();
            strTmp = strTmp == "" ? "0" : strTmp;
            txtConsultID.Text = strTmp;
            strTmp = UtilitySystem.Sys_SelectedConsultNo;
            strTmp = strTmp == "" ? "0" : strTmp;
            txtConsultNo.Text = strTmp;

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

            dgvRecording.AutoGenerateColumns = false;

            dtRecording = UtilitySql.GetDataTable("Select * From Recording Where PatientID=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text, fillOptions.normal);
            bsRecording = new BindingSource();
            bsRecording.DataSource = dtRecording;
            dgvRecording.DataSource = bsRecording;
        }

        private void Reload_Data()
        {
            dtRecording = UtilitySql.GetDataTable("Select * From Recording Where PatientID=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text, fillOptions.normal);
            bsRecording.DataSource = dtRecording;
            dgvRecording.DataSource = bsRecording;
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            try
            {
                btnRecord.Enabled = false;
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
                UtilitySql.ExecSql("Insert Into Recording (PatientID, RegNo, AdmissionID, ConsultID, ConsultNo, " +
                    " FileName, FilePath, CreateUser, CreateDT, EditUser, EditDT) " +
                    " Values (" + txtPatientID.Text + ", '" + txtRegNo.Text + "', " + txtAdmissionID.Text + ", " + txtConsultID.Text + ", '" + txtConsultNo.Text + "', " +
                    " '" + sName + "', '" + DestFolderPath + "', " + UtilitySystem.Sys_UserID + ", getdate(), " + UtilitySystem.Sys_UserID + ", getdate())");

                Reload_Data();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Media Device Missing!", UtilitySystem.Msg_Title);
                return;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            try
            {
                playSound(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            try
            {
                if (player != null)
                {
                    chkPause = true;
                    // begin playback & record
                    player.Pause();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnStopPlay_Click(object sender, EventArgs e)
        {
            try
            {
                if (player != null)
                {
                    // begin playback & record
                    player.Stop();
                    disposeWave();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Media File Missing!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtCurFilePath.Text.ToString() == "")
                {
                    MessageBox.Show("You've to select the recording file!");
                    return;
                }
                else
                {
                    if (MessageBox.Show("Are you sure to delete this recording file?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    { return; }

                    UtilitySql.ExecSql("Delete From Recording Where PatientId=" + txtPatientID.Text + " And ConsultID=" + txtConsultID.Text + " And FileName='" + txtCurFileName.Text + "'");

                    Reload_Data();

                    System.IO.File.Delete(txtCurFilePath.Text);
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void dgvRecording_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCurFileName.Text = dgvRecording[2, e.RowIndex].Value.ToString();
            txtCurFilePath.Text = dgvRecording[3, e.RowIndex].Value.ToString();
        }
    }
}
