var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
$(document).ready(function () {
   
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    
    if (OrderDate == "")
        SelectedDate = new Date();
    else
        SelectedDate = OrderDate.split(' ')[0];
        
    if (OrderId == "")
        _PendingOrderId = 0;
    else
        _PendingOrderId = OrderId;

    $("#ExpenseUtility,#ExpensePaymentTitle, #RequestBy, #Department  ,#SupplierId ,#Section ,#ExpenseReqNo").kendoDropDownList({
        filter: "contains",
    });
   
    
    $("#LabelItemService").attr("data-content", POItemName)
    $(".datepicker").kendoDatePicker({
  
        format: Dateformate,
        value: SelectedDate,
        disableDates: function (date) {
            var Prevdate = new Date();
            Prevdate.setDate(Prevdate.getDate() - 1);

            if (date < Prevdate) {
                return true;
            } else {
                return false;
            }
        },
        Culture:("en-US") //Set culture,
        
    });

    $(".datepicker").parent().addClass('input--filled');
    $('#RequestQuantity').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#PaymentAmount').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    if (PageView == 'Add')
        GetRequestNo();
    else
    {
        $('#PaymentAmount').val('').parent().removeClass('input--filled');
        $('#RequestQuantity').val('').parent().removeClass('input--filled');
        $('#btnDone').css('display', 'inline');
    }
     LoadGridPurchaseDetail(_PendingOrderId);
    

})

function SaveExpensePayment() {
    if (validateData()) {
        window.onbeforeunload = null; 
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmExpensePayment").serialize(),
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                $('#ExpensePaymentTitle').val('').data("kendoDropDownList").text("---Select---");
                $('#PaymentAmount').val('').parent().removeClass('input--filled');                
                $('#ListItemUtility').val('').parent().removeClass('input--filled');

                LoadGridPurchaseDetail(data);
                if ($('#btnDone').css('display') == 'none')
                    $('#btnDone').css('display','inline');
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

function LoadGridPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllRequestExpensePaymentDetailList',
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

                    if ($('#PurchaseDetailgrid .k-grid-content table tr').length == 0)
                        $('#PurchaseDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#PurchaseDetailgrid").kendoGrid({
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
        rowTemplate: kendo.template($("#PurchaseDetailTemplate").html()),
        columns: [
            {
                field: "ExpenseHeadTitle",
                title: POItemName,
            },
            {
                field: "ExpenseHeadTypes",
                title: ExpenseHeadType,
            },           
            {
                field: "ExpensePaymentDetail",
                title: PORate,              
            },
            {
                field: "ExpensePaymentAmount",
                title: TotalRate,
            },
            {
                field: " ",
                title: Action,
                
            }

        ]
    });
}

function CompleteOrder() {
    var OrderNo = $('#RequestNumber').val();
    if (CultureType == 'ur-PK')
        $('#CustomItemAlert').find('#divAlertMessage').html(OrderMsg + ' ' + OrderNo);
    else
        $('#CustomItemAlert').find('#divAlertMessage').html(OrderNo + ' ' + OrderMsg);

   
   
    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomItemAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
}

function GetRequestNo() {
    $.ajax({
        type: "GET",
        url: "GetReqExpensePaymentCount",
        dataType: "json",
        success: function (response) {
            $('#RequestNumber').val(response);
            $('#RequestNumber').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetUtilityList(obj) {
    if (obj.value != "") {
        var ID = $(obj).val();
    $.ajax({
        type: "GET",
        url: "GetUtilityList",
        data: { Id: ID },
        dataType: "json",
        success: function (response) {
            if (response != null) {
                $('#ListItemUtility').val(response.ExpenseHeadUtilityNo);                   
            }
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
         GetLastPaymentExpenseNum(ID)
}
}

function OnlyIntNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (
      
      (charCode < 46 || charCode > 57))
        return false;

    return true;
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
    //window.location.href = '/PurchaseOrder/PurchaseOrderList';
    location.reload();
}


function PendingOrderUpdate(obj) {
   
                $('#CustomItemAlert').find('#divAlertMessage').html(ConfirmPendingOrderMsg);
                $('#CustomItemAlert').find('#btnOk').attr("onclick", "RedirectToList()")
                $('#CustomItemAlert').modal('show');
         
}

function ConfirmDeleteOrder(obj) {
    

    var ItemId = $(obj).attr('data-ItemId');

    $('#ConfirmAlertOrder').find('#divAlertMessage').html(itemDeletemsg);
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "DeleteExpensePayment('" + ItemId + "')")
    $('#ConfirmAlertOrder').modal('show');
    //  }
}

function DeleteExpensePayment(obj) {
    $.ajax({
        type: "POST",
        url: 'DeleteExpensePaymentTitle',
        data: { Id: obj },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {

        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
                location.reload();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}
function GetEmployee(ID) {
    //var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployeeByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                
                $("#RequestBy").kendoDropDownList({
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

function GetItemDepartmentWise(obj) {
    if ($('#IssuanceProcess').val() == '2')
    {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetItemByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {

                $("#ExpensePaymentTitle").kendoDropDownList({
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
    GetEmployee(ID);
    }
    
}

function GetLastPaymentExpenseNum(ID) {
    $('#LastPaymentNum').val('');
    $('#LastPaymentDate').val('');
    $('#LastPaymentAmount').val('');
    $.ajax({
        type: "GET",
        url: "GetLastPaymentExpenseNum",
        data: { Id: ID },
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                $('#LastPaymentNum').val(response[0].EPRequestNumber);
                $('#LastPaymentNum').parent().addClass('input--filled');

                $('#LastPaymentDate').val(response[0].ModifiedDate);
                $('#LastPaymentDate').parent().addClass('input--filled');             

                $('#LastPaymentAmount').val(response[0].ExpensePaymentAmount);
                $('#LastPaymentAmount').parent().addClass('input--filled');
            }
            else
            {
                $('#LastPaymentNum').val('');
                $('#LastPaymentNum').parent().addClass('input--filled');

                $('#LastPaymentDate').val('');
                $('#LastPaymentDate').parent().addClass('input--filled');

                $('#LastPaymentAmount').val('');
                $('#LastPaymentAmount').parent().addClass('input--filled');
              
            }
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function SearchExpenseReqNo(obj) {
    $('#PrintExpense').modal('show');
  
}

function ExpenseOrderPrint()
{
    var RequestNo = $('#ExpenseReqNo').data("kendoDropDownList").text();
    $.ajax({
        type: "GET",
        url: 'ExpenseOrderPrint',
        data: { ExpenseReqNo: RequestNo },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/OrderPrint/" + data + ".pdf", "_blank");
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
