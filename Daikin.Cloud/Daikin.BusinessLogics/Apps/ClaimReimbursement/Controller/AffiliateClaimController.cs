using Daikin.BusinessLogics.Apps.Batch.Controller;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Repository;
using Daikin.BusinessLogics.Apps.ClaimReimbursement.Service;
using Daikin.BusinessLogics.Apps.Master.Controller;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Controller
{
    public class AffiliateClaimController
    {
        private readonly SharePointManager sp;
        private readonly NintexCloudManager ntx;
        private readonly DatabaseManager db;
        private readonly AffiliateClaimRepository repo;
        private readonly AffiliateFullyClaimSharePointService spService;
        private readonly OptionController opt;
        private readonly string serverPath = HttpContext.Current.Server.MapPath("~/Commercials/");
        private readonly string urlSite = SPContext.Current.Web.Url;
        private readonly string MODULE_CODE = "M027";
        private const string MODULE_NAME = "Affiliate Fully Claim";

        public AffiliateClaimController()
        {
            db = new DatabaseManager();
            repo = new AffiliateClaimRepository(db);
            sp = new SharePointManager();
            ntx = new NintexCloudManager();
            spService = new AffiliateFullyClaimSharePointService(sp);
            opt = new OptionController();
        }

        public void ExecuteApproval(string formNo, string assignee, TaskActionModel Action, VendorBankModel Vendor_Bank, List<AffiliateClaimDetail> Details)
        {
            var header = repo.GetHeaderData(formNo);
            var task = repo.GetActiveTask(header.Task_ID, assignee);
            repo.SwitchApprovalAction(header, Action, Vendor_Bank, Details);
            ntx.CompleteTask(Action.Action_Name, Action.Comment, task.Task_Id, task.Assignment_Id);
        }

        public AffiliateClaimHeaderModel GetHeaderData(string Form_No)
        {
            return repo.GetHeaderData(Form_No);
        }

        public List<AffiliateClaimDetail> GetDetailData(int Header_ID)
        {
            return repo.GetDetailData(Header_ID);
        }

        public List<AffiliateClaimAttachment> GetAttachmentsData(int Header_ID)
        {
            return repo.GetAttachmentsData(Header_ID);
        }

        public AffiliateClaimTransaction GetTransactionData(string formNo)
        {
            return repo.GetTransactionData(formNo);
        }

        private void TriggerNAC(string Module_Code, int Item_ID, int Transaction_ID, string List_Name)
        {
            var nwc = ntx.GenerateNACPayload(Transaction_ID, Item_ID, Module_Code, List_Name);
            ntx.TriggerWorkflow(nwc);
        }

        public CommonResponseModel Save(AffiliateClaimHeaderModel header, List<AffiliateClaimDetail> details, List<AffiliateClaimAttachment> attachments)
        {
            header.Item_ID = spService.InsertToSPList(header);
            int headerId = repo.Save(header, details, attachments);
            spService.UploadAttachments(attachments, headerId, header.Item_ID);
            if (header.Approval_Status == 5)
            {
                try
                {
                    TriggerNAC(MODULE_CODE, header.Item_ID, headerId, MODULE_NAME);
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

        public AffiliateFullyClaimOptions GetDropDowns()
        {
            return opt.AffiliateClaimOptions();
        }

    }
}
