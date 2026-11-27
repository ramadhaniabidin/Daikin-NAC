using Daikin.JobSchedulersLogic.Common;
using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using Daikin.JobSchedulersLogic.Repository;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class SAPController
    {
        DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        DataTable dt = new DataTable();
        SharePointManager sp = new SharePointManager();
        Utility util = new Utility();
        private readonly BatchController batch = new BatchController();
        private readonly POReleaseController poRelease = new POReleaseController();
        private readonly POContractController poContractController = new POContractController();
        private readonly SAPRepository repo;
        private readonly BatchRepository batchRepo;

        public SAPController()
        {
            repo = new SAPRepository(db);
            batchRepo = new BatchRepository(db);
        }


        #region Index SAP Feedback Release
        public const int R_IDX_NintexNo = 0;
        public const int R_IDX_PONo = 1;
        public const int R_IDX_ReleaseCode = 2;
        public const int R_IDX_Status = 3;
        #endregion


        #region Index SAP PO GR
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


        #region Index SAP Feedback MIRO
        public int M_IDX_NintexNo = 0;
        public int M_IDX_Status = 1;
        public int M_IDX_MIRONo = 2;
        public int M_IDX_MIROYear = 3;
        public int M_IDX_DocumentNo = 4;
        public int M_IDX_DocumentYear = 5;
        public int M_IDX_MIRODate = 6;
        public int M_IDX_DueDate = 8;
        public int M_IDX_DocumentSAPDate = 7;
        #endregion


        #region Index SAP Feedback PO Create
        public int POC_IDX_NintexNo = 0;
        public int POC_IDX_DocumentNo = 1;
        public int POC_IDX_DateProcess = 2;
        public int POC_IDX_Status = 3;
        #endregion


        #region Index SAP PO Data Header
        public int PH_IDX_PurchasingDoc = 0;
        public int PH_IDX_Nintex_No = 1;
        public int PH_IDX_CompanyCode = 2;
        public int PH_IDX_PurchasingDocType = 3;
        public int PH_IDX_CreatedDate = 4;
        public int PH_IDX_Vendor = 5;
        public int PH_IDX_DocumentDate = 6;
        public int PH_IDX_ReleaseGroup = 7;
        public int PH_IDX_ReleaseStrategy = 8;
        public int PH_IDX_TotalVal = 9;
        public int PH_IDX_Currency = 10;
        public int PH_IDX_ExchRate = 11;
        #endregion


        #region Index SAP PO Data Detail
        public int PD_IDX_PurchasingDoc = 0;
        public int PD_IDX_Item = 1;
        public int PD_IDX_Material = 2;
        public int PD_IDX_ShortText = 3;
        public int PD_IDX_Company = 4;
        public int PD_IDX_Plant = 5;
        public int PD_IDX_ReqTrackNum = 6;
        public int PD_IDX_MaterialGroup = 7;
        public int PD_IDX_OrderQty = 8;
        public int PD_IDX_OrderUnit = 9;

        public int PD_IDX_NetOrderPrice = 10;
        public int PD_IDX_PriceUnit = 11;
        public int PD_IDX_NetOrderValue = 12;
        public int PD_IDX_GrossOrderValue = 13;
        public int PD_IDX_AcctAssignmentCat = 14;
        public int PD_IDX_PurchaseReq = 15;
        public int PD_IDX_ItemOfReq = 16;
        public int PD_IDX_MaterialType = 17;
        public int PD_IDX_TaxCode = 18;
        #endregion


        #region Index SAP PO Vendor Data
        public int PVD_IDX_Vendor = 0;
        public int PVD_IDX_Title = 1;
        public int PVD_IDX_VendorName = 2;
        public int PVD_IDX_VendorPIC = 3;
        public int PVD_IDX_PaymentTerms = 4;
        #endregion

        #region Index SAP PO Vendor Bank Data
        public int PVB_IDX_Vendor = 0;
        public int PVB_IDX_BankKey = 1;
        public int PVB_IDX_BankAccount = 2;
        public int PVB_IDX_PartnerBankId = 3;
        public int PVB_IDX_AccountHolder = 4;
        #endregion

        #region SAP PO Vendor
        public void SaveSAPVendorData(string[] data, string SAPFolderID)
        {
            try
            {
                db.OpenConnection(ref conn);
                if (SAPFolderID == "5")
                    db.cmd.CommandText = "usp_SAPNonCommercialVendorData_Save";
                else
                    db.cmd.CommandText = "usp_SAPCommercialVendorData_Save";

                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Vendor_Code", data[PVD_IDX_Vendor]);
                db.AddInParameter(db.cmd, "Title", data[PVD_IDX_Title]);
                db.AddInParameter(db.cmd, "Vendor_Name", data[PVD_IDX_VendorName]);
                db.AddInParameter(db.cmd, "Vendor_PIC", data[PVD_IDX_VendorPIC]);
                db.AddInParameter(db.cmd, "Vendor_PaymentTerms", data[PVD_IDX_PaymentTerms]);
                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        public void SaveSAPVendorBankData(string[] data, string SAPFolderID)
        {
            try
            {
                db.OpenConnection(ref conn);
                if (SAPFolderID == "5")
                    db.cmd.CommandText = "usp_SAPNonCommercialVendorBankData_Save";
                else
                    db.cmd.CommandText = "usp_SAPCommercialVendorBankData_Save";

                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Vendor_Code", data[PVB_IDX_Vendor].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Bank_Key", data[PVB_IDX_BankKey].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Bank_Account", data[PVB_IDX_BankAccount].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Partner_Bank_ID", data[PVB_IDX_PartnerBankId].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Account_Holder", data[PVB_IDX_AccountHolder].TrimStart().TrimEnd());
                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public string GetNonCommVendorBankName(string Bank_Key)
        {
            string Bank_Name = "";
            using (var con = new SqlConnection(Utility.GetSqlConnection()))
            {
                con.Open();
                string query = $"SELECT TOP 1 [Description] FROM MasterBank WHERE Code = '{Bank_Key}'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    Bank_Name = cmd.ExecuteScalar().ToString();
                }
                con.Close();
                return Bank_Name;
            }
        }

        public void UpdateVendorBankNC(string vendor_code, string partner_bank_id, string port_site, string bank_key, 
            string bank_account, string account_holder)
        {
            try
            {
                string url = port_site == "3473" ? Utility.SpSiteUrl : Utility.OldSpSiteUrl;
                SPWeb web = new SPSite(url).OpenWeb();
                SPList list = web.Lists["Master Vendor Bank NC"];
                web.AllowUnsafeUpdates = true;

                var query = new SPQuery()
                {
                    Query = $@"
                            <Where>
                                <And>
                                    <Eq>
                                        <FieldRef Name='Vendor_x0020_Code' />
                                        <Value Type='Text'>{vendor_code}</Value>
                                    </Eq>
                                    <Eq>
                                        <FieldRef Name='Partner_x0020_Bank_x0020_ID' />
                                        <Value Type='Text'>{partner_bank_id}</Value>
                                    </Eq>
                                </And>
                            </Where>
                        "
                };
                string Bank_Name = GetNonCommVendorBankName(bank_key);
                var items = list.GetItems(query);
                if (items.Count > 0)
                {
                    foreach (SPListItem item in items)
                    {
                        item["Bank_x0020_Key"] = bank_key;
                        item["Bank_x0020_Name"] = Bank_Name;
                        item["Bank_x0020_Account"] = bank_account;
                        item["Account_x0020_Holder"] = account_holder;
                        item.Update();
                    }

                    web.AllowUnsafeUpdates = false;
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }

        }

        //Non Commercials & Subcon Commercials
        public void ReadSAPVendorData(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    string Vendor_Code = string.Empty;
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            Console.WriteLine("Insert data SAP Vendor - In Progress\n");
                            string[] lines = System.IO.File.ReadAllLines(file);
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                if (Vendor_Code != split_data[0])
                                {
                                    Vendor_Code = split_data[0];
                                    //5 - Non Commercials
                                    //12 - Subcon
                                    SaveSAPVendorData(split_data, SAPFolderID);
                                    Utility.SaveLog("Read SAP Vendor Data", split_data[0], file, "", 1);
                                }
                                else
                                {
                                    SaveSAPVendorBankData(split_data, SAPFolderID);
                                    if(SAPFolderID == "5")
                                    {
                                        UpdateVendorBankNC(split_data[PVB_IDX_Vendor].Trim(), split_data[PVB_IDX_PartnerBankId].Trim(),
                                            "3473", split_data[PVB_IDX_BankKey].Trim(), split_data[PVB_IDX_BankAccount].Trim(),
                                            split_data[PVB_IDX_AccountHolder].Trim());
                                    }
                                    Utility.SaveLog("Read SAP Vendor Bank Data", split_data[0], file, "", 1);
                                }

                                //Console.WriteLine(line);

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
                            Console.WriteLine($"Insert SAP Vendor - {ex}\n");
                            Utility.SaveLog("Read SAP Vendor Data", "-", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                        }
                    }
                }
                Console.WriteLine("Insert Data SAP Vendor - Success\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Insert SAP Vendor - {ex}\n");
                throw ex;
            }
        }

        public void ReadSAPVendorData(int folderId)
        {
            var folderObj = batchRepo.GetFolderLocation(folderId);
            foreach (var file in Directory.EnumerateFiles(folderObj.Path_Location, "*.txt"))
            {
                ReadEachFileVendor(folderObj.Path_Location, file, folderId);
            }
        }

        public void ReadEachFileVendor(string folder, string file, int folderId)
        {
            string fileName = Path.GetFileName(file);
            string processName = "";
            try
            {
                string[] lines = File.ReadAllLines(file);
                string vendorCode = string.Empty;
                foreach(string line in lines)
                {
                    string[] splitData = line.Split(';');
                    if(vendorCode != splitData[0])
                    {
                        processName = "Read SAP Vendor Data";
                        vendorCode = splitData[0];
                        repo.SaveSAPVendorData(splitData, folderId);
                    }
                    else
                    {
                        processName = "Read SAP Vendor Bank Data";
                        repo.SaveSAPVendorBankData(splitData, folderId);
                    }
                    Utility.SaveLog(processName, splitData[0], file, "", 1);
                    Utility.MoveFile($"{folder}\\{fileName}", $"{folder}\\DONE\\{fileName}");
                }
            }
            catch(Exception ex)
            {
                Utility.SaveLog(processName, "-", file, ex.Message, 0);
                Utility.MoveFile($"{folder}\\{fileName}", $"{folder}\\ERROR\\{fileName}");
            }
        }

        #endregion
        public void StoreLog(LogDigiSignModel data)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_LogDigiSign_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Document_Id", data.Document_Id);
                db.AddInParameter(db.cmd, "File_Path", data.File_Path);
                db.AddInParameter(db.cmd, "File_Name", data.File_Name);
                db.AddInParameter(db.cmd, "Status", data.Status);
                db.AddInParameter(db.cmd, "Sys_Message", data.Sys_Message);

                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public int SaveFeedbackMIRO(string[] data)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPFeedbackMIRONonCommercial_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data[M_IDX_NintexNo]);
                db.AddInParameter(db.cmd, "MIRO_No", data[M_IDX_MIRONo]);
                db.AddInParameter(db.cmd, "MIRO_Year", data[M_IDX_MIROYear]);
                db.AddInParameter(db.cmd, "Status", data[M_IDX_Status]);
                db.AddInParameter(db.cmd, "Document_No", data[M_IDX_DocumentNo]);
                db.AddInParameter(db.cmd, "Document_Year", data[M_IDX_DocumentYear]);
                db.AddInParameter(db.cmd, "MIRO_Date", data[M_IDX_MIRODate]);

                //25 Oct 2023
                db.AddInParameter(db.cmd, "Due_Date", Utility.GetValueFromArray(data, M_IDX_DueDate));
                db.AddInParameter(db.cmd, "Document_SAP_Date", Utility.GetValueFromArray(data, M_IDX_DocumentSAPDate));


                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                foreach (DataRow row in dt.Rows)
                {
                    int Item_ID = Utility.GetIntValue(row, "Item_ID");
                    return Item_ID;
                }
                return 0;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void SaveFeedbackMIRONew(string[] data, out int Item_ID, out bool Is_New)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPFeedbackMIRONonCommercial_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data[M_IDX_NintexNo]);
                db.AddInParameter(db.cmd, "MIRO_No", data[M_IDX_MIRONo]);
                db.AddInParameter(db.cmd, "MIRO_Year", data[M_IDX_MIROYear]);
                db.AddInParameter(db.cmd, "Status", data[M_IDX_Status]);
                db.AddInParameter(db.cmd, "Document_No", data[M_IDX_DocumentNo]);
                db.AddInParameter(db.cmd, "Document_Year", data[M_IDX_DocumentYear]);
                db.AddInParameter(db.cmd, "MIRO_Date", data[M_IDX_MIRODate]);

                //25 Oct 2023
                db.AddInParameter(db.cmd, "Due_Date", Utility.GetValueFromArray(data, M_IDX_DueDate));
                db.AddInParameter(db.cmd, "Document_SAP_Date", Utility.GetValueFromArray(data, M_IDX_DocumentSAPDate));


                reader = db.cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                Item_ID = 0;
                Is_New = false;

                foreach (DataRow row in dt.Rows)
                {
                    Item_ID = Utility.GetIntValue(row, "Item_ID");
                    Is_New = Utility.GetBoolValue(row, "Is_New");
                }
            }
            catch(Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }

        }

        public void SavePOGR(string[] data)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPNonCommercialPODataGR_Save";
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

        public void SaveFeedbackPOCreate(string[] data)
        {
            try
            {

                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPFeedbackPONOnCommercialCreate_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data[POC_IDX_NintexNo]);
                db.AddInParameter(db.cmd, "Document_No", data[POC_IDX_DocumentNo]);
                db.AddInParameter(db.cmd, "Date_Process", data[POC_IDX_DateProcess]);
                db.AddInParameter(db.cmd, "Status", data[POC_IDX_Status]);

                db.cmd.ExecuteNonQuery();
                db.CloseConnection(ref conn);

            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void ProcessPOHeaderSAP(string[] data, string purchasingDoc)
        {
            var savePoResponse = repo.SaveSAPPODataHeader(data, purchasingDoc);
        }

        public void SaveSAPPODataHeader(string[] data, string Purch_Docs)
        {
            try
            {
                DataTable dtSAP = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPNonCommercialPODataHeader_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Purchasing_Document", data[PH_IDX_PurchasingDoc].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Nintex_No", data[PH_IDX_Nintex_No].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Company_Code", data[PH_IDX_CompanyCode].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Purchasing_Document_Type", data[PH_IDX_PurchasingDocType].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Created_Date", data[PH_IDX_CreatedDate].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Vendor", data[PH_IDX_Vendor].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Document_Date", data[PH_IDX_DocumentDate].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Release_Group", data[PH_IDX_ReleaseGroup].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Release_Strategy", data[PH_IDX_ReleaseStrategy].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Total_Val_Upon_Release", data[PH_IDX_TotalVal].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Currency", data[PH_IDX_Currency].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Exchange_Rate", data[PH_IDX_ExchRate].TrimStart().TrimEnd());
                //db.cmd.ExecuteNonQuery();

                reader = db.cmd.ExecuteReader();
                dtSAP.Load(reader);


                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                string Vendor_Name = ""; int Item_ID = 0; string Form_No = ""; int Is_New = -1;

                foreach (DataRow row in dtSAP.Rows)
                {
                    Vendor_Name = Utility.GetStringValue(row, "Vendor_Name");
                    Item_ID = Utility.GetIntValue(row, "Item_ID");
                    Form_No = Utility.GetStringValue(row, "Nintex_No");
                    Is_New = Utility.GetIntValue(row, "Is_New");
                }

                //PO Release for PO Contract
                if (Form_No.ToUpper().Contains("PC"))
                {
                    //new POContractController().POContractGeneratePORelease(Form_No);
                    new POContractController().DevPOContractGeneratePORelease(Form_No);
                }
                else
                {
                    if (Item_ID > 0)
                    {
                        if(Is_New == 1)
                        {
                            new POReleaseController().UpdateVendorInfo(Item_ID, Vendor_Name, Purch_Docs);
                        }
                        else if(Is_New == 0)
                        {
                            new POReleaseController().UpdateVendorInfo8443(Item_ID, Vendor_Name, Purch_Docs);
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

        public void SaveSAPPODataDetail(string[] data)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPNonCommercialPODataDetail_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Purchasing_Document", data[PD_IDX_PurchasingDoc].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Item", data[PD_IDX_Item].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Material", data[PD_IDX_Material].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Short_Text", data[PD_IDX_ShortText].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Company", data[PD_IDX_Company].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Plant", data[PD_IDX_Plant].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Req_Tracking_Number", data[PD_IDX_ReqTrackNum].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Material_Group", data[PD_IDX_MaterialGroup].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Order_Qty", data[PD_IDX_OrderQty].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Order_Unit", data[PD_IDX_OrderUnit].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Net_Order_Price", data[PD_IDX_NetOrderPrice].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Price_Unit", data[PD_IDX_PriceUnit].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Gross_Order_Value", data[PD_IDX_GrossOrderValue].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Acct_Assignment_Cat", data[PD_IDX_AcctAssignmentCat].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Purchase_Requisition", data[PD_IDX_PurchaseReq].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Item_Of_Requisition", data[PD_IDX_ItemOfReq].TrimStart().TrimEnd());
                db.AddInParameter(db.cmd, "Material_Type", data[PD_IDX_MaterialType].TrimStart().TrimEnd());
                db.cmd.ExecuteNonQuery();

                db.CloseConnection(ref conn);
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        #region Feedback PO Create

        public void ReadEachFileFeedbackPOCreate(string folder, string file)
        {
            string fileName = Path.GetFileName(file);
            string processName = "Read Feedback PO Create";
            try
            {
                string[] lines = File.ReadAllLines(file);
                foreach (string line in lines)
                {
                    string[] splitData = line.Split(';');
                    repo.SaveFeedbackPOCreate(splitData);
                    Utility.SaveLog(processName, splitData[0], file, "", 1);
                }
                Utility.MoveFile($"{folder}\\{fileName}", $"{folder}\\DONE\\{fileName}");
            }
            catch (Exception ex)
            {
                Utility.SaveLog(processName, "-", file, ex.Message, 0);
                Utility.MoveFile($"{folder}\\{fileName}", $"{folder}\\ERROR\\{fileName}");
            }
        }

        public void ReadFeedbackPOCreate(int folderId)
        {
            var folderObj = batchRepo.GetFolderLocation(folderId);
            foreach (var file in Directory.EnumerateFiles(folderObj.Path_Location, "*.txt"))
            {
                ReadEachFileFeedbackPOCreate(folderObj.Path_Location, file);
            }
        }

        public void ReadFeedbackPOCreate(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");

                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            string[] lines = System.IO.File.ReadAllLines(file);
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                SaveFeedbackPOCreate(split_data);

                                Utility.SaveLog("Read Feedback PO Create", split_data[0], file, "", 1);
                                Console.WriteLine(line);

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
                            Utility.SaveLog("Read Feedback PO Create", "-", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #endregion

        public void ReadSAPPOData(string SAPFolderID)
        {
            try
            {
                Console.WriteLine("Read SAP POData file start");
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                int file_count = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    string Purchasing_Document = string.Empty;
                    foreach (string file in Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        if (file_count >= 10) return;
                        string file_name = Path.GetFileName(file);
                        try
                        {
                            if (File.Exists(file))
                            {
                                using (StreamReader rfile = new StreamReader(file))
                                {
                                    string line;
                                    int counter = 0;
                                    while ((line = rfile.ReadLine()) != null)
                                    {
                                        string[] split_data = line.Split(';');
                                        string SAP_PO_No = split_data[0];

                                        if (Purchasing_Document != split_data[0])
                                        {
                                            Purchasing_Document = split_data[0];
                                            SaveSAPPODataHeader(split_data, Purchasing_Document);
                                        }
                                        else
                                        {
                                            SaveSAPPODataDetail(split_data);
                                        }

                                        Utility.SaveLog("Read SAP PO Data", split_data[0], file, "", 1);
                                        Console.WriteLine(line);
                                        counter++;
                                    }
                                    rfile.Close();
                                    Console.WriteLine("Read Done");
                                }
                            }

                            //Process Per file
                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (File.Exists(DoneFilePath))
                            {
                                File.Delete(DoneFilePath);
                            }
                            File.Move(folder + "\\" + file_name, DoneFilePath);
                        }
                        catch (Exception ex)
                        {
                            Utility.SaveLog("Read SAP PO Data", "-", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (File.Exists(ErrorFilePath))
                            {
                                File.Delete(ErrorFilePath);
                            }
                            File.Move(folder + "\\" + file_name, ErrorFilePath);
                            Console.WriteLine(ex.Message);
                        }
                        file_count++;
                    }
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void ProcessDigiSign(string SAPFolderId)
        {
            DataTable dt = new DataTable();
            dt = new BatchController().GetFolderLocation(SAPFolderId);
            foreach (DataRow row in dt.Rows)
            {
                string moduleCode = Utility.GetStringValue(row, "Module_Code");
                string folder = Utility.GetStringValue(row, "Path_Location");
                foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.pdf"))
                {
                    string file_name = System.IO.Path.GetFileName(file);
                    string file_name_without_ext = System.IO.Path.GetFileNameWithoutExtension(file);
                    LogDigiSignModel log = new LogDigiSignModel();
                    try
                    {
                        string sys_msg = "Bypass DigiSign";
                        log.Sys_Message = sys_msg;
                        log.Status = 1;
                        log.File_Name = file_name;
                        log.Document_Id = file_name_without_ext;
                        log.File_Path = file;

                        //IF SAP Feedback Created then process DIGISIGN
                        //Note for Ken: Add Logic for SUBCON
                        Console.WriteLine(file_name_without_ext + " - " + file);

                        try
                        {
                            new DownloadMitraController().NotifDownloadResult(moduleCode, file, file_name, file_name_without_ext);

                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (System.IO.File.Exists(DoneFilePath))
                            {
                                System.IO.File.Delete(DoneFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, DoneFilePath);
                        }
                        catch (Exception ex)
                        {
                            log.Status = 0;
                            log.Sys_Message = ex.Message;
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Status = 0;
                        log.Sys_Message = ex.Message;
                        string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                        if (System.IO.File.Exists(ErrorFilePath))
                        {
                            System.IO.File.Delete(ErrorFilePath);
                        }
                        System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);

                    }
                    finally
                    {
                        StoreLog(log);
                    }
                }
            }
        }

        public List<Reprocess_DigiSign_Model> GetPendingDigiSignReprocessList()
        {
            try
            {
                using (var _conn = new SqlConnection(Utility.GetSqlConnection()))
                {
                    _conn.Open();
                    using (var cmd = new SqlCommand("usp_PORelease_ReprosesDigisign", _conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using(var reader = cmd.ExecuteReader())
                        {
                            DataTable data = new DataTable();
                            data.Load(reader);
                            return Utility.ConvertDataTableToList<Reprocess_DigiSign_Model>(data);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"[GetPendingDigiSignReprocessList] Error: {ex.Message}");
                return new List<Reprocess_DigiSign_Model>();
            }
        }

        public void POReleaseHeader_UpdateDigiSign(string Purchasing_Document, int Header_ID)
        {
            try
            {
                using(var _conn = new SqlConnection(Utility.GetSqlConnection()))
                {
                    _conn.Open();
                    var query = "UPDATE POReleaseHeader SET Purchasing_Document = @purch WHERE ID = @ID";
                    using(var cmd = new SqlCommand(query, _conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@purch", Purchasing_Document);
                        cmd.Parameters.AddWithValue("@ID", Header_ID);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void Reprocess_DigiSign()
        {
            try
            {
                var listPendingData = GetPendingDigiSignReprocessList();
                if (listPendingData.Count == 0) return;
                foreach(var data in listPendingData)
                {
                    POReleaseHeader_UpdateDigiSign(data.Purchasing_Document, data.Header_ID);
                    new POHeaderController().Notif_Via_Workflow("PO Release", data.Item_ID, "", data.DigiSign_Attachment_Url, data.Purchasing_Document);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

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
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            string[] lines = System.IO.File.ReadAllLines(file);
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                //int item_id = SaveFeedbackMIRO(split_data);
                                int item_id = 0; bool Is_New = false;
                                SaveFeedbackMIRONew(split_data, out item_id, out Is_New);
                                if (split_data[M_IDX_Status].ToUpper().Contains("SUCCESS"))
                                {
                                    if (item_id > 0)
                                    {
                                        if (Is_New)
                                        {
                                            new POHeaderController().Notif_MIRO(item_id, "2");
                                        }
                                        else
                                        {
                                            new POHeaderController().Notif_MIRO8443(item_id, "2");
                                        }
                                    }
                                }

                                Utility.SaveLog("Read Feedback MIRO Non Commercials", split_data[0], file, "", 1);
                                Console.WriteLine(line);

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
                            Utility.SaveLog("Read Feedback MIRO Non Commercials", "-", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void ReadSAPPOGR(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = System.IO.Path.GetFileName(file);
                        try
                        {
                            string[] lines = System.IO.File.ReadAllLines(file);
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                SavePOGR(split_data);


                                Utility.SaveLog("Read PO Non Comm GR", split_data[0], file, "", 1);
                                Console.WriteLine(line);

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
                            Utility.SaveLog("Read PO Non Comm GR", "-", file, ex.Message, 0);
                            string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                            if (System.IO.File.Exists(ErrorFilePath))
                            {
                                System.IO.File.Delete(ErrorFilePath);
                            }
                            System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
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

        public void ReadSAPPOGR(int SAPFolderID)
        {
            using (var _conn = new SqlConnection(db.GetSQLConnectionString()))
            {
                _conn.Open();
                var folder = batch.GetFolderLocation(SAPFolderID, _conn);
                string destinationPath = string.Empty;
                foreach (string file in Directory.EnumerateFiles(folder.Path_Location, "*.txt"))
                {
                    string file_name = Path.GetFileName(file);
                    try
                    {
                        ProcessFileGR(folder.Path_Location, file, _conn);
                        destinationPath = Path.Combine(folder.Path_Location, "DONE", file_name);
                    }
                    catch (Exception ex)
                    {
                        Utility.SaveLog("Read PO Non Comm GR", "-", file, ex.Message, 0, _conn);
                        destinationPath = Path.Combine(folder.Path_Location, "ERROR", file_name);
                        throw;
                    }
                    finally
                    {
                        batch.MoveFile(destinationPath, file);
                    }
                }

            }
        }

        public void ProcessFileGR(string folder, string file, SqlConnection _conn)
        {
            var po_numbers = new HashSet<string>();
            string process_name = "Read PO Non Comm GR";
            string[] lines = File.ReadAllLines(file);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] split_data = line.Split(';');
                repo.SavePOGR(split_data, _conn);
                Utility.SaveLog(process_name, split_data[0], file, "", 1, _conn);
                po_numbers.Add(split_data[1]);
            }

            foreach (var no in po_numbers)
            {
                poRelease.ResumeApproval(no, _conn);
            }
        }

        public void SaveFeedbackRelease(string[] data, out int Item_ID, out int Processed, out bool Is_New)
        {
            try
            {
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "usp_SAPFeedbackPORelease_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Nintex_No", data[R_IDX_NintexNo]);
                db.AddInParameter(db.cmd, "PO_No", data[R_IDX_PONo]);
                db.AddInParameter(db.cmd, "Release_Code", data[R_IDX_ReleaseCode]);
                db.AddInParameter(db.cmd, "Status", data[R_IDX_Status]);

                reader = db.cmd.ExecuteReader();
                DataTable dtx = new DataTable();
                dtx.Load(reader);

                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                Item_ID = 0;
                Processed = 0;
                Is_New = false;

                foreach (DataRow row in dtx.Rows)
                {
                    Item_ID = Utility.GetIntValue(row, "Item_ID");
                    Processed = Utility.GetIntValue(row, "Processed");
                    Is_New = Utility.GetBoolValue(row, "Is_New");
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }
        #region Index Feedback SAP Service Cost
        public int F_LC_IDX_NintexNo = 0;
        public int F_LC_IDX_InvoiceDocNum = 1;
        public int F_LC_IDX_FiscalYear = 2;
        public int F_LC_IDX_MIRO_No = 3;
        public int F_LC_IDX_PostingDate = 4;
        public int F_LC_IDX_DocumentDate = 5;
        public int F_LC_IDX_EntryDate = 6;
        public int F_LC_IDX_PostingTime = 7;
        #endregion
        public void SaveFeedbackSAP_ServiceCost(string[] data)
        {
            try
            {
                DataTable dtx = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.[usp_SAPFeedbackServiceCost_SaveUpdate]";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", data[F_LC_IDX_NintexNo]);
                db.AddInParameter(db.cmd, "Invoice_Document_No", data[F_LC_IDX_InvoiceDocNum]);
                db.AddInParameter(db.cmd, "Fiscal_Year", data[F_LC_IDX_FiscalYear]);
                db.AddInParameter(db.cmd, "Posting_Date", data[F_LC_IDX_PostingDate]);
                db.AddInParameter(db.cmd, "Document_Date", data[F_LC_IDX_DocumentDate]);
                db.AddInParameter(db.cmd, "Entry_Date", data[F_LC_IDX_EntryDate]);
                db.AddInParameter(db.cmd, "Posting_Time", data[F_LC_IDX_PostingTime]);
                db.AddInParameter(db.cmd, "MIRO_No", data[F_LC_IDX_MIRO_No]);

                reader = db.cmd.ExecuteReader();
                dtx.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                //foreach (DataRow row in dtx.Rows)
                //{
                //    int ItemID = Utility.GetIntValue(row, "Item_ID");
                //    new ServiceCostController().NotifAccountingMIRO(ItemID, data[F_LC_IDX_MIRO_No], data[F_LC_IDX_NintexNo]);
                //}
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }


        public void ReadFeedbackSAP_ServiceCost()
        {
            try
            {
                string folder = util.GetConfigValue("NetworkPath");
                folder += @"\LC\SAP Feedback";

                foreach (string file in System.IO.Directory.EnumerateFiles(folder, "*.txt"))
                {
                    string file_name = System.IO.Path.GetFileName(file);
                    try
                    {
                        string[] lines = System.IO.File.ReadAllLines(file);
                        foreach (string line in lines)
                        {
                            string[] split_data = line.Split(';');

                            #region Read & Save
                            SaveFeedbackSAP_ServiceCost(split_data);
                            #endregion

                            Utility.SaveLog("Read Feedback SAP LC", split_data[0], file, "", 1);
                            Console.WriteLine(line);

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
                        Utility.SaveLog("Read Feedback SAP LC", "", file, ex.Message, 0);
                        string ErrorFilePath = folder + "\\ERROR\\" + file_name;
                        if (System.IO.File.Exists(ErrorFilePath))
                        {
                            System.IO.File.Delete(ErrorFilePath);
                        }
                        System.IO.File.Move(folder + "\\" + file_name, ErrorFilePath);
                    }

                }
            }
            catch (Exception ex)
            {
                Utility.SaveLog("Read Feedback SAP LC - ReadAllLines", "", "", ex.Message, 0);
            }
        }


        public void ReadFeedbackPORelease(string SAPFolderID)
        {
            try
            {
                dt = new DataTable();
                dt = new BatchController().GetFolderLocation(SAPFolderID);
                int i = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string moduleCode = Utility.GetStringValue(row, "Module_Code");
                    string folder = Utility.GetStringValue(row, "Path_Location");
                    foreach (string file in Directory.EnumerateFiles(folder, "*.txt"))
                    {
                        string file_name = Path.GetFileName(file);
                        if (i == 20)
                        {
                            return;
                        }
                        try
                        {
                            string[] lines = File.ReadAllLines(file);
                            foreach (string line in lines)
                            {
                                string[] split_data = line.Split(';');
                                int Item_ID = 0; int Processed = 0; bool Is_New = false;
                                SaveFeedbackRelease(split_data, out Item_ID, out Processed, out Is_New);

                                if (Item_ID > 0 && Processed > 0)
                                {
                                    Console.WriteLine(split_data[0] + " already processed");
                                }

                                if (split_data[R_IDX_Status].ToUpper().Contains("SUCCESS"))
                                {
                                    if (Item_ID > 0 && Processed == 0 && Is_New)
                                    {
                                        new POReleaseController().ResumeApproval(Item_ID);
                                    }
                                    else if(Item_ID > 0 && Processed == 0 && !Is_New)
                                    {
                                        new POReleaseController().ResumeApproval8443(Item_ID);
                                    }
                                }


                                Utility.SaveLog("Read Feedback Release Group Non Commercials", split_data[0], file, "", 1);
                                Console.WriteLine(line);

                            }
                            string DoneFilePath = folder + "\\DONE\\" + file_name;
                            if (File.Exists(DoneFilePath))
                            {
                                File.Delete(DoneFilePath);
                            }
                            File.Move(folder + "\\" + file_name, DoneFilePath);
                        }
                        catch (Exception ex)
                        {
                            Utility.SaveLog("Read Feedback PO Non Commercials", "-", file, ex.Message, 0);
                            string errorFilePath = folder + "\\ERROR\\" + file_name;
                            if (File.Exists(errorFilePath))
                            {
                                File.Delete(errorFilePath);
                            }
                            File.Move(folder + "\\" + file_name, errorFilePath);
                        }
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void ReadFeedbackPORelease(int SAPFolderID)
        {
            using (var _conn = new SqlConnection(Utility.GetSqlConnection()))
            {
                int i = 0;
                _conn.Open();
                var folderObj = batch.GetFolderLocation(SAPFolderID, _conn);
                foreach (string file in Directory.EnumerateFiles(folderObj.Path_Location, "*.txt"))
                {
                    string file_name = Path.GetFileName(file);
                    string sourceFilePath = folderObj.Path_Location + "\\" + file_name;
                    string moveFilePath = string.Empty;
                    string processName = "Read Feedback Release Group Non Commercials";
                    string nintexNo = string.Empty;
                    string message = string.Empty;
                    int status = 0;
                    if (i == 5) break;
                    i++;
                    try
                    {
                        string[] lines = File.ReadAllLines(file);
                        string[] split_data = lines[0].Split(';');
                        repo.SaveFeedbackRelease(split_data, _conn);
                        moveFilePath = folderObj.Path_Location + "\\DONE\\" + file_name;
                        nintexNo = split_data[0];
                        message = string.Empty;
                        status = 1;
                    }
                    catch (Exception ex)
                    {
                        moveFilePath = folderObj.Path_Location + "\\ERROR\\" + file_name;
                        nintexNo = "-";
                        message = ex.Message;
                        status = 0;
                    }
                    finally
                    {
                        Utility.SaveLog(processName, nintexNo, file, message, status, _conn);
                        batch.MoveFile(moveFilePath, sourceFilePath);
                    }
                }
            }
        }




    }
}