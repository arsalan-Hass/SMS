var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
$(document).ready(function () {
    if (Culture == "ur-PK")
    { Dateformate = "dd/MM/yyyy"; }
    else
    {
        Dateformate = "MM/dd/yyyy"
    }
    //$(".datepicker").kendoDatePicker({
    //    format: Dateformate,
    //    value: new Date()
    //});

    //$(".datepicker2").kendoDatePicker({
    //    dateInput: false,
    //});

    //$(".datepicker").parent().addClass('input--filled');
    //$(".datepicker2").parent().addClass('input--filled');

    //if (FeeCollectionID_ == '') {
    //    $('#CurrencyID').val('166');
    //    GetFeeCollectionKey();
    //}

    $(" #CurrencyID, #CollectType,#FeeType,#FeeHead").kendoDropDownList({
        filter: "contains",
    });

    //$("#DateStart2").kendoDatePicker({
    //    max: moment(new Date()).add('years', 1).toDate(),

    //    // defines the start view
    //    start: "decade",

    //    // defines when the calendar should return date
    //    depth: "year",

    //    // display month and year in the input
    //    format: "MMMM yyyy",

    //    // specifies that DateInput is used for masking the input element
    //    dateInput: true,
    //}).data("kendoDatePicker").value("");

    //$("#DateEnd,#DateStart", "#DateEnd2,#DateStart2").parent().parent().parent().addClass('input--filled');
    ////$("##DateEnd,#DateStart").parent().addClass('input--filled');
    //$(".datepicker").parent().addClass('input--filled');
    //$('#DateEnd,#DateStart', "#DateEnd2,#DateStart2").keypress(function (e) {
    //    if (e.which < 37 || e.which > 40)
    //        e.preventDefault();
    //});

    if (FeeCollectionID_ != '0' && FeeCollectionID_ != '') {
        EditFormCheck();
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).add(3, 'year').toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: ''
        });
    }
    else {
        GetFeeCollectionKey();
        $("#CreatedAt", "#FeeFromDate", "#FreeToDate").parent().parent().parent().addClass('input--filled');
        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).add(3, 'year').toDate(),
            min: moment(new Date()).subtract(100, 'years').toDate(),
            value: ''
        });
        $("#ChequeDate").parent().parent().parent().addClass('input--filled');

        $(".datepicker2").kendoDatePicker({
            format: Dateformate,
            max: moment(new Date()).toDate(),
            min: moment(new Date()).subtract(6, 'months').toDate(),
            value: ''
        });
    }

    BindValidation();
})

