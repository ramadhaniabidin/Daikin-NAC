const app = angular.module('app', ['ngFileUpload']);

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

app.directive('format', ['$filter', function ($filter) {
    return {
        require: '?ngModel',
        link: function (scope, elem, attrs, ctrl) {
            if (!ctrl) return;

            ctrl.$formatters.unshift(function (a) {
                return $filter(attrs.format)(ctrl.$modelValue)
            });

            elem.bind('blur', function (event) {
                const plainNumber = elem.val().replace(/[^\d|\-+|\.+]/g, '');
                elem.val($filter(attrs.format)(plainNumber));
            });
        }
    };
}]);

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

app.directive('ngFile', ['$parse', function ($parse) {
    return {
        restrict: 'A',
        link: function (scope, element, attrs) {
            element.bind('change', function () {

                $parse(attrs.ngFile).assign(scope, element[0].files)
                scope.$apply();
            });
        }
    };
}]);

app.filter("FormatDate", function () {
    const re = /\/Date\(([0-9]*)\)\//;
    return function (x) {
        const m = x.match(re);
        if (m) return new Date(parseInt(m[1]));
        else return null;
    };
});


app.service("svc", function ($http) {
    this.svc_ListsGetListById = function (ID) {
        const param = {
            Form_No: ID,
        };
        const response = $http({
            method: "post",
            url: "/_layouts/15/WebServices/NonCommercials.asmx/ListsGetListById",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    };

    this.svc_listGetListData = function () {
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/NonCommercials.asmx/ListGetListData",
            data: {},
            dataType: "json"
        });
        return response;
    };

    this.svc_ListsGetLists = function (model) {
        const param = { model }
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/NonCommercials.asmx/ListData",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    };

    this.svc_LoadApproverRoles = function (Module_ID) {
        const param = { Module_ID: Module_ID }
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/NonCommercials.asmx/LoadApproverRoles",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;

    };

    this.svc_ListLog = function (Trans_ID, Module_Code, Transaction_ID) {
        const param = {
            Form_No: Trans_ID,
            Module_Code: Module_Code,
            Transaction_ID: Transaction_ID
        };
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/Master.asmx/GetHistoryLog",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    };

    this.svc_listsGetListsCreateNewForm = function (params) {
        const param = {
            Procurement_Department_ID: params.Procurement_Department_ID,
            Code: params.Code
        };

        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/NonCommercials.asmx/ListsGetListsCreateNewForm",
            data: JSON.stringify(param),
            dataType: "json"
        });

        return response;
    };

    this.svc_GetCurrentLogin = function () {
        const param = {
            WithPattern: true
        };
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/NonCommercials.asmx/GetCurrentLogin",
            data: JSON.stringify(param),
            dataType: "json"
        });

        return response;
    };
});


