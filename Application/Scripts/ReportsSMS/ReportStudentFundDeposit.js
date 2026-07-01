$(document).ready(function () {
    //if (Culture == "ur-PK")
    //    Dateformate = "dd/MM/yyyy";
    //else
    //    Dateformate = "MM/dd/yyyy"
    $('#frmStudentFundDeposit').on('submit', function (e) {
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
                        if (dat == "RPTSFD01") {
                            window.open("/Files/AccountPrint/" + dat + ".pdf", "_blank");
                            HidePreLoader();
                        }
                        else {
                            $('#CustomIssuanceReceivedItemAlert').find('#divAlertMessage').html(IssuanceReceivedItemMasg);
                            $('#CustomIssuanceReceivedItemAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomIssuanceReceivedItemAlert').modal('show');
                            HidePreLoader();
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });

    function startChange() {
        var startDate = startduration.value(),
            endDate = endduration.value();

        if (startDate) {
            startDate = new Date(startDate);
            startDate.setDate(startDate.getDate());
            endduration.min(startDate);
        } else if (endDate) {
            startduration.max(new Date(endDate));
        } else {
            endDate = new Date();
            start.max(endDate);
            endduration.min(endDate);
        }
    }

    function endChange() {
        var endDate = endduration.value(),
            startDate = startduration.value();

        if (endDate) {
            endDate = new Date(endDate);
            endDate.setDate(endDate.getDate());
            startduration.max(endDate);
        } else if (startDate) {
            endduration.min(new Date(startDate));
        } else {
            endDate = new Date();
            startduration.max(endDate);
            endduration.min(endDate);
        }
    }
  
    var startduration = $("#DateStart").kendoDatePicker({
        change: startChange,
        // value: new Date()
    }).data("kendoDatePicker");

    var endduration = $("#DateEnd").kendoDatePicker({
        change: endChange,
        // value: new Date()
    }).data("kendoDatePicker");

    startduration.max(endduration.value());
    endduration.min(startduration.value());

    $("#DateStart, #DateEnd").parent().parent().parent().addClass('input--filled');
    $("#DateStart, #DateEnd").parent().addClass('input--filled');
    $(".datepicker").parent().addClass('input--filled');
    $('#DateStart, #DateEnd').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });

    $("#DateStart, #DateEnd").parent().parent().parent().addClass('input--filled');

    $('#DateStart, #DateEnd').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });

});

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'ExportReportPOSPaymentTransation',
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

function PrintStudentFundDeposit() {
    if (validateData()) {
        ShowPreLoader();
        $('#frmStudentFundDeposit').submit();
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