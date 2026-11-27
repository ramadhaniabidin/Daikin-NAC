using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class SAPSubconController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        DataTable dt = new DataTable();
        SharePointManager sp = new SharePointManager();
        Utility util = new Utility();

        #region Index Commercial Subcon Header
        public int H_IDX_PurchasingDoc = 0;
        public int H_IDX_NintexNo = 1;
        public int H_IDX_CompanyCode = 2;
        public int H_IDX_PurchasingDocType = 3;
        public int H_IDX_CreatedOn = 4;
        public int H_IDX_VendorCode = 5;
        public int H_IDX_DocumentDate = 6;
        public int H_IDX_ReleaseGroup = 7;
        public int H_IDX_ReleaseStrategy = 8;
        public int H_IDX_TotalValUponRelease = 9;
        public int H_IDX_Currency = 10;
        public int H_IDX_ExchangeRate = 11;
        public int H_IDX_PurchasingGroup = 12;
        public int H_IDX_SVO_No = 13;
        public int H_IDX_USER_ACCOUNT = 14;
        public int H_IDX_TAX_INVOICE_NO = 15;
        public int H_IDX_REMARKS1 = 16;
        public int H_IDX_REMARKS2 = 17;
        public int H_IDX_REMARKS3 = 18;
        public int H_IDX_REMARKS4 = 19;
        public int H_PO_SF = 20;
        #endregion

        #region  Index Commercial Subcon Detail
        public int D_IDX_PurchasingDoc = 0;
        public int D_IDX_ItemCode = 1;
        public int D_IDX_MaterialCode = 2;
        public int D_IDX_ShortText = 3;
        public int D_IDX_CompanyCode = 4;
        public int D_IDX_Plant = 5;
        public int D_IDX_ReqTrackNum = 6;
        public int D_IDX_MaterialGroup = 7;
        public int D_IDX_OrderQty = 8;
        public int D_IDX_OrderUnit = 9;
        public int D_IDX_NetOrderPrice = 10;
        public int D_IDX_PriceUnit = 11;
        public int D_IDX_NetOrderValue = 12;
        public int D_IDX_GrossOrderValue = 13;
        public int D_IDX_AcctAssignCat = 14;
        public int D_IDX_PurchaseRequisition = 15;
        public int D_IDX_ItemOfRequisition = 16;
        public int D_IDX_MaterialType = 17;
        public int D_IDX_TaxCode = 18;
        #endregion

        #region Index Commercial Subcon GR
        public int GR_IDX_PurchasingDoc = 0;
        public int GR_IDX_NintexNo = 1;
        public int GR_IDX_ItemCode = 2;
        public int GR_IDX_MovementType = 3;
        public int GR_IDX_PostingDate = 4;
        public int GR_IDX_Qty = 5;
        public int GR_IDX_Amount = 6;
        public int GR_IDX_Currency = 7;
        public int GR_IDX_AmountInLC = 8;
        public int GR_IDX_LocalCurrency = 9;
        public int GR_IDX_Reference = 10;
        public int GR_IDX_EntryDate = 11;
        public int GR_IDX_Material = 12;
        public int GR_IDX_PlantCode = 13;
        #endregion

        #region Index Commercial Subcon Feedback MIRO
        public int IDX_FM_PurchasingDocument = 0;
        public int IDX_FM_Status = 1;
        public int IDX_FM_MIRO = 2;
        public int IDX_FM_FiscalYear = 3;
        public int IDX_FM_DocumentNo = 4;
        public int IDX_FM_DocumentYear = 5;
        public int IDX_FM_PostingDate = 6;
        public int IDX_FM_DueDate = 8;
        public int IDX_FM_DocumentSAPDate = 7;
        #endregion

        #region Index Feedback Release
        public int IDX_FR_NintexNo = 0;
        public int IDX_FR_PO = 1;
        public int IDX_FR_ReleaseCode = 2;
        public int IDX_FR_Status = 3;
        #endregion  

        #region Subcon
        //GR PO Subcon (MIGO)
        public void SaveCommercialSubconSAP_GR(string[] data)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPCommercialPOSubconGR_Save";
                //db.cmd.CommandText = "SAP.usp_SAPCommercialPOSubconGR_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Purchasing_Document", data[GR_IDX_PurchasingDoc]);
                db.AddInParameter(db.cmd, "Nintex_No", data[GR_IDX_NintexNo]);
                db.AddInParameter(db.cmd, "Item_Code", data[GR_IDX_ItemCode]);
                db.AddInParameter(db.cmd, "Movement_Type", data[GR_IDX_MovementType]);
                db.AddInParameter(db.cmd, "Posting_Date", data[GR_IDX_PostingDate]);
                db.AddInParameter(db.cmd, "Qty", data[GR_IDX_Qty]);
                db.AddInParameter(db.cmd, "Amount", data[GR_IDX_Amount].Replace(",", ""));
                db.AddInParameter(db.cmd, "Currency", data[GR_IDX_Currency]);
                db.AddInParameter(db.cmd, "Amount_In_LC", data[GR_IDX_AmountInLC].Replace(",", ""));
                db.AddInParameter(db.cmd, "Local_Currency", data[GR_IDX_LocalCurrency]);
                db.AddInParameter(db.cmd, "Reference", data[GR_IDX_Reference]);
                db.AddInParameter(db.cmd, "Entry_Date", data[GR_IDX_EntryDate]);
                db.AddInParameter(db.cmd, "Material", data[GR_IDX_Material]);
                db.AddInParameter(db.cmd, "Plant_Code", data[GR_IDX_PlantCode]);

                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);


            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        //SAP Send PO Data, Nintex Absorb then Save to DB
        public int SaveCommercialSubconSAP_Header(string[] data, int Item_ID)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPCommercialPOSubconHeader_Save";
                //db.cmd.CommandText = "[SAP].usp_SAPCommercialPOSubconHeader_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Purchasing_Document", data[H_IDX_PurchasingDoc].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Nintex_No", data[H_IDX_NintexNo].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Company_Code", data[H_IDX_CompanyCode].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Purchasing_Document_Type", data[H_IDX_PurchasingDocType].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Created_On", data[H_IDX_CreatedOn].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Vendor_Code", data[H_IDX_VendorCode].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Document_Date", data[H_IDX_DocumentDate].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Release_Group", data[H_IDX_ReleaseGroup].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Release_Strategy", data[H_IDX_ReleaseStrategy].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Total_Value_Upon_Release", data[H_IDX_TotalValUponRelease].Replace(",", "").TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Currency", data[H_IDX_Currency].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Exchange_Rate", data[H_IDX_ExchangeRate].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Purchasing_Group", data[H_IDX_PurchasingGroup].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "SVO_No", data[H_IDX_SVO_No].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Requestor_Account", data[H_IDX_USER_ACCOUNT].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Tax_Invoice_No", data[H_IDX_TAX_INVOICE_NO].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "PO_Number_Sales_Force", data[H_PO_SF].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Remarks1", data[H_IDX_REMARKS1].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Remarks2", data[H_IDX_REMARKS2].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Remarks3", data[H_IDX_REMARKS3].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Remarks4", data[H_IDX_REMARKS4].TrimStart().TrimEnd());

                db.AddInParameter(db.cmd, "Item_ID", Item_ID);

                int Header_ID = Convert.ToInt32(db.cmd.ExecuteScalar());

                db.CloseConnection(ref conn);
                return Header_ID;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void WriteRelease()
        {
            //sampe dsini
        }

        //PO Data Detail from SAP
        public void SaveCommercialSubconSAP_Detail(string[] data, int Header_ID, string Nintex_No)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPCommercialPOSubconDetail_Save";
                //db.cmd.CommandText = "SAP.usp_SAPCommercialPOSubconDetail_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Header_ID", Header_ID);
                db.AddInParameter(db.cmd, "Nintex_No", Nintex_No);
                db.AddInParameter(db.cmd, "Item_Code", data[D_IDX_ItemCode].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Material_Code", data[D_IDX_MaterialCode].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Short_Text", data[D_IDX_ShortText].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Company_Code", data[D_IDX_CompanyCode].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Plant_Code", data[D_IDX_Plant].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Req_Tracking_No", data[D_IDX_ReqTrackNum].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Material_Group", data[D_IDX_MaterialGroup].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Order_Qty", data[D_IDX_OrderQty].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Order_Unit", data[D_IDX_OrderUnit].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Net_Order_Price", data[D_IDX_NetOrderPrice].TrimStart().TrimEnd().Replace(",", ""));
                db.AddInParameter(db.cmd, "Price_Unit", data[D_IDX_PriceUnit].TrimStart().TrimEnd().Replace(",", ""));
                db.AddInParameter(db.cmd, "Net_Order_Value", data[D_IDX_NetOrderValue].TrimStart().TrimEnd().Replace(",", ""));
                db.AddInParameter(db.cmd, "Gross_Order_Value", data[D_IDX_GrossOrderValue].TrimStart().TrimEnd().Replace(",", ""));
                db.AddInParameter(db.cmd, "Acct_Assignment_Cat", data[D_IDX_AcctAssignCat].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Purchase_Requisition", data[D_IDX_PurchaseRequisition].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Item_Of_Requisition", data[D_IDX_ItemOfRequisition].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Material_Type", data[D_IDX_MaterialType].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Purchasing_Document", data[D_IDX_PurchasingDoc].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Tax_Code", data[D_IDX_TaxCode].TrimStart().TrimEnd());

                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public void UpdatePOSubconHeaderAttachment(int item_id, string attachment_url)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_POSubconHeader_UpdateAttachment";
                //db.cmd.CommandText = "SAP.usp_POSubconHeader_UpdateAttachment";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "item_id", item_id);
                db.AddInParameter(db.cmd, "attachment_url", attachment_url);
                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void SaveAttachmentPOSubcon()
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation("7");
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.pdf"))
                    {
                        string file_name = System.IO.Path.GetFileNameWithoutExtension(file);
                        int Item_ID = new POSubconController().GetItemId(file_name);
                        if(Item_ID <= 0)
                        {
                            continue;
                        }
                        bool isNewData = IsNewPOSubcon(file_name);
                        if (isNewData)
                        {
                            new SharePointManager().UploadFileInCustomList("PO Subcon", Item_ID, file, Utility.SpSiteUrl);
                            UpdatePOSubconHeaderAttachment(Item_ID, "/Lists/PO Subcon/Attachments/" + Item_ID.ToString() + "/" + file_name + ".pdf");
                            new POSubconController().CallWorkflow_GetAttachment(Item_ID, file_name);
                        }
                        else
                        {
                            new SharePointManager().UploadFileInCustomList("Commercials", Item_ID, file, Utility.OldSpSiteUrl);
                            UpdatePOSubconHeaderAttachment(Item_ID, "/Lists/Commercials/Attachments/" + Item_ID.ToString() + "/" + file_name + ".pdf");
                        }
                        string DoneFilePath = folder + "\\DONE\\" + file_name + ".pdf";
                        Console.WriteLine($"Done file path: {DoneFilePath}");
                        if (System.IO.File.Exists(DoneFilePath))
                        {
                            System.IO.File.Delete(DoneFilePath);
                        }
                        System.IO.File.Move(folder + "\\" + file_name + ".pdf", DoneFilePath);
                    }
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                Console.WriteLine(ex.Message);
            }
        }

        public bool IsNewPOSubcon(string Purchasing_Document)
        {
            string connString = Utility.GetSqlConnection();
            using(SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();
                string query = $"SELECT TOP 1 ISNULL(Is_New, 0) FROM POSubconHeader WHERE Purchasing_Document = @purchasing_doc";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.Text;
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@purchasing_doc", Purchasing_Document);
                    bool isNew = Convert.ToBoolean(command.ExecuteScalar());
                    return isNew;
                }
            }
        }

        public void POSubcon3473_SaveAttachment(string purchasingDocument, int itemID)
        {
            Console.WriteLine("Save Attachment to 3473 SharePoint site");
            dt = new BatchController().GetFolderLocation("7");      // Folder ID = 35 for testing, 7 for production
            foreach(DataRow row in dt.Rows)
            {
                string moduleCode = Utility.GetStringValue(row, "Module_Code");
                string folder = Utility.GetStringValue(row, "Path_Location");
                foreach(string file in System.IO.Directory.EnumerateFiles(folder, "*.pdf"))
                {
                    string file_name = System.IO.Path.GetFileNameWithoutExtension(file);
                    if(file_name.ToUpper() == purchasingDocument.ToUpper())
                    {
                        file_name = System.IO.Path.GetFileName(file);
                        sp.UploadFileInCustomList("PO Subcon", itemID, file, Utility.SpSiteUrl);
                        UpdatePOSubconHeaderAttachment(itemID, $"/Lists/PO Subcon/Attachments/{itemID.ToString()}/{file_name}");
                        string DoneFilePath = folder + "\\DONE\\" + file_name;
                        if (System.IO.File.Exists(DoneFilePath))
                        {
                            System.IO.File.Delete(DoneFilePath);
                        }
                        System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);
                        Console.WriteLine("Save attachment to 3473 SharePoint site success!");
                    }
                }
            }
        }

        public void POSubcon8443_SaveAttachment(string purchasingDocument, int itemID)
        {
            Console.WriteLine("Save Attachment to 8443 SharePoint site");
            dt = new DataTable();
            dt = new BatchController().GetFolderLocation("7");      // Folder ID = 35 for testing, 7 for production
            foreach (DataRow row in dt.Rows)
            {
                string moduleCode = Utility.GetStringValue(row, "Module_Code");
                string folder = Utility.GetStringValue(row, "Path_Location");
                foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.pdf"))
                {
                    string file_name = System.IO.Path.GetFileNameWithoutExtension(file);
                    //if (!file_name.StartsWith("840", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    Console.WriteLine("This Attahcment does not belong to 8443 SharePoint site! Skipping...");
                    //    continue;
                    //}
                    if (file_name.ToUpper() == purchasingDocument.ToUpper())
                    {
                        file_name = System.IO.Path.GetFileName(file);
                        sp.UploadFileInCustomList("Commercials", itemID, file, Utility.OldSpSiteUrl);
                        UpdatePOSubconHeaderAttachment(itemID, $"/Lists/Commercials/Attachments/{itemID.ToString()}/{file_name}");
                        string DoneFilePath = folder + "\\DONE\\" + file_name;
                        if (System.IO.File.Exists(DoneFilePath))
                        {
                            System.IO.File.Delete(DoneFilePath);
                        }
                        System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);
                        Console.WriteLine("Save Attachment to 8443 SharePoint site success!");
                    }
                }
            }
        }

        public void SaveAttachmentPOSubcon(string Purchasing_Document, int Item_ID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation("35");     // Folder ID = 35 for testing, 7 for production
                Console.WriteLine("Begin Save attachment PO Subcon");                
                bool isNewData = IsNewPOSubcon(Purchasing_Document);
                Console.WriteLine($"Is {Purchasing_Document} a new data? {isNewData}");
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.pdf"))
                    {
                        string file_name = System.IO.Path.GetFileNameWithoutExtension(file);
                        Console.WriteLine(file);
                        Console.WriteLine(file_name);
                        if (file_name.ToUpper() == Purchasing_Document.ToUpper())
                        {
                            Console.WriteLine(file);
                            file_name = System.IO.Path.GetFileName(file);
                            if (isNewData)
                            {
                                new SharePointManager().UploadFileInCustomList("PO Subcon", Item_ID, file, Utility.SpSiteUrl);
                                UpdatePOSubconHeaderAttachment(Item_ID, "/Lists/PO Subcon/Attachments/" + Item_ID.ToString() + "/" + file_name);
                            }
                            else
                            {
                                new SharePointManager().UploadFileInCustomList("Commercials", Item_ID, file, Utility.OldSpSiteUrl);
                                UpdatePOSubconHeaderAttachment(Item_ID, "/Lists/Commercials/Attachments/" + Item_ID.ToString() + "/" + file_name);
                            }
                            

                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (System.IO.File.Exists(DoneFilePath))
                            {
                                System.IO.File.Delete(DoneFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);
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

        public void Update_XML_Subcon(string List_Form_No)
        {
            try
            {
                foreach(var Form_No in List_Form_No.Split(';'))
                {
                    Console.WriteLine($"Form No: {Form_No}");
                    List<POSubconDetailModel> listDetail = new POSubconController().listDetailByNintexNo(Form_No);
                    if (listDetail.Count > 0)
                    {
                        string xml_RS = new POSubconController().GenerateXML_RS(listDetail, false);
                        int ListItemId = new POSubconController().GetItemId(Form_No);
                        //Trigger Workflow and Continue to Finance Receiver
                        if (ListItemId > 0)
                        {
                            bool isNewData = !(Form_No.StartsWith("840") || Form_No.StartsWith("739"));
                            //new POSubconController().UpdateXML_List(xml_RS, ListItemId);
                            new POSubconController().UpdateXML_List_New(xml_RS, ListItemId, isNewData);
                            Console.WriteLine("Update XML success!");
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ReadCommercialSubconGR(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    string Purchasing_Document = string.Empty;
                    List<string> listPurchDoc = new List<string>();
                    List<string> listUniquePurchDoc = new List<string>();
                    int count = 0;
                    #region Loop for each file
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        if(count == 20)
                        {
                            return;
                        }
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            string[] lines = System.IO.File.ReadAllLines(file);
                            
                            foreach (string line in lines)
                            {
                                Console.WriteLine(line);
                                string[] split_data = line.Split(';');
                                //Save GR

                                try
                                {
                                    listPurchDoc.Add(split_data[0]);
                                    SaveCommercialSubconSAP_GR(split_data);
                                    Utility.SaveLog("Read Commercial Subcon GR", split_data[0], file, "", 1);
                                }
                                catch (Exception ex)
                                {
                                    Utility.SaveLog("Fail Commercial Subcon GR", split_data[0], file, ex.Message, 0);
                                }
                            }

                            #region Update Delivery Date
                            listUniquePurchDoc = listPurchDoc.Distinct().ToList();

                            foreach (string pd in listUniquePurchDoc)
                            {
                                List<POSubconDetailModel> listDetail = new POSubconController().listDetailByNintexNo(pd);
                                if (listDetail.Count > 0)
                                {
                                    string xml_RS = new POSubconController().GenerateXML_RS(listDetail, false);

                                    int ListItemId = new POSubconController().GetItemId(pd);
                                    //Trigger Workflow and Continue to Finance Receiver
                                    if (ListItemId > 0)
                                    {
                                        bool isNewData = !(pd.StartsWith("300"));
                                        //new POSubconController().UpdateXML_List(xml_RS, ListItemId);
                                        new POSubconController().UpdateXML_List_New(xml_RS, ListItemId, isNewData);
                                    } 
                                    else Utility.SaveLog("Read Commercial Subcon GR", pd, file, "Item Id not found", 0);

                                }
                            }
                            #endregion


                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (System.IO.File.Exists(DoneFilePath))
                            {
                                System.IO.File.Delete(DoneFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);

                        }
                        catch (Exception ex)
                        {
                            Utility.SaveLog("Read Commercial Subcon GR", "-", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                        }
                        count++;
                    }
                    #endregion
                    #region Start Approval Workflow
                    //foreach (string pd in listUniquePurchDoc)
                    //{
                    //    if (!(pd.StartsWith("840") || pd.StartsWith("739")))
                    //    {
                    //        new POSubconController().CallWorkflow_Approval(pd);
                    //    }
                    //}
                    #endregion
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void ReadCommercialSubconGR_New(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach(DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    string Purchasing_Document = string.Empty;
                    List<string> listPurchDoc = new List<string>();
                    List<string> listUniquePurchDoc = new List<string>();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task Start_Approval_Workflow(string Form_No, string module_code)
        {
            try
            {
                dt = new DataTable();
                Console.WriteLine("Begin triggering approval workflow");
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "[SAP].[usp_SAPCommercialPOSubconHeader_GetItemId]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Purchasing_Document", Form_No);
                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        NintexWorkflowCloud nwc = new NintexWorkflowCloud();
                        nwc.param = new NWCParamModel();
                        nwc.param.startData = new StartData();
                        nwc.param.startData.se_itemid = Convert.ToInt32(row["Item_ID"]);
                        nwc.param.startData.se_modulecode = module_code;
                        bool Attachment_Exists = Convert.ToBoolean(row["Attachment_Exists"]);
                        if (Attachment_Exists == true)
                        {
                            Console.WriteLine($"Item ID: {Convert.ToInt32(row["Item_ID"])}");
                            Console.WriteLine($"Module Code: {module_code}");
                            nwc.url = "https://daikin.workflowcloud.com/api/v1/workflow/published/2be57d03-f75d-43c4-86f0-5ca07b20e97d/instances?token=98Ot7bTkwv2Rrzwk0SYe3iWU5kpKL2MXuNnKfwVC0CbICCCs8V3UnX5R7RFEoItRNpJ8jp";

                            string sBody = new JavaScriptSerializer().Serialize(nwc.param);
                            HttpClient client = new HttpClient();
                            client.BaseAddress = new Uri(nwc.url);

                            client.DefaultRequestHeaders
                                .Accept
                                .Add(new MediaTypeWithQualityHeaderValue("application/json")); //ACCEPT Header

                            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, nwc.url);

                            request.Content = new StringContent(sBody, Encoding.UTF8, "application/json");

                            using (var response = await client.SendAsync(request))
                            {
                                response.EnsureSuccessStatusCode();
                                var result = await response.Content.ReadAsStringAsync();
                                //return result; //instance guid
                            }
                            Console.WriteLine("Trigger Workflow Success");
                            System.Threading.Thread.Sleep(1000);
                        }


                    }
                }
                db.CloseConnection(ref conn);
                db.CloseDataReader(reader);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                Console.WriteLine(ex.Message);
                System.Threading.Thread.Sleep(1000);
            }
        }
        //public void GetPrintOut(string SAPFolderID, string Nintex_No, int item_id)
        //{
        //    try
        //    {
        //        dt = new DataTable();
        //        dt = new BatchController().GetFolderLocation(SAPFolderID);
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            string moduleCode = Utility.GetStringValue(row, "Module_Code");
        //            string folder = Utility.GetStringValue(row, "Path_Location");
        //            string Purchasing_Document = string.Empty;
        //            string file_without_ext = string.Empty;
        //            foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.pdf"))
        //            {
        //                string file_name = System.IO.Path.GetFileName(file);
        //                file_without_ext = System.IO.Path.GetFileNameWithoutExtension(file);
        //                try
        //                {
        //                    if (file_without_ext.ToUpper() == Nintex_No.ToUpper())
        //                    {
        //                        byte[] byteArr = System.IO.File.ReadAllBytes(file);
        //                        new SharePointManager().UploadFileInCustomList("Commercials", item_id, byteArr, Utility.SpSiteUrl, file_name);

        //                        string DoneFilePath = folder + "\\DONE\\" + file_name;
        //                        if (System.IO.File.Exists(DoneFilePath))
        //                        {
        //                            System.IO.File.Delete(DoneFilePath);
        //                        }
        //                        System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);
        //                    }

        //                }
        //                catch (Exception ex)
        //                {
        //                    Utility.SaveLog("Subcon Attachment Failed", Nintex_No, file, ex.Message, 0);
        //                    string ErrorFilePath = folder + "\\ERROR\\" + file_name;
        //                    if (System.IO.File.Exists(ErrorFilePath))
        //                    {
        //                        System.IO.File.Delete(ErrorFilePath);
        //                    }
        //                    System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utility.SaveLog("Read Commercial Subcon - ReadAllLines", "", "", ex.Message, 0);
        //    }
        //}
        public void ReadCommercialSubcon(string SAPFolderID)
        {
            try
            {
                Console.WriteLine("Read Commercial Subcon");
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    string Purchasing_Document = string.Empty;
                    string Nintex_No = "";
                    int Header_ID = 0;
                    int i = 0;
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            string[] lines = System.IO.File.ReadAllLines(file);                            
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                Console.WriteLine($"Line {i + 1}, Split data length: {split_data.Length}");
                                if(split_data.Length > 1)
                                {
                                    if (Nintex_No != split_data[0])
                                    {
                                        Nintex_No = split_data[0];
                                        //Save Header
                                        Header_ID = SaveCommercialSubconSAP_Header(split_data, 0);
                                        Console.WriteLine("Insert Commercial Subcon Header - Success");
                                    }
                                    else
                                    {
                                        //Save Detail
                                        SaveCommercialSubconSAP_Detail(split_data, Header_ID, Nintex_No);
                                        Console.WriteLine("Insert Commercial Subcon Detail - Success\n");
                                    }

                                    Utility.SaveLog("Read Commercial Subcon", split_data[0], file, "", 1);
                                }
                                i++;
                            }
                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (System.IO.File.Exists(DoneFilePath))
                            {
                                System.IO.File.Delete(DoneFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);

                        }
                        catch (Exception ex)
                        {
                            Utility.SaveLog("Read Commercial Subcon", Nintex_No, file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                            Console.WriteLine($"Insert Commercial Subcon - {ex.Message}");
                            Thread.Sleep(1000);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.SaveLog("Read Commercial Subcon - ReadAllLines", "", "", ex.Message, 0);
                Console.WriteLine($"Insert Commercial Subcon - {ex.Message}");
                Thread.Sleep(1000);
            }
        }

        public int SaveFeedbackMIRO(string[] data)
        {
            int Item_ID = 0;
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_SAPFeedbackPOSubcon_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data[IDX_FM_PurchasingDocument].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Status", data[IDX_FM_Status].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "MIRO_No", data[IDX_FM_MIRO].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "MIRO_Year", data[IDX_FM_FiscalYear].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Document_No", data[IDX_FM_DocumentNo].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Document_Year", data[IDX_FM_DocumentYear].TrimStart().TrimEnd());

                //25 oct 2023 -- additional due date information
                db.AddInParameter(db.cmd, "Due_Date", Utility.GetValueFromArray(data, IDX_FM_DueDate).TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Document_SAP_Date", Utility.GetValueFromArray(data, IDX_FM_DocumentSAPDate).TrimStart().TrimEnd());

                db.AddOutParameter(db.cmd, "@Item_ID", SqlDbType.Int);

                db.cmd.ExecuteNonQuery();

                Item_ID = Convert.ToInt32(db.cmd.Parameters["@Item_ID"].Value);

                db.CloseConnection(ref conn);
                return Item_ID;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public int SaveFeedbackRelease(string[] data)
        {
            int Item_ID = 0;
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_SAPFeedbackPOSubconRelease_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data[IDX_FR_NintexNo].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Status", data[IDX_FR_Status].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "PO_No", data[IDX_FR_PO].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Release_Code", data[IDX_FR_ReleaseCode].TrimStart().TrimEnd());

                db.AddOutParameter(db.cmd, "@Item_ID", SqlDbType.Int);

                db.cmd.ExecuteNonQuery();

                Item_ID = Convert.ToInt32(db.cmd.Parameters["@Item_ID"].Value);

                db.CloseConnection(ref conn);
                return Item_ID;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void ReadFeedbackRelease(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);

                foreach (DataRow row in dt.Rows)
                {
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string[] lines = System.IO.File.ReadAllLines(file);
                        string file_name = System.IO.Path.GetFileName(file);
                        Console.WriteLine(file_name);

                        foreach (string line in lines)
                        {
                            string[] split_data = line.Split(';');
                            int item_id = SaveFeedbackRelease(split_data);
                            if (split_data[IDX_FR_Status].ToUpper().Contains("SUCCESS"))
                            {
                                if (item_id > 0) new POSubconController().ResumeApproval8443(item_id, "1", "2");
                                string DoneFilePath = folder + "\\DONE\\" + file_name;
                                if (System.IO.File.Exists(DoneFilePath))
                                {
                                    System.IO.File.Delete(DoneFilePath);
                                }
                                System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);

                            }
                            else
                            {
                                string DoneFilePath = folder + "\\ERROR\\" + file_name;
                                if (System.IO.File.Exists(DoneFilePath))
                                {
                                    System.IO.File.Delete(DoneFilePath);
                                }
                                System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);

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


        //After Accounting Manager approved, Nintex kirim File Batch MIRO ke SAP lalu SAP akan kirimkan feedbac
        //Kemudian Trigger Workflow kembali untuk melanjutkan approval berikutnya
        public void ReadFeedbackMIRO(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    string Purchasing_Document = string.Empty;
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            string[] lines = System.IO.File.ReadAllLines(file);
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                int item_id = SaveFeedbackMIRO(split_data);
                                if (split_data[IDX_FM_Status].ToUpper().Contains("SUCCESS"))
                                {
                                    if(item_id > 0)
                                    {
                                        bool isNewData = IsNewPOSubcon(split_data[0]);
                                        if (isNewData)
                                        {
                                            new POSubconController().Resume_Commercial_Workflow(split_data[0]);
                                        }
                                        else
                                        {
                                            new POSubconController().ResumeApproval8443(item_id, "1", "4");
                                        }
                                    }
                                }
                                Utility.SaveLog("Read Feedback MIRO Subcon", split_data[0], file, "", 1);
                                Console.WriteLine(line);
                                System.Threading.Thread.Sleep(1000);
                            }
                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (System.IO.File.Exists(DoneFilePath))
                            {
                                System.IO.File.Delete(DoneFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);

                        }
                        catch (Exception ex)
                        {
                            Utility.SaveLog("Read Feedback MIRO Subcon", "", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                            Console.WriteLine(ex.Message);
                            System.Threading.Thread.Sleep(1000);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.SaveLog("Read Feedback MIRO Subcon", "", "", ex.Message, 0);
                Console.WriteLine(ex.Message);
                System.Threading.Thread.Sleep(1000);
            }
        }

        #endregion

    }
}
