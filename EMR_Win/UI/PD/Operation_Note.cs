using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI.PD
{
    public partial class Operation_Note : Form
    {
        int _docId;

        public Operation_Note()
        {
            InitializeComponent();
        }

        public Operation_Note(int docId)
        {
            InitializeComponent();
            _docId = docId;
            Load_Entry(_docId);
        }

        public void Load_Entry(int docId)
        {
            UtilitySql.AppendProcedure("PD_Operation_Note_EditInsert", 0, docId, UtilitySystem.Sys_UserID);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
