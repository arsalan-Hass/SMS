$(document).ready(function () {
    //if (Culture == "ur-PK")
    //    Dateformate = "dd/MM/yyyy";
    //else
    //    Dateformate = "MM/dd/yyyy"
    $('#frmObtainedNumberSheetPrint').on('submit', function (e) {
        var form = e.target;
        if (form.getAttribute("enctype") === "multipart/form-data") {
            if (form.dataset.ajax) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var xhr = new XMLHttpRequest();
                xhr.open(form.method, form.action);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        var res = xhr.responseText;
                        var dat = JSON.parse(res);
                        if (dat == "RPTAS023") {
                            window.open("/Files/AccountPrint/" + dat + ".pdf", "_blank");
                            HidePreLoader();
                        }
                        else {
                            $('#CustomRollNoSlipPrintAlert').find('#divAlertMessage').html(TryAgainMsg);
                            $('#CustomRollNoSlipPrintAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomRollNoSlipPrintAlert').modal('show');
                            HidePreLoader();
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });

    $("#StartRollNumber, #EndRollNumber ,#_InstitutionName ,#_Subject ,#_ExamLevelSubjectsLevel").kendoDropDownList({
        filter: "contains",
    });

});

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'ExportReportAttendanceSheetPrint',
        data: { IssuanceId: Id, Type: Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/POSPaymentPrint/" + data + ".pdf", "_blank");
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function PrintObtainedNumberSheet() {
    if (validateData()) {
        ShowPreLoader();
        $('#frmObtainedNumberSheetPrint').submit();
    }
}

$(".no-letters").keydown(function (e) {
    if (e.which > 31 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    else {
        return true;
    }
});

$("#TypeStatement").change(function () {
    if ($(this).val() == 'Custom') {
        $("#divCustom").show();
    }
    else {
        $("#divCustom").hide();
    }
});