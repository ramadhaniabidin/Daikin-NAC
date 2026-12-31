using Daikin.JobSchedulersLogic.Model;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.JobSchedulersLogic.SharePointService
{
    public class AutoCodeSpService
    {
        private readonly string siteUrl = ConfigurationManager.AppSettings["SiteUrl"];

        public void UpdateItemTransactionNumber(AutoCodeBatch item, string autoCode)
        {
            SPSecurity.RunWithElevatedPrivileges(delegate () {
                using (var site = new SPSite(siteUrl))
                using (var web = site.OpenWeb())
                {
                    try
                    {
                        SPList list = web.Lists.TryGetList(item.ListName);
                        web.AllowUnsafeUpdates = true;
                        var listItem = list.GetItemById(item.ItemID.Value);
                        listItem["Title"] = autoCode;
                        listItem["Request No"] = autoCode;
                        listItem["Approval Status"] = "Generated";
                        listItem["Approval Status ID"] = 3;
                        listItem["Workflow Status"] = "Approval";
                        listItem["Form Status"] = "Start";
                        listItem.Update();
                    }
                    finally
                    {
                        web.AllowUnsafeUpdates = false;
                    }
                }
            });
        }
    }
}
