var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
$(document).ready(function () {
    if (Culture == "Urdu")
    {
        Dateformate = "dd/MM/yyyy";
    }
    else {
        Dateformate = "MM/dd/yyyy"
    }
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
            min: moment(new Date()).subtract(6, 'months').toDate(),
            value: ''
        });
        //$("#CashWithdrawal_Slip").prop("onkeyup", false);
    }
    BindValidation();
    LoadGridCashWithDrawalDetail(CashWithdrawalID_);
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
        $("#AccountNumber").addClass("disablefield");
        $("#AccountTitle").addClass("disablefield");
        $('#btnDone').css('display', 'inline');
    }
    else {
        $(".datepicker2").addClass("pointernone");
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
        $(".notChanged").addClass("disablefield");
        $("#CashWithdrawal_Slip").prop("onkeyup", false);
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
                $('#WithdrawalInstrument_Type').data("kendoDropDownList").text('---Select---');
                $('#CashWithdrawal_Slip').val('');
                $('#Amount').val('');
                LoadGridCashWithDrawalDetail(data.Id);
                FetchAccountNumber($("#AccountNumber").val());
                //if (data.result == 'RPTWDS05' && data != null) {
                //    window.open("/Files/AccountPrint/" + data.result + ".pdf", "_blank");
                //    RedirectToSamepage();
                //}
                if (data.Id < 0 && data.Msg != null) {
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModel2()');
                }
                else if (data == 'false') {
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModel2()');
                }
                else {
                    if ($('#btnDone').css('display') == 'none')
                        $('#btnDone').css('display', 'inline');
                    //HidePreLoader();
                    //ShowAlert('Please Try Again Later');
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
    window.location.href = "/Accounts/CashWithdrawalAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/CashWithdrawalAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/CashWithdrawalList';
}
function RedirectToSamepage() {
    window.location.href = '/Accounts/CashWithdrawalAddEdit';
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
            $("#AccountNumber").val('');
            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(SelectType_);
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
    $('#CustomCashWithdrawalAlert').modal('hide');
}
function FetchByCHEQUE(val) {
    if (val.length < 10 && val.length > 10) {
        if ($("#AccountTitle").val() == '') {
            $("#CollectionCode").val('');
            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(MsgRightAccount_);
            $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
        $("#CollectionCode").addClass('input-validation-error');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();
        var AccountTitle = $("#AccountTitle").val();
        var AccountNumberLenght = AccountNumber.length;
        var Number = $("#CashWithdrawal_Slip").val();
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
                        $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(MsgChequeVerified_);
                        $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
                    }
                    else {
                        $("#CashWithdrawal_Slip").val('');
                        HidePreLoader();
                        $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(data.Msg);
                        $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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
            $("#CashWithdrawal_Slip").val('');
            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(MsgRightAccount_);
            $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}
$("#WithdrawalInstrument_Type").change(function () {
    if ($("#WithdrawalInstrument_Type").val() == Cheque_ || $("#WithdrawalInstrument_Type").val() == "Cheque") {
        //$("#CashWithdrawal_Slip").prop("onkeyup", true);
        $("#CashWithdrawal_Slip").attr("onblur", "FetchByCHEQUE(this.value);");
    }
    else {
        $("#CashWithdrawal_Slip").attr("onblur", "");

        //   $("#CashWithdrawal_Slip").prop("onkeyup", false);
    }
});
function HideModel2() {
    $('#CustomCashWithdrawalAlert').modal('hide');
}
function LoadGridCashWithDrawalDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllCashWithDrawalDetailList',
                data: function () {
                    return {
                        Id: ID
                    };
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();
                    var TotalAmount = 0;
                    $('#CashWithDrawalDetailgrid').data("kendoGrid").dataSource._pristineData.forEach(function (x, y) {
                        TotalAmount = TotalAmount + x.Amount;
                    });
                    $('#lbl_TotalAmount').text(TotalAmount);
                    $("#TotalAmount").val(TotalAmount);
                    if ($('#CashWithDrawalDetailgrid .k-grid-content table tr').length == 0)
                        $('#CashWithDrawalDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of items
            },
            model: {
                fields: {
                    CreatedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    function onGridDataBound(e) {
        if (e.sender.dataSource.view().length == 0) {
            $('.k-pager-info').hide();
        } else {
            $('.k-pager-info').show();
        }
    }
    $("#CashWithDrawalDetailgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: true,
        noRecords: {
            template: "No data available"
        },
        pageable: {

            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#CashWithDrawalDetailTemplate").html()),
        columns: [
             {
                 field: "AccountNumber",
                 title: AccountNumber,
             },
             {
                 field: "AccountTitle",
                 title: AccountTitle,
             },
             {
                 field: "WithdrawalInstrument_Type",
                 title: WithdrawalInstrument_Type,
             },

             {
                 field: "Cheque_SlipNo",
                 title: Cheque_SlipNo,
             },
             {
                 field: "CheckSlip_Date",
                 title: CheckSlip_Date,
             },
             {
                 field: "Amount",
                 title: Amount,
             },
             {
                 field: " ",
                 title: Action,

             }

        ]
    });
}
function AmountCashWithDrawalCopy(val) {
    $('#TotalAmount').parent().addClass('input--filled');
    $("#TotalAmount").val($("#Amount").val());
}


function CompleteSaveCashwithDrawal(val) {
    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(SaveMsg);
    $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'PrintCashWithDrawals(this)');
}

function PrintCashWithDrawals(obj) {
    var _CashWithdrawalCode = $('#CashWithdrawalCode').val();
    // window.open('/IssuanceItem/PrintIssuedItem?IssuedId='+Id );
    $.ajax({
        type: "GET",
        url: 'PrintCashWithDrawalDetail',
        data: { CashWithdrawalCode: _CashWithdrawalCode },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/AccountPrint/" + data.result + ".pdf", "_blank");
            // window.open("/Files/IssuanceItemPrint/" + data + ".pdf", "_blank");
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            RedirectToSamepage();

        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function UpdateItem(obj) {
    $('#UpdateCashWithDrawalAmounts').modal('show');

    $('#CashWithDrawalAccount').val($(obj).parent().parent().children()[0].innerText);
    $('#CashWithDrawalAmount').val($(obj).parent().parent().children()[5].innerText);
    $('#CashWithDrawalDetailID').val($(obj).attr('data-ItemId'));
    $('#CashWithDrawalMasterId').val($(obj).attr('data-MasterID'));
}

function UpdateAmountCashWithDrawal() {
    var _CDDetailID = $('#CashWithDrawalDetailID').val();
    var _CDAmount = $('#CashWithDrawalAmount').val();
    var _CashDepositMasterId = $('#CashWithDrawalMasterId').val();
    var _CashDepositAccount = $('#CashWithDrawalAccount').val();
    var _CashDepositCode = $('#CashWithdrawalCode').val();
    var _CashDepositType = $('#CashWithdrawalType').val();
    if ($('#UpateQuanity').val() != "") {
        $.ajax({
            type: "POST",
            url: 'UpdateAmountCashWithDrawal',
            data: { CWDDetailID: _CDDetailID, CWDMasterID: _CashDepositMasterId, CashWithDrawlAccount: _CashDepositAccount, CashWithDrawlCode: _CashDepositCode, CashWithDrawlType: _CashDepositType, CWDAmount: _CDAmount },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {

                if (data != null) {
                    $('#UpdateCashWithDrawalAmounts').modal('hide');
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
                    LoadGridCashWithDrawalDetail(_CashDepositMasterId);
                    FetchAccountNumber($("#AccountNumber").val());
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