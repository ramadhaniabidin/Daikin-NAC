using Daikin.BusinessLogics.Apps.ClaimReimbursement.Model;
using Daikin.BusinessLogics.Common;
using Microsoft.SharePoint;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Service
{
    class AffiliateFullyClaimSharePointService
    {
        private readonly SharePointManager _sp;
        private readonly string serverPath = HttpContext.Current.Server.MapPath("~/Commercials/");
        private readonly string MODULE_NAME = "Affiliate Fully Claim";
        private readonly string urlSite;

        public AffiliateFullyClaimSharePointService(SharePointManager sp)
        {
            _sp = sp;
            urlSite = SPContext.Current.Web.Url;
        }

        public void UploadAttachments(List<AffiliateClaimAttachment> attachments, int headerId, int itemId)
        {
            foreach (var att in attachments.Where(att => !string.IsNullOrEmpty(att.Attachment_Name)))
            {
                string attachment_url = $"/Lists/{MODULE_NAME}/Attachments/{itemId}/{att.Attachment_Name}";
                _sp.UploadFileInCustomList(MODULE_NAME, itemId, Path.Combine(serverPath, att.Attachment_Name), urlSite);
            }
        }

        public int InsertToSPList(AffiliateClaimHeaderModel header)
        {
            using (SPSite site = new SPSite(urlSite))
            using (SPWeb web = site.OpenWeb())
            {
                try
                {
                    int Item_ID = Convert.ToInt32(header.Item_ID);
                    SPList list = web.Lists[MODULE_NAME];
                    web.AllowUnsafeUpdates = true;
                    SPListItem item = Item_ID == 0 ? list.AddItem() : list.GetItemById(Item_ID);
                    item["Title"] = header.Form_No;
                    item["Request Date"] = Convert.ToDateTime(header.Request_Date);
                    item["Requester Branch"] = header.Branch;
                    item["Requester Department"] = header.Department;
                    item["Requester Account"] = header.Requester_Account;
                    item["Requester Email"] = header.Requester_Email;
                    item["Claim Category"] = header.Category;
                    item["Document Date"] = Convert.ToDateTime(header.Document_Date);
                    item["Vendor"] = header.Vendor;
                    item["Vendor Invoice No"] = header.Vendor_Invoice_No;
                    item["Assignment"] = header.Assignment;
                    item["Claim Type"] = header.Claim_Type;
                    item["Total Tax"] = header.Total_Tax;
                    item["Total VAT"] = header.Total_VAT;
                    item["Total WHT"] = header.Total_WHT;
                    item["Grand Total"] = header.Grand_Total;
                    item["Form Status"] = header.Form_Status;
                    item["Approval Status"] = header.Approval_Status_Name;
                    item["Approval Status ID"] = header.Approval_Status;
                    item["Requester Name"] = header.Requester_Name;
                    item["Requester Business Area"] = header.Requester_Business_Area;
                    item["Cost Center"] = header.Cost_Center;
                    item["Business Area"] = header.Business_Area_Item_ID;
                    item["Vendor Code"] = header.Vendor_Code;
                    item["Vendor Name"] = header.Vendor_Name;
                    item["Recon Account"] = header.Recon_Account;
                    item["Transaction ID"] = 0;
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
