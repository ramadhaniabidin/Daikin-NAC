NWF.FormFiller.Events.RegisterAfterReady(function () {
    $('.btnApproval input[type="radio"]').prop('checked', false);
    NWF$('#' + Comment).val("");
    getApprovalLog();
});

NWF.FormFiller.Events.RegisterRepeaterRowAdded(function () {
    NWF$('#' + Comment).val("");
    $('.btnApproval input[type="radio"]').prop('checked', false);
    getApprovalLog();
});


function validateRepeatingSectionDropDowns() {
    var currApprover_Role = NWF$("#" + cvApproverRole).val();
    if (currApprover_Role == "Tax Verifier - Subcon") {
        var isValid = NWF$("#" + cvWHTValid).val();
        return isValid;
    }
    else {
        return "true";
    }
};

function ApprovalAction(approvalValue, ListName, ListItemID) {
    var wht_valid = validateRepeatingSectionDropDowns();
    console.log(wht_valid);
    if (wht_valid == "true") {
        param = {
            approvalValue: approvalValue,
            ListName: ListName,
            ListItemID: ListItemID,
            comments: NWF$('#' + Comment).val(),
            approverRole: NWF$("#" + cvApproverRole).val()
        };

        console.log('Save & Submit Triggered.');

        console.log('PARAM', param)
        try {
            jQuery.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: "/_layouts/15/Daikin.Application/WebServices/NACWebService.asmx/POSubconApprovalAction",
                data: JSON.stringify(param),
                dataType: "json",
                async: true,
                success: function (response) {
                    console.log(response);
                    console.log('Your Response have been recorded!');
                },
                error: function (xhr) {
                    console.log('Error: ' + xhr.responseText)
                    alert(xhr.responseText);
                }
            })
        }
        catch (ex) {
            alert(ex.message)
        }
    }
};

function PopulateRsRemarks() {
    var data = [
        { Title: 'Purchase Order' },
        { Title: 'Invoice Asli dan Benar' },
        { Title: 'Faktur pajak sesuai dengan invoice &amp; dapat dikreditkan' },
        { Title: 'DO/SVO/BAST/BAPP/Agreement (asli &amp; telah ditandatangani kedua belah pihak)' },
        { Title: 'Nominal materai cukup' },
        { Title: 'Others' }
    ];

    var alreadyExists = function (value) {
        var exists = false;
        NWF$(".rsRemarks .nf-repeater-row:not('.nf-repeater-row-hidden')").each(function () {
            var existingValue = NWF$(this).find(".remarks textarea").val();
            if (existingValue === value) {
                exists = true;
                return false; // Break the each loop
            }
        });
        return exists;
    };

    $.each(data, function (key, value) {
        if (!alreadyExists(value.Title)) {
            var currRow = NWF$(".rsRemarks .nf-repeater-row:not('.nf-repeater-row-hidden')").last();
            currRow.find(".remarks textarea").val(value.Title);
            currRow.find(".remarks textarea").prop("readonly", true);
            //currRow.find("nf-repeater-deleterow-image").css("visibility", "hidden");
            NWF$(".rsRemarks .nf-repeater-row:last").find('.nf-repeater-deleterow-image').css("visibility", "hidden");
            NWF$(".rsRemarks").find('a').click();
        }

    });
    NWF$(".rsRemarks .nf-repeater-row:last").find('.nf-repeater-deleterow-image').click();
    NWF$(".rsRemarks").find('.nf-repeater-addrow').css("visibility", "hidden");

};

function getApprovalLog() {
    try {
        var objek = new Object();
        objek.Form_No = NWF$('#' + textFormNo).val();
        objek.Transaction_ID = NWF$("#" + cvItemID).val();
        objek.Module_Code = NWF$("#" + cvModuleCode).val();
        if (objek.Form_No == undefined || objek.Form_No == null || objek.Form_No == "") {
            objek.Form_No = NWF$(".form_no input").val();
        }
        let props = getAjaxProps(objek);
        NWF$.ajax(props);
    } catch (e) {
        console.log('GetWorkflowHistoryList : ' + e.message);
    }
};

function getAjaxProps(objek) {
    let props = {
        type: "POST",
        url: "/_layouts/15/Daikin.Application/WebServices/Master.asmx/GetHistoryLog",
        async: false,
        cache: false,
        data: JSON.stringify(objek),
        contentType: "application/json; charset=utf-8",
        success: poSubconSuccess,
        error: function (xhr, ajaxOptions, thrownError) {
            console.log('Status : ', xhr.status, 'responseText: ', xhr.responseText, '-', thrownError);
        }
    };
    return props;
};

function poSubconSuccess(response) {
    var trHTML = '';
    var parsedData = JSON.parse(response.d);
    var items = parsedData.Logs;
    var TotalRows = $("#tblHistory").find("tr:not(:first)").length;
    if (TotalRows > 0) {
        $("#tblHistory").find("tr:not(:first)").remove();
    }
    $.each(items, function () {
        trHTML += '<tr><td>' + this.Personal_Name + '</td>';
        trHTML += '<td>' + this.Position + '</td>';
        trHTML += '<td>' + this.Comments + '</td>';
        trHTML += '<td>' + this.Action_Name + '</td>';
        trHTML += '<td>' + this.Action_Date + '</td></tr>';
    });
    $("#tblHistory > tbody").append(trHTML);
};