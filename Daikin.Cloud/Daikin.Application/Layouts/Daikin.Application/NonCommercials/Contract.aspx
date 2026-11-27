<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Contract.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.NonCommercials.Contract" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" TagPrefix="uc1" TagName="ApprovalHistoryLog"%>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link rel="Stylesheet" type="text/css" href="../CSS/jquery-ui.css"/>
    <link rel="Stylesheet" type="text/css" href="../CSS/style.css"/>
    <link rel="Stylesheet" type="text/css" href="../CSS/daikin.css"/>
    <link rel="Stylesheet" href="../CSS/font-awesome/css/font-awesome.min.css"/>

    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>

    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../JS/NonCommercials/Contract.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
        <uc1:Loading runat="server" ID="Loading" />
        <div id="appModal" class="modal" ng-style="{display: showModal}">
            <div class="modal-content">
                <div class="modal-header">
                    <span class="close" ng-click="CloseDialog()">&times;</span>
                    <h2 style="color: white;">Select : {{ popUpModule }}</h2>
                </div>
                <div class="modal-body">
                    <div class="label-field search-input" style="padding-bottom: 10px;">
                        <div>
                            <label>Cari Berdasarkan :</label>
                            <div class="input-search">
                                <select class="select-field" ng-model="popUpSearchBy" ng-change="PopUp_SearchBy_OnChange()">
                                    <option ng-repeat="i in popUpSearchOptions">{{i.Text}}</option>
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class="label-field search-input" style="padding-bottom: 10px;">
                        <div>
                            <label>Masukkan Kata Kunci Pencarian :</label>
                            <div class="input-search">
                                <input type="text" class="input-field" ng-model="popUpSearchKeyword" ng-keypress="PopUp_SearchHelper($event)"/>
                                <i style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUp_Search()"></i>
                            </div>
                        </div>
                    </div>
                    <table class="table">
                        <thead class="table-primary" style="font-size: 12px;">
                            <tr>
                                <th ng-repeat="i in popUpSearchOptions">
                                    {{i.Text}}
                                </th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr ng-show="popUpModule == 'Vendor'" ng-repeat="i in PopUpData">
                                <td bgcolor="{{i.colorCode}}">{{i.Code}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Name}}</td>
                                <%--<td bgcolor="{{i.colorCode}}">{{i.Type}}</td>--%>
                                <td style="color: blue; cursor: pointer;" ng-click="PopUp_SelectItem(i.ID)">SELECT</td>
                            </tr>
                            <tr ng-show="popUpModule == 'Material Anaplan'" ng-repeat="i in PopUpData">
                                <td ng-repeat="opt in popUpSearchOptions">
                                    {{i[opt.Text]}}
                                </td>
                                <td style="color: blue; cursor: pointer;" ng-click="PopUp_SelectItem(i.ID)">SELECT</td>
                                <%--<td ng-show="popUpModule == 'Material Anaplan'" style="color: blue; cursor: pointer;" ng-click="PopUp_SelectItem_Details(i.ID)">SELECT</td>--%>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div style="text-align: center; margin-bottom: 20px; margin-top: 20px; justify-content: center;">
                    <button class="btn-paging" style="cursor: pointer;" ng-click="PopUp_Prev()">Previous</button>
                    <span style="padding-left: 10px;" id="info-paging_items">Page : {{popUpCurrPageIndex}} of {{popUpTotalPageCount}} | {{popUpTotalRecords}} Result(s)</span>
                    <button class="btn-paging" style="cursor: pointer;" ng-click="PopUp_Next()">Next</button>​​
                </div>
                <div class="modal-footer">
                </div>
            </div>
        </div>

        <div class="form-style-2" style="float: left;">
            <label>
                <span style="width:160px;">Form No</span>
                <input type="text" class="input-field" ng-model="ContractHeader.Form_No" ng-disabled="true"/>
            </label>

            <label>
                <span style="width:160px;">Status</span>
                <input type="text" class="input-field" ng-model="ContractHeader.Contract_Status_Name" ng-disabled="true"/>
            </label>

            <label>
                <span style="width:160px;">Request Date</span>
                <input type="text" class="date-range-field" ng-model="ContractHeader.Request_Date" datepicker ng-disabled="true"/>
            </label>

            <label>
                <span style="width:160px;">Requestor Name</span>
                <input type="text" ng-model="ContractHeader.Requester_Name" class="input-field" ng-disabled="true"/>
            </label>

            <label>
                <span style="width:160px;">Requestor Department</span>
                <input type="text" ng-model="ContractHeader.Requester_Department" class="input-field" ng-disabled="true"/>
            </label>

            <label>
                <span style="width:160px;">Procurement Department</span>
                 <input type="text" ng-show='!IsDepartment' ng-model="ContractHeader.Procurement_Department" class="input-field" ng-disabled="true"/> 
                <select class="select-field" ng-show='IsDepartment' ng-model="ProcDeptType" ng-change="contractProcurementDepartmentOnChange();" ng-disabled="ContractHeader.IsDisabled" ng-options="o as o.Name for o in ProcDeptTypes"></select>
            </label>

            <label ng-show="['Marketing Trade','Marketing Digital'].indexOf(ContractHeader.Procurement_Department) >= 0">
                <span style="width:160px;">Internal Order</span>
                <input type="text" ng-show="!IsDepartment" ng-model="ContractHeader.Internal_Order_Name" class="input-field" ng-disabled="true"/> 
                <select class="select-field" ng-model="InternalOrder" ng-change="ContractInternalOrderOnChange();" ng-show="IsDepartment" ng-disabled="ContractHeader.IsDisabled" ng-options="o as o.Name for o in InternalOrders"></select>
            </label>
        </div>

        <div class="form-style-2" style="float: left;">
            <label>
                <span>Contract No</span>
                <input type="text" ng-model="ContractHeader.Contract_No" class="input-field" ng-disabled="ContractHeader.IsDisabled"/>
            </label>

            <label>
                <span>Vendor Name</span>
                <%--<select class="select-field" ng-change="contractVendorOnChange();" ng-disabled="ContractHeader.IsDisabled" ng-model="VendorNonCommercials" ng-options="o as o.Name for o in ddlVendorNonCommercials"></select>--%>
                <input type="text" ng-model="VendorNonCommercials.Name" class="input-field" readonly="readonly" ng-disabled="ContractHeader.ID > 0"/>
                <i ng-show="ContractHeader.Approval_Status != '4'" style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUpDialog('Vendor', null)"></i>
            </label>

            <label>
                <span>Contract Type</span>
                <input type="text" ng-show='!IsContractTypes' ng-model="ContractHeader.Branch" class="input-field" ng-disabled="true"/> 
                <select class="select-field" ng-show='IsContractTypes' ng-change="contractContractTypeOnChange();" ng-disabled="ContractHeader.IsDisabled" ng-model="MasterContractType" ng-options="o as o.Name for o in ddlMasterContractTypes"></select>
            </label>

            <label>
                <span>Contract Period</span>
                <input type="text" class="date-range-field" ng-disabled="ContractHeader.IsDisabled" ng-model="ContractHeader.Period_End" datepicker readonly="readonly"/>

                <div class="inline-input" style="float: left;">
                    <span style="float: right; padding: 10px">To</span>
                    <input type="text" class="date-range-field" ng-disabled="ContractHeader.IsDisabled" ng-model="ContractHeader.Period_Start" datepicker readonly="readonly"/>
                </div>
            </label>

            <label>
                <span>Branch</span>
                <input type="text" ng-show='!IsBranch' ng-model="ContractHeader.Branch" class="input-field" ng-disabled="true"/> 
                <select class="select-field" ng-show='IsBranch' ng-disabled="ContractHeader.IsDisabled" ng-change="contractBranchOnChange();" ng-model="Branch" ng-options="o as o.Name for o in ddlBranches"></select>
            </label>

            <label>
                <span>Remarks</span>
                <input type="text" ng-disabled="ContractHeader.IsDisabled" ng-model="ContractHeader.Remarks" class="input-field" />
            </label>
        </div>

        <div style="clear: both;"></div>

        <div class="form-style-2" style="float: none;width: 40%;">
            <div ng-show="ContractHeader.IsShow && ContractHeader.ID == 0">
                <input type='file' multiple ng-file='uploadFiles'>
                <button type='button' ng-click='contractUploadingFile()' title="Add Attachment"> <i class="fa fa-plus"></i> Add</button>
            </div>

            <table class="table2" ng-show="ContractAttachments.length > 0" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th width="80%">Attachment</th>
                        <th ng-show="ContractHeader.IsShow">Action</th>
                    </tr>
                </thead>

                <tbody>
                    <tr ng-repeat="value in ContractAttachments">
                        <td><a target="_blank" ng-href="/Commercials/{{value.Attachment_FileName}}">{{value.Attachment_FileName}}</a></td>
                        <td ng-show="ContractHeader.IsShow" style="text-align: center">
                            <button type='button' ng-click='contractDeletingFile($index);' title="Delete Attachment" ng-show="ContractHeader.IsShow" ng-disabled="ContractHeader.ID > 0"><i class="fa fa-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="form-style-2" style="left: 0;width: auto;">
            <table class="table2" style="margin-top: 10px;">
                <thead class="table-primary">
                    <tr>
                        <th style="width:60px;">No</th>
                        <th>Material</th>
                        <!-- <th>Material Description</th> -->
                        <th style="width:200px;">Contract Amount</th>
                        <th style="width:110px;">Variable Amount</th>
                        <th style="width:120px;" ng-show="ContractHeader.IsShow">Action</th>
                    </tr>
                </thead>

                <tbody>
                    <tr ng-repeat="value in ContractDetails">
                        <td style="text-align:center;">{{value.No}}</td>
                        <td style="text-align:center;">
                            <!-- <%--<input type="text" ng-model="value.Material_Number" ng-blur="onBlurMaterialNo($index,value)" class="input-field" style="width:95%;height:95%" >--%> -->
