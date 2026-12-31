using Daikin.BusinessLogics.Apps.NonCommercials.Model;
using Daikin.BusinessLogics.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.NonCommercials.Repository
{
    public class POContractRepository
    {
        private readonly DatabaseManager _db;
        private readonly string _connString;
        private readonly string tableHeader = "POContractHeader";
        private readonly string transactionCode = "PC";

        public POContractRepository(DatabaseManager db)
        {
            _db = db;
            _connString = _db.GetSQLConnectionString();
        }

        public List<Master.Model.OptionModel> GetContractRemarks(string Vendor_Code, string Branch, string Procurement_Department)
        {
            var remarks = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_Remarks", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Vendor_Code", Vendor_Code);
                _db.AddInParameter(cmd, "Branch", Branch);
                _db.AddInParameter(cmd, "Procurement_Department", Procurement_Department);
                using (var reader = cmd.ExecuteReader())
                while (reader.Read())
                {
                    remarks.Add(new Master.Model.OptionModel
                    {
                        Code = reader.GetString(reader.GetOrdinal("Contract_No")),
                        Name = reader.GetString(reader.GetOrdinal("Remarks"))
                    });
                }
            }
            return remarks;
        }

        public List<Master.Model.OptionModel> GetMarketingCategories()
        {
            var options = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_MasterMarketingCategory_List", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                while (reader.Read())
                {
                    options.Add(new Master.Model.OptionModel
                    {
                        Code = reader.GetInt32(reader.GetOrdinal("ID")).ToString(),
                        Name = reader.GetString(reader.GetOrdinal("Title"))
                    });
                }
            }
            return options;
        }

        public List<Master.Model.OptionModel> GetContractUserProcDepts()
        {
            var options = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_GetDepartment", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = cmd.ExecuteReader())
                while(reader.Read())
                {
                    options.Add(new Master.Model.OptionModel
                    {
                        Name = reader.GetString(reader.GetOrdinal("Procurement_Department"))
                    });
                }
            }
            return options;
        }

        public List<Master.Model.OptionModel> GetVendor(string ProcurementDepartment, string CurrentUserLogin)
        {
            List<Master.Model.OptionModel> listOption = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_GetVendor", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Procurement_Department", ProcurementDepartment);
                _db.AddInParameter(cmd, "Title", CurrentUserLogin);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listOption.Add(new Master.Model.OptionModel
                        {
                            Code = reader.GetString(reader.GetOrdinal("Vendor_Code")),
                            Name = reader.GetString(reader.GetOrdinal("Vendor_Name"))
                        });
                    }
                }
            }
            return listOption;
        }

        public List<Master.Model.OptionModel> GetBranches(string VendorCode, string ProcurementDepartment, string CurrentUserLogin)
        {
            List<Master.Model.OptionModel> listOption = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_GetBranch", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Vendor_Code", VendorCode);
                _db.AddInParameter(cmd, "Procurement_Department", ProcurementDepartment);
                _db.AddInParameter(cmd, "Title", CurrentUserLogin);
                using (var reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        listOption.Add(new Master.Model.OptionModel
                        {
                            Code = reader.GetString(reader.GetOrdinal("Branch")),
                            Name = reader.GetString(reader.GetOrdinal("Branch"))
                        });
                    }
                }
            }
            return listOption.OrderBy(o => o.Name).ToList();
        }

        public List<Model.POContractAttachment> GetContractAttachment(int Header_Id)
        {
            var list = new List<Model.POContractAttachment>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractAttachment_List", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Header_Id", Header_Id);
                using (var reader = cmd.ExecuteReader())
                {
                    list = Utility.MapReaderToList<Model.POContractAttachment>(reader);
                }
            }
            return list;
        }

        public POContractHeader GetPOContractHeader(string Form_No)
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_POContractHeader_GetData", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Form_No", Form_No);
                using (var _r = cmd.ExecuteReader())
                {
                    var items = Utility.MapReaderToList<POContractHeader>(_r);
                    return items[0];
                }
            }
        }

        public List<POContractDetail> GetPOContractDetail(int Header_ID)
        {
            var details = new List<POContractDetail>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_POContractDetail_ListByID", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Header_ID", Header_ID);
                using (var r = cmd.ExecuteReader())
                {
                    while(r.Read())
                    {
                        var detail = AddPOContractDetailItem(r);
                        details.Add(detail);
                    }
                }
            }
            return details;
        }

        private POContractDetail AddPOContractDetailItem(SqlDataReader reader)
        {
            int contract_id = reader.GetInt32(reader.GetOrdinal("Contract_ID"));
            int detail_id = reader.GetInt32(reader.GetOrdinal("ID"));
            return new POContractDetail
            {
                Contract_ID = contract_id,
                Contract_No = reader.GetString(reader.GetOrdinal("Contract_No")),
                Create_PO_From_Period = reader.GetDateTime(reader.GetOrdinal("Create_PO_From_Period")),
                Create_PO_To_Period = reader.GetDateTime(reader.GetOrdinal("Create_PO_To_Period")),
                Created_Date = reader.GetDateTime(reader.GetOrdinal("Created_Date")),
                Form_No = reader.GetString(reader.GetOrdinal("Form_No")),
                Header_ID = reader.GetInt32(reader.GetOrdinal("Header_ID")),
                Internal_Order_Code = reader.GetString(reader.GetOrdinal("Internal_Order_Code")),
                Internal_Order_Name = reader.GetString(reader.GetOrdinal("Internal_Order_Name")),
                ID = detail_id,
                No = reader.GetInt32(reader.GetOrdinal("No")),
                CT_Number = reader.GetString(reader.GetOrdinal("CT_Number")),
                Show = false,
                Period_Start = reader.GetDateTime(reader.GetOrdinal("Period_Start")),
                Period_End = reader.GetDateTime(reader.GetOrdinal("Period_End")),
                Remarks_Contract = reader.GetString(reader.GetOrdinal("Remarks_Contract")),
            };
        }

        public List<POContractMaterial> GetPOContractMaterial(int Detail_ID)
        {
            var materials = new List<POContractMaterial>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_POContractMaterial_ListByID", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Detail_ID", Detail_ID);
                using (var r = cmd.ExecuteReader())
                {
                    materials = Utility.MapReaderToList<POContractMaterial>(r);
                }
            }
            return materials;
        }

        public POContractDetail GetContract(string Vendor_Code, string Branch, string Contract_No, string Remarks_Contract, string Procurement_Department)
        {
            var contract = new POContractDetail();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_List", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                MapGetContractParameters(cmd, Vendor_Code, Branch, Contract_No, Remarks_Contract, Procurement_Department);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        contract = MapDataReaderToContract(reader);
                    }
                }
            }
            return contract;
        }

        private POContractDetail MapDataReaderToContract(SqlDataReader Reader)
        {
            return new POContractDetail
            {
                ID = 0,
                Contract_ID = Reader.GetInt32(Reader.GetOrdinal("ID")),
                CT_Number = Reader.GetString(Reader.GetOrdinal("CT_Number")),
                Contract_No = Reader.GetString(Reader.GetOrdinal("Contract_No")),
                Remarks_Contract = Reader.GetString(Reader.GetOrdinal("Remarks")),
                Period_Start = Reader.GetDateTime(Reader.GetOrdinal("Period_Start")),
                Period_End = Reader.GetDateTime(Reader.GetOrdinal("Period_End")),
                Internal_Order_Code = Reader.GetString(Reader.GetOrdinal("Internal_Order_Code")),
                Internal_Order_Name = Reader.GetString(Reader.GetOrdinal("Internal_Order_Name"))
            };
        }

        private void MapGetContractParameters(SqlCommand Command, string Vendor_Code, string Branch, string Contract_No, string Remarks_Contract, string Procurement_Department)
        {
            _db.AddInParameter(Command, "Vendor_Code", Vendor_Code); 
            _db.AddInParameter(Command, "Branch", Branch); 
            _db.AddInParameter(Command, "Contract_No", Contract_No); 
            _db.AddInParameter(Command, "Remarks_Contract", Remarks_Contract); 
            _db.AddInParameter(Command, "Procurement_Department", Procurement_Department); 
        }

        public List<POContractMaterial> GetContractDetail(int Header_Id)
        {
            var materials = new List<POContractMaterial>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractDetail_List", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Header_Id", Header_Id);
                using (var reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        materials.Add(MapDataReaderToContractDetail(reader));
                    }
                }
            }
            return materials;
        }

        private POContractMaterial MapDataReaderToContractDetail(SqlDataReader Reader)
        {
            return new POContractMaterial
            {
                Contract_Detail_Id = Reader.GetInt32(Reader.GetOrdinal("ID")),
                Contract_ID = Reader.GetInt32(Reader.GetOrdinal("Header_ID")),
                Contract_No = Reader.GetString(Reader.GetOrdinal("Contract_No")),
                No = Reader.GetInt32(Reader.GetOrdinal("No")),
                Material_Number = Reader.GetString(Reader.GetOrdinal("Material_Number")),
                Material_Name = Reader.GetString(Reader.GetOrdinal("Material_Name")),
                Material_Description = Reader.GetString(Reader.GetOrdinal("Material_Description")),
                GL = Reader.GetString(Reader.GetOrdinal("GL")),
                GL_Description = Reader.GetString(Reader.GetOrdinal("GL_Description")),
                Variable_Amount = Reader.GetBoolean(Reader.GetOrdinal("Variable_Amount")),
                Contract_Amount = Reader.GetDecimal(Reader.GetOrdinal("Contract_Amount")),
                CostCenter = new MasterMappingCostCenter
                {
                    Code = "",
                    Name = "Please Select",
                    Selected = true
                }
            };
        }

        public List<MasterMappingCostCenter> GetCostCenter(string Branch)
        {
            var costCenters = new List<MasterMappingCostCenter>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_MasterMappingCostCenter_GetOptions", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Branch", Branch);
                using (var reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        costCenters.Add(MapDataReaderToCostCenter(reader));
                    }
                }
            }
            return costCenters;
        }

        private MasterMappingCostCenter MapDataReaderToCostCenter(SqlDataReader Reader)
        {
            return new MasterMappingCostCenter
            {
                ID = Reader.GetInt32(Reader.GetOrdinal("ID")),
                Cost_Center = Reader.GetString(Reader.GetOrdinal("Cost_Center")),
                Description = Reader.GetString(Reader.GetOrdinal("Description")),
                Business_Area = Reader.GetString(Reader.GetOrdinal("Business_Area")),
                Branch = Reader.GetString(Reader.GetOrdinal("Branch")),
                Combine = Reader.GetString(Reader.GetOrdinal("Combine")),
                Code = Reader.GetString(Reader.GetOrdinal("Cost_Center")),
                Name = Reader.GetString(Reader.GetOrdinal("Combine"))
            };
        }

        public List<Master.Model.OptionModel> GetContractHeaderVendorByOption(string Vendor_Code)
        {
            var vendors = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_GetVendorByOption", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Vendor_Code", Vendor_Code);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        vendors.Add(new Master.Model.OptionModel
                        {
                            Code = reader.GetString(reader.GetOrdinal("Vendor_Code")),
                            Name = reader.GetString(reader.GetOrdinal("Vendor_Name"))
                        });
                    }
                }
            }
            return vendors;
        }

        public List<Master.Model.OptionModel> GetContractHeaderBranchByOption(string Vendor_Code)
        {
            var branches = new List<Master.Model.OptionModel>();
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_ContractHeader_GetBranchByOption", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Vendor_Code", Vendor_Code);
                using (var reader = cmd.ExecuteReader())
                while (reader.Read())
                {
                    branches.Add(new Master.Model.OptionModel
                    {
                        Code = reader.GetString(reader.GetOrdinal("Branch")),
                        Name = reader.GetString(reader.GetOrdinal("Branch")),
                    });
                }
            }
            return branches;
        }

        public List<Master.Model.OptionModel> GetContractRemarksExist(string Vendor_Code, string Branch, string Procurement_Department)
        {
            var remarks = new List<Master.Model.OptionModel>();
            var query = "SELECT DISTINCT [Contract_No], [Remarks] FROM [ContractHeader] WHERE [Vendor_Code] = @vendor_code AND Branch = @branch AND Procurement_Department = @proc_dept";
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                _db.AddInParameter(cmd, "vendor_code", Vendor_Code);
                _db.AddInParameter(cmd, "branch", Branch);
                _db.AddInParameter(cmd, "proc_dept", Procurement_Department);
                using (var reader = cmd.ExecuteReader())
                while (reader.Read())
                {
                    remarks.Add(new Master.Model.OptionModel
                    {
                        Code = reader.GetString(reader.GetOrdinal("Contract_No")),
                        Name = reader.GetString(reader.GetOrdinal("Remarks"))
                    });
                }
            }
            return remarks;
        }

        public void UpdatePONumberContract(string PoNumber, int ID)
        {
            using (var conn = new SqlConnection(Utility.GetSqlConnection()))
            using (var cmd = new SqlCommand("usp_ContractHeader_UpdatePONumber", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "PO_Number", PoNumber);
                _db.AddInParameter(cmd, "ID", ID);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePONumberContract(string PoNumber, int ID, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_ContractHeader_UpdatePONumber", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "PO_Number", PoNumber);
                _db.AddInParameter(cmd, "ID", ID);
                cmd.ExecuteNonQuery();
            }
        }

        public string GenerateFormNumber()
        {
            string dateTimeNow = DateTime.Now.ToString("yyMM");
            string padding = 1.ToString().PadLeft(4, '0');
            string formNumber = _db.Autocounter("Form_No", tableHeader, "Form_No", transactionCode + dateTimeNow, 4);

            return string.IsNullOrEmpty(formNumber) ? (transactionCode + dateTimeNow + padding) : formNumber;
        }

        private void MapParameterSaveHeader(SqlCommand Command, POContractHeader Header)
        {
            _db.AddInParameter(Command, "ID", Header.ID);
            _db.AddInParameter(Command, "Form_No", Header.Form_No);
            _db.AddInParameter(Command, "Item_ID", Header.Item_ID);
            _db.AddInParameter(Command, "Requester_Name", Header.Requester_Name);
            _db.AddInParameter(Command, "Requester_Email", Header.Requester_Email);
            _db.AddInParameter(Command, "Requester_Department", Header.Procurement_Department);
            _db.AddInParameter(Command, "Procurement_Department", Header.Procurement_Department);
            _db.AddInParameter(Command, "Marketing_Category_ID", Header.Marketing_Category_ID);
            _db.AddInParameter(Command, "Marketing_Category_Name", Header.Marketing_Category_Name);
            _db.AddInParameter(Command, "Vendor_Code", Header.Vendor_Code);
            _db.AddInParameter(Command, "Vendor_Name", Header.Vendor_Name);
            _db.AddInParameter(Command, "Branch", Header.Branch);
            _db.AddInParameter(Command, "Cost_Center", Header.Cost_Center);
            _db.AddInParameter(Command, "Grand_Total", Header.Grand_Total);
            _db.AddInParameter(Command, "Document_Received", Header.Document_Received);
            _db.AddInParameter(Command, "Approval_Status", Header.Approval_Status);
            _db.AddInParameter(Command, "Created_By", Header.Created_By);
            _db.AddInParameter(Command, "Modified_By", Header.Modified_By);
            _db.AddInParameter(Command, "PIC_Team", Header.Created_By);
            _db.AddInParameter(Command, "Is_New", true);
        }

        public POContractHeader SaveHeader(POContractHeader Header, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_POContractHeader_SaveUpdate", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                MapParameterSaveHeader(cmd, Header);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<POContractHeader>(reader)[0];
                }
            }
        }

        public void DeleteExistingDetail(int Header_ID, string Form_No, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_POContractDetailMaterial_Delete", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Header_ID", Header_ID);
                _db.AddInParameter(cmd, "Form_No", Form_No);
                cmd.ExecuteNonQuery();
            }
        }

        private void MapParameterSaveDetail(SqlCommand Command, POContractDetail Detail, POContractHeader Header)
        {
            _db.AddInParameter(Command, "Header_ID", Header.ID);
            _db.AddInParameter(Command, "ID", Detail.ID);
            _db.AddInParameter(Command, "Form_No", Header.Form_No);
            _db.AddInParameter(Command, "No", Detail.No);
            _db.AddInParameter(Command, "Internal_Order_Code", Detail.Internal_Order_Code);
            _db.AddInParameter(Command, "Internal_Order_Name", Detail.Internal_Order_Name);
            _db.AddInParameter(Command, "Contract_ID", Detail.Contract_ID);
            _db.AddInParameter(Command, "Contract_No", Detail.Contract_No);
            _db.AddInParameter(Command, "Remarks_Contract", Detail.Remarks_Contract);
            _db.AddInParameter(Command, "Create_PO_From_Period", Detail.Create_PO_From_Period);
            _db.AddInParameter(Command, "Create_PO_To_Period", Detail.Create_PO_To_Period);
        }

        public POContractDetail SaveDetail(POContractDetail Detail, POContractHeader Header, SqlConnection Conn, SqlTransaction Trans)
        {
            using (var cmd = new SqlCommand("usp_POContractDetail_SaveUpdate", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                MapParameterSaveDetail(cmd, Detail, Header);
                using (var reader = cmd.ExecuteReader())
                {
                    return Utility.MapReaderToList<POContractDetail>(reader)[0];
                }
            }
        }

        private void MapParameterSaveMaterial(SqlCommand Command, POContractMaterial Material, POContractDetail Detail, POContractHeader Header)
        {
            _db.AddInParameter(Command, "ID", Material.ID);
            _db.AddInParameter(Command, "Header_ID", Header.ID);
            _db.AddInParameter(Command, "Detail_ID", Detail.ID);
            _db.AddInParameter(Command, "Form_No", Header.Form_No);
            _db.AddInParameter(Command, "Contract_Detail_Id", Material.Contract_Detail_Id);
            _db.AddInParameter(Command, "Contract_ID", Material.Contract_ID);
            _db.AddInParameter(Command, "Contract_No", Material.Contract_No);
            _db.AddInParameter(Command, "Remarks_Contract", Detail.Remarks_Contract);
            _db.AddInParameter(Command, "No", Material.No);
            _db.AddInParameter(Command, "Material_Number", Material.Material_Number);
            _db.AddInParameter(Command, "Material_Name", Material.Material_Name);
            _db.AddInParameter(Command, "Material_Description", Material.Material_Description);
            _db.AddInParameter(Command, "GL", Material.GL);
            _db.AddInParameter(Command, "GL_Description", Material.GL_Description);
            _db.AddInParameter(Command, "Qty", Material.Qty);
            _db.AddInParameter(Command, "Text", Material.Text);
            _db.AddInParameter(Command, "Cost_Center", Material.Cost_Center);
            _db.AddInParameter(Command, "WHT", Material.WHT);
            _db.AddInParameter(Command, "Variable_Amount", Material.Variable_Amount);
            _db.AddInParameter(Command, "Contract_Amount", Material.Contract_Amount);
        }

        public void SaveMaterial(POContractMaterial Material, POContractDetail Detail, POContractHeader Header, SqlConnection Conn, SqlTransaction Trans)
        {
            using(var cmd = new SqlCommand("usp_POContractMaterial_SaveUpdate", Conn, Trans))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                MapParameterSaveMaterial(cmd, Material, Detail, Header);
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertHistoryLogAfterSave(POContractHeader Header, string Notes, string Form_Status)
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_NonComm_InsertApprovalLog", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "ListName", "PO Contract");
                _db.AddInParameter(cmd, "ListItemID", Header.Item_ID);
                _db.AddInParameter(cmd, "Action", Form_Status == "1" ? 1 : 19);
                _db.AddInParameter(cmd, "CurrentLogin", Header.Created_By);
                _db.AddInParameter(cmd, "CurrLoginName", Header.Requester_Name);
                _db.AddInParameter(cmd, "Comment", Notes);
                cmd.ExecuteNonQuery();
            }
        }

        public void CollectPICTeam(int Header_ID)
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("usp_Utility_CollectPICTeamUpdateHeaderTable", conn))
            {
                conn.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                _db.AddInParameter(cmd, "Table_Name", tableHeader);
                _db.AddInParameter(cmd, "Header_ID", Header_ID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
