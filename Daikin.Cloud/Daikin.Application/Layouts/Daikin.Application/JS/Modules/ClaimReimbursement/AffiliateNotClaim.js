const app = angular.module('app', ['ngFileUpload']);

const baseUrl = "http://spdev:3473/";

const listClaimCategory = [
    { ID: '', Name: 'Please Select', Cost_Center: '', Item_ID: 0 },
    { ID: '1', Name: 'General Affair', Cost_Center: '0300500', Item_ID: 1 },
    { ID: '2', Name: 'Sparepart', Cost_Center: '0500300', Item_ID: 2 },
    { ID: '3', Name: 'Business Planning', Cost_Center: '0200700', Item_ID: 3 },
    { ID: '4', Name: 'SCM', Cost_Center: '0200300', Item_ID: 4 },
    { ID: '5', Name: 'Technical Support', Cost_Center: '0500100', Item_ID: 5 }
];

const ddlExpenseType = [
    {
        'Active': 1, 'Expense Type': 'Please Select', 'GL': '', 'Item_ID': 0, 'GL Description': '', 'Material_Code': 'Please Select', 'Material Description': ''
    },
    {
        'Active': 1, 'Expense Type': 'Shipping Expense', 'GL': '5271100000', 'Item_ID': 1, 'GL Description': 'SHIPPING AND HANDLING EXPENSE', 'Material_Code': 'ZGA010000005', 'Material Description': 'Shipping and Handling Expense'
    },
    {
        'Active': 0, 'Expense Type': 'Biaya Materai', 'GL': '5271700000', 'Item_ID': 0, 'GL Description': 'OFFICE SUPPLIES EXPENSE', 'Material_Code': 'ZGA010005002', 'Material Description': 'Stamp Duty'
    }
];

const ddlBPNPaidBy = [
    { Id: 0, Display: 'Please Select', Value: '' },
    { Id: 1, Display: 'Daikin', Value: 'Daikin' },
    { Id: 2, Display: 'Vendor', Value: 'Vendor' }
];

const mappingPopUp = {
    'PPJK': {
        sourceTable: 'MasterVendorBankAffiliate',
        headerColumns: [
            { db_col: "Bank_Account_Name", name: "Account Name" },
            { db_col: "Bank_Key", name: "Bank Key" },
            { db_col: "Bank_Account_No", name: "Account No" },
            { db_col: "Bank_Name", name: "Bank Name" },
            { db_col: "Partner_Bank", name: "Partner Bank" },
        ],
        sourceData: [
            { db_col: "Bank_Account_Name", name: "Account Name" },
            { db_col: "Bank_Key", name: "Bank Key" },
            { db_col: "Bank_Account_No", name: "Account No" },
            { db_col: "Bank_Name", name: "Bank Name" },
            { db_col: "Partner_Bank", name: "Partner Bank" },
            { db_col: "Vendor_Name", name: "Vendor Name" },
            { db_col: "Vendor_Number", name: "Vendor Number" }
        ]
    },
    'Vendor Detail': {
        sourceTable: 'MasterVendorAffiliate',
        headerColumns: [
            { db_col: "Vendor_Name", name: "Vendor Name" },
            { db_col: "Vendor_Number", name: "Vendor Number" },
            { db_col: "Recon_Account", name: "Recon Account" },
        ],
        sourceData: [
            { db_col: "Vendor_Name", name: "Vendor Name" },
            { db_col: "Vendor_Number", name: "Vendor Number" },
            { db_col: "Recon_Account", name: "Recon Account" },
        ]
    }
};

const ddlGLExpense = [
    { No: 1, GL_Expense: "5271100000 SHIPPING HANDLING EXPENSE (BEA MASUK)", Material: "ZGA010000005", GL: "5271100000", Material_Description: "SHIPPING HANDLING EXPENSE (BEA MASUK)" },
    { No: 2, GL_Expense: "1492000020 VAT / VALUE ADDED TAX IMPORT (IN)", Material: "", GL: "1492000020", Material_Description: "VAT / VALUE ADDED TAX IMPORT (IN)" },
    { No: 3, GL_Expense: "1441000010 PREPAID TAX 22", Material: "", GL: "1441000010", Material_Description: "PREPAID TAX 22" },
    { No: 4, GL_Expense: "6199000010 TAX EXPENSE (WHT&VAT)", Material: "ZCO010000002", GL: "6199000010", Material_Description: "TAX EXPENSE (WHT&VAT)" }
];

const ddlVAT = [
    { ID: 0, Title: 'Please Select a Value', Name: 'Please select a value', Percentage: 0, GL: '1492000010' },
    { ID: 1, Title: 'I1', Name: 'Input VAT 10%', Percentage: 0.1000, GL: '1492000010' },
    { ID: 2, Title: 'I2', Name: 'Input VAT 1%', Percentage: 0.0100, GL: '1492000010' },
    { ID: 3, Title: 'I0', Name: 'Input VAT 0%', Percentage: 0.0000, GL: '1492000010' },
    { ID: 4, Title: 'I3', Name: 'Input VAT 11%', Percentage: 0.1100, GL: '1492000010' },
    { ID: 5, Title: 'I4', Name: 'Input VAT 1.1%', Percentage: 0.0110, GL: '1492000010' },
    { ID: 6, Title: 'I5', Name: 'Input VAT 12%', Percentage: 0.1200, GL: '1492000010' },
    { ID: 7, Title: 'I6', Name: 'Input VAT 1.2%', Percentage: 0.0120, GL: '1492000010' }
];


//const ddlWHT = [
//    { ID: 0, Code: '', Title: '', "Type": "Please Select", "Percentage": 0.000 },
//    { ID: 1, Code: '00', Title: 'NON WHT - 0%', "Type": "NON WHT - 0%", "Percentage": 0.000 },
//    { ID: 2, Code: '01', Title: 'PPh 26 - 10%', "Type": "PPh 26 - 10%", "Percentage": 0.100 }
//];

const ddlWHT = [
    { ID: 0, Code: '', Title: '', "Type": "Please Select", "Percentage": 0.000 },
    { ID: 1, Code: "01", Title: "21 NPWP - 5%", Type: "21 NPWP - 5%", Percentage: 0.0250 },
    { ID: 2, Code: "02", Title: "21 NON NPWP - 6%", Type: "21 NON NPWP - 6%", Percentage: 0.0300 },
    { ID: 3, Code: "03", Title: "21 PROGRESSIVE", Type: "21 PROGRESSIVE", Percentage: 0.0000 },
    { ID: 4, Code: "04", Title: "23 NPWP - 2%", Type: "23 NPWP - 2%", Percentage: 0.0200 },
    { ID: 5, Code: "05", Title: "4(2) - 10%", Type: "4(2) - 10%", Percentage: 0.1000 },
    { ID: 6, Code: "06", Title: "SKB PPH - 0%", Type: "SKB PPH - 0%", Percentage: 0.0000 },
    { ID: 7, Code: "07", Title: "NON WHT - 0%", Type: "NON WHT - 0%", Percentage: 0.0000 },
    { ID: 8, Code: "08", Title: "4(2) - 1.75%", Type: "4(2) - 1.75%", Percentage: 0.0175 },
    { ID: 9, Code: "09", Title: "PPh 26 - 20%", Type: "PPh 26 - 20%", Percentage: 0.2000 },
    { ID: 10, Code: "010", Title: "PPh 26 - 10%", Type: "PPh 26 - 10%", Percentage: 0.1000 },
    { ID: 11, Code: "011", Title: "4(2) - 6%", Type: "4(2) - 6%", Percentage: 0.0600 },
    { ID: 12, Code: "012", Title: "4(2) - 3.5%", Type: "4(2) - 3.5%", Percentage: 0.0350 },
    { ID: 13, Code: "013", Title: "PPH 4(2) – PP46 UMKM 0%", Type: "PPH 4(2) – PP46 UMKM 0%", Percentage: 0.0000 },
    { ID: 14, Code: "014", Title: "PPh 15 - 1.2%", Type: "PPh 15 - 1.2%", Percentage: 0.0120 },
    { ID: 15, Code: "015", Title: "PPh 23 - Asset", Type: "PPh 23 - Asset", Percentage: 0.0000 },
    { ID: 16, Code: "016", Title: "21 NON NPWP - 6% REBATE", Type: "21 NON NPWP - 6% REBATE", Percentage: 0.0600 },
    { ID: 17, Code: "017", Title: "PPh 4(2) – 2.65%", Type: "PPh 4(2) – 2.65%", Percentage: 0.0265 },
    { ID: 18, Code: "018", Title: "PPH 23 - NON NPWP", Type: "PPH 23 - NON NPWP", Percentage: 0.0400 },
    { ID: 19, Code: "019", Title: "PPH 21 - Peserta Kegiatan 5%", Type: "PPH 21 - Peserta Kegiatan 5%", Percentage: 0.0500 },
    { ID: 20, Code: "020", Title: "PPH23 – Hadiah & Penghargaan 15%", Type: "PPH23 – Hadiah & Penghargaan 15%", Percentage: 0.1500 },
    { ID: 21, Code: "021", Title: "PPh 23 - 6%", Type: "PPh 23 - 6%", Percentage: 0.0600 },
    //{ ID: 1, Code: '00', Title: 'NON WHT - 0%', "Type": "NON WHT - 0%", "Percentage": 0.000 },
    //{ ID: 2, Code: '01', Title: 'PPh 26 - 10%', "Type": "PPh 26 - 10%", "Percentage": 0.100 }
];

