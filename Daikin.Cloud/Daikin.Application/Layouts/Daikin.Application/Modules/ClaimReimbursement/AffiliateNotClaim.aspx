<%@ Assembly Name="$SharePoint.Project.AssemblyFullName$" %>
<%@ Import Namespace="Microsoft.SharePoint.ApplicationPages" %>
<%@ Register Tagprefix="SharePoint" Namespace="Microsoft.SharePoint.WebControls" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="Utilities" Namespace="Microsoft.SharePoint.Utilities" Assembly="Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Register Tagprefix="asp" Namespace="System.Web.UI" Assembly="System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" %>
<%@ Import Namespace="Microsoft.SharePoint" %>
<%@ Assembly Name="Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" %>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AffiliateNotClaim.aspx.cs" Inherits="Daikin.Application.Layouts.Daikin.Application.Modules.ClaimReimbursement.AffiliateNotClaim" DynamicMasterPageFile="~masterurl/default.master" %>
<%@ Register Src="../../../../../_controltemplates/15/Daikin.Application/Loading.ascx" TagPrefix="uc1" TagName="Loading" %>
<%@ Register Src="../../../../../_controltemplates/15/Daikin.Application/ApprovalHistoryLog.ascx" TagPrefix="uc1" TagName="ApprovalHistoryLog" %>

<asp:Content ID="PageHead" ContentPlaceHolderID="PlaceHolderAdditionalPageHead" runat="server">
    <link type="text/css" rel="stylesheet" href="../../CSS/font-awesome/css/font-awesome.min.css"/>
    <link type="text/css" rel="stylesheet" href="../../CSS/style.css?id=<%= Guid.NewGuid().ToString() %>"/>
    <link type="text/css" rel="stylesheet" href="../../CSS/daikin.css?id=<%= Guid.NewGuid().ToString() %>"/>

    <script type="text/javascript" src="../../JS/jquery-3.3.1.min.js"></script>
    <link href="../../CSS/jquery-ui.css" rel="stylesheet" />
    <script type="text/javascript" src="../../JS/jquery-ui.min.js"></script>

    <script type="text/javascript" src="../../JS/angular.min.js"></script>
    <script type="text/javascript" src="../../JS/ng-file-upload.min.js"></script>
    <script type="text/javascript" src="../../JS/BaseLogic.js"></script>
    <script type="text/javascript" src="../../JS/Modules/ClaimReimbursement/AffiliateNotClaim.js"></script>

</asp:Content>

