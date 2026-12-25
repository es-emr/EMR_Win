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
    public partial class Patient_Infection : Form
    {
        DataTable dtPInfection;
        BindingSource bsPInfection;

        bool isLoading=false;

        public Patient_Infection()
        {
            InitializeComponent();
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Patient_Infection_Load(object sender, EventArgs e)
        {
            isLoading = true;
            try
            {
                UtilitySql.ExecSql("Delete From Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID);

                UtilitySql.ExecSql("Insert Into Patient_Infection_Tmp (PatientID, InfectionID, InfectionName, UserID) " +
                                    " Select " + UtilitySystem.Sys_PatientID + ", InfectionID, Name, " + UtilitySystem.Sys_UserID + " From Infection Order By Name");

                UtilitySql.ExecSql("Update Patient_Infection_Tmp Set Selected=1 From Patient_Infection_Tmp tmp Join Patient_Infection pi On tmp.PatientID=pi.PatientID And tmp.InfectionID=pi.InfectionID Where tmp.UserID=" + UtilitySystem.Sys_UserID);

                dtPInfection = UtilitySql.GetDataTable("SELECT * FROM Patient_Infection_Tmp WHERE UserID = " + UtilitySystem.Sys_UserID + " Order By InfectionName", fillOptions.normal);
            
                if (bsPInfection == null)
                {
                    bsPInfection = new BindingSource();
                }
                bsPInfection.DataSource = dtPInfection;

                this.chkLstInfection.DataSource = bsPInfection;
                this.chkLstInfection.DisplayMember = "InfectionName";
                this.chkLstInfection.ValueMember = "InfectionID";

                for (int i = 0; i < dtPInfection.Rows.Count; i++)
                {
                    object val = dtPInfection.Rows[i]["Selected"];
                    bool isChecked = val != DBNull.Value && Convert.ToInt32(val) == 1;
                    this.chkLstInfection.SetItemChecked(i, isChecked);
                }
            }
            finally
            {
                isLoading = false;
            }
        }

        private void chkLstInfection_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index < 0 || e.Index >= this.chkLstInfection.Items.Count)
            {
                return;
            }

            if (this.chkLstInfection.Items[e.Index] is DataRowView rowView)
            {
                int infectionId = Convert.ToInt32(rowView["InfectionID"]);
                int isSelected = (e.NewValue == CheckState.Checked) ? 1 : 0;

                string sql = "Update Patient_Infection_Tmp Set Selected = " + isSelected +
                             " Where InfectionID = " + infectionId +
                             " And UserID = " + UtilitySystem.Sys_UserID;

                UtilitySql.ExecSql(sql);
            }
        }
    }
}
