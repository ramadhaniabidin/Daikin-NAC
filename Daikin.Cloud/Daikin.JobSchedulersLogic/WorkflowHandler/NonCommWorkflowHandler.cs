using Daikin.JobSchedulersLogic.Common;
using Daikin.JobSchedulersLogic.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.WorkflowHandler
{
    public class NonCommWorkflowHandler
    {
        private readonly NintexCloudManager ntxManager;
        private readonly string workflowId = ConfigurationManager.AppSettings["NONCOMM_WORKFLOW_ID"];
        private readonly string nwcBaseUrl = ConfigurationManager.AppSettings["NAC_BASE_URL"];

        public NonCommWorkflowHandler(NintexCloudManager ntxManager)
        {
            this.ntxManager = ntxManager;
        }

        private NintexWorkflowCloud GeneratePayload(int headerId, int itemId, string moduleCode, string listName)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_headerid = headerId,
                        se_itemid = itemId,
                        se_modulecode = moduleCode,
                        se_listname = listName
                    }
                },
                url = nwcBaseUrl,
                endpoint = $"/workflows/v1/designs/{workflowId}/instances"
            };
        }

        public void TriggerWorkflow(int itemId, int headerId, string moduleCode, string listName)
        {
            var payload = GeneratePayload(itemId, headerId, moduleCode, listName);
            ntxManager.TriggerWorkflow(payload);
        }
    }
}
