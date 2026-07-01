var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var AccNumber_ = "";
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
    $(" #CurrencyID, #CashDepositType,#CashDepositProjectCode").kendoDropDownList({
        filter: "contains",
    });
  
    GetCashDepositAccountKey();
       
    BindValidation();
    LoadGridCashDepositAmountDetail(0);
})

function SaveCashDepositAmount() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveCashDepositAccountAddEdit',
            data: $("form#frmSaveCashDepositAccount").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                $('#Amount').val('');
                $('#AccountNumber').val('');
                 $('#AccountTitle').val('');
                LoadGridCashDepositAmountDetail(data.Id);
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

function RedirectToSamepage() {
    window.location.href = '/JournalVoucher/CashDepositAccountAddEdit';
}

function GetCashDepositAccountKey() {
    $.ajax({
        type: "GET",
        url: "GetCashDepositAccountCounts",
        dataType: "json",
        success: function (response) {
            $('#CashDepositAccountCode').val(response);
            $('#CashDepositAccountCode').parent().addClass('input--filled');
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

function LoadGridCashDepositAmountDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllCashDepositAccountDetailList',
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
                    $('#CashDepositAccountDetailgrid').data("kendoGrid").dataSource._pristineData.forEach(function (x, y) {
                        TotalAmount = TotalAmount + x.CashDepositAmount;
                    });
                    $('#lbl_TotalAmount').text(TotalAmount);
                    $("#TotalAmount").val(TotalAmount);
                    if ($('#CashDepositAccountDetailgrid .k-grid-content table tr').length == 0)
                        $('#CashDepositAccountDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#CashDepositAccountDetailgrid").kendoGrid({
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
        rowTemplate: kendo.template($("#CashDepositAccountDetailTemplate").html()),
        columns: [
             {
                 field: "CashDepositProjectCode",
                 title: ProjectCode,
                 width: "200Px",
             },
             {
                 field: "CashDepositProjectTitle",
                 title: ProjectTitle,
                 width: "200Px",
             },
             {
                 field: "CashDepositAccountNo",
                 title: AccCode,
                 width: "200Px",
             },
             {
                 field: "CashDepositAccountTitle",
                 title: Name,
                 width: "200Px",
             },       
             {
                 field: "CashDepositAmount",
                 title: Amount,
                 width: "200Px",
             },             
             {
                 field: "CreatedAt",
                 title: DateTime,
                 width: "200Px",
             },
             {
                 field: " ",
                 title: Action,

             }

        ]
    });
}

function CompleteSaveCashDepositAmount(val) {
    $('#CustomCashDepositAlert').find('#divAlertMessage').html(SaveMsg);
    $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
}

function ConfirmDeleteOrder(obj) {
    var MSTId_ = $(obj).attr('data-ItemId');
    AccNumber_ = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.textContent;;
    $('#CustomAlertCashDepositDelete').find('#divAlertMessage').html(itemDeletemsg);
    $('#CustomAlertCashDepositDelete').find('#btnYes').attr("onclick", "DeleteCashDepositAmount('" + MSTId_ + "')")
    $('#CustomAlertCashDepositDelete').modal('show');
    //  }
}

function DeleteCashDepositAmount(obj) {
    //var AccNum_ = $("#AccountNumber").val();
    $.ajax({
        type: "POST",
        url: 'DeleteCashDepositAmounts',
        data: { Id: obj, Accountnum: AccNumber_ },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            FetchAccountNumber($("#AccountNumber").val());
            LoadGridCashDepositAmountDetail(data.ID);
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
          
            //location.reload();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

