
var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
var ItemDetail = [];
var count = 0;
var PurchaseMasterOrderId = 0;
var MergeOrderId = "";
var OldItemQty = "";
$(document).ready(function () {
   
    
    if (OrderDate == "")
        SelectedDate = new Date();
    else
        SelectedDate = OrderDate.split(' ')[0];
        
    if (OrderId == "")
        _PendingOrderId = 0;
    else
        _PendingOrderId = OrderId;

    $("#UnitMeasures,#PurchaseItem, #RequestBy, #Department, #SupplierId, #ReceivedBy ,#ServicesType ,#IssuanceProcess ,#EmployeeID ,#ddlItemReceiptNo ,#ddlListRequestOrderNo").kendoDropDownList({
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
    if (PageView == 'Add')
        GetRequestNo();
    else {
        $('#Rate').val('').parent().removeClass('input--filled');
        $('#RequestQuantity').val('').parent().removeClass('input--filled');
        $('#btnDone').css('display', 'inline');
    }
    LoadGridPurchaseDetail(_PendingOrderId); 

})

function OnlyIntNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode < 46 || charCode > 57))
        return false;

    return true;
}


function SavePurchaseOrder() {
    //if (validateData()) {
    //    var data = {
    //        AdjustmentOrderNo: $("input[id=AdjustmentOrderNo]").val(),
    //        ItemReceiptNo: $("input[id=ItemReceiptNo]").val(),
    //        RequestDate: $("input[id=RequestDate]").val(),
    //        DepartmentId: $("select[id=Department] :selected").val(),
    //        DepartmentName: $("select[id=Department] :selected").text(),
    //        ItemId: $("select[id=PurchaseItem] :selected").val(),
    //        Name: $("select[id=PurchaseItem] :selected").text(),
    //        UnitMeasures: $("select[id=UnitMeasures] :selected").text(),
    //        RequestQuantity: $("input[id=RequestQuantity]").val(),
    //        Rate: $("input[id=Rate]").val(),
    //        SupplierId: $("select[id=SupplierId] :selected").val(),
    //        EmployeeID: $("select[id=EmployeeID] :selected").val(),
    //        EmployeeName: $("select[id=EmployeeID] :selected").text(),
    //        ReceivedBy: $("select[id=ReceivedBy] :selected").val(),
    //        Explanation: $("#Explanation").val(),
    //        TotalRate: ($("input[id=Rate]").val() * $("input[id=RequestQuantity]").val()),
    //        PurchaseOrderDetailId: count++,
    //    }
    //    ItemDetail.push(data);
    //    LoadGridPurchaseDetail(ItemDetail);
    //    $('#PurchaseItem').val("").data("kendoDropDownList").text("---Select---")
    //    $('#Rate').val('').parent().removeClass('input--filled');
    //    $('#RequestQuantity').val('').parent().removeClass('input--filled');
    //    $('#UnitMeasures').val("").data("kendoDropDownList").text("---Select---")
    //    //$('#SupplierId').val("").data("kendoDropDownList").text("---Select---")
    //    //$('#EmployeeID').val("").data("kendoDropDownList").text("---Select---")
    //    //$('#ReceivedBy').val("").data("kendoDropDownList").text("---Select---")
    //    if ($('#btnDone').css('display') == 'none')
    //        $('#btnDone').css('display', 'inline');
    //}
}

