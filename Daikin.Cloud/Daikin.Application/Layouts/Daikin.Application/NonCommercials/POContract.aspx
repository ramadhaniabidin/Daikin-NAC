<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="POContract.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.NonCommercials.POContract" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>
<%@ Register Src="../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" TagPrefix="uc1" TagName="ApprovalHistoryLog"%>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link rel="Stylesheet" href="../CSS/jquery-ui.css"/>
    <link rel="Stylesheet" href="../CSS/style.css"/>
    <link rel="Stylesheet" href="../CSS/daikin.css"/>
    <link rel="Stylesheet" href="../CSS/font-awesome/css/font-awesome.min.css"/>

    <script type="text/javascript" src="../JS/jquery-3.3.1.min.js"></script>
    <script type="text/javascript" src="../JS/jquery-ui.min.js"></script>
    <script type="text/javascript" src="../JS/angular.min.js"></script>
    <script type="text/javascript" src="../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../JS/Pager.js"></script>
    <script type="text/javascript" src="../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../JS/NonCommercials/POContract.js"></script>
</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
        <uc1:Loading runat="server" id="Loading" />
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
                            <tr ng-repeat="i in PopUpData">
                                <td ng-repeat="opt in popUpSearchOptions">
                                    {{i[opt.Text]}}
                                </td>
                                <td style="color: blue; cursor: pointer;" ng-click="PopUp_SelectItem(i.ID)">SELECT</td>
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
                <span>PO No</span>
                <input type="text" ng-model="Header.Form_No" class="input-field" ng-disabled="true"/>
            </label>
            <label>
                <span>Request Date</span>
                <input type="text" class="date-range-field" ng-model="Header.Created_Date" datepicker ng-disabled="true" readonly="readonly"/>
            </label>
            <label for="requesterName">
                <span>Requestor Name</span>
                <input type="text" name="requesterName" class="input-field" ng-model="Header.Requester_Name" ng-disabled="true" />
            </label>
        </div>
        <div class="form-style-2" style="float: left;">
            <label for="procurementDepartment">
                <span style="width:160px;">Procurement Department</span>
                <input type="text" ng-show='!IsDepartment' ng-model="Header.Procurement_Department" class="input-field" ng-disabled="true"/> 
                <select class="select-field" id="procurementDepartment" ng-show='IsDepartment' ng-disabled="IsUserPOCreated && Header.ID > 0 && Header.Approval_Status != '8'" ng-model="ProcurementDepartment" ng-options="o as o.Name for o in ProcurementDepartments" ng-change="POWithContractProcurementDepartmentOnChange();" ></select>
            </label>
            <label for="marketingCategory" ng-show="['Marketing Trade','Marketing Digital'].indexOf(Header.Procurement_Department) >= 0">
                <span style="width:160px;">Marketing Category</span>
                <select class="select-field" id="marketingCategory" 
                    ng-model="MarketingCategory" 
                    ng-options="o as o.Name for o in MarketingCategories" 
                    ng-change="POWithContractGetMarketingCategoryChange();"
                    ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'">
                </select>
            </label>
            <label for="vendorName">
                <span style="width:160px;">Vendor Name</span>
                <select class="select-field" id="vendorName" ng-model="Vendor" ng-disabled="VendorIsDisabled && Header.ID > 0 && Header.Approval_Status != '8'" ng-options="o as o.Name for o in Vendors" ng-change="POWithContractGetBranches();"></select>
            </label>
            <label for="branch">
                <span style="width:160px;">Branch</span>
                <select class="select-field" id="branch" ng-model="Branch" ng-disabled="BranchIsDisabled && Header.ID > 0 && Header.Approval_Status != '8'" ng-options="o as o.Name for o in Branches" ng-change="POWithContractBranchChangeResetTable();" ></select>
            </label>
        </div>

        <div style="clear: both;"></div>
        <!-- <div class="form-style-2">
            <button type='button' ng-click='POWithContractGetRemarks()' ng-hide="Header.ID <%--&& ['4','5','6','7','8'].indexOf(Header.Approval_Status) >= 0--%>" ><i class="fa fa-plus"> Add Contract</i></button>
        </div> -->

        <div class="form-style-2" style="left: 0;width: auto; margin-top:2px;">
            <div style="padding-bottom: 4px; overflow-x:auto;">
                <table class="table2" ng-style="{'width':MaxContent}">
                    <thead>
                        <tr>
                            <th style="width:45px;">No</th>
                            <th style="width:105px;">Action</th>
                            <th colspan="3">Remarks Contract</th>
                            <th ng-show="InternalOrderIsShow">Internal Order</th>
                            <th colspan="2">Contract No</th>
                            <th colspan="2">CT Number</th>
                            <th>Contract Period</th>
                            <th>Create PO Period</th>
                            <th colspan="2">Attachment</th>
                        </tr>
                    </thead>
                    <tbody ng-repeat="(indexDetail , Detail) in Header.Detail track by indexDetail">
                        <tr>
                            <td style="text-align:center;">{{indexDetail + 1}}</td>
                            <td style="text-align:center;">
                                <button ng-if="Detail.Show" 
                                    title="Collapse" type="button" 
                                    ng-click="POWithContractShowHideMaterial(indexDetail);" 
                                    style="padding:8 px;min-width: 3em;"><i class="fa fa-chevron-down"></i>
                                </button>
                                <button ng-if="!Detail.Show" 
                                    title="Expand" type="button" 
                                    ng-click="POWithContractShowHideMaterial(indexDetail);" 
                                    style="padding:8 px;min-width: 3em;"><i class="fa fa-chevron-right"></i>
                                </button>
                            </td>
                            <td colspan="3" style="text-align:center;">
                                <select class="select-field" 
                                    ng-model="Detail.Remark" 
                                    ng-options="o as o.Name for o in Remarks" 
                                    ng-change="POWithContractGetContract(Detail.Remark,indexDetail)" 
                                    ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                    style="width:95%">
                                </select>
                            </td>
                            <td ng-show="InternalOrderIsShow" style="text-align:center;">{{Detail.Internal_Order_Name}}</td>
                            <td colspan="2" style="text-align:center;">{{Detail.Contract_No}}</td>
                            <td colspan="2" style="text-align:center;">{{Detail.CT_Number}}</td>
                            <td style="text-align:center;">
                                <label style="align-items: center;">
                                    <input type="text" class="date-range-field" ng-model="Detail.Period_End" ng-disabled="true" datepicker readonly="readonly"/>
    
                                    <div class="inline-input" style="float: left;">
                                        <span style="float: right; padding: 10px">To</span>
                                        <input type="text" class="date-range-field" ng-model="Detail.Period_Start" ng-disabled="true" datepicker readonly="readonly"/>
                                    </div>
                                </label>
                            </td>
                            <td style="text-align:center;">
                                <label style="align-items: center;">
                                    <input type="text" class="date-range-field" 
                                        ng-model="Detail.Create_PO_To_Period" 
                                        ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                        datepicker 
                                        readonly="readonly"/>
    
                                    <div class="inline-input" style="float: left;">
                                        <span style="float: right; padding: 10px">To</span>
                                        <input type="text" class="date-range-field" 
                                            ng-model="Detail.Create_PO_From_Period" 
                                            ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                            datepicker 
                                            readonly="readonly"/>
                                    </div>
                                </label>
                            </td>
                            <td colspan="2" style="text-align:left;">
                                <p ng-repeat="Attachment in Detail.Attachments">
                                    <a target="_blank" href="{{Attachment.Attachment_Url}}">{{Attachment.Attachment_FileName}}</a>   
                                </p>                   
                            </td>
                        </tr>
                        <tr ng-show="Detail.Show">
                            <td colspan="7" style="border:none;background-color: white;"></td>
                        </tr>
                        <tr ng-repeat="(indHeaderTable, MaterialHeaderTable) in Detail.Materials track by indHeaderTable" style="background-color: #66D3FA;" ng-show="Detail.Show">
                            <!-- <td ng-if="indHeaderTable == 0" style="border:none;background-color: white;"></td> -->
                            <td ng-if="indHeaderTable == 0" style="border:none;background-color: white;"></td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Action</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">No</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Material Number</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Material Description</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">GL</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">GL Description</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Cost Center</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">WHT</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Text</td>
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Qty</td>
                            <!-- <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Material Description</td> -->
                            <td ng-if="indHeaderTable == 0" style="color: white;text-align:center;">Contract Amount</td>
                        </tr>
                        <tr ng-repeat="(indexMaterial, Material) in Detail.Materials track by indexMaterial" ng-show="Detail.Show">
                            <!-- <td style="border:none;background-color: white;"></td> -->
                            <td style="text-align:center;border:none;background-color: white;"></td>
                            <td style="text-align:center;">
                                <button type="button" 
                                    title="Delete Contract Material" 
                                    ng-hide="Material.ID > 0 && Header.Approval_Status != '8' || Detail.Materials.length == 1"
                                    ng-click="POWithContractDeleteMaterial(indexDetail,indexMaterial);" 
                                    style="padding:8px;min-width: 3em;"><i class="fa fa-trash"></i>
                                </button>
                                <button type="button" 
                                    title="Copy Contract Material" 
                                    ng-hide="Material.ID > 0 && Header.Approval_Status != '8'"
                                    ng-click="POWithContractCopyMaterial(indexDetail,indexMaterial);" 
                                    style="padding:8px;min-width: 3em;">
                                    <i class="fa fa-files-o"></i>
                                </button>
                            </td>
                            <td style="text-align:center;">{{Material.No}}</td>
                            <td style="text-align:center;">{{Material.Material_Number}}</td>
                            <td style="text-align:center;">{{Material.Material_Name}}</td>
                            <td style="text-align:center;">{{Material.GL}}</td>
                            <td style="text-align:center;">{{Material.GL_Description}}</td>
                            <td style="text-align:center;">
