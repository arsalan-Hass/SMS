$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $('#frmEmployeeWorkOnDailyBasis').on('submit', function (e) {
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
                        if (dat == "RPTEWDB01") {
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

    $("#TypeStatement ,#_JamiaCode ,#_Department").kendoDropDownList({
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

    var startduration = $("#DateStartDuration").kendoDatePicker({
        change: startChange,
        // value: new Date()
    }).data("kendoDatePicker");

    var endduration = $("#DateEndDuration").kendoDatePicker({
        change: endChange,
        // value: new Date()
    }).data("kendoDatePicker");

    startduration.max(endduration.value());
    endduration.min(startduration.value());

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
        url: 'ExportReportEmployeeWorkOnDailyBasis',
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

function PrintEmployeeWorkOnDailyBasis() {
    if (validateData()) {
        ShowPreLoader();
        if ($('#_JamiaCode').val() != '' || $('#_Department').val() != '') {
            $('#frmEmployeeWorkOnDailyBasis').submit();
        }
        else {
            $('#CustomIssuanceReceivedItemAlert').find('#divAlertMessage').html(CheckedPlzCodeNoOrDept);
            $('#CustomIssuanceReceivedItemAlert').modal('show');
            HidePreLoader();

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

function GetList(obj) {
    var ID = $(obj).val();
    //$("#CodeT").val("");

    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetJamiaListbyDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#_JamiaCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Text",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}
