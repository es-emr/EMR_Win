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
    public partial class frmImage : Form
    {
        DataTable dtTreeParent;
        DataTable dtTreeChild;

        private static int noteID;

        public frmImage()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                panelTop.Angle = 90f;

                // panelBody
                panelBody.Color1 = Color.Azure;   // #4BB2F9
                panelBody.Color2 = Color.CadetBlue;  // #82DCD4
                panelBody.Angle = 90f;

                //gPanelLeft.Color1 = Color.Azure;
                //gPanelLeft.Color2 = Color.CadetBlue;
                //gPanelLeft.Angle = 90f;

                //gPanelRightImg.Color1 = Color.Azure;
                //gPanelRightImg.Color2 = Color.CadetBlue;
                //gPanelRightImg.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void frmImage_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load()
        {
            DateTime dtFrom, dtTo;
            dtFrom = DateTime.Today;
            dtTo = DateTime.Today.AddDays(1);
            Int64 iPatientID = UtilitySystem.Sys_PatientID;
            this.txtPatientID.Text = iPatientID.ToString();
            this.txtRegNo.Text = UtilitySystem.Sys_SelectedRegNo;

            this.dgvVisitConsult.AutoGenerateColumns = false;

            imageSliderPhoto.CaptionOpacity = 200;
            imageSliderPhoto.AddImage(Application.StartupPath + "\\Images\\Button\\New.jpg", UtilitySystem.Sys_DocTypeID, "Default", Color.Maroon);
            //txtInterval.Text = "10000";

            if (this.txtPatientID.Text != "")
            {
                UtilitySystem.Sys_PatientID = Convert.ToInt32(txtPatientID.Text);
                UtilitySystem.Sys_SelectedRegNo = txtRegNo.Text;
                Search_Patient(UtilitySystem.Sys_PatientID);
            }
            else
            {
                Fill_Tree();
            }
        }

        private void Search_Patient(int iPatientID)
        {
            if (iPatientID > 0)
            {
                this.lblPatientName.Text = UtilitySql.fExecSql("Select Patient_Name From Patient Where PatientID=" + iPatientID);
                UtilitySystem.Sys_PatientName = this.lblPatientName.Text;
                string strSex = UtilitySql.fExecSql("Select Sex From Patient Where PatientID=" + iPatientID);
                string strGender = UtilitySql.fExecSql("Select GenderName From Gender Where GenderID=" + strSex);
                string strAge = UtilitySql.fExecSql("Select Age From Patient Where PatientID=" + iPatientID);
                string strGA = strGender + " / " + strAge + " Yrs";
                this.lblGender.Text = strGA;
                this.lblAge.Text = strAge;
                this.lblPatientRegNo.Text = UtilitySql.fExecSql("Select REGNO From Patient Where PatientID=" + iPatientID);
                this.lblUCode.Text = UtilitySql.fExecSql("Select UCode From Patient Where PatientID=" + iPatientID);
                this.lblAddress.Text = UtilitySql.fExecSql("Select Address From Patient Where PatientID=" + iPatientID);

                Fill_Tree();
            }
            else
            {
                MessageBox.Show("Text box is empty");
            }

        }

        private void Fill_Tree()
        {
            this.trvDoc.Nodes.Clear();
            string vKey, vText;

            vKey = "root";
            vText = "Patient Documents";

            TreeNode nodeParent = trvDoc.Nodes.Add(vKey, vText);

            dtTreeParent = new DataTable();
            dtTreeParent = UtilitySql.GetDataTable("Select * From [Category] Where isnull(Active,0)<>0 Order By CategoryDesp", fillOptions.normal);

            dtTreeChild = new DataTable();

            TreeNode nodeSummray = trvDoc.Nodes.Add("p-0", "Summary Form");

            foreach (DataRow parent in dtTreeParent.Rows)
            {
                nodeParent = trvDoc.Nodes.Add("p-" + parent["Category_ID"].ToString(), parent["CategoryDesp"].ToString());

                dtTreeChild = UtilitySql.GetDataTable("Select *, convert(char(11),DocDate,13) + '-' + isnull(DocNo,DocID) As Desp " +
                                                    " From [PD_Photo] Where DocTypeID=" + parent["Category_ID"].ToString() + " And PatientID=" + this.txtPatientID.Text + 
                                                    " Order By DocDate,DocNo", fillOptions.normal);
                foreach (DataRow child in dtTreeChild.Rows)
                {
                    nodeParent.Nodes.Add("c-" + child["DocID"].ToString(), child["Desp"].ToString());
                }
            }

            //foreach (TreeNode rootNode in trvDoc.Nodes)
            //{
            //    ColorNodes(rootNode, Color.MediumVioletRed, Color.DodgerBlue);
            //}

            ColorNodes(nodeSummray, Color.MediumVioletRed, Color.DodgerBlue);

            trvDoc.ExpandAll();
        }

        private static bool FindNode(TreeNode n)
        {
            if (n.Nodes.Count == 0)
                return n.Name == noteID.ToString();
            else
            {
                while (n.Nodes.Count > 0)
                {
                    foreach (TreeNode tn in n.Nodes)
                    {
                        if (tn.Name == noteID.ToString())
                            return true;
                        else
                            n = tn;
                    }
                }
                return false;
            }
        }

        protected void ColorNodes(TreeNode root, Color firstColor, Color secondColor)
        {
            root.ForeColor = root.Index % 2 == 0 ? firstColor : secondColor;

            foreach (TreeNode childNode in root.Nodes)
            {
                Color nextColor = childNode.ForeColor = childNode.Index % 2 == 0 ? firstColor : secondColor;

                if (childNode.Nodes.Count > 0)
                {
                    // alternate colors for the next node
                    if (nextColor == firstColor)
                        ColorNodes(childNode, secondColor, firstColor);
                    else
                        ColorNodes(childNode, firstColor, secondColor);
                }
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {

        }

        private void rdoScan_CheckedChanged(object sender, EventArgs e)
        {
            Image_Source_Change();
        }

        private void rdoChoose_CheckedChanged(object sender, EventArgs e)
        {
            Image_Source_Change();
        }

        private void Image_Source_Change()
        {
            if (this.rdoScan.Checked)
            {
                this.btnAddScan.Focus();
                this.lblBrowse.Visible = false;
                this.txtBrowse.Visible = false;
                this.btnBrowse.Visible = false;
                
            }
            else
            {
                this.lblBrowse.Visible = true;
                this.txtBrowse.Visible = true;
                this.btnBrowse.Visible = true;
            }
        }

        private void trvDoc_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string strNodeKey = "", strNodeText = "";
            int GetCategory = 0, GetDoc = 0;
            string vCategory = "", vDoc = "";

            try
            {
                this.txtCategoryID.Text = "0";
                this.txtDocID.Text = "0";

                if (trvDoc.SelectedNode.Text == "Summary Form")
                {
                    gPanelRightSummary.Visible = true;
                    btnSaveSummary.Focus();

                    gPanelRightImg.Visible = false;
                }
                else if (trvDoc.SelectedNode.Text != "" && trvDoc.SelectedNode.Text != "Patient Documents")
                {
                    gPanelRightImg.Visible = true;
                    this.btnAddScan.Focus();

                    gPanelRightSummary.Visible = false;

                    strNodeKey = trvDoc.SelectedNode.Name;
                    strNodeText = trvDoc.SelectedNode.Text;

                    if (strNodeKey.StartsWith("p-"))
                    {
                        vCategory = strNodeText;
                        GetCategory = Convert.ToInt32(strNodeKey.Substring(2, strNodeKey.Length - 2));
                        this.txtCategoryID.Text = GetCategory.ToString();
                    }
                    else if (strNodeKey.StartsWith("c-"))
                    {
                        vDoc = strNodeText;
                        GetDoc = Convert.ToInt32(strNodeKey.Substring(2, strNodeKey.Length - 2));
                        this.txtDocID.Text = GetDoc.ToString();
                    }

                    this.lblPhotoTitle.Text = vDoc + " - " + vCategory;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddScan_Click(object sender, EventArgs e)
        {

        }
    }
}
