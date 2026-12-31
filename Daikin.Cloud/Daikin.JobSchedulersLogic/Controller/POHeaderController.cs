using Daikin.JobSchedulersLogic.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class POHeaderController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        //SqlDataReader reader = null;
        DataTable dt = new DataTable();
        SharePointManager sp = new SharePointManager();
        public string SPList = "Purchase Order";           // Ini perlu diganti lagi

        //PO Contract Header & PO Header Non COmm
        public void UpdateDigiSign(string Purchasing_Document, string url)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POHeader_UpdateDigiSign";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Purchasing_Document", Purchasing_Document);
                db.AddInParameter(db.cmd, "DigiSign_Attachment_Url", url);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void Notif_MIRO(int Item_ID, string Notify)
        {
            try
            {
                int ListItemId = Item_ID;
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPList list = web.Lists[SPList];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                item = list.GetItemById(ListItemId);
                item["Form Status"] = "Start";
                item["Notify"] = Notify;
                item.Update();
                ListItemId = item.ID;
                web.AllowUnsafeUpdates = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Notif_MIRO8443(int Item_ID, string Notify)
        {
            try
            {
                int ListItemId = Item_ID;
                SPWeb web = new SPSite(Utility.OldSpSiteUrl).OpenWeb();
                SPList list = web.Lists["Non Commercials"];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                item = list.GetItemById(ListItemId);
                item["Form Status"] = "Start";
                item["Notify"] = Notify;
                item.Update();
                ListItemId = item.ID;
                web.AllowUnsafeUpdates = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //Notif to Requestor, PO has been digisigned
        public void Notif_Via_Workflow(string listName, int Item_ID, string Notify, string Doc_Url, string Purchasing_Docs)
        {
            try
            {
                int ListItemId = Item_ID;
                SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                SPList list = web.Lists[listName];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                item = list.GetItemById(ListItemId);
                if(item != null)
                {
                    //item["Form Status"] = "Start";
                    item["Purchasing Document"] = Purchasing_Docs;
                    item["DigiSign Attachment Url"] = Doc_Url;
                    //item["Notify"] = "0"; //Sending EMail to Requestor after submit
                    item.Update();
                    ListItemId = item.ID;
                }

                web.AllowUnsafeUpdates = false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Notif_Via_Workflow8443(int Item_ID, string Notify, string Doc_Url, string Purchasing_Docs)
        {
            try
            {
                int ListItemId = Item_ID;
                SPWeb web = new SPSite(Utility.OldSpSiteUrl).OpenWeb();
                SPList list = web.Lists["Non Commercials"];
                web.AllowUnsafeUpdates = true;

                SPListItem item;

                item = list.GetItemById(ListItemId);
                //item["Form Status"] = "Start";
                item["Purchasing Document"] = Purchasing_Docs;
                item["DigiSign Attachment Url"] = Doc_Url;
                item["Notify"] = "0"; //Sending EMail to Requestor after submit
                item.Update();
                ListItemId = item.ID;
                web.AllowUnsafeUpdates = false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public void Notif_Via_Workflow1

        public void UpdateVendorBankItemId(int ItemId, int ID)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPNonCommercialVendorBank_UpdateItemId";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Item_ID", ItemId);
                db.AddInParameter(db.cmd, "ID", ID);
                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void InsertVendorBankToSPList()
        {
            dt = new DataTable();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPNonCommercialVendorBank_PendingForSPList";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                SqlDataReader reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                foreach (DataRow row in dt.Rows)
                {
                    SPWeb web = new SPSite(Utility.SpSiteUrl).OpenWeb();
                    SPList list = web.Lists["Master Vendor Bank NC"];
                    web.AllowUnsafeUpdates = true;

                    SPListItem item = list.Items.Add();

                    item["Title"] = Utility.GetStringValue(row, "Account_Holder");
                    item["Vendor Code"] = Utility.GetStringValue(row, "Vendor_Code");
                    item["Bank Key"] = Utility.GetStringValue(row, "Bank_Key");
                    item["Bank Name"] = Utility.GetStringValue(row, "Bank_Name");
                    item["Bank Account"] = Utility.GetStringValue(row, "Bank_Account");
                    item["Partner Bank ID"] = Utility.GetStringValue(row, "Partner_Bank_ID");
                    item["Account Holder"] = Utility.GetStringValue(row, "Account_Holder");
                    item.Update();

                    Console.WriteLine("ID: {0} , Item ID : {1}, Vendor Code: {2}", item.ID, Utility.GetIntValue(row, "ID"), Utility.GetIntValue(row, "Vendor_Code"));

                    UpdateVendorBankItemId(item.ID, Utility.GetIntValue(row, "ID"));

                    web.AllowUnsafeUpdates = false;
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        //Check if SAP already give feedback
        public bool CheckFeedbackPOExists(string Purch_Docs)
        {
            dt = new DataTable();
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POHeader_CheckFeedback";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Document_No", Purch_Docs);
                SqlDataReader reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                return dt.Rows.Count > 0 ? true : false;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

    }
}
