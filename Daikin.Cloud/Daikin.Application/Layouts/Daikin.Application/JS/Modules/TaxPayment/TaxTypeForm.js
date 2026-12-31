const app = angular.module('app', ['ngFileUpload']);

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
                showButtonPanel: true,
                changeMonth: true,
                changeYear: true,
                dateFormat: "d-M-yy",
                showOtherMonths: true,
                selectOtherMonths: true,
                onSelect: function (dateText) {
                    updateModel(dateText);
                },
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
    const webServiceBaseUrl = "/_layouts/15/daikin.application/WebServices/FinanceMenu.asmx";
    const httpMethod = "POST";
    const contentType = "JSON";

    this.svc_LoadInitialData = function () {
        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + "/TaxPaymentInitialLoad",
            data: {},
            dataType: contentType
        });
    };

    this.svc_LoadTransactionData = function (id) {
        const param = { 'id': id };
        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + '/TaxPaymentGetTransaction',
            data: JSON.stringify(param),
            dataType: contentType
        });
    };

    this.svc_FilterTaxTypeOptions = function (category) {
        const param = { 'category': category };

        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + "/GetTaxTypeOptions",
            data: JSON.stringify(param),
            dataType: contentType
        });
    };

    this.svc_FilterTaxCodeOptions = function (taxTypeId) {
        const param = { 'taxTypeId': taxTypeId };

        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + "/GetTaxCodeOptions",
            data: JSON.stringify(param),
            dataType: contentType
        });
    };

    this.svc_Submit = function (header, details, attachments) {
        const param = {
            'header': header,
            'details': details,
            'attachments': attachments
        };

        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + "/TaxPaymentSubmit",
            data: JSON.stringify(param),
            dataType: contentType
        });
    };

    this.svc_HistoryLog = function (formNo, moduleCode, transactionId) {
        const param = {
            'Form_No': formNo,
            'Module_Code': moduleCode,
            'Transaction_ID': transactionId
        };

        return $http({
            method: httpMethod,
            url: "/_layouts/15/daikin.application/WebServices/Master.asmx/GetHistoryLog",
            data: JSON.stringify(param),
            dataType: contentType
        });
    };

    this.svc_Approval = function (response, attachments, isPaymentConfirmation) {
        const param = {
            'approvalResponse': response,
            'attachments': attachments,
            'isPaymentConfirmation': isPaymentConfirmation
        };

        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + "/TaxPaymentApproval",
            data: JSON.stringify(param),
            dataType: contentType
        });
    };
});


