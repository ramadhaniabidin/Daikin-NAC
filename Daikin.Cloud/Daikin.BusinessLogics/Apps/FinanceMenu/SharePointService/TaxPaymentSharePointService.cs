using Daikin.BusinessLogics.Apps.FinanceMenu.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.SharePointService
{
    public class TaxPaymentSharePointService
    {
        private readonly string urlSite = SPContext.Current.Web.Url;
        private readonly string serverPath = HttpContext.Current.Server.MapPath("~/Tax Payment/");
        private readonly string listId = "F5DE7BEE-A8E1-42F5-AA83-0229E9DC5D4B";
        private readonly SharePointManager sp;

        public TaxPaymentSharePointService(SharePointManager sp)
        {
            this.sp = sp;
        }

        public int InsertToSharePointList(TaxPaymentHeaderModel header)
        {
            using (SPSite site = new SPSite(new Guid(Utility.SiteId)))
            using (SPWeb web = site.OpenWeb(new Guid(Utility.WebId)))
            {
                try
                {
                    SPList list = web.Lists[new Guid(listId)];
                    web.AllowUnsafeUpdates = true;
                    SPListItem item = header.Item_ID == 0
                        ? list.AddItem()
                        : list.GetItemById(header.Item_ID);
                    item["Title"] = header.Form_No;
                    item["Requester Name"] = header.Requester_Name;
                    item["Requester Email"] = header.Requester_Email;
                    item["Requester Branch"] = header.Requester_Branch;
                    item["Requester Department"] = header.Requester_Department;
                    item.Update();
                    return item.ID;
                }
                finally
                {
                    web.AllowUnsafeUpdates = false;
                }
            }
        }
    }
}
