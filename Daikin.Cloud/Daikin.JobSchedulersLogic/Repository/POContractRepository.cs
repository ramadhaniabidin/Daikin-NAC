using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Repository
{
    public class POContractRepository
    {
        private readonly DatabaseManager db;
        private readonly string connString;

        public POContractRepository(DatabaseManager db)
        {
            this.db = db;
            connString = db.GetSQLConnectionString();
        }

        public POContractHeader GetPOContract(string formNo)
        {
            using (var con = new SqlConnection(connString))
            {
                con.Open();
                var header = GetPOContractHeader(formNo, con);
                header.Detail = GetDetail(header.ID, con);
                return header;
            }
        }

        public POContractHeader GetPOContractHeader(string formNo, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_POContractHeader_GetData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", formNo);
                using(var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<POContractHeader>(reader);
                    return list.Count >= 1 ? list[0] : new POContractHeader();
                }
            }
        }

        public List<POContractDetail> GetDetail(int headerId, SqlConnection con)
        {
            var list = new List<POContractDetail>();
            using (var cmd = new SqlCommand("usp_POContractDetail_ListByID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_ID", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var detailId = reader.GetInt32(reader.GetOrdinal("ID"));
                        var contractId = reader.GetInt32(reader.GetOrdinal("Contract_ID"));
                        list.Add(new POContractDetail
                        {
                            Contract_ID = contractId,
                            Contract_No = reader.GetString(reader.GetOrdinal("Contract_No")),
                            Create_PO_From_Period = reader.GetDateTime(reader.GetOrdinal("Create_PO_From_Period")),
                            Create_PO_To_Period = reader.GetDateTime(reader.GetOrdinal("Create_PO_To_Period")),
                            Created_Date = reader.GetDateTime(reader.GetOrdinal("Created_Date")),
                            Form_No = reader.GetString(reader.GetOrdinal("Form_No")),
                            Header_ID = reader.GetInt32(reader.GetOrdinal("Header_ID")),
                            Internal_Order_Code = reader.GetString(reader.GetOrdinal("Internal_Order_Code")),
                            Internal_Order_Name = reader.GetString(reader.GetOrdinal("Internal_Order_Name")),
                            ID = detailId,
                            No = reader.GetInt32(reader.GetOrdinal("No")),
                            Show = false,
                            Period_Start = reader.GetDateTime(reader.GetOrdinal("Period_Start")),
                            Period_End = reader.GetDateTime(reader.GetOrdinal("Period_End")),
                            Remarks_Contract = reader.GetString(reader.GetOrdinal("Remarks_Contract")),
                            Materials = GetMaterial(detailId, con),
                            Attachments = GetContractAttachment(contractId, con)
                    });
                    }
                }
            }
            return list;
        }

        public List<POContractMaterial> GetMaterial(int detailId, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_POContractMaterial_ListByID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Detail_ID", detailId);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<POContractMaterial>(reader);
                    return list.Count >= 1 ? list : new List<POContractMaterial>();
                }
            }
        }

        public List<POContractAttachment> GetContractAttachment(int headerId, SqlConnection con)
        {
            using (var cmd = new SqlCommand("usp_ContractAttachment_List", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Header_Id", headerId);
                using (var reader = cmd.ExecuteReader())
                {
                    var list = Utility.MapReaderToList<POContractAttachment>(reader);
                    return list.Count >= 1 ? list : new List<POContractAttachment>();
                }
            }
        }

        public void GeneratePORelease(POContractHeader pcHeader, POReleaseHeader payload)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("usp_POReleaseHeader_Save", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                db.AddInParameter(cmd, "Form_No", payload.Form_No);
                db.AddInParameter(cmd, "Procurement_Department", pcHeader.Procurement_Department);
                db.AddInParameter(cmd, "Branch", pcHeader.Branch);
                db.AddInParameter(cmd, "Vendor_Code", pcHeader.Vendor_Code);
                db.AddInParameter(cmd, "Vendor_Name", pcHeader.Vendor_Name);
                db.AddInParameter(cmd, "PO_Header_ID", pcHeader.ID);
                db.AddInParameter(cmd, "PO_Item_ID", pcHeader.Item_ID);
                db.AddInParameter(cmd, "PO_No", pcHeader.Form_No);
                db.AddInParameter(cmd, "Requester_Name", pcHeader.Requester_Name);
                db.AddInParameter(cmd, "Requester_Email", pcHeader.Requester_Email);
                db.AddInParameter(cmd, "Requester_Department", pcHeader.Requester_Department);
                db.AddInParameter(cmd, "Purchasing_Document", payload.Purchasing_Document);
                db.AddInParameter(cmd, "Company_Code", payload.Company_Code);
                db.AddInParameter(cmd, "Purchasing_Doc_Type ", payload.Purchasing_Doc_Type);
                db.AddInParameter(cmd, "Release_Group", payload.Release_Group);
                db.AddInParameter(cmd, "Release_Strategy", payload.Release_Strategy);
                db.AddInParameter(cmd, "PIC_Team", pcHeader.PIC_Team);
                db.AddInParameter(cmd, "Created_By", pcHeader.Created_By);
                db.AddInParameter(cmd, "Modified_By", pcHeader.Modified_By);
                db.AddInParameter(cmd, "Item_ID", payload.Item_ID);
                db.AddInParameter(cmd, "Is_New", true);
                cmd.ExecuteReader();
            }
        }
    }
}
