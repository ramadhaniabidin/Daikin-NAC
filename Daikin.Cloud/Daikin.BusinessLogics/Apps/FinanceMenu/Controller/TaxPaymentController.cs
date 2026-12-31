using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using Daikin.BusinessLogics.Apps.FinanceMenu.Repository;
using Daikin.BusinessLogics.Apps.FinanceMenu.SharePointService;
using Daikin.BusinessLogics.Apps.FinanceMenu.WorkflowHandler;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.Controller
{
    public class TaxPaymentController
    {
        private readonly DatabaseManager db;
        private readonly SharePointManager sp;
        private readonly TaxPaymentRepository repo;
        private readonly TaxPaymentSharePointService service;
        private readonly NintexCloudManager nintexManager;
        private readonly TaxPaymentWorkflowHandler workflowHandler;
        private readonly int reviseStatus = 5;
        private readonly int pendingApprovalStatus = 4;
        private readonly string documentReceiver = "Receiver Document";
        private readonly string taxVerifier = "Accounting Confirmation";
        private readonly string paymentConfirmation = "Payment COnfirmation";

        public TaxPaymentController()
        {
            db = new DatabaseManager();
            sp = new SharePointManager();
            nintexManager = new NintexCloudManager();
            repo = new TaxPaymentRepository(db);
            service = new TaxPaymentSharePointService(sp);
            workflowHandler = new TaxPaymentWorkflowHandler(nintexManager);
        }

        public void Save(TaxPaymentHeaderModel header, List<TaxPaymentDetailModel> details, List<TaxPaymentAttachmentModel> attachments)
        {
            header.Item_ID = service.InsertToSharePointList(header);
            int headerId = repo.Save(header, details, attachments);
            if (header.Approval_Status == reviseStatus)
            {
                StartWorkflow(headerId, header.Item_ID);
            }
        }

        public List<TaxPaymentHeaderModel> ListData(FilterHeaderSearchModel param)
        {
            return repo.ListData(param);
        }

        public UserModel GetUserAccess(string email)
        {
            return repo.GetTaxPaymentAccess(email);
        }

        public void StartWorkflow(int headerId, int itemId)
        {
            workflowHandler.StartWorkflow(headerId, itemId);
        }

        public TaxPaymentTransactionModel GetTransactionData(int id)
        {
            string userEmail = SPContext.Current.Web.CurrentUser.Email;
            var data = repo.GetTransactionData(id);
            var task = repo.GetActiveTask(data.Header.NAC_Guid, userEmail);
            data.Header.Task_Id = task.Task_Id;
            data.Header.Assignment_Id = task.Assignment_Id;
            data.IsRequestor = data.Header.Requester_Email.Equals(userEmail, StringComparison.OrdinalIgnoreCase);
            data.IsDocumentReceived = data.Header.Document_Received;
            if (data.Header.Approval_Status == pendingApprovalStatus)
            {
                data.IsCurrentApprover = IsCurrentApprover(data.Header.Pending_Approver_Email, userEmail);
                data.IsDocumentReceiver = IsDocumentReceiver(data.Header.Pending_Approver_Role);
                data.IsTaxVerifier = IsTaxVerifier(data.Header.Pending_Approver_Role);
                data.IsPaymentConfirmation = IsPaymentConfirmation(data.Header.Pending_Approver_Role);
            }
            return data;
        }

        public void Approval(string outcome, string comment, string taskId, string assignmentId)
        {
            workflowHandler.CompleteTask(outcome, comment, taskId, assignmentId);
        }

        public void Approval(Common.Model.ApprovalResponse response, List<TaxPaymentAttachmentModel> attachments, bool isPaymentConfirmation)
        {
            if (isPaymentConfirmation)
            {
                repo.SaveAttachments(attachments);
            }
            var task = nintexManager.GetTask(response.TaskId);
            var assignment = task.TaskAssignments.FirstOrDefault(a => a.Assignee.Equals(response.Assignee, StringComparison.OrdinalIgnoreCase));
            workflowHandler.CompleteTask(response.Outcome, response.Comment, response.TaskId, assignment.Id);
        }

        private bool IsCurrentApprover(string approverEmail, string currentLoginEmail)
        {
            if (string.IsNullOrEmpty(approverEmail)) return false;
            return approverEmail.ToUpper().Contains(currentLoginEmail.ToUpper());
        }

        private bool IsDocumentReceiver(string approverRole)
        {
            if (string.IsNullOrEmpty(approverRole)) return false;
            return approverRole.Equals(documentReceiver, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsTaxVerifier(string approverRole)
        {
            if (string.IsNullOrEmpty(approverRole)) return false;
            return approverRole.Equals(taxVerifier, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsPaymentConfirmation(string approverRole)
        {
            if (string.IsNullOrEmpty(approverRole)) return false;
            return approverRole.Equals(paymentConfirmation, StringComparison.OrdinalIgnoreCase);
        }
    }
}
