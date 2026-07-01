var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var Dateformate = "";
var _MSTId = "";
$(document).ready(function () {
    $("#MonthlySalaryTransferDateTime").parent().parent().parent().addClass('input--filled');
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
    $(".datepicker").parent().addClass('input--filled');
    $("#DateStart").kendoDatePicker({
        max: moment(new Date()).toDate(),

        // defines the start view
        start: "year",

        // defines when the calendar should return date
        depth: "year",

        // display month and year in the input
        format: "MMMM yyyy",

        // specifies that DateInput is used for masking the input element
        dateInput: true
    }).data("kendoDatePicker").value("");
    $(".datepicker2").parent().addClass('input--filled');
    $(" #MonthlySalaryTransferVoucherCode ,#MonthlySalaryEmployeeID ,#AccountTypeCode ,#AccountGroupCode ,#AccountSubGroupCode ,#IndividualAccountCode").kendoDropDownList({
        filter: "contains",
    });
    if (MonthlySalaryTransferID == "") {
        _MSTId = 0;
    }
    else {
        _MSTId = MonthlySalaryTransferID;
    }

    if (PageView == 'Add') {
        GetMonthlySalaryCountKey();
    }
    
      
    
    BindValidation();
    LoadGridMonthlyTransferDetail(_MSTId);
})

function GetMonthlySalaryCountKey() {
    $.ajax({
        type: "GET",
        url: "GetMonthlySalaryTransferCount",
        dataType: "json",
        success: function (response) {
            $('#MonthlySalaryTransferCode').val(response);
            $('#MonthlySalaryTransferCode').parent().addClass('input--filled');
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

function LoadGridMonthlyTransferDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllMonthlySalaryTransferDetailList',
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
                    $('#MonthlySalaryTransferDetailgrid').data("kendoGrid").dataSource._pristineData.forEach(function (x, y) {
                        TotalAmount = TotalAmount + x.MonthlySalaryTransferAmount;
                    });
                    $('#lbl_TotalAmount').text(TotalAmount);
                    $("#TotalAmount").val(TotalAmount);
                    if ($('#MonthlySalaryTransferDetailgrid .k-grid-content table tr').length == 0)
                        $('#MonthlySalaryTransferDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
        //pageSize: 15
    });
    function onGridDataBound(e) {
        if (e.sender.dataSource.view().length == 0) {
            $('.k-pager-info').hide();
        } else {
            $('.k-pager-info').show();
        }
    }
    $("#MonthlySalaryTransferDetailgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: false,
        noRecords: {
            template: "No data available"
        },
        pageable: {

            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#MonthlyTransferDetailTemplate").html()),
        columns: [
             {
                 field: "MonthlySalaryAccountNo",
                 title: AccCode,
                 width: "200Px",
             },
             {
                 field: "MonthlySalaryAccountTitle",
                 title: Name,
                 width: "200Px",
             },
             {
                 field: "MonthlySalaryTransferAmount",
                 title: Amount,
                 width: "200Px",
             },
             {
                 field: "MonthlySalaryTransferType",
                 title: Type,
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

function SaveMonthlySalaryTransfer() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveMonthlySalryTransferAddEdit',
            data: $("form#frmSaveMonthlySalaryTransfer").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
               
                  $('#AccountNumber2').val('');
                  $('#AccountTitle2').val('');
                  $('#MonthlySalaryEmployeeAmount').val('');
                  LoadGridMonthlyTransferDetail(data.Id);
                  FetchAccountNumber($("#AccountNumber").val());
                if (data.Id < 0 && data.Msg != null) {
                    $('#CustomMonthlyTransAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomMonthlyTransAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomMonthlyTransAlert').find('#btnOk').attr('onclick', 'HideModel()');
                }
                else if (data == 'false') {
                    $('#CustomMonthlyTransAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomMonthlyTransAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomMonthlyTransAlert').find('#btnOk').attr('onclick', 'HideModel()');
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
    window.location.href = '/JournalVoucher/JournalVoucherList';
}

function CompleteSaveCashDeposit(val) {
    $('#CustomMonthlyTransAlert').find('#divAlertMessage').html(SaveMsg);
    $('#CustomMonthlyTransAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomMonthlyTransAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
            LoadGridMonthlyTransferDetail(data.ID);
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
        var _CasDepositType = 'GLAccount';
       
        if (AccountNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccountByJV",
                data: { AccountNumber: AccountNumber, CurrencyID: 166, CashDepositType: _CasDepositType },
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
        var _CasDepositType = 'GLAccount';
       
        if (AccountNumber2 != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByAccountByJV",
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

function GetAccountGroupCode(obj) {
    $("#AccountGroupCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAccountGroupCodes",
            data: { Accountgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#AccountGroupCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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

function GetAccountSubGroupCode(obj) {
    $("#AccountSubGroupCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAccountSubGroupCodes",
            data: { AccountSubgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#AccountSubGroupCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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

function GetIndividualAccountCode(obj) {
    $("#IndividualAccountCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetIndividualAccountCodes",
            data: { AccountSubgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#IndividualAccountCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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
