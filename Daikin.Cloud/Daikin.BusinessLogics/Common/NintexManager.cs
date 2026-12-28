using Daikin.BusinessLogics.Common.Model;
using Microsoft.SharePoint;
using Nintex.Workflow.HumanApproval;
using Nintex.Workflow.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Common
{
    public class NintexManager
    {
        public string SP_TASK_LIST = "Nintex Approval Task";
        public int GetPendingTaskCommercialsByCurrentLogin(string CurrentLogin, string TaskName)
        {
            PendingMyApprovalInfoCollection col = new PendingMyApprovalInfoCollection(CurrentLogin);
            int spTaskItemId = 0;
            foreach (PendingMyApprovalInfo data in col)
            {
                if (data.ItemTitle.ToUpper().Contains(TaskName.ToUpper()))
                {
                    spTaskItemId = data.TaskItemId;
                    return spTaskItemId;
                }
            }
            return spTaskItemId;
        }
        public int GetPendingTaskByCurrentLogin(string CurrentLogin, string TaskName)
        {
            PendingMyApprovalInfoCollection col = new PendingMyApprovalInfoCollection(CurrentLogin);
            int spTaskItemId = 0;
            foreach (PendingMyApprovalInfo data in col)
            {
                spTaskItemId = data.TaskItemId;
                if (data.ItemTitle.ToUpper() == TaskName.ToUpper())
                {
                    return spTaskItemId;
                }
            }
            return spTaskItemId;
        }
        public string Approval(NintexApprovalModel model)
        {
            try
            {
                int TaskItemID = 0;
                //SPWeb web = model.oWeb;
                using (SPSite site = new SPSite(Utility.Old_SpSiteUrl))
                {
                    SPWeb web = site.OpenWeb();
                    TaskItemID = GetPendingTaskByCurrentLogin(model.CurrentLogin, model.FormNo);
                    if (TaskItemID == 0)
                    {
                        throw new Exception("You're not authorized to respond this task!");
                    }
                    SPListCollection lists = web.Lists;
                    lists.ListsForCurrentUser = true;

                    SPList taskList = lists.TryGetList(SP_TASK_LIST);
                    SPListItem spTask = taskList.GetItemById(TaskItemID);

                    //SPSecurity.RunWithElevatedPrivileges(delegate ()
                    //{

                    int decision = model.Outcome;
                    //1 Approve
                    //2 Reject
                    //3 Revision
                    //4 Revise

                    NintexTask task = NintexTask.RetrieveTask(TaskItemID, SPContext.Current.Web, taskList);

                    Approver approver = task.Approvers.GetBySPId(TaskItemID);
                    ConfiguredOutcomeCollection outcomes = approver.AvailableOutcomeInfo.AvailableOutcomes;


                    Guid commentsFieldId = Nintex.Workflow.Common.NWSharePointObjects.FieldComments;
                    Guid decisionFieldId = Nintex.Workflow.Common.NWSharePointObjects.FieldDecision;
                    spTask[decisionFieldId] = decision;
                    spTask[commentsFieldId] = model.Comment;
                    web.AllowUnsafeUpdates = true;
                    spTask.Update();
                    web.AllowUnsafeUpdates = false;
                    //});
                    return "OK";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

    }
}
