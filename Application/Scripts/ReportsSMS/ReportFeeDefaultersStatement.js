var Months = 0;
var Years = 0;
var CurrentYear = 0;
$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $('#frmFeeDefaulters').on('submit', function (e) {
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
                        if (dat == "RPTAS04") {
                            window.open("/Files/AccountPrint/" + dat + ".pdf", "_blank");
                            HidePreLoader();
                        }
                        else {
                            $('#CustomIssuanceReceivedItemAlert').find('#divAlertMessage').html(AccountRecordMsg);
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

    $("#TypeStatement ,#CashDepositType ,#_JamiaCode ,#_Class ,#_Institution,#_PaymentType").kendoDropDownList({
        filter: "contains",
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

    $("#DateStartDuration").kendoDatePicker({
        //max: moment(new Date()).toDate(),

        // defines the start view
        start: "year",

        // defines when the calendar should return date
        depth: "year",

        // display month and year in the input
        format: "MMMM yyyy",

        // specifies that DateInput is used for masking the input element
        dateInput: true
    }).data("kendoDatePicker").value("");

    //$("#DateEndDuration").kendoDatePicker({
    //    //max: moment(new Date()).toDate(),

    //    // defines the start view
    //    start: "year",

    //    // defines when the calendar should return date
    //    depth: "year",

    //    // display month and year in the input
    //    format: "MMMM yyyy",

    //    // specifies that DateInput is used for masking the input element
    //    dateInput: true,
    //    max: new Date(2023, Months, 1, 22, 0, 0)
      
    //}).data("kendoDatePicker").value("");

    //var startduration = $("#DateStartDuration").kendoDatePicker({
    //    change: startChange,
    //    // value: new Date()
    //}).data("kendoDatePicker");

    //var endduration = $("#DateEndDuration").kendoDatePicker({
    //    change: endChange,
    //    // value: new Date()
    //}).data("kendoDatePicker");

    //startduration.max(endduration.value());
    //endduration.min(startduration.value());

    $("#DateStart, #DateEnd,#DateStart2").parent().parent().parent().addClass('input--filled');
    $("#DateStart, #DateEnd,#DateStart2").parent().addClass('input--filled');
    $(".datepicker").parent().addClass('input--filled');
    $('#DateStart, #DateEnd', '#DateStart2').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });

    $("#DateStartDuration, #DateEndDuration").parent().parent().parent().addClass('input--filled');

    $('#DateStartDuration, #DateEndDuration').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });

    function onRightClick(e) {
        e.stopPropagation();
        var calendar = e.data.calendar;
        var year = calendar.current().getFullYear();
        var curr = calendar.current().getMonth();
        var next = 0;

        switch (curr) {
            case 2:
                next = 5;
                break;
            case 5:
                next = 8;
                break;
            case 8:
                next = 11;
                break;
            case 11:
                year++;
                next = 2;
                break;
            default:
                next = 2;
        }
        calendar.navigate(new Date(year, next));
    };

    function onLeftClick(e) {
        e.stopPropagation();
        var calendar = e.data.calendar;
        var year = calendar.current().getFullYear();
        var curr = calendar.current().getMonth();
        var prev = 0;

        switch (curr) {
            case 2:
                year--;
                prev = 11;
                break;
            case 5:
                prev = 2;
                break;
            case 8:
                prev = 5;
                break;
            case 11:
                prev = 8;
                break;
            default:
                prev = 2;
        }

        calendar.navigate(new Date(year, prev));
    };

    function disableDates(calendar) {
        calendar.element.find("td").not(":eq(2)").not(":eq(4)").not(":eq(6)").not(":eq(8)")
            .addClass("k-state-disabled")
            .click(function (e) {
                e.stopImmediatePropagation();
            });
    };
});

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'ExportReportFeeStatement',
        data: { IssuanceId: Id, Type: Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/AccountPrint/" + data + ".pdf", "_blank");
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

function PrintAccountStatement() {
    if (validateData()) {
        ShowPreLoader();
        $('#frmFeeDefaulters').submit();
    }
}

function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var CashDepositType = $("#CashDepositType").val();
        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "/Accounts/GetFetchByAccount",
                data: { AccountNumber: AccountNumber, CurrencyID: 166, CashDepositType: CashDepositType },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.Name != "") {
                        $('#AccountTitle').val(data.Name);
                        $('#AccountTitle').parent().addClass('input--filled');
                    }

                    else {
                        HidePreLoader();
                        ShowAlert('Please Try Again Later');
                    }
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

