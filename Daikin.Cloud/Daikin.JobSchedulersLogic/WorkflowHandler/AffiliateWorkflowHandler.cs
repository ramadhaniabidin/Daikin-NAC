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
    public class AffiliateWorkflowHandler
    {
        private readonly NintexCloudManager ntxManager;
        private readonly string workflowId = ConfigurationManager.AppSettings["AFFILIATE_CLAIM_WORKFLOW_ID"];
        private readonly string nwcBaseUrl = ConfigurationManager.AppSettings["NAC_BASE_URL"];

        public AffiliateWorkflowHandler(NintexCloudManager ntxManager)
        {
            this.ntxManager = ntxManager;
        }

        private NintexWorkflowCloud GeneratePayload(int itemId, string moduleCode)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_headerid = itemId, se_tablename = moduleCode }
                },
                url = nwcBaseUrl,
                endpoint = $"/workflows/v1/designs/{workflowId}/instances"
            };
        }

        public void TriggerWorkflow(int itemId, string moduleCode)
        {
            var payload = GeneratePayload(itemId, moduleCode);
            ntxManager.TriggerWorkflow(payload);
        }
    }
}
