var app = angular.module("app", []);

app.controller("ctrl", function ($scope, $http) {

    $scope.BPList = [];
    $scope.CurrentPage = 1;
    $scope.PageSize = 10;
    $scope.TotalItems = 0;
    $scope.TotalPages = 0;
    $scope.showModal = 'none';
    $scope.ModalApprovalStatus = 0;
    $scope.ModalStatusName = '';

    $scope.currentUser = { Email: "", Login: "", Name: "" };

    // Filter dropdowns
    $scope.ddlSearchBy = [
        { Code: 'Form_No', Name: 'Form No' },
        { Code: 'BP_Number', Name: 'BP Number' },
        { Code: 'BP_Name1', Name: 'BP Name' },
        { Code: 'Country', Name: 'Country' },
        { Code: 'City', Name: 'City' },
        { Code: 'Email', Name: 'Email' },
        { Code: 'Requester_Name', Name: 'Requester' }
    ];
    $scope.SearchBy = $scope.ddlSearchBy[0];
    $scope.Keywords = '';

    $scope.ddlStatus = [
        { Code: '', Name: 'All' },
        { Code: '1', Name: 'Submitted' },
        { Code: '4', Name: 'In Approval' },
        { Code: '2', Name: 'Approved' },
        { Code: '3', Name: 'Rejected' },
        { Code: '5', Name: 'Revised' }
    ];
    $scope.FilterStatus = $scope.ddlStatus[0];

    // Color coding by real MasterApprovalStatus codes
    $scope.statusStyle = function (code) {
        var c = parseInt(code, 10);
        var color = null;
        if (c === 7) color = 'green';        // Approved
        else if (c === 6) color = 'red';     // Rejected
        else if (c === 4) color = '#6b21a8'; // Pending for Approval
        else if (c === 5 || c === 19 || c === 22 || c === 23) color = '#b45309'; // Revised / revise-related
        if (color) return { color: color, 'font-weight': 'bold' };
        return {};
    };

    // Loaded from DB
    $scope.ddlApproverRole = [{ Code: '', Name: 'All' }];
    $scope.FilterApproverRole = $scope.ddlApproverRole[0];

    $scope.ddlBranch = [{ Code: '', Name: 'All' }];
    $scope.FilterBranch = $scope.ddlBranch[0];

    // Period filter — default: first day of current month to today
    $scope.DateFrom = DateFormat_ddMMMyyyy(new Date(new Date().setDate(1)));
    $scope.DateTo = DateFormat_ddMMMyyyy(new Date());

    var baseUrl = (_spPageContextInfo && _spPageContextInfo.webAbsoluteUrl)
        ? _spPageContextInfo.webAbsoluteUrl : "";
    var serviceBase = baseUrl + "/_layouts/15/Daikin.Application/WebServices/BusinessPartners.asmx/";
    var masterBase = baseUrl + "/_layouts/15/Daikin.Application/WebServices/Master.asmx/";
    var formBase = baseUrl + "/_layouts/15/Daikin.Application/Modules/BusinessPartners/BPForm.aspx";

    function asmxData(res) {
        return (res && res.data) ? (res.data.d || res.data) : null;
    }

    function svcPost(base, method, payload) {
        return $http.post(
            base + method,
            JSON.stringify(payload || {}),
            { headers: { "Content-Type": "application/json; charset=utf-8" } }
        );
    }

    // Convert dd MMM yyyy string to a date string YYYY-MM-DD for the SP
    function toISODate(ddMMMYYYY) {
        if (!ddMMMYYYY) return null;
        var d = new Date(ddMMMYYYY);
        if (isNaN(d.getTime())) return null;
        return d.getFullYear() + '-' +
            String(d.getMonth() + 1).padStart(2, '0') + '-' +
            String(d.getDate()).padStart(2, '0');
    }

    $scope.formUrl = function (row, mode) {
        return formBase + "?itemId=" + row.Item_ID + "&mode=" + mode;
    };

    $scope.closeModal = function () { $scope.showModal = 'none'; };

    $scope.ApproverLog = function (obj) {
        $scope.showModal = 'block';
        $scope.Logs = [];
        $scope.Nintex_No = obj.Form_No;
        $scope.Pending_Approver_Name = obj.Pending_Approver_Name;
        $scope.Pending_Approver_Role = obj.Pending_Approver_Role;
        $scope.ModalApprovalStatus = parseInt(obj.Approval_Status, 10);
        $scope.ModalStatusName = obj.StatusName || '';

        svcPost(masterBase, "GetHistoryLog", {
            Form_No: obj.Form_No,
            Module_Code: "M030",
            Transaction_ID: obj.Item_ID
        }).then(function (res) {
            var raw = asmxData(res);
            var data = typeof raw === "string" ? JSON.parse(raw) : raw;
            if (data && data.ProcessSuccess) {
                $scope.Logs = data.Logs;
            } else {
                alert((data && data.InfoMessage) ? data.InfoMessage : "Failed to load history log");
            }
        }, function () { alert("Error loading history log"); });
    };

    $scope.LoadCurrentUser = function () {
        return svcPost(serviceBase, "GetCurrentUser", {}).then(function (res) {
            var data = asmxData(res);
            if (data && !data.error) $scope.currentUser = data;
            return $scope.currentUser;
        }, function () { return $scope.currentUser; });
    };

    function loadFilterOptions() {
        svcPost(serviceBase, "GetBPFilterOptions", {}).then(function (res) {
            var data = asmxData(res);
            if (!data || data.error) return;

            $scope.ddlApproverRole = [{ Code: '', Name: 'All' }];
            (data.Roles || []).forEach(function (r) {
                $scope.ddlApproverRole.push({ Code: r, Name: r });
            });
            $scope.FilterApproverRole = $scope.ddlApproverRole[0];

            if (data.Statuses && data.Statuses.length) {
                var allowedStatus = ['1', '4', '5', '6', '7']; // Submitted, Pending for Approval, Revised, Rejected, Approved
                $scope.ddlStatus = [{ Code: '', Name: 'All' }];
                data.Statuses.forEach(function (s) {
                    if (allowedStatus.indexOf(String(s.Code)) !== -1) {
                        $scope.ddlStatus.push({ Code: String(s.Code), Name: s.Name });
                    }
                });
                $scope.FilterStatus = $scope.ddlStatus[0];
            }

            $scope.ddlBranch = [{ Code: '', Name: 'All' }];
            (data.Branches || []).forEach(function (b) {
                $scope.ddlBranch.push({ Code: b, Name: b });
            });
            $scope.FilterBranch = $scope.ddlBranch[0];
        });
    }

    $scope.Load = function () {
        var filters = [];

        if ($scope.SearchBy && $scope.SearchBy.Code && $scope.Keywords)
            filters.push({ field: $scope.SearchBy.Code, op: 'contains', val: $scope.Keywords });

        if ($scope.FilterStatus && $scope.FilterStatus.Code !== '')
            filters.push({ field: 'Approval_Status', op: 'equals', val: $scope.FilterStatus.Code });

        if ($scope.FilterApproverRole && $scope.FilterApproverRole.Code !== '')
            filters.push({ field: 'Pending_Approver_Role', op: 'equals', val: $scope.FilterApproverRole.Code });

        if ($scope.FilterBranch && $scope.FilterBranch.Code !== '')
            filters.push({ field: 'Branch', op: 'equals', val: $scope.FilterBranch.Code });

        if ($scope.DateFrom)
            filters.push({ field: 'Date_From', op: 'date', val: toISODate($scope.DateFrom) });

        if ($scope.DateTo)
            filters.push({ field: 'Date_To', op: 'date', val: toISODate($scope.DateTo) });

        return svcPost(serviceBase, "GetBPListPaging", {
            model: {
                pageNumber: $scope.CurrentPage,
                pageSize: $scope.PageSize,
                filters: filters.length ? filters : null
            }
        }).then(function (res) {
            var data = asmxData(res);
            if (!data) { alert("No response from server"); return; }
            if (data.error) { alert(data.error); return; }

            $scope.BPList = data.Data || [];
            $scope.TotalItems = data.Total || 0;
            $scope.TotalPages = Math.ceil($scope.TotalItems / $scope.PageSize);

            var me = ($scope.currentUser.Email || "").toLowerCase();
            $scope.BPList.forEach(function (x) {
                var requester = (x.Requester_Email || "").toLowerCase();
                var status = parseInt(x.Approval_Status, 10);
                x.canView = x.Item_ID !== null && x.Item_ID !== undefined && x.Item_ID !== "";
                x.canEdit = x.canView && status === 5 && !!requester && requester === me;
                x.queueText = (!x.canView) ? "Processing / Pending Queue" : "";
            });
        }, function () { alert("Error loading data"); });
    };

    $scope.ApplyFilter = function () {
        $scope.CurrentPage = 1;
        $scope.Load();
    };

    $scope.ResetFilter = function () {
        $scope.SearchBy = $scope.ddlSearchBy[0];
        $scope.Keywords = '';
        $scope.FilterStatus = $scope.ddlStatus[0];
        $scope.FilterApproverRole = $scope.ddlApproverRole[0];
        $scope.FilterBranch = $scope.ddlBranch[0];
        $scope.DateFrom = DateFormat_ddMMMyyyy(new Date(new Date().setDate(1)));
        $scope.DateTo = DateFormat_ddMMMyyyy(new Date());
        $scope.CurrentPage = 1;
        $scope.Load();
    };

    $scope.searchOnEnter = function (e) {
        if (e.which === 13) $scope.ApplyFilter();
    };

    $scope.Next = function () {
        if ($scope.CurrentPage < $scope.TotalPages) { $scope.CurrentPage++; $scope.Load(); }
    };

    $scope.Prev = function () {
        if ($scope.CurrentPage > 1) { $scope.CurrentPage--; $scope.Load(); }
    };

    $scope.Add = function () {
        window.location.href = formBase;
    };

    $scope.parseDate = function (val) {
        if (!val) return null;
        var match = /\/Date\((-?\d+)([+-]\d{4})?\)\//.exec(val);
        if (match) return new Date(parseInt(match[1], 10));
        var d = new Date(val);
        return isNaN(d.getTime()) ? null : d;
    };

    // Init
    loadFilterOptions();
    $scope.LoadCurrentUser().finally(function () {
        $scope.Load();
    });
});