$("#CashDepositType").change(function () {
    $('#AccountNumber').val("");
    $('#AccountTitle').val("");

    if ($(this).val() == 'Cheque') {
        $("#divLedger").show();
        $('#CardNumber').hide();
        $('#ChequeNumber').show();
        $("#LabelNumber").attr("data-content", Cheque)
    }
    else if ($(this).val() == 'POS') {
        $("#divLedger").show();
        $('#CardNumber').show();
        $('#ChequeNumber').hide();
        $("#LabelNumber").attr("data-content", POSCardNumber)
    }
    else {
        $("#divLedger").hide();
    }
});

$("#DateStartDuration").kendoDatePicker().on("input change", function (e) {
    var date = $("#DateStartDuration").data("kendoDatePicker").value();
    CurrentYear = (new Date().getFullYear());
   
    if ((date.getMonth() + 1 == 1 || date.getMonth() + 1 == 2 || date.getMonth() + 1 == 3 || date.getMonth() + 1 == 4 || date.getMonth() + 1 == 5 || date.getMonth() + 1 == 6 || date.getMonth() + 1 == 7 ) && date.getFullYear() == CurrentYear) {
        Months =  6;
        Years = (date.getFullYear() + 0);
        $("#DateEndDuration").kendoDatePicker({
            //max: moment(new Date()).toDate(),

            // defines the start view
            start: "year",

            // defines when the calendar should return date
            depth: "year",

            // display month and year in the input
            format: "MMMM yyyy",

            // specifies that DateInput is used for masking the input element
            dateInput: true,
            min: new Date(date.getFullYear(), date.getMonth(), 1, 22, 0, 0),
            max: new Date(Years, Months, 1, 22, 0, 0)

        }).data("kendoDatePicker").value("");
        Months = 0;
        Years = 0;
    }
    else if ((date.getMonth() + 1 == 1 || date.getMonth() + 1 == 2 || date.getMonth() + 1 == 3 || date.getMonth() + 1 == 4 || date.getMonth() + 1 == 5 || date.getMonth() + 1 == 6 || date.getMonth() + 1 == 7) && date.getFullYear() != CurrentYear) {
        Months = 6;
        Years = (date.getFullYear() + 0);
        $("#DateEndDuration").kendoDatePicker({
            //max: moment(new Date()).toDate(),

            // defines the start view
            start: "year",

            // defines when the calendar should return date
            depth: "year",

            // display month and year in the input
            format: "MMMM yyyy",

            // specifies that DateInput is used for masking the input element
            dateInput: true,
            min: new Date(date.getFullYear(), date.getMonth(), 1, 22, 0, 0),
            max: new Date(Years, Months, 1, 22, 0, 0)

        }).data("kendoDatePicker").value("");
        Months = 0;
        Years = 0;
    }
    else {
        $('#DateEndDuration').empty();
        Months = 6;
        Years = (date.getFullYear() + 1);
        $("#DateEndDuration").kendoDatePicker({
            //max: moment(new Date()).toDate(),

            // defines the start view
            start: "year",

            // defines when the calendar should return date
            depth: "year",

            // display month and year in the input
            format: "MMMM yyyy",

            // specifies that DateInput is used for masking the input element
            dateInput: true,
            min: new Date(date.getFullYear(), date.getMonth() + 1, 1, 22, 0, 0),
            max: new Date(Years, Months, 1, 22, 0, 0)

        }).data("kendoDatePicker").value("");
        Months = 0;
        Years = 0;

    }

    });