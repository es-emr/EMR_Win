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
    public partial class Setting_Township : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Township()
        {
            InitializeComponent();
        }
   
        private void Setting_Township_Load(object sender, EventArgs e)
        {
            Default_Load();
            Reload_Data();
        }



        private void Default_Load()
        {

            dgvSetup.AutoGenerateColumns = false;
            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            UtilitySql.FillDgvCombo(this.dgvCboDivision, "StateDivisionID", "Name", "Select StateDivisionID, Name From State_Division Order By Name");

            UtilitySql.ExecSql("Delete From Township_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Township_Tmp(TownshipID,Code,Name,StateDivisionID,UserID,Updated) " +
                            " Select TownshipID,Code,Name,StateDivisionID," + UtilitySystem.Sys_UserID + ",0 From Township");

            dtSetup = UtilitySql.GetDataTable("Select * From Township_Tmp Where TownshipID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Name", fillOptions.normal);
            bsSetup = new BindingSource();

            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Township_Tmp Where TownshipID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Name", fillOptions.normal);
            dgvSetup.DataSource = bsSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
        }

           


        private void dgvSetup_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!Delete_Action())
            {
                e.Cancel = true;
            }
        }

        private bool Delete_Action()
        {
            int rIndex = dgvSetup.CurrentRow.Index;
            int vID = dgvSetup[0, rIndex].Value.ToString() != "" ? Convert.ToInt32(dgvSetup[0, rIndex].Value) : 0;
            if (vID == 0)
            {
                MessageBox.Show("Pls, select Township first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Township?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Township Where TownshipID=" + vID);
                    bsSetup.RemoveCurrent();
                    //Reload_Data();
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private void Setting_Township_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Township_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Township_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() == "")
            {
                int newID = 0;
                Object[] param = { "TownshipID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                dgvSetup[0, e.RowIndex].Value = newID;
                    
                dgvSetup[4, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[5, e.RowIndex].Value = 1;
            }
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[5, e.RowIndex].Value = 1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete_Action();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Township_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Township From Township t Join Township_Tmp tt ON tt.TownshipID=tt.TownshipID Where tt.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Township(TownshipID,Code,Name,StateDivisionID) " +
                            " Select TownshipID,Code,Name,StateDivisionID From Township_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

