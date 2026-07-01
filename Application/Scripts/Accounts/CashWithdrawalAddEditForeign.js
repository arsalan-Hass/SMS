var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $("#CheckSlip_Date").parent().parent().parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');
    if (CashWithdrawalID_ != '0' && CashWithdrawalID_ != '') {
        EditFormCheck();
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            value: ''
        });
    }
    else {
        GetCashWithdrawalKey();
        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: ''
        });
    }
    BindValidation();

    $(" #CurrencyID, #CashWithdrawalType,#WithdrawalInstrument_Type").kendoDropDownList({
        filter: "contains",
    });
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
        $('#WithdrawalInstrument_Type').attr("disabled", false);
        //$('#CurrencyID').attr("disabled", true);
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#Amount").prop("readonly", false);
        $("#CashWithdrawal_Slip").prop("readonly", false);
        $("#Reason_Purpose").prop("readonly", false);
        $("#Narration").prop("readonly", false);
        $(".kendo-dropdown-custom").removeClass("DDRequired");
        $(".kendo-dropdown-custom").addClass("pointernone");
    }
    else {
        $("#CashWithdrawalDetailsSave").hide();
        $('#WithdrawalInstrument_Type').attr("disabled", true);
        //$('#CurrencyID').attr("disabled", true);
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#Amount").prop("readonly", true);
        $("#CashWithdrawal_Slip").prop("readonly", true);
        $("#Reason_Purpose").prop("readonly", true);
        $("#Narration").prop("readonly", true);
        $(".kendo-dropdown-custom").removeClass("DDRequired");
        $(".kendo-dropdown-custom").addClass("pointernone");
    }
}
function SaveCashWithdrawal() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'CashWithdrawalAddEdit',
            data: $("form#frmSaveCashWithdrawal").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 'RPTWDS05' && data != null) {
                    window.open("/Files/AccountPrint/" + data.result + ".pdf", "_blank");
                    RedirectToSamepage();
                }
                else if (data != 'false' && data.Msg != null) {
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
                }
                else if (data == 'false') {
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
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
    window.location.href = "/Accounts/CashWithdrawalAddEditForeign?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/CashWithdrawalAddEditForeign?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/CashWithdrawalList';
}
function RedirectToSamepage() {
    window.location.href = '/Accounts/CashWithdrawalAddEditForeign';
}
function GetCashWithdrawalKey() {
    $.ajax({
        type: "GET",
        url: "GetCashWithdrawalCount",
        dataType: "json",
        success: function (response) {
            $('#CashWithdrawalCode').val(response);
            $('#CashWithdrawalCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
//var val2 = $("#NIC1").val();
//if (val2.length < $('#NIC1').attr('maxlength')) {
//    $('#NIC1').addClass('input-validation-error');
//    $('#NIC1').siblings("label").next("span").remove();
//    $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
//        result = false;
//}
function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var Index = $("#CashWithdrawalType").data("kendoDropDownList");
        if (Index.selectedIndex != 0) {
            var AccountNumber = $("#AccountNumber").val();
            var CurrencyID = $("#CurrencyID").val();
            var CashDepositType = $("#CashWithdrawalType").val();
            if (AccountNumber != "") {
                $.ajax({
                    type: "GET",
                    url: "GetFetchByAccount",
                    data: { AccountNumber: AccountNumber, CurrencyID: CurrencyID, CashDepositType: CashDepositType },
                    dataType: "json",
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    success: function (data) {
                        if (data != null) {
                            $('#AccountTitle').val(data.Name);
                            $('#AccountTitle').parent().addClass('input--filled');
                            $('#AccountBalance').val(data.AccountBalance);
                            $('#AccountBalance').parent().addClass('input--filled');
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
        else {
            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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

function CustomSignatures() {
    var accNo = $("#AccountNumber").val();
    var accTile = $("#AccountTitle").val();

    if (accNo == '' || accTile == '') {
        $('#CustomSignatures').find('#divAlertMessage').html(MsgAccountExitsNot_);
        $("#divAlertMessage").show();
        $("#divAlertSignature").hide();
        $('#CustomSignatures').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomSignatures').find('#btnOk').attr('onclick', 'hidemodel()');
    }
    else {
        $.ajax({
            type: "GET",
            url: "GetSignaturesByAccount",
            data: { Number: accNo },
            dataType: "json",
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    if (data.SpecimenSignatureStamp1 != null) {
                        $('#divsignature-pad-1').css('display', 'block').children().attr('src', "data:image/png;base64," + data.SpecimenSignatureStamp1);
                        $('#signature-pad-1').css('display', 'none');
                    }
                    if (data.SpecimenSignatureStamp2 != null) {
                        $('#divsignature-pad-2').css('display', 'block').children().attr('src', "data:image/png;base64," + data.SpecimenSignatureStamp2);
                        $('#signature-pad-2').css('display', 'none');
                    } if (data.SpecimenSignatureStamp3 != null) {
                        $('#divsignature-pad-3').css('display', 'block').children().attr('src', "data:image/png;base64," + data.SpecimenSignatureStamp3);
                        $('#signature-pad-3').css('display', 'none');
                    } if (data.SpecimenSignatureStamp4 != null) {
                        $('#divsignature-pad-4').css('display', 'block').children().attr('src', "data:image/png;base64," + data.SpecimenSignatureStamp4);
                        $('#signature-pad-4').css('display', 'none');
                    }
                    $("#divAlertSignature").show();
                    $('#CustomSignatures').find('#divAlertMessage').html(accTile);
                    $('#CustomSignatures').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomSignatures').find('#btnOk').attr('onclick', 'hidemodel()');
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
function hidemodel() {
    $('#CustomSignatures').modal('hide');
}
function HideModelCustomCashDepositAlert() {
    $('#CustomCashWithdrawalAlert').modal('hide');
}
