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
    public class FinanceWorkflowHandler
    {
        private readonly NintexCloudManager ntxManager;
        private readonly string workflowId = ConfigurationManager.AppSettings["SCHEDULE_PAYMENT_WORKFLOW_ID"];
        private readonly string nacBaseUrl = ConfigurationManager.AppSettings["NAC_BASE_URL"];

        public FinanceWorkflowHandler(NintexCloudManager _ntxManager)
        {
            ntxManager = _ntxManager;
        }

        private NintexWorkflowCloud GeneratePayloadConfirmAll(string paymentDate, string identification, string financeStatus)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_paymentdate = paymentDate,
                        se_identification = identification,
                        se_financestatus = financeStatus,
                        se_confirmall = true
                    }
                },
                url = nacBaseUrl,
                endpoint = $"workflows/v1/designs/{workflowId}/instances"
            };
        }

        private NintexWorkflowCloud GeneratePayload(int itemId, string listModuleId, string listFinancePaymentId, string listNintexNo, string financeStatus)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_itemid = itemId,
                        se_listfinancepaymentid = listFinancePaymentId,
                        se_listmoduleid = listModuleId,
                        se_listnintexno = listNintexNo,
                        se_financestatus = financeStatus
                    }
                },
                url = nacBaseUrl,
                endpoint = $"workflows/v1/designs/{workflowId}/instances"
            };
        }

        private NintexWorkflowCloud GeneratePayload(int itemId)
        {
            return new NintexWorkflowCloud
            {
                param = new NWCParamModel
                {
                    startData = new StartData
                    {
                        se_itemid = itemId
                    }
                },
                url = nacBaseUrl,
                endpoint = $"workflows/v1/designs/{workflowId}/instances"
            };
        }

        public void StartWorkflow(int itemId)
        {
            var nwc = GeneratePayload(itemId);
            ntxManager.TriggerWorkflow(nwc);
        }

        public void StartWorkflow(int itemId, string listModuleId, string listFinancePaymentId, string listNintexNo, string financeStatus)
        {
            var nwc = GeneratePayload(itemId, listModuleId, listFinancePaymentId, listNintexNo, financeStatus);
            ntxManager.TriggerWorkflow(nwc);
        }

        public void StartWorkflow(string paymentDate, string identification, string financeStatus)
        {
            var nwc = GeneratePayloadConfirmAll(paymentDate, identification, financeStatus);
            ntxManager.TriggerWorkflow(nwc);
        }
    }
}
