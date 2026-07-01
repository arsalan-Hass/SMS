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
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,
        max: moment(new Date()).toDate(),
        min: moment(new Date()).subtract(100, 'years').toDate(),
        value: ''
    });
    $(".datepicker").parent().addClass('input--filled');
    $(".datepicker2").parent().addClass('input--filled');

    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');

    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#NIC').mask('99999-9999999-9');
    // GridDocumentItems();

    if (CashTransferID_ != '0' && CashTransferID_ != '') {
        EditFormCheck();
    }
    else {
        GetCashTransferKey();
    }
    BindValidation();

    $(" #CurrencyID, #Acc_Transfer_Type, #CashDepositType").kendoDropDownList({
        filter: "contains",
    });
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#AccountNumber2").prop("readonly", true);
        $("#AccountNumber2").prop("onkeyup", false);
        $('#CurrencyID').attr("disabled", true);
        $("#Amount1").prop("readonly", false);
        $("#Amount2").prop("readonly", true);
        $("#Reason_Purpose").prop("readonly", false);
        $('#Acc_Transfer_Type').attr("disabled", true);
        $("#Acc_Transfer_SlipNo").prop("readonly", false);
        $("#Narration").prop("readonly", false);
        $("#Narration_Credit").prop("readonly", true);
        $("#Purpose_Credit").prop("readonly", true);
        $("#AccountNumber").addClass("disablefield");
    }
    else {
        $(".datepicker2").addClass("pointernone");
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#AccountNumber2").prop("readonly", true);
        $("#AccountNumber2").prop("onkeyup", false);
        $("#CashTransferDetailsSave").hide();
        $('#CurrencyID').attr("disabled", true);
        $("#Amount1").prop("readonly", true);
        $("#Amount2").prop("readonly", true);
        $("#Reason_Purpose").prop("readonly", true);
        $('#Acc_Transfer_Type').attr("disabled", true);
        $("#Acc_Transfer_SlipNo").prop("readonly", true);
        $("#Narration").prop("readonly", true);
        $("#Narration_Credit").prop("readonly", true);
        $("#Purpose_Credit").prop("readonly", true);
        $(".notChanged").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("disablefield");
    }
}
function SaveCashTransfer() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'CashTransferAddEdit',
            data: $("form#frmSaveCashTransfer").serialize(), //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result != 0) {
                    $('#CustomCashTransferAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = "/Accounts/CashTransferAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/CashTransferAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/CashTransferList';
}
function GetCashTransferKey() {
    $.ajax({
        type: "GET",
        url: "GetCashTransferCount",
        dataType: "json",
        success: function (response) {
            $('#CashTransferCode').val(response);
            $('#CashTransferCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var CurrencyID = $("#CurrencyID").val();
        var _CasDepositType = $("#CashDepositType").val();
        if (_CasDepositType == '1' || _CasDepositType == '3') {
            _CasDepositType = 'CUAccount'
        }
        else {
            _CasDepositType = 'GLAccount'
        }
        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber, CurrencyID: CurrencyID, CashDepositType: _CasDepositType },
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
            // }
        else {
            $('#CustomCashTransferAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}
function FetchAccountNumber2(val) {
    if (val.length < 10) {
        $('#AccountTitle2').val('');
    }
    else {
        var AccountNumber2 = $("#AccountNumber2").val();
        var _CasDepositType = $("#CashDepositType").val();
        if (_CasDepositType == '2' || _CasDepositType == '3' || _CasDepositType == '5' || _CasDepositType == '6') {
            _CasDepositType = 'GLAccount'
        }
        else {
            _CasDepositType = 'CUAccount'
        }
        if (AccountNumber2 != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber2, CurrencyID: 166, CashDepositType: _CasDepositType },

                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "") {
                        $('#AccountTitle2').val(data.Name);
                        $('#AccountTitle2').parent().addClass('input--filled');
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
function AmountCopy(val) {
    $('#Amount2').parent().addClass('input--filled');
    $("#Amount2").val($("#Amount1").val());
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
                    try {
                        if (data.SpecimenSignatureStamp1 != '') {
                            $('#divsignature-pad-1').css('display', 'block').children().attr('src', data.SpecimenSignatureStamp1);
                            $('#signature-pad-1').css('display', 'none');
                            signaturePad.fromDataURL(data.SpecimenSignatureStamp1);
                            signaturePad.toDataURL(data.SpecimenSignatureStamp1);

                        }
                    }
                    catch (e) {
                    }
                    try {
                        if (data.SpecimenSignatureStamp2 != '') {
                            $('#divsignature-pad-2').css('display', 'block').children().attr('src', data.SpecimenSignatureStamp2);
                            $('#signature-pad-2').css('display', 'none');
                            signaturePad.fromDataURL(data.SpecimenSignatureStamp2);
                            signaturePad.toDataURL(data.SpecimenSignatureStamp2);

                        }
                    }
                    catch (e) {
                    }
                    try {
                        if (data.SpecimenSignatureStamp3 != '') {
                            $('#divsignature-pad-3').css('display', 'block').children().attr('src', data.SpecimenSignatureStamp3);
                            $('#signature-pad-3').css('display', 'none');
                            signaturePad.fromDataURL(data.SpecimenSignatureStamp3);
                            signaturePad.toDataURL(data.SpecimenSignatureStamp3);

                        }
                    }
                    catch (e) {
                    }
                    try {
                        if (data.SpecimenSignatureStamp4 != '') {
                            $('#divsignature-pad-4').css('display', 'block').children().attr('src', data.SpecimenSignatureStamp4);
                            $('#signature-pad-4').css('display', 'none');
                            signaturePad.fromDataURL(data.SpecimenSignatureStamp4);
                            signaturePad.toDataURL(data.SpecimenSignatureStamp4);

                        }
                    }
                    catch (e) {
                    }

                    var AccountTiltle = AccountTitle_ + ":" + accTile;
                    $("#divAlertSignature").show();
                    $('#CustomSignatures').find('#divAlertMessage').html(AccountTiltle);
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
    $('#CustomCashTransferAlert').modal('hide');
}

function FetchByCHEQUE(val) {
    if (val.length < 10 && val.length > 10) {
        if ($("#AccountTitle").val() == '') {
            $("#CollectionCode").val('');
            $('#CustomCashTransferAlert').find('#divAlertMessage').html(MsgRightAccount_);
            $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
        $("#CollectionCode").addClass('input-validation-error');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var AccountTitle = $("#AccountTitle").val();
        var AccountNumberLenght = AccountNumber.length;
        var Number = $("#Acc_Transfer_SlipNo").val();
        if (AccountTitle != "") {
            $.ajax({
                type: "GET",
                url: "FetchByCHEQUE",
                data: { AccountNumber: AccountNumber, Number: Number },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.result == 1) {
                        HidePreLoader();
                        $('#CustomCashTransferAlert').find('#divAlertMessage').html(MsgChequeVerified_);
                        $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
                    }
                    else {
                        $("#Acc_Transfer_SlipNo").val('');
                        HidePreLoader();
                        $('#CustomCashTransferAlert').find('#divAlertMessage').html(data.Msg);
                        $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
            $("#Acc_Transfer_SlipNo").val('');
            $('#CustomCashTransferAlert').find('#divAlertMessage').html(MsgRightAccount_);
            $('#CustomCashTransferAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}
$("#Acc_Transfer_Type").change(function () {
    if ($("#Acc_Transfer_Type").val() == Cheque_ || $("#Acc_Transfer_Type").val() == "Cheque") {
        //$("#Acc_Transfer_SlipNo").prop("onkeyup", true);
        $("#Acc_Transfer_SlipNo").attr("onblur", "FetchByCHEQUE(this.value);");
    }
    else {
        $("#Acc_Transfer_SlipNo").attr("onblur", "");

        //   $("#Acc_Transfer_SlipNo").prop("onkeyup", false);
    }
});