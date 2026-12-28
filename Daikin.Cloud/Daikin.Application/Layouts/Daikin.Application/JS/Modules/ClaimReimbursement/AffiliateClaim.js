const app = angular.module('app', ['ngFileUpload']);

const baseUrl = "http://spdev:3473/";

const mappingUserData = {
    "test1@daikin.co.id": { Branch: "Head Office", Department: "IT" }
};

const listCurrency = [
    { ID: '', Name: 'Please Select' },
    { ID: '1', Name: 'IDR' },
    { ID: '2', Name: 'JPY' },
    { ID: '3', Name: 'SGD' },
    { ID: '4', Name: 'USD' }
];

const listDetail = [
    { No: 1, Customer: {} }
];

const approvalAction = {
    1: { Name: 'Approve', ID: 7 },
    2: { Name: 'Reject', ID: 6 },
    3: { Name: 'Revise', ID: 5 }
};

const enableStatus = [0, 5];    // fields are enabled when in revise mode (5), or when inserting data for the very first time (0)

const textingComponents = {
    "Claim TYpe": "",
    "Customer No": "",
    "Supplier Invoice No": "",
    "Doc Date": ""
};

function toNumber(val) {
    if (!val) return 0;
    return parseFloat(val.toString().replace(/,/g, '')) || 0;
};

function toFormatted(val) {
    return addCommas(toNumber(val));
};

function normalizeZero(val) {
    return val && val.length > 0 ? val : '0';
};

function calculateVAT(item, ddlVAT, calculate) {
    if (item.Tax_Code === 'I0') {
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
    console.log(item.WHT_Type);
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

app.service("svc", function ($http) {
    this.svc_LoadInitialData = function () {
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/AffiliateClaimInitialLoad",
            data: {},
            dataType: "json"
        });
    };

    this.svc_Submit = function (header, details, attachments) {
        const param = {
            header, details, attachments
        };
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/AffiliateClaimSave",
            data: JSON.stringify(param),
            dataType: "json"
        });
    };

    this.svc_GetDataByID = function (formNo) {
        const param = { Form_No: formNo };
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/GetDataAffiliateClaim",
            data: JSON.stringify(param),
            dataType: "json"
        });
    };

    this.svc_ExecuteApprovalAction = function (Action_Obj, Form_No, Vendor_Bank_Obj, Details) {
        const param = {
            'Action': Action_Obj,
            'Form_No': Form_No,
            'Vendor_Bank': Vendor_Bank_Obj,
            'Details': Details
        };
        return $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/ClaimReimbursement.asmx/AffiliateClaimApproval",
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

});

