using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using Daikin.JobSchedulersLogic.Repository;
using Daikin.JobSchedulersLogic.SharePointService;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class POContractController
    {
        private readonly DatabaseManager db = new DatabaseManager();
        SqlConnection conn = new SqlConnection();
        SqlDataReader reader = null;
        DataTable dt = new DataTable();
        SharePointManager sp = new SharePointManager();
        public string SPList = "Non Commercials";
        private readonly POContractRepository repo;
        private readonly NonCommercialSpService spService = new NonCommercialSpService();

        public POContractController()
        {
            repo = new POContractRepository(db);
        }

        public List<POContractAttachment> GetContractAttachment(int Header_Id)
        {
            try
            {
                dt = new DataTable();
                #region Validasi Contract No
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_ContractAttachment_List";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();
                db.AddInParameter(db.cmd, "Header_Id", Header_Id); //Parameter Contract No

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);
                #endregion

                POContractAttachment data = new POContractAttachment();


                if (dt.Rows.Count > 0)
                {
                    return Utility.ConvertDataTableToList<POContractAttachment>(dt);
                }
                else
                {
                    return new List<POContractAttachment>();
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public POContractHeader GetDataPOContractHeader1(string formNo)
        {
            var data = repo.GetPOContract(formNo);
            return data;
        }

        public POContractHeader GetDataPOContractHeader(string Form_No)
        {
            POContractHeader listOption = new POContractHeader();
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_POContractHeader_GetData";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Form_No", Form_No);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                if (dt.Rows.Count > 0)
                {
                    listOption = Utility.ConvertDataTableToList<POContractHeader>(dt)[0];

                    listOption.Detail = GetDetail(listOption.ID);
                }
                else
                {
                    listOption = new POContractHeader();
                }

                return listOption;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<POContractDetail> GetDetail(int Header_ID)
        {
            List<POContractDetail> listOption = new List<POContractDetail>();
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_POContractDetail_ListByID";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Header_ID", Header_ID);
                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                POContractDetail data = new POContractDetail();

                foreach (DataRow row in dt.Rows)
                {
                    data = new POContractDetail();

                    data.Contract_ID = Convert.ToInt32(row["Contract_ID"]);
                    data.Contract_No = Convert.ToString(row["Contract_No"]);
                    data.Create_PO_From_Period = Convert.ToDateTime(row["Create_PO_From_Period"]);
                    data.Create_PO_To_Period = Convert.ToDateTime(row["Create_PO_To_Period"]);
                    data.Created_Date = Convert.ToDateTime(row["Created_Date"]);
                    data.Form_No = Convert.ToString(row["Form_No"]);
                    data.Header_ID = Convert.ToInt32(row["Header_ID"]);
                    data.Internal_Order_Code = Convert.ToString(row["Internal_Order_Code"]);
                    data.Internal_Order_Name = Convert.ToString(row["Internal_Order_Name"]);
                    data.ID = Convert.ToInt32(row["ID"]);
                    data.No = Convert.ToInt32(row["No"]);
                    data.Show = Convert.ToBoolean(0);
                    data.Period_Start = Convert.ToDateTime(row["Period_Start"]);
                    data.Period_End = Convert.ToDateTime(row["Period_End"]);
                    data.Remarks_Contract = Convert.ToString(row["Remarks_Contract"]);

                    data.Materials = GetMaterial(Convert.ToInt32(row["ID"]));
                    data.Attachments = GetContractAttachment(Convert.ToInt32(row["Contract_ID"]));

                    listOption.Add(data);
                }

                return listOption;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public List<POContractMaterial> GetMaterial(int Detail_ID)
        {
            List<POContractMaterial> listOption = new List<POContractMaterial>();
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_POContractMaterial_ListByID";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Detail_ID", Detail_ID);
                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                if (dt.Rows.Count > 0)
                {
                    listOption = Utility.ConvertDataTableToList<POContractMaterial>(dt);
                }
                else
                {
                    listOption = new List<POContractMaterial>();
                }

                return listOption;
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public void DevPOContractGeneratePORelease(string Form_No)
        {
            POReleaseHeader data = new POReleaseHeader();
            try
            {
                string SiteUrl = Utility.SpSiteUrl;
                bool isNew = SiteUrl.Contains("3473");
                var Header = GetDataPOContractHeader(Form_No);
                data.Form_No = Header.Form_No.Replace("PC", "RC");

                data.Item_ID = DevSaveSPListPORelease(SiteUrl, Header, data, "-"); //1 Trigger WF

                var SAPData = GetDataSAPNonCommercialPODataHeader(Form_No);
                data.Purchasing_Document = SAPData.Purchasing_Document;
                data.Company_Code = SAPData.Company_Code;
                data.Purchasing_Doc_Type = SAPData.Purchasing_Doc_Type;
                data.Release_Group = SAPData.Release_Group;
                data.Release_Strategy = SAPData.Release_Strategy;

                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_POReleaseHeader_Save";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Form_No", data.Form_No);
                db.AddInParameter(db.cmd, "Procurement_Department", Header.Procurement_Department);
                db.AddInParameter(db.cmd, "Branch", Header.Branch);
                db.AddInParameter(db.cmd, "Vendor_Code", Header.Vendor_Code);
                db.AddInParameter(db.cmd, "Vendor_Name", Header.Vendor_Name);
                db.AddInParameter(db.cmd, "PO_Header_ID", Header.ID);
                db.AddInParameter(db.cmd, "PO_Item_ID", Header.Item_ID);
                db.AddInParameter(db.cmd, "PO_No", Header.Form_No);
                db.AddInParameter(db.cmd, "Requester_Name", Header.Requester_Name);
                db.AddInParameter(db.cmd, "Requester_Email", Header.Requester_Email);
                db.AddInParameter(db.cmd, "Requester_Department", Header.Requester_Department);

                db.AddInParameter(db.cmd, "Purchasing_Document", data.Purchasing_Document);
                db.AddInParameter(db.cmd, "Company_Code", data.Company_Code);
                db.AddInParameter(db.cmd, "Purchasing_Doc_Type ", data.Purchasing_Doc_Type);
                db.AddInParameter(db.cmd, "Release_Group", data.Release_Group);
                db.AddInParameter(db.cmd, "Release_Strategy", data.Release_Strategy);

                db.AddInParameter(db.cmd, "PIC_Team", Header.PIC_Team);
                db.AddInParameter(db.cmd, "Created_By", Header.Created_By);
                db.AddInParameter(db.cmd, "Modified_By", Header.Modified_By);
                db.AddInParameter(db.cmd, "Item_ID", data.Item_ID);
                db.AddInParameter(db.cmd, "Is_New", isNew);
                int Header_ID = Convert.ToInt32(db.cmd.ExecuteScalar());
                data.ID = Header_ID;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SAPNonCommercialPODataHeader GetDataSAPNonCommercialPODataHeader(string Form_No)
        {
            try
            {
                dt = new DataTable();
                db.OpenConnection(ref conn);
                db.cmd.CommandText = "dbo.usp_SAPNonCommercialPODataHeader_getbyid";
                db.cmd.CommandType = CommandType.StoredProcedure;
                db.cmd.Parameters.Clear();

                db.AddInParameter(db.cmd, "Nintex_No", Form_No);

                reader = db.cmd.ExecuteReader();
                dt.Load(reader);
                db.CloseDataReader(reader);
                db.CloseConnection(ref conn);

                if (dt.Rows.Count > 0)
                {
                    return Utility.ConvertDataTableToList<SAPNonCommercialPODataHeader>(dt)[0];
                }
                else
                {
                    return new SAPNonCommercialPODataHeader();
                }
            }
            catch (Exception ex)
            {
                db.CloseConnection(ref conn);
                throw ex;
            }
        }

        public int DevSaveSPListPORelease(string SiteUrl, POContractHeader Header, POReleaseHeader data, string Status)
        {
            try
            {
                int ListItemId = new POReleaseController().GetItemIDByFormNo(data.Form_No);
                SPWeb web = new SPSite(SiteUrl).OpenWeb();
                SPList list = web.Lists["PO Release"];
                web.AllowUnsafeUpdates = true;

                SPListItem item;
                string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version />";
                xml += "<Items>";
                xml += "<Item>";
                xml += "<m_DocType type=\"System.String\">Invoice</m_DocType>";
                xml += "<m_atc type=\"System.String\"></m_atc>";
                xml += "</Item>";
                xml += "</Items>";
                xml += "</RepeaterData> ";

                if (ListItemId == 0)
                {
                    item = list.Items.Add();
                    item["Title"] = data.Form_No;

                    item["Request Date"] = DateTime.Now.ToString("M-d-yyyy");
                    item["Requester Branch"] = Header.Branch;
                    item["Module"] = "M018";
                    item["Procurement_x0020_Department"] = Header.Procurement_Department;
                    item["Request No"] = data.Form_No;
                    item["PO Number"] = Header.Form_No;
                    item["Current Layer"] = "0";
                    item["Details"] = GenerateXML_PORelease(Header.Detail[0].Materials);
                    item["Mandatory Attachment"] = xml;
                    item["Grand Total"] = 0;
                    item["Disc Amount"] = 0;
                    item["Purchasing Document"] = Header.Purchasing_Document;
                    item["Form Status"] = "Start";
                    item["Approval Status"] = "1";
                    item["Total Tax Base Amount"] = "0";
                    item["Total VAT Amount"] = "0";
                    item["Vendor Appointed"] = Header.Vendor_Name;
                    item["DigiSign_x0020_Attachment_x0020_"] = Header.DigiSign_Attachment_Url;
                    item["Creator"] = Header.Created_By;
                }
                else
                {
                    item = list.GetItemById(ListItemId);
                    if (data.ID > 0) item["Transaction ID"] = data.ID;
                    item["Grand Total"] = 0;
                }
                item.Update();
                ListItemId = item.ID;
                web.AllowUnsafeUpdates = false;

                return ListItemId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GenerateXML_PORelease(List<POContractMaterial> idList)
        {
            string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><RepeaterData><Version/><Items>";
            int seq = 1;
            foreach (POContractMaterial data in idList)
            {
                var WHT = (Convert.ToInt32(data.WHT) == 1) ? "WHT" : "Non WHT";
                int Contract_Amount = Convert.ToInt32(data.WHT) / Convert.ToInt32(data.Qty);
                xml += "<Item>";
                xml += "<No type=\"System.String\">" + seq.ToString() + "</No>";
                xml += "<Item_Text type=\"System.String\">" + SecurityElement.Escape(data.Text) + "</Item_Text>";
                xml += "<ddl_MaterialAnaplan type=\"System.String\">" + SecurityElement.Escape(data.Material_Number) + " " + SecurityElement.Escape(data.Material_Name) + "</ddl_MaterialAnaplan>";
                xml += "<GL type=\"System.String\">" + SecurityElement.Escape(data.GL_Description) + "</GL>";
                xml += "<ddl_CostCenter type=\"System.String\">" + SecurityElement.Escape(data.Cost_Center) + "</ddl_CostCenter>";
                xml += "<Tax_Type type=\"System.String\">" + SecurityElement.Escape(WHT) + "</Tax_Type>";
                xml += "<Qty type=\"System.String\">" + data.Qty + "</Qty>";
                xml += "<Unit_Price type=\"System.Double\">" + Contract_Amount.ToString() + "</Unit_Price>";
                xml += "<Currency type=\"System.String\">IDR</Currency>";
                xml += "<cvAmount type=\"System.Double\">" + data.Contract_Amount + "</cvAmount>";
                xml += "<cost_center_code type=\"System.String\">" + SecurityElement.Escape(data.Cost_Center) + "</cost_center_code>";
                xml += "<cost_center_combine type=\"System.String\">" + SecurityElement.Escape(data.Cost_Center) + "</cost_center_combine>";
                xml += "<cost_center_input type=\"System.String\">" + SecurityElement.Escape(data.Cost_Center) + "</cost_center_input>";
                xml += "<Material_Anaplan_Name type=\"System.String\">" + SecurityElement.Escape(data.Material_Number) + " " + SecurityElement.Escape(data.Material_Name) + "</Material_Anaplan_Name>";
                xml += "<material_anaplan_code type=\"System.String\">" + SecurityElement.Escape(data.Material_Number) + "</material_anaplan_code>";
                xml += "<Amount type=\"System.String\">" + data.Contract_Amount + "</Amount>";
                xml += "</Item>";
                seq++;
            }

            xml += "</Items></RepeaterData>";

            return xml;
        }

    }
}
