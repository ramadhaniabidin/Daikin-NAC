using Daikin.BusinessLogics.Common;
using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.NonCommercials.WorkflowHandler
{
    public class ContractWorkflowHandler
    {
        private readonly string workflowId = ConfigurationManager.AppSettings["NONCOMM_WORKFLOW_ID"].ToString();
        private readonly NintexCloudManager ntxManager;
        private readonly string moduleCode = "M014";
        private readonly string moduleName = "Contract";
        private readonly string nacBaseUrl = ConfigurationManager.AppSettings["NAC_BASE_URL"];

        public ContractWorkflowHandler(NintexCloudManager _ntxManager)
        {
            ntxManager = _ntxManager;
        }

        private NintexWorkflowCloud GenerateNacPayload(int headerid, int itemid)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_itemid = itemid,
                        se_headerid = headerid,
                        se_modulecode = moduleCode, 
                        se_listname = moduleName
                    }
                },
                url = nacBaseUrl,
                endpoint = $"workflows/v1/designs/{workflowId}/instances"
            };
        }

        public async Task StartWorkflow(int headerId, int itemId)
        {
            var nwc = GenerateNacPayload(headerId, itemId);
            await ntxManager.StartNWC(nwc);
        }

    }
}
