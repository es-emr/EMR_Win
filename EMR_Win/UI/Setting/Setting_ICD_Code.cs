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
    public partial class Setting_ICD_Code : Form
    {
        public Setting_ICD_Code()
        {
            InitializeComponent();
        }
    
   
            DataTable dtSetup;
            BindingSource bsSetup;

        private void Setting_ICD_Code_Load(object sender, EventArgs e)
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

            UtilitySql.ExecSql("Delete From ICD_Code_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
                UtilitySql.ExecSql("Insert Into ICD_Code_Tmp(CodeNo,Description,GroupCode,GroupDescription,UserID,Updated) " +
                                " Select CodeNo,Description,GroupCode,GroupDescription," + UtilitySystem.Sys_UserID + ",0 From ICD_Code");

                dtSetup = UtilitySql.GetDataTable("Select * From ICD_Code_Tmp Where CodeNo<>'' And UserID=" + UtilitySystem.Sys_UserID + " Order By CodeNo", fillOptions.normal);
                bsSetup = new BindingSource();

                bsSetup.DataSource = dtSetup;
                dgvSetup.DataSource = bsSetup;
            }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From ICD_Code_Tmp Where CodeNo<>'' And UserID=" + UtilitySystem.Sys_UserID + " Order By CodeNo", fillOptions.normal);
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
                    MessageBox.Show("Pls, select code first!", UtilitySystem.Msg_Title);
                    return false;
                }
                else
                {
                    string vCode = dgvSetup[1, rIndex].Value.ToString() != "" ? Convert.ToString(dgvSetup[1, rIndex].Value) : "0";
                    if (MessageBox.Show("Are you sure to delete this code?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        UtilitySql.ExecSql("Delete From ICD_Code Where CodeNo='" + vCode + "'");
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

            private void Setting_ICD_Code_FormClosing(object sender, FormClosingEventArgs e)
            {
                bsSetup.EndEdit();
                UtilitySql.SaveData("Select * From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

                if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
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
                    dgvSetup[5, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                    dgvSetup[6, e.RowIndex].Value = 1;
                }
            }

            private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
            {

            }

            private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
            {
                dgvSetup[6, e.RowIndex].Value = 1;
            }

          

           

        private void gPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From ICD_Code_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete ICD_Code From ICD_Code aa Join ICD_Code_Tmp aat ON aa.CodeNo=aat.CodeNo Where aat.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into ICD_Code(CodeNo,Description,GroupCode,GroupDescription) " +
                            " Select CodeNo,Description,GroupCode,GroupDescription From ICD_Code_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete_Action();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

