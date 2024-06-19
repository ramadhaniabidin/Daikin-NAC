using Daikin.BusinessLogics.Apps.Commercials.Controller;
using Daikin.BusinessLogics.Apps.Master.Controller;
using Daikin.BusinessLogics.Apps.Master.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Data;
using System.Security.Cryptography;

namespace Daikin.Application.Layouts.Daikin.Application.WebServices
{
    [WebService(Namespace = "http://spdev:3473/",
        Description = "This is a demonstration WebService.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ScriptService]
    public class Master: WebService
    {
        OptionController ctrl = new OptionController();
        GeneralController ctrlGen = new GeneralController();
        BusinessLogics.Apps.FinanceMenu.Controller.GeneralController fcGen = new BusinessLogics.Apps.FinanceMenu.Controller.GeneralController();

        [WebMethod]
        public string ModuleOptions(string ListName)
        {
            try
            {
                var items = ctrl.ModuleOptions(ListName);
                var listBranch = fcGen.BindingMasterSPList("Master Business Area", "Title", "Title", "All");
                SPUser user = SPContext.Current.Web.CurrentUser;
                int SPUserId = user.ID;
                var listPlant = fcGen.BindingMasterSPList("Master Plant", "Title", "Name", "All");

                //List<string> listBranchName = sp.GetBranchFinance(SPContext.Current.Web, SPUserId, "Branch");

                List<string> listBranchName = new Utility().GetMappingBranchCurrentLogin(user.LoginName);
                //var listApproverRole = sp.BindingMasterApproverSPListCondition(ListName);
                var listApproverRole2 = new Utility().GetCommercialsPendingRoles();
                List<string> listStringBranchSubcon = new POSubconController().GetBranchCurrentLogin(user.LoginName); //Branch PO Subcon Creator

                List<OptionModel> listBranchSubcon = new List<OptionModel>();
                if (listStringBranchSubcon.Count > 0)
                {
                    foreach (string bs in listStringBranchSubcon)
                    {
                        OptionModel opt = new OptionModel();
                        opt.Code = bs;
                        opt.Name = bs;
                        listBranchSubcon.Add(opt);
                    }
                }

                string Branch = "";
                if (listBranchName.Count > 0)
                {
                    Branch = listBranchName[0];
                }
                else
                {
                    Branch = new Utility().GetBranchCurrentLogin(user.LoginName);
                    if (!string.IsNullOrEmpty(Branch)) listBranch = listBranch.Where(w => w.Code == Branch).ToList();
                }

                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Items = items,
                    listBranch = listBranch,
                    Branch = Branch,
                    listBranchSubcon = listBranchSubcon,
                    //listApproverRole = listApproverRole,
                    listPlant = listPlant,
                    listApproverRole2 = listApproverRole2,
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }


        [WebMethod]
        public string GetHistoryLog(string Form_No, string Module_Code)
        {
            try
            {
                var Logs = ctrlGen.GetHistoryLog(Form_No, Module_Code);
                var result = new
                {
                    ProcessSuccess = true,
                    InfoMessage = "OK",
                    Logs = Logs
                };
                return new JavaScriptSerializer().Serialize(result);
            }
            catch (Exception ex)
            {
                var result = new
                {
                    ProcessSuccess = false,
                    InfoMessage = ex.Message,
                };
                return new JavaScriptSerializer().Serialize(result);
            }
        }
    }
}
