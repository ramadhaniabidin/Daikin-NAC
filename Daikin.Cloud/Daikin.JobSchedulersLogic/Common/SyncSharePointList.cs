using Daikin.JobSchedulersLogic.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Common
{
    #region Model
    public class MaterialAnaPlanModel
    {
        public int ID { get; set; }
        public string Material_Code { get; set; }
        public string Material_Description { get; set; }
        public string GL { get; set; }
        public string GL_Description { get; set; }
        public string Combine { get; set; }
    }
    #endregion
    public class SyncSharePointList
    {
        DataTable dt = new DataTable();
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        public void MaterialAnaPlan(string SiteUrl)
        {
            try
            {
                SPSecurity.RunWithElevatedPrivileges(delegate ()
                {
                    SPSite oSPsite = new SPSite(SiteUrl);
                    SPUserToken systemToken = oSPsite.SystemAccount.UserToken;
                    SPWeb oSPWeb = oSPsite.OpenWeb();
                    SPList list = oSPWeb.Lists["Material SGA"];
                    SPListItemCollection items = list.Items;
                    dt = new DataTable();
                    dt = items.GetDataTable();
                });
                foreach (DataRow row in dt.Rows)
                {
                    db.OpenConnection(ref conn);
                    db.cmd.CommandText = "dbo.usp_MasterMaterialAnaplan_SaveUpdate";
                    db.cmd.CommandType = CommandType.StoredProcedure;
                    db.cmd.Parameters.Clear();

                    db.AddInParameter(db.cmd, "ID", Utility.GetIntValue(row, "ID"));
                    db.AddInParameter(db.cmd, "Material_Code", Utility.GetStringValue(row, "Material_x0020_Code"));
                    db.AddInParameter(db.cmd, "Material_Description", Utility.GetStringValue(row, "Material_x0020_Description"));
                    db.AddInParameter(db.cmd, "GL", Utility.GetStringValue(row, "GL"));
                    db.AddInParameter(db.cmd, "GL_Description", Utility.GetStringValue(row, "GL_x0020_Description"));
                    db.AddInParameter(db.cmd, "Combine", Utility.GetStringValue(row, "Material_x0020_Code") + " " + Utility.GetStringValue(row, "Material_x0020_Description"));

                    db.cmd.ExecuteNonQuery();

                    db.CloseConnection(ref conn);
                }

            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public class SyncSharePointListModel
        {
            public string Master_Table_Name { get; set; }
            public string SP_List_Name { get; set; }
            public int ID { get; set; }
        }

        public class VendorBankNCModel
        {
            public string Vendor_Code { get; set; }
            public string Vendor_Name { get; set; }
            public string Title { get; set; }
            public string Bank_Key { get; set; }
            public string Description { get; set; }
            public string Bank_Account { get; set; }
            public string Partner_Bank_ID { get; set; }
            public string Account_Holder { get; set; }
        }


        public void Sync(string SiteUrl)
        {
            string Table_Name = string.Empty;
            try
            {
                List<SyncSharePointListModel> list = new List<SyncSharePointListModel>();
                db.OpenConnection(ref conn, true);
                db.cmd.CommandText = "usp_NWC_SyncSharePointListMaster_List";
                db.cmd.CommandType = CommandType.StoredProcedure;

                db.cmd.Parameters.Clear();

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn, true);

                list = Utility.ConvertDataTableToList<SyncSharePointListModel>(dt);

                foreach (SyncSharePointListModel model in list)
                {
                    try
                    {
                        SPSecurity.RunWithElevatedPrivileges(delegate ()
                        {
                            SPSite oSPsite = new SPSite(SiteUrl);
                            //SPUserToken systemToken = oSPsite.SystemAccount.UserToken;
                            SPWeb oSPWeb = oSPsite.OpenWeb();
                            SPList spList = oSPWeb.Lists[model.SP_List_Name];
                            SPListItemCollection items = spList.Items;
                            dt = new DataTable();
                            dt = items.GetDataTable();
                        });
                        DataTable dtColumns = new DataTable();

                        #region Get Columns
                        db.OpenConnection(ref conn);

                        #region Clear Data Master
                        db.cmd.CommandText = "DELETE " + model.Master_Table_Name;
                        db.cmd.CommandType = CommandType.Text;
                        db.cmd.ExecuteNonQuery();
                        #endregion

                        db.cmd.CommandText = "usp_SyncSharePointListMaster_ListColumns";
                        db.cmd.CommandType = CommandType.StoredProcedure;
                        db.cmd.Parameters.Clear();
                        db.AddInParameter(db.cmd, "Header_ID", model.ID);

                        reader = db.cmd.ExecuteReader();
                        dtColumns.Load(reader);
                        db.CloseDataReader(reader);
                        db.CloseConnection(ref conn);
                        #endregion

                        int v = 0;
                        foreach (DataRow row in dtColumns.Rows)
                        {
                            db.OpenConnection(ref conn, true);

                            int i = 0;
                            string sql = string.Empty;
                            foreach (DataRow rowSP in dt.Rows)
                            {
                                Table_Name = model.Master_Table_Name;
                                sql = "INSERT INTO " + model.Master_Table_Name;
                                sql += " (";
                                sql += Utility.GetStringValue(row, "ColumnDB");
                                sql += ") VALUES ";
                                sql += "(";
                                i = 0;
                                foreach (string s in Utility.GetStringValue(row, "ColumnSP").Split(','))
                                {
                                    foreach (DataColumn colSP in dt.Columns)
                                    {
                                        if (colSP.ColumnName.ToUpper() == s.ToUpper())
                                        {
                                            if (i > 0)
                                            {
                                                sql += ",";
                                            }
                                            sql += "'" + Utility.GetStringValue(rowSP, colSP.ColumnName).Replace("'", "") + "'";
                                            i++;
                                            break;
                                        }
                                    }
                                }
                                sql += ")";
                                db.cmd.CommandText = sql;
                                Console.WriteLine(sql);
                                db.cmd.CommandType = CommandType.Text;
                                db.cmd.ExecuteNonQuery();


                            }

                            //sql = sql.Remove(sql.Length - 1); //remove last character

                            db.CloseConnection(ref conn, true);
                            v++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message + " - " + model.Master_Table_Name);
                    }

                }


            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw new Exception(ex.Message + " - " + Table_Name);
            }
        }

        public void SycnMasterVendorBankNC(string SiteURL)
        {

        }
    }
}
