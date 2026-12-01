using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace EMR_Win
{
    public class UtilityOracle
    {
        public static UtilityOracle OracleConn;

        private static string _OracleConnStr;
        public static string OracleConnStr
        {
            get
            {
                if (string.IsNullOrEmpty(_OracleConnStr))
                {
                    new UtilityOracle().Connection();
                }
                return _OracleConnStr;
            }
            set { _OracleConnStr = value; }
        }

        public static OracleCommand OracleCmd;
        OracleDataReader dr;

        static DataTable dtSave = new DataTable();
        static OracleDataAdapter daSave = new OracleDataAdapter();

        static bool vIsError = false;

        public string Connection()
        {
            string vHost, vPort, vService, vUser, vPwd;
            vHost = "icare-svr";
            vPort = "1521";
            vService = "ICARE";
            vUser = "ICARENEW";
            vPwd = "ICARENEW";

            string oradb = "Data Source=(DESCRIPTION=(ADDRESS_LIST="
              + "(ADDRESS=(PROTOCOL=TCP)(HOST=" + vHost + ")(PORT=" + vPort + ")))"
              + "(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=" + vService + ")));"
              + "User Id=" + vUser + ";Password=" + vPwd + ";";

            OracleConnStr = oradb;

            return oradb;
        }

        public static string fExecSql(string vSql)
        {
            string vResult = "";

            try
            {
                using (OracleConnection conn = new OracleConnection(OracleConnStr))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(vSql, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read() && dr[0] != DBNull.Value)
                            {
                                vResult = dr[0].ToString();
                            }
                        }
                    }
                }
                return vResult;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ReturnQuery", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return vResult;
            }
        }

        public static int ExecSql(string vSql)
        {
            int rowsAffected = 0;
            try
            {
                using (OracleConnection conn = new OracleConnection(OracleConnStr))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(vSql, conn))
                    {
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Execute Query", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            return rowsAffected;
        }

        public static void Unlock_User()
        {
            ExecSql("Update User_Login Set Status = 0 Where User_ID = " + UtilitySystem.Sys_UserID);
        }

        public static DataTable GetDataTable(string sql, fillOptions options)
        {
            DataTable dt = new DataTable();
            try
            {
                using (OracleConnection conn = new OracleConnection(OracleConnStr))
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                {
                    adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                    if (options == fillOptions.normal)
                    {
                        adapter.Fill(dt);
                    }
                    else
                    {
                        adapter.FillSchema(dt, SchemaType.Source);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static DataTable GetDataTable(string vSql, fillOptions fOpts, params OracleParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (OracleConnection conn = new OracleConnection(OracleConnStr))
            {
                try
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(vSql, conn))
                    {
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            if (fOpts == fillOptions.normal)
                            {
                                da.Fill(dt);
                            }
                            else
                            {
                                da.FillSchema(dt, SchemaType.Source);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dt;
        }

        public static DataTable CommandBuilderDT(string vSql)
        {
            DataTable cbDT = new DataTable();
            using (OracleConnection conn = new OracleConnection(OracleConnStr))
            {
                try
                {
                    conn.Open();
                    OracleDataAdapter cbDA = new OracleDataAdapter(vSql, conn);
                    OracleCommandBuilder cb = new OracleCommandBuilder(cbDA);
                    cbDA.Fill(cbDT);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return cbDT;
        }

        public static OracleDataAdapter SaveDA(string vCommand)
        {
            OracleConnection conn = new OracleConnection(OracleConnStr);
            conn.Open();

            OracleDataAdapter da = new OracleDataAdapter(vCommand, conn);
            OracleCommandBuilder cbSave = new OracleCommandBuilder(da);

            return da;
        }

        public static DataTable RecordSource(string vSqlStr)
        {
            dtSave = new DataTable();
            daSave = SaveDA(vSqlStr);
            daSave.Fill(dtSave);

            return dtSave;
        }

        public static void Save()
        {
            daSave.Update(dtSave);
        }

        public static void SaveData(string sSQL, DataTable dt)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(OracleConnStr))
                {
                    conn.Open();
                    using (OracleDataAdapter da = new OracleDataAdapter(sSQL, conn))
                    {
                        da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                        using (OracleCommandBuilder cb = new OracleCommandBuilder(da))
                        {
                            da.Update(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static ArrayList GetReaderArray(string vSql)
        {
            ArrayList al = new ArrayList();

            using (OracleConnection conn = new OracleConnection(OracleConnStr))
            {
                conn.Open();
                using (OracleCommand cmd = new OracleCommand(vSql, conn))
                using (OracleDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        object[] obj = new object[dr.FieldCount];
                        dr.GetValues(obj);
                        al.Add(obj);
                    }
                }
            }
            return al;
        }

        public static void FillDgvCombo(DataGridViewComboBoxColumn vCB, string vValueMember, string vDisplayMember, string vSql)
        {
            try
            {
                DataTable dt = GetDataTable(vSql, fillOptions.normal);

                if (dt.Columns.Contains(vValueMember) && dt.Columns[vValueMember].DataType != typeof(int))
                {
                    DataTable dtCloned = dt.Clone();
                    dtCloned.Columns[vValueMember].DataType = typeof(int);
                    foreach (DataRow row in dt.Rows)
                    {
                        dtCloned.ImportRow(row);
                    }
                    dt = dtCloned;
                }

                vCB.DisplayMember = vDisplayMember;
                vCB.ValueMember = vValueMember;
                vCB.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fill Combo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void FillCombo(ComboBox vCB, string vValueMember, string vDisplayMember, string vSql)
        {
            try
            {
                DataTable dt = GetDataTable(vSql, fillOptions.normal);

                if (dt == null || dt.Rows.Count == 0)
                {
                    vCB.DataSource = null;
                    vCB.Items.Clear();
                    return;
                }

                string valueCol = dt.Columns.Contains(vValueMember)
                    ? vValueMember
                    : dt.Columns.Cast<DataColumn>().FirstOrDefault(c => string.Equals(c.ColumnName, vValueMember, StringComparison.OrdinalIgnoreCase))?.ColumnName;

                string displayCol = dt.Columns.Contains(vDisplayMember)
                    ? vDisplayMember
                    : dt.Columns.Cast<DataColumn>().FirstOrDefault(c => string.Equals(c.ColumnName, vDisplayMember, StringComparison.OrdinalIgnoreCase))?.ColumnName;

                if (valueCol == null || displayCol == null)
                {
                    MessageBox.Show($"FillCombo: Expected columns not found. ValueMember='{vValueMember}', DisplayMember='{vDisplayMember}'", "Fill Data ComboBox", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    vCB.DataSource = dt;
                    return;
                }

                vCB.ValueMember = valueCol;
                vCB.DisplayMember = displayCol;
                vCB.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fill Data ComboBox", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static OracleDataReader GetReader(string strSQL)
        {
            try
            {
                OracleConnection conn = new OracleConnection(OracleConnStr);
                conn.Open();

                OracleCommand cmd = new OracleCommand(strSQL, conn);
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
                return null;
            }
        }

        public static bool AppendProcedure(string SPName, params object[] SPParams)
        {
            vIsError = false;
            string[] parts = SPName.Split('.');
            string whereClause = parts.Length > 1
                ? "PACKAGE_NAME='" + parts[0].Trim().ToUpper() + "' AND OBJECT_NAME = '" + parts[1].Trim().ToUpper() + "'"
                : "PACKAGE_NAME IS NULL AND OBJECT_NAME = '" + parts[0].Trim().ToUpper() + "'";

            using (OracleConnection conn = new OracleConnection(OracleConnStr))
            {
                try
                {
                    conn.Open();
                    OracleCmd = new OracleCommand();
                    OracleCmd.Connection = conn;
                    OracleCmd.CommandType = CommandType.StoredProcedure;
                    OracleCmd.CommandText = SPName.Trim();
                    OracleCmd.CommandTimeout = 3600;

                    int i = 0;
                    using (OracleDataReader sReader = GetReader(
                        "SELECT ARGUMENT_NAME, DATA_TYPE, DATA_LENGTH, IN_OUT FROM USER_ARGUMENTS WHERE " + whereClause + " ORDER BY POSITION"))
                    {
                        while (sReader != null && sReader.Read())
                        {
                            string argName = sReader["ARGUMENT_NAME"].ToString();
                            string inOut = sReader["IN_OUT"].ToString();

                            OracleParameter param = new OracleParameter(argName, SPParams[i]);
                            if (inOut == "OUT" || inOut == "IN/OUT")
                            {
                                param.Direction = (inOut == "OUT") ? ParameterDirection.Output : ParameterDirection.InputOutput;
                            }
                            else
                            {
                                param.Direction = ParameterDirection.Input;
                            }

                            OracleCmd.Parameters.Add(param);
                            i++;
                        }
                    }

                    OracleCmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    vIsError = true;
                    MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return vIsError;
        }

        public static object[] ReturnProcedure(string SPName, params object[] SPParams)
        {
            string[] parts = SPName.Split('.');
            string whereClause = parts.Length > 1
                ? "PACKAGE_NAME='" + parts[0].Trim().ToUpper() + "' AND OBJECT_NAME = '" + parts[1].Trim().ToUpper() + "'"
                : "PACKAGE_NAME IS NULL AND OBJECT_NAME = '" + parts[0].Trim().ToUpper() + "'";

            using (OracleConnection conn = new OracleConnection(OracleConnStr))
            {
                conn.Open();
                try
                {
                    using (OracleCommand cmd = new OracleCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = SPName.Trim();
                        cmd.CommandTimeout = 3600;

                        int i = 0;
                        string query = "SELECT ARGUMENT_NAME, DATA_TYPE, IN_OUT FROM USER_ARGUMENTS WHERE " + whereClause + " ORDER BY POSITION";

                        using (OracleDataReader sReader = GetReader(query))
                        {
                            while (sReader != null && sReader.Read())
                            {
                                string argName = sReader["ARGUMENT_NAME"].ToString();
                                string inOut = sReader["IN_OUT"].ToString();

                                OracleParameter param = new OracleParameter(argName, SPParams[i]);
                                if (inOut == "OUT" || inOut == "IN/OUT")
                                {
                                    param.Direction = (inOut == "OUT") ? ParameterDirection.Output : ParameterDirection.InputOutput;
                                }
                                else
                                {
                                    param.Direction = ParameterDirection.Input;
                                }

                                cmd.Parameters.Add(param);
                                i++;
                            }
                        }

                        cmd.ExecuteNonQuery();

                        for (i = 0; i < SPParams.Length; i++)
                        {
                            if (cmd.Parameters[i].Direction == ParameterDirection.Output ||
                                cmd.Parameters[i].Direction == ParameterDirection.InputOutput)
                            {
                                SPParams[i] = cmd.Parameters[i].Value?.ToString() ?? "";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return SPParams;
        }
    }
}