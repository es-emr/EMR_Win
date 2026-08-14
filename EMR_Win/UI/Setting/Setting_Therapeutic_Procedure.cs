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
    public partial class Setting_Therapeutic_Procedure : Form
    {
        BindingSource bsSetup;
        DataTable dtSetup;

        public Setting_Therapeutic_Procedure()
        {
            InitializeComponent();
        }

        private void Setting_Therapeutic_Procedure_Load(object sender, EventArgs e)
        {
            //Btn_Reset(true, false, false);
            //Set_Enable(false);

            UtilitySql.ExecSql("Delete From Therapeutic_Procedure_Tmp Where TpID>0 And UserID=" + UtilitySystem.Sys_UserID);

            bsSetup = new BindingSource();

            Bind_Data();
            Reload_Data();
            Btn_Reset(true, false);
            Set_Enable(true);
        }

        private void Bind_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Therapeutic_Procedure_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;

            this.txtID.DataBindings.Add("Text", bsSetup, "TpID", true);
            this.txtName.DataBindings.Add("Text", bsSetup, "Name", true);
            this.txtDescription.DataBindings.Add("Text", bsSetup, "Description", true);
            this.txtSortNo.DataBindings.Add("Text", bsSetup, "SortNo", true);
            this.chkActive.DataBindings.Add("Checked", bsSetup, "Active", true);
            this.chkUpdated.DataBindings.Add("Checked", bsSetup, "Updated", true);
            this.txtUserID.DataBindings.Add("Text", bsSetup, "UserID", true);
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
            this.txtName.Enabled = vEnable;
            this.txtDescription.Enabled = vEnable;
            this.txtSortNo.Enabled = vEnable;
            this.chkActive.Enabled = vEnable;
        }

        private void Reload_Data()
        {
            Fill_Tree();

            dtSetup = UtilitySql.GetDataTable("Select * From Therapeutic_Procedure_Tmp Where TpID>0 And UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;

            this.txtID.Text = "0";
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
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Therapeutic_Procedure] Order By SortNo, Name", fillOptions.normal);

            DataTable dtTreeChild = new DataTable();

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = Left_Tree.Nodes.Add("c-" + parent["TpID"].ToString(), parent["Name"].ToString());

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

        private void btnSave_Click(object sender, EventArgs e)
        {
            //this.Validate();

            bsSetup.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Therapeutic_Procedure_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID, dtSetup);

            UtilitySql.AppendProcedure("Therapeutic_Procedure_Confirm", this.txtID.Text, UtilitySystem.Sys_UserID);

            this.Invalidate();

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Btn_Reset(true, false);
            Set_Enable(true);

            this.chkUpdated.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (MessageBox.Show("Are you sure to delete this Therapeutic_Procedure?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("Delete From Therapeutic_Procedure Where Therapeutic_ProcedureID=" + txtID.Text);
                UtilitySql.ExecSql("Delete From Therapeutic_Procedure_Tmp Where Therapeutic_ProcedureID=" + txtID.Text + " And UserID=" + UtilitySystem.Sys_UserID);
            }

            Reload_Data();

            Btn_Reset(true, false);
            //Set_Enable(false);
        }

        private void Setting_Therapeutic_Procedure_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.chkUpdated.Checked == true)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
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

                    UtilitySql.AppendProcedure("Therapeutic_Procedure_EditInsert", this.txtID.Text, UtilitySystem.Sys_UserID);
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

            Object[] param = { "TpID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);

            this.txtID.Text = vNewID.ToString();
            this.chkActive.Checked = true;
            this.chkUpdated.Checked = true;
            this.txtUserID.Text = UtilitySystem.Sys_UserID.ToString();
        }
    }
}