function EditFormCheck() {
    if (AccountNumber_ != '') { $("#Div_CardChequeNo").show(); }

    if (PageType_ == 'edit') {
        $("#AccountNumber").addClass("disablefield");
        $("#CollectionCode").addClass("disablefield");
        $("#StudCode").addClass("disablefield");
        $("#StudName").addClass("disablefield");
        $("#StudClass").addClass("disablefield");

        $("#CollectionCode").prop("readonly", true);
        $("#CollectionCode").prop("onkeyup", false);
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#FeeCollectionDetailsSave").show();
        $('#CollectType').prop("readonly", true);
        $("#CardChequeNo").prop("readonly", true);
        // $('#FeeType').attr("disabled", true);
        $('#CurrencyID').prop("readonly", true);
        $("#Amount").prop("readonly", false);
        $("#StudCode").prop("readonly", true);
        $("#Remarks").prop("readonly", false);
        $("#StudCode").prop("onkeyup", false);
        $(".notChangedR").addClass("pointernone");

        FetchStudentCode($('#StudCode').val());

        if ($("#CollectType").val() == Cash_) {
            $("#changename").text(CodeNumber_ + "#");
            $("#changename").attr("data-content", CodeNumber_ + "#");
            $("#Div_CardChequeNo").hide();
            $("#div_ChequeDataAccount").hide();
            $("#div_ChequeDate").hide();
            $("#CustomSignatures_Btn").hide();
        }
        else if ($("#CollectType").val() == POS_) {
            $("#changename").text(POS_ + "#");
            $("#changename").attr("data-content", POS_ + "#");
            $("#Div_CardChequeNo").show();
            $("#div_ChequeDataAccount").show();
            $("#div_ChequeDate").hide();
            $("#CustomSignatures_Btn").hide();
        }
        else if ($("#CollectType").val() == Cheque_) {
            $("#changename").text(Cheque_ + "#");
            $("#changename").attr("data-content", Cheque_ + "#");
            $("#Div_CardChequeNo").show();
            $("#div_ChequeDate").show();
            $("#div_ChequeDataAccount").show();
            $("#CustomSignatures_Btn").show();
        }
    }
    else {
        $(".notChanged").addClass("disablefield");
        $("#FeeFromDate").prop("readonly", true);
        $("#FreeToDate").prop("readonly", true);
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#FeeCollectionDetailsSave").hide();
        $('#CollectType').attr("disabled", true);
        $("#CardChequeNo").prop("readonly", true);
        $('#FeeType').attr("disabled", true);
        $('#CurrencyID').attr("disabled", true);
        $("#Amount").prop("readonly", true);
        $("#StudCode").prop("readonly", true);
        $("#Remarks").prop("readonly", true);
        $("#StudCode").prop("onkeyup", false);
        $("#Div_CardChequeNo").show();
        $(".kendo-dropdown-custom ").addClass("pointernone");
        

        if ($('#CollectType').val() == Cash_) {
            $("#changename").text(CodeNumber_ + "#");
            $("#changename").attr("data-content", CodeNumber_ + "#");
            $("#Div_CardChequeNo").hide();
            $("#div_ChequeDataAccount").hide();
            $("#div_ChequeDate").hide();
            $("#CustomSignatures_Btn").hide();           
        }
        else if ($('#CollectType').val() == POS_) {
            $("#changename").text(POS_ + "#");
            $("#changename").attr("data-content", POS_ + "#");
            $("#AccountNumber").addClass("disablefield");
            $("#AccountNumber").prop("readonly", true);
            $("#AccountNumber").prop("onkeyup", false);
            $("#CollectionCode").attr("onkeyup", "FetchByPOS(this.value);");
            $("#Div_CardChequeNo").show();
            $("#div_ChequeDataAccount").show();
            $("#div_ChequeDate").hide();
            $("#CustomSignatures_Btn").hide();
        }
        else if ($('#CollectType').val() == Cheque_) {
            $('#AccountTitle').attr("data-required", true);
            $("#AccountNumber").prop("readonly", false);
            $("#AccountNumber").prop("onkeyup", true);
            $("#AccountNumber").attr("onkeyup", "FetchAccountNumber(this.value);");
            $("#CollectionCode").attr("onkeyup", "FetchByCHEQUE(this.value);");
            $("#AccountNumber").removeClass("disablefield");
            $("#changename").text(Cheque_ + "#");
            $("#changename").attr("data-content", Cheque_ + "#");
            $("#Div_CardChequeNo").show();
            $("#div_ChequeDate").show();
            $("#div_ChequeDataAccount").show();
            $("#CustomSignatures_Btn").show();
        }
    }
}
function SaveFeeCollection() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'FeeCollectionAddEdit',
            data: $("form#frmSaveFeeCollection").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.FeeCollectCode != '') {
                    $('#FeeCollectionCode').val(data.FeeCollectCode);
                }
                if (data.Msg != null && data.result > 1) {
                    $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.Msg != null && data.result == 'RPTFEE01') {
                    window.open("/Files/AccountPrint/" + data.result + ".pdf", "_blank");
                    $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.Msg != null && data.result != 1) {
                    $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
    window.location.href = "/Accounts/FeeCollectionAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/FeeCollectionAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/FeeCollectionList';
}
function GetFeeCollectionKey() {
    $.ajax({
        type: "GET",
        url: "GetFeeCollectionCount",
        dataType: "json",
        success: function (response) {
            $('#FeeCollectionCode').val(response);
            $('#FeeCollectionCode').parent().addClass('input--filled');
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
        $('#AccountBalance').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var CurrencyID = $("#CurrencyID").val();
        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccount",
                data: { AccountNumber: AccountNumber, CurrencyID: CurrencyID, CashDepositType: 'CUAccount' },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.Name != null) {
                        $('#AccountTitle').val(data.Name);
                        $('#AccountTitle').parent().addClass('input--filled');
                        $('#AccountBalance').val(data.AccountBalance);
                        $('#AccountBalance').parent().addClass('input--filled');
                        $('#StudCode').val(data.FieldCode);
                        $('#StudCode').parent().addClass('input--filled');
                        FetchStudentCode($('#StudCode').val());
                    }

                    else {
                        HidePreLoader();
                        $('#AccountTitle').val('');
                        $('#AccountBalance').val('');
                        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(MsgRightAccount_);
                        $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}

function FetchStudentCode(val) {
    if (val.length < 7) {
        $('#StudName').val('');
    }
    else {
        var Number = $("#StudCode").val();

        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByStudentCode",
                data: { Number: Number },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != "") {
                        $('#StudName').val(data.Name);
                        $('#StudName').parent().addClass('input--filled');

                        $('#StudClass').val(data.CurrentClass);
                        $('#StudClass').parent().addClass('input--filled');

                        $('#Gender').val(data.Gender);
                        $('#Gender').parent().addClass('input--filled');

                        $('#FatherName').val(data.FatherName);
                        $('#FatherName').parent().addClass('input--filled');

                        //$('#AdmissionDate').val(data.AdmissionDate);
                        //$('#AdmissionDate').parent().addClass('input--filled');

                        $("#AdmissionDate").kendoDatePicker({
                            format: "dd/MM/yyyy",
                            dateInput: false,
                            value: data.AdmissionDate
                        });
                        $(".datepicker").parent().addClass('input--filled');                        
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

function FetchByCHEQUE(val) {
    if (val.length < 10 && val.length > 10) {
        if ($("#AccountTitle").val() == '') {
            $("#CollectionCode").val('');
            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(MsgRightAccount_);
            $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
        $("#CollectionCode").addClass('input-validation-error');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var AccountTitle = $("#AccountTitle").val();
        var AccountNumberLenght = AccountNumber.length;
        var Number = $("#CollectionCode").val();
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
                        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(MsgChequeVerified_);
                        $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
                    }
                    else {
                        $("#CollectionCode").val('');
                        HidePreLoader();
                        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(data.Msg);
                        $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
            $("#CollectionCode").val('');
            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(MsgRightAccount_);
            $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}
function FetchByPOS(val) {
    if (val.length < 10) {
        $('#AccountNumber').val('');
        $('#AccountTitle').val('');
        $('#AccountBalance').val('');
        $('#StudCode').val('');
        $('#StudName').val('');
        $('#StudClass').val('');
    }
    else {
        var CollectionCode = $("#CollectionCode").val();
        var Type = $("#CollectType").val();
        if (CollectionCode != "") {
            $("#StudCode").removeClass("disablefield");
            $("#StudName").removeClass("disablefield");
            $("#StudClass").removeClass("disablefield");          

            $.ajax({
                type: "GET",
                url: "FetchByPOS",
                data: { Number: CollectionCode },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != null) {
                        $('#AccountNumber').val(data.FeeCollections.AccountNumber);
                        $('#AccountNumber').parent().addClass('input--filled');
                        $('#AccountTitle').val(data.AccountTitle);
                        $('#AccountTitle').parent().addClass('input--filled');
                        $('#AccountBalance').val(data.AccountBalance);
                        $('#AccountBalance').parent().addClass('input--filled');

                        $('#StudCode').val(data.FeeCollections.StudCode);
                        $('#StudCode').parent().addClass('input--filled');
                        $('#StudName').val(data.FeeCollections.StudName);
                        $('#StudName').parent().addClass('input--filled');
                        $('#StudClass').val(data.FeeCollections.StudClass);
                        $('#StudClass').parent().addClass('input--filled');
                        if ($('#StudCode').val() != "") {
                            $("#StudCode").addClass("disablefield");
                            $("#StudName").addClass("disablefield");
                            $("#StudClass").addClass("disablefield");
                        }
                    }

                    else {
                        HidePreLoader();
                        $('#AccountNumber').val('');
                        $('#AccountTitle').val('');
                        $('#AccountBalance').val('');
                        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(MsgRightAccount_);
                        $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
$("#CollectType").change(function () {
    $('#AccountNumber').val("");
    $('#AccountTitle').val("");
    $('#StudName').val("");
    $('#StudCode').val("");
    $('#StudClass').val("");
    if ($(this).val() == Cash_) {
        $("#changename").text(CodeNumber_ + "#");
        $("#changename").attr("data-content", CodeNumber_ + "#");
        $("#Div_CardChequeNo").hide();
        $("#div_ChequeDataAccount").hide();
        $("#div_ChequeDate").hide();
        $("#CustomSignatures_Btn").hide();
    }
    else if ($(this).val() == POS_) {
        $("#changename").text(POS_ + "#");
        $("#changename").attr("data-content", POS_ + "#");
        $("#AccountNumber").addClass("disablefield");
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onblur", false);
        $("#CollectionCode").attr("onblur", "FetchByPOS(this.value);");
        $("#Div_CardChequeNo").show();
        $("#div_ChequeDataAccount").show();
        $("#div_ChequeDate").hide();
        $("#CustomSignatures_Btn").hide();
    }
    else if ($(this).val() == Cheque_) {
        $('#AccountTitle').attr("data-required", true);
        $("#AccountNumber").prop("readonly", false);
        $("#AccountNumber").prop("onkeyup", true);
        $("#AccountNumber").attr("onblur", "FetchAccountNumber(this.value);");
        $("#CollectionCode").attr("onblur", "FetchByCHEQUE(this.value);");
        $("#AccountNumber").removeClass("disablefield");
        $("#changename").text(Cheque_ + "#");
        $("#changename").attr("data-content", Cheque_ + "#");
        $("#Div_CardChequeNo").show();
        $("#div_ChequeDate").show();
        $("#div_ChequeDataAccount").show();
        $("#CustomSignatures_Btn").show();
    }
    else {
        $("#Div_CardChequeNo").hide();
        $("#div_ChequeDataAccount").hide();

        $('#AccountTitle').attr("data-required", false);
    }
});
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
function checkStudCode(val) {
    if (val.length < $('#StudCode').attr('maxlength')) {
        $('#StudCode').addClass('input-validation-error');
        $('#StudCode').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + InvalidCode + "</small></span>").insertAfter($('#StudCode').siblings("label"))
        return false;
    }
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

$("#FeeType").change(function () {
    if ($(this).val() == 'Admission') {
        $("#div_DateEnd2").show();
        $("#div_DateStart2").show();
        $("#div_DateStart").hide();
        $("#div_DateEnd").hide();
    }
    else if ($(this).val() == 'Monthly') {
        $("#div_DateEnd").show();
        $("#div_DateStart").show();
        $("#div_DateStart2").hide();
        $("#div_DateEnd2").hide();
    }
});

$("#DateStart2").keydown(function () {
    var datePicker = $("#DateStart2").data("kendoDatePicker");
    // add one day
    var date = new Date(datePicker.value())
    $("#DateEnd2").kendoDatePicker({
        value: moment(new Date(date)).add('years', 1).toDate(),
        format: "MMMM yyyy",
    });
});

$("#CardChequeNo").keydown(function () {
    var datePicker = $("#DateStart2").data("kendoDatePicker");
    // add one day
    var date = new Date(datePicker.value())
    $("#DateEnd2").kendoDatePicker({
        value: moment(new Date(date)).add('years', 1).toDate(),
        format: "MMMM yyyy",
    });
});
//function FetchByPos(val) {
//    if ($("#CollectType").val() == 'PosCard') {
//        if (val.length < 10) {
//            $('#StudName').val('');
//        }
//        else {
//            var Number = $("#CardChequeNo").val();

//            if (AccountNumber != "") {
//                $.ajax({
//                    type: "GET",
//                    url: "GetFetchData",
//                    data: { Number: Number, Type: 'Pos' },
//                    dataType: "json",
//                    beforeSend: function () {
//                        ShowPreLoader();
//                    },
//                    success: function (data) {
//                        if (data.AccountTitle != "") {
//                            $('#AccountNumber').val(data.AccountNumber);
//                            $('#AccountNumber').parent().addClass('input--filled');
//                            $('#AccountTitle').val(data.AccountTitle);
//                            $('#AccountTitle').parent().addClass('input--filled');
//                        }

//                        else {
//                            HidePreLoader();
//                            ShowAlert('Please Try Again Later');
//                        }
//                    },
//                    complete: function () {
//                        _flagFormChanged = false;
//                        HidePreLoader();
//                    },
//                    error: function (xhr, status, error) {
//                        HidePreLoader();
//                        var err = eval("(" + xhr.responseText + ")");
//                        console.log(err.message);
//                    }
//                });
//            }
//        }
//    }
//}
function HideModelCustomCashDepositAlert() {
    $('#CustomFeeCollectionAlert').modal('hide');
}
function CustomSignatures() {
    var accNo = $("#AccountNumber").val();
    var accTile = $("#AccountTitle").val();

    if (accNo == '' || accTile == '') {
        $('#CustomSignatures2').find('#divAlertMessageSignature').html(MsgAccountExitsNot_);
        $("#divAlertMessageSignature").show();
        $("#divAlertSignature2").hide();
        $('#CustomSignatures2').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomSignatures2').find('#btnOkSignature').attr('onclick', 'hidemodel()');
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
                    $("#divAlertSignature2").show();
                    $('#CustomSignatures2').find('#divAlertMessageSignature').html(AccountTiltle);
                    $('#CustomSignatures2').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomSignatures2').find('#btnOkSignature').attr('onclick', 'hidemodel()');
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
    $('#CustomSignatures2').modal('hide');
}

document.getElementById("CollectType").tabIndex = 1;
document.getElementById("FeeCollectionCode").tabIndex = 2;
document.getElementById("FeeCollect_Date").tabIndex = 3;
document.getElementById("CurrencyID").tabIndex = 4;
document.getElementById("StudCode").tabIndex = 5;
document.getElementById("StudName").tabIndex = 6;
document.getElementById("FatherName").tabIndex = 7;
document.getElementById("StudClass").tabIndex = 8;
document.getElementById("AdmissionDate").tabIndex = 9;
document.getElementById("FeeHead").tabIndex = 10;
document.getElementById("FeeType").tabIndex = 11;
document.getElementById("FeeFromDate").tabIndex = 12;
document.getElementById("FreeToDate").tabIndex = 13;
document.getElementById("Amount").tabIndex = 14;
document.getElementById("Remarks").tabIndex = 15;


