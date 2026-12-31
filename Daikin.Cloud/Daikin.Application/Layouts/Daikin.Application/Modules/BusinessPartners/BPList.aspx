<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls"
    Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities"
    Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI"
    Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>

<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="BPList.aspx.cs"
    Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.BusinessPartners.BPList"
    DynamicMasterPageFile="~masterurl/default.master" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">

    <link type="text/css" rel="Stylesheet" href="../../CSS/style.css" />
    <link type="text/css" rel="Stylesheet" href="../../CSS/daikin.css" />
    <link type="text/css" rel="Stylesheet" href="../../CSS/jquery-ui.css" />

    <script type="text/javascript" src="../../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../../JS/jquery-ui.min.js"></script>
    <script type="text/javascript" src="../../JS/angular.min.js"></script>
    <script type="text/javascript" src="../../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../../JS/Modules/SAPBusinessPartners/BPList.js?id=<%= Guid.NewGuid().ToString() %>"></script>

    <style>
        [ng-cloak] { display: none !important; }
        #DeltaTopNavigation, #DeltaPlaceHolderSearchArea { display: none; }
        .status-queue { color: #a00; font-size: 11px; margin-top: 3px; }
        .container { min-width: 800px; overflow-x: hidden; }
        .link-formno { color: #1a5fa8; cursor: pointer; text-decoration: none; }
        .link-formno:hover { text-decoration: underline; }
    </style>

</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">

<div class="container" ng-app="app" ng-controller="ctrl" ng-cloak>

    <!-- Approval History Modal -->
    <div id="appModal" class="modal" ng-style="{display: showModal}">
        <div class="modal-content">
            <div class="modal-header">
                <span class="close" ng-click="closeModal()">&times;</span>
                <h2 style="color: white;">Approval History Log - Business Partners - {{ Nintex_No }}</h2>
            </div>
            <div class="modal-body">
                <table class="table2" style="width: 100%;">
                    <thead>
                        <tr>
                            <th>Person</th>
                            <th>Role</th>
                            <th>Comments</th>
                            <th>Action</th>
                            <th>Date</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr ng-repeat="i in Logs">
                            <td bgcolor="{{i.colorCode}}">{{i.Personal_Name}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Position}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Comments}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Action_Name}}</td>
                            <td bgcolor="{{i.colorCode}}">{{i.Action_Date}}</td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <div class="modal-footer">
                <label ng-show="ModalApprovalStatus == 4">Next Approver: {{ Pending_Approver_Name }} - {{ Pending_Approver_Role }}</label>
                <label ng-show="ModalApprovalStatus != 4">Status: {{ ModalStatusName }}</label>
            </div>
        </div>
    </div>

    <h2 style="margin-bottom: 10px;">Business Partners</h2>

    <!-- Filter — two float:left columns matching commercial list style -->
    <button class="collapsible" style="margin-top: 5px; padding: 10px;">Filter Search</button>
    <div class="content">
        <!-- Left column -->
        <div class="form-style-2" style="float: left;">
            <label>
                <span>Status</span>
                <select class="select-field" ng-model="FilterStatus"
                        ng-options="o as o.Name for o in ddlStatus"></select>
            </label>
            <label>
                <span>Pending Approver Role</span>
                <select class="select-field" ng-model="FilterApproverRole"
                        ng-options="o as o.Name for o in ddlApproverRole"></select>
            </label>
            <label>
                <span>Branch</span>
                <select class="select-field" ng-model="FilterBranch"
                        ng-options="o as o.Name for o in ddlBranch"></select>
            </label>
        </div>
        <!-- Right column -->
        <div class="form-style-2" style="float: left;">
            <label>
                <span>Search By</span>
                <select class="select-field" ng-model="SearchBy"
                        ng-options="o as o.Name for o in ddlSearchBy"></select>
            </label>
            <label>
                <span>Keywords</span>
                <input type="text" class="input-field" ng-model="Keywords"
                       placeholder="Search..." ng-keypress="searchOnEnter($event)" />
            </label>
            <label>
                <span>Period</span>
                <input type="text" class="date-range-field" ng-model="DateTo"   datepicker style="cursor:pointer;" />
                <div class="inline-input" style="float: left;">
                    <span style="float: right; padding: 10px;">To</span>
                    <input type="text" class="date-range-field" ng-model="DateFrom" datepicker style="cursor:pointer;" />
                </div>
            </label>
            <label style="padding-top: 22px;">
                <span>&nbsp;</span>
                <input type="button" value="Search" ng-click="ApplyFilter()" />
                &nbsp;
                <input type="button" value="Reset"  ng-click="ResetFilter()" />
            </label>
        </div>
        <div style="clear:both;"></div>
    </div>

    <!-- Toolbar -->
    <div class="form-style-2" style="margin-top: 10px;">
        <input type="button" value="(+) New BP" ng-click="Add()" />
        <input type="button" value="Refresh"    ng-click="Load()" />
        <span style="font-size: 12px; color: #888; margin-left: 12px;">
            <strong>{{TotalItems}}</strong> records &nbsp;|&nbsp; Page {{CurrentPage}} of {{TotalPages || 1}}
        </span>
    </div>

    <!-- Table -->
    <div style="overflow-x: auto; margin-top: 10px;">
        <table class="table2" style="width: 95%;">
            <thead>
                <tr>
                    <th>Form No</th>
                    <th>BP Number</th>
                    <th>BP Name</th>
                    <th>Co. Code</th>
                    <th>Type</th>
                    <th>Grouping</th>
                    <th>Country</th>
                    <th>City</th>
                    <th>Submitted By</th>
                    <th>Status</th>
                    <th>Pending Approver</th>
                    <th>Pending Role</th>
                    <th>Created Date</th>
                </tr>
            </thead>
            <tbody>
                <tr ng-repeat="x in BPList">
                    <td>
                        <a class="link-formno" ng-if="x.canEdit"
                           ng-href="{{formUrl(x, 'update')}}">{{x.Form_No || '—'}}</a>
                        <a class="link-formno" ng-if="!x.canEdit && x.canView"
                           ng-href="{{formUrl(x, 'view')}}">{{x.Form_No || '—'}}</a>
                        <span ng-if="!x.canEdit && !x.canView">
                            {{x.Form_No || '—'}}
                            <div class="status-queue" ng-if="x.queueText">{{x.queueText}}</div>
                        </span>
                    </td>
                    <td>{{x.BP_Number || '—'}}</td>
                    <td>
                        <span ng-if="x.BP_Type == 'PERSON'">{{x.First_Name || '—'}}</span>
                        <span ng-if="x.BP_Type == 'ORG'">{{x.BP_Name1 || '—'}}</span>
                        <span ng-if="x.BP_Type != 'PERSON' && x.BP_Type != 'ORG'">{{x.DisplayName || '—'}}</span>
                    </td>
                    <td>{{x.Company_Code || '—'}}</td>
                    <td>{{x.BP_Type || '—'}}</td>
                    <td>{{x.BP_Grouping || '—'}}</td>
                    <td>{{x.Country || '—'}}</td>
                    <td>{{x.City || '—'}}</td>
                    <td>
                        {{x.SubmittedBy || '—'}}
                        <div style="font-size:11px; color:#999;" ng-if="x.Requester_Email">
                            {{x.Requester_Email}}
                        </div>
                    </td>
                    <td style="cursor: pointer;" ng-click="ApproverLog(x)">
                        <span ng-style="statusStyle(x.Approval_Status)">{{ x.StatusName || '—' }}</span>
                    </td>
                    <td>{{x.Pending_Approver_Name || '—'}}</td>
                    <td>{{x.Pending_Approver_Role || '—'}}</td>
                    <td>{{parseDate(x.Created_Date) | date:'dd-MMM-yyyy HH:mm'}}</td>
                </tr>
                <tr ng-if="!BPList || BPList.length === 0">
                    <td colspan="13" style="text-align:center; padding:20px; color:#999;">
                        No records found.
                    </td>
                </tr>
            </tbody>
        </table>
    </div>

    <!-- Pagination -->
    <div class="form-style-2" style="margin-top: 10px;">
        <input type="button" value="← Prev" ng-click="Prev()" ng-disabled="CurrentPage <= 1" />
        <span style="padding: 0 10px; font-size: 13px;">Page {{CurrentPage}} of {{TotalPages || 1}}</span>
        <input type="button" value="Next →" ng-click="Next()" ng-disabled="CurrentPage >= TotalPages" />
    </div>

</div>

<script type="text/javascript">
    // Collapsible
    var coll = document.getElementsByClassName("collapsible");
    for (var i = 0; i < coll.length; i++) {
        coll[i].addEventListener("click", function (e) {
            e.preventDefault();
            this.classList.toggle("active");
            var content = this.nextElementSibling;
            if (content.style.maxHeight) {
                content.style.maxHeight = null;
            } else {
                content.style.maxHeight = content.scrollHeight + "px";
            }
        });
    }

        angular.element(document).ready(function () {
        });

        angular.module("app").directive("datepicker", ["$timeout", function ($timeout) {
            return {
                restrict: "A",
                require:  "ngModel",
                link: function (scope, elem, attrs, ngModelCtrl) {
                    $timeout(function () {
                        elem.datepicker({
                            dateFormat: "d M yy",
                            showOn: "focus",
                            onSelect: function (dateText) {
                                scope.$apply(function () {
                                    ngModelCtrl.$setViewValue(dateText);
                                });
                            }
                        });
                        elem.on("keydown keypress paste", function (e) {
                            e.preventDefault();
                        });
                    }, 0);
                }
            };
        }]);
</script>

</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Business Partners
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server">
Business Partners
</asp:Content>
