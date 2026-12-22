using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Configuration;
using System.Windows.Forms;


namespace EMR_Win
{
    public enum fillOptions
    {
        normal =0,
        schemaOnly = 1
    }
    public class UtilitySql
    {
        public static string Sql_CnnStr;
        public static SqlConnection SqlConn;
        public static SqlConnection SqlConn_Reader;
        public static SqlConnection SqlConn_Lock;

        private static SqlCommand SqlCmd;
        public static SqlDataReader dr;
        public static SqlDataAdapter da;
        public static SqlCommandBuilder cb;
        public static SqlDataAdapter cbDA;
        private static SqlDataAdapter daSave;
        private static SqlCommandBuilder cbSave;

        public static string Oledb_CnnStr;
        public static OleDbConnection OleDBConn;

        private static OleDbCommand OleDBCmd;
        public static OleDbConnection conUser;
        public static DataTable vdt;
        public static OleDbDataAdapter vda;

        public static DataTable dt;
        
        public static DataTable cbDT;
       
        private static DataTable dtSave;
        
        private static bool vIsError = false;

        public UtilitySql()
        {
            SqlConn = new SqlConnection(Sql_CnnStr);
            SqlConn_Reader = new SqlConnection(Sql_CnnStr);
            SqlCmd = new SqlCommand();
        }

        public static string GetServerNameFromConnectionString()
        {
            var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(Sql_CnnStr);
            return builder.DataSource;
        }

        public static string GetDBNameFromConnectionString()
        {
            var builder = new System.Data.SqlClient.SqlConnectionStringBuilder(Sql_CnnStr);
            return builder.InitialCatalog;
        }

        public static Boolean OpenConnection()
        {
            try
            {
                SqlConn.Close();
                SqlConn.Open();
                //OleDBConn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                vIsError = true;
            }

            return vIsError;
        }

        public static Boolean OleDBOpenConnection()
        {
            try
            {
                OleDBConn.Close();
                OleDBConn.Open();
                //OleDBConn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                vIsError = true;
            }

            return vIsError;
        }

        public static void ExecSql_Lock(string vStr)
        {
            try
            {
                SqlConn_Lock = new SqlConnection(Sql_CnnStr);
                SqlCommand cmd = new SqlCommand(vStr, SqlConn_Lock);
                SqlConn_Lock.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (SqlConn_Lock.State == ConnectionState.Open) { SqlConn_Lock.Close(); }
            }
        }

        public static void ExecSql_UnLock(string vStr)
        {
            try
            {

                if (SqlConn_Lock != null)
                {
                    SqlCommand cmd = new SqlCommand(vStr, SqlConn_Lock);
                    cmd.ExecuteNonQuery();
                    SqlConn_Lock.Close();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                if (SqlConn_Lock.State == ConnectionState.Open) { SqlConn_Lock.Close(); }
            }
        }

        public static void Unlock_User()
        {
            //UtilitySql.ExecSql_UnLock("Update User_Status Set Status = 0, Remark = null Where UserID = " + UtilitySystem.Sys_UserID + " Commit Tran");                            
            UtilitySql.ExecSql("Update User_Status Set Status = 0, Remark = null Where UserID = " + UtilitySystem.Sys_UserID);
        }

        public static string fExecSql_CheckTimeOut(string l_read)
        {
            string l_return = "";
            long Return_Long = 0;
            int Return_Int = 0;
            bool Result;

            try
            {
                if (SqlConn.State == ConnectionState.Open) { SqlConn.Close(); }
                SqlCommand cmd = new SqlCommand(l_read, SqlConn);
                cmd.CommandTimeout = 300;
                SqlConn.Open();
                SqlDataReader l_reader = cmd.ExecuteReader();
                l_return = "";
                if (l_reader.Read())
                {
                    l_return = l_reader[0].ToString();
                }
                SqlConn.Close();
                return l_return;
            }
            catch (Exception ex)
            {
                SqlConn.Close();
                l_return = "-9";
                return l_return;
            }
        }

        public static DataTable GetDataTable(string vSql, fillOptions fOpts)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(vSql, SqlConn);
            SqlConn.Open();

            try
            {
                if (fOpts == fillOptions.normal)
                    da.Fill(dt);
                else
                    da.FillSchema(dt, SchemaType.Source);

                SqlConn.Close();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (SqlConn.State == ConnectionState.Open) { SqlConn.Close(); }
                return dt;
            }
        }

