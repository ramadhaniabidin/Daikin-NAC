using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Repository;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Service;
using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Controller
{
    public class AffiliateNotClaimController
    {
        private readonly NintexCloudManager ntx;
        private readonly AffiliateNotClaimRepository repo;
        private readonly AffiliateNotClaimSharepointService spService;
        private readonly DatabaseManager db;
        private readonly Type typeString = typeof(string);
        private readonly Type typeDecimal = typeof(decimal);
        private readonly Type typeInt = typeof(int);
        private readonly Type typeBool = typeof(bool);
        private readonly Type typeDateTime = typeof(DateTime);
        private readonly string MODULE_CODE = "M028";
        private readonly string MODULE_NAME = "Affiliate Not Claim";

        public AffiliateNotClaimController()
        {
            db = new DatabaseManager();
            repo = new AffiliateNotClaimRepository(db);
            ntx = new NintexCloudManager();
            spService = new AffiliateNotClaimSharepointService();
        }


        private SqlParameter CreateSQLParam(string key, Type type, object value)
        {
            SqlParameter param = new SqlParameter { ParameterName = key, Value = value, Direction = ParameterDirection.Input };
            if (type == typeof(string))
            {
                param.SqlDbType = SqlDbType.VarChar;
            }
            else if (type == typeof(int))
            {
                param.SqlDbType = SqlDbType.Int;
            }
            else if (type == typeof(decimal))
            {
                param.SqlDbType = SqlDbType.Decimal;
            }
            else if (type == typeof(DateTime))
            {
                param.SqlDbType = SqlDbType.DateTime;
            }
            else if (type == typeof(bool))
            {
                param.SqlDbType = SqlDbType.Bit;
            }
            return param;
        }

        public CommonResponseModel Save(AffiliateNotClaimHeader Header, List<AffiliateNotClaimDetail> Details, List<AffiliateNotClaimAttachment> attachments)
        {
            Header.Item_ID = spService.InsertToSharePointList(Header);
            int headerId = repo.Save(Header, Details, attachments);
            spService.UploadAttachments(attachments, Header.Item_ID);
            if (Header.Approval_Status == 5)
            {
                try
                {
                    TriggerNAC(MODULE_CODE, Header.Item_ID, headerId, MODULE_NAME);
                }
                catch
                {
                    //throw new Exception("Success submit but failed to start workflow");
                    return new CommonResponseModel
                    {
                        Success = false,
                        Message = "Success submit but failed to start workflow",
                        Status = -1
                    };
                }
            }
            return new CommonResponseModel();
        }

        private void TriggerNAC(string Module_Code, int Item_ID, int Transaction_ID, string List_Name)
        {
            var nwc = ntx.GenerateNACPayload(Transaction_ID, Item_ID, Module_Code, List_Name);
            ntx.TriggerWorkflow(nwc);
        }

        private DataTable InsertDetailGetType(List<AffiliateNotClaimDetail> Details, int Header_ID)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Header_ID", typeInt);
            dt.Columns.Add("No", typeInt);
            dt.Columns.Add("Jurnal_No", typeInt);
            dt.Columns.Add("GL", typeString);
            dt.Columns.Add("Material_Code", typeString);
            dt.Columns.Add("Material_Description", typeString);
            dt.Columns.Add("Vendor_Name", typeString);
            dt.Columns.Add("Vendor_No", typeString);
            dt.Columns.Add("Partner_Bank", typeString);
            dt.Columns.Add("Tax_Base", typeDecimal);
            dt.Columns.Add("VAT", typeString);
            dt.Columns.Add("VAT_Amount", typeDecimal);
            dt.Columns.Add("Tax_Invoice_No", typeString);
            dt.Columns.Add("Description", typeString);
            dt.Columns.Add("WHT", typeString);
            dt.Columns.Add("WHT_Amount", typeDecimal);
            dt.Columns.Add("Amount", typeDecimal);
            dt.Columns.Add("Recon_Account", typeString);
            dt.Columns.Add("Document_Date", typeDateTime);
            dt.Columns.Add("Is_Enable", typeBool);
            foreach (var d in Details)
            {
                dt.Rows.Add(Header_ID, d.No, d.Jurnal_No, d.GL, d.Material,
                    d.Material_Description, d.Vendor_Name, d.Vendor_Number, d.Partner_Bank,
                    d.Tax_Base, d.Tax_Code, d.VAT_Amount, d.Tax_Invoice_Number,
                    d.Texting, d.WHT_Type, d.WHT_Amount, d.Total_Amount, d.Recon_Account,
                    Convert.ToDateTime(d.Document_Date), d.Enabled);
            }
            return dt;
        }

        private DataTable UpdateRemarksGetType(List<ServiceCostRemarks> Remarks, string Form_No)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Form_No", typeString);
            dt.Columns.Add("Remarks", typeString);
            dt.Columns.Add("Outcome", typeString);
            dt.Columns.Add("Reason_Rejection", typeString);
            foreach(var remark in Remarks)
            {
                dt.Rows.
                    Add(Form_No, remark.Remarks, remark.Outcome, remark.Reason_Rejection);
            }
            return dt;
        }

        public AffiliateNotClaimTransaction GetTransactionData(string formNo)
        {
            return repo.GetTransactionData(formNo);
        }

        public void ExecuteApproval(string formNo, string assignee, TaskActionModel Action, List<ServiceCostRemarks> Remarks, List<AffiliateNotClaimDetail> Details)
        {
            var header = repo.GetHeaderData(formNo);
            var task = repo.GetActiveTask(header.Task_ID, assignee);
            var dtRemarks = UpdateRemarksGetType(Remarks, formNo);
            var dtDetails = InsertDetailGetType(Details, header.ID);
            repo.SwitchApprovalAction(header, Action, dtDetails, dtRemarks);
            ntx.CompleteTask(Action.Action_Name, Action.Comment, task.Task_Id, task.Assignment_Id);
        }


    }
}
