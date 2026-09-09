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
    public partial class frmICDCodeFilter : Form
    {
        DataTable dtEntry;
        BindingSource bsEntry;

        public frmICDCodeFilter()
        {
            InitializeComponent();
        }

        private void frmICDCodeFilter_Load(object sender, EventArgs e)
        {
            this.dgvCode.AutoGenerateColumns = false;
            dtEntry = UtilitySql.GetDataTable("Select * From ICD_Code Order By CodeNo", fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;
            dgvCode.DataSource = bsEntry;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string vFilter = "";
            if (this.rdoCode.Checked)
            {
                vFilter = " Where CodeNo Like '%" + this.txtFilter.Text + "%'";
            }
            else
            {
                vFilter = " Where Description Like '%" + this.txtFilter.Text + "%'";
            }
            dtEntry = UtilitySql.GetDataTable("Select * From ICD_Code " + vFilter + " Order By CodeNo", fillOptions.normal);
            bsEntry = new BindingSource();
            bsEntry.DataSource = dtEntry;
            dgvCode.DataSource = bsEntry;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            this.Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (this.txtCodeNo.Text == "")
            {
                MessageBox.Show("Pls, select availabe code no!", UtilitySystem.Msg_Title);
                return;
            }
            UtilitySystem.Sys_SelectedText = this.txtCodeNo.Text;
            this.Close();
        }

        private void dgvCode_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > 0)
            {
                this.txtCodeNo.Text = this.dgvCode[1, e.RowIndex].Value.ToString();
            }
        }

        private void dgvCode_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > 0)
            {
                btnSelect_Click(null, null);
            }
        }

        private void linkMore_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkMore.LinkVisited = true;

            // Open the browser
            var processInfo = new System.Diagnostics.ProcessStartInfo("https://www.icd10data.com/ICD10CM/Codes")
            {
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(processInfo);
        }
    }
}
