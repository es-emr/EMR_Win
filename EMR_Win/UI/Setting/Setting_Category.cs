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
    public partial class Setting_Category : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;
        public Setting_Category()
        {
            InitializeComponent();
        }
        public void Customize_Theme()
        {
            try
            {
                // panelTop

                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

                // panelFill
                gPanelFill.Color1 = Color.Azure;
                gPanelFill.Color2 = Color.CadetBlue;
                gPanelFill.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }
        private void Setting_Category_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            Reload_Data();
        }
        private void Default_Load()
        {
            
            dgvSetUp.AutoGenerateColumns = false;

            dgvSetUp.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetUp.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;

            dgvSetUp.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvSetUp.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            UtilitySql.ExecSql("Delete From Category_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Category_Tmp(Category_ID,CategoryDesp,ShortCode,UserDefine,Active,User_ID)" + "Select Category_ID,CategoryDesp,ShortCode,UserDefine,Active," + UtilitySystem.Sys_UserID + "From Category");

            dtSetup = UtilitySql.GetDataTable("Select * From Category_Tmp Where Category_ID>0 And User_ID=" + UtilitySystem.Sys_UserID + "Order By Category_ID", fillOptions.normal);

            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetUp.DataSource = bsSetup;

        }
        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * from Category_Tmp Where Category_ID>0 And User_ID=" + UtilitySystem.Sys_UserID + " Order By Category_ID", fillOptions.normal);
            dgvSetUp.DataSource = dtSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete_Action();
        }
        private void dgvSetUp_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!Delete_Action())
            {
                e.Cancel = true;
            }

        }
        private bool Delete_Action()
        {
            int rIndex = dgvSetUp.CurrentRow.Index;
            int vID = dgvSetUp[0, rIndex].Value.ToString() != "" ? Convert.ToInt32(dgvSetUp[0, rIndex].Value) : 0;

            if (vID == 0)
            {
                MessageBox.Show("Pls Select Category First!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you Sure to delete this Category?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Category Where Category_ID=" + vID);

                    bsSetup.RemoveCurrent();
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * from Category_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();
            UtilitySql.ExecSql("Delete Category From Category br Join Category_Tmp brt ON br.Category_Id=brt.Category_ID Where User_ID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Category (Category_ID,CategoryDesp,ShortCode,UserDefine,Active)" + "Select Category_ID,CategoryDesp,ShortCode,UserDefine,Active From Category_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete");

        }
        private void Setting_Category_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Category_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Category_Tmp Where User_ID=" + UtilitySystem.Sys_UserID /*+ "And isnull(Updated,0)<>0"*/)) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }


        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetUp[0, e.RowIndex].Value.ToString() == "")
            {
                int newID = 0;
                Object[] param = { "Category_ID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());
                dgvSetUp[0, e.RowIndex].Value = newID;
                dgvSetUp[3, e.RowIndex].Value = 1;
                dgvSetUp[4, e.RowIndex].Value = 1;
                dgvSetUp[5, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                //dgvSetUp[6, e.RowIndex].Value = 1;

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetUp_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
           // dgvSetUp[6, e.RowIndex].Value = 1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkAll.Checked)
            {
                UtilitySql.ExecSql("Update Category_Tmp Set Active=1 Where User_ID=" + UtilitySystem.Sys_UserID);
            }
            else
            {
                UtilitySql.ExecSql("Update Category_Tmp Set Active=0 Where User_ID=" + UtilitySystem.Sys_UserID);
            }
            Reload_Data();
        }
    }
}
    
