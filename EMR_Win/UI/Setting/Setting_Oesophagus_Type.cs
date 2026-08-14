using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace EMR_Win.UI.Setting
{
    public partial class Setting_Oesophagus_Type : Form
    {
        BindingSource bsSetup;
        DataTable dtSetup;

        BindingSource bsSetupDet;
        DataTable dtSetupDet;

        public Setting_Oesophagus_Type()
        {
            InitializeComponent();
        }

        private void Setting_Oesophagus_Type_Load(object sender, EventArgs e)
        {
            dgvDetail.AutoGenerateColumns = false;
            dgvDetail.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvDetail.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvDetail.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetail.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            //Btn_Reset(true, false, false);
            //Set_Enable(false);

            UtilitySql.ExecSql("Delete From Oesophagus_Type_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From Oesophagus_Type_Det_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            bsSetup = new BindingSource();
            bsSetupDet = new BindingSource();

            Bind_Data();
            Reload_Data();
            Btn_Reset(true, false);
            Set_Enable(true);
        }

        private void Bind_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Oesophagus_Type_Tmp Where OesophagusTypeID>0 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;

            this.txtID.DataBindings.Add("Text", bsSetup, "OesophagusTypeID", true);
            this.txtName.DataBindings.Add("Text", bsSetup, "Name", true);
            this.txtSortNo.DataBindings.Add("Text", bsSetup, "SortNo", true);
            this.chkActive.DataBindings.Add("Checked", bsSetup, "Active", true);
            this.txtUserID.DataBindings.Add("Text", bsSetup, "UserID", true);

            dtSetupDet = UtilitySql.GetDataTable("Select * From Oesophagus_Type_Det_Tmp Where OesophagusTypeDetID>0 And UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetupDet.DataSource = dtSetupDet;
            dgvDetail.DataSource = bsSetupDet;
        }

        private void Btn_Reset(bool vSave, bool vDelete)
        {
            this.btnSave.Enabled = vSave;
            //if (this.btnSave.Enabled == true) { this.btnSave.ForeColor = Color.White; } else { this.btnSave.ForeColor = Color.Gray; }

            this.btnDelete.Enabled = vDelete;
            //if (this.btnDelete.Enabled == true) { this.btnDelete.ForeColor = Color.White; } else { this.btnDelete.ForeColor = Color.Gray; }
        }

        private void Set_Enable(bool vEnable)
        {
            this.dgvDetail.Enabled = vEnable;
        }

        private void Reload_Data()
        {
            Fill_Tree();

            dtSetup = UtilitySql.GetDataTable("Select * From Oesophagus_Type_Tmp Where OesophagusTypeID>0 And UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;

            dtSetupDet = UtilitySql.GetDataTable("Select * From Oesophagus_Type_Det_Tmp Where OesophagusTypeDetID>0 And UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetupDet.DataSource = dtSetupDet;
            dgvDetail.DataSource = bsSetupDet;
        }

        private void Fill_Tree()
        {
            this.Left_Tree.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Lab Test";

            //TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            TreeNode nodeParent;

            DataTable dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Oesophagus_Type] Order By SortNo, Name", fillOptions.normal);

            DataTable dtTreeChild = new DataTable();

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = Left_Tree.Nodes.Add("c-" + parent["OesophagusTypeID"].ToString(), parent["Name"].ToString());

                //dtTreeChild = UtilitySql.GetDataTable("Select DocID, convert(char(11),DocDate,13) + ' (' + isnull(DocNo,DocID) + ')' As Desp " +
                //                                    " From [Patient_Documents] Where OesophagusTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text +
                //                                    " Order By DocDate,DocNo", fillOptions.normal);
                //foreach (DataRow child in dtTreeChild.Rows)
                //{
                //    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                //}
            }

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            Left_Tree.ExpandAll();
            this.lbRows.Text = dtTreeParent.Rows.Count.ToString() + " Row(s).";
        }

        private void dgvDetail_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (dgvDetail[0, e.RowIndex].Value.ToString() != "")
            //{
            //    this.txtID.Text = dgvDetail[0, e.RowIndex].Value.ToString();
            //}

            if (e.RowIndex >= 0 && dgvDetail[0, e.RowIndex].Value != null)
            {
                this.txtID.Text = dgvDetail[0, e.RowIndex].Value.ToString();
            }
        }

        private void dgvDetail_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (dgvDetail[1, e.RowIndex].Value.ToString() == "")
            {
                int vNewID = 0;

                Object[] param = { "OesophagusTypeDetID", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                
                dgvDetail[1, e.RowIndex].Value = vNewID;
                dgvDetail[4, e.RowIndex].Value = true;
                dgvDetail[5, e.RowIndex].Value = true;
                dgvDetail[6, e.RowIndex].Value = UtilitySystem.Sys_UserID;
            }

            this.chkUpdated.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //this.Validate();

            bsSetup.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Oesophagus_Type_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtSetup);

            bsSetupDet.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Oesophagus_Type_Det_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtSetupDet);

            UtilitySql.AppendProcedure("Oesophagus_Type_Confirm", this.txtID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Btn_Reset(true, false);
            Set_Enable(true);

            this.chkUpdated.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Gastroscopy Where OesophagusTypeID=" + this.txtID.Text)) > 0)
            {
                MessageBox.Show("Can't delete! Related Transaction Found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Oesophagus Type?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Oesophagus_Type Where OesophagusTypeID=" + txtID.Text);
                    UtilitySql.ExecSql("Delete From Oesophagus_Type_Tmp Where OesophagusTypeID=" + txtID.Text + " And UserID=" + UtilitySystem.Sys_UserID);

                    UtilitySql.ExecSql("Delete From Oesophagus_Type_Det Where OesophagusTypeID=" + txtID.Text);
                    UtilitySql.ExecSql("Delete From Oesophagus_Type_Det_Tmp Where OesophagusTypeID=" + txtID.Text + " And UserID=" + UtilitySystem.Sys_UserID);
                }
            }

            Reload_Data();

            Btn_Reset(true, false);
            //Set_Enable(false);
        }

        private void Setting_Oesophagus_Type_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.chkUpdated.Checked == true)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvDetail_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (dgvDetail.CurrentRow.Tag != null)
            //{
            //    e.Control.Text = dgvDetail.CurrentRow.Tag.ToString();
            //    e.Control.Text = new String('*', e.Control.Text.ToString().Length);
            //}
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Left_Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtUserID.Text = "0";

                string eKey = e.Node.Name;
                if (eKey.StartsWith("c-"))
                {
                    this.txtID.Text = eKey.Substring(2);

                    UtilitySql.AppendProcedure("Oesophagus_Type_EditInsert", this.txtID.Text, UtilitySystem.Sys_UserID);
                    Reload_Data();
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if ((this.chkUpdated.Checked))
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }

            int vNewID = 0;

            Object[] param = { "OesophagusTypeID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);

            this.txtID.Text = vNewID.ToString();
            this.chkActive.Checked = true;
            this.chkUpdated.Checked = true;
            this.txtUserID.Text = UtilitySystem.Sys_UserID.ToString();
        }

        private void dgvDetail_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (dgvDetail[1, e.Row.Index].Value.ToString() != "")
            {
                if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From PD_Gastroscopy Where OesophagusTypeDetID=" + this.txtID.Text)) > 0)
                {
                    MessageBox.Show("Can't delete! Related Transaction Found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    e.Cancel = true;
                    return;
                }
                else
                {
                    if (MessageBox.Show("Are you sure to delete this Oesophagus Type's sub?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        UtilitySql.ExecSql("Delete From Oesophagus_Type_Det_Tmp Where OesophagusTypeDetID=" + this.txtID.Text + " And UserID=" + UtilitySystem.Sys_UserID);
                    }
                    else
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }
        }
    }
}
