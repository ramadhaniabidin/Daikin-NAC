using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class DownloadMitraController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();

        //PO Header & POContract Header
        public DocumentInfoModel GetDataPONonComm(string Purchasing_Document)
        {
            DocumentInfoModel data = new DocumentInfoModel();
            try
            {
                DataTable dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POHeader_GetDataByPurchDoc";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Purchasing_Document", Purchasing_Document);
                SqlDataReader reader = db.cmd.ExecuteReader();

                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                foreach (DataRow row in dt.Rows)
                {
                    data.Purchasing_Document = Utility.GetStringValue(row, "Purchasing_Document");
                    data.Item_ID = Utility.GetIntValue(row, "Item_ID");
                    data.Category = Utility.GetStringValue(row, "Category");
                    data.Branch_Code = Utility.GetStringValue(row, "Branch_Code");
                }
                return data;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public DocumentInfoModel GetDataPONonCommPORelease(string Purchasing_Document)
        {
            DocumentInfoModel data = new DocumentInfoModel();
            try
            {
                DataTable dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POReleaseHeader_GetDataByPurchDoc";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Purchasing_Document", Purchasing_Document);
                SqlDataReader reader = db.cmd.ExecuteReader();

                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                foreach (DataRow row in dt.Rows)
                {
                    data.Purchasing_Document = Utility.GetStringValue(row, "Purchasing_Document");
                    data.Item_ID = Utility.GetIntValue(row, "Item_ID");
                    data.Category = Utility.GetStringValue(row, "Category");
                    data.Branch_Code = Utility.GetStringValue(row, "Branch_Code");
                }
                return data;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        POHeaderController poCtrl = new POHeaderController();
        public void NotifDownloadResult(string ModuleCode, string file_path, string file_name, string file_name_without_ext)
        {
            DocumentInfoModel docInfo = GetDataPONonComm(file_name_without_ext);
            DocumentInfoModel docInfoReleased = GetDataPONonCommPORelease(file_name_without_ext); //if already release update splist po release

            if (docInfo.Item_ID == 0)
            {
                throw new Exception(file_name + " not mapped with PO yet");
            }
            else if (string.IsNullOrEmpty(docInfo.Category))
            {
                throw new Exception(file_name + " Read SAP feedback PO create not completed");
            }
            else
            {
                byte[] byteArr = System.IO.File.ReadAllBytes(file_path);

                string destUrl = Utility.SpSiteUrl_DEV + "DigiSign Docs/" + docInfo.Category + "/" + docInfo.Branch_Code + "/" + file_name;
                //string destUrl = Utility.SpSiteUrl_DEV + "/Shared Documents/" + docInfo.Category + "/" + docInfo.Branch_Code + "/" + file_name;
                string doc_url = new SharePointManager().UploadDocLib(byteArr, Utility.SpSiteUrl_DEV, "DigiSign Docs", destUrl);

                if (ModuleCode == "M015")
                {
                    poCtrl.UpdateDigiSign(file_name_without_ext, destUrl); //update PO Header table
                    poCtrl.Notif_Via_Workflow("PO GA IT", docInfo.Item_ID, "0", doc_url, file_name_without_ext); //update SP List

                    //update digi attachment url jika sudah PO terelease dluan
                    if (docInfoReleased.Item_ID > 0)
                    {
                        poCtrl.Notif_Via_Workflow("PO Release GA IT", docInfoReleased.Item_ID, "0", doc_url, file_name_without_ext);
                    }
                }
            }
        }
    }
}
