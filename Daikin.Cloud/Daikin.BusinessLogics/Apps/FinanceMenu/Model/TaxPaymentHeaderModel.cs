using Daikin.BusinessLogics.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Daikin.BusinessLogics.Apps.FinanceMenu.Model
{
    public class TaxPaymentHeaderModel : TransactionHeaderModel
    {
        public int No { get; set; }
        public string Requester_Name { get; set; }
        public string Requester_Email { get; set; }
        public string Requester_Account { get; set; }
        public string Requester_Branch { get; set; }
        public string Requester_Department { get; set; }
        public string Tax_Category { get; set; }
        public string Billing_Month { get; set; }
        public int Request_Month { get; set; }
        public int Request_Year { get; set; }
        public decimal Amount { get; set; }
        public string Pending_Approver_Name { get; set; }
        public string Pending_Approver_Email { get; set; }
        public string Pending_Approver_Role { get; set; }
        public DateTime Created_Date { get; set; }
        public DateTime Modified_Date { get; set; }
        public string SAP_Document_Number { get; set; }
        public string MIRO_Number { get; set; }
        public DateTime MIRO_Date { get; set; }
        public string NAC_Guid { get; set; }
        public decimal All_Grand_Total { get; set; }
        public int Record_Count { get; set; }
        public DateTime Approval_Date { get; set; }
        public string Created_Date_String { get; set; }
        public string Approval_Date_String { get; set; }
        public string Form_Url { get; set; }
        public bool Document_Received { get; set; }
        public string Task_Id { get; set; }
        public string Assignment_Id { get; set; }
    }

    public class TaxPaymentDetailModel
    {
        public int Header_ID { get; set; }
        public string Form_No { get; set; }
        public int Row_No { get; set; }
        public string Billing_Code { get; set; }
        public string Tax_Type_Code { get; set; }
        public string Tax_Type_Description { get; set; }
        public string Tax_Code_Code { get; set; }
        public string Tax_Code_Description { get; set; }
        public string GL_Code { get; set; }
        public string GL_Description { get; set; }
        public string Texting { get; set; }
        public decimal Amount { get; set; }
    }

    public class TaxPaymentAttachmentModel
    {
        public int Header_ID { get; set; }
        public int Row_No { get; set; }
        public string Document_Type { get; set; }
        public string File_Name { get; set; }
        public string File_Url { get; set; }
        public string File_Type { get; set; }
    }

    public class TaxPaymentTransactionModel
    {
        public TaxPaymentHeaderModel Header { get; set; }
        public List<TaxPaymentDetailModel> Details { get; set; }
        public List<TaxPaymentAttachmentModel> Attachments { get; set; }
        public bool IsCurrentApprover { get; set; }
        public bool IsDocumentReceiver { get; set; }
        public bool IsDocumentReceived { get; set; }
        public bool IsRequestor { get; set; }
        public bool IsTaxVerifier { get; set; }
        public bool IsPaymentConfirmation { get; set; }
    }
}