function ItemReceivedOrder(obj) {
    var newpar = JSON.stringify(ItemDetail);
    if (ItemDetail.length > 0) {
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: { lst: newpar , type : '' },
            beforeSend: function () {
                ShowPreLoader();
            },
           
            success: function (data) {

                //$('#PurchaseItem').val("").data("kendoDropDownList").text("---Select---")
                //$('#Rate').val('').parent().removeClass('input--filled');
               // $('#RequestQuantity').val('').parent().removeClass('input--filled');
               // $('#UnitMeasures').val("").data("kendoDropDownList").text("---Select---")
                RedirectToList();

                if ($('#btnDone').css('display') == 'none')
                    $('#btnDone').css('display', 'inline');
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

                    var TotalAmount = 0;
                    $('#PurchaseDetailgrid').data("kendoGrid").dataSource._pristineData.forEach(function (x, y) {
                        TotalAmount = TotalAmount + x.TotalRate;
                    });
                    $('#lbl_TotalAmount').text(TotalAmount);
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
        pageSize: 40
    });
    function onGridDataBound(e) {
        //var gridContent = this.element.find('.k-grid-content');
        //this.pager.element.hide();
        if (e.sender.dataSource.view().length == 0) {
            $('.k-pager-info').hide();
        } else {
            $('.k-pager-info').show();
           // $('[class*="k-pager-nav"]').hide();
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
                field: "Name",
                title: POItemName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "RecievedQuantity",
                title: POQuantity,
            },
            {
                field: "Rate",
                title: PORate,
            },
            {
                field: "TotalRate",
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
    $('#CustomItemAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
}

function GetRequestNo() {
    $.ajax({
        type: "GET",
        url: "GetPurchaseOrderAdjustmentCount",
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

function ConfirmDeleteOrder(e) {
    var ItemDetailId = $(e).attr('data-ItemId');
    $('*[data-id="' + ItemDetailId + '"]').remove();
    //ItemDetail.splice(ItemDetail.findIndex(v => v.PurchaseOrderDetailId == ItemDetailId), 1);
    //LoadGridPurchaseDetail(ItemDetail);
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

function RedirectToList() {
    //window.location.href = '/PurchaseOrder/PurchaseOrderList';
    location.reload();
}

function GetReceiptAutoFillData(obj) {
    var ID = $(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetReceiptAutoFillData",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $('#ddlListRequestOrderNo').data("kendoDropDownList").text(response[0].MergeOrderID);
                $('#ddlListRequestOrderNo').parent().addClass('input--filled');

                MergeOrderId = $('#ddlListRequestOrderNo').data("kendoDropDownList").text()

                $('#SupplierId').data("kendoDropDownList").text(response[0].SupplierName);
                $('#SupplierId').parent().addClass('input--filled');

                $('#EmployeeID').data("kendoDropDownList").text(response[0].EmpName);
                $('#EmployeeID').parent().addClass('input--filled');

                $('#ReceivedBy').data("kendoDropDownList").text(response[0].ReceivedName);
                $('#ReceivedBy').parent().addClass('input--filled');

                $('#Department').data("kendoDropDownList").text(response[0].DepartmentName);
                $('#Department').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].CreatedDate);

                $('#Explanation').val(response[0].Explanation);
                $('#Explanation').parent().addClass('input--filled');

                $('#Fare').val(response[0].Fare);
                $('#Fare').parent().addClass('input--filled');

                $('#Labor').val(response[0].Labor);
                $('#Labor').parent().addClass('input--filled');

                $('#Commission').val(response[0].Commission);
                $('#Commission').parent().addClass('input--filled');

                $('#Miscellaneous').val(response[0].Miscellaneous);
                $('#Miscellaneous').parent().addClass('input--filled');

                $('#PurchaseOrderMaster_PurchaseOrderMasterID').val(response[0].PurchaseOrderMasterID)

                LoadGridPurchaseDetail(MergeOrderId)
                PurchaseMasterOrderId = MergeOrderId;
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

function UpdateItem(obj) {
    $('#UpdateQuantity').modal('show');
    $('#UpateQuanity').val($(obj).parent().parent().children()[2].innerText);
    OldItemQty = $('#UpateQuanity').val($(obj).parent().parent().children()[2].innerText).val();
    $('#ItemId').val($(obj).attr('data-ItemId'));
    $('#Update_type').val($(obj).attr('data-type'));
    $('#UnitID').val($(obj).attr('data-UnitId'));
    $('#UnitPrice').val($(obj).attr('data-rate'));
    //MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
    MergeOrderId = $('#ddlListRequestOrderNo').data("kendoDropDownList").text();
}

function UpdateOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateQuanity').val().trim();
    var type = $('#Update_type').val();
    var UnitPrice = $('#UnitPrice').val();
    var UnitId = $('#UnitID').val();
        $.ajax({
            type: "POST",
            url: 'UpdateOrder',
            data: { Id: ItemId, Quantity: ItemQuantity, Type: type, UnitPrice: UnitPrice, UnitId: UnitId, OrderId: MergeOrderId, OldQuantity:OldItemQty  },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.Item) {
                    $('#UpdateQuantity').modal('hide');
                    $('#ConfirmAlertOrder').find('#divAlertMessage').html(data.Msg);
                    $('#ConfirmAlertOrder').find('#btnOk').unbind('click');
                    $('#ConfirmAlertOrder').find('#btnOk').attr("onclick", "LoadGridPurchaseDetail(PurchaseMasterOrderId)")
                    $('#ConfirmAlertOrder').modal('hide');
                }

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
        LoadGridPurchaseDetail(PurchaseMasterOrderId);
}

function SaveAdjustmentOrder() {
    if (validateData()) {

        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmItemsReceiptAdjustment").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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
    window.location.href = '/ItemsReceiptAdjustment/AddEdit';
}

function GetPOOrderAutoFillData(obj) {
    var ID = $(obj).find(":selected").text();
    PurchaseMasterOrderId = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetPOOrderAutoFillData",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                if (response[0].ItemReceiptNo != null) {
                    $('#ddlItemReceiptNo').data("kendoDropDownList").text(response[0].ItemReceiptNo);
                    $('#ddlItemReceiptNo').parent().addClass('input--filled');
                }
                else {
                    $('#ddlItemReceiptNo').val("").data("kendoDropDownList").text("---Select---")
                }

                $('#SupplierId').data("kendoDropDownList").text(response[0].SupplierName);
                $('#SupplierId').parent().addClass('input--filled');

                $('#EmployeeID').data("kendoDropDownList").text(response[0].EmpName);
                $('#EmployeeID').parent().addClass('input--filled');

                $('#ReceivedBy').data("kendoDropDownList").text(response[0].ReceivedName);
                $('#ReceivedBy').parent().addClass('input--filled');

                $('#Department').data("kendoDropDownList").text(response[0].DepartmentName);
                $('#Department').parent().addClass('input--filled');

                $("#RequestDate").data("kendoDatePicker").value(response[0].CreatedDate);

                $('#Explanation').val(response[0].Explanation);
                $('#Explanation').parent().addClass('input--filled');

                $('#Fare').val(response[0].Fare);
                $('#Fare').parent().addClass('input--filled');

                $('#Labor').val(response[0].Labor);
                $('#Labor').parent().addClass('input--filled');

                $('#Commission').val(response[0].Commission);
                $('#Commission').parent().addClass('input--filled');

                $('#Miscellaneous').val(response[0].Miscellaneous);
                $('#Miscellaneous').parent().addClass('input--filled');

                $('#PurchaseOrderMaster_PurchaseOrderMasterID').val(response[0].PurchaseOrderMasterID)
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
    LoadGridPurchaseDetail(ID)
}
