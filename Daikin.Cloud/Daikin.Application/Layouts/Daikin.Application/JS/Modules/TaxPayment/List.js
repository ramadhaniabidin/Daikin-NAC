const app = angular.module('app', []);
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

app.filter("FormatDate", function () {
    const re = /\/Date\(([0-9]*)\)\//;
    return function (x) {
        const m = x.match(re);
        if (m) return new Date(parseInt(m[1]));
        else return null;
    };
});

app.service("svc", function ($http) {
    const httpMethod = 'POST';
    const webServiceBaseUrl = "/_layouts/15/daikin.application/WebServices/FinanceMenu.asmx";
    const contentType = "JSON";

    this.svc_ListData = function (params) {
        const param = { 'model': params };

        return $http({
            method: httpMethod,
            url: webServiceBaseUrl + "/TaxPaymentListData",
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
});

app.controller('ctrl', function ($scope, svc) {
    let pageIndex = 1;
    const pageSize = 10;

    $scope.showModal = 'none';

    $scope.ddlFilterBy = [
        { display: 'Created Date', value: 'Created_Date' },
        { display: 'Approved Date', value: 'Approved_Date' },
        { display: 'MIRO Date', value: 'MIRO_Date' }
    ];
    $scope.FilterBy = $scope.ddlFilterBy[0];

    $scope.ddlStatus = [
        { display: 'All', value: 0 },
        { display: 'Submitted', value: 0 },
        { display: 'Generated', value: 3 },
        { display: 'Pending For Approval', value: 4 },
        { display: 'Revised', value: 5 },
        { display: 'Rejected', value: 6 },
    ];
    $scope.Status = $scope.ddlStatus[0];

    $scope.ddlBillingMonth = [
        { value: 0, display: "All" },
        { value: 1, display: "January" },
        { value: 2, display: "February" },
        { value: 3, display: "March" },
        { value: 4, display: "April" },
        { value: 5, display: "May" },
        { value: 6, display: "June" },
        { value: 7, display: "July" },
        { value: 8, display: "August" },
        { value: 9, display: "September" },
        { value: 10, display: "October" },
        { value: 11, display: "November" },
        { value: 12, display: "December" }
    ];
    $scope.BillingMonth = $scope.ddlBillingMonth[0];

    $scope.ddlSearchBy = [
        { display: 'Nintex No', value: 'Form_No' },
        { display: 'Requester', value: 'Requester' }
    ];
    $scope.SearchBy = $scope.ddlSearchBy[0];

    $scope.Keywords = '';
    $scope.Date = {
        Start: DateFormat_ddMMMyyyy(new Date(new Date().setDate(1))),
        End: DateFormat_ddMMMyyyy(new Date())
    };

    $scope.items = [];
    $scope.total = 0;
    $scope.allGrandTotal = 0;

    $scope.Search = function () {
        $scope.items = [];
        const payload = generateListDataPayload(pageIndex);
        svc.svc_ListData(payload)
            .then(response => {
                const responseJson = JSON.parse(response.data.d);
                console.log('Response: ', responseJson);
                if (!responseJson.ProcessSuccess) {
                    console.log(responseJson.InfoMessage);
                    return;
                }

                const items = responseJson.items;
                const allGrandTotal = responseJson.allGrandTotal;
                const recordCount = responseJson.recordCount;
                pageIndex = responseJson.pageIndex;
                processListData(items, allGrandTotal, recordCount, pageIndex);
            })
            .catch(err => {
                console.log(err);
            });
    };

    $scope.ApproverLog = function (obj) {
        $scope.showModal = 'block';
        svc.svc_HistoryLog(obj.Form_No, 'M032', obj.ID)
            .then(response => {
                const responseJson = JSON.parse(response.data.d);
                console.log('Response: ', responseJson);
                if (!responseJson.ProcessSuccess) {
                    console.log(responseJson.InfoMessage);
                    return;
                }
                $scope.Logs = responseJson.Logs;
                $scope.Module_Name = 'Tax Payment';
                $scope.Nintex_No = obj.Form_No;
                $scope.Pending_Approver_Name = obj.Pending_Approver_Name;
                $scope.Pending_Approver_Role = obj.Pending_Approver_Role;
            })
            .catch(err => {
                console.error(err);
            });
    };

    $scope.closeModal = function () {
        $scope.showModal = 'none';
    };

    $scope.CreateNewForm = function () {
        globalThis.location.href = '/_layouts/15/Daikin.Application/Modules/TaxPayment/TaxPaymentForm.aspx';
    };

    function processListData(items, allGrandTotal, recordCount, pageIndex, pageSize) {
        $scope.total = 0;
        $scope.items = items;
        $scope.allGrandTotal = allGrandTotal;
        for (const item of items) {
            $scope.total += item.Amount;
        }
        pagination(pageIndex, pageSize, recordCount);
    };

    function pagination(pageIndex, pageSize, recordCount) {
        $(".Pager").ASPSnippets_Pager({
            ActiveCssClass: "current",
            PagerCssClass: "pager",
            PageIndex: pageIndex,
            PageSize: pageSize,
            RecordCount: recordCount
        });
    };

    function generateListDataPayload(pageIndex) {
        const payload = {
            'SearchBy': $scope.SearchBy.value,
            'Keywords': $scope.Keywords,
            'PageIndex': pageIndex,
            'PageSize': pageSize,
            'FilterDate': $scope.FilterBy.value,
            'BillingMonth': $scope.BillingMonth.value,
            'StartDate': $scope.Date.Start,
            'EndDate': $scope.Date.End,
            'PostingStatus': $scope.Status.value
        };

        return payload;
    };

    function convertJsonDate(dateString) {
        if (!dateString)
            return dateString;

        const re = /\/Date\(([0-9]*)\)\//;
        const m = dateString.match(re);
        if (m)
            return new Date(Number.parseInt(m[1]));
        else
            return null;
    };
    
    document.getElementById("DeltaTopNavigation").style.display = 'none';
    document.getElementById("SearchBox").style.display = 'none';

});