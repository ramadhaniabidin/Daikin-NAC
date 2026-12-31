using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.ClaimReimbursement.Model
{
    public class AffiliateClaimHeaderModel : TransactionHeaderModel
    {
        public string Assignment { get; set; }
        public string Branch { get; set; }
        public string Business_Area { get; set; }
        public string Category { get; set; }
        public string Claim_Type { get; set; }
        public string Cost_Center { get; set; }
        public string Currency { get; set; }
        public string Department { get; set; }
        public string Document_Date { get; set; }
        public string Recon_Account { get; set; }
        public string Request_Date { get; set; }
        public string Requester_Account { get; set; }
        public string Requester_Business_Area { get; set; }
        public string Requester_Email { get; set; }
        public string Requester_Name { get; set; }
        public decimal Total_Tax { get; set; }
        public decimal Total_VAT { get; set; }
        public decimal Total_WHT { get; set; }
        public string Vendor { get; set; }
        public string Vendor_Code { get; set; }
        public string Vendor_Invoice_No { get; set; }
        public string Vendor_Name { get; set; }
        public int Business_Area_Item_ID { get; set; }
        public bool Document_Received { get; set; }
        public string Pending_Approver_Role { get; set; }
        public int Pending_Approver_Role_ID{ get; set; }
        public string Pending_Approver_Email { get; set; }
        public string Task_ID { get; set; }
        public string Account_Name { get; set; }
        public string Account_No { get; set; }
        public string Bank_Name { get; set; }
        public string Partner_Bank { get; set; }
        public int Total_Layer_Approval { get; set; }
    }

    public class AffiliateClaimDetail
    {
        public int Header_ID { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_No { get; set; }
        public decimal Tax_Base { get; set; }
        public string Tax_Code { get; set; }
        public string Tax_Invoice_Number { get; set; }
        public string Texting { get; set; }
        public decimal Total_Amount { get; set; }
        public decimal VAT_Amount { get; set; }
        public decimal WHT_Amount { get; set; }
        public string WHT_Type { get; set; }
    }

    public class AffiliateClaimAttachment
    {
        public int RowNum { get; set; }
        public int Header_ID { get; set; }
        public string Doc_Type { get; set; }
        public int Is_Mandatory { get; set; }
        public string Attachment_Name { get; set; }
        public string File_Url { get; set; }
    }

    public class AffiliateClaimTransaction
    {
        public AffiliateClaimHeaderModel Header { get; set; }
        public List<AffiliateClaimDetail> Details { get; set; }
        public List<AffiliateClaimAttachment> Attachments { get; set; }
    }

    public class AffiliateNotClaimHeader: TransactionHeaderModel
    {
        public string Request_Date { get; set; }
        public string Requester_Account { get; set; }
        public string Branch { get; set; }
        public string Requester_Department { get; set; }
        public string Requester_Email { get; set; }
        public string Requester_Name { get; set; }
        public string BPN_Paid_By { get; set; }
        public string PPJK { get; set; }
        public string PPJK_Invoice_No { get; set; }
        public string PPJK_Invoice_Date { get; set; }
        public string Requester_Business_Area { get; set; }
        public string Cost_Center { get; set; }
        public string Business_Area { get; set; }
        public int Business_Area_Item_ID { get; set; }
        public string Texting { get; set; }
        public string Vendor_Name { get; set; }
        public string Vendor_Number { get; set; }
        public string Bank_Key { get; set; }
        public string Bank_Account_No { get; set; }
        public string Bank_Account_Name { get; set; }
        public string Bank_Name { get; set; }
        public string Partner_Bank { get; set; }
        public string Expense_Type { get; set; }
        public int Expense_Type_Item_ID { get; set; }
        public string PIB { get; set; }
        public string PIB_Number { get; set; }
        public decimal Total_Tax_Base { get; set; }
        public decimal Total_VAT_Amount { get; set; }
        public string Category { get; set; }
        public int Category_Item_ID { get; set; }
        public bool Document_Received { get; set; }
        public string Pending_Approver_Role { get; set; }
        public int Pending_Approver_Role_ID { get; set; }
        public string Pending_Approver_Email { get; set; }
        public string Task_ID { get; set; }
    }

    public class AffiliateNotClaimDetail
    {
        public int Header_ID { get; set; }
        public int No { get; set; }
        public int Jurnal_No { get; set; }
        public string GL { get; set; }
        public string Material { get; set; }
        public string Material_Description { get; set; }
        public string Vendor_Name { get; set; }
        public string Vendor_Number { get; set; }
        public string Partner_Bank { get; set; }
        public decimal Tax_Base { get; set; }
        public string Tax_Code { get; set; }
        public decimal VAT_Amount { get; set; }
        public string Tax_Invoice_Number { get; set; }
        public string Texting { get; set; }
        public decimal Total_Amount { get; set; }
        public string Recon_Account { get; set; }
        public bool Is_Extra { get; set; }
        public decimal WHT_Amount { get; set; }
        public string WHT_Type { get; set; }
        public string Document_Date { get; set; }
        public bool Enabled { get; set; }
    }

    public class AffiliateNotClaimAttachment: AffiliateClaimAttachment
    {

    }

    public class AffiliateNotClaimTransaction
    {
        public AffiliateNotClaimHeader Header { get; set; }
        public List<AffiliateNotClaimDetail> Details { get; set; }
        public List<AffiliateNotClaimAttachment> Attachments { get; set; }
        public List<Commercials.Model.ServiceCostRemarks> Remarks { get; set; }
    }

}
