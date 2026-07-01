var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
var _isSupplierTypeChecked = ""
var DeptID = 0;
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

    $("#UnitMeasures,#PurchaseItem, #RequestBy, #Department ,#ServicesType ,#IssuanceProcess ,#AssetType ,#SupplierId ,#Section ").kendoDropDownList({
        filter: "contains",
    });
   
    $('#ServicesType').data("kendoDropDownList").wrapper.hide();
    $('#AssetType').data("kendoDropDownList").wrapper.hide();
    $('#Rate').attr("readonly", true);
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
    GetLocationStoreDetail();
    $('#IssuanceProcess').on('change', function () {
    if ($('#IssuanceProcess').val() == '2')
        {
            $('#PurchaseItem').data("kendoDropDownList").wrapper.show();
            $('#ServicesType').data("kendoDropDownList").wrapper.hide();
            $('#AssetType').data("kendoDropDownList").wrapper.hide();
            $('#UnitMeasures').data("kendoDropDownList").enable(true);

            $('#ServicesType').data("kendoDropDownList").text('---Select---');
            $('#AssetType').data("kendoDropDownList").text('---Select---');
            $('#UnitMeasures').data("kendoDropDownList").text('---Select---');

            $('#CurrentStock').val('').parent().removeClass('input--filled');
            $('#ItemPacking').val('').parent().removeClass('input--filled');
            $('#LastOrderNum').val('').parent().removeClass('input--filled');
            $('#LastOrderDate').val('').parent().removeClass('input--filled');
            $('#LastQty').val('').parent().removeClass('input--filled');
            $('#LastRate').val('').parent().removeClass('input--filled');

            $('#Rate').attr("readonly", false);
            $('#PurchaseItem').data("kendoDropDownList").enable(true);
             $('#PurchaseDetailgrid').empty();
             if ($('#PurchaseDetailgrid').data("kendoGrid"))
             { $('#PurchaseDetailgrid').data("kendoGrid").destroy(); }
            LoadGridPurchaseDetail(_PendingOrderId);        
            $("#LabelItemService").attr("data-content", POItemName)
            GetLocationStoreDetail();
        }
    else if ($('#IssuanceProcess').val() == '1')
        {
          
        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.show();

        $('#PurchaseItem').data("kendoDropDownList").text('---Select---');
        $('#AssetType').data("kendoDropDownList").text('---Select---');
        $('#UnitMeasures').data("kendoDropDownList").text('عدد');

        $('#CurrentStock').val('').parent().removeClass('input--filled');
        $('#ItemPacking').val('').parent().removeClass('input--filled');
        $('#LastOrderNum').val('').parent().removeClass('input--filled');
        $('#LastOrderDate').val('').parent().removeClass('input--filled');
        $('#LastQty').val('').parent().removeClass('input--filled');
        $('#LastRate').val('').parent().removeClass('input--filled');

            $('#Rate').attr("readonly", false);
            $('#ServicesType').data("kendoDropDownList").enable(true);
            $('#PurchaseDetailgrid').empty();
            if ($('#PurchaseDetailgrid').data("kendoGrid"))
            { $('#PurchaseDetailgrid').data("kendoGrid").destroy(); }
            LoadGridServicesPurchaseDetail(_PendingOrderId);
            $("#LabelItemService").attr("data-content", ServicesType)
            GetLocationStoreDetail();
            
    }
    else if ($('#IssuanceProcess').val() == '3') {

        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.show();

        $('#PurchaseItem').data("kendoDropDownList").text('---Select---');
        $('#ServicesType').data("kendoDropDownList").text('---Select---');
        $('#UnitMeasures').data("kendoDropDownList").text('عدد');

        $('#CurrentStock').val('').parent().removeClass('input--filled');
        $('#ItemPacking').val('').parent().removeClass('input--filled');
        $('#LastOrderNum').val('').parent().removeClass('input--filled');
        $('#LastOrderDate').val('').parent().removeClass('input--filled');
        $('#LastQty').val('').parent().removeClass('input--filled');
        $('#LastRate').val('').parent().removeClass('input--filled');

        $('#Rate').attr("readonly", false);
        $('#AssetType').data("kendoDropDownList").enable(true);
        $('#PurchaseDetailgrid').empty();
        if($('#PurchaseDetailgrid').data("kendoGrid"))
        {$('#PurchaseDetailgrid').data("kendoGrid").destroy();}
        
        LoadGridAssetPurchaseDetail(_PendingOrderId);
        $("#LabelItemService").attr("data-content", AssetName);
        GetLocationStoreDetail();

    }
    });

    $(".datepicker").parent().addClass('input--filled');
    $('#RequestQuantity').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#Rate').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    if (PageView == 'Add')
        {
        GetRequestNo();
        }
    else
    {
         if ($('#IssuanceProcess').val() == '2')
        {
            $('#PurchaseItem').data("kendoDropDownList").wrapper.show();
            $('#ServicesType').data("kendoDropDownList").wrapper.hide();
            $('#AssetType').data("kendoDropDownList").wrapper.hide();
            $('#UnitMeasures').data("kendoDropDownList").enable(true);

            $('#ServicesType').data("kendoDropDownList").text('---Select---');
            $('#AssetType').data("kendoDropDownList").text('---Select---');
            $('#UnitMeasures').data("kendoDropDownList").text('---Select---');

            $('#CurrentStock').val('').parent().removeClass('input--filled');
            $('#ItemPacking').val('').parent().removeClass('input--filled');
            $('#LastOrderNum').val('').parent().removeClass('input--filled');
            $('#LastOrderDate').val('').parent().removeClass('input--filled');
            $('#LastQty').val('').parent().removeClass('input--filled');
            $('#LastRate').val('').parent().removeClass('input--filled');


            $('#Rate').attr("readonly", false);
            $('#PurchaseItem').data("kendoDropDownList").enable(true);
             $('#PurchaseDetailgrid').empty();
             if ($('#PurchaseDetailgrid').data("kendoGrid"))
             { $('#PurchaseDetailgrid').data("kendoGrid").destroy(); }
            LoadGridPurchaseDetail(_PendingOrderId);        
            $("#LabelItemService").attr("data-content", POItemName)
            GetLocationStoreDetail();
        }
    else if ($('#IssuanceProcess').val() == '1')
        {
          
        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.show();

        $('#PurchaseItem').data("kendoDropDownList").text('---Select---');
        $('#AssetType').data("kendoDropDownList").text('---Select---');
        $('#UnitMeasures').data("kendoDropDownList").text('عدد');

        $('#CurrentStock').val('').parent().removeClass('input--filled');
        $('#ItemPacking').val('').parent().removeClass('input--filled');
        $('#LastOrderNum').val('').parent().removeClass('input--filled');
        $('#LastOrderDate').val('').parent().removeClass('input--filled');
        $('#LastQty').val('').parent().removeClass('input--filled');
        $('#LastRate').val('').parent().removeClass('input--filled');

            $('#Rate').attr("readonly", false);
            $('#ServicesType').data("kendoDropDownList").enable(true);
            $('#PurchaseDetailgrid').empty();
            if ($('#PurchaseDetailgrid').data("kendoGrid"))
            { $('#PurchaseDetailgrid').data("kendoGrid").destroy(); }
            LoadGridServicesPurchaseDetail(_PendingOrderId);
            $("#LabelItemService").attr("data-content", ServicesType)
            GetLocationStoreDetail();
            
    }
    else if ($('#IssuanceProcess').val() == '3') {

        $('#PurchaseItem').data("kendoDropDownList").wrapper.hide();
        $('#ServicesType').data("kendoDropDownList").wrapper.hide();
        $('#AssetType').data("kendoDropDownList").wrapper.show();

        $('#PurchaseItem').data("kendoDropDownList").text('---Select---');
        $('#ServicesType').data("kendoDropDownList").text('---Select---');
        $('#UnitMeasures').data("kendoDropDownList").text('عدد');

        $('#CurrentStock').val('').parent().removeClass('input--filled');
        $('#ItemPacking').val('').parent().removeClass('input--filled');
        $('#LastOrderNum').val('').parent().removeClass('input--filled');
        $('#LastOrderDate').val('').parent().removeClass('input--filled');
        $('#LastQty').val('').parent().removeClass('input--filled');
        $('#LastRate').val('').parent().removeClass('input--filled');

        $('#Rate').attr("readonly", false);
        $('#AssetType').data("kendoDropDownList").enable(true);
        $('#PurchaseDetailgrid').empty();
        if($('#PurchaseDetailgrid').data("kendoGrid"))
        {$('#PurchaseDetailgrid').data("kendoGrid").destroy();}
        
        LoadGridAssetPurchaseDetail(_PendingOrderId);
        $("#LabelItemService").attr("data-content", AssetName);
        GetLocationStoreDetail();

    }
        $('#Rate').val('').parent().removeClass('input--filled');
        $('#RequestQuantity').val('').parent().removeClass('input--filled');
        $('#btnDone').css('display', 'inline');
       
    }
    //LoadGrid();
    if ($('#IssuanceProcess').val() == '2')
    {
    LoadGridPurchaseDetail(_PendingOrderId);
    }
    else if ($('#IssuanceProcess').val() == '1')
    {
        LoadGridServicesPurchaseDetail(_PendingOrderId);
    }
    else if ($('#IssuanceProcess').val() == '3') {
        LoadGridAssetPurchaseDetail(_PendingOrderId);
    }

    $('#isSupplierTypeChecked').change(function (event) {
        if ($(this).is(':checked')) {
            $('#RepairReturnDate').hide();
        }
        else {
            $('#RepairReturnDate').show();
        }
    });
})

