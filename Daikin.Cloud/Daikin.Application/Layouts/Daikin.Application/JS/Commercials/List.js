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
    };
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
    this.svc_ListLog = function (Form_No, Module_Code, Trans_ID) {
        const param = {
            Form_No: Form_No,
            Module_Code: Module_Code,
            Transaction_ID: Trans_ID
        };
        console.log("Param history log: ", param);

        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/Master.asmx/GetHistoryLog",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    }

    this.svc_POSubconListData = function (model) {
        const param = {
            model: model
        }
        console.log('subcon', param);
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/Commercials.asmx/POSubconListData",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;

    }

    this.svc_PIBListData = function (model) {
        const param = {
            model: model
        }
        console.log('pib', param);
        const response = $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/Commercials.asmx/PIBListData",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    }

    this.svc_ListData = function (model) {
        const param = {
            model: model
        };
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.application/WebServices/Master.asmx/ListData",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    }

    this.svc_LoadApproverRoles = function (ListName) {
        const param = {
            ListName: ListName
        }

        const response = $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/Commercials.asmx/LoadApproverRoles",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;

    }

    this.svc_GetOptions = function () {
        const param = {
            ListName: 'Commercials'
        };
        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/Master.asmx/ModuleOptions",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    }

    this.svc_PlantOptions = function () {
        const param = {};
        const response = $http({
            method: "post",
            url: "/_layouts/15/daikin.application/WebServices/Master.asmx/PlantOptions",
            data: {},
            dataType: "json"
        });
        return response;
    }


});

app.controller('ctrl', function ($scope, svc) {
    $scope.showModal = 'none';
    $scope.colspan = 7;

    const modal = document.getElementById("appModal");
    window.onclick = function (event) {
        if (event.target == modal) {
            $scope.showModal = 'none';
        }
    }

    $scope.GetModuleURL = function (Module_Code) {
        if (Module_Code === "M025") {
            return "/Lists/PIB/NewForm.aspx";
        }
        const ur1 = "/_layouts/15/daikin.application/Commercials";
        const ur2 = Module_Code === "M011" ? "/ServiceCost.aspx" : "/FOB.aspx";
        return ur1 + ur2;
    };

    $scope.CreateNewForm = function () {
        const url = $scope.GetModuleURL($scope.Module.Code);
        window.open(url, "_blank");
    };

    $scope.ddlFilterBy = [];
    $scope.FilterBy = $scope.ddlFilterBy[0];
    $scope.ddlFilterByAll = [];

    $scope.ddlPaymentStatus = [
        { Code: '', Name: 'All' },
        { Code: '1', Name: 'Paid' },
        { Code: '0', Name: 'Unpaid' },
    ];

    $scope.PaymentStatus = $scope.ddlPaymentStatus[0];

    $scope.ddlPostingStatus = [];
    $scope.ddlPostingStatusAll = [];

    $scope.ddlSearchBy = [];
    $scope.SearchBy = $scope.ddlSearchBy[0];
    $scope.ddlSearchByAll = [];

    $scope.Date = {
        Start: DateFormat_ddMMMyyyy(new Date(new Date().setDate(1))),
        End: DateFormat_ddMMMyyyy(new Date())
    };
    $scope.selected = [];

    $scope.ddlPendingApproverAll = [];
    $scope.ddlPendingApprover = [];
    $scope.PendingApproverRole = {};

    $scope.plant = {};
    $scope.dllPlants = [];
    let init = true;
    $scope.onChangeDDLModule = function () {
        const moduleCode = $scope.Module.Code;
        $scope.colspan = (moduleCode === 'M010') ? 7 : 5;
        mapDropDown(moduleCode);
    };

    function mapDropDown(moduleCode) {
        $scope.ddlPendingApprover = $scope.ddlPendingApproverAll.filter(r => r.Module_Code === moduleCode);
        $scope.PendingApproverRole = $scope.ddlPendingApprover[0];

        $scope.ddlPostingStatus = $scope.ddlPostingStatusAll.filter(s => s.Extra === moduleCode);
        $scope.PostingStatus = $scope.ddlPostingStatus[0];

        $scope.ddlSearchBy = (moduleCode === 'M025') ? $scope.ddlSearchByAll.filter(s => s.Extra === moduleCode) : $scope.ddlSearchByAll.filter(s => s.Extra !== 'M025');
        $scope.ddlFilterBy = (moduleCode === 'M025') ? $scope.ddlFilterByAll.filter(s => s.Extra === moduleCode) : $scope.ddlFilterByAll.filter(s => s.Extra !== 'M025');

        $scope.SearchBy = $scope.ddlSearchBy[0];
        $scope.FilterBy = $scope.ddlFilterBy[0];
    };

    function getParameterByName(name) {
        const url = window.location.href;
        name = name.replace(/[[\]]/g, '\\$&');
        const regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
            results = regex.exec(url);
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, ' '));
    };

    $scope.getSelectedClass = function (entity) {
        return $scope.isSelected(entity.Item_ID) ? 'selected' : '';
    };

    $scope.selectAll = function ($event) {
        const checkbox = $event.target;
        const action = (checkbox.checked ? 'add' : 'remove');
        for (let i = 0; i < $scope.Items.length; i++) {
            const entity = $scope.Items[i];
            if (entity.Current_Index_Approver == 2) {
                updateSelected(action, entity.Item_ID);
            }
        }
    };
    $scope.isSelected = function (id) {
        return $scope.selected.indexOf(id) >= 0;
    };

    $scope.isSelectedAll = function () {
        return $scope.selected.length === $scope.Items.length;
    };

    const updateSelected = function (action, id) {
        if (action === 'add' && $scope.selected.indexOf(id) === -1) {
            $scope.selected.push(id);
        }
        if (action === 'remove' && $scope.selected.indexOf(id) !== -1) {
            $scope.selected.splice($scope.selected.indexOf(id), 1);
        }
    };

    $scope.updateSelection = function ($event, id) {
        const checkbox = $event.target;
        const action = (checkbox.checked ? 'add' : 'remove');
        updateSelected(action, id);
    };


    $scope.closeModal = function () {
        $scope.showModal = 'none';
    }

    $scope.ApproverLog = function (obj) {
        $scope.showModal = 'block';
        const item_id = obj.Module_Code == "M026" ? obj.Item_ID : obj.ID;
        const proc = svc.svc_ListLog(obj.Form_No, $scope.Module.Code, item_id);
        console.log(obj);
        proc.then(function (response) {
            const data = JSON.parse(response.data.d);

            if (data.ProcessSuccess) {
                $scope.Logs = data.Logs;
                $scope.Module_Name = $scope.Module.Name;
                $scope.Nintex_No = obj.Form_No;
                $scope.Pending_Approver_Name = obj.Pending_Approver_Name;
                $scope.Pending_Approver_Role = obj.Pending_Approver_Role;
                $scope.Approval_Status = obj.Approval_Status;
                $scope.Approval_Status_Name = obj.Approval_Status_Name;
            } else {
                console.log(`ApproverLog : ${data}`);
                alert(data.InfoMessage);
            }
        }, function (data, status) {
            console.log(data.statusText + ' - ' + data.data.Message);
        });

    }

    $scope.FindIndexAll = function (arr) {
        return arr.findIndex(item => item.Name === 'All');
    };

    function bindBranchField(arr) {
        return arr[$scope.FindIndexAll(arr)];
    };

    $scope.Module = {};
    $scope.ddlModule = [];
    $scope.GetModuleOptions = function (module_code) {
        try {
            const proc = svc.svc_GetOptions();
            proc.then(function (response) {
                const data = JSON.parse(response.data.d);
                console.log('Module Data: ', data);
                console.log('Module URL: ', $scope.Module.Module_Url);
                if (data.ProcessSuccess) {
                    $scope.ddlModule = [];
                    $scope.ddlModule = [...$scope.ddlModule, ...data.Items];
                    const filteredAR = data.listApproverRole2.filter(function (o) { return o.Module_Code == module_code });
                    $scope.ddlPendingApprover = filteredAR;
                    $scope.PendingApproverRole = $scope.ddlPendingApprover[0];
                    $scope.dllPlants = data.listPlant;
                    $scope.plant = data.listPlant[0];
                    $scope.ddlBranch = data.listBranch;
                    $scope.Module = $scope.ddlModule.find(md => md.Code === module_code);
                    $scope.Branch = bindBranchField(data.listBranch);
                }
                else {
                    console.log(`GetModuleOptions : ${data}`);
                    alert(data.InfoMessage);
                }
            });

        } catch (err) {
            console.error(err.message);
        }
    };

    function getModuleOptions() {
        const proc = svc.svc_GetOptions();
        proc.then(response => {
            const data = JSON.parse(response.data.d);
            console.log('Modules: ', data);
            if (!data.ProcessSuccess) {
                console.log(data.InfoMessage);
                return;
            }
            $scope.ddlModule = data.Items;
            $scope.Module = $scope.ddlModule[0];
            const moduleCode = $scope.Module.Code;
            $scope.ddlPendingApproverAll = data.listApproverRole2;
            $scope.ddlPostingStatusAll = data.listApprovalStatus;
            $scope.ddlSearchByAll = data.listSearchBy;
            $scope.ddlFilterByAll = data.listFilterBy;
            mapDropDown(moduleCode);

            $scope.dllPlants = data.listPlant;
            $scope.plant = data.listPlant[0];

            $scope.ddlBranch = data.listBranch;
            $scope.Branch = bindBranchField(data.listBranch);


        }).catch(err => {
            console.error(err);
        });
    };


    $scope.GetPlantOptions = function () {
        const proc = svc.svc_PlantOptions();

        proc.then(function (response) {
            const data = JSON.parse(response.data.d);

            if (data.ProcessSuccess) {
                $scope.dllPlants = data.listPlant;
                $scope.plant = data.listPlant[0];

            } else {
                console.log(`GetPlantOptions : ${data}`);
                alert(data.InfoMessage);
            }
        }, function (data) {
            console.error(data.statusText + ' - ' + data.data.Message);
        });
    }

    function convertJsonDate(x) {
        if (x === null) return x;
        const re = /\/Date\(([0-9]*)\)\//;
        const m = x.match(re);
        return (m) ? new Date(parseInt(m[1])) : null;
    };

    /* Pagination */
    $scope.ItemIDs = [];
    $scope.TaskIDs = [];
    $scope.Items = [];
    $scope.Keywords = '';
    $scope.GrandTotal = 0;
    $scope.ListData = function (PageIndex) {
        const TableName = $scope.Module.Table_Name;
        const FilterBy = $scope.FilterBy.Code;
        const StartDate = $scope.Date.Start;
        const EndDate = $scope.Date.End;
        let Branch = $scope.Branch.Name;
        if (Branch == 'All') {
            Branch = '';
        }
        const param = {
            TableName: TableName,
            FilterBy: FilterBy,
            Plant_Code: $scope.plant.Code,
            StartDate: StartDate,
            EndDate: EndDate,
            PageIndex: PageIndex,
            SearchBy: $scope.SearchBy.Code,
            Keywords: $scope.Keywords,
            PaymentStatus: $scope.PaymentStatus.Code,
            PostingStatus: $scope.PostingStatus.Code,
            BranchName: Branch,
            ModuleId: $scope.Module.Code,
            PendingApproverRoleID: $scope.PendingApproverRole.Position_ID == undefined ? 999 : $scope.PendingApproverRole.Position_ID,
        };
        // console.log(param);
        if ($scope.Module.Code == 'M010' || $scope.Module.Code == 'M011') { //FOB or LC
            if (TableName != undefined) {
                const proc = svc.svc_ListData(param);
                proc.then(function (response) {
                    const data = JSON.parse(response.data.d);
                    console.log(data);
                    if (data.ProcessSuccess) {
                        $scope.GrandTotal = data.GrandTotal;
                        $scope.Total = 0;
                        $scope.Items = data.Items;
                        for (let x in $scope.Items) {
                            $scope.Total += $scope.Items[x].Grand_Total;
                            for (let y in $scope.Items[x]) {
                                if (y.endsWith('Date')) {
                                    $scope.Items[x][y] = convertJsonDate($scope.Items[x][y]);
                                }
                            }
                        }
                        $(".Pager").ASPSnippets_Pager({
                            ActiveCssClass: "current",
                            PagerCssClass: "pager",
                            PageIndex: data.PageIndex,
                            PageSize: data.PageSize,
                            RecordCount: data.RecordCount
                        });
                    }
                    else {
                        console.log(`ListData : ${data}`);
                        alert(data.InfoMessage);
                    }
                }, function (data, status) {
                    console.log(data);
                    alert(data.statusText + ' - ' + data.data.Message);
                });

            }
        }
        else if ($scope.Module.Code == 'M025') { //PIB
            param.PendingApproverRoleID = $scope.PendingApproverRole.Position_ID;

            const proc = svc.svc_PIBListData(param);
            proc.then(function (response) {
                const data = JSON.parse(response.data.d);
                console.log(data);

                if (data.ProcessSuccess) {
                    $scope.GrandTotal = data.Total;
                    $scope.Total = 0;
                    $scope.ItemsPIB = data.Items;

                    $(".Pager").ASPSnippets_Pager({
                        ActiveCssClass: "current",
                        PagerCssClass: "pager",
                        PageIndex: data.PageIndex,
                        PageSize: data.PageSize,
                        RecordCount: data.RecordCount
                    });
                }
            }, function (data, status) {
                console.log(data);
                alert(data.statusText + ' - ' + data.data.Message);
            });
        }
        else {
            param.PendingApproverRoleID = $scope.PendingApproverRole.Position_ID;

            const proc = svc.svc_POSubconListData(param);
            proc.then(function (response) {
                const data = JSON.parse(response.data.d);
                console.log(data);
                if (data.ProcessSuccess) {
                    $scope.GrandTotal = data.GrandTotal;
                    $scope.Total = 0;
                    $scope.ItemsSubcon = data.Items;

                    $(".Pager").ASPSnippets_Pager({
                        ActiveCssClass: "current",
                        PagerCssClass: "pager",
                        PageIndex: data.PageIndex,
                        PageSize: data.PageSize,
                        RecordCount: data.RecordCount
                    });
                }
            }, function (data, status) {
                console.log(data);
                alert(data.statusText + ' - ' + data.data.Message);
            });

        }
    }


    $scope.Search = function () {
        $scope.ListData(1);
    }


    $("body").on("click", ".Pager .page", function () {
        $scope.ListData(parseInt($(this).attr('page')));
    });

    $scope.SearchHelper = function (keyEvent) {
        if (keyEvent.which === 13) {
            $scope.Search();
        }
    };

    function loadPage() {
        try {
            getModuleOptions();
        } catch (err) {
            console.error(err);
        }
    };

    loadPage();
});