const approvalAction = {
    1: { Name: 'Approve', ID: 7 },
    2: { Name: 'Reject', ID: 6 },
    3: { Name: 'Revise', ID: 5 }
};

const enableStatus = [0, 5];    // fields are enabled when in revise mode (5), or when inserting data for the very first time (0)

const ddlRemarksTemplate = [
    { ID: 1, Remarks: 'Tax Invoice', Outcome: false, Reason_Rejection: '' },
    { ID: 2, Remarks: 'Original Document', Outcome: false, Reason_Rejection: '' },
    { ID: 3, Remarks: 'Stamp Duty', Outcome: false, Reason_Rejection: '' },
    { ID: 4, Remarks: 'Other', Outcome: false, Reason_Rejection: '' }
];

app.directive('button', function () {
    return {
        restrict: 'E',
        link: function (scope, elem, attrs) {
            if (attrs.ngClick || attrs.href === '' || attrs.href === '#') {
                elem.on('click', function (e) {
                    e.preventDefault();
                });
            }
        }
    };
});

app.directive("datepicker", function () {
    return {
        restrict: "A",
        require: "ngModel",
        link: function (scope, elem, attrs, ngModelCtrl) {
            const updateModel = function (dateText) {
                scope.$apply(function () {
                    ngModelCtrl.$setViewValue(dateText);
                });
            };
            const options = {
                dateFormat: "d M yy",
                onSelect: function (dateText) {
                    updateModel(dateText);
                }
            };
            elem.datepicker(options);
        }
    }
});

app.directive('loading', ['$http', function ($http) {
    return {
        restrict: 'A',
        link: function (scope, elm, attrs) {
            scope.isLoading = function () {
                return $http.pendingRequests.length > 0;
            };

            scope.$watch(scope.isLoading, function (v) {
                if (v) {
                    elm.show();
                } else {
                    elm.hide();
                }
            });
        }
    };

}]);

app.service('svc', function ($http) {
    this.svc_LoadInitialData = function () {
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/AffiliateNotCalimInitialLoad",
            data: {},
            dataType: "json"
        });
    };

    this.svc_PopUpList = function (SearchTable, PageIndex, SearchBy, Keywords) {
        const param = {
            input: {
                searchTabl: SearchTable,
                searchCol: SearchBy,
                searchVal: Keywords,
                searchLike: 1,
                pageIndx: PageIndex,
                pageSize: 5,
            },

            output: {
                RecordCount: 0,
            }
        };
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/PopList.asmx/PopUpListData",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    };

    this.svc_Submit = function (Header, Details, Attachments) {
        const param = {
            Header, Details, Attachments
            };
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/AffiliateNotClaimSave",
            data: JSON.stringify(param),
            dataType: "json"
        });
    };

    this.svc_GetDataByID = function (formNo) {
        const param = { Form_No: formNo };
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/GetDataAffiliateNotClaim",
            data: JSON.stringify(param),
            dataType: "json"
        });
    };

    this.svc_GetHistoryLog = function (Module_Code, Form_No, Transaction_ID) {
        const param = {
            'Form_No': Form_No, 'Module_Code': Module_Code, 'Transaction_ID': Transaction_ID
        };
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/Master.asmx/GetHistoryLog",
            data: JSON.stringify(param),
            dataType: "json"
        });
    };

    this.svc_ExecuteApprovalAction = function (Action_Obj, Form_No, Details, Remarks) {
        const param = {
            'Action': Action_Obj,
            'Form_No': Form_No,
            'Details': Details,
            'Remarks': Remarks
        };
        console.log(param);
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/AffiliateNotClaimApproval",
            data: JSON.stringify(param),
            dataType: "json"
        });
    };
});

