NWF.FormFiller.Events.RegisterAfterReady(function () {
    console.log("Masuk Condition Business Relation")
    var control = NWF$("#" + Approvers);
    control.val('Approver1; Approver2;');
    control.trigger('change')
    NWF.FormFiller.Functions.ProcessOnChange(control);
    $('#' + Comment).val("")
    //NWF$("#RibbonContainer").hide();
    NWF$("#s4-ribbonrow").hide();
    //NWF$('.atcNewTab').click(function () {
    //    NWF$('tbody tr td a').attr("target", "_blank");
    //});
    if ($('#' + ListName).val() == "Business Relation" && $('#' + ItemID).val() != null && $('#' + ItemID).val() != "") {
        console.log("Masuk Condition Business Relation")
        //NWF$('.atcNewTab').click(function () {
        //    NWF$('tbody tr td a').attr("target", "_blank");
        //});
        setAttachmentSelfie($('#' + ItemID).val())
    }
    if ($('#' + ItemID).val() != null && $('#' + ItemID).val() != "") {
        console.log('Masuk Sini')
        var control = NWF$("#" + Approvers);
        control.val('Approver1; Approver2;');
        control.trigger('change')
        NWF.FormFiller.Functions.ProcessOnChange(control);
        //getApprover($('#' + ListName).val(), $('#' + ItemID).val())
        //NWF$('.atcNewTab').click(function () {
        //    NWF$('tbody tr td a').attr("target", "_blank");
        //});
    }
    if ($('#' + ItemID).val() != null && $('#' + ItemID).val() != "" && NWF$('#' + cvFormStatus).val() != 'Revise') {
        NWF$('.atcNewTab').click(function () {
            NWF$('tbody tr td a').attr("target", "_blank");
        });
    }

});

function setAttachmentSelfie(Item_ID) {
    param = {
        Item_ID: Item_ID,
    };
    console.log(param)
    try {
        jQuery.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/_layouts/15/Daikin.Application/WebServices/NACWebService.asmx/GetAttachmentSelfie",
            data: JSON.stringify(param),
            dataType: "json",
            async: true,
            success: function (data) {
                var JSONData = JSON.parse(data.d)
                var atc = JSONData.dataATC
                console.log('AtcSelfie Data: ', atc)
                atc.forEach((dataAtc) => {
                    console.log(dataAtc, "dataperATC")
                    var url = `<a href="https://spdev:3473/Lists/Business%20Relation/Attachments/` + Item_ID + `/` + dataAtc.Attachment_Selfie + `" target="_blank"><img width="200px" src="https://sp3.daikin.co.id:3473/Lists/Business%20Relation/Attachments/` + Item_ID + `/` + dataAtc.Attachment_Selfie + `"></a>"`
                    console.log(url)
                    var row = NWF$(".details .nf-repeater-row:not('.nf-repeater-row-hidden')").eq(dataAtc.No - 1);
                    row.find(".atcselfietesting").html(url)
                });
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
 
function getApprover(ListName, ListItemID) {
    param = {
        ListName: ListName,
        ListItemID: ListItemID,
    };

    console.log('PARAM', param)
    try {
        jQuery.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/_layouts/15/Daikin.Application/WebServices/NACWebService.asmx/GetApprover",
            data: JSON.stringify(param),
            dataType: "json",
            async: true,
            success: function (data) {
                console.log('Approver: '+ data.d)
                var control = NWF$("#" + Approvers);
                control.val(data.d);
                control.trigger('change')
                NWF.FormFiller.Functions.ProcessOnChange(control);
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

function SaveApproval(approvalValue, ListName, ListItemID) {
    param = {
        approvalValue: approvalValue,
        ListName: ListName,
        ListItemID: ListItemID,
        comments: NWF$('#' + Comment).val(),
    };

    console.log('Save & Submit Triggered.');

    console.log('PARAM', param)
    try {
        jQuery.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/_layouts/15/Daikin.Application/WebServices/NACWebService.asmx/ApproveRequest",
            data: JSON.stringify(param),
            dataType: "json",
            async: true,
            success: function () {
                console.log('Your Response have been recorded!');
            },
            error: function (xhr) {
                console.log('Error: ' + xhr.responseText)
                alert(xhr.responseText);
            }
        })
    }
    catch (ex)
    {
        alert(ex.message)
    }
}
function SaveApprovalNonCom(approvalValue, ListName, ListItemID, HeaderID) {
    param = {
        approvalValue: approvalValue,
        ListName: ListName,
        ListItemID: ListItemID,
        HeaderID: HeaderID,
        comments: NWF$('#' + Comment).val(),
    };

    console.log('Save & Submit Triggered.');

    console.log('PARAM', param)
    try {
        jQuery.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/_layouts/15/Daikin.Application/WebServices/NACWebService.asmx/ApproveRequestNonCom",
            data: JSON.stringify(param),
            dataType: "json",
            async: true,
            success: function () {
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