<%--                           
                                <select class="select-field" 
                                ng-disabled="ContractHeader.IsDisabled" 
                                ng-model="value.Material" 
                                ng-change="contractContractDetailMaterialNoOnChange($index,value)" 
                                style="width: 95%;"
                                ng-options="o as o.Name for o in MaterialAnaplans">
                            </select>--%>


                            <input style="width: 90%;" type="text" class="input-field" ng-model="value.Material.Name" readonly="readonly" ng-disabled="ContractHeader.ID > 0"/> 
                            <i ng-show="ContractHeader.Approval_Status != '4'" style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUpDialog('Material Anaplan', $index)"></i>
                        </td>
                        <!-- <td style="text-align:center;"><input type="text" ng-disabled="ContractHeader.IsDisabled" ng-model="value.Material_Description" ng-blur="contractContractDetailMaterialDescriptionOnBlur($index,value)" class="input-field" style="width:95%;" /></td> -->
                        <td style="text-align:center;">
                            <input type="text" 
                                onkeypress="OnlyNumberAlsoDecimals(event);"     
                                ng-disabled="ContractHeader.IsDisabled" 
                                ng-model="value.Contract_Amount" 
                                ng-change="contractContractDetailMaterialAmountOnBlur($index,value)" 
                                class="input-field" 
                                style="text-align: right; width: 95%;"
                                format="number"
                            />
                        </td>
                        <td style="text-align:center;">
                            <input type="checkbox" 
                                ng-disabled="ContractHeader.IsDisabled" 
                                ng-model="value.Variable_Amount" 
                                ng-click="contractContractDetailVariableAmountOnCheck($index,value)" 
                            />
                        </td>
                        <td style="text-align:center" ng-show="ContractHeader.IsShow">
                            <button type='button' ng-show="$index != 0 && Header.Approval_Status != '4'" ng-disabled="ContractHeader.ID > 0" title="Delete Row {{value.No}}" ng-click='ContractContractDetailOnDelete($index);'> <i class="fa fa-trash"></i></button>
                        </td>
                    </tr>
                </tbody>

                <tfoot>
                    <tr>
                        <td colspan="2" style="text-align:right; padding: 8px;">Total</td>
                        <td style="text-align:right; border: 1px solid #ddd; padding-top: 8px;padding-right: 20px;padding-bottom: 8px;padding-left: 8px;">
                            {{ ContractHeader.Grand_Total | number:0}}
                        </td>
                        <td></td>
                        <td ng-show="ContractHeader.IsShow" style="text-align:center;padding: 8px;">
                            <button type='button' title="Add New Row" ng-click='contractAddContractDetail()' ng-disabled="ContractHeader.ID > 0" title="Add Material"> <i class="fa fa-plus"></i> Add New Row</button>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>

        <div class="form-style-2" ng-show="!IsRequestor && IsCurrentApprover && ContractHeader.Approval_Status == '4'">
            <label>
                <span>Comments</span>
                <textarea ng-model="ntx.Comment" class="textarea-field" rows="5"></textarea>
            </label>
            <label ng-show="ContractHeader.Approval_Status == '7' || IsReceiverDocs">
                <span>Physical Document Received</span>
                <input type="checkbox" ng-disabled="!IsReceiverDocs" ng-model="IsDocumentReceived" />
            </label>
        </div>

        <div class="form-style-2" ng-show="!IsRequestor && IsCurrentApprover && ContractHeader.Approval_Status == '4'">
            <label>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="1" /> Approve
                <input type="radio" name="SApproval"  ng-model="Outcome" value="2" /> Reject
            </label>
        </div>

        <div class="form-style-2" ng-show="ContractHeader.ID > 0 && Logs.length > 0">
            <uc1:ApprovalHistoryLog runat="server" id="ApprovalHistoryLog" />
        </div>

        <div class="form-style-2" style="margin-top: 20px;">
            <input type="button" value="Submit" ng-click="ContractApprovalSubmit()" ng-show="!IsRequestor && IsCurrentApprover && ContractHeader.Approval_Status == '4'" />

            <button type='button' ng-click='contractSubmitCheck();' ng-show="ContractHeader.ID == 0"> <i class="fa fa-save"> Submit</i></button>
            <button type='button' ng-click='contractClose();'> <i class="fa fa-times"> Close</i></button>
        </div>


    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Contract
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Contract
</asp:Content>
