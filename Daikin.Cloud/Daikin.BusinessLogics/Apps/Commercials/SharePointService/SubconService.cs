using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.Commercials.SharePointService
{
    public class SubconService
    {
        private readonly string subconListName = "PO Subcon Sales Force";
        private readonly string consumableListName = "Subcon Consumable";
        private readonly string siteUrl = ConfigurationManager.AppSettings["SiteUrl"];
        public SPListItem GetItem(int id, bool isConsumable)
        {
            var listName = isConsumable ? consumableListName : subconListName;
            using (var site = new SPSite(siteUrl))
            using (var web = site.OpenWeb())
            {
                var list = web.Lists.TryGetList(listName);
                var item = list.GetItemById(id);
                return item;
            }

        }
    }
}