        public static DataTable CommandBuilderDT(string vSql)
        {
            cbDT = new DataTable();
            cbDA = new SqlDataAdapter(vSql, SqlConn);
            cb = new SqlCommandBuilder(cbDA);
            SqlConn.Open();

            try
            {
                cbDA.Fill(cbDT);
                SqlConn.Close();
                return cbDT;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (SqlConn.State == ConnectionState.Open) { SqlConn.Close(); }
                return cbDT;
            }
        }

        public static SqlDataAdapter SaveDA(string vCommand)
        {
            daSave = new SqlDataAdapter(vCommand, SqlConn);
            cbSave = new SqlCommandBuilder(daSave);

            return daSave;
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
                SqlDataAdapter da = new SqlDataAdapter(sSQL, Sql_CnnStr);
                SqlCommandBuilder cb = new SqlCommandBuilder(da);
                da.Update(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //if (SqlConn.State == ConnectionState.Open) { SqlConn.Close(); }
            }
        }

        public static String fExecSql(string vSql)
        {
            string vResult = "";

            try
            {
                if (SqlConn.State == ConnectionState.Open) { SqlConn.Close(); }
                SqlCmd = new SqlCommand(vSql, SqlConn);
                SqlConn.Open();
                SqlDataReader vRead = SqlCmd.ExecuteReader();
                if (vRead.Read())
                {
                    vResult = vRead[0].ToString();
                }
                SqlConn.Close();
                return vResult;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ReturnQuery", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                SqlConn.Close();
                return vResult;
            }
        }

        public static void ExecSql(string vSql)
        {
            try
            {
                SqlCmd = new SqlCommand(vSql, SqlConn);
                SqlConn.Open();
                SqlCmd.ExecuteNonQuery();
                SqlConn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Execute Query", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                if (SqlConn.State == ConnectionState.Open) { SqlConn.Close(); }
            }
        }

