NWF.FormFiller.Events.RegisterAfterReady(function () {
    //PopulateRsRemarks();
    //CheckListDocumentReceived();
    NWF$('#' + Comment).val("");
    //validateRepeatingSectionDropDowns();
});

function validateRepeatingSectionDropDowns() {
    var currApprover_Role = NWF$("#" + cvApproverRole).val();
    if (currApprover_Role == "Tax Verifier - Subcon") {
        var isValid = NWF$("#" + cvWHTValid).val();
        return isValid;
        //NWF$(".rsDetails .wht").each(function () {
        //    if (NWF$(this).val() === null || NWF$(this).val() === '') {
        //        isValid = false;
        //        return false;
        //    }
        //});
        //if (!isValid) {
        //    alert('Please fill in all the dropdown fields.');
        //}
        //return isValid;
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

    //else {
    //    alert('Please fill in all the WHT fields.');
    //}


};

//function CheckListDocumentReceived() {
//    var approver_role = NWF$("#" + cvApproverRole).val();
//    var checkValue = false;
//    //if (approver_role == "Finance Receiver - Subcon") {
//    //    checkValue = false;
//    //}
//    //else if (approver_role == "Finance Verifier - Subcon 1") {
//    //    checkValue = true;
//    //}
//    //else {
//    //    checkValue = true;
//    //}
//    var checkBox = NWF$("#" + anti_bribery);
//    checkBox.prop('checked', checkValue);

//    checkBox.change();
//};

function PopulateRsRemarks() {
    var data = [
        {Title: 'Purchase Order'},
        {Title: 'Invoice Asli dan Benar'},
        {Title: 'Faktur pajak sesuai dengan invoice &amp; dapat dikreditkan'},
        {Title: 'DO/SVO/BAST/BAPP/Agreement (asli &amp; telah ditandatangani kedua belah pihak)'},
        {Title: 'Nominal materai cukup'},
        {Title: 'Others'}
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