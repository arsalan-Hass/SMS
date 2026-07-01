var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');

    jQuery('#POSNIC').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');

    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#NIC').mask('99999-9999999-9');
    // GridDocumentItems();

    if (POSCardIssuanceID_ == '') {
        $('#CurrencyID').val('166');
        GetPOSCardIssuanceKey();
    }
    if (POSCardIssuanceID_ != '0' && POSCardIssuanceID_ != '') {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).add(5, 'years').toDate(),
            min: moment(new Date()).toDate(),
        });
    }
    else {
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).add(5, 'years').toDate(),
            min: moment(new Date()).toDate(),
            value: new Date()
        });
    }

    $('#isChecked').change(function (event) {
        if ($(this).is(':checked')) {
            $('#POSCreditAmount').removeClass('disablefield');
            $("#POSCreditAmount").prop("readonly", false);
           
        }
        else {
            $('#POSCreditAmount').addClass('disablefield');
            $("#POSCreditAmount").prop("readonly", true);

        }
    });
    EditFormCheck();
    BindValidation();

    $("#UserType").kendoDropDownList({
        filter: "contains",
    });
})
function EditFormCheck() {
    if (CheckView == 'Edit') {
        if (POSCardIssuanceID_ != '0' && POSCardIssuanceID_ != '') {}       
    }
    else {
        if (POSCardIssuanceID_ != '0' && POSCardIssuanceID_ != '') {
            $("#AccountNumber").prop("readonly", true);
            $("#AccountNumber").prop("onkeyup", false);
            $("#AccountNumber").addClass('disablefield');
            $("#POSCardIssuanceDetailsSave").hide();         
           
            $('#UserType').removeClass('DDRequired');
            $('#UserType').addClass('disablefield');
            $("#UserType").prop("disabled", true);


            $("#CardNumber").prop("readonly", true);
            $('#CardNumber').addClass('disablefield');

            $('#CardExpiryDate').addClass('disablefield');
            $('#CardExpiryDate').data('kendoDatePicker').enable(false);

          
            $('#CardIssueDate').addClass('disablefield');
            $('#CardIssueDate').data('kendoDatePicker').enable(false);

            $("#POSCreditAmount").addClass('disablefield');
            $("#POSCreditAmount").prop("readonly", true);

            $("#UserCode").addClass('disablefield');
            $("#UserCode").prop("readonly", true);

            $("#POSNIC").addClass('disablefield');
            $("#POSNIC").prop("readonly", true);

            $("#Remarks").addClass('disablefield');
            $("#Remarks").prop("readonly", true);
        }
    }
}
function SavePOSCardIssuance() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'POSCardIssuanceAddEdit',
            data: $("form#frmSavePOSCardIssuance").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result != 0) {
                    $('#CustomPOSCardIssuanceAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomPOSCardIssuanceAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomPOSCardIssuanceAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
function RedirectOnEdit(e) {
    window.location.href = "/POS/POSCardIssuanceAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/POS/POSCardIssuanceAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/POS/POSCardIssuanceList';
}
function GetPOSCardIssuanceKey() {
    $.ajax({
        type: "GET",
        url: "GetPOSCardIssuanceCount",
        dataType: "json",
        success: function (response) {
            $('#POSCardIssuanceCode').val(response);
            $('#POSCardIssuanceCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
//var val2 = $("#POSNIC").val();
//if (val2.length < $('#POSNIC').attr('maxlength')) {
//    $('#POSNIC').addClass('input-validation-error');
//    $('#POSNIC').siblings("label").next("span").remove();
//    $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#POSNIC').siblings("label"))
//        result = false;
//}
function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();

        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "") {
                        $('#AccountTitle').val(data.AccountTitle);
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
function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}
function lettersOnly() {
    var charCode = event.keyCode;

    if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 8)

        return true;
    else
        return false;
}
function UnsaveChanges() {
    if ($('input, select').hasClass('DataChanged') == true) {
        $('#lblConfirmMessage').text(UnsaveChangesMsg);

        $('#btnConfirmYes').unbind("click");
        $('#btnConfirmYes').click(function () {
            window.onbeforeunload = null;
            $('#AlterConfirm').modal('hide');
            RedirectToList();
            return true;
        });
        $('#btnConfirmNo').unbind("click");
        $('#btnConfirmNo').click(function () {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
        RedirectToList();
}

$(".no-numbers").keydown(function (e) {
    if ((e.which >= 48 && e.which <= 57) || (e.which >= 96 && e.which <= 105)) {
        return false;
    }
    else {
        return true;
    }
});

$(".no-letters").keydown(function (e) {
    if (e.which > 31 && (e.which < 48 || e.which > 57)) {
        return false;
    }
    else {
        return true;
    }
});

function FetchByAccountNumber(obj) {
    var Number = $(obj).val();
    if (Number != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchData",
                data: { Number: Number, Type: 'Acc' },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {                        
                        $('#UserName').val(data.POSCardIssuances.UserName);
                        $('#UserName').parent().addClass('input--filled');

                        $('#UserType').data("kendoDropDownList").value(data.POSCardIssuances.UserType);
                        $('#UserType').parent().addClass('input--filled');

                        $('#UserCode').val(data.POSCardIssuances.UserCode);
                        $('#UserCode').parent().addClass('input--filled');
                        //$('#UserCode').data("kendoDropDownList").text(data.POSCardIssuances.UserCode);
                        //$('#UserCode').parent().addClass('input--filled');

                        $('#POSNIC').val(data.POSCardIssuances.POSNIC);
                        $('#POSNIC').parent().addClass('input--filled');
                    }

                    else {
                        HidePreLoader();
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
//function FetchByUserCode(val) {
//    if (val.length < 10) {
//        $('#StudName').val('');
//    }
//    else {
//        var Number = $("#UserCode").val();
//        var Type = $("#UserType").val();
//        if (AccountNumber != "") {
//            $.ajax({
//                type: "GET",
//                url: "GetFetchData",
//                data: { Number: Number, Type: Type },
//                dataType: "json",
//                beforeSend: function () {
//                    ShowPreLoader();
//                },
//                success: function (data) {
//                    if (data != null) {
//                        $('#AccountNumber').val(data.BankAccNo);

//                        $('#AccountNumber').parent().addClass('input--filled');
//                        $('#UserName').val(data.UserName);
//                        $('#UserName').parent().addClass('input--filled');
//                    }

//                    else {
//                        HidePreLoader();
//                    }
//                },
//                complete: function () {
//                    _flagFormChanged = false;
//                    HidePreLoader();
//                },
//                error: function (xhr, status, error) {
//                    HidePreLoader();
//                    var err = eval("(" + xhr.responseText + ")");
//                    console.log(err.message);
//                }
//            });
//        }
//    }
//}
function GetList(obj) {
    var ID = $(obj).val();
    // $("#AccountTypID").val("");
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetJamiaListbyDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#UserCode").kendoDropDownList({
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

        $('#UserName').val('');
        $('#UserName').parent().removeClass('input--filled');
        $('#AccountNumber').val('');
        $('#AccountNumber').parent().removeClass('input--filled');
    }
}
function FetchByUserCode(obj) {
    var Number = $(obj).val();
    var Type = $("#UserType").val();
    if (Number != "") {
        $.ajax({
            type: "GET",
            url: "GetFetchData",
            data: { Number: Number, Type: Type },
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    if (data.POSCardIssuances.UserName != null) {
                        $('#UserName').val(data.POSCardIssuances.UserName);
                        $('#UserName').parent().addClass('input--filled');
                    }
                    else {
                        $('#UserName').val('');
                        $('#UserName').parent().removeClass('input--filled');
                    }
                    if (data.POSCardIssuances.BankAccNo != null) {
                        $('#AccountNumber').val(data.POSCardIssuances.BankAccNo);
                        $('#AccountNumber').parent().addClass('input--filled');
                    }
                    else {
                        $('#AccountNumber').val('');
                        $('#AccountNumber').parent().removeClass('input--filled');
                    }
                }

                else {
                    $('#UserName').val('');
                    $('#UserName').parent().removeClass('input--filled');
                    $('#AccountNumber').val('');
                    $('#AccountNumber').parent().removeClass('input--filled');
                    HidePreLoader();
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

function checkNICNO1(val, Msg, type) {
    if (val.length < $('#POSNIC').attr('maxlength') && val.length >= 1) {
        $('#POSNIC').addClass('input-validation-error');
        $('#POSNIC').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#POSNIC').siblings("label"))
        return false;
    }
    else {
        $('#POSNIC').removeClass('input-validation-error');
        $('#POSNIC').siblings("label").next("span").remove();
        return true;

    }
}

function HideModelCustomPOSCardIssuanceAlert() {
    $('#CustomPOSCardIssuanceAlert').modal('hide');
}

function FetchCardNumber(Obj) {
    if (Obj.length < 10) {
        //  $('#' + type).val('');
    }
    else {
        var _CardNumber = $(Obj).val()       
        if (_CardNumber != "") {
            $.ajax({
                type: "GET",
                url: "FetchCardNumber",
                data: { CardNumber: _CardNumber},
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.CheckPoint == true) {
                        $(Obj).val('');
                        $('#CustomPOSCardIssuanceAlert').find('#divAlertMessage').html(MsgCardNumberAlreadyUsed);
                        $('#CustomPOSCardIssuanceAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomPOSCardIssuanceAlert').find('#btnOk').attr('onclick', 'HideModelCustomPOSCardIssuanceAlert()');
                        
                    }
                    else {
                        HidePreLoader();
                       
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
        else {
           
        }
    }
}