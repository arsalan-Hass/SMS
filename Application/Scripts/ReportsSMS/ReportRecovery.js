$(document).ready(function () {
    //if (Culture == "ur-PK")
    //    Dateformate = "dd/MM/yyyy";
    //else
    //    Dateformate = "MM/dd/yyyy"
    var jamiaCode = $("#_JamiaCode").kendoDropDownList().data("kendoDropDownList");
    var stdName = $("#_JamiaStdName").kendoDropDownList().data("kendoDropDownList");

    jamiaCode.bind("change", function () {
        if (jamiaCode.value() !== "" && jamiaCode.value() !== "All") {
            stdName.enable(false); 
        } else {
            stdName.enable(true);  
        }
    });

    stdName.bind("change", function () {
        if (stdName.value() !== "" && stdName.value() !== "All") {
            jamiaCode.enable(false);
        } else {
            jamiaCode.enable(true); 
        }
    });
    $('#frmRecoveryReport').on('submit', function (e) {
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
                        if (dat == "RPTREC01") {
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

    $("#_JamiaCode ,#_JamiaStdName").kendoDropDownList({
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

    var jamiaCode = $("#_JamiaCode").kendoDropDownList({
        filter: "contains",
        change: function () {
            var value = this.value();
            var stdNameDropDown = $("#_JamiaStdName").data("kendoDropDownList");
            if (value !== "" && value !== "All") {
                stdNameDropDown.enable(false);
                GetAllStudentsByNames(value, null);
            } else {
                stdNameDropDown.enable(true);
                stdNameDropDown.value("");
            }
        }
    }).data("kendoDropDownList");

    var stdName = $("#_JamiaStdName").kendoDropDownList({
        filter: "contains",
        change: function () {
            var value = this.value();
            var jamiaCodeDropDown = $("#_JamiaCode").data("kendoDropDownList");
            if (value !== "" && value !== "All") {
                jamiaCodeDropDown.enable(false);
                GetAllStudentsByNames(null, value);
            } else {
                jamiaCodeDropDown.enable(true);
                jamiaCodeDropDown.value("");
            }
        }
    }).data("kendoDropDownList");

    function initializeDropdowns() {
        var jamiaCodeValue = jamiaCode.value();
        if (jamiaCodeValue !== "" && jamiaCodeValue !== "All") {
            stdName.enable(false);
        } else {
            stdName.enable(true);
        }

        var stdNameValue = stdName.value();
        if (stdNameValue !== "" && stdNameValue !== "All") {
            jamiaCode.enable(false);
        } else {
            jamiaCode.enable(true);
            //jamiaCode.val("All");
        }
    }

    initializeDropdowns();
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

function GetAllStudentsByNames(_StudentCode, _StudentName) {
    var _GenderType = '1';
    if (_StudentCode || _StudentName) {
        var requestData = {};
        if (_StudentCode) {
            requestData.StudentCode = _StudentCode;
        }
        if (_StudentName) {
            requestData.StudentName = _StudentName;
        }
        $.ajax({
            type: "GET",
            url: "GetAllStudents", 
            data: requestData,
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                console.log(data);
                if (data != null && data.length > 0) {
                    var namedropdown = $("#_JamiaStdName").data("kendoDropDownList");
                    var codedropdown = $("#_JamiaCode").data("kendoDropDownList");
                    if (_StudentCode != null) {
                        if (namedropdown) {
                            namedropdown.enable(true);
                            namedropdown.value(data[0].Name);
                            namedropdown.text(data[0].Name);
                            $("#_JamiaStdName").parent().addClass("input--filled");
                            namedropdown.enable(false);
                        }
                    } else {
                        if (codedropdown) {
                            codedropdown.enable(true);
                            codedropdown.value(data[0].StdCode);
                            codedropdown.text(data[0].StdCode);
                            $("#_JamiaCode").parent().addClass("input--filled");
                            codedropdown.enable(false);
                        }
                    }
                    $('#_StudentCode').val(data[0].StdCode);
                    $('#_StudentCode').parent().addClass('input--filled');
                } else {
                    HidePreLoader();
                    ShowAlert('No records found.');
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


function PrintRecoveryReport() {
    if (validateData()) {
        ShowPreLoader();
        $('#frmRecoveryReport').submit();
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