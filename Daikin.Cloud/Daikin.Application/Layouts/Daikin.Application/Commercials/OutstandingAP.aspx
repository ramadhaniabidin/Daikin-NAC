<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OutstandingAP.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Commercials.OutstandingAP" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" TagPrefix="uc1" TagName="ApprovalHistoryLog" %>


<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link rel="Stylesheet" href="../CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>"/>
    <link rel="Stylesheet" href="../CSS/add-on-nintex.css"/>
    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script type="text/javascript" src="../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js?id=<%= Guid.NewGuid().ToString() %>"></script>
    <script type="text/javascript" src="../JS/Commercials/FOB_OutstandingAP.js?id=<%= Guid.NewGuid().ToString() %>"></script>
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
        <h2 class="form-style-2-heading">Factory Payment</h2>
        <uc1:Loading runat="server" ID="Loading" />

        <div ng-show="Val_Message.length > 0">
            <label>
                <span style="color:red;font-size:20px;">{{ Val_Message }}</span>
            </label>
        </div>

        <div class="form-style-2" style="float: left">
            <label>
                <span>Nintex No.</span>
                <input type="text" ng-model="Header.Form_No" class="input-field" disabled="disabled" />
            </label>
            <label>
                <span>Requester Name</span>
                <input type="text" ng-model="Header.Requester_Name" class="input-field" disabled="disabled" />
            </label>
            <label>
                <span>Approval Status</span>
                <input type="text" ng-model="Header.Approval_Status_Name" class="input-field" disabled="disabled" />
            </label>
        </div>

        <div class="form-style-2" style="float: left">
            <label>
                <span>Plant</span>
                <select ng-show="Header.ID <= 0" class="select-field" ng-model="Plant" ng-options="o as o.Name for o in ddlPlant" ng-change="onChangeDDLPlant()">
                </select>
                <input ng-show="Header.ID > 0" type="text" ng-model="Header.Plant_Name" class="input-field" disabled="disabled" />
            </label>

            <label>
                <span>Factory</span>
                <input type="text" ng-model="Header.Factory" class="input-field" disabled="disabled" />
            </label>

            <label>
                <span>Due On</span>
                <input type="text" ng-model="Header.Due_On" class="input-field" disabled="disabled" />
            </label>


            <label>
                <span>Currency</span>
                <select ng-show="Header.ID <= 0" class="select-field" ng-model="Curr" ng-options="o as o.Name for o in ddlCurrency" ng-change="OnChangeDDLCurr()">
                </select>
                <input ng-show="Header.ID > 0" type="text" ng-model="Header.Currency" class="input-field" disabled="disabled" />
            </label>

        </div>


        <table class="table2" style="margin-top: 10px;">
            <thead class="table-primary">
                <tr>
                    <th ng-show="Header.ID == 0 && Header.Currency !== ''">
                        <input type="checkbox" ng-click="selectAll()" ng-checked="isSelectedAll()" ng-model="checkAll" />
                    </th>
                    <th>Document No</th>
                    <th>Reference</th>
                    <th>BP</th>
                    <th>Text</th>
                    <th>Doc Date</th>
                    <th>Posting Date</th>
                    <th>Net Due Date</th>
                    <th>Amount</th>
                    <th>Currency</th>
                    <th>Amount Local Curr</th>
                    <th>Local Currency</th>
                    <th ng-show="Header.ID == 0">Attachment</th>
                    <th ng-show="Header.ID > 0">File</th>
                </tr>
            </thead>
            <tbody>
                <tr ng-repeat="i in Items">
                    <td ng-show="Header.ID == 0 && Header.Currency !== ''">
                        <input type="checkbox" ng-checked="i.check" ng-click="updateSelection(i)" />
                    </td>
                    <td>{{i.Document_No}}</td>
                    <td>{{i.Reference}}</td>
                    <td>{{i.Business_Place_Name}}</td>
                    <td>{{i.Text}}</td>
                    <td>{{i.Document_Date}}</td>
                    <td>{{i.Posting_Date}}</td>
                    <td>{{i.Net_Due_Date}}</td>
                    <td style="text-align: right;">{{i.Amount | number}}</td>
                    <td>{{i.Currency}}</td>
                    <td style="text-align: right;">{{i.Amount_In_Local_Curr | number}}</td>
                    <td>IDR</td>
                    <td ng-show="(Header.ID == 0 || Header.Approval_Status == 5) && i.File_Name.length <= 0">
                        <input type="file" ng-disabled="(!i.check) && !(Header.Approval_Status == 5)" ng-model="i.File_Name" ngf-select="SelectFile($files, i)" />
                    </td>
                    <td ng-click="RemoveAttachment(i)" ng-show="Header.ID == 0 && i.File_Name.length > 0">{{i.File_Name}}</td>
                    <td ng-show="Header.ID > 0 && i.File_Name.length > 0" style="text-align:right">
                        <a target="_blank" href="{{i.Attachment_URL}}">{{i.File_Name}}</a>
                        <a style="margin-left:10%" ng-click="RemoveAttachment(i)" ng-show="i.File_Name.length > 0 && Header.Approval_Status == 5">Remove</a>
                    </td>
                </tr>
            </tbody>
            <tfoot>
                <tr>
                    <td colspan="{{colspan}}" style="font-weight:bold; padding-left:8px; padding-top:8px; padding-bottom:8px; padding-right:12px;text-align:right;"> Total</td>
                    <td style="font-weight:bold; border: 1px solid #ddd; padding:8px; text-align:right; background-color: rgb(221,235,247)">{{Header.Grand_Total_Curr | number}}</td>
                    <td style="border: 1px solid #ddd; padding:8px; text-align:left; background-color: rgb(221,235,247)">{{Header.Currency}}</td>
                    <td style="font-weight:bold; border: 1px solid #ddd; padding:8px; text-align:right; background-color: rgb(221,235,247)">{{Header.Grand_Total | number}}</td>
                    <td style="border: 1px solid #ddd; padding:8px; text-align:left; background-color: rgb(221,235,247)"> IDR</td>
                </tr>
                <tr>
                    <td colspan="{{colspan}}" style="font-weight:bold; padding-left:8px; padding-top:8px; padding-bottom:8px; padding-right:12px;text-align:right;"> Grand Total</td>
                    <td style="font-weight:bold; border: 1px solid #ddd; padding:8px; text-align:right; padding:8px; background-color:rgb(221,235,247)">{{Header.Grand_Total_Curr | number}}</td>
                    <td style="border: 1px solid #ddd; padding:8px; text-align:left; background-color: rgb(221,235,247)">{{Header.Currency}}</td>
                    <td style="font-weight:bold; border: 1px solid #ddd; padding:8px; text-align:right; background-color:rgb(221,235,247)">{{Header.Grand_Total | number}}</td>
                    <td style="border: 1px solid #ddd; padding:8px; text-align:left; background-color: rgb(221,235,247)"> IDR</td>
                </tr>
            </tfoot>
        </table>

        <div class="Pager" style="margin-top: 5px !important; margin-bottom: 10px;">
        </div>

        <!-- #region Attachment -->
        <label>OA Summary Attachment</label>
        <input type="file" ngf-select="SelectFileOA($files)" ng-show="Header.OA_Summary_Attachment == ''" />
        <table class="table2" style="margin-top: 10px" ng-show="Header.OA_Summary_FileName.length > 0">
            <thead>
                <tr>
                    <th>File Name</th>
                    <th></th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                        <a target="_blank" href="{{Header.OA_Summary_Attachment}}">{{Header.OA_Summary_FileName}}</a>
                    </td>
                    <td>
                        <img style="height: 20px; cursor: pointer;" src="../Assets/delete.png" ng-click="RemoveOA()" />
                    </td>
                </tr>
            </tbody>
        </table>
        <!-- #endregion -->

        <div class="form-style-2" ng-show="false">
            <table class="table2">
                <thead>
                    <tr>
                        <th>Currency</th>
                        <th>Total</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="o in DistinctItemSelected">
                        <td>{{o}}
                        </td>
                        <td>{{sumByCurrency(o) | number:2}}
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="form-style-2" ng-show="Header.Pending_Approver_Role_ID == '24' || Header.Approval_Status == '7'">
            <table class="table2" style="margin-top: 20px;">
                <thead>
                    <tr>
                        <th>Remark</th>
                        <th>OK</th>
                        <th>Reason OFF Rejection</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="i in Remarks">
                        <td>{{i.Remarks}}</td>
                        <td>
                            <input type="checkbox" ng-model="i.Outcome" ng-disabled="IsRequestor || Header.Pending_Approver_Role_ID !== '24'" ng-blur="UpdateLogRemarks(i)" />
                        </td>
                        <td ng-show="IsRequestor || Header.Approval_Status == '7'">{{i.Reason}}
                        </td>
                        <td ng-show="!IsRequestor && Header.Approval_Status == '4'">
                            <input type="text" ng-model="i.Reason" style="min-width: 95%" ng-disabled="i.Outcome || Header.Pending_Approver_Role_ID !== '24'" ng-blur="UpdateLogRemarks(i)" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="form-style-2" ng-show="IsCurrentApprover && Header.Approval_Status == '4'">
            <label>
                <span>Comments</span>
                <textarea ng-model="ntx.Comment" class="textarea-field" rows="5"></textarea>
            </label>
            <label ng-show="Header.Document_Received == '1' || IsReceiverDocs">
                <span>Physical Document Received</span>
                <input type="checkbox" ng-disabled="!IsReceiverDocs" ng-model="IsDocumentReceived" />
            </label>

        </div>

        <div class="form-style-2" ng-show="IsCurrentApprover && Header.Approval_Status == '4'">
            <label>
                <input type="radio" name="SApproval" ng-model="Outcome" value="1" />
                Approve
                <input type="radio" name="SApproval" ng-model="Outcome" value="2" />
                Reject
            </label>
        </div>

        <div class="form-style-2" ng-show="Header.ID > 0">
            <uc1:ApprovalHistoryLog runat="server" id="ApprovalHistoryLog" />
        </div>

        <div class="form-style-2">
            <input type="button" value="Submit" ng-click="Submit(4)" ng-show="(IsRequestor && (Header.Approval_Status == '5' || Header.ID == 0)) && Val_Message.length <= 0" />
            <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status == '4'" />
            <input type="button" value="Export to Excel" class="excel" ng-show="Header.Approval_Status == '7'" ng-click="Excel()" />
            <input type="button" value="Close" ng-click="Close()" />
        </div>

    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Factory Payment
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Factory Payment
</asp:Content>
