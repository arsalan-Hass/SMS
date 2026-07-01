var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');
    $(" #CurrencyID, #CashDepositType,#CompanyType").kendoDropDownList({
        filter: "contains",
    });

    if (CashDepositID_ == '' || CashDepositID_ == '0') {
        GetCashDepositKey();
    }
    else {
        EditFormCheck();
    }
    BindValidation();
    LoadGridCashDepositDetail(CashDepositID_);
})
function EditFormCheck() {
    if (PageType_ == 'edit') {
        // $("#CashDepositDetailsSave").hide();
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#AccountNumber").addClass("disablefield");
        $("#CashDeposit_Slip").prop("readonly", false);
        $("#Narration").prop("readonly", false);
        $("#Amount").prop("readonly", false);
        $("#CashDepositCode").addClass("disablefield");
        $("#AccountTitle").addClass("disablefield");
        $("#CashDeposit_DateTime").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("pointernone");
        FetchAccountNumber($("#AccountNumber").val());
        $('#btnDone').css('display', 'inline');
    }
    else {
        $("#CashDepositDetailsSave").hide();
        $("#AccountNumber").prop("readonly", true);
        $("#AccountNumber").prop("onkeyup", false);
        $("#CashDeposit_Slip").prop("readonly", true);
        $("#Narration").prop("readonly", true);
        $("#Amount").prop("readonly", true);
        $("#Narration").addClass("disablefield");
        $("#Amount").addClass("disablefield");
        $("#CashDeposit_Slip").addClass("disablefield");
        $("#AccountNumber").addClass("disablefield");
        $("#CashDepositCode").addClass("disablefield");
        $("#AccountTitle").addClass("disablefield");
        $("#CashDeposit_DateTime").addClass("disablefield");
        $(".kendo-dropdown-custom").addClass("pointernone");
    }
}
function SaveCashDeposit() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'CashDepositAddEdit',
            data: $("form#frmSaveCashDeposit").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                $('#CashDeposit_Slip').val('');
                $('#Amount').val('');
                LoadGridCashDepositDetail(data.Id);
                FetchAccountNumber($("#AccountNumber").val());
                //if (data.result == 'RPTCAS04' && data != null) {
                //    window.open("/Files/AccountPrint/" + data.result + ".pdf", "_blank");
                //    RedirectToSamepage();
                //}
                if (data.Id < 0 && data.Msg != null) {
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'HideModel()');
                }
                else if (data == 'false') {
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'HideModel()');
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
    window.location.href = "/Accounts/CashDepositAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Accounts/CashDepositAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/Accounts/CashDepositList';
}
function RedirectToSamepage() {
    window.location.href = '/Accounts/CashDepositAddEdit';
}
function GetCashDepositKey() {
    $.ajax({
        type: "GET",
        url: "GetCashDepositCount",
        dataType: "json",
        success: function (response) {
            $('#CashDepositCode').val(response);
            $('#CashDepositCode').parent().addClass('input--filled');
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
        var Index = $("#CashDepositType").data("kendoDropDownList");
        if (Index.selectedIndex != 0) {
            var AccountNumber = $("#AccountNumber").val();
            var CurrencyID = $("#CurrencyID").val();
            var CashDepositType = $("#CashDepositType").val();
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
            $("#AccountNumber").val('')
            $('#CustomCashDepositAlert').find('#divAlertMessage').html(SelectType_);
            $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'HideModel()');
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
function HideModel() {
    $('#CustomCashDepositAlert').modal('hide');
}

function LoadGridCashDepositDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllCashDepostDetailList',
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
                    $('#CashDepositDetailgrid').data("kendoGrid").dataSource._pristineData.forEach(function (x, y) {
                        TotalAmount = TotalAmount + x.Amount;
                    });
                    $('#lbl_TotalAmount').text(TotalAmount);
                    $("#TotalAmount").val(TotalAmount);
                    if ($('#CashDepositDetailgrid .k-grid-content table tr').length == 0)
                        $('#CashDepositDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#CashDepositDetailgrid").kendoGrid({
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
        rowTemplate: kendo.template($("#CashDepositDetailTemplate").html()),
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
                 field: "CashDeposit_Slip",
                 title: CashDeposit_Slip,
             },
             {
                 field: "Amount",
                 title: Amount,
             },
             //{
             //    field: " ",
             //    title: Action,

             //}

        ]
    });
}

function AmountCashDepositCopy(val) {
        $('#TotalAmount').parent().addClass('input--filled');
        $("#TotalAmount").val($("#Amount").val());       
}

function CompleteSaveCashDeposit(val) {
    $('#CustomCashDepositAlert').find('#divAlertMessage').html(SaveMsg);
    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'PrintCashDeposits(this)');
}

function PrintCashDeposits(obj) {
    var _CashDepositCode = $('#CashDepositCode').val();
    // window.open('/IssuanceItem/PrintIssuedItem?IssuedId='+Id );
    $.ajax({
        type: "GET",
        url: 'PrintCashDepositDetail',
        data: { CashDepositCode: _CashDepositCode },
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
    $('#UpdateAmounts').modal('show');

    $('#CashDepositAccount').val($(obj).parent().parent().children()[0].innerText);
    $('#CashDepositAmount').val($(obj).parent().parent().children()[3].innerText);
    $('#CashDepositDetailID').val($(obj).attr('data-ItemId'));
    $('#CashDepositMasterId').val($(obj).attr('data-MasterID'));
}

function UpdateAmount() {
    var _CDDetailID = $('#CashDepositDetailID').val();
    var _CDAmount = $('#CashDepositAmount').val();
    var _CashDepositMasterId = $('#CashDepositMasterId').val();
    var _CashDepositAccount = $('#CashDepositAccount').val();
    var _CashDepositCode = $('#CashDepositCode').val();
    var _CashDepositType = $('#CashDepositType').val();
    if ($('#UpateQuanity').val() != "") {
        $.ajax({
            type: "POST",
            url: 'UpdateAmountCashdeposit',
            data: { CDDetailID: _CDDetailID, CDMasterID: _CashDepositMasterId, CashDepositAccount: _CashDepositAccount, CashDepositCode: _CashDepositCode, CashDepositType: _CashDepositType, CDAmount: _CDAmount },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {

                if (data != null) {
                    $('#UpdateAmounts').modal('hide');
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'HideModel()');
                    LoadGridCashDepositDetail(_CashDepositMasterId);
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
