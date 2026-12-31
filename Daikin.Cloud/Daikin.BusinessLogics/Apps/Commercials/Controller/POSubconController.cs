using Daikin.BusinessLogics.Apps.Commercials.Model;
using Daikin.BusinessLogics.Apps.Commercials.Repository;
using Daikin.BusinessLogics.Apps.Commercials.SharePointService;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Daikin.BusinessLogics.Apps.Commercials.Controller
{
    public class POSubconController
    {
        private readonly DatabaseManager db = new DatabaseManager();
        private readonly NintexCloudManager ntxManager = new NintexCloudManager();
        private readonly JavaScriptSerializer js = new JavaScriptSerializer();
        private readonly SubconService service = new SubconService();
        private readonly POSubconRepository repo;

        public POSubconController()
        {
            repo = new POSubconRepository(db);
        }

        public List<string> GetBranchCurrentLogin(string currentLogin)
        {
            return repo.GetBranchCurrentLogin(currentLogin);
        }

        public List<POSubconModel> ListData(ClaimReimbursement.Model.FilterHeaderSearchModel model, out int RecordCount, out decimal GrandTotal)
        {
            var data = repo.ListData(model, out RecordCount, out GrandTotal);
            return data;
        }

        private SPListItem GetItem(int id, bool isConsumable)
        {
            return service.GetItem(id, isConsumable);
        }

        private ApprovalResponse GetApprovalPayload(SPListItem item, bool isConsumable)
        {
            var commentKey = isConsumable ? "Approval_x0020_Comment" : "Remarks_x0020_Approver";
            var outcome = item["Approval_x0020_Outcome"];
            var comment = item[commentKey];
            var responder = item["Approver_x0020_Login_x0020_Email"];
            var taskId = item["Task_x0020_Id"];
            return new ApprovalResponse
            {
                Outcome = outcome == null ? "" : outcome.ToString(),
                Comment = comment == null ? "" : comment.ToString(),
                Assignee = responder == null ? "" : responder.ToString(),
                TaskId = taskId == null ? "" : taskId.ToString()
            };
        }

        public void Approve(int id, bool isConsumable)
        {
            var listItem = GetItem(id, isConsumable);
            var payload = GetApprovalPayload(listItem, isConsumable);
            var task = ntxManager.GetTask(payload.TaskId);
            if(task != null)
            {
                var assignment = task.TaskAssignments.FirstOrDefault(a => a.Assignee.Equals(payload.Assignee, StringComparison.OrdinalIgnoreCase));
                ntxManager.CompleteTask(payload.Outcome, payload.Comment, payload.TaskId, assignment.Id);
            }
        }

    }
}