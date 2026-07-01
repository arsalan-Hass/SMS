
var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
var ItemDetail = [];
var count = 0;
var PurchaseMasterOrderId = 0;
var MergeOrderId = "";
var UpdateQty = "";
 var ReceiptNo = "";
$(document).ready(function () {


    //if (OrderDate == "")
    //    SelectedDate = new Date();
    //else
    //    SelectedDate = OrderDate.split(' ')[0];

    //if (OrderId == "")
    //    _PendingOrderId = 0;
    //else
    //    _PendingOrderId = OrderId;

    $("#UnitMeasures,#PurchaseItem, #RequestBy, #Department, #SupplierId, #ReceivedBy ,#ServicesType ,#IssuanceProcess ,#EmployeeID ,#ddlIssuanceReceiptNo ,#ddlListRequestOrderNo").kendoDropDownList({
        filter: "contains",
    });


    $('#RequestQuantity').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#Rate').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $(".datepicker").kendoDatePicker({

        format: Dateformate,
        value: new Date()

    });
    $(".datepicker").parent().addClass('input--filled');
    //if (PageView == 'Add')
    //    GetRequestNo();
    //else {
    //    $('#Rate').val('').parent().removeClass('input--filled');
    //    $('#RequestQuantity').val('').parent().removeClass('input--filled');
    //    $('#btnDone').css('display', 'inline');
    //}
    GetCode();
    LoadGridPurchaseDetail(_PendingOrderId);

})

function OnlyIntNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode < 46 || charCode > 57))
        return false;

    return true;
}


function LoadGridPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPurchaseDetailAdjOrderList',
                data: function () {
                    return {
                        MergeOrderId: ID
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
    $("#IssuanceItemgrid").kendoGrid({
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
        rowTemplate: kendo.template($("#IssuanceReturnTemplate").html()),
        columns: [
            {
                field: "ItemName",
                title: POItemName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            
            {
                field: "IssuanceQuantity",
                title: ItemProvidedQuantity,
            },
            {
                field: "ReturnQuantity",
                title: IssuanceReturnQuantity,
            },
            {
                field: "IssuanceDiscountRate",
                title: IssuanceRate,
            },
            {
                field: "TotalAmount",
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
    var OrderNo = $('#AdjustmentOrderNo').val();
    if (CultureType == 'ur-PK')
        $('#CustomItemAlert').find('#divAlertMessage').html(OrderMsg + ' ' + OrderNo);
    else
        $('#CustomItemAlert').find('#divAlertMessage').html(OrderNo + ' ' + OrderMsg);



    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
    $('#CustomItemAlert').find('#btnOk').attr('onclick', 'RedirectToLists()');
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetIssuanceReturnItemCount",
        dataType: "json",
        success: function (response) {

            $('#AdjustmentOrderNo').val(response);
            $('#AdjustmentOrderNo').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetRequestNo() {
    $.ajax({
        type: "GET",
        url: "GetIssuanceCollectiveOrderCount",
        dataType: "json",
        success: function (response) {
            $('#AdjustmentOrderNo').val(response);
            $('#AdjustmentOrderNo').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetItemRate(obj) {
    $('#Rate').val('');
    $('#Rate').parent().removeClass('input--filled');
    if (obj.value != "") {
        var ID = $(obj).val();
        $.ajax({
            type: "GET",
            url: "GetItemRate",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                if (response != null) {
                    $('#UnitMeasures').data("kendoDropDownList").text(response.UnitMeasures);
                    $('#UnitMeasures').parent().addClass('input--filled');

                    $('#Rate').val(response.Rate);
                    $('#Rate').parent().addClass('input--filled');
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
}

function ConfirmDeleteOrder(obj) {
    var ItemId = $(obj).attr('data-ItemID');
    $('#CustomAlertIssuanceDelete').find('#divAlertMessage').html(itemDeletemsg);
    $('#CustomAlertIssuanceDelete').find('#btnYes').attr("onclick", "DeleteItemIssuanceReturn('" + ItemId + "')")
    $('#CustomAlertIssuanceDelete').modal('show');
    //  }
}

function DeleteItemIssuanceReturn(ItemId) {
    $.ajax({
        type: "POST",
        url: 'DeleteIssuanceReturnItem',
        data: { Id: ItemId, MOId: MergeOrderId},
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
          
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            LoadGridPurchaseDetail(MergeOrderId)
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });

}

function GetEmployee(obj) {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployeeByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {

                $("#ReceivedBy").kendoDropDownList({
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

//function RedirectToLists() {
//    //window.location.href = '/PurchaseOrder/PurchaseOrderList';
//    location.reload();
//}

function GetReceiptAutoFillData(obj) {
    $("#IssuanceItemgrid").data("kendoGrid").destroy();
    var ReceiptNo = $("select[id=ddlIssuanceReceiptNo] :selected").text();//$(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (ReceiptNo != "") {
        $.ajax({
            type: "GET",
            url: "GetReceiptAutoFillData",
            data: { ReceiptNo: ReceiptNo },
            dataType: "json",
            success: function (response) {
                $('#ddlListRequestOrderNo').data("kendoDropDownList").text(response[0].RequestNumber);
                $('#ddlListRequestOrderNo').parent().addClass('input--filled');

                MergeOrderId = $('#ddlListRequestOrderNo').data("kendoDropDownList").text()

                $('#Department').data("kendoDropDownList").text(response[0].Department);
                $('#Department').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].CreatedDate);

                $('#Explanation').val(response[0].Explanation);
                $('#Explanation').parent().addClass('input--filled');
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
               // $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text(response[0].IssuanceReceiptNo);
                $("select[id=ddlIssuanceReceiptNo] :selected").text()

                LoadGridPurchaseDetail(MergeOrderId)
                PurchaseMasterOrderId = MergeOrderId;
                //$('#ItemIssuanceID').val(response[0].PurchaseOrderMasterID)
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
    else {
        window.onbeforeunload = null;
        //window.location.href = '/IssuanceReturn/AddEdit';
}
   
}

function UpdateItem(obj) {
    $('#UpdateQuantity').modal('show');
    $('#UpateQuanity').val($(obj).parent().parent().children()[3].innerText);
    $('#ItemID').val($(obj).attr('data-itemid'));
    $('#Update_type').val($(obj).attr('data-type'));
    $('#UnitID').val($(obj).attr('data-UnitId'));
    $('#UnitPrice').val($(obj).attr('data-rate'));
    //MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
    MergeOrderId = $('#ddlListRequestOrderNo').data("kendoDropDownList").text();
    UpdateQty = $('#UpdateQty').val($(obj).parent().parent().children()[2].innerText);
    $('#UpateQuanity').bind('blur', function () {
        if (parseInt($('#UpateQuanity').val()) > UpdateQty.val()) {
            $('#CustomItemAlert').find('#divAlertMessage').html('Quantity Must be less then ');
            $('#CustomItemAlert').find('#btnOk').unbind('onclick')
            $('#CustomItemAlert').find('#btnOk').attr('onclick', ' $("#CustomItemAlert").modal("hide")');
            $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
            $(this).addClass('input-validation-error');
            $('#UpateQuanity').val($(obj).parent().parent().children()[3].innerText);
        }
    });
}

function UpdateOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateQuanity').val().trim();
    var type = $('#Update_type').val();
    var UnitPrice = $('#UnitPrice').val();
    var UnitId = $('#ItemID').val();
    $.ajax({
        type: "POST",
        url: 'UpdateOrder',
        data: { Id: UnitId, Quantity: ItemQuantity , MergeOrderId: MergeOrderId},
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateQuantity').modal('hide');               
                $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomItemAlert').find('#btnOk').unbind('click');
                $('#CustomItemAlert').find('#btnOk').attr("onclick", "LoadGridPurchaseDetail('"+MergeOrderId+"')")
                $('#CustomItemAlert').modal('hide');
            }
            LoadGridPurchaseDetail(MergeOrderId);

        },
        complete: function () {
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
    //location.reload()
    LoadGridPurchaseDetail(MergeOrderId);
}

function SaveIssuanceReceipt() {
    if (validateData()) {
         var array = [];
        $('[data-save="true"]').each(function (index, row) {

            if ($(this).children().eq(0).attr('data-itemid') != '') {

                array.push({ ID: $(this).children().eq(0).attr('data-itemid'), Name: $(this).children().eq(0).text(), UnitMeasures: $(this).children().eq(1).text(), IssuanceQuantity: $(this).children().eq(2).text(), ApprovedQuantity: $(this).children().eq(3).text(), Rate: $(this).children().eq(4).text(), TotalRate: $(this).children().eq(5).text() })
            }

        });
       
        var newpar = JSON.stringify(array);
        if ($('#ddlIssuanceReceiptNo').val())
        {
         ReceiptNo = $("select[id=ddlIssuanceReceiptNo] :selected").text()
        }

        if (array.length > 0) {
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveIssuanceReturn").serialize() + "&List=" + newpar + '&ReciptNo=' + ReceiptNo,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data != null) {
                    $('#CustomItemAlert').find('#divAlertMessage').html(IssuanceReturnItemAddMsg);
                    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomItemAlert').find('#btnOk').attr('onclick', 'RedirectToLists()');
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
        else {
            ShowAlert('Please give atleast one access.');
        }
    }
}

function UnsaveChanges() {
    if ($('input, select').hasClass('DataChanged') == true) {
        $('#lblConfirmMessage').text(UnsaveChangesMsg);

        $('#btnConfirmYes').unbind("click");
        $('#btnConfirmYes').click(function () {
            window.onbeforeunload = null;
            $('#AlterConfirm').modal('hide');
            RedirectToLists();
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
        RedirectToLists();
}

function RedirectToLists() {
    window.onbeforeunload = null;
    window.location.href = '/IssuanceReturn/AddEdit';
}

function GetIssuanceAutoFillData(obj) {
    $('#ddlIssuanceReceiptNo').val("").data("kendoDropDownList").text("---Select---")
    var RequestNumber = $(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (RequestNumber != "") {
        $.ajax({
            type: "GET",
            url: "GetIssuanceAutoFillData",
            data: { RequestNo: RequestNumber },
            dataType: "json",
            success: function (response) {
                if (response[0].IssuanceReceiptNo != null) {
                    $('#ddlIssuanceReceiptNo').data("kendoDropDownList").value(response[0].IssuanceReceiptNo);
                    $('#ddlIssuanceReceiptNo').parent().addClass('input--filled');                                        
                }
                else {
                    $('#ddlIssuanceReceiptNo').data("kendoDropDownList").text("---Select---")
                }

                $('#Department').data("kendoDropDownList").text(response[0].Department);
                $('#Department').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].CreatedDate);

                $('#Explanation').val(response[0].Explanation);
                $('#Explanation').parent().addClass('input--filled');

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

                 MergeOrderId  = RequestNumber;
                //$('#ItemIssuanceID').val(response[0].PurchaseOrderMasterID)
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
    else {
        window.onbeforeunload = null;
        //window.location.href = '/IssuanceReturn/AddEdit';
    }
    $('#IssuanceItemgrid').data("kendoGrid").destroy();
    LoadGridPurchaseDetail(RequestNumber)
}