app.controller("ctrl", function ($scope, svc, Upload, $timeout) {
    // Variable innitialization
    const date = {
        Start: DateFormat_ddMMMyyyy(new Date(new Date().setDate(1))),
        End: DateFormat_ddMMMyyyy(new Date())
    };

    $scope.ddlVAT = [];
    $scope.ddlWHT = [];

    $scope.showModal = "none";
    $scope.ntx = {
        Comment: ''
    };
    $scope.Outcome = 0;
    $scope.IsCurrentApprover = false;
    $scope.IsDocumentReceiver = false;
    $scope.IsRequestor = true;
    $scope.IsDocumentReceived = false;
    $scope.IsFinanceVerifier = false;
    $scope.IsTaxVerifier = false;
    $scope.Enabled = true;
    $scope.EnableField = true;
    $scope.ResponderName = '';
    $scope.ResponderAccount = '';
    $scope.ResponderEmail = '';
    $scope.ResponderRole = '';

    $scope.Header = {
        ID: 0,
        Item_ID: 0,
        Form_No: "GENERATED ON SUBMIT",
        Request_Date: date["End"],
        Requester_Name: '',
        Requester_Email: '',
        Requester_Department: '',
        Requester_Branch: '',
        Document_Date: date["End"],
        Invoice_No: '',
        Assignment: '',
        Total_Tax_Base: 0,
        Total_VAT_Amount: 0,
        Total_WHT_Amount: 0,
        Grand_Total: 0,
        Approver_Role_ID: 0,
        Approval_Status: 0,
        Index_Approver: 0
    };

    $scope.Details = [
        {
            No: 1,
            Customer_Name: '',
            Customer_No: '',
            GL: '',
            Material: '',
            Tax_Base: 0,
            Tax_Code: 'Please Select a Value',
            VAT_Amount: 0,
            Tax_Invoice_Number: '',
            Texting: 'CLAIM ',
            WHT_Type: '',
            WHT_Amount: '',
            Total_Amount: 0,
            ddlWHT: $scope.ddlWHT
        }
    ];

    $scope.MandatoryAttachments = [
        // {
        //     Id: 0,
        //     Attachment_FileName: '',
        //     Size: 0,
        //     Type: "",
        //     Header_ID: $scope.Header.ID || 0,
        //     Document_Title: 'Invoice',
        //     File_Url: ''
        // },
        // {
        //     Id: 1,
        //     Attachment_FileName: '',
        //     Size: 0,
        //     Type: "",
        //     Header_ID: $scope.Header.ID || 0,
        //     Document_Title: 'Bukti Persetujuan Claim',
        //     File_Url: ''
        // },
    ];

    $scope.OptionalAttachments = [
        // {
        //     Id: 0,
        //     Attachment_FileName: '',
        //     Size: 0,
        //     Type: "",
        //     Header_ID: $scope.Header.ID || 0,
        //     Document_Title: 'Faktur Pajak',
        //     File_Url: ''
        // },
        // {
        //     Id: 1,
        //     Attachment_FileName: '',
        //     Size: 0,
        //     Type: "",
        //     Header_ID: $scope.Header.ID || 0,
        //     Document_Title: 'BL BPN',
        //     File_Url: ''
        // },
        // {
        //     Id: 2,
        //     Attachment_FileName: '',
        //     Size: 0,
        //     Type: "",
        //     Header_ID: $scope.Header.ID || 0,
        //     Document_Title: 'Others',
        //     File_Url: ''
        // }
    ];

    function initializeAttachments() {
        $scope.MandatoryAttachments = [];
        $scope.OptionalAttachments = [];
        const mandatory = ['Invoice', 'Bukti Persetujuan Claim'];
        const optional = ['Faktur Pajak', 'BL BPN', 'Others'];

        mandatory.forEach((m, idx) => {
            $scope.MandatoryAttachments.push({
                Id: idx,
                Attachment_FileName: '',
                Size: 0,
                Type: "",
                Header_ID: $scope.Header.ID || 0,
                Document_Title: m,
                File_Url: ''
            });
        });

        optional.forEach((o, idx) => {
            $scope.OptionalAttachments.push({
                Id: idx,
                Attachment_FileName: '',
                Size: 0,
                Type: "",
                Header_ID: $scope.Header.ID || 0,
                Document_Title: o,
                File_Url: ''
            });
        });


    };

    $scope.BussPlace = {};
    $scope.ListBussPlace = [];
    $scope.VendorAffiliate = {};
    $scope.ListVendorAffiliate = [];
    $scope.ListCurrency = listCurrency;
    $scope.Currency = $scope.ListCurrency[0];
    $scope.ListVendorBankAffiliateFiltered = [];
    $scope.VendorBankAffiliate = {};
    $scope.ListVendorBankAffiliate = [];
    $scope.ListCustomerAffiliate = [];
    $scope.HistoryLog = [];

    $scope.addDetail = function () { addDetail(); };

    function formatDisplayDate(dateString) {
        const date = new Date(dateString);
        const result = date.toLocaleString('en-US', { month: 'short' }).toUpperCase() + String(date.getFullYear()).slice(-2);
        return result;
    };

    function generateHeaderPayload() {
        return {
            ID: $scope.Header.ID,
            Form_No: $scope.Header.Form_No,
            Request_Date: $scope.Header.Request_Date,
            Requester_Name: $scope.Header.Requester_Name,
            Requester_Email: $scope.Header.Requester_Email,
            Requester_Account: '',       // ini nanti di-set di controller atau web service
            Department: $scope.Header.Requester_Department,
            Branch: $scope.Header.Requester_Branch,
            Requester_Business_Area: $scope.BussPlace.Code,
            Category: $scope.ClaimCategory.Name,
            Document_Date: $scope.Header.Document_Date,
            Vendor: $scope.VendorAffiliate.Display_Name,
            Vendor_Code: $scope.VendorAffiliate.Code,
            Vendor_Name: $scope.VendorAffiliate.Name,
            Business_Area: $scope.BussPlace.Name,
            Vendor_Invoice_No: $scope.Header.Invoice_No,
            Assignment: $scope.Header.Assignment,
            Claim_Type: $scope.ClaimType.Title,
            Recon_Account: $scope.VendorAffiliate.Recon_Account,
            Total_Tax: $scope.Header.Total_Tax_Base,
            Total_VAT: $scope.Header.Total_VAT_Amount,
            Total_WHT: $scope.Header.Total_WHT_Amount,
            Grand_Total: $scope.Header.Grand_Total,
            Created_By: '',              // ini nanti di-set di controller atau web service
            Cost_Center: $scope.BussPlace.Short_x0020_Name + $scope.ClaimCategory.Cost_Center,
            Approval_Status: $scope.Header.Approval_Status,
            Approval_Status_Name: 'Submitted',
            Business_Area_Item_ID: $scope.BussPlace.Business_Area_Item_ID,
            Currency: $scope.Currency.Name,
            Item_ID: $scope.Header.Item_ID
        };
    };

    function generateDetailPayload() {
        const details = [];
        for (let detail of $scope.Details) {
            const d = {
                Customer_Name: detail.Customer_Name,
                Customer_No: detail.Customer_No,
                GL: $scope.ddlVAT.find(v => v.Title === detail.Tax_Code).GL,
                Tax_Base: toNumber(detail.Tax_Base),
                Tax_Code: detail.Tax_Code,
                Tax_Invoice_Number: detail.Tax_Invoice_Number,
                Texting: detail.Texting,
                Total_Amount: toNumber(detail.Total_Amount),
                VAT_Amount: toNumber(detail.VAT_Amount),
                WHT_Amount: toNumber(detail.WHT_Amount),
                WHT_Type: detail.WHT_Type
            };
            details.push(d);
        }
        return details;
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

    function validateHeader() {
        if (!$scope.BussPlace.Code) {
            alert('Please select Business Place !');
            return false;
        }
        if (!$scope.ClaimType.Title) {
            alert('Please select Claim Type !');
            return false;
        }
        if (!$scope.ClaimCategory.ID) {
            alert('Please select Claim Category !');
            return false;
        }
        if (!$scope.VendorAffiliate.Code) {
            alert('Please select Supplier !');
            return false;
        }
        if (!$scope.Currency.ID) {
            alert('Plesase select currency !');
            return;
        }
        return true;
    };

    function validateDetail() {
        for (let i = 0; i < $scope.Details.length; i++) {
            const detail = $scope.Details[i];
            if (!detail.Customer_No) {
                alert('Please select Customer !');
                return false;
            }
            if (!toNumber(detail.Tax_Base)) {
                alert('Please insert Tax Base !');
                return false;
            }
            if (!detail.Tax_Code || $scope.ddlVAT[0].Title === detail.Tax_Code) {
                alert('Please select Tax Code !');
                return false;
            }
            if (detail.Tax_Code !== 'I0' && !detail.Tax_Invoice_Number) {
                alert('Please insert Tax Invoice Number !');
                return false;
            }
        }
        return true;
    };

    function validateAttachments() {
        for (let i = 0; i < $scope.MandatoryAttachments.length; i++) {
            const atc = $scope.MandatoryAttachments[i];
            if (!atc.Attachment_FileName) {
                alert(`${atc.Document_Title} needs to be uploaded`);
                return false;
            }
        }
        return true;
    };

    function addDetail() {
        const nextNo = $scope.Details.length + 1;
        $scope.Details.push({
            No: nextNo,
            Customer_Name: '',
            Customer_No: '',
            GL: '',
            Material: '',
            Tax_Base: 0,
            Tax_Code: $scope.ddlVAT[0].Title,
            VAT_Amount: $scope.ddlVAT[0].Percentage,
            Tax_Invoice_Number: '',
            Texting: 'CLAIM ',
            WHT_Type: '',
            WHT_Amount: '',
            Total_Amount: 0,
            ddlVAT: $scope.ddlVAT,
            ddlWHT: $scope.ddlWHT,
            ddlCustomer: angular.copy($scope.ddlCustomer)
        });
    };

    function loadInitialData() {
        svc.svc_LoadInitialData().then(function (response) {
            const data = JSON.parse(response.data.d);
            console.log('Data: ', data);
            if (!data.ProcessSuccess) {
                console.log(data.InfoMessage);
                return;
            }
            document.title = 'Affiliate Fully Claim - New Form';
            $scope.Header.Requester_Name = data.CurrentLoginName;
            $scope.Header.Requester_Email = data.CurrentLoginEmail;
            $scope.Header.Requester_Department = data.CurrentUserLoginDept;
            $scope.Header.Requester_Branch = data.CurrentUserLoginBranch;
            $scope.Header.Assignment = 'Customer - ' + $scope.Header.Requester_Name;
            mapDropDownHeader(data);
            bindingDetailDropdown(data);
            initializeAttachments();
        }).catch(function (err) {
            console.log(err);
        });
    };

    function loadDataByID(id) {
        svc.svc_GetDataByID(id).then(function (response) {
            const data = JSON.parse(response.data.d);
            console.log('Get data by ID: ', data);
            document.title = 'Affiliate Fully Claim - ' + id;
            if (!data.ProcessSuccess) {
                alert(data.InfoMessage);
                return;
            }
            mappingDataHeader(data);
            // $scope.MandatoryAttachments = $scope.MappingAttachment(data.Attachments, 1);
            // $scope.OptionalAttachments = $scope.MappingAttachment(data.Attachments, 0);
            $scope.MandatoryAttachments = mapAttachment(data.Attachments, 1);
            $scope.OptionalAttachments = mapAttachment(data.Attachments, 0);
            mappingDataDetail(data);
            getHistoryLog();
        }).catch(function (err) {
            alert(err);
        });
    };

    function loadData() {
        document.getElementById("DeltaTopNavigation").style.display = 'none';
        document.getElementById("SearchBox").style.display = 'none';
        const id = GetQueryString()["ID"];
        if (!id) {
            loadInitialData();
            return;
        }
        loadDataByID(id);
    };

    function formatDateString(dateString) {
        // Fix "12:00AM" → "12:00 AM"
        dateString = dateString.replace(/(\d)(AM|PM)/, '$1 $2');

        const date = new Date(dateString);

        if (isNaN(date)) return "Invalid Date";

        const day = date.getDate();
        const month = date.toLocaleString('en-US', { month: 'short' });
        const year = date.getFullYear();

        return `${day}-${month}-${year}`;
    };

    function mappingDataHeader(data) {
        $scope.Header = {
            ID: data.Header.ID,
            Item_ID: data.Header.Item_ID,
            Form_No: data.Header.Form_No,
            Request_Date: formatDateString(data.Header.Request_Date),
            Requester_Name: data.Header.Requester_Name,
            Requester_Department: data.Header.Department,
            Requester_Branch: data.Header.Branch,
            Assignment: data.Header.Assignment,
            Index_Approver: data.Header.Index_Approver,
            Document_Date: formatDateString(data.Header.Document_Date),
            Invoice_No: data.Header.Vendor_Invoice_No,
            Approval_Status: data.Header.Approval_Status,
        };
        mappingApprovalState(data);
        mapDropDownHeader(data);
    };

    function mappingApprovalState(data) {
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
        $scope.Enabled = enableStatus.indexOf($scope.Header.Approval_Status) >= 0;
        $scope.EnableField = $scope.Header.Approval_Status === 0;
    };

    function mappingDataDetail(data) {
        $scope.Details = [];
        for (let i = 0; i < data.Detail.length; i++) {
            const det = {
                ddlCustomer: data.ListCustomer,
                ddlVAT: $scope.ddlVAT,
                ddlWHT: $scope.ddlWHT,
                No: i + 1,
                Customer_Name: data.Detail[i].Customer_Name,
                Customer_No: data.Detail[i].Customer_No,
                GL: data.Detail[i].GL || "",
                Material: data.Detail[i].Material || "",
                Tax_Base: toFormatted(data.Detail[i].Tax_Base),
                Tax_Code: data.Detail[i].Tax_Code,
                VAT_Amount: toFormatted(data.Detail[i].VAT_Amount),
                Tax_Invoice_Number: data.Detail[i].Tax_Invoice_Number,
                Texting: data.Detail[i].Texting,
                WHT_Amount: toFormatted(data.Detail[i].WHT_Amount),
                WHT_Type: data.Detail[i].WHT_Type,
            };
            $scope.Details.push(det);
            $scope.OnChangeDDLVAT($scope.Details[i], true);
        };
    };

    $scope.ddlCustomer = [];

    function bindingDetailDropdown(data) {
        $scope.ddlCustomer = data['ListCustomer'];
        for (let i = 0; i < $scope.Details.length; i++) {
            $scope.Details[i].ddlCustomer = data.ListCustomer;
            $scope.Details[i].ddlVAT = $scope.ddlVAT;
            $scope.Details[i].ddlWHT = $scope.ddlWHT;
        }
    };

    $scope.MappingAttachment = function (listAttachment, isMandatory) {
        const arr = isMandatory ? $scope.MandatoryAttachments : $scope.OptionalAttachments;
        const filtered = listAttachment.filter(at => at.Is_Mandatory === isMandatory);
        arr.forEach(target => {
            filtered.forEach(source => {
                if (target.Document_Title === source.Doc_Type) {
                    target.Attachment_FileName = source.Attachment_Name,
                        target.File_Url = source.File_Url;
                }
            });
        });
        return arr;
    };

    function mapAttachment(list, mandatory) {
        const files = mandatory ? ['Invoice', 'Bukti Persetujuan Claim'] : ['Faktur Pajak', 'BL BPN', 'Others'];
        const arr = [];
        const filtered = list.filter(a => a['Is_Mandatory'] === mandatory);
        if (filtered && filtered.length) {
            filtered.forEach((obj) => {
                arr.push({
                    Attachment_FileName: obj['Attachment_Name'],
                    File_Url: obj['File_Url'],
                    Document_Title: obj['Doc_Type']
                });
            });

            return arr;
        }


        files.forEach((o, idx) => {
            arr.push({
                Id: idx,
                Attachment_FileName: '',
                Size: 0,
                Type: "",
                Header_ID: $scope.Header.ID || 0,
                Document_Title: o,
                File_Url: ''
            });
        });
        return arr;
    };

    $scope.OnChangeDDLCustomer = function (detail) { OnChangeDDLCustomer(detail); };

    $scope.OnChangeDDLVAT = function (detail, Calculate) { onChangeDDLVAT(detail, Calculate) };

    function updateDetailItem(item, detail, vat, wht) {
        item['Tax_Base'] = toFormatted(detail['Tax_Base']);
        item['VAT_Amount'] = toFormatted(vat['total']);
        item['WHT_Amount'] = toFormatted(wht['amount']);
        const detailAmount = toNumber(detail['Tax_Base']) + vat['total'] - wht['amount'];
        item['Total_Amount'] = toFormatted(detailAmount);
        $scope.Header.Grand_Total = sumGrandTotal($scope.Details, "Total_Amount");
        $scope.Header.Total_Tax_Base = sumGrandTotal($scope.Details, "Tax_Base");
        $scope.Header.Total_VAT_Amount = sumGrandTotal($scope.Details, "VAT_Amount");
        $scope.Header.Total_WHT_Amount = sumGrandTotal($scope.Details, "WHT_Amount");
    };

    function onChangeDDLVAT(detail, calculate) {
        const idx = $scope.Details.findIndex(o => o.No === detail.No);
        const item = $scope.Details[idx];
        detail.Tax_Base = toNumber(detail.Tax_Base);
        if ($scope.Header.Approval_Status === 0) {
            detail.Tax_Invoice_Number = detail.Tax_Code === "I0" ? "TANPA FAKTUR PAJAK" : "";
        }
        const vatResult = calculateVAT(item, $scope.ddlVAT, calculate);
        const whtResult = calculateWHT(item, $scope.ddlWHT, calculate);

        updateDetailItem(item, detail, vatResult, whtResult);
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
    };

    $scope.Close = function () {
        location.href = "/_layouts/15/Daikin.Application/Modules/ClaimReimbursement/List.aspx";
    };

    $scope.CloseApproval = function () {
        location.href = "/_layouts/15/Daikin.Application/Modules/PendingTask/PendingTaskList.aspx";
    };

    $scope.Submit = function () {
        if (!validateHeader()) return;
        if (!validateDetail()) return;
        if (!validateAttachments()) return;
        const header = generateHeaderPayload();
        const details = generateDetailPayload();
        const attachments = generateAttachmentsPayload();
        console.log('Header: ', header);
        console.log('Detail: ', details);
        console.log('Attachment: ', attachments);
        if (confirm("Submit?")) {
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

    function validateApproval() {
        if (!$scope.Outcome) {
            alert("Please select the Approval decision!");
            return false;
        }
        const requireComment = $scope.Outcome === "2" || $scope.Outcome === "3";
        if (requireComment && !$scope.ntx.Comment) {
            alert("Please add your notes!");
            return false;
        }
        if ($scope.IsDocumentReceiver && !$scope.IsDocumentReceived && $scope.Outcome === "1") {
            alert("Please confirm that the document has been received");
            return false;
        }
        if ($scope.IsFinanceVerifier && $scope.Outcome === "1" && !$scope.VendorBankAffiliate.ID) {
            alert('Please select Partner Bank ID');
            return false;
        }
        const isInvalidWHT =
            $scope.IsTaxVerifier &&
            $scope.Outcome === "1" &&
            $scope.Details.some(det => !det.WHT_Type);
        if (isInvalidWHT) {
            alert("Please select WHT type!");
            return false;
        }
        return true;
    };

    function getApprovalActionPayload(action) {
        const objAction = {
            'Action_ID': action.ID,
            'Action_Name': action.Name,
            'Approver_Name': $scope.ResponderName,
            'Approver_Role': $scope.ResponderRole,
            'Approver_Account': $scope.ResponderAccount,
            'Comment': $scope.ntx.Comment,
            'IsDocumentReceived': $scope.IsDocumentReceived,
            'Approver_Email': $scope.ResponderEmail
        };
        return objAction;
    };

    function approval() {
        const details = generateDetailPayload();
        if (!validateApproval()) return;
        const action = approvalAction[$scope.Outcome];
        const objAction = getApprovalActionPayload(action);
        console.log("Action: ", objAction);
        console.log('selected vendor bank: ', $scope.VendorBankAffiliate);
        if (confirm(action.Name + "?")) {
            svc.svc_ExecuteApprovalAction(objAction, $scope.Header.Form_No, $scope.VendorBankAffiliate, details).then(function (response) {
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

    $scope.Approval = function () { approval(); };

    function getHistoryLog() {
        svc.svc_GetHistoryLog('M027', $scope.Header.Form_No, $scope.Header.ID).then(function (response) {
            const data = JSON.parse(response.data.d);
            $scope.HistoryLog = data.Logs;
        }).catch(function (err) {
            console.log('Error while fetching history log: ', err);
        });
    };

    $scope.onChangeInvoiceNo = function () { onChangeInvoiceNo(); };

    $scope.deleteRow = function (idx) { deleteRow(idx) };

    function deleteRow(idx) {
        $scope.Details.splice(idx, 1);
        $scope.Header.Grand_Total = sumGrandTotal($scope.Details, 'Total_Amount');
        $scope.Header.Total_Tax_Base = sumGrandTotal($scope.Details, 'Tax_Base');
        $scope.Header.Total_VAT_Amount = sumGrandTotal($scope.Details, 'VAT_Amount');
        $scope.Header.Total_WHT_Amount = sumGrandTotal($scope.Details, 'WHT_Amount');
    };


    function onChangeInvoiceNo() {
        for (let det of $scope.Details) {
            OnChangeDDLCustomer(det);
        }
    };


    function sumGrandTotal(details, key) {
        let total = 0;
        details.forEach(function (detail) {
            total += toNumber(detail[key]);
        });
        return total;
    };

    $scope.onChangeClaimType = function () { onChangeClaimType() };

    function onChangeClaimType() {
        for (let det of $scope.Details) {
            OnChangeDDLCustomer(det);
        }
    };

    function OnChangeDDLCustomer(detail) {
        const idx = detail['No'] - 1;
        const customerObj = $scope.Details[idx].ddlCustomer.find(c => c.Name === detail.Customer_Name);
        const assignment = customerObj.Code ? (customerObj.Name + " - ") : "Customer - ";
        if (idx === 0) $scope.Header.Assignment = assignment + $scope.Header.Requester_Name;
        $scope.Details[idx].Customer_No = customerObj.Code;
        $scope.Details[idx].Texting = generateTexting(idx);
    };

    function generateTexting(idx) {
        //Claim + Claim Type + Customer No + Supplier Invoice No. + Doc Date (tapi cuman bulan dan tahun)
        const claimType = $scope.ClaimType.Title || '';
        const customerNo = $scope.Details[idx].Customer_No || '';
        const invoiceNo = $scope.Header.Invoice_No || '';
        const docDate = formatDisplayDate($scope.Header.Document_Date) || '';
        const texting = "Claim " + claimType + " " + customerNo + " " + invoiceNo + " " + docDate;
        return texting.toUpperCase();
    };

    function mapDropDownHeader(data) {
        $scope.ddlVAT = data['ListVAT'];
        $scope.ddlWHT = data['ListWHT'];

        $scope.ListClaimCategory = data['ClaimCategories'];
        $scope.ClaimCategory = $scope.ListClaimCategory[0];

        $scope.ListClaimType = data['ClaimTypes'];
        $scope.ClaimType = $scope.ListClaimType[0];

        $scope.ListCurrency = listCurrency;
        $scope.Currency = listCurrency[0];
        if (data.Header && data.Header.Currency) {
            $scope.Currency = listCurrency.find(c => c.Name === data.Header.Currency);
        }

        $scope.ListBussPlace = data.ListBussPlace;
        $scope.BussPlace = $scope.ListBussPlace[0];

        $scope.ListVendorAffiliate = data.ListVendorAffiliate;
        $scope.VendorAffiliate = data.ListVendorAffiliate[0];

        if (data.Header && data.Header.ID && data.Header.ID > 0) {
            $scope.ListVendorBankAffiliate = data.ListVendorBankAffiliate;
            $scope.VendorBankAffiliate = $scope.ListVendorBankAffiliate[0];
        }
    };

    loadData();
});



