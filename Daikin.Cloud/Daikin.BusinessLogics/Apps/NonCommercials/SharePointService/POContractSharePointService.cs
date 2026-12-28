using Daikin.BusinessLogics.Apps.NonCommercials.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.NonCommercials.SharePointService
{
    public class POContractSharePointService
    {
        private readonly SharePointManager sp;
        private readonly string listName = "PO Contract";
        private readonly string moduleCode = "M020";
        public POContractSharePointService(SharePointManager _sp)
        {
            sp = _sp;
        }

        private void MapListColumnValue(POContractHeader Header, SPListItem Item, string Status, int ItemId)
        {
            Item["Title"] = Header.Form_No;
            Item["Request Date"] = Header.Created_Date;
            Item["Requester Branch"] = Header.Branch;
            Item["Requester Department"] = Header.Requester_Department;
            Item["Requester Name"] = Header.Requester_Name;
            Item["Requester Email"] = Header.Requester_Email;
            Item["Requester Account"] = Header.Created_By;
            Item["Procurement Department"] = Header.Procurement_Department;
            Item["Procurement Department ID"] = Header.Procurement_Department_ID;
            Item["Module"] = moduleCode;
            Item["MKT Category Id"] = Header.Marketing_Category_ID;
            Item["Grand Total"] = Header.Grand_Total;
            Item["Workflow Status"] = Status.Equals("-") ? "Draft" : "Generated";
            Item["Approval Status"] = Status.Equals("-") ? "Draft" : "Generated";

            if (ItemId == 0) Item["Form Status"] = Status;
            else
            {
                if (Header.ID > 0)
                {
                    Item["Transaction ID"] = Header.ID;
                    Item["Form Status"] = Status;
                }
            }
        }

        public int SaveSharePointList(string SiteUrl, POContractHeader Header, string Status)
        {
            int itemId = (int)Header.Item_ID;
            using (SPSite site = new SPSite(SiteUrl))
            using (SPWeb web = site.OpenWeb())
            {
                try
                {
                    SPList list = web.Lists[listName];
                    SPListItem item = itemId == 0 ? list.AddItem() : list.GetItemById(itemId);
                    web.AllowUnsafeUpdates = true;
                    MapListColumnValue(Header, item, Status, itemId);
                    item.Update();
                    itemId = item.ID;
                    return itemId;
                }
                finally
                {
                    web.AllowUnsafeUpdates = false;
                }
            }
        }
    }
}
