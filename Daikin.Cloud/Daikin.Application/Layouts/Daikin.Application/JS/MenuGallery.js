var app = angular.module('modApp', []);

app.service("svc", function ($http) {
   
    this.svc_GetModules = function (ListName) {
        const param = {
            //ListName: ListName
        }

        const response = $http({
            method: "post",
            url: "/_layouts/15/WebServices/Modules.asmx/getModules",
            data: {},
            dataType: "json"
        });
        return response;

    };

    this.svc_IsThereAnyOutstandingTask = function (pageNo, rowlimit, SearchBy, Keywords) {
        const model = {
            PageIndex: pageNo,
            PageSize: rowlimit,
            SearchBy: SearchBy,
            Keywords: Keywords,
        };
        const param = {
            model: model
        };

        console.log(param);

        const response = $http({
            method: "post",
            url: "/_layouts/15/Daikin.Application/WebServices/PendingTask.asmx/TaskApprovalByCurrentLogin",
            data: JSON.stringify(param),
            dataType: "json"
        });
        return response;
    }

});

app.controller('modCtrl', function ($scope, svc) {
    $scope.pageNo = 1;
    $scope.rowlimit = 20;
    $scope.Keywords = '';
    $scope.ddlSearchBy = [
        { Code: 'ItemTitle', Name: 'Nintex No' },
        { Code: 'RequestorName', Name: 'Requestor' },
    ];
    $scope.SearchBy = $scope.ddlSearchBy[0];
    $scope.PendingTaskAssetUrl = '';


    $scope.Modules = [];
    $scope.OutstandingTasks = [];
    $scope.isThereOutstandingTask = false;

    $scope.getModules = function () {
        var proc = svc.svc_GetModules();
        proc.then(function (response) {
            var res = JSON.parse(response.data.d);
            console.log(res);
            if (res.ProcessSuccess) {
                $scope.Modules = res.Datas;
            }
            else {
                console.error(res.InfoMessage);
            }
        }, function (res, status) {
            console.log(res);
            alert(res.statusText + ' - ' + res.data.Message);
        });
    };

    $scope.redirectPage = function (i) {
        location.href = $scope.Modules[i].Module_Url;
    };


    $scope.GetPendingTaskAsset = (pageNo) => {
        try {
            $scope.pageNo = pageNo;
            const proc = svc.svc_IsThereAnyOutstandingTask($scope.pageNo, $scope.rowlimit, $scope.SearchBy.Code, $scope.Keywords);
            proc.then(function (response) {
                const data = JSON.parse(response.data.d);
                if (data.ProcessSuccess) {
                    console.log(data);
                    $scope.OutstandingTasks = data.data;
                    $scope.isThereOutstandingTask = $scope.OutstandingTasks.length > 0;
                    if($scope.isThereOutstandingTask)
                    {
                        $scope.PendingTaskAssetUrl = '../_layouts/15/Daikin.Application/Assets/Task List/Icon Daikin Nintex-29.png';
                    }
                    else
                    {
                        $scope.PendingTaskAssetUrl = '../_layouts/15/Daikin.Application/Assets/Task List/Icon Daikin Nintex-30.png';
                    }
                } else {
                    alert(data.InfoMessage);
                }
            }, function (data, status) {
                console.log(data.statusText + ' - ' + data.data.Message);
            });

        } catch (e) {
            console.log(e.message);
        }
    }


    $scope.GetPendingTaskAsset(1);
    //$scope.getModules();

});


