using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Batch
{
    public class BatchController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        DataTable dt = new DataTable();

        public void CreateBatchFile(string moduleCode, int headerID,
            string basePath, string filePath, string fileName)
        {
            if (string.IsNullOrEmpty(basePath))
                basePath = new Utility().GetConfigValue("NetworkPath");
            //basePath = ConfigurationManager.AppSettings["NetworkPath"].ToString();

            var isTrans = true;
            try
            {
                db.OpenConnection(ref conn, isTrans);

                var list = GetBatchFileContents(moduleCode, headerID, true);
                if (list.Count > 0)
                {
                    //var credentials = new NetworkCredential(@"daikin\lrosandy", "Aircon123");
                    var credentials = new Utility().GetNetworkCredential();
                    using (new ConnectToSharedFolder(basePath, credentials))
                    {
                        var formNo = list[0].BatchFile.Split('\t', ';')[0];
                        var targetPath = Path.Combine(basePath, filePath);
                        var targetFile = Path.Combine(targetPath, fileName + ".txt");

                        SaveBatchFileHistory(moduleCode, headerID, formNo, targetFile, true);

                        #region Create Batch File
                        Directory.CreateDirectory(targetPath);
                        using (TextWriter tw = new StreamWriter(targetFile))
                            foreach (var row in list)
                                tw.WriteLine(row.BatchFile);
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                isTrans = false;
                throw ex;
            }
            finally
            {
                db.CloseConnection(ref conn, isTrans);
            }

        }

        public void GenerateTxtFile(string Message, string SAPFolderID, string FileName)
        {
            dt = new DataTable();
            try
            {
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");

                    string filepath = folder + @"\" + FileName + ".txt";
                    if (!File.Exists(filepath))
                    {
                        var credentials = new Utility().GetNetworkCredential();
                        using (new ConnectToSharedFolder(folder, credentials))
                        {
                            using (StreamWriter sw = File.CreateText(filepath))
                            {
                                sw.WriteLine(Message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }


        public DataTable GetFolderLocation(string ID)
        {
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_mastersapfolderlocation_getbyid";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "id", ID);
                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return dt;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public DataTable GetProcBranch(string SAPFolderID, int headerID)
        {
            DataTable dtx = new DataTable();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_Utility_GetProcBranch";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "SAPFolderID", SAPFolderID);
                db.AddInParameter(db.cmd, "Header_ID", headerID);
                reader = db.cmd.ExecuteReader();
                dtx.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return dtx;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void CreateBatchFileDynamic(string SP_Name, string SAPFolderID, int headerID, string fileName)
        {
            var isTrans = true;

            try
            {
                dt = new DataTable();
                dt = GetFolderLocation(SAPFolderID);

                foreach (DataRow r in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(r, "Module_Code");
                    string PathLocation = Utility.GetStringValue(r, "Path_Location");
                    DataTable dtInfo = GetProcBranch(SAPFolderID, headerID);

                    //For List Non Commercials Only
                    foreach (DataRow row in dtInfo.Rows)
                    {
                        if (!string.IsNullOrEmpty(Utility.GetStringValue(row, "BranchCode")))
                        {
                            PathLocation += @"\" + Utility.GetStringValue(row, "BranchCode") + @"\" + Utility.GetStringValue(row, "ProcDept");
                        }
                    }
                    //---------------------------------------



                    db.OpenConnection(ref conn, isTrans);

                    var list = GetBatchFileContents(SP_Name, moduleCode, headerID, true);
                    if (list.Count > 0)
                    {
                        //var credentials = new NetworkCredential(@"daikin\lrosandy", "Aircon123");
                        var credentials = new Utility().GetNetworkCredential();
                        using (new ConnectToSharedFolder(PathLocation, credentials))
                        {
                            var formNo = list[0].BatchFile.Split('\t', ';')[0];
                            var targetPath = PathLocation;
                            var targetFile = Path.Combine(targetPath, fileName + ".txt");

                            SaveBatchFileHistory(moduleCode, headerID, formNo, targetFile, true);

                            #region Create Batch File
                            Directory.CreateDirectory(targetPath);
                            using (TextWriter tw = new StreamWriter(targetFile))
                                foreach (var row in list)
                                    tw.WriteLine(row.BatchFile);
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isTrans = false;
                throw ex;
            }
            finally
            {
                db.CloseConnection(ref conn, isTrans);
            }
        }

        //Create Batch File New
        public void CreateBatchFile(string SAPFolderID, int headerID, string fileName)
        {

            var isTrans = true;
            try
            {
                dt = new DataTable();
                dt = GetFolderLocation(SAPFolderID);

                foreach (DataRow r in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(r, "Module_Code");
                    string PathLocation = Utility.GetStringValue(r, "Path_Location");
                    DataTable dtInfo = GetProcBranch(SAPFolderID, headerID);

                    //For List Non Commercials Only
                    foreach (DataRow row in dtInfo.Rows)
                    {
                        if (!string.IsNullOrEmpty(Utility.GetStringValue(row, "BranchCode")))
                        {
                            PathLocation += @"\" + Utility.GetStringValue(row, "BranchCode") + @"\" + Utility.GetStringValue(row, "ProcDept");
                        }
                    }
                    //---------------------------------------



                    db.OpenConnection(ref conn, isTrans);

                    var list = GetBatchFileContents(moduleCode, headerID, true);
                    if (list.Count > 0)
                    {
                        //var credentials = new NetworkCredential(@"daikin\lrosandy", "Aircon123");
                        var credentials = new Utility().GetNetworkCredential();
                        using (new ConnectToSharedFolder(PathLocation, credentials))
                        {
                            var formNo = list[0].BatchFile.Split('\t', ';')[0];
                            var targetPath = PathLocation;
                            var targetFile = Path.Combine(targetPath, fileName + ".txt");

                            SaveBatchFileHistory(moduleCode, headerID, formNo, targetFile, true);

                            #region Create Batch File
                            Directory.CreateDirectory(targetPath);
                            using (TextWriter tw = new StreamWriter(targetFile))
                                foreach (var row in list)
                                    tw.WriteLine(row.BatchFile);
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isTrans = false;
                throw ex;
            }
            finally
            {
                db.CloseConnection(ref conn, isTrans);
            }

        }

        //Create Batch File With No = affiliate not claim ada jurnal 1 dan 2
        public void CreateBatchFileWithNo(string SAPFolderID, int headerID, string fileName, int no)
        {

            var isTrans = true;
            try
            {
                dt = new DataTable();
                dt = GetFolderLocation(SAPFolderID);

                foreach (DataRow r in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(r, "Module_Code");
                    string PathLocation = Utility.GetStringValue(r, "Path_Location");
                    DataTable dtInfo = GetProcBranch(SAPFolderID, headerID);

                    //For List Non Commercials Only
                    foreach (DataRow row in dtInfo.Rows)
                    {
                        if (!string.IsNullOrEmpty(Utility.GetStringValue(row, "BranchCode")))
                        {
                            PathLocation += @"\" + Utility.GetStringValue(row, "BranchCode") + @"\" + Utility.GetStringValue(row, "ProcDept");
                        }
                    }
                    //---------------------------------------



                    db.OpenConnection(ref conn, isTrans);

                    var list = GetBatchFileContentsWithNo(moduleCode, headerID, no, true);
                    if (list.Count > 0)
                    {
                        //var credentials = new NetworkCredential(@"daikin\lrosandy", "Aircon123");
                        var credentials = new Utility().GetNetworkCredential();
                        using (new ConnectToSharedFolder(PathLocation, credentials))
                        {
                            var formNo = list[0].BatchFile.Split('\t', ';')[0];
                            var targetPath = PathLocation;
                            var targetFile = Path.Combine(targetPath, fileName + ".txt");

                            SaveBatchFileHistory(moduleCode, headerID, formNo, targetFile, true);

                            #region Create Batch File
                            Directory.CreateDirectory(targetPath);
                            using (TextWriter tw = new StreamWriter(targetFile))
                                foreach (var row in list)
                                    tw.WriteLine(row.BatchFile);
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isTrans = false;
                throw ex;
            }
            finally
            {
                db.CloseConnection(ref conn, isTrans);
            }

        }

        public List<BatchModel> GetBatchFileContents(string SP_Name, string moduleCode, int headerID, bool isOpen = false)
        {
            dt = new DataTable();
            try
            {
                if (!isOpen)
                    db.OpenConnection(ref conn);

                db.cmd.CommandText = SP_Name;
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Module_Code", moduleCode);
                db.AddInParameter(db.cmd, "Header_ID", headerID);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);

                return Utility.ConvertDataTableToList<BatchModel>(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (!isOpen)
                    db.CloseConnection(ref conn);
            }
        }

        public List<BatchModel> GetBatchFileContents(string moduleCode, int headerID, bool isOpen = false)
        {
            dt = new DataTable();
            try
            {
                if (!isOpen)
                    db.OpenConnection(ref conn);

                //db.cmd.CommandText = "usp_Utility_CreateBatchFile";
                db.cmd.CommandText = "SAP.[usp_Utility_CreateBatchFile]";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Module_Code", moduleCode);
                db.AddInParameter(db.cmd, "Header_ID", headerID);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);

                return Utility.ConvertDataTableToList<BatchModel>(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (!isOpen)
                    db.CloseConnection(ref conn);
            }
        }


        public List<BatchModel> GetBatchFileContentsWithNo(string moduleCode, int headerID, int no, bool isOpen = false)
        {
            dt = new DataTable();
            try
            {
                if (!isOpen)
                    db.OpenConnection(ref conn);

                //db.cmd.CommandText = "usp_Utility_CreateBatchFile";
                db.cmd.CommandText = "SAP.[usp_Utility_CreateBatchFile]";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Module_Code", moduleCode);
                db.AddInParameter(db.cmd, "Header_ID", headerID);
                db.AddInParameter(db.cmd, "No", no);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);

                return Utility.ConvertDataTableToList<BatchModel>(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (!isOpen)
                    db.CloseConnection(ref conn);
            }
        }

        public void SaveBatchFileHistory(string moduleCode, int headerID, string formNo, string targetFile, bool isOpen = false)
        {
            var isTrans = true;
            try
            {
                if (!isOpen)
                    db.OpenConnection(ref conn, isTrans);
                db.cmd.CommandText = "usp_BatchFileHistory_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Module_Code", moduleCode);
                db.AddInParameter(db.cmd, "Header_ID", headerID);
                db.AddInParameter(db.cmd, "Form_No", formNo);
                db.AddInParameter(db.cmd, "Generated_File_Path", targetFile);

                db.cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                isTrans = false;
                throw ex;
            }
            finally
            {
                if (!isOpen)
                    db.CloseConnection(ref conn, isTrans);
            }
        }
    }
}
