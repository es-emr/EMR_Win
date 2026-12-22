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
    public partial class Prefix_Selection : Form
    {
        int _pTypeID = 0;

        private void Customize_Theme()
        {
            // gPanelTop
            gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
            gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
            gPanelTop.Angle = 90f;

            // gPanelFill
            gPanelFill.Color1 = Color.Azure;
            gPanelFill.Color2 = Color.CadetBlue;
            gPanelFill.Angle = 90f;
        }

        public Prefix_Selection()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Prefix_Selection(int PTypeID)
        {
            InitializeComponent();
            Customize_Theme();
            _pTypeID = PTypeID;
        }

        private void Prefix_Selection_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            lstPrefix.Items.Clear();
            DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Prefix Where PrefixTypeID=" + _pTypeID + " Order By Description", fillOptions.normal);
            foreach(DataRow dr in dtPrefix.Rows)
            {
                lstPrefix.Items.Add(dr["Description"].ToString());
            }

            //if (!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText))
            //{
            //    // Clear any previous selections first
            //    lstPrefix.ClearSelected();

            //    // Split by ';' and trim whitespace for clean matching
            //    var selectedTexts = new HashSet<string>(
            //        UtilitySystem.Sys_SelectedText
            //            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
            //            .Select(s => s.Trim())
            //    );

            //    for (int i = 0; i < lstPrefix.Items.Count; i++)
            //    {
            //        string itemText = lstPrefix.GetItemText(lstPrefix.Items[i]).Trim();
            //        if (selectedTexts.Contains(itemText))
            //        {
            //            lstPrefix.SetSelected(i, true);
            //        }
            //    }
            //}
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            string selectedText = "";

            foreach (var item in lstPrefix.SelectedItems)
            {
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                selectedText += lstPrefix.GetItemText(item);
            }
            UtilitySystem.Sys_SelectedText = selectedText;
            btnClose_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstPrefix_DoubleClick(object sender, EventArgs e)
        {
            btnSelect_Click(sender, e);
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            Form frmSetup = new EMR_Win.UI.Setting.Setting_Prefix();
            frmSetup.ShowDialog();
            btnSelect.Focus();
            Default_Load();
        }
    }
}
