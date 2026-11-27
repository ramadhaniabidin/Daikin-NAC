using Daikin.JobSchedulersLogic.Common.Model;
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
    public class NonCommercialSpService
    {
        private readonly string siteUrl = ConfigurationManager.AppSettings["SiteUrl"];
        private readonly string poRelease = "PO Release";
        private readonly string poReleaseCode = "M018";
        private readonly string Mdyyyy = "M-d-yyyy";

        public int SavePoReleaseItem(POContractHeader pcHeader, POReleaseHeader payload, int itemId, string xmlDetails, string xmlAttachment)
        {
            using (SPSite site = new SPSite(siteUrl))
            using (SPWeb web = site.OpenWeb())
            {
                try
                {
                    SPList list = web.Lists.TryGetList(poRelease);
                    SPListItem item = itemId == 0 ? list.AddItem() : list.GetItemById(itemId);
                    if(itemId == 0)
                    {
                        item["Title"] = payload.Form_No;
                        item["Request Date"] = DateTime.Now.ToString(Mdyyyy);
                        item["Requester Branch"] = pcHeader.Branch;
                        item["Module"] = poReleaseCode;
                        item["Procurement_x0020_Department"] = pcHeader.Procurement_Department;
                        item["Request No"] = payload.Form_No;
                        item["PO Number"] = pcHeader.Form_No;
                        item["Current Layer"] = "0";
                        item["Details"] = xmlDetails;
                        item["Mandatory Attachment"] = xmlAttachment;                        
                        item["Disc Amount"] = 0;
                        item["Purchasing Document"] = pcHeader.Purchasing_Document;
                        item["Form Status"] = "Start";
                        item["Approval Status"] = "1";
                        item["Total Tax Base Amount"] = "0";
                        item["Total VAT Amount"] = "0";
                        item["Vendor Appointed"] = pcHeader.Vendor_Name;
                        item["DigiSign_x0020_Attachment_x0020_"] = pcHeader.DigiSign_Attachment_Url;
                        item["Creator"] = pcHeader.Created_By;
                    }
                    item["Grand Total"] = 0;
                    if (payload.ID > 0 && itemId > 0) item["Transaction ID"] = payload.ID;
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
