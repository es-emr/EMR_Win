using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class GCS_Form : Form
    {
        public int GcsScore { get; private set; } = 15;
        public string GcsDetail { get; private set; } = "15/15 (E4 V5 M6)";

        public GCS_Form()
        {
            InitializeComponent();
            Update_Score();
        }

        private void Score_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked) return;
            Update_Score();
        }

        private int GetSelectedScore(GroupBox group)
        {
            RadioButton selected = group.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
            return selected != null ? Convert.ToInt32(selected.Tag) : 0;
        }

        private void Update_Score()
        {
            int eye = GetSelectedScore(grpEye);
            int verbal = GetSelectedScore(grpVerbal);
            int motor = GetSelectedScore(grpMotor);

            GcsScore = eye + verbal + motor;
            GcsDetail = $"{GcsScore}/15 (E{eye} V{verbal} M{motor})";

            string status;
            if (GcsScore == 15)
            {
                status = "Normal";
                lblTotal.ForeColor = Color.DarkGreen;
            }
            else if (GcsScore >= 13)
            {
                status = "Mild";
                lblTotal.ForeColor = Color.DarkBlue;
            }
            else if (GcsScore >= 9)
            {
                status = "Moderate";
                lblTotal.ForeColor = Color.DarkOrange;
            }
            else
            {
                status = "Severe / Coma";
                lblTotal.ForeColor = Color.DarkRed;
            }

            lblTotal.Text = $"Total GCS : {GcsDetail} - {status}";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}