app.controller('ctrl', function ($scope, svc, Upload, $timeout) {
    const detailSchema = {
        No: 1,
        Billing_Code: '',
        Tax_Type: {},
        Tax_Code: {},
        Description: '',
        Amount: 0
    };

    const moduleCode = 'M032';

    $scope.CurrentLoginEmail = '';
    $scope.DetailContainsStp = false;
    $scope.Logs = [];
    $scope.EnableField = true;
    $scope.EnableAddAttachmentRow = true;
    $scope.MaxContent = "max-content";
    $scope.canInsert = true;
    $scope.IsCurrentApprover = false;
    $scope.IsDocumentReceiver = false;
    $scope.IsRequestor = true;
    $scope.IsDocumentReceived = false;
    $scope.IsFinanceVerifier = false;
    $scope.IsTaxVerifier = false;
    $scope.IsPaymentConfirmation = false;
    $scope.invalidAmount = false;
    $scope.invalidYear = false;
    $scope.invalidMonth = false;
    $scope.invalidTaxCategory = false;
    $scope.ResponderEmail = '';
    $scope.invalidAttachment = {
        'Kode Billing Coretax': false,
        'Detail': false,
        'BPN': false
    };

    $scope.Attachments = {
        'Kode Billing Coretax': [],
        'Detail': [],
        'BPN': [],
        'STP': [],
        'SKPKB': []
    };

    $scope.months = [
        { value: "", name: "Please Select" },
        { value: "1", name: "January" },
        { value: "2", name: "February" },
        { value: "3", name: "March" },
        { value: "4", name: "April" },
        { value: "5", name: "May" },
        { value: "6", name: "June" },
        { value: "7", name: "July" },
        { value: "8", name: "August" },
        { value: "9", name: "September" },
        { value: "10", name: "October" },
        { value: "11", name: "November" },
        { value: "12", name: "December" }
    ];
    $scope.Month = $scope.months[0];

    $scope.taxCategories = [
        { value: '', display: 'Please Select' },
        { value: 'PPN', display: 'PPN', showAt: 'Tax' },
        { value: 'PPh', display: 'PPh', showAt: 'Tax' },
        { value: 'PPh 25 Expat', display: 'PPh 25 Expat', showAt: 'HR' }
    ];
    $scope.TaxCategory = $scope.taxCategories[0];

    const currentYear = new Date().getFullYear();
    $scope.years = [];
    $scope.Year = {};

    $scope.Date = {
        Start: DateFormat_dMyy(new Date(new Date().setDate(1))),
        End: DateFormat_dMyy(new Date())
    };

    $scope.Header = {
        ID: 0,
        Item_ID: 0,
        Form_No: 'GENERATED ON SUBMIT',
        Request_Date: $scope.Date['End'],
        Requester_Name: '',
        Requester_Email: '',
        Requester_Account: '',
        Requester_Department: '',
        Requester_Branch: '',
        Grand_Total: 0,
        Total_Amount: 0,
        Approver_Role_ID: 0,
        Approver_Role: '',
        Approval_Status: 0,
        Index_Approver: 0,
        NAC_Guid: '',
        Task_Id: '',
        Assignment_Id: ''
    };

    $scope.taxTypes = [
        { id: 0, code: '', description: '', display: 'Please Select' },
    ];

    $scope.taxCodes = [
        { id: 0, code: '', description: '', taxTypeId: 0, glCode: '', glDescription: '', display: 'Please Select' }
    ];

    $scope.glOptions = [];

    $scope.Details = [
        {
            No: 1,
            Billing_Code: '',
            Tax_Type: $scope.taxTypes[0],
            Tax_Type_Options: $scope.taxTypes,
            Tax_Code: $scope.taxCodes[0],
            Tax_Code_Options: $scope.taxCodes,
            GL: $scope.glOptions[0],
            GL_Options: angular.copy($scope.glOptions),
            Description: '',
            Amount: 0
        }
    ];

    $scope.glDropDown = [20, 22];

    $scope.canSubmit = false;

    $scope.Submit = function () {
        if (!validateHeader()) return;
        const header = generatePayloadHeader();

        if (!validateDetails()) return;
        const details = generatePayloadDetails();

        const amount = toNumber($scope.Header.Total_Amount);
        const grandTotal = toNumber($scope.Header.Grand_Total);
        if (amount !== grandTotal) {
            alert('Total amount does not equal to grand total');
            return;
        }

        let mandatoryAttachments = ['Kode Billing Coretax', 'Detail'];
        if (header['Tax_Category'] === 'PPh 25 Expat') {
            mandatoryAttachments = ['Kode Billing Coretax'];
        }

        for (const att of mandatoryAttachments) {
            if (!validateAttachment(att)) return;
        }

        const attachments = generatePayloadAttachments();

        svc.svc_Submit(header, details, attachments)
            .then(response => {
                const responseJson = JSON.parse(response.data.d);
                console.log('Submit response: ', responseJson);
                $scope.Close();
            })
            .catch(err => {
                console.log(err);
            });

    };

    $scope.AddDetail = function () {
        const taxCategory = $scope.TaxCategory.value;
        const glOptions = angular.copy($scope.glOptions);

        const detail = angular.copy(detailSchema);
        detail.No = $scope.Details.length + 1;
        detail.Tax_Type = $scope.taxTypes[0];
        detail.Tax_Code = $scope.taxCodes[0];
        detail.GL = glOptions[0];
        detail.GL_Options = glOptions;
        GetTaxTypeOptionsForDetail(taxCategory, detail);

        $scope.Details.push(detail);
    };

    $scope.DeleteDetailRow = function (index) {
        $scope.Details.items.splice(index, 1);
        $scope.Header.Grand_Total = SumGrandTotal($scope.Details);
    };

    $scope.OnChangeAmount = function () {
        $scope.Header.Total_Amount = toNumber($scope.Header.Total_Amount);
        $scope.Header.Total_Amount = toFormatted($scope.Header.Total_Amount);
        $scope.invalidAmount = false;
    };

    $scope.OnChangeDetailAmount = function (detail, index) {
        removeStyleAttribute(`amount_${index + 1}`);
        detail.Amount = toNumber(detail.Amount);
        detail.Amount = toFormatted(detail.Amount);

        $scope.Header.Grand_Total = SumGrandTotal($scope.Details);
    };

    $scope.OnChangeTaxCategory = function () {
        $scope.invalidTaxCategory = false;
        GetTaxTypeOptions($scope.TaxCategory.value);
    };

    $scope.OnChangeTaxType = function (detail, index) {
        removeStyleAttribute(`tax_type_${index + 1}`);
        GetTaxCodeOptions(detail);
    };

    $scope.OnChangeTaxCode = function (detail, index) {
        removeStyleAttribute(`tax_code_${index + 1}`);
        detail.GL = MapGL(detail);
        detail.Description = calculateItemDescription(detail);
        $scope.DetailContainsStp = $scope.Details.some(det => det.Tax_Code.description.includes('STP'));
    };

    $scope.OnChangeGLOptions = function (detail, index) {
        removeStyleAttribute(`gl_${index + 1}`);
        detail.Description = calculateItemDescription(detail);
    };

    $scope.OnChangeBillingCode = function (index) {
        removeStyleAttribute(`billing_code_${index + 1}`);
    };

    $scope.OnChangeMonthOptions = function () {
        $scope.invalidMonth = false;
        UpdateDescription($scope.Details);
    };

    $scope.OnChangeYearOptions = function () {
        $scope.invalidYear = false;
        UpdateDescription($scope.Details);
    };

    $scope.UpdateDescription = function () {
        $scope.Details.forEach(detail => {
            detail.Description = calculateItemDescription(detail);
        });
    };

    $scope.SelectFile = function (file, obj) {
        if (!file[0] || !file[0].name) return;
        obj.FileName = file[0].name;
        obj.Size = file[0].size;
        obj.Type = file[0].type;
        obj.File_Url = `/Tax Payment/${file[0].name}`;
        uploadFile(file[0]);
    };

    $scope.AddAttachment = function (document) {
        $scope.Attachments[document].push(createAttachment());
    };

    $scope.DeleteAttachmentRow = function (index, document) {
        const fileObj = $scope.Attachments[document][index];
        $scope.Attachments[document].splice(index, 1);
        deleteFile(fileObj);
    };

    $scope.Close = function () {
        globalThis.location.href = '/_layouts/15/Daikin.Application/Modules/TaxPayment/List.aspx'
    };

    $scope.Approval = function () {
        const comment = $scope.Comment ? $scope.Comment : '';
        const attachments = generatePayloadAttachments();
        if (!$scope.Outcome) {
            alert('Please select approval outcome!');
            return;
        }
        if ($scope.Outcome !== "Approve" && !comment) {
            alert('Please specify the comment');
            return;
        }
        if ($scope.Outcome === "Approve" && !$scope.IsDocumentReceived && $scope.IsDocumentReceiver) {
            alert('Please confirm that the document has been received');
            return;
        }
        if ($scope.Outcome === "Approve" && $scope.IsPaymentConfirmation && !validateAttachment('BPN')) {
            return;
        }

        const response = {
            'Outcome': $scope.Outcome,
            'Comment': comment,
            'TaskId': $scope.Header.Task_Id,
            'AssignmentId': $scope.Header.Assignment_Id,
            'Assignee': $scope.CurrentLoginEmail
        };

        svc.svc_Approval(response, attachments, $scope.IsPaymentConfirmation)
            .then(response => {
                const responseJson = JSON.parse(response.data.d);
                if (!responseJson.ProcessSuccess) {
                    console.log(responseJson.InfoMessage);
                    return;
                }
                globalThis.location.href = '/_layouts/15/Daikin.Application/Modules/PendingTask/PendingTaskList.aspx';
            })
            .catch(err => {
                console.log(err);
            });
    };

    function populateTaxCategory(department) {
        if (!department) {
            $scope.taxCategories = [
                { value: '', display: 'Please Select' },
            ];
            $scope.TaxCategory = $scope.taxCategories[0];
        }

        else if (department === 'All') {
            $scope.taxCategories = [
                { value: '', display: 'Please Select' },
                { value: 'PPN', display: 'PPN' },
                { value: 'PPh', display: 'PPh' },
                { value: 'PPh 25 Expat', display: 'PPh 25 Expat' }
            ];
            $scope.TaxCategory = $scope.taxCategories[0];
        }

        else if (department === 'Tax') {
            $scope.taxCategories = [
                { value: '', display: 'Please Select' },
                { value: 'PPN', display: 'PPN', showAt: 'Tax' },
                { value: 'PPh', display: 'PPh', showAt: 'Tax' },
            ];
            $scope.TaxCategory = $scope.taxCategories[0];
        }

        else if (department === 'HR') {
            $scope.taxCategories = [
                { value: '', display: 'Please Select' },
                { value: 'PPh 25 Expat', display: 'PPh 25 Expat', showAt: 'HR' }
            ];
            $scope.TaxCategory = $scope.taxCategories[0];
        }
    };

    function loadData() {
        document.getElementById("DeltaTopNavigation").style.display = 'none';
        document.getElementById("SearchBox").style.display = 'none';
        const id = GetQueryString()['ID'];
        document.title = `Tax Payment - ID: ${id}`;
        if (!id) loadInitialData();
        else getTransactionData(id);
    };

    function loadInitialData() {
        svc.svc_LoadInitialData().then(function (response) {
            document.title = 'Tax Payment - New Form';
            const data = JSON.parse(response.data.d);
            console.log('Tax payment initial data: ', data);
            if (!data.ProcessSuccess) {
                console.log(data.InfoMessage);
                return;
            }
            if (data['UserAccess'] !== null && data['UserAccess'] !== undefined) {
                $scope.canSubmit = true;
                populateTaxCategory(data['UserAccess']['Department']);
            }
            loadInitialUserData(data);
            $scope.glOptions = data.GLOptions;
            $scope.years = populateYearOptions();
            $scope.Year = $scope.years[0];
            initializeDefaultAttachment();
        }).catch(function (err) {
            console.log(err);
        });
    };

    function loadInitialUserData(data) {
        $scope.Header.Requester_Name = data.CurrentLoginName;
        $scope.Header.Requester_Email = data.CurrentLoginEmail;
        $scope.Header.Requester_Department = data.CurrentUserLoginDept;
        $scope.Header.Requester_Branch = data.CurrentUserLoginBranch;
        $scope.Header.Requester_Account = data.CurrentLoginAccount;
    };

    function historyLog(formNo, moduleCode, transactionId) {
        svc.svc_HistoryLog(formNo, moduleCode, transactionId)
            .then(response => {
                const responseJson = JSON.parse(response.data.d);
                if (!responseJson.ProcessSuccess) {
                    console.log(responseJson.InfoMessage);
                    return;
                }
                $scope.Logs = responseJson.Logs;
            })
            .catch(err => {
                console.error(err);
            })
    };

    function getTransactionData(id) {
        svc.svc_LoadTransactionData(id)
            .then(response => {
                const responseJson = JSON.parse(response.data.d);
                console.log('Get data by id response: ', responseJson);
                if (!responseJson.ProcessSuccess) {
                    console.log(responseJson.InfoMessage);
                    return;
                }
                $scope.CurrentLoginEmail = responseJson.CurrentLoginEmail;
                $scope.canSubmit = true;
                mapTransactionHeader(responseJson);
                mapTransactionDetail(responseJson.Data.Details, responseJson.TaxTypeOptions, responseJson.TaxCodeOptions, responseJson.GLOptions);
                mapAttachment(responseJson.Data.Attachments);
                historyLog($scope.Header.Form_No, moduleCode, $scope.Header.ID);
            })
            .catch(err => {
                console.error(err);
            });
    };

    function mapTransactionHeader(jsonData) {
        const header = jsonData.Data.Header;
        const data = jsonData.Data;

        if (header.ID) {
            $scope.EnableField = false;
            if (header.Approval_Status != 5) {
                $scope.EnableAddAttachmentRow = false;
            }
        }

        $scope.years = populateYearOptions();

        document.title = `Tax Payment - ${header.Form_No}`;

        $scope.Header.ID = header.ID;
        $scope.Header.Item_ID = header.Item_ID;
        $scope.Header.Approval_Status = header.Approval_Status;
        $scope.Header.Form_No = header.Form_No;
        $scope.Header.Request_Date = header.Created_Date_String;
        $scope.Header.Requester_Name = header.Requester_Name;
        $scope.Header.Requester_Department = header.Requester_Department;
        $scope.TaxCategory = $scope.taxCategories.find(t => t.value === header.Tax_Category);
        $scope.Month = $scope.months.find(m => m.value === String(header.Request_Month));
        $scope.Year = $scope.years.find(y => y.value === header.Request_Year.toString());
        $scope.Header.Total_Amount = toFormatted(header.Amount);
        $scope.Header.Grand_Total = header.Grand_Total;
        $scope.Header.NAC_Guid = header.NAC_Guid;
        $scope.ResponderEmail = data.IsCurrentApprover ? jsonData.CurrentLoginEmail : "";
        $scope.Header.Task_Id = header.Task_Id;
        $scope.Header.Assignment_Id = header.Assignment_Id;

        $scope.IsRequestor = data.IsRequestor;
        $scope.IsCurrentApprover = data.IsCurrentApprover;
        $scope.IsDocumentReceiver = data.IsDocumentReceiver;
        $scope.IsTaxVerifier = data.IsTaxVerifier
        $scope.IsDocumentReceived = data.IsDocumentReceived;
        $scope.IsPaymentConfirmation = data.IsPaymentConfirmation;
    };

    function mapTransactionDetail(details, taxTypes, taxCodes, glOptions) {
        console.log('details: ', details);
        console.log('taxTypes: ', taxTypes);
        console.log('taxCodes', taxCodes);
        console.log('glOptions', glOptions);

        const taxTypeOptions = PopulateTaxTypeOptions(taxTypes);
        $scope.Details = [];
        for (const det of details) {
            const taxCodeOptions = PopulateTaxCodeOptions(taxCodes.filter(t => t.TaxTypeCode === det.Tax_Type_Code));
            const detail = {
                'No': det.Row_No,
                'Tax_Type_Options': taxTypeOptions,
                'Tax_Type': taxTypeOptions.find(t => t.code === det.Tax_Type_Code),
                'Tax_Type_Display': det['Tax_Type_Code'] + ' - ' + det['Tax_Type_Description'],
                'Tax_Code_Display': det['Tax_Code_Code'] + ' - ' + det['Tax_Code_Description'],
                'Tax_Code_Options': taxCodeOptions,
                'Tax_Code': taxCodeOptions.find(t => t.code === det.Tax_Code_Code && t.description === det.Tax_Code_Description),
                'Billing_Code': det.Billing_Code,
                'GL_Options': glOptions,
                'GL': glOptions.find(gl => gl.code === det.GL_Code && gl.description === det.GL_Description),
                'GL_Display': det['GL_Code'] + ' - ' + det['GL_Description'],
                'Amount': toFormatted(det.Amount)
            };
            detail['Description'] = calculateItemDescription(detail);
            $scope.Details.push(detail);
        };

        $scope.DetailContainsStp = details.some(det => det.Tax_Code_Description.includes('STP'));
    };

    function mapAttachment(attachmentCollections) {
        const keys = ['Kode Billing Coretax', 'Detail', 'BPN', 'STP', 'SKPKB']
        for (const key of keys) {
            const attachments = attachmentCollections.filter(att => att.Document_Type === key);
            $scope.Attachments[key] = [];
            for (const attachment of attachments) {
                const enable = ($scope.IsPaymentConfirmation && key === 'BPN') ? true : $scope.Header.Approval_Status === 5;
                $scope.Attachments[key].push({
                    FileName: attachment.File_Name,
                    Size: 0,
                    Type: '',
                    Header_ID: $scope.Header.ID,
                    File_Url: attachment.File_Url,
                    EnableDelete: enable,
                    EnableInput: enable,
                });
            }
        }
    };

    function generatePayloadHeader() {
        const header = {
            'Requester_Name': $scope.Header.Requester_Name,
            'Requester_Email': $scope.Header.Requester_Email,
            'Requester_Account': $scope.Header.Requester_Account,
            'Requester_Branch': $scope.Header.Requester_Branch,
            'Requester_Department': $scope.Header.Requester_Department,
            'Tax_Category': $scope.TaxCategory.value,
            'Request_Month': toNumber($scope.Month.value),
            'Request_Year': toNumber($scope.Year.value),
            'Amount': toNumber($scope.Header.Total_Amount),
            'Created_By': $scope.Header.Requester_Account,
            'Form_No': $scope.Header.Form_No,
            'ID': $scope.Header.ID,
            'Item_ID': $scope.Header.Item_ID,
            'Grand_Total': toNumber($scope.Header.Grand_Total),
            'Approval_Status': $scope.Header.Approval_Status
        };
        return header;
    };

    function generatePayloadDetails() {
        const details = [];
        $scope.Details.forEach((detail, index) => {
            details.push({
                'Header_ID': 0,
                'Form_No': $scope.Header.Form_No,
                'Row_No': detail.No,
                'Billing_Code': detail.Billing_Code,
                'Tax_Type_Code': detail.Tax_Type.code,
                'Tax_Type_Description': detail.Tax_Type.description,
                'Tax_Code_Code': detail.Tax_Code.code,
                'Tax_Code_Description': detail.Tax_Code.description,
                'GL_Code': detail.GL.code,
                'GL_Description': detail.GL.description,
                'Texting': detail.Description,
                'Amount': toNumber(detail.Amount)
            });
        });

        return details;
    };

    function generatePayloadAttachments() {
        const attachments = [];
        for (const key in $scope.Attachments) {
            const items = $scope.Attachments[key].filter(i => i.FileName);
            if (items.length) {
                items.forEach((item, index) => {
                    attachments.push({
                        'Header_ID': $scope.Header.ID,
                        'Row_No': index + 1,
                        'Document_Type': key,
                        'File_Name': item.FileName,
                        'File_Url': item.File_Url,
                        'File_Type': item.Type
                    });
                });
            }
        }
        return attachments;
    };

    function validateAttachment(document) {
        const attachments = $scope.Attachments[document];
        if (!attachments.length) {
            alert(`Please upload at least one document for ${document}`);
            $scope.invalidAttachment[document] = true;
            return false;
        }

        for (let index = 0; index < attachments.length; index++) {
            const attachment = attachments[index];
            if (!attachment.FileName) {
                alert(`Please upload a document or delete the row of '${document}' attachment (row ${index + 1})`);
                $scope.invalidAttachment[document] = true;
                return false;
            }
        }

        $scope.invalidAttachment[document] = false;
        return true;
    };

    function removeStyleAttribute(elementName) {
        const element = document.getElementsByName(elementName)[0];
        if (element.hasAttribute('style')) element.removeAttribute('style');
    };

    function deleteFile(fileObj) {
        if (!fileObj || !fileObj.FileName) return;
        Upload.upload({
            url: '/_layouts/15/Daikin.Application/Handler/UploadHandler.ashx',
            data: {
                action: 'delete',
                folder: 'Tax Payment',
                fileName: fileObj.FileName
            }
        }).then(response => {
            console.log(response);
        }).catch(err => {
            console.log(err);
        });
    };

    function uploadFile(files) {
        if (!files.name) return;
        Upload.upload({
            url: '/_layouts/15/Daikin.Application/Handler/UploadHandler.ashx',
            data: {
                file: files,
                folder: 'Tax Payment'
            }
        }).then(function (response) {
            console.log('Response: ', response);
        }, function (err) {
            if (err.status > 0) {
                alert(err.status + ': ' + err.data);
            }
        });
    };

    function initializeDefaultAttachment() {
        for (const key in $scope.Attachments) {
            const attachments = $scope.Attachments[key];
            if (attachments.length === 0) attachments.push(createAttachment());
        }
    };

    function createAttachment() {
        return {
            FileName: '',
            Size: 0,
            Type: '',
            Header_ID: 0,
            File_Url: '',
            EnableDelete: true,
            EnableInput: true,
        };
    }

    function MapGL(detail) {
        // const isDropDownGL = [20, 22, 23].indexOf(detail.Tax_Code.id) >= 0;
        const isDropDownGL = $scope.glDropDown.indexOf(detail.Tax_Code.id) >= 0;
        const gl = isDropDownGL ?
            detail.GL_Options[0] :
            {
                code: detail.Tax_Code.glCode,
                description: detail.Tax_Code.glDescription,
                display: detail.Tax_Code.glCode + ' - ' + detail.Tax_Code.glDescription
            }
        return gl;
    };

    function SumGrandTotal(details) {
        let total = 0;
        details.forEach(detail => {
            total += toNumber(detail.Amount);
        });
        return total;
    };

    function validateDetails() {
        for (let index = 0; index < $scope.Details.length; index++) {
            const detail = $scope.Details[index];

            if (!detail.Billing_Code) {
                alert(`Billing code on row ${index + 1} is empty!`);
                document.getElementsByName(`billing_code_${index + 1}`)[0].style.borderColor = 'red';
                return false;
            }

            if (!detail.Tax_Type.id) {
                alert(`Please select Tax Type on row ${index + 1}`);
                document.getElementsByName(`tax_type_${index + 1}`)[0].style.borderColor = 'red';
                return false;
            }

            if (!detail.Tax_Code.id) {
                alert(`Please select Tax Code on row ${index + 1}`);
                document.getElementsByName(`tax_code_${index + 1}`)[0].style.borderColor = 'red';
                return false;
            }

            if (!detail.GL.code) {
                alert(`Please select GL on row ${index + 1}`);
                document.getElementsByName(`gl_${index + 1}`)[0].style.borderColor = 'red';
                return false;
            }

            if (!detail.Amount) {
                alert(`Amount cannot be 0 (row ${index + 1})`);
                document.getElementsByName(`amount_${index + 1}`)[0].style.borderColor = 'red';
                return false;
            }
        }

        return true;
    };

    function validateHeader() {
        const amount = toNumber($scope.Header.Total_Amount);
        const validation = {
            'taxCategory': validateTaxCategory($scope.TaxCategory),
            'month': validateMonth($scope.Month),
            'year': validateYear($scope.Year),
            'amount': validateAmount(amount)
        };

        if (!validation.taxCategory.valid) {
            alert(validation.taxCategory.message);
            return false;
        }
        if (!validation.month.valid) {
            alert(validation.month.message);
            return false;
        }
        if (!validation.year.valid) {
            alert(validation.year.message);
            return false;
        }
        if (!validation.amount.valid) {
            alert(validation.amount.message);
            return false;
        }

        return true;
    };

    function validateAmount(amount) {
        if (!amount) {
            $scope.invalidAmount = true;
            return { valid: false, message: 'Total amount is invalid!' };
        }
        $scope.invalidAmount = false;
        return { valid: true, message: 'OK' };
    };

    function validateTaxCategory(taxCategory) {
        if (!taxCategory.value) {
            $scope.invalidTaxCategory = true;
            return { valid: false, message: 'Tax category is invalid!' };
        }
        $scope.invalidTaxCategory = false;
        return { valid: true, message: 'OK' };
    };

    function validateMonth(month) {
        if (!month.value) {
            $scope.invalidMonth = true;
            return { valid: false, message: 'Month is invalid!' };
        }
        $scope.invalidMonth = false;
        return { valid: true, message: 'OK' };
    };

    function validateYear(year) {
        if (!year.value) {
            $scope.invalidYear = true;
            return { valid: false, message: 'Year is invalid!' };
        }
        $scope.invalidYear = false;
        return { valid: true, message: 'OK' };
    };

    function UpdateDescription(details) {
        details.forEach(detail => {
            detail.Description = calculateItemDescription(detail);
        });
    };

    function calculateItemDescription(detail) {
        console.log('detail: ', detail);

        const taxCategory = $scope.TaxCategory.value;
        // const glRemarks = detail.GL.code ? detail.GL.display : '';
        const isGL = (detail.GL && detail.GL.code && detail.GL.display);
        const glRemarks = isGL ? detail.GL.display : detail.GL_Display;
        const month = $scope.Month.name.toUpperCase();
        const year = $scope.Year.value;

        return `${taxCategory} ${glRemarks} ${month} ${year}`;
    };

    function GetTaxTypeOptionsForDetail(category, itemDetail) {
        svc.svc_FilterTaxTypeOptions(category)
            .then(response => {
                const data = JSON.parse(response.data.d);
                const taxTypes = PopulateTaxTypeOptions(data.TaxTypeOptions);
                const taxCodes = PopulateTaxCodeOptions([]);

                itemDetail.Tax_Type = taxTypes[0];
                itemDetail.Tax_Type_Options = taxTypes;
                itemDetail.Tax_Code = taxCodes[0];
                itemDetail.Tax_Code_Options = taxCodes;
            })
            .catch(err => {
                console.log(err);
            });
    };

    function GetTaxTypeOptions(category) {
        svc.svc_FilterTaxTypeOptions(category)
            .then(function (response) {
                const data = JSON.parse(response.data.d);
                if (!data.ProcessSuccess) {
                    console.log(`Error fetching tax type options with category: ${category}: `, data.InfoMessage);
                    return;
                }
                const taxTypes = PopulateTaxTypeOptions(data.TaxTypeOptions);
                const taxCodes = PopulateTaxCodeOptions([]);

                $scope.Details.forEach(detail => {
                    detail.Tax_Type = taxTypes[0];
                    detail.Tax_Type_Options = taxTypes;
                    detail.Tax_Code = taxCodes[0];
                    detail.Tax_Code_Options = taxCodes;
                    detail.GL = detail.GL_Options[0];
                    detail.Description = '';
                });
            }).catch(function (err) {
                console.log(err);
            });
    };

    function GetTaxCodeOptions(itemDetail) {
        console.log('Item detail: ', itemDetail);
        const taxTypeId = itemDetail.Tax_Type.id;
        svc.svc_FilterTaxCodeOptions(taxTypeId)
            .then(response => {
                const data = JSON.parse(response.data.d);
                if (!data.ProcessSuccess) {
                    console.log(`Error fetching tax code options with tax type id: ${taxTypeId}: `, data.InfoMessage);
                    return;
                }
                // const glOptions = angular.copy($scope.glOptions);
                const glOptions = populateGlOptions(angular.copy($scope.glOptions), itemDetail.Tax_Type.description);

                const taxCodeOptions = PopulateTaxCodeOptions(data.TaxCodeOptions);
                itemDetail.Tax_Code_Options = taxCodeOptions;
                itemDetail.Tax_Code = taxCodeOptions[0];
                itemDetail.GL_Options = glOptions;
                itemDetail.GL = glOptions[0];
                itemDetail.Description = '';
            }).catch(err => {
                console.log(err);
            });
    };

    function populateGlOptions(items, taxType = null) {
        if (!taxType) return items;
        const options = items.filter(i => i['display_when'] === taxType);
        options.unshift({ code: '', description: '', display: 'Please Select' });
        return options;
    };

        function populateYearOptions() {
            const years = [
                { 'value': '', 'display': 'Please Select' }
            ];
            for (let y = currentYear; y <= currentYear + 10; y++) {
                const year = { 'value': y.toString(), 'display': y.toString() };
                years.push(year);
            }
            return years;
        };

        function toNumber(val) {
            if (!val) return 0;
            return parseFloat(val.toString().replace(/,/g, '')) || 0;
        };

        function toFormatted(val) {
            return addCommas(toNumber(val));
        };

        function PopulateTaxTypeOptions(items) {
            const taxTypes = [
                { id: 0, code: '', description: '', display: 'Please Select' },
            ];

            items.forEach(item => {
                taxTypes.push({
                    'id': item.ID,
                    'description': item.Description,
                    'code': item.Code,
                    'display': item.Code + ' - ' + item.Description
                });
            });

            return taxTypes;
        };

        function PopulateTaxCodeOptions(items) {
            const taxCodes = [
                { id: 0, code: '', description: '', taxTypeId: 0, glCode: '', glDescription: '', display: 'Please Select' }
            ];

            items.forEach(item => {
                taxCodes.push({
                    id: item.ID,
                    code: item.Code,
                    description: item.Description,
                    taxTypeId: item.TaxTypeId,
                    glCode: item.GL_Code,
                    glDescription: item.GL_Description,
                    display: item.Code + ' - ' + item.Description
                });
            });

            return taxCodes;
        };

        loadData();
    });