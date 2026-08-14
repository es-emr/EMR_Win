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
    public partial class Setting_Lab_Test_Result_Code : Form
    {
        BindingSource bsSetup;
        DataTable dtSetup;

        BindingSource bsSetup2;
        DataTable dtSetup2;

        public Setting_Lab_Test_Result_Code()
        {
            InitializeComponent();
        }

        private void Setting_Lab_Test_Result_Code_Load(object sender, EventArgs e)
        {
            dgvSetup.AutoGenerateColumns = false;
            dgvSetup2.AutoGenerateColumns = false;

            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            dgvSetup2.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup2.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup2.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            //Btn_Reset(true, false, false);
            //Set_Enable(false);

            UtilitySql.ExecSql("Delete From Lab_Test_Result_Code_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From Lab_Test_Result_Indicator_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

            UtilitySql.FillDgvCombo(dgvCboType, "Type", "Type", "Select 'Result' As Type");
            UtilitySql.FillDgvCombo(dgvCboSex, "Type", "Type", "Select 'Male' As Type Union Select 'Female' As Type");

            bsSetup = new BindingSource();
            bsSetup2 = new BindingSource();

            Reload_Data();
            Btn_Reset(true, false);
            Set_Enable(true);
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
            this.dgvSetup.Enabled = vEnable;
        }

        private void Reload_Data()
        {
            Fill_Tree();

            dtSetup = UtilitySql.GetDataTable("Select * From Lab_Test_Result_Code_Tmp Where RESULT_CODE<>'' And User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;

            dtSetup2 = UtilitySql.GetDataTable("Select * From Lab_Test_Result_Indicator_Tmp Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup2.DataSource = dtSetup2;
            dgvSetup2.DataSource = bsSetup2;

            //this.txtID.Text = "0";
            //this.txtLabTestCode.Text = "0";
        }

        private void Fill_Tree()
        {
            this.Left_Tree.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Lab Test";

            //TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            TreeNode nodeParent;

            DataTable dtTree = new DataTable();
            dtTree = UtilitySql.GetDataTable("Select * From [Lab_Test_Code] Where isnull(Is_Active,0)<>0 Order By Lab_Test_Desp, Lab_Test_Code", fillOptions.normal);

            foreach (DataRow parent in dtTree.Rows)
            {
                nodeParent = Left_Tree.Nodes.Add("c-" + parent["Lab_Test_Code"].ToString(), parent["Lab_Test_Desp"].ToString());

                //dtTreeChild = UtilitySql.GetDataTable("Select DocID, convert(char(11),DocDate,13) + ' (' + isnull(DocNo,DocID) + ')' As Desp " +
                //                                    " From [Patient_Documents] Where ConsultID=" + strConsultID + " And DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text +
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

            this.lbRows.Text = dtTree.Rows.Count.ToString() + " Row(s).";
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() != "")
            {
                this.txtID.Text = dgvSetup[0, e.RowIndex].Value.ToString();

                Btn_Reset(true, true);
            }
            else
            {
                this.txtID.Text = "";

                Btn_Reset(true, false);
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (dgvSetup[0, e.RowIndex].Value.ToString() == "")
            {
                int vNewID = 0;

                Object[] param = { "RESULT_CODE", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                
                dgvSetup[0, e.RowIndex].Value = vNewID;
                this.txtID.Text = vNewID.ToString();
                dgvSetup[6, e.RowIndex].Value = true;
                dgvSetup[7, e.RowIndex].Value = UtilitySystem.Sys_UserID;
            }

            this.chkUpdated.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //this.Validate();

            bsSetup.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Lab_Test_Code_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtSetup);

            bsSetup2.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Lab_Test_Result_Indicator_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtSetup2);

            UtilitySql.AppendProcedure("Lab_Test_Result_Code_Confirm", this.txtLabTestCode.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Btn_Reset(true, false);
            Set_Enable(true);

            this.chkUpdated.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            //if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From LAB_TEST_HIS Where RESULT_CODE='" + this.txtID.Text + "'")) > 0)
            //{
            //    MessageBox.Show("Can't delete! Related Transaction Found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}
            //else
            //{
                if (MessageBox.Show("Are you sure to delete this Lab Result Code?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From LAB_TEST_RESULT_CODE Where RESULT_CODE='" + txtID.Text + "'");
                    UtilitySql.ExecSql("Delete From LAB_TEST_RESULT_CODE_Tmp Where RESULT_CODE='" + txtID.Text + "' And User_ID=" + UtilitySystem.Sys_UserID);

                    UtilitySql.ExecSql("Delete From LAB_TEST_RESULT_INDICATOR Where RESULT_CODE='" + txtID.Text + "'");
                    UtilitySql.ExecSql("Delete From LAB_TEST_RESULT_INDICATOR_Tmp Where RESULT_CODE='" + txtID.Text + "' And User_ID=" + UtilitySystem.Sys_UserID);
                }
            //}

            Reload_Data();

            Btn_Reset(true, false);
            //Set_Enable(false);
        }

        private void Setting_Lab_Test_Result_Code_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.chkUpdated.Checked == true)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (dgvSetup.CurrentRow.Tag != null)
            //{
            //    e.Control.Text = dgvSetup.CurrentRow.Tag.ToString();
            //    e.Control.Text = new String('*', e.Control.Text.ToString().Length);
            //}
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClass_Click(object sender, EventArgs e)
        {
            Form frmPopup = new Form();
            frmPopup.ShowDialog();
        }

        private void dgvSetup2_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup2_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if ((this.txtID.Text == "") || (this.txtID.Text == "0"))
            {
                e.Cancel = true;
                return;
            }

            if (dgvSetup2[0, e.RowIndex].Value.ToString() == "")
            {
                dgvSetup[0, e.RowIndex].Value = this.txtID.Text;
                dgvSetup[4, e.RowIndex].Value = true;
                dgvSetup[5, e.RowIndex].Value = UtilitySystem.Sys_UserID;
            }

            this.chkUpdated.Checked = true;
        }

        private void Left_Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtLabTestCode.Text = "0";

                string eKey = e.Node.Name;
                if (eKey.StartsWith("c-"))
                {
                    this.txtLabTestCode.Text = eKey.Substring(2);

                    UtilitySql.AppendProcedure("Lab_Test_Result_Code_EditInsert", this.txtLabTestCode.Text, UtilitySystem.Sys_UserID);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }
    }
}