<asp:Content ID="Main" ContentPlaceHolderID="PlaceHolderMain" runat="server">
    <div class="container" ng-app="app" ng-controller="ctrl">
        <uc1:Loading runat="server" id="Loading" />
        <div id="appModal" class="modal" ng-style="{display: showModal}" style="display: block;">
            <div class="modal-content">
                <div class="modal-header" style="display:block !important; padding:10px">
                    <span class="close" ng-click="closeModal()">×</span>
                    <h2 style="color: white;">Select : {{ popUpModule }}</h2>
                </div>
                <div class="modal-body">
                    <div class="label-field search-input" style="padding-bottom: 10px;">
                        <div>
                            <label>Cari Berdasarkan :</label>
                            <div class="input-search">
                                <select class="select-field" ng-model="popUpSearchBy" ng-change="PopUp_SearchBy_OnChange()">
                                    <option ng-repeat="i in popUpSearchOptions">{{i.name}}</option>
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
                                    {{i.name}}
                                </th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr ng-repeat="i in PopUpData" ng-show="false">
                                <td bgcolor="{{i.colorCode}}">{{i.Vendor_Name}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Vendor_Number}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Bank_Key}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Bank_Account_No}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Bank_Account_Name}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Bank_Name}}</td>
                                <td bgcolor="{{i.colorCode}}">{{i.Partner_Bank}}</td>
                                <td style="color: blue; cursor: pointer;" ng-click="PopUp_SelectItem(i.ID)">SELECT</td>
                            </tr>
                            <tr ng-repeat="i in PopUpData">
                                <td ng-repeat="col in popUpSearchOptions">
                                    {{i[col.db_col]}}
                                </td>
                                <td style="color: blue; cursor: pointer;" ng-click="PopUp_SelectItem(i.ID)">SELECT</td>
                            </tr>
                            <tr ng-show="popUpModule == 'Material Anaplan'" ng-repeat="i in PopUpData">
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


        <%--Header--%>
        <div class="form-style-2" style="float: left">
            <label>
                <span>Form Number</span>
                <input type="text" class="input-field" disabled="disabled" ng-model="Header.Form_No" />
            </label>
            <label>
                <span>Request Date</span>
                <input type="text" class="date-range-field" ng-model="Header.Request_Date" datepicker disabled/>
            </label>
            <label>
                <span>Requester Name</span>
                <input type="text" class="input-field" ng-model="Header.Requester_Name" readonly disabled/>
            </label>
            <label>
                <span>Department</span>
                <input type="text" class="input-field" ng-model="Header.Requester_Department" readonly disabled/>
            </label>
            <label ng-hide="true">
                <span>Requester Branch</span>
                <input type="text" class="input-field" ng-model="Header.Requester_Branch" readonly disabled/>

            </label>
            <label>
                <span>Business Place</span>
                <select class="select-field" ng-model="BussPlace" ng-disabled="!EnableField"
                    ng-options="o as o.Name for o in ListBussPlace">
                </select>
            </label>
            <label>
                <span>PPJK</span>
                <input type="text" class="input-field" ng-model="Header.PPJK" readonly ng-disabled="!EnableField"/>
                <%--<i ng-show="Header.Approval_Status !== 4" style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUpDialog('PPJK', null)"></i>--%>
                <i ng-show="EnableField" style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUpDialog('PPJK', null)"></i>
            </label>
            <label ng-show="false">
                <span>Text With PIB</span>
                <input type="text" class="input-field" ng-model="TextWithPIB" readonly/>
            </label>
        </div>

        <div class="form-style-2" style="float: left">
            <label ng-show="Header.PPJK">
                <span>Account Number</span>
                <input type="text" class="input-field" ng-model="Header.Bank_Account_No" disabled/>
            </label>
            <label ng-show="Header.PPJK">
                <span>Currency</span>
                <input type="text" class="input-field" ng-model="Header.Bank_Currency" disabled/>
            </label>
            <label>
                <span>Category</span>
                <select class="select-field" ng-model="ClaimCategory" ng-disabled="!EnableField"
                    ng-options="i as i.Name for i in ListClaimCategory">
                </select>
            </label>
            <label>
                <span>PPJK Invoice Date</span>
                <input type="text" class="date-range-field" 
                    ng-model="Header.PPJK_Invoice_Date" 
                    ng-change="RefreshTextWithoutPIB()"
                    datepicker ng-disabled="!EnableField"/>
            </label>
            <label>
                <span>PPJK Invoice No</span>
                <input type="text" class="input-field" 
                    ng-model="Header.PPJK_Invoice_No" 
                    ng-blur="RefreshTextWithoutPIB()"
                    ng-disabled="!EnableField"/>
            </label>
            <label>
                <span>Expense Type</span>
                <select class="select-field" ng-model="ExpenseType" ng-disabled="!EnableField"
                    ng-options="i as i['Expense Type'] for i in ListExpenseType"
                    ng-change="RefreshTextWithoutPIB()">
                </select>
            </label>
            <label>
                <span>PIB</span>
                <input type="radio" name="IsPIB" ng-model="Header.PIB" value="Yes" ng-change="OnChangeIsPIB()" ng-disabled="!EnableField"/> Yes
                <input type="radio" name="IsPIB" ng-model="Header.PIB" value="No" ng-change="OnChangeIsPIB()" ng-disabled="!EnableField"/> No
            </label>
            <label>
                <span>BPN Paid By</span>
                <select class="select-field" ng-model="BPNPaidBy" ng-disabled="!PaidByEnabled"
                    ng-options="i as i.Display for i in ListBPNPaidBy" ng-change="OnChangeBPNPaidBy()">
                </select>
            </label>
            <label ng-show="BPNPaidBy.Value === 'Daikin' && Header.PIB === 'Yes'">
                <span>PIB Number</span>
                <input type="text" class="input-field" 
                    ng-model="Header.PIB_Number" 
                    ng-blur="RefreshTextWithPIB()"
                    ng-disabled="!EnableField"
                    />
            </label>
            <label ng-show="false">
                <span>Text Without PIB</span>
                <input type="text" class="input-field" ng-model="TextWithoutPIB" readonly/>
            </label>
            <label ng-show="false">
                <span>Texting</span>
                <input type="text" class="input-field" ng-model="Texting" readonly/>
            </label>
        </div>
        <%--End Header--%>

        <div style="clear: both;"></div>

        <%--Details--%>
        <div class="form-style-2" style="float: none; width: auto;">
            <label ng-show="Header.PIB === 'Yes'">
                <span>Additional Expense</span>
                <input type="radio" name="IsAddMoreDetails" ng-model="AddMoreDetails" value="Yes" ng-change="OnChangeAddMoreDetails()" ng-disabled="!EnableField"/> Yes
                <input type="radio" name="IsAddMoreDetails" ng-model="AddMoreDetails" value="No" ng-change="OnChangeAddMoreDetails()" ng-disabled="!EnableField"/> No
            </label>
            <div style="overflow-x:auto;">
                <table class="table2" ng-style="{'width':MaxContent}">
                    <thead class="table-primary">
                        <tr>
                            <th style="width:60px;">No</th>
                            <th>Doc Date</th>
                            <th>Customer</th>
                            <th>Customer No.</th>
                            <th>GL Account</th>
                            <th>Material Anaplan</th>
                            <th>Supplier</th>
                            <th>Supllier No.</th>
                            <th>Base Amount</th>
                            <th>VAT Code</th>
                            <th>VAT Amount</th>
                            <th>Tax Invoice Number</th>
                            <th>Text</th>
                            <th>WHT Type</th>
                            <th>WHT Amount</th>
                            <th>Total Amount</th>
                            <th ng-show="Header.Approval_Status === 0">Action</th>
                        </tr>   
                    </thead>
                    <tbody>
                        <tr ng-repeat="detail in Details | filter:rowFilter">
                            <td style="text-align:center;">{{$index + 1}}</td>
                            <td style="text-align:center;">
                                <input type="text" class="date-range-field" 
                                    ng-model="detail.Document_Date" 
                                    datepicker ng-disabled="!detail.EnableDetailDate"
                                    ng-change="UpdateDetailsDocumentDate(detail)"/>
