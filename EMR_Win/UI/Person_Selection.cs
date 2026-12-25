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
    public partial class Person_Selection : Form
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

        public Person_Selection()
        {
            InitializeComponent();
            Customize_Theme();
        }

        public Person_Selection(int PTypeID)
        {
            InitializeComponent();
            Customize_Theme();
            _pTypeID = PTypeID;
        }

        private void Person_Selection_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            lstPerson.Items.Clear();

            if (_pTypeID == 1)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else if (_pTypeID == 2)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_Endoscopist,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else if (_pTypeID == 3)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_Anesthetist,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else if (_pTypeID == 4)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_Assistant,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else if (_pTypeID == 5)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_MOfficer,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else if (_pTypeID == 6)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_Technician,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else if (_pTypeID == 7)
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Where isnull(Is_Nurse,0)<>0 Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }
            else
            {
                DataTable dtPrefix = UtilitySql.GetDataTable("Select * From Person Order By Person_Name", fillOptions.normal);
                foreach (DataRow dr in dtPrefix.Rows)
                {
                    lstPerson.Items.Add(dr["Person_Name"].ToString());
                }
            }

            //if (!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText))
            //{
            //    // Clear any previous selections first
            //    lstPerson.ClearSelected();

            //    // Split by ';' and trim whitespace for clean matching
            //    var selectedTexts = new HashSet<string>(
            //        UtilitySystem.Sys_SelectedText
            //            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
            //            .Select(s => s.Trim())
            //    );

            //    for (int i = 0; i < lstPerson.Items.Count; i++)
            //    {
            //        string itemText = lstPerson.GetItemText(lstPerson.Items[i]).Trim();
            //        if (selectedTexts.Contains(itemText))
            //        {
            //            lstPerson.SetSelected(i, true);
            //        }
            //    }
            //}
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            string selectedText = "";

            foreach (var item in lstPerson.SelectedItems)
            {
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                selectedText += lstPerson.GetItemText(item);
            }
            UtilitySystem.Sys_SelectedText = selectedText;
            btnClose_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstPerson_DoubleClick(object sender, EventArgs e)
        {
            btnSelect_Click(sender, e);
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            Form frmSetup = new EMR_Win.UI.Setting.Setting_Person();
            frmSetup.ShowDialog();
            btnSelect.Focus();
            Default_Load();
        }
    }
}
