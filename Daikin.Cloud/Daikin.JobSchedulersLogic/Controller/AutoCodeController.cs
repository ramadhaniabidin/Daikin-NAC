using Daikin.JobSchedulersLogic.Common;
using Daikin.JobSchedulersLogic.Common.Model;
using Daikin.JobSchedulersLogic.Repository;
using Daikin.JobSchedulersLogic.SharePointService;
using Daikin.JobSchedulersLogic.WorkflowHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.Controller
{
    public class AutoCodeController
    {
        private readonly DatabaseManager db;
        private readonly AutoCodeRepository repo;
        private readonly AutoCodeSpService spService;
        private readonly NintexCloudManager ntxManager;
        private readonly NonCommWorkflowHandler nonCommWorkflowHandler;
        private readonly ClaimReimbursementWorkflowHandler claimReimbursementWorkflowHandler;
        private readonly CommercialWorkflowHandler commercialWorkflowHandler;
        private readonly AffiliateWorkflowHandler affiliateWorkflowHandler;
        private readonly TaxPaymentWorkflowHandler taxPaymentWorkflowHandler;
        private readonly List<string> nonCommercials = new List<string> { "M014", "M015", "M016", "M017", "M018", "M020" };
        private readonly List<string> claimReimbursements = new List<string> { "M001", "M002", "M003", "M004", "M012", "M013" };
        private readonly List<string> commercials = new List<string> { "M010", "M011", "M025" };
        private readonly List<string> affiliates = new List<string> { "M027", "M028" };
        private readonly List<string> taxPayments = new List<string> { "M032" };

        public AutoCodeController(DatabaseManager db)
        {
            this.db = db;
            repo = new AutoCodeRepository(db);
            spService = new AutoCodeSpService();
            ntxManager = new NintexCloudManager();
            nonCommWorkflowHandler = new NonCommWorkflowHandler(ntxManager);
            claimReimbursementWorkflowHandler = new ClaimReimbursementWorkflowHandler(ntxManager);
            commercialWorkflowHandler = new CommercialWorkflowHandler(ntxManager);
            affiliateWorkflowHandler = new AffiliateWorkflowHandler(ntxManager);
            taxPaymentWorkflowHandler = new TaxPaymentWorkflowHandler(ntxManager);
        }

        private bool IsNonCommercial(string moduleCode)
        {
            return nonCommercials.Contains(moduleCode);
        }

        private bool IsClaimReimbursements(string moduleCode)
        {
            return claimReimbursements.Contains(moduleCode);
        }

        private bool IsCommercial(string moduleCode)
        {
            return commercials.Contains(moduleCode);
        }

        private bool IsAffiliate(string moduleCode)
        {
            return affiliates.Contains(moduleCode);
        }

        private bool IsTaxPayment(string moduleCode)
        {
            return taxPayments.Contains(moduleCode);
        }

        public string GenerateCode()
        {
            var items = repo.GetPendingTransaction();
            int generatedCount = 0;
            foreach(var item in items)
            {
                try
                {
                    string code = repo.ExecuteAutoCode(item);
                    spService.UpdateItemTransactionNumber(item, code);
                    generatedCount++;
                    #region trigger workflow
                    if (IsNonCommercial(item.ModuleCode))
                    {
                        nonCommWorkflowHandler.TriggerWorkflow((int)item.ItemID, (int)item.TransID, item.ModuleCode, item.ListName);
                    }
                    else if (IsClaimReimbursements(item.ModuleCode))
                    {
                        claimReimbursementWorkflowHandler.TriggerWorkflow((int)item.ItemID, item.ModuleCode);
                    }
                    else if (IsCommercial(item.ModuleCode))
                    {
                        commercialWorkflowHandler.TriggerWorkflow((int)item.ItemID, (int)item.TransID, item.ModuleCode);
                    }
                    else if (IsAffiliate(item.ModuleCode))
                    {
                        affiliateWorkflowHandler.TriggerWorkflow((int)item.ItemID, item.ModuleCode);
                    }
                    else if (IsTaxPayment(item.ModuleCode))
                    {
                        taxPaymentWorkflowHandler.TriggerWorkflow((int)item.ItemID, (int)item.TransID);
                    }
                    #endregion                    
                }
                catch(Exception ex)
                {
                    repo.UpdateFlagging((int)item.TransID, 2, ex.Message);
                    Utility.WriteToFile(DateTime.Now.ToString("dd MMM yyyy HH:mm:ss") + " - " + ex.Message);
                }
            }
            return $"{generatedCount} of {items.Count}";
        }
    }
}
