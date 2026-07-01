var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var Dateformate = "";
var _MSTId = "";
$(document).ready(function () {
    $("#CashInterAccountTransferProjectCode").kendoDropDownList({
        filter: "contains",
    });
    $("#CashInterAccountTransferDateTime").parent().parent().parent().addClass('input--filled');
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');
    
    
    if (CashInterAccountTransferID == "") {
        _MSTId = 0;
    }
    else {
        _MSTId = CashInterAccountTransferID;
    }

    if (PageView == 'Add') {
        GetCashInterAccTransCountKey();
    }
    
      
    
    BindValidation();
    LoadGridCashInterAccountTransferDetail(_MSTId);
})

function GetCashInterAccTransCountKey() {
    $.ajax({
        type: "GET",
        url: "GetCashInterAccountTransferCounts",
        dataType: "json",
        success: function (response) {
            $('#CashInterAccountTransferCode').val(response);
            $('#CashInterAccountTransferCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}

function LoadGridCashInterAccountTransferDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllCashInterAccountTransferDetailList',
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
                    $('#CashInterAccountTransferDetailgrid').data("kendoGrid").dataSource._pristineData.forEach(function (x, y) {
                        TotalAmount = TotalAmount + x.CashInterAccountTransferAmount;
                    });
                    $('#lbl_TotalAmount').text(TotalAmount);
                    $("#TotalAmount").val(TotalAmount);
                    if ($('#CashInterAccountTransferDetailgrid .k-grid-content table tr').length == 0)
                        $('#CashInterAccountTransferDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#CashInterAccountTransferDetailgrid").kendoGrid({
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
        rowTemplate: kendo.template($("#CashInterAssTransDetailTemplate").html()),
        columns: [
             {
                 field: "CashInterAccountTransferProjectCode",
                 title: ProjectCode,
                 width: "200Px",
             },
             {
                 field: "CashInterAccountTransferProjectTitle",
                 title: ProjectTitle,
                 width: "200Px",
             },
             {
                 field: "CashInterAccountTransferAccountNo",
                 title: AccCode,
                 width: "200Px",
             },
             {
                 field: "CashInterAccountTransferAccountTitle",
                 title: Name,
                 width: "200Px",
             },
             {
                 field: "CashInterAccountTransferDetailNarration",
                 title: Narration,
                 width: "200Px",
             },
             {
                 field: "CashInterAccountTransferType",
                 title: Type,
                 width: "200Px",
             },
             {
                 field: "CashInterAccountTransferAmount",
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

function SaveCashInterAccTransfer() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveCashInterAccountTransferAddEdit',
            data: $("form#frmSaveCashInterAccountTransfer").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
               
                  $('#AccountNumber2').val('');
                  $('#AccountTitle2').val('');
                  $('#MonthlySalaryEmployeeAmount').val('');
                  LoadGridCashInterAccountTransferDetail(data.Id);
                  FetchAccountNumber($("#AccountNumber").val());
                if (data.Id < 0 && data.Msg != null) {
                    $('#CustomCashInterAccTransAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashInterAccTransAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashInterAccTransAlert').find('#btnOk').attr('onclick', 'HideModel()');
                }
                else if (data == 'false') {
                    $('#CustomCashInterAccTransAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashInterAccTransAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashInterAccTransAlert').find('#btnOk').attr('onclick', 'HideModel()');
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

function RedirectToList() {
    window.location.href = '/JournalVoucher/CashInterAccountTransferAddEdit';
}

function CompleteSaveCashInterAccTrans(val) {
    $('#CustomCashInterAccTransAlert').find('#divAlertMessage').html(SaveMsg);
    $('#CustomCashInterAccTransAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomCashInterAccTransAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
}

function ConfirmDeleteOrder(obj) {
    
    var MSTId_ = $(obj).attr('data-ItemId');

    $('#CustomAlertMSTDelete').find('#divAlertMessage').html(itemDeletemsg);
    $('#CustomAlertMSTDelete').find('#btnYes').attr("onclick", "DeleteMonthlySalaryTransfer('" + MSTId_ + "')")
    $('#CustomAlertMSTDelete').modal('show');
    //  }
}

function DeleteMonthlySalaryTransfer(obj) {
    var AccNum_ = $("#AccountNumber").val();
    $.ajax({
        type: "POST",
        url: 'DeleteMonthlySalaryTransfers',
        data: { Id: obj, Accountnum: AccNum_ },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            FetchAccountNumber($("#AccountNumber").val());
            LoadGridCashInterAccountTransferDetail(data.ID);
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

function FetchAccountNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var AccountNumber = $("#AccountNumber").val();      
        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccountInterTransfer",
                data: { AccountNumber: AccountNumber, CurrencyID: 166 },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                        $('#AccountTitle').val(data.Name);
                        $('#AccountTitle').parent().addClass('input--filled');
                        $('#MonthlySalaryTransferBalance').val(data.AccountBalance);
                        $('#MonthlySalaryTransferBalance').parent().addClass('input--filled');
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
            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomCashWithdrawalAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
        }
    }
}

function FetchAccountNumber2(val) {
    if (val.length < 10) {
        $('#AccountTitle2').val('');
    }
    else {
        var AccountNumber2 = $("#AccountNumber2").val();       
        if (AccountNumber2 != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccountInterTransfer",
                data: { AccountNumber: AccountNumber2, CurrencyID: 166},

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
