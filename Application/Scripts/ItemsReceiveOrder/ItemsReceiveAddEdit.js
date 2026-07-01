
var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
var ItemDetail = [];
var count = 0;
$(document).ready(function () {
   
    
    if (OrderDate == "")
        SelectedDate = new Date();
    else
        SelectedDate = OrderDate.split(' ')[0];
        
    if (OrderId == "")
        _PendingOrderId = 0;
    else
        _PendingOrderId = OrderId;

    $("#UnitMeasures,#PurchaseItem, #RequestBy, #Department, #SupplierId, #ReceivedBy ,#ServicesType ,#IssuanceProcess ,#EmployeeID, #Section ").kendoDropDownList({
        filter: "contains",
    });


    $('#RequestQuantity, #Fare, #Labor, #Commission, #Miscellaneous').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#Rate').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#TotalAmount').bind('keyup', function () {
        UnitPriceAutoCal()
    });
    //$(function () {
    //    var dd = $("#ddlLocations").data("kendoDropDownList");
    //    dd.open();
    //    dd.filterInput.focus();
    //});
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
    if (validateData()) {
        var data = {
            RequestNumber: $("input[id=RequestNumber]").val(),
            ItemReceiptNo: $("input[id=ItemReceiptNo]").val(),
            RequestDate: $("input[id=RequestDate]").val(),
            DepartmentId: $("select[id=Department] :selected").val(),
            DepartmentName: $("select[id=Department] :selected").text(),
            ItemId: $("select[id=PurchaseItem] :selected").val(),
            Name: $("select[id=PurchaseItem] :selected").text(),
            UnitMeasures: $("select[id=UnitMeasures] :selected").text(),
            RequestQuantity: $("input[id=RequestQuantity]").val(),
            Rate: $("input[id=Rate]").val(),
            SupplierId: $("select[id=SupplierId] :selected").val(),
            EmployeeID: $("select[id=EmployeeID] :selected").val(),
            EmployeeName: $("select[id=EmployeeID] :selected").text(),
            ReceivedBy: $("select[id=ReceivedBy] :selected").val(),
            Explanation: $("#Explanation").val(),
            TotalRate: $("input[id=TotalAmount]").val(),
            SectionID: $("select[id=Section] :selected").val(),
            SectionName: $("select[id=Section] :selected").text(),
            Commission: $("input[id=Commission]").val(),
            Labor: $("input[id=Labor]").val(),
            Fare: $("input[id=Fare]").val(),
            Miscellaneous: $("input[id=Miscellaneous]").val(),
            DivisionID: DivisionID,
            //TotalRate: ($("input[id=Rate]").val() * $("input[id=RequestQuantity]").val()),
            PurchaseOrderDetailId: count++,
        }
        ItemDetail.push(data);
        LoadGridPurchaseDetail(ItemDetail);
        $('#PurchaseItem').val("").data("kendoDropDownList").text("---Select---")
        $('#Rate').val('').parent().removeClass('input--filled');
        $('#RequestQuantity').val('').parent().removeClass('input--filled');
        $('#UnitMeasures').val("").data("kendoDropDownList").text("---Select---")
        //$('#SupplierId').val("").data("kendoDropDownList").text("---Select---")
        //$('#EmployeeID').val("").data("kendoDropDownList").text("---Select---")
        //$('#ReceivedBy').val("").data("kendoDropDownList").text("---Select---")
        if ($('#btnDone').css('display') == 'none')
            $('#btnDone').css('display', 'inline');
    }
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
    $("#PurchaseDetailgrid").kendoGrid({
        dataSource: {
            data: ID
        },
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
        
        //dataBound: function (e) { onGridDataBound(e) },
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
                field: "RequestQuantity",
                title: PoItemReceiveQty,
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
        url: "GetPurchaseOrderCount",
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

function UnitPriceAutoCal() {
    var TotalAmount = ($('#TotalAmount').val() / $('#RequestQuantity').val());

    $('#Rate').val(TotalAmount.toFixed(2));
    $('#Rate').parent().addClass('input--filled');

}

function GetSectionByDepartment(obj) {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetSectionByDepartments",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {

                $("#Section").kendoDropDownList({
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