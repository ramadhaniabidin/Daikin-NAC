using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.WorkflowHandler
{
    public class TaxPaymentWorkflowHandler
    {
        private readonly NintexCloudManager nintexManager;
        private readonly string workflowId = ConfigurationManager.AppSettings["TAX_PAYMENT_WORKFLOW_ID"];
        private readonly string nacBaseUrl = ConfigurationManager.AppSettings["NAC_BASE_URL"];

        public TaxPaymentWorkflowHandler(NintexCloudManager nintexManager)
        {
            this.nintexManager = nintexManager;
        }

        private NintexWorkflowCloud GeneratePayload(int headerId, int itemId)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_headerid = headerId,
                        se_itemid = itemId
                    }
                },
                url = nacBaseUrl,
                endpoint = $"workflows/v1/designs/{workflowId}/instances"
            };
        }

        public TaskItem GetTask(string instanceId)
        {
            var task = nintexManager.GetTasks(instanceId);
            return task.Tasks[0];
        }

        public string GetAssignment(string responderEmail, TaskItem task)
        {
            var assignment = task.TaskAssignments.FirstOrDefault(ta => ta.Assignee.Equals(responderEmail, StringComparison.OrdinalIgnoreCase));
            return assignment.Id;
        }

        public void CompleteTask(string outcome, string comment, string taskId, string assignmentId)
        {
            nintexManager.CompleteTask(outcome, comment, taskId, assignmentId);
        }

        public void StartWorkflow(int headerId, int itemId)
        {
            var payload = GeneratePayload(headerId, itemId);
            nintexManager.TriggerWorkflow(payload);
        }
    }
}