        private DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(Sql_CnnStr))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                da.Fill(dt);
            }
            return dt;
        }

        public static ArrayList GetReaderArray(string vSql)
        {
            SqlCmd = new SqlCommand();
            ArrayList al = new ArrayList();
            SqlCmd = new SqlCommand(vSql, SqlConn);
            SqlConn.Open();
            dr = SqlCmd.ExecuteReader();
            while (dr.Read())
            {
                Object[] obj = new Object[dr.FieldCount];
                dr.GetValues(obj);
                al.Add(obj);
            }
            SqlConn.Close();
            return al;
        }

        
        public static void FillDgvCombo(DataGridViewComboBoxColumn vCB, string vValueMember, string vDisplayMember, string vSql)
        {
            try
            {
                DataTable dt = GetDataTable(vSql, fillOptions.normal);

                // Convert the ValueMember column to Int32 so it matches the Grid's Data Table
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

                // Set Member properties FIRST
                vCB.DisplayMember = vDisplayMember;
                vCB.ValueMember = vValueMember;

                // Set DataSource LAST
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
                vCB.DataSource = GetDataTable(vSql, fillOptions.normal);
                vCB.ValueMember = vValueMember;
                vCB.DisplayMember = vDisplayMember;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fill Data ComboBox", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static SqlDataReader GetReader(string strSQL)
        {
            try
            {
                if (SqlConn_Reader.State == ConnectionState.Open) { SqlConn_Reader.Close(); }

                SqlDataReader Reader;
                SqlCommand cmd = new SqlCommand();
                cmd = new SqlCommand(strSQL, SqlConn_Reader);
                SqlConn_Reader.Open();
                Reader = cmd.ExecuteReader();

                return Reader;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
                return null;
            }
            
        }

        public static bool AppendProcedure(string SPName, params Object[] SPParams)
        {
            try
            {
                SqlCmd = new SqlCommand();
                SqlCmd.Connection = SqlConn;
                SqlConn.Open();
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.CommandText = SPName;
                SqlCmd.CommandTimeout = 3600;

                //List<SqlParameter> par = new List<SqlParameter>();
                //for (int i = 0; i < SPParams.Length; i ++)
                //{
                //    SqlParameter parameter = new SqlParameter(SPParams[i].ToString(), SPParams[i + 1]);
                //    par.Add(parameter);
                //    //SqlCmd.Parameters.Add(parameter);
                //}

                //foreach (SqlParameter parameter in par)
                //    SqlCmd.Parameters.Add(parameter);

                //SqlCmd.ExecuteNonQuery();

                int i = 0;
                int vLen = 1;

                SqlDataReader sReader = GetReader("Select p.Name as ParameterName, t.Name as ParameterType, p.Max_Length as ParameterLength, p.Is_Output " +
                                    " From " + UtilitySystem.Sys_DBName + ".sys.parameters as p Join " + UtilitySystem.Sys_DBName + ".sys.types as t ON t.user_type_id = p.user_type_id " +
                                    " Where object_id = OBJECT_ID('" + SPName.Trim() + "')");
                while (sReader.Read())
                {
                    if (sReader["is_output"].ToString() == "True")
                    {
                        SqlParameter param = new SqlParameter(sReader["ParameterName"].ToString(), SPParams[i]);
                        param.Direction = ParameterDirection.InputOutput;
                        SqlCmd.Parameters.Add(param);
                        i++;
                    }
                    else
                    {
                        SqlCmd.Parameters.Add(new SqlParameter(sReader["ParameterName"].ToString(), SPParams[i]));
                        i++;
                    }
                }

                SqlCmd.ExecuteNonQuery();

                sReader.Close();

                SqlConn.Close();
            }
            catch (Exception ex)
            {
                vIsError = true;
                SqlConn.Close();
            }//catch

            return vIsError;
        }

        public static Object[] ReturnProcedure(string SPName, params Object[] SPParams)
        {
            try
            {
                SqlDataReader sReader;
                SqlCmd = new SqlCommand();
                SqlCmd.Connection = SqlConn;
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.CommandText = SPName.Trim();
                SqlCmd.CommandTimeout = 3600;

                int i = 0;
                int vLen = 1;

                sReader = GetReader("Select p.Name as ParameterName, t.Name as ParameterType, p.Max_Length as ParameterLength, p.Is_Output " +
                                    " From " + UtilitySystem.Sys_DBName + ".sys.parameters as p Join " + UtilitySystem.Sys_DBName + ".sys.types as t ON t.user_type_id = p.user_type_id " +
                                    " Where object_id = OBJECT_ID('" + SPName.Trim() + "')");
                while (sReader.Read())
                {
                    if (sReader["is_output"].ToString() == "True")
                    {
                        SqlParameter param = new SqlParameter(sReader["ParameterName"].ToString(), SPParams[i]);
                        param.Direction = ParameterDirection.InputOutput;
                        SqlCmd.Parameters.Add(param);
                        i++;
                    }
                    else
                    {
                        SqlCmd.Parameters.Add(new SqlParameter(sReader["ParameterName"].ToString(), SPParams[i]));
                        i++;
                    }
                }

                if (SqlConn.State == System.Data.ConnectionState.Open)
                    SqlConn.Close();

                SqlConn.Open();

                SqlCmd.ExecuteNonQuery();

                for (i = 0; i < SPParams.Length; i++)
                {
                    if (SqlCmd.Parameters[i].Direction == System.Data.ParameterDirection.Output || SqlCmd.Parameters[i].Direction == System.Data.ParameterDirection.InputOutput)
                    {
                        SPParams[i] = SqlCmd.Parameters[i].Value;
                    }
                }

                sReader.Close();

                SqlConn.Close();
            }
            catch (Exception ex)
            {
                vIsError = true;
                SqlConn.Close();
                MessageBox.Show(ex.Message);
            }

            return SPParams;
        }

        public static int New_DocID()
        {
            
            int nDocID = 1;

            using (SqlConnection conn = new SqlConnection(Sql_CnnStr))
            {
                conn.Open();

                string sql = @"
            UPDATE [dbo].[Sequence]
            SET [DocID] = ISNULL([DocID], 0) + 1
            OUTPUT INSERTED.[DocID]";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        nDocID = Convert.ToInt32(result);
                    }
                }
            }

            return nDocID;
        }
    }
}