function SavePurchaseOrder() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmPurchaseOrder").serialize(),
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {             
                if (data.RequestNumber != '') {
                    $('#RequestNumber').val(data.RequestNumber);
                }
                $('#PurchaseItem').val("").data("kendoDropDownList").text("---Select---")
                $('#Rate').val('').parent().removeClass('input--filled'); 
                $('#RequestQuantity').val('').parent().removeClass('input--filled');
                $('#UnitMeasures').val("").data("kendoDropDownList").text("---Select---")
                //if ($('#isSupplierTypeChecked').is(':checked')) {
                //    LoadGridAssetPurchaseDetail(_PendingOrderId);
                //}
                //else {
                //    LoadGridAssetPurchaseDetail(_PendingOrderId)
                //}
                if ($('#IssuanceProcess').val() == '2')
                {
                LoadGridPurchaseDetail(_PendingOrderId);
                }
                else if ($('#IssuanceProcess').val() == '1')
                {
                    LoadGridServicesPurchaseDetail(_PendingOrderId);
                    $('#ServicesType').val("").data("kendoDropDownList").text("---Select---")
                    $('#UnitMeasures').data("kendoDropDownList").text('عدد');
                }
                else if ($('#IssuanceProcess').val() == '3') 
                {
                    LoadGridAssetPurchaseDetail(_PendingOrderId);
                    $('#AssetType').val("").data("kendoDropDownList").text("---Select---")
                    $('#UnitMeasures').data("kendoDropDownList").text('عدد');
                }
                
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
                url: 'GetAllPurchaseDetailOrderList',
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
                field: "Name",
                title: POItemName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "RequestQuantity",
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

function LoadGridServicesPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPurchaseDetailOrderList',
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
        //sortable: true,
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
        rowTemplate: kendo.template($("#ServicesPurchaseDetailTemplate").html()),
        columns: [
            {
                field: "ServicesType",
                title: ServicesType,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "RequestQuantity",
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

function LoadGridAssetPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPurchaseDetailOrderList',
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
        //sortable: true,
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
        rowTemplate: kendo.template($("#AssetPurchaseDetailTemplate").html()),
        columns: [
            {
                field: "AssetName",
                title: AssetName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "RequestQuantity",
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

    $('#CurrentStock').val('');
    $('#CurrentStock').parent().removeClass('input--filled');

    $('#ItemPacking').val('');
    $('#ItemPacking').parent().removeClass('input--filled');
   
    if(obj.value != ""){
        var ID = $(obj).val();
        var _ItemOrderType = $(obj).parent().attr("title");
        DeptID = $('#Department').val();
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

                $('#CurrentStock').val(response.ItemInstock);
                $('#CurrentStock').parent().addClass('input--filled');

                $('#ItemPacking').val(response.UnitQuantity);
                $('#ItemPacking').parent().addClass('input--filled');
              
            }
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
    GetLastPoOrderNum(ID,DeptID,_ItemOrderType);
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

function PageRedirectToList() {
    window.location.href = '/PurchaseOrder/PendingOrderList';
    //location.reload();
}

function PendingOrderUpdate(obj) {
    var Status = $(obj).attr('data-status');
    $.ajax({
        type: "POST",
        url: 'PendingOrderUpdate',
        data: { Status: Status },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'Pending') {
                if (PageView == 'Add')
                {
                RepairOutsideOrderPrint();
                $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomItemAlert').find('#btnOk').attr("onclick", "RedirectToList()")
                $('#CustomItemAlert').modal('show');
                }
                else
                {
                    $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomItemAlert').find('#btnOk').attr("onclick", "PageRedirectToList()")
                    $('#CustomItemAlert').modal('show');
                }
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

function ConfirmDeleteOrder(obj) {
    
    //  if ($('#WritePrivledges').val() == "Allow") {
    //var grid = $(".orders").data("kendoGrid");
    //var $tr = $(obj).closest("tr");
    //grid.removeRow($tr);
    //$(".orders").data("kendoGrid").dataSource.read();
    //$(".orders").data("kendoGrid").refresh();
    var ItemId = $(obj).attr('data-ItemId');

    $('#ConfirmAlertOrder').find('#divAlertMessage').html(itemDeletemsg);
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "DeletePurchaseOrder('" + ItemId + "')")
    $('#ConfirmAlertOrder').modal('show');
    //  }
}

function DeletePurchaseOrder(obj) {
    $.ajax({
        type: "POST",
        url: 'DeletePurchaseItem',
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
 var ID = $(obj).val();
    if ($('#IssuanceProcess').val() == '2')
    {
   
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetItemByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {

                $("#PurchaseItem").kendoDropDownList({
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
     GetEmployee(ID);
   GetDepartmentList(ID)
}

function GetServiceCharges(obj) {
    $('#Rate').val('');
    $('#Rate').parent().removeClass('input--filled');
   
    if(obj.value != ""){
        var ID = $(obj).val();
        var _ItemOrderType = $(obj).parent().attr("title");
        DeptID = $('#Department').val();
    $.ajax({
        type: "GET",
        url: "GetServiceCharges",
        data: { Id: ID },
        dataType: "json",
        success: function (response) {
            if (response != null) {
               
                $('#Rate').val(response);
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
    GetLastPoOrderNum(ID,DeptID, _ItemOrderType);
}
}

function GetLocationStoreDetail() {
    if ($('#IssuanceProcess').val() == '3') {
        $('#LocationStock123').show();
        $('#RepairReturnDate').hide();
               
    }
    else {
        $('#LocationStock123').hide();
        $('#RepairReturnDate').hide();
    }
}

function GetAssetCharges(obj) {
    var ID = $(obj).val();
    var _ItemOrderType = $(obj).parent().attr("title");
    DeptID = $('#Department').val();
    GetLastPoOrderNum(ID, DeptID, _ItemOrderType);
}

function GetLastPoOrderNum(ID,DeptID, _ItemOrderType) {
    $('#LastOrderNum').val('').parent().removeClass('input--filled');
    $('#LastOrderDate').val('').parent().removeClass('input--filled');
    $('#LastQty').val('').parent().removeClass('input--filled');
    $('#LastRate').val('').parent().removeClass('input--filled');
    $.ajax({
        type: "GET",
        url: "GetLastPoOrderNUm",
        data: { Id: ID, DepartmentId: DeptID, ItemOrderType: _ItemOrderType },
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                $('#LastOrderNum').val(response[0].MergeOrderID);
                $('#LastOrderNum').parent().addClass('input--filled');

                $('#LastOrderDate').val(response[0].ModifiedDate);
                $('#LastOrderDate').parent().addClass('input--filled');

                $('#LastQty').val(response[0].RecievedQuantity);
                $('#LastQty').parent().addClass('input--filled');

                $('#LastRate').val(response[0].Rate);
                $('#LastRate').parent().addClass('input--filled');
            }
            else
            {
                $('#LastOrderNum').val('');
                $('#LastOrderNum').parent().addClass('input--filled');

                $('#LastOrderDate').val('');
                $('#LastOrderDate').parent().addClass('input--filled');

                $('#LastQty').val('');
                $('#LastQty').parent().addClass('input--filled');

                $('#LastRate').val('');
                $('#LastRate').parent().addClass('input--filled');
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

function GetDepartmentList(ID) {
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

function RepairOutsideOrderPrint() {
    var RequestNo = $('#RequestNumber').val();
    var IssuanceProcess = $('#IssuanceProcess').data("kendoDropDownList").text();
    if ($('#isSupplierTypeChecked').is(':checked')) {
        _isSupplierTypeChecked = "InHouse"
    }
    else {
        _isSupplierTypeChecked = "OutSide"
    }
    if ((IssuanceProcess == "مرمت" || IssuanceProcess == "Repair") && _isSupplierTypeChecked == "OutSide"){
        $.ajax({
            type: "GET",
            url: 'RepairOutsideOrderPrintDetail',
            data: { RepairReqNo: RequestNo },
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
}