app.controller('ctrl', function ($scope, svc, Upload, $timeout) {
    // Variable declaration

    $scope.Date = {
        Start: DateFormat_dMyy(new Date(new Date().setDate(1))),
        End: DateFormat_dMyy(new Date())
    };

    $scope.Enabled = true;
    $scope.EnableField = true;
    // $scope.ListClaimCategory = listClaimCategory;
    // $scope.ClaimCategory = $scope.ListClaimCategory[0];
    $scope.ListExpenseType = ddlExpenseType.filter(ex => ex.Active === 1);
    $scope.ExpenseType = $scope.ListExpenseType[0];
    $scope.ListBPNPaidBy = ddlBPNPaidBy;
    $scope.BPNPaidBy = $scope.ListBPNPaidBy[0];
    $scope.BussPlace = {};
    $scope.ListBussPlace = [];

    $scope.showAddRowButton = false;
    $scope.PaidByEnabled = false;
    $scope.AddMoreDetails = "";
    $scope.showModal = "none";
    $scope.MaxContent = "max-content";
    $scope.popUpModule = "";
    $scope.popUpRowIndex = 0;
    $scope.popUpSearchTable = "";
    $scope.popUpSearchBy = "";
    $scope.popUpSearchKeyword = "";
    $scope.popUpTableHeader = [];
    $scope.popUpSearchOptions = [];
    $scope.popUpFields = [];
    $scope.popUpCurrPageIndex = 1;
    $scope.popUpTotalRecords = 0;
    $scope.popUpTotalPageCount = 0;
    $scope.PopUpData = [];

    $scope.Header = {
        ID: 0,
        Item_ID: 0,
        Form_No: 'GENERATED ON SUBMIT',
        Request_Date: $scope.Date['End'],
        Requester_Name: '',
        Requester_Email: '',
        Requester_Department: '',
        Requester_Branch: '',
        PPJK_Invoice_Date: $scope.Date['End'],
        PPJK_Invoice_No: '',
        PIB: '',
        PIB_Number: '',
        PPJK: '',
        Bank_Account_No: '',
        Bank_Account_Name: '',
        Partner_Bank: '',
        Bank_Name: '',
        Bank_Key: '',
        Vendor_Name: '',
        Vendor_Number: '',
        Grand_Total: 0,
        Total_Tax_Base: 0,
        Total_VAT_Amount: 0,
        Total_WHT_Amount: 0,
        Approver_Role_ID: 0,
        Approval_Status: 0,
        Index_Approver: 0
    };

    $scope.MandatoryAttachments = [
        {
            Id: 0,
            Attachment_FileName: '',
            Size: 0,
            Type: "",
            Header_ID: $scope.Header.ID || 0,
            Document_Title: 'Invoice, PIB, BPN, Tax Invoice',
            File_Url: '',
            Show: true
        }
    ];

    $scope.OptionalAttachments = [
        {
            Id: 1,
            Attachment_FileName: '',
            Size: 0,
            Type: "",
            Header_ID: $scope.Header.ID || 0,
            Document_Title: 'Others',
            File_Url: ''
        }
    ];

    $scope.TextWithPIB = '';
    $scope.TextWithoutPIB = 'NOT CLAIM';
    $scope.Texting = '';

    $scope.Details = [];
    $scope.DefaultDetails = [];
    $scope.Remarks = [];
    $scope.ExtraDetails = [];
    $scope.canInsert = false;

    $scope.ddlVAT = ddlVAT;
    $scope.ddlWHT = ddlWHT;

    $scope.Outcome = 0;
    $scope.Comment = '';
    $scope.IsCurrentApprover = false;
    $scope.IsDocumentReceiver = false;
    $scope.IsRequestor = true;
    $scope.IsDocumentReceived = false;
    $scope.IsFinanceVerifier = false;
    $scope.IsTaxVerifier = false;
    $scope.ResponderName = '';
    $scope.ResponderAccount = '';
    $scope.ResponderEmail = '';
    $scope.ResponderRole = '';
    $scope.HistoryLog = [];

    // End variable declaration

    $scope.RefreshDetails = function () {
        $scope.Details = $scope.canInsert ?
            $scope.DefaultDetails.concat($scope.ExtraDetails)
            : angular.copy($scope.DefaultDetails);
    };

    $scope.FormatDisplayDate = function () {
        const date = new Date($scope.Header.PPJK_Invoice_Date);
        const result = date.toLocaleString('en-US', { month: 'short' }).toUpperCase() + String(date.getFullYear()).slice(-2);
        return result;
    };

    $scope.RefreshTextWithoutPIB = function () {
        const expenseType = $scope.ExpenseType.GL ? $scope.ExpenseType['Expense Type'] : '';
        $scope.TextWithoutPIB = 'NOT CLAIM ' + expenseType + ' ' + $scope.Header.PPJK_Invoice_No + ' ' + $scope.FormatDisplayDate($scope.Header.PPJK_Invoice_Date);
        if ($scope.Header.PIB === 'Yes' && $scope.BPNPaidBy.Value === 'Daikin') {
            $scope.Texting = $scope.TextWithPIB.toUpperCase();
        } else {
            $scope.Texting = $scope.TextWithoutPIB.toUpperCase();
        }
        //$scope.UpdateDetailsTexting($scope.Texting);
        $scope.UpdateJurnal1Texting($scope.Texting);
        $scope.UpdateJurnal2Texting($scope.Texting);
    };

    $scope.RefreshTextWithPIB = function () {
        $scope.TextWithPIB = 'NOT CLAIM ' + $scope.Header.PIB_Number + ' ' + $scope.FormatDisplayDate($scope.Header.Request_Date);
        if ($scope.Header.PIB === 'Yes' && $scope.BPNPaidBy.Value === 'Daikin') {
            $scope.Texting = $scope.TextWithPIB.toUpperCase();
        } else {
            $scope.Texting = $scope.TextWithoutPIB.toUpperCase();
        }
        //$scope.UpdateDetailsTexting($scope.Texting);
        $scope.UpdateJurnal1Texting($scope.Texting);
    };

    $scope.UpdateDetailsTexting = function (text) {
        $scope.Details.forEach(function (item) {
            item.Texting = text;
        });
    };

    $scope.UpdateJurnal1Texting = function (text) {
        // Jurnal 1 hanya sampe item ke 4
        for (let i = 0; i < 4; i++) {
            $scope.Details[i].Texting = text;
        }
    };

    $scope.UpdateJurnal2Texting = function (text) {
        for (let i = 4; i < $scope.Details.length; i++) {
            $scope.Details[i].Texting = text;
        }
    };

    $scope.UpdateDetailsDocumentDate = function (detail) {
        if (detail.No !== 1) return;
        for (let idx = 1; idx <= 3; idx++) {
            $scope.Details[idx].Document_Date = detail.Document_Date;
        }
    };

    function populateInitialDetails() {
        const details = [];
        for (let i = 1; i <= 4; i++) {
            const glObj = ddlGLExpense.find(gl => gl.No === i);
            details.push({
                Is_Extra: false,
                No: i,
                Document_Date: $scope.Date['End'],
                Customer_Name: '',
                Customer_No: '',
                GL_Display: glObj.GL_Expense.toUpperCase(),
                GL: glObj.GL,
                Material: glObj.Material,
                Material_Description: glObj.Material_Description,
                Vendor_Name: 'BEA CUKAI',
                Vendor_Number: '9000004',
                Tax_Base: 0,
                Tax_Code: glObj.GL === '1492000020' ? 'I3' : 'I0',
                VAT_Amount: 0,
                VAT_Amount_Display: '(value sudah di tax base)',
                Tax_Invoice_Number: 'TANPA FAKTUR PAJAK',
                Temp_Tax_Invoice_Number: '',
                Texting: 'CLAIM ',
                WHT_Type: '',
                WHT_Amount: 0,
                Total_Amount: 0,
                Enabled: false,
                EnableDetailDate: i === 1,
                Is_Enable: false,
                ddlVAT: $scope.ddlVAT,
                ddlWHT: $scope.ddlWHT,
                ddlMaterial: []
            });
        }
        return details;
    };

    $scope.PopulateInitialDetails = function () {
        const details = [];
        for (let i = 1; i <= 4; i++) {
            const glObj = ddlGLExpense.find(gl => gl.No === i);
            details.push({
                Is_Extra: false,
                No: i,
                Document_Date: $scope.Date['End'],
                Customer_Name: '',
                Customer_No: '',
                GL_Display: glObj.GL_Expense.toUpperCase(),
                GL: glObj.GL,
                Material: glObj.Material,
                Material_Description: glObj.Material_Description,
                Vendor_Name: 'BEA CUKAI',
                Vendor_Number: '9000004',
                Tax_Base: 0,
                Tax_Code: glObj.GL === '1492000020' ? 'I3' : 'I0',
                VAT_Amount: 0,
                VAT_Amount_Display: '(value sudah di tax base)',
                Tax_Invoice_Number: 'TANPA FAKTUR PAJAK',
                Temp_Tax_Invoice_Number: '',
                Texting: 'CLAIM ',
                WHT_Type: '',
                WHT_Amount: 0,
                Total_Amount: 0,
                Enabled: false,
                EnableDetailDate: i === 1,
                Is_Enable: false,
                ddlVAT: $scope.ddlVAT,
                ddlWHT: $scope.ddlWHT,
                ddlMaterial: []
            });
        }
        return details;
    };

    $scope.MappingApproverData = function (data) {
        $scope.Header.Approval_Status = data.Header.Approval_Status;
        $scope.Header.Index_Approver = data.Header.Index_Approver;
        $scope.Header.Approver_Role_ID = data.Header.Pending_Approver_Role_ID;
        $scope.IsRequestor = data.IsRequestor;
        $scope.IsCurrentApprover = data.IsCurrentApprover;
        $scope.IsDocumentReceiver = data.IsDocumentReceiver;
        $scope.IsDocumentReceived = data.IsDocumentReceived;
        $scope.IsFinanceVerifier = data.IsFinanceVerifier;
        $scope.IsTaxVerifier = data.IsTaxVerifier;
        $scope.ResponderName = $scope.IsCurrentApprover ? data.CurrentLoginName : "";
        $scope.ResponderAccount = $scope.IsCurrentApprover ? data.CurrentLoginAccount : "";
        $scope.ResponderEmail = $scope.IsCurrentApprover ? data.CurrentLoginEmail : "";
        $scope.ResponderRole = $scope.IsCurrentApprover ? data.Header.Pending_Approver_Role : "";
    };

    $scope.MappingHeaderInput = function (data) {
        $scope.Header.ID = data.Header.ID;
        $scope.Header.Item_ID = data.Header.Item_ID;
        $scope.Header.Form_No = data.Header.Form_No;
        $scope.Header.Request_Date = formatDateString(data.Header.Request_Date);
        $scope.Header.Requester_Name = data.Header.Requester_Name;
        $scope.Header.Requester_Department = data.Header.Requester_Department;
        $scope.Header.Requester_Branch = data.Header.Branch;
        $scope.Header.PPJK = data.Header.PPJK;
        $scope.Header.PPJK_Invoice_Date = formatDateString(data.Header.PPJK_Invoice_Date);
        $scope.Header.PPJK_Invoice_No = data.Header.PPJK_Invoice_No;
        $scope.Header.PIB_Number = data.Header.PIB_Number;
        $scope.Header.PIB = data.Header.PIB;
        $scope.Header.Bank_Account_No = data.Header.Bank_Account_No;
        $scope.Header.Bank_Currency = (data.Header.Partner_Bank.includes("ID")) ? "IDR" : "USD";
        $scope.Enabled = enableStatus.indexOf(data.Header.Approval_Status) >= 0;
        $scope.EnableField = data.Header.Approval_Status === 0;
        $scope.AddMoreDetails = data.Detail.some(d => d.Jurnal_No > 1) ? "Yes" : "No";
        $scope.Texting = data.Header.Texting;
    };

    $scope.MappingHeaderDDL = function (data) {
        $scope.ListBussPlace = data.ListBussPlace;
        $scope.BussPlace = data.ListBussPlace.find(bp => bp.Code === data.Header.Requester_Business_Area);
        $scope.ClaimCategory = $scope.ListClaimCategory.find(c => c.Name === data.Header.Category);
        $scope.ExpenseType = $scope.ListExpenseType.find(e => e['Expense Type'] === data.Header.Expense_Type);
        $scope.BPNPaidBy = data.Header.BPN_Paid_By ?
            $scope.ListBPNPaidBy.find(bpn => bpn.Display === data.Header.BPN_Paid_By) : $scope.ListBPNPaidBy[0];
    };

    function mappingDataHeader(data) {
        $scope.MappingHeaderInput(data);
        $scope.MappingApproverData(data);
        $scope.MappingHeaderDDL(data);
    };

    $scope.MappingDataHeader = function (data) {
        $scope.MappingHeaderInput(data);
        $scope.MappingApproverData(data);
        $scope.MappingHeaderDDL(data);
    };

    function mappingDataDetail(data) {
        $scope.Details = [];
        data.Detail.forEach((d) => {
            const detail = {
                Is_Extra: d.Is_Extra,
                No: d.No,
                Document_Date: formatDateString(d.Document_Date),
                Customer_Name: '',
                Customer_No: '',
                GL_Display: (d.GL + ' ' + d.Material_Description).toUpperCase(),
                GL: d.GL,
                Material: d.Material,
                Material_Description: d.Material_Description,
                Vendor_Name: d.Vendor_Name,
                Vendor_Number: d.Vendor_Number,
                Tax_Base: (d.Tax_Base),
                Tax_Code: d.Tax_Code,
                VAT_Amount: (d.VAT_Amount),
                VAT_Amount_Display: '',
                Tax_Invoice_Number: d.Tax_Invoice_Number,
                Temp_Tax_Invoice_Number: d.Tax_Invoice_Number,
                Texting: d.Texting.toUpperCase(),
                WHT_Type: d.WHT_Type,
                WHT_Amount: (d.WHT_Amount),
                Total_Amount: (d.Total_Amount),
                Enabled: (data.Header.Approval_Status === 4 || [0].indexOf(data.Header.Approval_Status) < 0) ? false : d.Enabled,
                EnableDetailDate: false,
                Is_Enable: d.Enabled,
                ddlVAT: $scope.ddlVAT,
                ddlWHT: $scope.ddlWHT,
                ddlMaterial: d.Is_Extra ? ddlExpenseType.filter(d => d.Active === 1) : []
            };
            $scope.Details.push(detail);
            $scope.OnChangeDDLVAT(detail, true);
        });
    };

    $scope.MappingDataDetail = function (data) {
        //const details = [];
        $scope.Details = [];
        data.Detail.forEach((d) => {
            const detail = {
                Is_Extra: d.Is_Extra,
                No: d.No,
                Document_Date: formatDateString(d.Document_Date),
                Customer_Name: '',
                Customer_No: '',
                GL_Display: (d.GL + ' ' + d.Material_Description).toUpperCase(),
                GL: d.GL,
                Material: d.Material,
                Material_Description: d.Material_Description,
                Vendor_Name: d.Vendor_Name,
                Vendor_Number: d.Vendor_Number,
                Tax_Base: (d.Tax_Base),
                Tax_Code: d.Tax_Code,
                VAT_Amount: (d.VAT_Amount),
                VAT_Amount_Display: '',
                Tax_Invoice_Number: d.Tax_Invoice_Number,
                Temp_Tax_Invoice_Number: d.Tax_Invoice_Number,
                Texting: d.Texting.toUpperCase(),
                WHT_Type: d.WHT_Type,
                WHT_Amount: (d.WHT_Amount),
                Total_Amount: (d.Total_Amount),
                Enabled: (data.Header.Approval_Status === 4 || [0].indexOf(data.Header.Approval_Status) < 0) ? false : d.Enabled,
                EnableDetailDate: false,
                Is_Enable: d.Enabled,
                ddlVAT: $scope.ddlVAT,
                ddlWHT: $scope.ddlWHT,
                ddlMaterial: d.Is_Extra ? ddlExpenseType.filter(d => d.Active === 1) : []
            };
            //details.push(detail);
            $scope.Details.push(detail);
            $scope.OnChangeDDLVAT(detail, true);
        });
        //return details;
    };

    function mappingAttachment(listAttachment, isMandatory) {
        const arr = isMandatory ? $scope.MandatoryAttachments : $scope.OptionalAttachments;
        const filtered = listAttachment.filter(at => at.Is_Mandatory === isMandatory);
        arr.forEach(target => {
            filtered.forEach(source => {
                if (target.Document_Title === source.Doc_Type) {
                    target.Attachment_FileName = source.Attachment_Name,
                        target.File_Url = source.File_Url;
                    target.Show = true;
                }
            });
        });
        return arr;
    };

    $scope.MappingAttachment = function (listAttachment, isMandatory) {
        const arr = isMandatory ? $scope.MandatoryAttachments : $scope.OptionalAttachments;
        const filtered = listAttachment.filter(at => at.Is_Mandatory === isMandatory);
        arr.forEach(target => {
            filtered.forEach(source => {
                if (target.Document_Title === source.Doc_Type) {
                    target.Attachment_FileName = source.Attachment_Name,
                        target.File_Url = source.File_Url;
                    target.Show = true;
                    //if (isMandatory) {
                    //    target.Show = $scope.Header.PIB === "Yes";
                    //}
                }
            });
        });
        return arr;
    };

    function loadInitialData() {
        svc.svc_LoadInitialData().then(function (response) {
            document.title = 'Affiliate Not Claim - New Form';
            const data = JSON.parse(response.data.d);
            if (!data.ProcessSuccess) {
                console.log(data.InfoMessage);
                return;
            }
            $scope.Header.Requester_Name = data.CurrentLoginName;
            $scope.Header.Requester_Email = data.CurrentLoginEmail;
            $scope.Header.Requester_Department = data.CurrentUserLoginDept;
            $scope.Header.Requester_Branch = data.CurrentUserLoginBranch;
            $scope.ListBussPlace = data.ListBussPlace;
            $scope.BussPlace = $scope.ListBussPlace[0];
            // $scope.Details = $scope.PopulateInitialDetails();
            $scope.Details = populateInitialDetails();
            $scope.RefreshTextWithoutPIB();
            $scope.RefreshTextWithPIB();
            mapDropDownHeader(data);
        }).catch(function (err) {
            console.log(err);
        });
    };

    $scope.LoadInitialData = function () {
        svc.svc_LoadInitialData().then(function (response) {
            document.title = 'Affiliate Not Claim - New Form';
            const data = JSON.parse(response.data.d);
            if (!data.ProcessSuccess) {
                console.log(data.InfoMessage);
                return;
            }
            $scope.Header.Requester_Name = data.CurrentLoginName;
            $scope.Header.Requester_Email = data.CurrentLoginEmail;
            $scope.Header.Requester_Department = data.CurrentUserLoginDept;
            $scope.Header.Requester_Branch = data.CurrentUserLoginBranch;
            $scope.ListBussPlace = data.ListBussPlace;
            $scope.BussPlace = $scope.ListBussPlace[0];
            $scope.Details = $scope.PopulateInitialDetails();
            $scope.RefreshTextWithoutPIB();
            $scope.RefreshTextWithPIB();
            mapDropDownHeader(data);
        }).catch(function (err) {
            console.log(err);
        });
    };

    function getHistoryLog() {
        svc.svc_GetHistoryLog('M028', $scope.Header.Form_No, $scope.Header.ID).then(function (response) {
            const data = JSON.parse(response.data.d);
            console.log('History log response: ', data);
            $scope.HistoryLog = data.Logs;
        }).catch(function (err) {
            console.log('Error while fetching history log: ', err);
        });
    };

    $scope.GetHistoryLog = function () {
        svc.svc_GetHistoryLog('M028', $scope.Header.Form_No, $scope.Header.ID).then(function (response) {
            const data = JSON.parse(response.data.d);
            console.log('History log response: ', data);
            $scope.HistoryLog = data.Logs;
        }).catch(function (err) {
            console.log('Error while fetching history log: ', err);
        });
    };

    function loadDataById(id) {
        svc.svc_GetDataByID(id).then(function (response) {
            document.title = 'Affiliate Not Claim - ' + id;
            const json = JSON.parse(response.data.d);
            console.log('Get data by ID: ', json);
            mapDropDownHeader(json);
            mappingDataHeader(json);
            mappingDataDetail(json);
            $scope.MandatoryAttachments = mappingAttachment(json.Attachments, 1);
            $scope.OptionalAttachments = mappingAttachment(json.Attachments, 0);
            // $scope.MandatoryAttachments = $scope.MappingAttachment(json.Attachments, 1);
            // $scope.OptionalAttachments = $scope.MappingAttachment(json.Attachments, 0);
            // $scope.GetHistoryLog();
            getHistoryLog();
            if ($scope.Header.PIB === "Yes") {
                $scope.canInsert = ($scope.AddMoreDetails === "Yes");
            } else {
                $scope.canInsert = true;
            }
            //$scope.Remarks = json.ListRemarks || ddlRemarksTemplate;
            const remarks = populateRemarks(json.ListRemarks);
            $scope.Remarks = remarks.length > 1 ? remarks : ddlRemarksTemplate;
        }).catch(function (err) {
            console.error(err);
        });
    };

    $scope.LoadDataByID = function (ID) {
        svc.svc_GetDataByID(ID).then(function (response) {
            document.title = 'Affiliate Not Claim - ' + ID;
            const json = JSON.parse(response.data.d);
            console.log('Get data by ID: ', json);
            mapDropDownHeader(json);
            // $scope.MappingDataHeader(json);
            mappingDataHeader(json);
            $scope.MappingDataDetail(json);
            $scope.MandatoryAttachments = $scope.MappingAttachment(json.Attachments, 1);
            $scope.OptionalAttachments = $scope.MappingAttachment(json.Attachments, 0);
            $scope.GetHistoryLog();
            if ($scope.Header.PIB === "Yes") {
                $scope.canInsert = ($scope.AddMoreDetails === "Yes");
            } else {
                $scope.canInsert = true;
            }
            //$scope.Remarks = json.ListRemarks || ddlRemarksTemplate;
            const remarks = populateRemarks(json.ListRemarks);
            $scope.Remarks = remarks.length > 1 ? remarks : ddlRemarksTemplate;
            console.log('Enabled: ', $scope.Enabled);
            console.log("Data Header: ", $scope.Header);
            console.log("Mandatory attachments: ", $scope.MandatoryAttachments);
            console.log("Optional attachments: ", $scope.OptionalAttachments);
            console.log("Remarks: ", $scope.Remarks);
        }).catch(function (err) {
            alert(err);
        });
    };

    $scope.LoadData = function () {
        document.getElementById("DeltaTopNavigation").style.display = 'none';
        document.getElementById("SearchBox").style.display = 'none';
        const id = GetQueryString()["ID"];
        if (!id) {
            // $scope.LoadInitialData();
            loadInitialData();
            return;
        }
        // $scope.LoadDataByID(id);
        loadDataById(id);
    };

    $scope.PopUpDialog = function (module, rowIndex) {
        if ($scope.Header.Approval_Status === 4) return;
        $scope.showModal = "block";
        $scope.popUpModule = module;
        if (rowIndex) $scope.popUpRowIndex = rowIndex;
        const mapp = mappingPopUp[module];
        $scope.popUpTableHeader = mapp.sourceTable;
        $scope.popUpSearchOptions = mapp.headerColumns;
        $scope.popUpFields = mapp.sourceData;
        $scope.popUpSearchBy = $scope.popUpSearchOptions[0].name;
        $scope.PopUp_Search();
    };

    $scope.closeModal = function () {
        $scope.showModal = 'none';
        $scope.PopUpData = [];
        $scope.popUpSearchBy = "";
        $scope.popUpSearchKeyword = "";
    };

    $scope.PopUp_Search = function () {
        $scope.popUpCurrPageIndex = 1;
        const searchBy = $scope.popUpSearchOptions.find(op => op.name === $scope.popUpSearchBy).db_col;
        $scope.PopUp_List($scope.popUpTableHeader, $scope.popUpCurrPageIndex, searchBy, $scope.popUpSearchKeyword);
    };

    $scope.PopUp_Prev = function () {
        if ($scope.popUpCurrPageIndex > 1) {
            $scope.popUpCurrPageIndex -= 1;
            const searchBy = $scope.popUpSearchOptions.find(op => op.name === $scope.popUpSearchBy).db_col;
            $scope.PopUp_List($scope.popUpTableHeader, $scope.popUpCurrPageIndex, searchBy, $scope.popUpSearchKeyword);
        }
    };

    $scope.PopUp_Next = function () {
        if ($scope.popUpCurrPageIndex < $scope.popUpTotalPageCount) {
            $scope.popUpCurrPageIndex += 1;
            const searchBy = $scope.popUpSearchOptions.find(op => op.name === $scope.popUpSearchBy).db_col;
            $scope.PopUp_List($scope.popUpTableHeader, $scope.popUpCurrPageIndex, searchBy, $scope.popUpSearchKeyword);
        }
    };

    $scope.PopUp_List = function (tableName, pageIndex, searchBy, keywords) {
        if ($scope.popUpModule === 'PPJK') {
            searchBy += ';Vendor_Name;Active';
            keywords += ';bea cukai;1';
        }

        svc.svc_PopUpList(tableName, pageIndex, searchBy, keywords)
            .then(function (response) {
                const data = JSON.parse(response.data.d);
                if (!data.ProcessSuccess) {
                    alert(data.InfoMessage);
                    return;
                }
                const items = data.Logs;
                $scope.popUpTotalPageCount = data.TotalPages;
                $scope.popUpTotalRecords = data.TotalRecords;
                $scope.PopUpData = [];
                for (let i of items) {
                    $scope.PopUpData.push(generatePopUpObject(i));
                }
            }).catch(function (err) {
                console.log(err);
            });
    };

    $scope.PopUp_SelectItem = function (ID) {
        const selected = $scope.PopUpData.find(d => d.ID === ID);
        console.log("Selected item: ", selected);
        if ($scope.popUpModule === 'PPJK') {
            //$scope.Header.PPJK = selected.Bank_Account_Name;
            //$scope.Header.PPJK = selected.Partner_Bank + " - " + selected.Bank_Account_Name;
            //$scope.Header.Bank_Account_Name = selected.Bank_Account_Name;
            //$scope.Header.Bank_Account_No = selected.Bank_Account_No;
            //$scope.Header.Vendor_Name = selected.Vendor_Name;
            //$scope.Header.Vendor_Number = selected.Vendor_Number;
            //$scope.Header.Bank_Name = selected.Bank_Name;
            //$scope.Header.Partner_Bank = selected.Partner_Bank;
            //$scope.Header.Bank_Key = selected.Bank_Key;
            $scope.PopUp_MapDataPPJK(selected);
        } else if ($scope.popUpModule === 'Vendor Detail') {
            $scope.Details[$scope.popUpRowIndex].Vendor_Name = selected.Vendor_Name;
            $scope.Details[$scope.popUpRowIndex].Vendor_Number = selected.Vendor_Number;
            $scope.Details[$scope.popUpRowIndex].Recon_Account = selected.Recon_Account;
        }
        $scope.closeModal();
    };

    $scope.PopUp_MapDataPPJK = function (data) {
        $scope.Header.PPJK = data.Partner_Bank + " - " + data.Bank_Account_Name;
        $scope.Header.Bank_Account_Name = data.Bank_Account_Name;
        $scope.Header.Bank_Account_No = data.Bank_Account_No;
        $scope.Header.Vendor_Name = data.Vendor_Name;
        $scope.Header.Vendor_Number = data.Vendor_Number;
        $scope.Header.Bank_Name = data.Bank_Name;
        $scope.Header.Partner_Bank = data.Partner_Bank;
        $scope.Header.Bank_Key = data.Bank_Key;
        $scope.Header.Bank_Currency = (data.Partner_Bank.includes("ID")) ? "IDR" : "USD";
    };

    $scope.OnChangeAddMoreDetails = function () {
        $scope.canInsert = ($scope.AddMoreDetails === 'Yes');
        if ($scope.canInsert) {
            const hasExtra = $scope.Details.some(d => d.Is_Extra);
            if (!hasExtra) $scope.AddDetail();
        }
    };

    $scope.AddDetail = function () {
        const nextNo = $scope.Details.length + 1;
        $scope.Details.push({
            Is_Extra: true,
            No: nextNo,
            Document_Date: $scope.Date['End'],
            Customer_Name: '',
            Customer_No: '',
            GL: '',
            Material: 'Please Select',
            Material_Description: '',
            Vendor_Name: '',
            Vendor_Number: '',
            Tax_Base: 0,
            //Tax_Code: '',
            Tax_Code: $scope.ddlVAT[0].Title,
            VAT_Amount: 0,
            VAT_Amount_Display: '(value sudah di tax base)',
            Tax_Invoice_Number: '',
            Temp_Tax_Invoice_Number: '',
            //Texting: $scope.Texting,
            Texting: $scope.TextWithoutPIB,
            WHT_Type: '',
            WHT_Amount: 0,
            Total_Amount: 0,
            Enabled: true,
            EnableDetailDate: true,
            Is_Enable: true,
            Recon_Account: '',
            ddlVAT: $scope.ddlVAT,
            ddlWHT: $scope.ddlWHT,
            ddlMaterial: ddlExpenseType.filter(d => d.Active === 1)
        });
    };

    $scope.OnChangeBPNPaidBy = function () {
        const bpnPaidBy = $scope.BPNPaidBy.Value;
        if (bpnPaidBy === "Daikin") {
            $scope.Texting = $scope.TextWithPIB.toUpperCase();
            EnableAllDetailRows();
            DisableRow(4);

        } else if (bpnPaidBy === "Vendor") {
            $scope.Texting = $scope.TextWithoutPIB.toUpperCase();
            $scope.Header.PIB_Number = '';
            EnableAllDetailRows();
            DisableRow(2);
            DisableRow(3);
        } else {
            $scope.Texting = $scope.TextWithoutPIB.toUpperCase();
            $scope.Header.PIB_Number = '';
            DisableRow(1);
            DisableRow(2);
            DisableRow(3);
            DisableRow(4);
        }
        $scope.RefreshTextWithPIB();
    };

    $scope.OnChangeIsPIB = function () {
        $scope.PaidByEnabled = $scope.Header.PIB === 'Yes';
        //const bpnPaidBy = $scope.BPNPaidBy.Value;
        let bpnPaidBy = "";
        if ($scope.PaidByEnabled) {
            bpnPaidBy = $scope.BPNPaidBy.Value;
            $scope.OnChangeBPNPaidBy();
            //$scope.MandatoryAttachments.forEach(item => {
            //    item.Show = true;
            //});
            //if (bpnPaidBy === "Daikin") {
            //    EnableAllDetailRows();
            //    DisableRow(4);
            //    $scope.Texting = $scope.TextWithPIB.toUpperCase();
            //    $scope.UpdateDetailsTexting($scope.Texting);
            //} else if (bpnPaidBy === "Vendor") {
            //    EnableAllDetailRows();
            //    DisableRow(2);
            //    DisableRow(3);
            //}

            //if ($scope.AddMoreDetails === "Yes") {
            //    $scope.canInsert = true;
            //    const hasExtra = $scope.Details.some(d => d.Is_Extra);
            //    if (!hasExtra) $scope.AddDetail();
            //} else {
            //    $scope.canInsert = false;
            //}

            const hasExtra = $scope.Details.some(d => d.Is_Extra);
            if (!hasExtra) $scope.AddDetail();
        } else {
            $scope.BPNPaidBy = ddlBPNPaidBy[0];
            bpnPaidBy = $scope.BPNPaidBy.Value;
            $scope.Header.PIB_Number = '';
            //$scope.MandatoryAttachments[1].Show = false;
            //$scope.MandatoryAttachments[2].Show = false;
            //$scope.Texting = $scope.TextWithoutPIB.toUpperCase();
            //$scope.UpdateDetailsTexting($scope.Texting);
            EnableAllDetailRows();
            DisableRow(1);
            DisableRow(2);
            DisableRow(3);
            DisableRow(4);
            const hasExtra = $scope.Details.some(d => d.Is_Extra);
            if (!hasExtra) $scope.AddDetail();
            $scope.canInsert = true;
        }
    };

    $scope.OnChangeDDLMaterials = function (idx) {
        const detailObj = $scope.Details[idx];
        const materialObj = detailObj.ddlMaterial.find(m => m.Material_Code === detailObj.Material);
        $scope.Details[idx].GL_Display = (materialObj.GL + " - " + materialObj["Material Description"]).toUpperCase();
        $scope.Details[idx].GL = materialObj.GL;
        $scope.Details[idx].Material_Description = materialObj["Material Description"];
    };

    $scope.rowFilter = function (row) {
        //return $scope.canInsert || !row.Is_Extra;
        return $scope.Enabled ? ($scope.canInsert || !row.Is_Extra) : true;
    };

    $scope.OnChangeDDLVAT = function (detail, calculate) {
        try {
            //if (detail.Tax_Code === 'I0') {
            //    detail.Tax_Invoice_Number = 'TANPA FAKTUR PAJAK';
            //} else {
            //    detail.Tax_Invoice_Number = detail.Temp_Tax_Invoice_Number || '';
            //}
            if (detail.Tax_Code === 'I0') {
                detail.Tax_Invoice_Number = 'TANPA FAKTUR PAJAK';
            } else if (detail.Tax_Code === 'I3' && !detail.Is_Extra) {
                detail.Tax_Invoice_Number = 'TANPA FAKTUR PAJAK';
            } else {
                detail.Tax_Invoice_Number = detail.Temp_Tax_Invoice_Number || '';
            }
            detail.Tax_Base = toNumber(detail.Tax_Base);
            const vatResult = calculateVAT(detail, ddlVAT, calculate);
            const whtResult = calculateWHT(detail, ddlWHT, calculate);
            detail.Tax_Base = toFormatted(detail.Tax_Base);
            detail.VAT_Amount = toFormatted(vatResult.total);
            detail.WHT_Amount = toFormatted(whtResult.amount);
            const detailAmount = toNumber(detail.Tax_Base) + vatResult.total - whtResult.amount;
            detail.Total_Amount = toFormatted(detailAmount);
            $scope.Header.Grand_Total = sumGrandTotal($scope.Details, "Total_Amount");
            $scope.Header.Total_Tax_Base = sumGrandTotal($scope.Details, "Tax_Base");
            $scope.Header.Total_VAT_Amount = sumGrandTotal($scope.Details, "VAT_Amount");
            $scope.Header.Total_WHT_Amount = sumGrandTotal($scope.Details, "WHT_Amount");
        }
        catch (e) {
            console.log(e.message);
        }
    };

    $scope.DeleteRow = function (index) {
        $scope.Details.splice(index, 1);
        $scope.Header.Grand_Total = sumGrandTotal($scope.Details, "Total_Amount");
        $scope.Header.Total_Tax_Base = sumGrandTotal($scope.Details, "Tax_Base");
        $scope.Header.Total_VAT_Amount = sumGrandTotal($scope.Details, "VAT_Amount");
        $scope.Header.Total_WHT_Amount = sumGrandTotal($scope.Details, "WHT_Amount");
    };

    $scope.SelectFile = function (file, obj) {
        if (!file[0] || !file[0].name) return;
        obj.Attachment_FileName = file[0].name;
        obj.Size = file[0].size;
        obj.Type = file[0].type;
        obj.File_Url = `/Commercials/${file[0].name}`;
        $scope.UploadFile(file[0]);
    };

    $scope.UploadFile = function (files) {
        console.log("File: ", files);
        if (files.name.length <= 0) return;
        Upload.upload({
            url: '/_layouts/15/Daikin.Application/Handler/UploadHandler.ashx',
            data: { file: files }
        }).then(function (response) {
            console.log('Response: ', response);
        }, function (err) {
            if (err.status > 0) {
                alert(err.status + ': ' + err.data);
            }
        })
    };

    $scope.ResetAttachment = function (index, attachment) {
        attachment.Attachment_FileName = '';
        attachment.Size = 0;
        attachment.Type = '';
    };

    $scope.DeleteAttachment = function (index, files) {
        $scope.ResetAttachment(index, files);
        //if (!files || !files.Attachment_FileName || files.Attachment_FileName.length <= 0) return;
        //Upload.upload({
        //    url: '/_layouts/15/Daikin.Application/Handler/UploadHandler.ashx',
        //    data: {
        //        action: 'delete',
        //        fileName: files.Attachment_FileName
        //    }
        //}).then(function (response) {
        //    console.log('Delete success:', response.data);
        //    $scope.ResetAttachment(index, files);
        //}, function (err) {
        //    alert(err.status + ': ' + err.data);
        //});
    };

    $scope.ValidateApproval = function () {
        if (!$scope.Outcome) {
            alert("Please select the Approval decision!");
            return false;
        }
        const requireComment = $scope.Outcome === "2" || $scope.Outcome === "3";
        if (requireComment && !$scope.Comment) {
            alert("Please add your notes!");
            return false;
        }
        if ($scope.IsDocumentReceiver && !$scope.IsDocumentReceived && $scope.Outcome === "1") {
            alert("Please confirm that the document has been received");
            return false;
        }

        if ($scope.IsFinanceVerifier && $scope.Outcome === "1") {
            for (let i of $scope.Remarks) {
                if (!i.Outcome && !i.Reason_Rejection) {
                    alert(`Please insert the reason of rejection for ${i.Remarks}`);
                    return false;
                }
            }
        }

        const isInvalidWHT =
            $scope.IsTaxVerifier &&
            $scope.Outcome === "1" &&
            $scope.Details.filter(d => d.Is_Extra).some(det => !det.WHT_Type);

        if (isInvalidWHT) {
            alert("Please select WHT type!");
            return false;
        }
        return true;
    };

    $scope.Approval = function () {
        const details = generateApprovalDetailPayload();
        const remarks = generateApprovalRemaksPayload();
        if (!$scope.ValidateApproval()) return;
        const action = approvalAction[$scope.Outcome];
        const objAction = {
            'Action_ID': action.ID, 'Action_Name': action.Name, 'Approver_Name': $scope.ResponderName, 'Approver_Role': $scope.ResponderRole,
            'Approver_Account': $scope.ResponderAccount, 'Comment': $scope.Comment, 'IsDocumentReceived': $scope.IsDocumentReceived,
            'Approver_Email': $scope.ResponderEmail
        };
        //const Remarks = { 'Remarks': remarks };
        console.log('Param for approval: ', objAction);
        console.log('Details: ', details);
        if (confirm(action.Name + "?")) {
            svc.svc_ExecuteApprovalAction(objAction, $scope.Header.Form_No, details, remarks).then(function (response) {
                const data = JSON.parse(response.data.d);
                console.log(data);
                if (!data.ProcessSuccess) {
                    alert(data.InfoMessage);
                    return;
                }
                location.href = "/_layouts/15/Daikin.Application/Modules/PendingTask/PendingTaskList.aspx";
            }).catch(function (err) {
                console.log('Error on Approval function: ', err);
            });
        }
    };

    $scope.Submit = function () {
        console.log('Can Insert: ', $scope.canInsert);
        if (!validateHeader()) return;
        if (!validateDetail()) return;
        if (!validateAttachments()) return;
        const header = generateHeaderPayload();
        const details = generateDetailPayload();
        const attachments = generateAttachmentsPayload();
        console.log('Header: ', header);
        console.log('Detail: ', details);
        console.log('Attachment: ', attachments);
        if (confirm("Submit ?")) {
            svc.svc_Submit(header, details, attachments).then(function (response) {
                const data = JSON.parse(response.data.d);
                console.log(data);
                if (!data.ProcessSuccess && data.Status && data.Status === -1) {
                    alert(data.InfoMessage);
                    location.href = "/_layouts/15/Daikin.Application/Modules/ClaimReimbursement/list.aspx";
                    return;
                }

                if (!data.ProcessSuccess) {
                    alert(data.InfoMessage);
                    return;
                }
                location.href = "/_layouts/15/Daikin.Application/Modules/ClaimReimbursement/list.aspx";
            }).catch(function (err) {
                alert(err);
            });
        }
    };

    $scope.Close = function () {
        location.href = "/_layouts/15/Daikin.Application/Modules/ClaimReimbursement/List.aspx";
    };

    $scope.CloseApproval = function () {
        location.href = "/_layouts/15/Daikin.Application/Modules/PendingTask/PendingTaskList.aspx";
    };

    //function formatDateString(dateString) {
    //    //const arrDate = dateString.split(" ");
    //    //return `${arrDate[1]}-${arrDate[0]}-${arrDate[2]}`;
    //    const date = new Date(dateString);
    //    const year = String(date.getFullYear());
    //    const month = date.toLocaleString('en-US', { month: 'short' });
    //    const day = String(date.getDay());
    //    return `${day}-${month}-${year}`;
    //};

    function formatDateString(dateString) {
        // Fix "12:00AM" → "12:00 AM"
        dateString = dateString.replace(/(\d)(AM|PM)/, '$1 $2');

        const date = new Date(dateString);

        if (isNaN(date)) return "Invalid Date";

        const day = date.getDate();
        const month = date.toLocaleString('en-US', { month: 'short' });
        const year = date.getFullYear();

        return `${day}-${month}-${year}`;
    }


    function validateHeader() {
        if (!$scope.BussPlace.Code) {
            alert('Please select Business Place !');
            return false;
        }
        if (!$scope.Header.PPJK) {
            alert('Please select PPJJK !');
            return false;
        }
        if (!$scope.ClaimCategory.ID) {
            alert('Please select Claim Category !');
            return false;
        }
        if (!$scope.Header.PPJK_Invoice_No) {
            alert('Please insert PPJK Invoice Number !');
            return false;
        }
        if (!$scope.ExpenseType.GL) {
            alert('Please insert Expense Type !');
            return false;
        }
        if (!$scope.Header.PIB) {
            alert('Please select PIB !');
            return false;
        }
        if ($scope.Header.PIB === 'Yes' && !$scope.BPNPaidBy.Value) {
            alert('Please select BPN Paid By !');
            return false;
        }
        if ($scope.Header.PIB === 'Yes' && $scope.BPNPaidBy.Value === 'Daikin' && !$scope.Header.PIB_Number) {
            alert('Please insert PIB Number !');
            return false;
        }
        return true;
    };

    function validateDetail() {
        console.log("Details: ", $scope.Details);
        for (let i = 0; i < $scope.Details.length; i++) {
            const detail = $scope.Details[i];
            const filter = $scope.rowFilter(detail);
            console.log(`row: ${i + 1}`);
            console.log(`filter: ${filter}`);
            if (detail.Is_Extra && $scope.canInsert) {
                if (detail.Enabled && !toNumber(detail.Tax_Base)) {
                    alert(`Invalid data on row ${i + 1} : Please insert Tax Base Amount !`);
                    return false;
                }
                if (detail.Enabled && (!detail.Material || detail.Material === 'Please Select')) {
                    alert(`Invalid data on row ${i + 1} : Please select Material !`);
                    return false;
                }
                if (detail.Enabled && !detail.Vendor_Name) {
                    alert(`Invalid data on row ${i + 1} : Please select Vendor !`);
                    return false;
                }
                if (detail.Enabled && !detail.Tax_Code) {
                    alert(`Invalid data on row ${i + 1} : Please select Tax Code !`);
                    return false;
                }
                if (detail.Enabled && detail.Tax_Code && !detail.Tax_Invoice_Number) {
                    alert(`Invalid data on row ${i + 1} : Please insert Tax Invoice Number !`);
                    return false;
                }
            } else {
                if (detail.Enabled && filter && !toNumber(detail.Tax_Base)) {
                    alert(`Invalid data on row ${i + 1} : Please insert Tax Base Amount !`);
                    return false;
                }
            }
        }
        return true;
    };


    function validateAttachments() {
        for (let i = 0; i < $scope.MandatoryAttachments.length; i++) {
            const atc = $scope.MandatoryAttachments[i];
            if (!atc.Attachment_FileName && atc.Show) {
                alert(`${atc.Document_Title} needs to be uploaded`);
                return false;
            }
        }
        return true;
    };

    function generateHeaderPayload() {
        return {
            ID: $scope.Header.ID,
            Form_No: $scope.Header.Form_No,
            Request_Date: $scope.Header.Request_Date,
            Requester_Name: $scope.Header.Requester_Name,
            Requester_Email: $scope.Header.Requester_Email,
            Requester_Account: '',                                  // ini nanti di-set di controller atau web service
            Requester_Department: $scope.Header.Requester_Department,
            Branch: $scope.Header.Requester_Branch,
            Requester_Business_Area: $scope.BussPlace.Code,
            PPJK: $scope.Header.PPJK,
            Bank_Account_No: $scope.Header.Bank_Account_No,
            Bank_Account_Name: $scope.Header.Bank_Account_Name,
            Partner_Bank: $scope.Header.Partner_Bank,
            Bank_Name: $scope.Header.Bank_Name,
            Bank_Key: $scope.Header.Bank_Key,
            Vendor_Name: $scope.Header.Vendor_Name,
            Vendor_Number: $scope.Header.Vendor_Number,
            Category: $scope.ClaimCategory.Name,
            Category_Item_ID: $scope.ClaimCategory.Item_ID,
            PPJK_Invoice_Date: $scope.Header.PPJK_Invoice_Date,
            PPJK_Invoice_No: $scope.Header.PPJK_Invoice_No,
            Expense_Type: $scope.ExpenseType['Expense Type'],
            Expense_Type_Item_ID: $scope.ExpenseType.Item_ID,
            PIB: $scope.Header.PIB,
            BPN_Paid_By: $scope.BPNPaidBy.Value,
            PIB_Number: $scope.Header.PIB_Number,
            Grand_Total: $scope.Header.Grand_Total,
            Total_Tax_Base: $scope.Header.Total_Tax_Base,
            Total_VAT_Amount: $scope.Header.Total_VAT_Amount,
            Total_WHT_Amount: $scope.Header.Total_WHT_Amount,
            Approver_Role_ID: $scope.Header.Approver_Role_ID,
            Approval_Status: $scope.Header.Approval_Status,
            Approval_Status_Name: 'Submitted',
            Business_Area: $scope.BussPlace.Name,
            Business_Area_Item_ID: $scope.BussPlace.Business_Area_Item_ID,
            Index_Approver: $scope.Header.Index_Approver,
            Cost_Center: $scope.BussPlace.Short_x0020_Name + $scope.ClaimCategory.Cost_Center,
            Created_By: '',
            Texting: $scope.Texting,
            Item_ID: $scope.Header.Item_ID
        };
    };

    //function generateDetailPayload() {
    //    const details = [];
    //    let extraCount = 0;
    //    for (let i = 0; i < $scope.Details.length; i++) {
    //        const detail = $scope.Details[i];
    //        const filter = $scope.rowFilter(detail);
    //        if (detail.Is_Extra) extraCount += 1;
    //        if (filter) {
    //            details.push({
    //                No: i + 1,
    //                //Jurnal_No: !detail.Is_Extra ? 1 : 2,
    //                Jurnal_No: !detail.Is_Extra ? 1 : (extraCount + 1),
    //                Is_Extra: detail.Is_Extra,
    //                Document_Date: detail.Document_Date,
    //                Customer_Name: detail.Customer_Name,
    //                Customer_No: detail.Customer_No,
    //                GL: detail.GL,
    //                Material: detail.Material,
    //                Material_Description: detail.Material_Description || "",
    //                Vendor_Name: detail.Vendor_Name,
    //                Vendor_Number: detail.Vendor_Number,
    //                Recon_Account: detail.Recon_Account || "",
    //                Tax_Base: toNumber(detail.Tax_Base),
    //                Tax_Code: detail.Tax_Code,
    //                VAT_Amount: toNumber(detail.VAT_Amount).toString(),
    //                Tax_Invoice_Number: detail.Tax_Invoice_Number,
    //                Texting: detail.Texting,
    //                Total_Amount: toNumber(detail.Total_Amount),
    //                WHT_Amount: toNumber(detail.WHT_Amount) || 0,
    //                WHT_Type: detail.WHT_Type || '',
    //                Enabled: detail.Enabled
    //            });
    //        }
    //    }
    //    return details;
    //};

    function generateDetailPayload() {
        let extraCount = 0;
        return $scope.Details
            .filter(detail => $scope.rowFilter(detail))
            .map((detail, index) => {
                if (detail.Is_Extra) extraCount += 1;
                return {
                    No: index + 1,
                    // If not extra, it's 1. If extra, it's its sequential position among extras.
                    Jurnal_No: !detail.Is_Extra ? 1 : (extraCount + 1),
                    Is_Extra: !!detail.Is_Extra,
                    Document_Date: detail.Document_Date,
                    Customer_Name: detail.Customer_Name,
                    Customer_No: detail.Customer_No,
                    GL: detail.GL,
                    Material: detail.Material,
                    Material_Description: detail.Material_Description || "",
                    Vendor_Name: detail.Vendor_Name,
                    Vendor_Number: detail.Vendor_Number,
                    Recon_Account: detail.Recon_Account || "",
                    Tax_Base: toNumber(detail.Tax_Base),
                    Tax_Code: detail.Tax_Code,
                    VAT_Amount: toNumber(detail.VAT_Amount).toString(),
                    Tax_Invoice_Number: detail.Tax_Invoice_Number,
                    Texting: detail.Texting,
                    Total_Amount: toNumber(detail.Total_Amount),
                    WHT_Amount: toNumber(detail.WHT_Amount) || 0,
                    WHT_Type: detail.WHT_Type || '',
                    Enabled: detail.Enabled
                };
            });
    };

    function generateApprovalDetailPayload() {
        const details = [];
        let extraCount = 0;
        for (let i = 0; i < $scope.Details.length; i++) {
            const detail = $scope.Details[i];
            if (detail.Is_Extra) extraCount += 1;
            details.push({
                No: i + 1,
                //Jurnal_No: !detail.Is_Extra ? 1 : 2,
                Jurnal_No: !detail.Is_Extra ? 1 : (extraCount + 1),
                Is_Extra: detail.Is_Extra,
                Document_Date: detail.Document_Date,
                Customer_Name: detail.Customer_Name,
                Customer_No: detail.Customer_No,
                GL: detail.GL,
                Material: detail.Material,
                Material_Description: detail.Material_Description || "",
                Vendor_Name: detail.Vendor_Name,
                Vendor_Number: detail.Vendor_Number,
                Recon_Account: detail.Recon_Account || "",
                Tax_Base: toNumber(detail.Tax_Base),
                Tax_Code: detail.Tax_Code,
                VAT_Amount: toNumber(detail.VAT_Amount).toString(),
                Tax_Invoice_Number: detail.Tax_Invoice_Number,
                Texting: detail.Texting,
                Total_Amount: toNumber(detail.Total_Amount),
                WHT_Amount: toNumber(detail.WHT_Amount) || 0,
                WHT_Type: detail.WHT_Type || '',
                Enabled: detail.Is_Enable
            });
        }
        return details;
    };

    function generateApprovalRemaksPayload() {
        console.log("$scope.Remarks: ", $scope.Remarks);
        const remarks = [];
        $scope.Remarks.forEach(remark => {
            remarks.push({
                Outcome: remark.Outcome ? 'True' : 'False',
                ID: remark.ID,
                Reason_Rejection: remark.Reason_Rejection,
                Remarks: remark.Remarks
            })
            //remark.Outcome = remark.Outcome ? 'True' : 'False';
        });
        return remarks;
    };

    function generateAttachmentsPayload() {
        const attachments = [];
        for (let matc of $scope.MandatoryAttachments) {
            attachments.push({
                Doc_Type: matc.Document_Title,
                Is_Mandatory: 1,
                Attachment_Name: matc.Attachment_FileName,
                File_Url: baseUrl + "Commercials/" + matc.Attachment_FileName
            });
        }
        for (let opt of $scope.OptionalAttachments) {
            attachments.push({
                Doc_Type: opt.Document_Title,
                Is_Mandatory: 0,
                Attachment_Name: opt.Attachment_FileName,
                File_Url: baseUrl + "Commercials/" + opt.Attachment_FileName
            });
        }
        return attachments;
    };

    function DisableRow(rowNumber) {
        $scope.Details[rowNumber - 1].Enabled = false;
        $scope.Details[rowNumber - 1].EnableDetailDate = false;
    };

    function DisableAllDetailRows() {
        for (let det of $scope.Details) {
            det.Enabled = false;
            det.EnableDetailDate = false;
        }
    };

    function EnableAllDetailRows() {
        let i = 0
        for (let det of $scope.Details) {
            det.Enabled = true;
            det.EnableDetailDate = (i === 0) || (i > 3);
            i++;
        }
    };

    function sumGrandTotal(details, key) {
        let total = 0;
        details.forEach(function (detail) {
            total += toNumber(detail[key]);
        });
        return total;
    };

    function generatePopUpObject(data) {
        const obj = {};
        //for(let col of $scope.popUpSearchOptions) {
        //    obj[col.db_col] = data.find(x => x.Key === col.db_col).Value;
        //}
        for (let col of $scope.popUpFields) {
            obj[col.db_col] = data.find(x => x.Key === col.db_col).Value;
        }
        obj['ID'] = data.find(x => x.Key === 'ID').Value;
        return obj;
    };

    function toNumber(val) {
        if (!val) return 0;
        return parseFloat(val.toString().replace(/,/g, '')) || 0;
    };

    function toFormatted(val) {
        return addCommas(toNumber(val));
    };

    function calculateVAT(item, ddlVAT, calculate) {
        if (item.Tax_Code === 'I0') {
            return {
                amount: 0,
                percent: 0,
                total: 0
            };
        }
        if (item.Tax_Code === 'I3' && !item.Is_Extra) {
            return {
                amount: 0,
                percent: 0,
                total: 0
            };
        }

        const vat = ddlVAT.find(o => o.Title === item.Tax_Code);
        const percent = vat ? vat.Percentage : 0;
        const taxBase = toNumber(item.Tax_Base);

        const vatAmount = calculate
            ? percent * taxBase
            : toNumber(item.VAT_Amount);

        return {
            amount: vatAmount,
            percent: percent,
            total: vatAmount
        };
    };

    function calculateWHT(item, ddlWHT, calculate) {
        const wht = ddlWHT.find(o => o.Title === item.WHT_Type);
        if (!wht) return { amount: 0, name: '' };

        const amount = calculate
            ? toNumber(item.Tax_Base) * wht["Percentage"]
            : toNumber(item.WHT_Amount);

        return {
            amount: amount,
            name: wht.Type
        };
    };

    function calculateGrandTotal(items) {
        return items.reduce((sum, item) => {
            return sum + toNumber(item.Total_Amount);
        }, 0);
    };

    function populateRemarks(list) {
        list.forEach(remark => {
            remark.Outcome = (remark.Outcome === 'True');
        });
        return list;
    };

    function mapDropDownHeader(data) {
        $scope.ListClaimCategory = data['ClaimCategories'];
        $scope.ClaimCategory = $scope.ListClaimCategory[0];
        if (data.Header && data.Header.Category) {
            $scope.ClaimCategory = $scope.ListClaimCategory.find(c => c.Name === data.Header.Category);
        }
    };

    $scope.LoadData();
});