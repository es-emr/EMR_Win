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
    public partial class Setting_City : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;
        public Setting_City()
        {
            InitializeComponent();
        }
        public void Customize_Theme()
        {
            try
            {
                // panelTop

                gPannelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPannelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPannelTop.Angle = 90f;

                // panelFill
                gPannelFill.Color1 = Color.Azure;
                gPannelFill.Color2 = Color.CadetBlue;
                gPannelFill.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * from City_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();
            UtilitySql.ExecSql("Delete City From City br Join City_Tmp brt ON br.CityId=brt.CityId Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into City (CityId,CityName)" + "Select CityId,CityName From City_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete");

        }


    

    private void btnDelete_Click(object sender, EventArgs e)
        {
        Delete_Action();

        }

        private void setting_City_Load(object sender, EventArgs e)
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

            UtilitySql.ExecSql("Delete From City_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into City_Tmp(CityId,CityName,UserID)" + "Select CityId,CityName," + UtilitySystem.Sys_UserID + "From City");

            dtSetup = UtilitySql.GetDataTable("Select * From City_Tmp Where CityId>0 And UserID=" + UtilitySystem.Sys_UserID + "Order By CityName", fillOptions.normal);

            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetUp.DataSource = bsSetup;
        }
        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * from City_Tmp Where CityId>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By CityName", fillOptions.normal);
            dgvSetUp.DataSource = dtSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
        }
        private bool Delete_Action()
        {
            int rIndex = dgvSetUp.CurrentRow.Index;
            int vID = dgvSetUp[0, rIndex].Value.ToString() != "" ? Convert.ToInt32(dgvSetUp[0, rIndex].Value) : 0;

            if (vID == 0)
            {
                MessageBox.Show("Pls Select City First!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you Sure to delete this City?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From City Where CityId=" + vID);

                    bsSetup.RemoveCurrent();
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private void setting_City_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From City_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From City_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetUp_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetUp[0, e.RowIndex].Value.ToString() == "")
            {
                int newID = 0;
                Object[] param = { "CityId", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());
                dgvSetUp[0, e.RowIndex].Value = newID;
               
                dgvSetUp[2, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetUp[3, e.RowIndex].Value = 1;

            }
        }

        private void dgvSetUp_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetUp[3, e.RowIndex].Value = 1;

        }

        private void gPannelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