app.controller('ctrl', function ($scope, svc, Upload, $timeout) {
    const now = new Date();
    const options = {
        year: "numeric",
        month: "short",
    };

    let DateNow = now.toLocaleDateString(undefined, options);

    $scope.showModal = 'none';
    $scope.currentLogin = '';
    $scope.now = DateNow;
    $scope.Param = {
        Module: {},
        FilterBy: {},
        Branch: {},
        Status: {},
        Department: {},
        SearchBy: {},
        Keywords: '',
        MIGO: {},
        Start: DateFormat_ddMMMyyyy(new Date(new Date().setDate(1))),
        End: DateFormat_ddMMMyyyy(new Date())
    };
    $scope.Modules = [];
    $scope.Branches = [];

    $scope.FiltersBy = [
        { Code: 'Created_Date', Name: 'Created Date' },
        { Code: 'Approval_Date', Name: 'Approval Date' },
        { Code: 'Scheduled_Payment_Date', Name: 'Scheduled Payment Date' },
        { Code: 'Actual_Payment_Date', Name: 'Actual Payment Date' },
    ];


    $scope.MIGOs = [
        { Code: '', Name: 'All' },
        { Code: '0', Name: 'Pending' },
        { Code: '1', Name: 'Completed' }
    ];

    $scope.Statuses = [
        { Code: '', Name: 'All' },
        { Code: '10', Name: 'Posted' },
        { Code: '3', Name: 'Pending for Submit' },
        { Code: '5', Name: 'Revised' },
        { Code: '6', Name: 'Rejected' },
        { Code: '7', Name: 'Approved' },
        { Code: '8', Name: 'Draft' },
        { Code: '13', Name: 'Waiting For MIGO' },
    ];

    $scope.SearchsBy = [
        { Code: 'Form_No', Name: 'Nintex No' },
        { Code: 'Requester_Name', Name: 'Requester' },
        { Code: 'Vendor_Name', Name: 'Vendor' },
    ];

    $scope.colspan = 4;
    $scope.Departments = [];

    $scope.IsCreatedNewForm = true;

    $scope.ExportToExcel = function () {
        const reportData = getReportData($scope.Param.Module.Code);
        const rdlc = reportData.rdlc;
        const dataSet = reportData.dataSet;
        if (!rdlc) return;

        try {
            const payload = getListDataPayload($scope.Param, 1, true, $scope.currentLogin);
            const entriesString = Object.entries(payload)
                .map(([key, value]) => `${key}=${value}`)
                .join('&');
            const url = "https://sp3.daikin.co.id:8443/_layouts/15/daikin.webapps/Report.aspx"
                + "?SP=usp_Utility_ListDataNonCommercials"
                + "&RDLC=" + rdlc
                + "&DataSet=" + dataSet
                + "&export=EXCELOPENXML"
                + "&download=true&ReportName=" + rdlc + "&" + entriesString;
            window.open(url, '_blank');
        } catch (e) {
            console.error(e);
        }
    };

    $scope.listGetListData = () => {
        try {
            $scope.onChangeDDLModule();
            const proc = svc.svc_listGetListData();

            proc.then(response => {
                const data = JSON.parse(response.data.d);
                if (!data.ProcessSuccess) {
                    console.error(data.InfoMessage);
                    return;
                }
                onSuccessGetListData(data);
            }).catch(err => {
                console.error(err);
            });
        } catch (e) {
            console.error(e.message);
        }
    }


    $scope.ddlPendingApprover = [];
    $scope.PendingApproverRole = {};

    $scope.onChangeDDLModule = function () {
        $scope.ddlPendingApprover = [];
        $scope.PendingApproverRole = {};
        $scope.GrandTotal = 0;
        $scope.Total = 0;
        try {
            let moduleCode = $scope.Param.Module.Code;
            if (!moduleCode) {
                moduleCode = 'M016';
            }
            mapSearchByOptions(moduleCode);
            const proc = svc.svc_LoadApproverRoles(moduleCode);
            proc.then(response => {
                const data = JSON.parse(response.data.d);
                if (!data.ProcessSuccess) {
                    console.error(data.InfoMessage, 'onChangeDDLModule');
                    return;
                }
                onSuccessLoadApproverRoles(data, moduleCode);
            }).catch(err => {
                console.error(err);
            });
        } catch (e) {
            console.error(e.message);
        }
    };

    $scope.selected = [];
    $scope.ItemIDs = [];
    $scope.TaskIDs = [];
    $scope.Items = [];
    $scope.Keywords = '';
    $scope.GrandTotal = 0;
    $scope.Form = false;
    $scope.ListsGetLists = (PageIndex) => {
        try {
            const param = getListDataPayload($scope.Param, PageIndex);
            const proc = svc.svc_ListsGetLists(param);
            proc.then(response => {
                const data = JSON.parse(response.data.d);
                if (!data.ProcessSuccess) {
                    console.error(data.InfoMessage);
                    return;
                }
                onSuccessGetLists(data);
            }).catch(err => {
                console.error(err);
            });
        } catch (e) {
            console.error(e.message);
        }
    }

    $("body").on("click", ".Pager .page", function () {
        $scope.ListsGetLists(parseInt($(this).attr('page')));
    });

    $scope.ConvertJSONDate = function (x) {
        if (x == null)
            return x;

        const re = /\/Date\(([0-9]*)\)\//;
        const m = x.match(re);
        if (m)
            return new Date(parseInt(m[1]));
        else
            return null;
    }

    $scope.closeModal = function () {
        $scope.showModal = 'none';
    };

    $scope.ApproverLog = function (obj) {
        $scope.showModal = 'block';
        const proc = svc.svc_ListLog(obj.Form_No, $scope.Param.Module.Code, obj.ID);
        proc.then(response => {
            const data = JSON.parse(response.data.d);
            if (!data.ProcessSuccess) {
                console.error(data.InfoMessage);
                return;
            }
            onSuccessApproverLog(data, obj);
        }).catch(err => {
            console.error(err);
        });
    };

    $scope.listsGetListsCreateNewForm = () => {
        if (['M014', 'M016', 'M020'].indexOf($scope.Param.Module.Code) >= 0) {
            globalThis.location.href = $scope.Param.Module.Module_Url;
        }
    };

    function mapSearchByOptions(moduleCode) {
        const searchByOptions = [
            { Code: 'Form_No', Name: 'Nintex No' },
            { Code: 'Requester_Name', Name: 'Requester' }
        ];

        if (moduleCode === 'M014') {
            searchByOptions.push(
                { Code: 'Remarks', Name: 'Remarks' },
                { Code: 'Vendor_Name', Name: 'Vendor Name' },
                { Code: 'Material', Name: 'Material Anaplan' }
            );
        }

        if (moduleCode === 'M015') {
            searchByOptions.push(
                { Code: 'Material', Name: 'Material Anaplan' },
                { Code: 'Vendor_Name', Name: 'Vendor Name' },
                { Code: 'Purchasing_Document', Name: 'SAP PO Number' }
            );
        }

        if (moduleCode === 'M016') {
            searchByOptions.push(
                { Code: 'Dealer_Name', Name: 'Dealer Name' }
            );
        }

        if (moduleCode === 'M017') {
            searchByOptions.push(
                { Code: 'Dealer_Name', Name: 'Dealer Name' },
                { Code: 'Material', Name: 'Material Anaplan' },
                { Code: 'Vendor_Name', Name: 'Vendor Name' }
            );
        }

        if (moduleCode === 'M018') {
            searchByOptions.push(
                { Code: 'Material', Name: 'Material Anaplan' },
                { Code: 'Vendor_Name', Name: 'Vendor Name' },
                { Code: 'Purchasing_Document', Name: 'SAP PO Number' }
            );
        }

        if (moduleCode === 'M020') {
            searchByOptions.push(
                { Code: 'Material', Name: 'Material Anaplan' },
                { Code: 'Vendor_Name', Name: 'Vendor Name' },
                { Code: 'Purchasing_Document', Name: 'SAP PO Number' },
                { Code: 'Contract', Name: 'Contract' }
            );
        }

        $scope.SearchsBy = searchByOptions;
        const existingSearchBy = searchByOptions.find(o => o.Code === $scope.Param.SearchBy.Code);
        $scope.Param.SearchBy = (existingSearchBy && existingSearchBy.Code) ? existingSearchBy : $scope.SearchsBy[0];
    };

    function onSuccessLoadApproverRoles(data, moduleCode) {
        $scope.Items = [];
        $scope.ddlPendingApprover = data.listApproverRole;
        $scope.PendingApproverRole = data.listApproverRole[0];

        $scope.colspan = 4;
        if (['M016', 'M017', 'M018'].indexOf(moduleCode) >= 0) $scope.colspan = 6;
        else if (['M020'].indexOf(moduleCode) >= 0) $scope.colspan = 5;
        else if (['M015'].indexOf(moduleCode) >= 0) $scope.colspan = 7;

        $scope.IsCreatedNewForm = ['M015', 'M017', 'M018'].indexOf(moduleCode) <= -1;
    };

    function onSuccessGetListData(data) {
        $scope.Modules = data.Modules;
        $scope.Param.Module = data.Modules[0];

        $scope.Branches = data.Branches;
        $scope.Param.Branch = data.Branches[0];

        $scope.Param.FilterBy = $scope.FiltersBy[0];
        $scope.Param.Status = $scope.Statuses[0];

        $scope.Param.MIGO = $scope.MIGOs[0];

        $scope.Departments = data.Departments;
        $scope.Param.Department = $scope.Departments[0];

        $scope.Param.SearchBy = $scope.SearchsBy[0];
        $scope.currentLogin = data.CurrentLogin;
    };

    function onSuccessApproverLog(data, obj) {
        $scope.Logs = data.Logs;
        $scope.Module_Name = $scope.Param.Module.Name;
        $scope.Nintex_No = obj.Form_No;
        $scope.Pending_Approver_Name = obj.Pending_Approver_Name;
        $scope.Pending_Approver_Role = obj.Pending_Approver_Role;
    };

    function onSuccessGetLists(data) {
        $scope.GrandTotal = data.GrandTotal;
        $scope.Total = 0;
        $scope.Items = data.Items;
        for (x in $scope.Items) {
            $scope.Total += $scope.Items[x].Grand_Total;
            for (y in $scope.Items[x]) {
                if (y.endsWith('Date')) {
                    $scope.Items[x][y] = $scope.ConvertJSONDate($scope.Items[x][y]);
                }
            }
        }
        pagination(data);
    };

    function pagination(data) {
        $(".Pager").ASPSnippets_Pager({
            ActiveCssClass: "current",
            PagerCssClass: "pager",
            PageIndex: data.PageIndex,
            PageSize: data.PageSize,
            RecordCount: data.RecordCount
        });
    };

    function getReportData(moduleCode) {
        if (moduleCode === 'M014') return { rdlc: 'ContractReport', dataSet: 'dsContract' };
        if (moduleCode === 'M016') return { rdlc: 'PurchaseRequestReport', dataSet: 'dsPurchaseRequest' };
        if (moduleCode === 'M020') return { rdlc: 'POContractReport', dataSet: 'dsPOContract' };
        if (moduleCode === 'M018') return { rdlc: 'POReleaseReport', dataSet: 'dsPORelease' };
        if (moduleCode === 'M017') return { rdlc: 'QCFReport', dataSet: 'dsQCF' };
        return { rdlc: '', dataSet: '' };
    };

    function getListDataPayload(param, pageIndex, isExcel = false, currLogin = '') {
        const pageSize = isExcel ? 1000000 : 10;
        const approverRole = ($scope.PendingApproverRole && $scope.PendingApproverRole.Name) ? $scope.PendingApproverRole.Name : '';

        const payload = {
            TableName: param.Module.Table_Name,
            FilterBy: param.FilterBy.Code,
            StartDate: param.Start,
            EndDate: param.End,
            PageIndex: pageIndex,
            SearchBy: param.SearchBy.Code,
            Keywords: param.Keywords,
            PageSize: pageSize,
            MIGO: param.MIGO.Code,
            Procurement_Department: param.Department.Name,
            PaymentStatus: 0,
            PostingStatus: param.Status.Code,
            BranchName: param.Branch.Name,
            ModuleId: param.Module.Code
        };

        if (isExcel) {
            payload['PendingApproverRoleName'] = approverRole;
        } else {
            payload['PendingApproverRole'] = approverRole;
        }

        if (currLogin) {
            payload['CurrentLogin'] = currLogin;
        }

        return payload;
    };

        $scope.listGetListData();
    });