<%--                                <input type="text" class="date-range-field" 
                                    ng-model="detail.Document_Date" 
                                    datepicker ng-disabled="!(Header.Approval_Status === 0 && $index === 0)"
                                    ng-change="UpdateDetailsDocumentDate(detail)"/>--%>
                            </td>
                            <td style="text-align:center;">{{detail.Customer_Name}}</td>
                            <td style="text-align:center;">{{detail.Customer_No}}</td>
                            <td style="text-align:center;">{{detail.GL_Display}}</td>
                            <td style="text-align:center;" ng-show="detail.ddlMaterial.length <= 0">{{detail.Material}}</td>
                            <td style="text-align:center;" ng-show="detail.ddlMaterial.length">
                                <select ng-model="detail.Material" ng-change="OnChangeDDLMaterials($index)" ng-disabled="!detail.Enabled">
                                    <option ng-repeat="i in detail.ddlMaterial" value="{{i.Material_Code}}">
                                        {{i.Material_Code}}
                                    </option>
                                </select>
                            </td>
                            <td style="text-align:center;" ng-show="!detail.Is_Extra">{{detail.Vendor_Name}}</td>
                            <td style="text-align:center;" ng-show="detail.Is_Extra">
                                <input style="text-align:center;" type="text" ng-model="detail.Vendor_Name" readonly ng-disabled="!detail.Enabled" />
                                <i ng-show="EnableField" style="padding: 10px; cursor: pointer;" class="fa fa-search" ng-click="PopUpDialog('Vendor Detail', $index)"></i>
                            </td>
                            <td style="text-align:center;">{{detail.Vendor_Number}}</td>
                            <td style="text-align:center;">
                                <input type="text" ng-model="detail.Tax_Base" 
                                    onkeypress="OnlyNumberAlsoDecimals(event)" 
                                    ng-blur="OnChangeDDLVAT(detail, true)" 
                                    ng-disabled="!detail.Enabled"/>
                            </td>
                            <td style="text-align:center;" ng-show="!detail.Is_Extra">{{detail.Tax_Code}}</td>
                            <td style="text-align:center;" ng-show="detail.Is_Extra">
                                <select ng-model="detail.Tax_Code" ng-change="OnChangeDDLVAT(detail, true)" ng-disabled="!detail.Enabled">
                                    <option ng-repeat="i in detail.ddlVAT" value="{{i.Title}}">
                                        {{i.Title}}
                                    </option>
                                </select>
                            </td>
                            <td style="text-align:center;">{{detail.VAT_Amount}}</td>
                            <%--<td style="text-align:center;" ng-show="detail.Tax_Code === 'I0'" >{{detail.Tax_Invoice_Number}}</td>--%>
                            <td style="text-align:center;">
                                <input ng-show="detail.Tax_Code !== 'I0' && detail.GL !== '1492000020'" type="text" ng-model="detail.Tax_Invoice_Number" ng-disabled="!detail.Enabled"/>
                                <span ng-show="detail.Tax_Code === 'I0'">{{detail.Tax_Invoice_Number}}</span>
                                <span ng-show="detail.Tax_Code === 'I3' && detail.GL === '1492000020'">{{detail.Tax_Invoice_Number}}</span>
                            </td>
                            <td style="text-align:center;">{{detail.Texting}}</td>
                            <td style="text-align:center;" ng-show="!detail.Is_Extra">{{detail.WHT_Type}}</td>
                            <td style="text-align:center;" ng-show="detail.Is_Extra">
                                <select ng-model="detail.WHT_Type" ng-change="OnChangeDDLVAT(detail, true)" ng-disabled="!(IsCurrentApprover && IsTaxVerifier)">
                                    <option ng-repeat="i in detail.ddlWHT" value="{{i.Title}}">
                                        {{i.Type}}
                                    </option>
                                </select>
                            </td>
                            <td style="text-align:center;">{{detail.WHT_Amount}}</td>
                            <td style="text-align:center;">{{detail.Total_Amount}}</td>
                            <td ng-show="Header.Approval_Status === 0">
