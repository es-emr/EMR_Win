using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace EMR_Win
{
    class UtilitySystem
    {
        public static string CnnStr;
        public static int vTID;
        public static int vClubID;
        public static int vTTypeID;
        public static int vGenderID;
        public static int vRoundID;
        public static int vUserID;
        public static string Sys_ImagePath;

        #region sys_Variables

        public static string _Msg_Title;
        public static string Msg_Title
        {
            get { return _Msg_Title; }
            set { _Msg_Title = value; }
        }

        public static string _Sys_Title;
        public static string Sys_Title
        {
            get { return _Sys_Title; }
            set { _Sys_Title = value; }
        }

        public static string _Sys_Short;
        public static string Sys_Short
        {
            get { return _Sys_Short; }
            set { _Sys_Short = value; }
        }

        public static string _LogoPath;
        public static string LogoPath
        {
            get { return _LogoPath; }
            set { _LogoPath = value; }
        }

        public static string _LogoPath2;
        public static string LogoPath2
        {
            get { return _LogoPath2; }
            set { _LogoPath2 = value; }
        }

        public static string _LogoPath3;
        public static string LogoPath3
        {
            get { return _LogoPath3; }
            set { _LogoPath3 = value; }
        }

        public static string _CurrentComputerName = SystemInformation.ComputerName;
        public static string CurrentComputerName
        {
            get { return _CurrentComputerName; }
            set { _CurrentComputerName = value; }
        }

        public static string _Sys_ServerName;
        public static string Sys_ServerName
        {
            get { return _Sys_ServerName; }
            set { _Sys_ServerName = value; }
        }

        public static string _Sys_DBName;
        public static string Sys_DBName
        {
            get { return _Sys_DBName; }
            set { _Sys_DBName = value; }
        }

        public static string _Sys_DateFormat;
        public static string Sys_DateFormat
        {
            get { return _Sys_DateFormat; }
            set { _Sys_DateFormat = value; }
        }

        public static int _Sys_UseDarkMode;
        public static int Sys_UseDarkMode
        {
            get { return _Sys_UseDarkMode; }
            set { _Sys_UseDarkMode = value; }
        }

        public static int _Sys_ThemeColor;
        public static int Sys_ThemeColor
        {
            get { return _Sys_ThemeColor; }
            set { _Sys_ThemeColor = value; }
        }

        public static int _Sys_DateFormat_Int;
        public static int Sys_DateFormat_Int
        {
            get { return _Sys_DateFormat_Int; }
            set { _Sys_DateFormat_Int = value; }
        }

        public static int _Sys_UserGroup;
        public static int Sys_UserGroup
        {
            get { return _Sys_UserGroup; }
            set { _Sys_UserGroup = value; }
        }

        public static int _Sys_Language;
        public static int Sys_Language
        {
            get { return _Sys_Language; }
            set { _Sys_Language = value; }
        }

        public static bool _Sys_ServerAct;
        public static bool Sys_ServerAct
        {
            get { return _Sys_ServerAct; }
            set { _Sys_ServerAct = value; }
        }

        public static int _Sys_Setting1;
        public static int Sys_Setting1
        {
            get { return _Sys_Setting1; }
            set { _Sys_Setting1 = value; }
        }

        public static int _Sys_Setting2;
        public static int Sys_Setting2
        {
            get { return _Sys_Setting2; }
            set { _Sys_Setting2 = value; }
        }

        public static int _Sys_Setting3;
        public static int Sys_Setting3
        {
            get { return _Sys_Setting3; }
            set { _Sys_Setting3 = value; }
        }

        public static int _Sys_LastUserID;
        public static int Sys_LastUserID
        {
            get { return _Sys_LastUserID; }
            set { _Sys_LastUserID = value; }
        }

        public static string _Sys_LastUserPWD;
        public static string Sys_LastUserPWD
        {
            get { return _Sys_LastUserPWD; }
            set { _Sys_LastUserPWD = value; }
        }

        public static int _Sys_LastDeptID;
        public static int Sys_LastDeptID
        {
            get { return _Sys_LastDeptID; }
            set { _Sys_LastDeptID = value; }
        }

        public static int _Sys_UserID;
        public static int Sys_UserID
        {
            get { return _Sys_UserID; }
            set { _Sys_UserID = value; }
        }

        public static int _Sys_DeptID;
        public static int Sys_DeptID
        {
            get { return _Sys_DeptID; }
            set { _Sys_DeptID = value; }
        }

        public static int _Sys_BranchID;
        public static int Sys_BranchID
        {
            get { return _Sys_BranchID; }
            set { _Sys_BranchID = value; }
        }

        public static int _Sys_DoctorID;
        public static int Sys_DoctorID
        {
            get { return _Sys_DoctorID; }
            set { _Sys_DoctorID = value; }
        }

        public static string _Sys_DoctorName;
        public static string Sys_DoctorName
        {
            get { return _Sys_DoctorName; }
            set { _Sys_DoctorName = value; }
        }

        public static int _Sys_PatientID;
        public static int Sys_PatientID
        {
            get { return _Sys_PatientID; }
            set { _Sys_PatientID = value; }
        }

        public static string _Sys_PatientName;
        public static string Sys_PatientName
        {
            get { return _Sys_PatientName; }
            set { _Sys_PatientName = value; }
        }

        public static int _Sys_ConsultID;
        public static int Sys_ConsultID
        {
            get { return _Sys_ConsultID; }
            set { _Sys_ConsultID = value; }
        }

        public static string _Sys_ConsultNo;
        public static string Sys_ConsultNo
        {
            get { return _Sys_ConsultNo; }
            set { _Sys_ConsultNo = value; }
        }

        public static int _Sys_CategoryID;
        public static int Sys_CategoryID
        {
            get { return _Sys_CategoryID; }
            set { _Sys_CategoryID = value; }
        }

        public static int _Sys_DocTypeID;
        public static int Sys_DocTypeID
        {
            get { return _Sys_DocTypeID; }
            set { _Sys_DocTypeID = value; }
        }

        public static int _Sys_DocID;
        public static int Sys_DocID
        {
            get { return _Sys_DocID; }
            set { _Sys_DocID = value; }
        }

        public static string _Sys_DocNo;
        public static string Sys_DocNo
        {
            get { return _Sys_DocNo; }
            set { _Sys_DocNo = value; }
        }

        public static int _Sys_PhotoID;
        public static int Sys_PhotoID
        {
            get { return _Sys_PhotoID; }
            set { _Sys_PhotoID = value; }
        }

        public static string _Sys_Description;
        public static string Sys_Description
        {
            get { return _Sys_Description; }
            set { _Sys_Description = value; }
        }

        public static string _Sys_UserName;
        public static string Sys_UserName
        {
            get { return _Sys_UserName; }
            set { _Sys_UserName = value; }
        }

        public static string _Sys_Date;
        public static string Sys_Date
        {
            get { return _Sys_Date; }
            set { _Sys_Date = value; }
        }

        public static string _LoginTime;
        public static string LoginTime
        {
            get { return _LoginTime; }
            set { _LoginTime = value; }
        }

        public static string _strReferencePath;
        public static string strReferencePath
        {
            get { return _strReferencePath; }
            set { _strReferencePath = value; }
        }

        public static int _Sys_SelectedValue;
        public static int Sys_SelectedValue
        {
            get { return _Sys_SelectedValue; }
            set { _Sys_SelectedValue = value; }
        }

        public static DateTime _Sys_StartDate;
        public static DateTime Sys_StartDate
        {
            get { return _Sys_StartDate; }
            set { _Sys_StartDate = value; }
        }

        public static DateTime _Sys_EndDate;
        public static DateTime Sys_EndDate
        {
            get { return _Sys_EndDate; }
            set { _Sys_EndDate = value; }
        }

        public static Int32 _Sys_ExtendCount;
        public static Int32 Sys_ExtendCount
        {
            get { return _Sys_ExtendCount; }
            set { _Sys_ExtendCount = value; }
        }

        public static bool _Sys_Registered;
        public static bool Sys_Registered
        {
            get { return _Sys_Registered; }
            set { _Sys_Registered = value; }
        }

        public static string _Sys_ProgPWD;
        public static string Sys_ProgPWD
        {
            get { return _Sys_ProgPWD; }
            set { _Sys_ProgPWD = value; }
        }

        public static string _Sys_ScanFolderPath;
        public static string Sys_ScanFolderPath
        {
            get { return _Sys_ScanFolderPath; }
            set { _Sys_ScanFolderPath = value; }
        }

        public static string _Sys_RecordingFolderPath;
        public static string Sys_RecordingFolderPath
        {
            get { return _Sys_RecordingFolderPath; }
            set { _Sys_RecordingFolderPath = value; }
        }

        public static bool _Sys_AutoLink_iCare;
        public static bool Sys_AutoLink_iCare
        {
            get { return _Sys_AutoLink_iCare; }
            set { _Sys_AutoLink_iCare = value; }
        }

        public static bool _Sys_AutoLink_HL7;
        public static bool Sys_AutoLink_HL7
        {
            get { return _Sys_AutoLink_HL7; }
            set { _Sys_AutoLink_HL7 = value; }
        }

        private static bool _ChkSkip;
        public static bool ChkSkip
        {
            get { return _ChkSkip; }
            set { _ChkSkip = value; }
        }

        private static Boolean _Sys_ChkEntry;
        public static Boolean Sys_ChkEntry
        {
            get { return _Sys_ChkEntry; }
            set { _Sys_ChkEntry = value; }
        }

        private static Int64 _Sys_SelectedPatientID;
        public static Int64 Sys_SelectedPatientID
        {
            get { return _Sys_SelectedPatientID; }
            set { _Sys_SelectedPatientID = value; }
        }

        private static String _Sys_SelectedRegNo;
        public static String Sys_SelectedRegNo
        {
            get { return _Sys_SelectedRegNo; }
            set { _Sys_SelectedRegNo = value; }
        }

        private static String _Sys_SelectedUPregNo;
        public static String Sys_SelectedUPregNo
        {
            get { return _Sys_SelectedUPregNo; }
            set { _Sys_SelectedUPregNo = value; }
        }

        private static Int64 _Sys_SelectedAdmissionID;
        public static Int64 Sys_SelectedAdmissionID
        {
            get { return _Sys_SelectedAdmissionID; }
            set { _Sys_SelectedAdmissionID = value; }
        }

        private static String _Sys_SelectedUCode;
        public static String Sys_SelectedUCode
        {
            get { return _Sys_SelectedUCode; }
            set { _Sys_SelectedUCode = value; }
        }

        private static Int32 _Sys_SelectedGenderID;
        public static Int32 Sys_SelectedGenderID
        {
            get { return _Sys_SelectedGenderID; }
            set { _Sys_SelectedGenderID = value; }
        }

        private static String _Sys_SelectedGender;
        public static String Sys_SelectedGender
        {
            get { return _Sys_SelectedGender; }
            set { _Sys_SelectedGender = value; }
        }

        private static Int64 _Sys_SelectedConsultID;
        public static Int64 Sys_SelectedConsultID
        {
            get { return _Sys_SelectedConsultID; }
            set { _Sys_SelectedConsultID = value; }
        }

        private static String _Sys_SelectedConsultNo;
        public static String Sys_SelectedConsultNo
        {
            get { return _Sys_SelectedConsultNo; }
            set { _Sys_SelectedConsultNo = value; }
        }

        private static string _Sys_SelectedText;
        public static string Sys_SelectedText
        {
            get { return _Sys_SelectedText; }
            set { _Sys_SelectedText = value; }
        }

        private static Int32 _Sys_SelectedID;
        public static Int32 Sys_SelectedID
        {
            get { return _Sys_SelectedID; }
            set { _Sys_SelectedID = value; }
        }

        private static Int32 _Sys_SelectedDocID;
        public static Int32 Sys_SelectedDocID
        {
            get { return _Sys_SelectedDocID; }
            set { _Sys_SelectedDocID = value; }
        }

        private static Int32 _Sys_SelectedDocTypeID;
        public static Int32 Sys_SelectedDocTypeID
        {
            get { return _Sys_SelectedDocTypeID; }
            set { _Sys_SelectedDocTypeID = value; }
        }

        private static Int32 _Sys_Top;
        public static Int32 Sys_Top
        {
            get { return _Sys_Top; }
            set { _Sys_Top = value; }
        }

        private static Int32 _Sys_Left;
        public static Int32 Sys_Left
        {
            get { return _Sys_Left; }
            set { _Sys_Left = value; }
        }

        private static Int32 _Sys_Bottom;
        public static Int32 Sys_Bottom
        {
            get { return _Sys_Bottom; }
            set { _Sys_Bottom = value; }
        }

        private static Int32 _Sys_Right;
        public static Int32 Sys_Right
        {
            get { return _Sys_Right; }
            set { _Sys_Right = value; }
        }

        #endregion

        #region Available_Setting

        public static bool _Setting_System;
        public static bool Setting_System
        {
            get { return _Setting_System; }
            set { _Setting_System = value; }
        }

        public static bool _Setting_User;
        public static bool Setting_User
        {
            get { return _Setting_User; }
            set { _Setting_User = value; }
        }

        public static bool _Setting_Branch;
        public static bool Setting_Branch
        {
            get { return _Setting_Branch; }
            set { _Setting_Branch = value; }
        }

        public static bool _Setting_Department;
        public static bool Setting_Department
        {
            get { return _Setting_Department; }
            set { _Setting_Department = value; }
        }

        public static bool _Setting_Person;
        public static bool Setting_Person
        {
            get { return _Setting_Person; }
            set { _Setting_Person = value; }
        }

        public static bool _Setting_Medicine;
        public static bool Setting_Medicine
        {
            get { return _Setting_Medicine; }
            set { _Setting_Medicine = value; }
        }

        public static bool _Setting_Chemical;
        public static bool Setting_Chemical
        {
            get { return _Setting_Chemical; }
            set { _Setting_Chemical = value; }
        }

        public static bool _Setting_Document_Category;
        public static bool Setting_Document_Category
        {
            get { return _Setting_Document_Category; }
            set { _Setting_Document_Category = value; }
        }

        public static bool _Setting_Disease;
        public static bool Setting_Disease
        {
            get { return _Setting_Disease; }
            set { _Setting_Disease = value; }
        }

        public static bool _Setting_Allergy;
        public static bool Setting_Allergy
        {
            get { return _Setting_Allergy; }
            set { _Setting_Allergy = value; }
        }

        public static bool _Setting_Infection;
        public static bool Setting_Infection
        {
            get { return _Setting_Infection; }
            set { _Setting_Infection = value; }
        }

        public static bool _Setting_ICD_Code;
        public static bool Setting_ICD_Code
        {
            get { return _Setting_ICD_Code; }
            set { _Setting_ICD_Code = value; }
        }

        public static bool _Setting_Lab_Test_Code;
        public static bool Setting_Lab_Test_Code
        {
            get { return _Setting_Lab_Test_Code; }
            set { _Setting_Lab_Test_Code = value; }
        }

        public static bool _Setting_Lab_Test_Result_Code;
        public static bool Setting_Lab_Test_Result_Code
        {
            get { return _Setting_Lab_Test_Result_Code; }
            set { _Setting_Lab_Test_Result_Code = value; }
        }

        public static bool _Setting_Procedure;
        public static bool Setting_Procedure
        {
            get { return _Setting_Procedure; }
            set { _Setting_Procedure = value; }
        }

        public static bool _Setting_Procedure_Label;
        public static bool Setting_Procedure_Label
        {
            get { return _Setting_Procedure_Label; }
            set { _Setting_Procedure_Label = value; }
        }

        public static bool _Setting_Oesophagus_Type;
        public static bool Setting_Oesophagus_Type
        {
            get { return _Setting_Oesophagus_Type; }
            set { _Setting_Oesophagus_Type = value; }
        }

        public static bool _Setting_Duodenum_Type;
        public static bool Setting_Duodenum_Type
        {
            get { return _Setting_Duodenum_Type; }
            set { _Setting_Duodenum_Type = value; }
        }

        public static bool _Setting_Stomach_Type;
        public static bool Setting_Stomach_Type
        {
            get { return _Setting_Stomach_Type; }
            set { _Setting_Stomach_Type = value; }
        }

        public static bool _Setting_Therapeutic_Procedure;
        public static bool Setting_Therapeutic_Procedure
        {
            get { return _Setting_Therapeutic_Procedure; }
            set { _Setting_Therapeutic_Procedure = value; }
        }

        public static bool _Setting_Suggest;
        public static bool Setting_Suggest
        {
            get { return _Setting_Suggest; }
            set { _Setting_Suggest = value; }
        }

        public static bool _Setting_Village;
        public static bool Setting_Village
        {
            get { return _Setting_Village; }
            set { _Setting_Village = value; }
        }

        public static bool _Setting_Township;
        public static bool Setting_Township
        {
            get { return _Setting_Township; }
            set { _Setting_Township = value; }
        }

        public static bool _Setting_City;
        public static bool Setting_City
        {
            get { return _Setting_City; }
            set { _Setting_City = value; }
        }

        public static bool _Setting_State_Division;
        public static bool Setting_State_Division
        {
            get { return _Setting_State_Division; }
            set { _Setting_State_Division = value; }
        }

        public static bool _Setting_Nation;
        public static bool Setting_Nation
        {
            get { return _Setting_Nation; }
            set { _Setting_Nation = value; }
        }

        public static bool _Setting_Brand;
        public static bool Setting_Brand
        {
            get { return _Setting_Brand; }
            set { _Setting_Brand = value; }
        }

        public static bool _Setting_Generic;
        public static bool Setting_Generic
        {
            get { return _Setting_Generic; }
            set { _Setting_Generic = value; }
        }

        public static bool _Setting_Medicine_Type;
        public static bool Setting_Medicine_Type
        {
            get { return _Setting_Medicine_Type; }
            set { _Setting_Medicine_Type = value; }
        }

        public static bool _Setting_Doctor_Initial;
        public static bool Setting_Doctor_Initial
        {
            get { return _Setting_Doctor_Initial; }
            set { _Setting_Doctor_Initial = value; }
        }

        public static bool _Setting_Doctor_Special;
        public static bool Setting_Doctor_Special
        {
            get { return _Setting_Doctor_Special; }
            set { _Setting_Doctor_Special = value; }
        }

        #endregion

        public static bool StartUp()
        {
            bool vResult = false;
            try
            {
                string vUsrName, vPwd, vDbName, vSvrName;
                int vClubID;
                
                if (File.Exists("System.DB") == true)
                {
                    StreamReader strReader = new StreamReader("System.DB");
                    string strRecord = strReader.ReadLine();
                    string[] strArray = strRecord.Split(',');
                    vUsrName = strArray[0];
                    vPwd = strArray[1];
                    vDbName = strArray[2];
                    vSvrName = strArray[3];
                    vClubID = strArray[4] != "" ? Convert.ToInt32(strArray[4]) : 1;
                    Sys_DeptID = vClubID;
                    Sys_UseDarkMode = strArray[5] != "" ? Convert.ToInt32(strArray[5]) : 0;
                    Sys_ThemeColor = strArray[6] != "" ? Convert.ToInt32(strArray[6]) : 0;
                    
                    strReader.Close();

                    CnnStr = @"Data Source=" + vSvrName + ";Initial Catalog=" + vDbName + ";Persist Security Info=True;User ID=" + vUsrName + ";Password=" + vPwd + ";";

                    UtilitySql.SqlConn = new SqlConnection(CnnStr);

                    UtilitySql.SqlConn.Open();
                    UtilitySql.SqlConn.Close();
                    vResult = true;

                }
               
                return vResult;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return vResult;
            }
        }

        public static void Set_Default_Value()
        {
            Msg_Title = "EMR";
            Sys_Title = "EMR v2";
            LogoPath = Application.StartupPath + "\\Images\\Default_Logo.png";
            CurrentComputerName = SystemInformation.ComputerName;

            Sys_DateFormat_Int = 1;
            Sys_UserGroup = 1;

            UtilitySql.Oledb_CnnStr = System.Configuration.ConfigurationManager.ConnectionStrings["EMR_Win.Properties.Settings.Oledb_Con"].ConnectionString;
            UtilitySql.Sql_CnnStr = System.Configuration.ConfigurationManager.ConnectionStrings["EMR_Win.Properties.Settings.Sql_Con"].ConnectionString;

            UtilitySql.OleDBConn = new OleDbConnection(UtilitySql.Oledb_CnnStr);
            UtilitySql.SqlConn = new SqlConnection(UtilitySql.Sql_CnnStr);
            UtilitySql.SqlConn_Reader = new SqlConnection(UtilitySql.Sql_CnnStr);

            string vUsrID, vPwd;
            if (File.Exists(Application.StartupPath + "\\User.DB") == true)
            {
                StreamReader strReader = new StreamReader("User.DB");
                string strRecord = strReader.ReadLine();
                string[] strArray = strRecord.Split(',');
                vUsrID = strArray[0];
                if (strArray.Count() > 1)
                {
                    vPwd = strArray[1];
                    Sys_LastUserPWD = vPwd;
                }

                if (vUsrID != "")
                {
                    Sys_LastUserID = Convert.ToInt32(vUsrID);
                }
                else
                {
                    Sys_LastUserID = 0;
                }

                if (strArray.Count() > 2)
                {
                    Sys_DeptID = strArray[2] != "" ? Convert.ToInt32(strArray[2]) : 1;
                }
                else
                {
                    Sys_DeptID = 1;
                }

                Sys_LastDeptID = Sys_DeptID;

                if (strArray.Count() > 3)
                {
                    Sys_UseDarkMode = strArray[3] != "" ? Convert.ToInt32(strArray[3]) : 0;
                }
                else
                {
                    Sys_UseDarkMode = 0;
                }

                if (strArray.Count() > 4)
                {
                    Sys_ThemeColor = strArray[4] != "" ? Convert.ToInt32(strArray[4]) : 0;
                }
                else
                {
                    Sys_ThemeColor = 0;
                }

                strReader.Close();
            }
            else
            {
                Sys_LastUserID = 0;
            }

            //Sys_ImagePath = UtilitySql.fExecSql("Select ScanFolderPath From System_Setting");
            Sys_ImagePath = Application.StartupPath + @"\Images";
            Sys_Language = Convert.ToInt32(UtilitySql.fExecSql("select isnull(Language,0) from System_Setting"));
            //Sys_Setting1 = Convert.ToInt32(UtilitySql.fExecSql("select isnull(Setting1,0) from System_Setting"));
            //Sys_Setting2 = Convert.ToInt32(UtilitySql.fExecSql("select isnull(Setting2,0) from System_Setting"));
            //Sys_Setting3 = Convert.ToInt32(UtilitySql.fExecSql("select isnull(Setting3,0) from System_Setting"));

            string strSvrAct = UtilitySql.fExecSql("select isnull(Registered,'') from System_Setting");
            string strSvr = UtilitySql.GetServerNameFromConnectionString();
            Sys_ServerName = strSvr;

            if (strSvr.ToUpper() == strSvrAct.ToUpper())
            {
                Sys_ServerAct = true;
            }
            else
            {
                Sys_ServerAct = false;
            }

            string strDB = UtilitySql.GetDBNameFromConnectionString();
            Sys_DBName = strDB;

            Sys_DeptID = 1;
            Sys_BranchID = 1;

            Sys_PatientID = 0;
            Sys_PatientName = "";
            Sys_ConsultID = 0;
            Sys_ConsultNo = "";
            Sys_CategoryID = 0;
            Sys_DocTypeID = 0;
            Sys_DocID = 0;
            Sys_DocNo = "";
            Sys_PhotoID = 0;
            Sys_Description = "";

            Sys_Short = UtilitySql.fExecSql("select OrgShort from System_Setting");

            string strImgName = "ESLogo.png";

            if (UtilitySystem.Sys_Short == "DEMO")
            {
                strImgName = "ESLogo.png";
            }
            else
            {
                strImgName = UtilitySystem.Sys_Short + "_Logo.png";
            }

            LogoPath = Application.StartupPath + "\\Images\\Logos\\" + strImgName;

            string strTmp = UtilitySql.fExecSql("Select StartDate From System_Setting");
            Sys_StartDate = string.IsNullOrEmpty(strTmp) ? DateTime.Today : Convert.ToDateTime(strTmp);
            strTmp = UtilitySql.fExecSql("Select EndDate From System_Setting");
            Sys_EndDate = string.IsNullOrEmpty(strTmp) ? DateTime.Today : Convert.ToDateTime(strTmp);
            strTmp = UtilitySql.fExecSql("Select ExtendCount From System_Setting");
            Sys_ExtendCount = string.IsNullOrEmpty(strTmp) ? 0 : Convert.ToInt32(strTmp);
            strTmp = UtilitySql.fExecSql("Select Registered From System_Setting");
            Sys_Registered = string.IsNullOrEmpty(strTmp) ? false : Convert.ToBoolean(strTmp);
            strTmp = UtilitySql.fExecSql("Select ProgrammerPWD From System_Setting");
            Sys_ProgPWD = string.IsNullOrEmpty(strTmp) ? "KK" : Convert.ToString(strTmp);
            strTmp = UtilitySql.fExecSql("Select ScanFolderPath From System_Setting");
            Sys_ScanFolderPath = string.IsNullOrEmpty(strTmp) ? Application.StartupPath + "\\Images\\ScannedImages\\" : Convert.ToString(strTmp);
            strTmp = UtilitySql.fExecSql("Select RecordingFolderPath From System_Setting");
            Sys_RecordingFolderPath = string.IsNullOrEmpty(strTmp) ? Application.StartupPath + "\\Recordings\\" : Convert.ToString(strTmp);
            strTmp = UtilitySql.fExecSql("Select AutoLinkiCare From System_Setting");
            Sys_AutoLink_iCare = string.IsNullOrEmpty(strTmp) ? false : Convert.ToBoolean(strTmp);
            strTmp = UtilitySql.fExecSql("Select AutoLinkHL7 From System_Setting");
            Sys_AutoLink_HL7 = string.IsNullOrEmpty(strTmp) ? false : Convert.ToBoolean(strTmp);
        }

        public static bool Registration_Check()
        {
            bool vResult = false;
            try
            {
                string vComputerName, vKey, vKey2;

                if (File.Exists("C:\\Windows\\System\\Sys.DB") == true)
                {
                    StreamReader strReader = new StreamReader("Sys.DB");
                    string strRecord = strReader.ReadLine();
                    strReader.Close();

                    string[] strArray = strRecord.Split(',');
                    vComputerName = strArray[0];
                    vKey = strArray[1];

                    //vKey2 = UtilitySql.fExecSql("Select LicenseKey From System");

                    //if ((vComputerName == CurrentComputerName) || (vKey != ""))
                    //{
                    //    vResult = true;
                    //}
                    //else
                    //{
                    //    vResult = false;
                    //}

                    bool chkErr = false;
                    string ErrMsg = "", strDueDate = "", strShortName = "";
                    DateTime dtDueDate;

                    string vCompany_Short = UtilitySql.fExecSql("Select ShortName From Golf_Club");
                    string strLicense = UtilitySql.fExecSql("Select LicenseKey From [System]");
                    string strTmp = UtilitySql.fExecSql("select dbo.Web_Decrypt_Text('Os|0}', dbo.Generate_From_License_Key('" + strLicense + "'))");
                    if (strTmp.Length < 11)
                    {
                        ErrMsg = "Illegal license found! Pls, contact your administrator!";
                        chkErr = true;
                    }
                    else
                    {
                        strDueDate = strTmp.Substring(strTmp.Length - 6, 6);
                        strShortName = strTmp.Substring(0, strTmp.Length - 9);

                        if (vCompany_Short != strShortName)
                        {
                            ErrMsg = "Illegal license found! Pls, contact your administrator!";
                            chkErr = true;
                        }

                        dtDueDate = Convert.ToDateTime(strDueDate.Substring(0, 2) + "-" + UtilitySql.fExecSql("Select Left(Month_Name,3) From Month_Day Where Month_ID = " + strDueDate.Substring(2, 2)) + "-20" + strDueDate.Substring(4, 2));

                        if (Convert.ToDateTime(UtilitySql.fExecSql("Select convert(char(11),getdate(),13)")) > dtDueDate)
                        {
                            ErrMsg = "Software License period is expired! Pls, contact your administrator!!";
                            chkErr = true;
                        }
                    }
                    vResult = !chkErr;

                }
                else
                {
                    //UtilitySql.Sql_CnnStr = Properties.Settings.Default.Sql_ServerConnection.ToString();
                    //UtilitySql.OleDBCnnStr = Properties.Settings.Default.Sql_ServerConnection.ToString();

                    //UtilitySql.cnn = new SqlConnection(Properties.Settings.Default.Sql_ServerConnection);
                    //UtilitySql.OleDBConn = new OleDbConnection(Properties.Settings.Default.OleDb_ServerConnection);
                    //UtilitySql.conUser = new SqlConnection(Properties.Settings.Default.Sql_ServerConnection);
                    //UtilitySql.cnn.Open();
                    vResult = false;
                }
                return vResult;
                //this.Hide();
                //Form frm = new User_LogIn();
                //frm.Show();
            }
            catch
            {
                //this.Hide();
                //Form frm = new Server_Db_Name();
                //frm.ShowDialog();
                return vResult;
            }
        }

        public static DateTime Get_StartDate(int iMonth, int iYear)
        {
            return new DateTime(iYear, iMonth, 1);
        }

        public static DateTime Get_EndDate(int iMonth, int iYear)
        {
            return new DateTime(iYear, iMonth, DateTime.DaysInMonth(iYear, iMonth));
        }

        public static int GetID()
        {
            int vID;
            vID = Convert.ToInt32(UtilitySql.fExecSql("Select ISNULL(TranID, 0) From SystemID"));
            if (vID == 0)
            {
                UtilitySql.ExecSql("Update SystemID Set TranID = TranID + 1");
                vID = 1;
            }
            else
            {
                UtilitySql.ExecSql("Update SystemID Set TranID = TranID + 1");
            }
            return vID;
        }

        public static string GetSvrNameFromFile()
        {
            string vSvrName = "";
            try
            {
                if (File.Exists("Sys.DB") == true)
                {
                    StreamReader strReader = new StreamReader("Sys.DB");
                    string strRecord = strReader.ReadLine();
                    string[] strArray = strRecord.Split(',');
                    vSvrName = strArray[3];
                }

                return vSvrName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return vSvrName;
            }
        }

        public static string GetPhotoFilePath()
        {
            string SvrName, CurName, vPhotoFilePath;

            SvrName = GetSvrNameFromFile();
            CurName = CurrentComputerName;

            if (SvrName.ToUpper() != CurName.ToUpper())
            {
                vPhotoFilePath = @"\\" + SvrName + @"\d$\Photo\";
            }
            else
            {
                vPhotoFilePath = @"D:\Photo\";
            }

            return vPhotoFilePath;
        }

        public static string ServerName()
        {
            string SvrName;
            //int SIndex, EIndex;
            //SvrName = ConfigurationManager.ConnectionStrings["SqlServerConnection"].ConnectionString.ToString();
            //SIndex = SvrName.IndexOf("=");
            //EIndex = SvrName.IndexOf(";");
            //SvrName = SvrName.Substring(SIndex + 1, EIndex - SIndex - 1);
            SvrName = "";
            if (File.Exists("System.DB"))
            {
                StreamReader strRead = new StreamReader("System.DB");
                string strRecord = strRead.ReadLine();
                String[] strArray = strRecord.Split(',');
                SvrName = strArray[3];
                strRead.Close();
            }
            return SvrName;
        }

        public static string ServerMachineName()
        {
            int nStart = 0, nEnd1 = 0, nEnd2 = 0, nEnd3 = 0;
            string cServerName;

            nStart = Convert.ToInt32(UtilitySql.fExecSql("Select dbo.Get_InStr_1('" + UtilitySql.Sql_CnnStr + "', 'Data Source=')"));
            nEnd1 = Convert.ToInt32(UtilitySql.fExecSql("Select dbo.Get_InStr_2(" + nStart + ", '" + UtilitySql.Sql_CnnStr + "', ';')"));
            nEnd2 = Convert.ToInt32(UtilitySql.fExecSql("Select dbo.Get_InStr_2(" + (nEnd1 + 1) + ", '" + UtilitySql.Sql_CnnStr + "', ';')"));

            //nStart = UtilitySql.Sql_CnnStr.IndexOf("Data Source=");
            //nEnd1 = UtilitySql.Sql_CnnStr.Substring(nStart).IndexOf(@"\Data");
            //nEnd2 = UtilitySql.Sql_CnnStr.IndexOf(@"\");

            if (nEnd2 < nEnd1)
            {
                nEnd1 = nEnd2;
            }

            if (nEnd1 > 0)
            {
                nEnd3 = nEnd1 - (nStart + 16);
            }
            else
            {
                nEnd3 = 500;
            }

            //cServerName = UtilitySql.Sql_CnnStr.Substring(nStart + 12, nEnd1 - 12);

            cServerName = UtilitySql.fExecSql("Select dbo.Get_Mid('" + UtilitySql.Sql_CnnStr + "', " + (nStart + 12) + ", " + nEnd3 + ")");
            return cServerName;

        }

        public static string DatabaseName()
        {
            int nStart = 0, nEnd1 = 0, nEnd2 = 0, nEnd3 = 0;
            string cDBName = "";

            nStart = Convert.ToInt32(UtilitySql.fExecSql("Select dbo.Get_InStr_1('" + UtilitySql.Sql_CnnStr + "', 'Initial Catalog=')"));
            nEnd1 = Convert.ToInt32(UtilitySql.fExecSql("Select dbo.Get_InStr_2(" + nStart + ", '" + UtilitySql.Sql_CnnStr + "', ';')"));
            nEnd2 = Convert.ToInt32(UtilitySql.fExecSql("Select dbo.Get_InStr_2(" + (nEnd1 + 1) + ", '" + UtilitySql.Sql_CnnStr + "', ';')"));

            //nStart = UtilitySql.Sql_CnnStr.IndexOf(@"\Data\");
            //nEnd1 = UtilitySql.Sql_CnnStr.Substring(nStart).IndexOf(@";");
            //nEnd2 = UtilitySql.Sql_CnnStr.IndexOf(@"\");

            if (nEnd2 < nEnd1)
            {
                nEnd1 = nEnd2;
            }

            if (nEnd1 > 0)
            {
                nEnd3 = nEnd1 - (nStart + 16);
            }
            else
            {
                nEnd3 = 500;
            }

            //cDBName = UtilitySql.Sql_CnnStr.Substring(nStart + 6, nEnd1 -6);

            cDBName = UtilitySql.fExecSql("Select dbo.Get_Mid('" + UtilitySql.Sql_CnnStr + "', " + (nStart + 16) + ", " + nEnd3 + ")");
            return cDBName;

        }

        public static byte[] ImageToByteArray(Image image)
        {
            using (Bitmap bmp = new Bitmap(image))
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        public static string ShowInputBox(Form frmCalling, string title, string promptText, string defaultValue = "")
        {
            using (Form inputForm = new Form())
            {
                inputForm.Width = 420;
                inputForm.Height = 170;
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.Text = title;
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.MinimizeBox = false;
                inputForm.MaximizeBox = false;
                inputForm.Font = new Font("Pyidaungsu", 11.25F, FontStyle.Bold);

                Label lblPrompt = new Label()
                {
                    Left = 15,
                    Top = 15,
                    Width = 370,
                    Text = promptText,
                    Font = new Font("Pyidaungsu", 11.25F, FontStyle.Regular),
                };

                TextBox txtInput = new TextBox()
                {
                    Left = 15,
                    Top = 45,
                    Width = 370,
                    Text = defaultValue,
                    Font = new Font("Pyidaungsu", 11.25F, FontStyle.Regular),
                };

                Button btnOk = new Button()
                {
                    Text = "OK",
                    Left = 225,
                    Width = 75,
                    Height = 34,
                    Top = 88,
                    DialogResult = DialogResult.OK,
                    Font = new Font("Pyidaungsu", 11.25F, FontStyle.Bold),
                };

                Button btnCancel = new Button()
                {
                    Text = "Cancel",
                    Left = 310,
                    Width = 75,
                    Height = 34,
                    Top = 88,
                    DialogResult = DialogResult.Cancel,
                    Font = new Font("Pyidaungsu", 11.25F, FontStyle.Bold),
                };

                inputForm.Controls.Add(lblPrompt);
                inputForm.Controls.Add(txtInput);
                inputForm.Controls.Add(btnOk);
                inputForm.Controls.Add(btnCancel);

                inputForm.AcceptButton = btnOk;
                inputForm.CancelButton = btnCancel;

                return inputForm.ShowDialog(frmCalling) == DialogResult.OK ? txtInput.Text : null;
            }
        }

    }
}