<%--                                <select class="select-field" 
                                ng-model="Header.Detail[indexDetail].Materials[indexMaterial].CostCenter" 
                                ng-options="o as o.Name for o in CostCenters" 
                                ng-change="POWithContractGetCostCenter(indexDetail,indexMaterial)" 
                                ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                style="width:95%"></select>--%>

                                <input type="text" class="input-field" ng-disabled="Header.ID > 0" style="width: 80%;"
                                    ng-model="Header.Detail[indexDetail].Materials[indexMaterial].Cost_Center" readonly="readonly"/>
                                <i ng-show="Header.Approval_Status != '4' && Header.Approval_Status != '7' && Header.Approval_Status != '1' && Header.Approval_Status != '20'" style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUpDialog('Cost Center', indexDetail, indexMaterial)"></i>
                            </td>
                            <td style="text-align:center;">
                                <input type="checkbox" 
                                    ng-model="Material.WHT" 
                                    ng-click="POWithContractCheckMaterialWHT(indexDetail,indexMaterial);" 
                                    ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                />
                            </td>
                            <td>
                                <input type="text" class="input-field" 
                                    ng-model="Material.Text" 
                                    ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                style="width: 100%;"/>
                            </td>
                            <td style="text-align:center;">
                                <input type="text" 
                                    ng-model="Material.Qty" 
                                    ng-disabled="Header.ID > 0 && Header.Approval_Status != '8'"
                                    onkeypress="OnlyNumberAlsoDecimals(event);" 
                                    ng-change="POWithContractPOContractMaterialContractAmountChangeCalculate();" 
                                    min="1" class="input-field" 
                                style="text-align: right;width:95%;">
                            </td>
                            <!-- <td style="text-align:center;">{{Material.Material_Description}}</td> -->
                            <td style="text-align:center;">
                                <input type="text" 
                                    ng-model="Material.Contract_Amount" 
                                    ng-disabled="!Material.Variable_Amount || Header.ID > 0 && Header.Approval_Status != '8'" 
                                    onkeypress="OnlyNumberAlsoDecimals(event);" 
                                    ng-change="POWithContractPOContractMaterialContractAmountChangeCalculate();" 
                                    format="number" class="input-field" 
                                    style="text-align: right;width:95%;">
                            </td>
                        </tr>
                        <tr style="font-weight: bold;" ng-show="Detail.Show">
                            <td colspan="11" style="text-align:right;border:none;background-color: white;font-weight: bold;"> Sub Total</td>
                            <td style="text-align:right; padding-top: 8px;padding-right: 22px;padding-bottom: 8px;padding-left: 8px;"> {{ Detail.Grand_Total | number }}</td>
                        </tr>
                        <tr ng-show="Detail.Show">
                            <td colspan="7" style="border:none;background-color: white;"></td>
                        </tr>
                    </tbody>
                    <tfoot ng-show="Header.Grand_Total">
                        <tr style="font-weight: bold;">
                            <td colspan="{{Colspan}}" style="text-align: right;border:none;padding:8px;"> Total</td>
                            <td style="text-align:right; padding-top: 8px;padding-right: 22px;padding-bottom: 8px;padding-left: 8px;">{{Header.Grand_Total | number}}</td>
                        </tr>
                    </tfoot>
                </table>
            </div>
        </div>

        <div class="form-style-2" ng-show="!IsRequestor && IsCurrentApprover && Header.Approval_Status == '4'">
            <label>
                <span>Comments</span>
                <textarea ng-model="ntx.Comment" class="textarea-field" rows="5"></textarea>
            </label>
            <label ng-show="Header.Approval_Status == '7' || IsReceiverDocs">
                <span>Physical Document Received</span>
                <input type="checkbox" ng-disabled="!IsReceiverDocs" ng-model="IsDocumentReceived" />
            </label>

        </div>

        <div class="form-style-2" ng-show="IsRequestor && Header.Approval_Status == '5'">
            <label>
                <span>Revise Notes</span>
                <textarea ng-model="Revise_Notes" class="textarea-field" rows="5"></textarea>
            </label>
        </div>

        <div class="form-style-2" ng-show="Header.Approval_Status == '4' && IsCurrentApprover">
            <label>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="1" /> Approve
                <%--<input type="radio" name="SApproval"  ng-model="Outcome" value="3" /> Revise--%>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="2" /> Reject
            </label>
        </div>

        <div class="form-style-2" ng-show="Header.ID > 0 && Logs.length > 0">
            <uc1:ApprovalHistoryLog runat="server" id="ApprovalHistoryLog" />
        </div>

        <div class="form-style-2">
            <%--<input type="button" value="Submit" ng-click="Approval()" ng-show="!IsRequestor && IsCurrentApprover && Header.Approval_Status == '4'" />--%>
            <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status == '4'" />

            <button type='button' ng-click='POWithContractSubmit(1);' ng-hide="Header.ID > 0 && Header.Approval_Status != '8'"><i class="fa fa-save"> Submit</i></button>
            <button type='button' ng-click='POWithContractSubmit(19);' ng-hide="(Header.Approval_Status != '5')"><i class="fa fa-save"> Submit</i></button>                   <%--Submit Revise--%>
            <button type='button' ng-click='POWithContractSubmit(0);' ng-hide="Header.ID > 0 && Header.Approval_Status != '8'"><i class="fa fa-save"> Save as draft</i></button>
            <button type='button' ng-click="Close()"><i class="fa fa-times">Close</i></button>
            <%--<button type='button' ng-click="CloseApproval()" ng-hide="IsRequestor"><i class="fa fa-times">Close</i></button>--%>
        </div>

    </div>
</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
PO With Contract
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
PO With Contract
</asp:Content>
