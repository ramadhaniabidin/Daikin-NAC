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
    public class TaxPaymentWorkflowHandler
    {
        private readonly NintexCloudManager ntxManager;
        private readonly string workflowId = ConfigurationManager.AppSettings["TAX_PAYMENT_WORKFLOW_ID"];
        private readonly string nwcBaseUrl = ConfigurationManager.AppSettings["NAC_BASE_URL"];

        public TaxPaymentWorkflowHandler(NintexCloudManager ntxManager)
        {
            this.ntxManager = new NintexCloudManager();
        }

        private NintexWorkflowCloud GeneratePayload(int itemId, int headerId)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData { se_itemid = itemId, se_headerid = headerId }
                },
                url = nwcBaseUrl,
                endpoint = $"/workflows/v1/designs/{workflowId}/instances"
            };
        }

        public void TriggerWorkflow(int itemId, int headerId)
        {
            var payload = GeneratePayload(itemId, headerId);
            ntxManager.TriggerWorkflow(payload);
        }
    }
}
