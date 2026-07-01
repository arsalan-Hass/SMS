var Dateformate = "";
var BalanceAmount = 0;
var IssuanceNumber = "";
var IssuanceOrderNo = "";
$(document).ready(function () {
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"

        $(".datepicker").kendoDatePicker({
            format: Dateformate,
            value: new Date()
        });   
    $("#PaymentReceivedDate").parent().parent().parent().addClass('input--filled');
    $('#PaymentReceivedDate').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });
    BindValidation();
    $(".kendo-dropdown-custom").kendoDropDownList({
        filter: "contains",

    });
    GetCode();
    $('#PaymentCurrentAmount').keypress(function (event) {
        return isNumber(event, this)
    });

    $('#PaymentCurrentAmount').bind('blur', function () {
        ValidationAmount($(this).val());
    });
    
    $(".datepicker").parent().addClass('input--filled');

    LoadGridPurchaseDetail(IssuanceOrderNo);
});

function isNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode != 46 || $(element).val().indexOf('.') != -1) && // “.” CHECK DOT, AND ONLY ONE.
      (charCode < 48 || charCode > 57))
        return false;

    return true;
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetPaymentLoanCount",
        dataType: "json",
        success: function (response) {

            $('#PaymentLoanCode').val(response);
            $('#PaymentLoanCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetIssuanceDetailAmount(obj) {
    if (obj.value != "") {
        $('#PaymentPaidAmount').val('0');
        $('#PaymentPaidAmount').parent().addClass('input--filled');

        //$('#PaymentBalanceAmount').val('0');
        //$('#PaymentBalanceAmount').parent().addClass('input--filled');

        //$('#PaymentTotalReceivedAmount').val('0');
        //$('#PaymentTotalReceivedAmount').parent().addClass('input--filled');

        $('#PaymentCurrentAmount').val('0');  
        $('#PaymentCurrentAmount').parent().addClass('input--filled');

        IssuanceNumber = $('#ddIssuanceCode').data("kendoDropDownList").text();
        $.ajax({
            type: "GET",
            url: "GetIssuanceDetailAmount",
            data: { IssuanceNumber: IssuanceNumber },
            dataType: "json",
            success: function (response) {
                if (response != null) {
                    if (response[0].IssuanceProcess == 'Currency') {
                        $('#IssuanceProcess').data("kendoDropDownList").value(Currency);
                        $('#IssuanceProcess').parent().addClass('input--filled');
                    } else if (response[0].IssuanceProcess == 'Approval') {
                        $('#IssuanceProcess').data("kendoDropDownList").value(Approval);
                        $('#IssuanceProcess').parent().addClass('input--filled');
                    } else {
                        $('#IssuanceProcess').data("kendoDropDownList").value(Borrowed);
                        $('#IssuanceProcess').parent().addClass('input--filled');
                    }
                 
                    $('#PaymentTotalIssuance').val(response[0].TotalAmount);
                    $('#PaymentTotalIssuance').parent().addClass('input--filled');

                    $('#PaymentPaidAmount').val(response[0].IssuanceAmountReceived);
                    $('#PaymentPaidAmount').parent().addClass('input--filled');

                    //$('#PaymentCurrentAmount').val(response[0].PaymentCurrentAmount);
                    //$('#PaymentCurrentAmount').parent().addClass('input--filled');

                    $('#PaymentTotalReceivedAmount').val(response[0].PaymentTotalReceivedAmount);
                    $('#PaymentTotalReceivedAmount').parent().addClass('input--filled');

                    $('#PaymentBalanceAmount').val(response[0].PaymentBalanceAmount);
                    $('#PaymentBalanceAmount').parent().addClass('input--filled');

                     LoadGridPurchaseDetail(IssuanceNumber)
                }
                $('#PaymentLoanAlert').modal('hide');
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

function SavePaymentLoan() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSavePaymentLoan").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#PaymentLoanAlert').find('#divAlertMessage').html(data.Msg);
                    $('#PaymentLoanAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#PaymentLoanAlert').find('#divAlertMessage').html(data.Msg);
                    $('#PaymentLoanAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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

function RedirectToList() {
    window.onbeforeunload = null;
    window.location.href = '/PaymentLoan/AddEdit';
}

function ValidationAmount(obj) {
    if ($("#PaymentBalanceAmount").val() > 0) {
        if (parseInt($('#PaymentCurrentAmount').val()) > parseInt($("#PaymentBalanceAmount").val()))
        {
            $('#PaymentLoanAlert').find('#divAlertMessage').html(IssunaceQtyLessGreater);
            $('#PaymentLoanAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#PaymentLoanAlert').find('#btnOk').attr("onclick", "GetIssuanceDetailAmount(IssuanceNumber)");
          
        }
    else{
            var CurrentAmount = $('#PaymentCurrentAmount').val();
            var PaidAmount = $('#PaymentPaidAmount').val();
            var TotalIssunaceAmount = $('#PaymentTotalIssuance').val();
            var ReceivedAmount = parseInt(CurrentAmount, 10) + parseInt(PaidAmount, 10);

            $("#PaymentTotalReceivedAmount").val(ReceivedAmount.toFixed(2));
            $('#PaymentTotalReceivedAmount').parent().addClass('input--filled');

             BalanceAmount = parseInt(TotalIssunaceAmount, 10) - parseInt(ReceivedAmount, 10);
            $("#PaymentBalanceAmount").val(BalanceAmount.toFixed(2));
            $('#PaymentBalanceAmount').parent().addClass('input--filled');
    }
    }
   
        else {
            $('#PaymentCurrentAmount').val('0');
            $("#PaymentBalanceAmount").val(BalanceAmount.toFixed(2));
        }
}

function LoadGridPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetIssuanceItemByMasterId',
                data: function () {
                    return {
                        IssuanceNumber: ID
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

                    if ($('#IssuanceItemgrid .k-grid-content table tr').length == 0)
                        $('#IssuanceItemgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#IssuanceItemLoangrid").kendoGrid({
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
        rowTemplate: kendo.template($("#IssuanceItemLoanTemplate").html()),
        columns: [
           {
               field: "ItemName",
               title: ItemName,
               width:"300px"
           },
          
            {
                field: "UnitMeasures",
                title: UnitMeasures
            },
           {
               field: "Quantity",
               title: Qunatity,
               width: "200px"
              
           },
           {
               field: "Rate",
               title: PORate,
           },
           {
               field: "IssuedByName",
               title: Issuedby
           },
           {
               field: "IssuedToName",
               title: IssuedTo
           },



        ],
    });
}