<%--                                <button type='button' 
                                    ng-show="detail.Is_Extra && (Enabled)" 
                                    ng-click='DeleteRow($index);'> 
                                    <i class="fa fa-trash"></i>

                                </button>--%>
                                <button type='button' 
                                    ng-show="detail.Is_Extra && (Enabled) && $index > 4" 
                                    ng-click='DeleteRow($index);'> 
                                    <i class="fa fa-trash"></i>
                                </button>
                            </td>
                        </tr>
                    </tbody>
                    <tfoot>
                        <tr ng-show="canInsert">
                            <td style="text-align:center;padding: 8px;">
                                <button type='button' title="Add New Row" ng-click="AddDetail()" ng-disabled="!EnableField">
                                     <i class="fa fa-plus"></i>
                                </button>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="16" style="text-align:right;">Total Tax Base Amount: {{ Header.Total_Tax_Base | number }}</td>
                        </tr>
                        <tr>
                            <td colspan="16" style="text-align:right;">Total WHT Amount: {{ Header.Total_WHT_Amount | number }}</td>
                        </tr>
                        <tr>
                            <td colspan="16" style="text-align:right;">Total VAT Amount: {{ Header.Total_VAT_Amount | number }}</td>
                        </tr>
                        <tr>
                            <td colspan="16" style="text-align:right;">Grand Total: {{ Header.Grand_Total | number }}</td>
                        </tr>
                    </tfoot>
                </table>
            </div>

            <table class="table2" style="margin-top: 20px;" ng-show="IsFinanceVerifier || Header.Approval_Status == 7">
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
                            <input type="checkbox" ng-model="i.Outcome" ng-disabled="!IsFinanceVerifier"/>
                        </td>
                        <td>
                            <input type="text" ng-model="i.Reason_Rejection" ng-disabled="i.Outcome" style="min-width: 95%" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End Details--%>

        <%--Mandatory Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" ng-show="true" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th colspan="2" width="80%">Mandatory Attachments</th>  
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody> 
                    <tr ng-repeat="mattc in MandatoryAttachments">
                        <td ng-show="mattc.Show">{{mattc.Document_Title}}</td>
                        <td ng-show="mattc.Show">
                            <input ng-show="!(mattc.Attachment_FileName)" type="file" ngf-select="SelectFile($files, mattc)" ng-disabled="!Enabled"/>
                            <a ng-show="(mattc.File_Url)" target="_blank" ng-href="{{mattc.File_Url}}">{{mattc.Attachment_FileName}}</a>
                        </td>
                        <td ng-show="mattc.Show" style="text-align: center">
                            <button type='button' ng-click='DeleteAttachment($index, mattc);' title="Delete Attachment" ng-disabled="!Enabled"><i class="fa fa-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End Mandatory Attachment--%>

        <%--Optional Attachment--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th colspan="2" width="80%">Optional Attachments</th>
                        <th ng-show="true">Action</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="mattc in OptionalAttachments">
                        <td>{{mattc.Document_Title}}</td>
                        <td>
                            <input ng-show="!(mattc.Attachment_FileName)" type="file" ngf-select="SelectFile($files, mattc)" ng-disabled="!Enabled"/>
                            <a ng-show="(mattc.File_Url)" target="_blank" ng-href="{{mattc.File_Url}}">{{mattc.Attachment_FileName}}</a>
                        </td>
                        <td ng-show="true" style="text-align: center" >
                            <button type='button' ng-click='DeleteAttachment($index, mattc);' title="Delete Attachment" ng-disabled="!Enabled"><i class="fa fa-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End Optional Attachment--%>



        <div class="form-style-2" ng-show="IsDocumentReceiver || Header.Approval_Status == 7">
            <label>
                <span>Physical Document Received</span>
                <input type="checkbox" ng-disabled="!(IsDocumentReceiver && IsCurrentApprover)" ng-model="IsDocumentReceived" />
            </label>
        </div>

        <div class="form-style-2" ng-show="Header.Approval_Status === 4 && IsCurrentApprover">
            <label>
                <span>Comments</span>
                <textarea ng-model="Comment" class="textarea-field" rows="5"></textarea>
            </label>
        </div>
        <div class="form-style-2" ng-show="Header.Approval_Status === 4 && IsCurrentApprover">
            <label>
                <input type="radio" name="SApproval"  ng-model="Outcome" value="1" /> Approve
                <input type="radio" name="SApproval"  ng-model="Outcome" value="2" /> Reject
                <input type="radio" name="SApproval"  ng-model="Outcome" value="3" /> Revise
            </label>
        </div>
        <div class="form-style-2">
            <input type="button" value="Submit" ng-click="Submit()" ng-show="IsRequestor && [0, 5].indexOf(Header.Approval_Status) >= 0"/>
            <input type="button" value="Submit" ng-click="Approval()" ng-show="IsCurrentApprover && Header.Approval_Status === 4"/>
            <input type="button" value="Close" ng-click="Close()" ng-show="IsRequestor"/>
            <input type="button" value="Close" ng-click="CloseApproval()" ng-show="IsCurrentApprover"/>
        </div>


        <%--History log--%>
        <div class="form-style-2" style="float: none;width: 40%;">
            <table class="table2" ng-show="HistoryLog.length" style="margin-top:10px;">
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Role</th>
                        <th>Action</th>
                        <th>Comment</th>
                        <th>Action Date</th>
                    </tr>
                </thead>
                <tbody>
                    <tr ng-repeat="log in HistoryLog">
                        <td>{{log.Personal_Name}}</td>
                        <td>{{log.Position}}</td>
                        <td>{{log.Action_Name}}</td>
                        <td>{{log.Comments}}</td>
                        <td>{{log.Action_Date}}</td>
                    </tr>
                </tbody>
            </table>
        </div>
        <%--End history log--%>
    </div>
    

    





</asp:Content>

<asp:Content ID="PageTitle" ContentPlaceHolderID="PlaceHolderPageTitle" runat="server">
Affiliate Not Claim
</asp:Content>

<asp:Content ID="PageTitleInTitleArea" ContentPlaceHolderID="PlaceHolderPageTitleInTitleArea" runat="server" >
Affiliate Not Claim
</asp:Content>
