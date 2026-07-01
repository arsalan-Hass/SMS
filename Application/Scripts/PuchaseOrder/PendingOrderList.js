var dataSource1;
var lastRowIndex;
var dataSource;
var MergeOrderId = "";
var SupplierTypes_ = "";
$(document).ready(function () {
   // localStorage.clear();
    LoadGrid();
    var grid = $("#PendingOrdergrid").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
    //CheckholidaySortingPaging();
    $("#_Supplier , #Expression , #_OrderList").kendoDropDownList({
        filter: "contains",

    });
    $("#_OrderList").kendoDropDownList({
        filter: "contains",

    });
    $('#UpateQuanity').on('keypress', function (event) {
        return (((event.which > 47) && (event.which < 58)) || (event.which == 13));
    });
})
function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}
function LoadGrid(SearchID_) {
   dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPendingList',
                data: {
                    SearchID: SearchID_,                   
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#PendingOrdergrid .k-grid-content table tr').length == 0)
                        $('#PendingOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#PendingOrdergrid").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: true,
        page: OnPagingSorting,
        filterable: {
            mode: "row"
        },
        pageable: {

            messages: {
                empty: ""
            }
        },
        detailTemplate: kendo.template($("#PendingOrderTemplete").html()),
        detailInit: PendingDetailInit,
        detailExpand: function (e) {
            lastRowIndex = $(e.masterRow).index(".k-master-row");
            localStorage.setItem('ExpendRow', lastRowIndex)
        },
        dataBound: function () {
            //this.expandRow(this.tbody.find("tr.k-master-row").first());
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                //find the Grid row details based on row index
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                //If expand Row exists then it will expanded
                this.expandRow(row);
            }
            else {
      
                //None of the Parent Grid row is expanded then,default First row is expanded
                this.expandRow(this.tbody.find("tr.k-master-row").first());
      
            }
        
        },
        columns: [
            {
                field: "PurchaseOrderMasterID",
                hidden: true
            },
            {
                field: "RequestNumber",
                title: PORequestNo,
                width: "140px",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
            },
            {
                field: "Name",
                title: PORequestBy,
                width: "140px",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
             
            },
            {
                  field: "Department",
                  title: DeptTitle,
                  width: "140px",
                  template: "# if (Department == null) { #" +
                            "<span >N/A</span>" +
                            "# } else { #" +
                            "<span> #: Department#</span>" +
                            "# } #",

                  filterable: {
                      cell: {
                          delay: 10,
                          showOperators: false,
                          operator: "contains",
                          template: function (e) {
                              e.element.addClass("k-textbox")
                          }
                      }
                  }

              },
            {
                field: "SectionName",
                title: SectionName,
                width: "140px",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }

            },
            {
                field: "SupplierName",
                title: supplierName,
                width: "140px",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }

            },
            {
                field: "CreatedDate",
                title: POOrderDate,
                width: "140px",
                template: "#= kendo.toString(CreatedDate,'dd/MM/yyyy') #",
              
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        template: function (args) {
                            args.element.kendoDatePicker({
                                format: "dd/MM/yyyy"
                            });
                        }
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    },
                    operators: {
                        string: {
                            eq: "Equal to",

                        }
                    }
                }
               
            },
            {
                field: "Total",
                title: POTotal,
                width: "120px",
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operators: {
                            string: {
                                contains: "Contains",
                                eq: "Is equal to",
                                special: "Contains special characters",
                            }
                        },
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
            
            },
           
            {
                title: Action,
                command: [{
                    template: "<span class='messageicon newmsgicon' title='" + Edit + "'  onclick='ClickEvent(this)'><img src='../../images/edit-icon.svg'></span>"
                },
                {
                    template: " <span class='newmsgicon approveicon bg-red' data-status = 'Delete' title='" + PODelete + "' onclick='ConfirmOrderStatus(this)'><img src='../../images/close.svg'></span>"
                },{
                    template: " <span class='newmsgicon approveicon' data-status = 'PendingOrder' title='" + POApprove + "' onclick='ConfirmOrderStatus(this)'><img src='../../images/tick-symbol.svg'></span>"
                },
                {
                    template: "<span class='messageicon newmsgicon bg-red printicon' data-receipt = 'PendingOrders'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                }]
            },
        ]
    });
}

function EditMaster() {
    var Id = $('#MasterID').val();
    var SupplierId = $('#_Supplier').val();
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    if ($('#_Supplier').val() == "") {
        $('#_Supplier').parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
    }
    else{
        $.ajax({
            type: "POST",
            url: 'UpdateSupplier',
            data: { Id: Id, Supplier: SupplierId },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data == true) {
                    $('#AlertUpdateSupplier').modal('hide');
                    $('#CustomOrderAlert').find('#divAlertMessage').html(SupplierUpdateMsg);
                    $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                    $('#CustomOrderAlert').modal('show');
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

function EditSupplier(obj) {
    var Id = $(obj).parent().parent().children().first().next().text();
    $('#_Supplier').parent().find('.k-dropdown-wrap').children().first().removeClass('input-validation-error')
    $('#AlertUpdateSupplier').modal('show');
    $('#MasterID').val(Id);
}
function PrintOrder(obj) {
    
    var Type= $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
     $.ajax({
        type: "GET",
        url: 'PrintOrder',
        data: { OrderId: Id, Type:Type },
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
function PendingDetailInit(e) {
    
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPendingOrderDetail',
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

                    if ($('#PurchaseMastergrid .k-grid-content table tr').length == 0)
                        $('#PurchaseMastergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
                },
                cache: false
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    detailRow.find(".PendingOrderDetail").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#PendingOrderDetailTemplate").html()),
        dataBound: function () {
            // this.expandRow(this.tbody.find("tr.k-master-row").first());
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                //find the Grid row details based on row index
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemWiseRemarks) { $('.pointer').eq(y).css("background-color", "#00b300") } })
                //If expand Row exists then it will expanded
                this.expandRow(row);
                $(".PendingOrderDetail").find('tr[data-IsDeleted="true"]').find('td').last().hide();
                $(".PendingOrderDetail").find('tr[data-ItemStatus="3"]').find('td').last().hide();
            }
            else {

                //None of the Parent Grid row is expanded then,default First row is expanded
                $(".PendingOrderDetail").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.ItemWiseRemarks) { $('.pointer').eq(y).css("background-color", "#00b300") } })
                this.expandRow(this.tbody.find("tr.k-master-row").first());
                $(".PendingOrderDetail").find('tr[data-IsDeleted="true"]').find('td').last().hide();
                $(".PendingOrderDetail").find('tr[data-ItemStatus="3"]').find('td').last().hide();
            }
        },


        columns: [
          {
              title: "",
              width: 30
          },
          
            {
              field: "Name",
              title: POItemName,
              width: 140
          },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
                width: 80
            },
            {
                field: "ItemWiseComment",
                title: ItemWiseDetail,
                width: 120
            },
            {
                field: "UnitQuantity",
                title: UnitQuantity,
                width: 70
            },
            {
                field: "ApprovedQuantity",
                title: POQuantity,
                width: 90
            },                                         
            {
                field: "Rate",
                title: PORate,
                width: 80
            },
            {
                field: "ItemTotal",
                title: TotalRate,
                width: 70
            },
            
            {
                title: Action,
                width: 150

            }
        ],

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

     $('#CustomAlertOrderDelete').find('#divAlertMessage').html(itemDeletemsg);
    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "DeletePurchaseOrder('" + ItemId + "')")
    $('#CustomAlertOrderDelete').modal('show');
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
            if (localStorage["kendo PurchaseOrdergrid-options"] != null) {
                CheckholidaySortingPaging();
                GetDataSource();
            }
            else {
                location.reload();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}
function UpdateItem(obj) {
    $('#UpdateQuantity').modal('show');
    //$('#UpateQuanity').val($(obj).parent().parent().children().html())
    $('#UpateQuanity').val($(obj).parent().parent().children()[4].innerText);
    $('#ItemId').val($(obj).attr('data-ItemId'));
}
function UpdateQuantity() {
    var ItemId = $('#ItemId').val();
    var ItemQuantity = $('#UpateQuanity').val();
    var type = 'Pending';
    var UnitPrice = '0';
    var UnitId = '0';
    if ($('#UpateQuanity').val() != "")
    {
    $.ajax({
        type: "POST",
        url: 'UpdateOrder',
        data: { Id: ItemId, Quantity: ItemQuantity, Type: type, UnitPrice: UnitPrice, UnitId: UnitId, OrderId: MergeOrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            
            if (data.Item) {
                $('#UpdateQuantity').modal('hide');
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", " location.reload()")
                $('#CustomOrderAlert').modal('show'); 
            }
           
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            // location.reload();
            //if (localStorage["kendo PurchaseOrdergrid-options"] != null) {
            //    CheckholidaySortingPaging();
            //    GetDataSource();
            //}
            //else {
            //    location.reload();
            //}

           
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
        }
   
}

function GetDataSource() {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPurchaseMasterOrderList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#PurchaseMastergrid .k-grid-content table tr').length == 0)
                        $('#PurchaseMastergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
}

function ConfirmOrderStatus(obj) {
    
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    var Status = $(obj).attr('data-status');
    if (Status == 'Approve')
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POOrderStatusMsg);
    else if (Status == 'PendingOrder')
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(ConfirmPendingOrderListMsg);
    else if (Status == 'Delete')
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(PODeleteOrder);
    else
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POOrderRejectMsg);
    
    //$('#CustomAlertOrderDelete').find('#divAlertMessage').html(POStatusConfirmMsg);
    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "UpdateMasterStatus('" + Id + "','" + Status + "')")
    $('#CustomAlertOrderDelete').modal('show');
    //  }
    }
function UpdateMasterStatus(Id, Status) {
    
    $.ajax({
        type: "POST",
        url: 'OrderStatusUpdate',
        data: { Id: Id, Status: Status },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'Approve') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Reject') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'PendingOrder') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Delete') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')");
                $('#CustomOrderAlert').modal('show');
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

function CheckholidaySortingPaging() {
    var grid = $("#PurchaseMastergrid").data("kendoGrid");

    var options = localStorage["kendo PurchaseOrdergrid-options"];
    if (options) {
        grid.setOptions(JSON.parse(options));
    }
}
function OnPagingSorting(arg) {
    //if ($("#_gridSTEHoliday").dataSource.page())
    //console.log("Paging to page index:" + arg.page);
    setTimeout(function () {
        var grid = $("#PurchaseMastergrid").data("kendoGrid");
        var gridOptions = grid.getOptions();
        var dataSource_ = new kendo.data.DataSource({
            data: dataSource
        });
        gridOptions.dataSource.data = dataSource_;
        gridOptions = grid.getOptions();
   
        localStorage["kendo PurchaseOrdergrid-options"] = kendo.stringify(gridOptions);
    });
}


//function ConfirmItemStatus(obj) {
    
//    var ShowHideAction = $(obj).parent().parent().children().find('span#Approve')
//    var Id = $(obj).attr('data-itemid');
//    var Status = $(obj).attr('data-status');
//    var ItemId = $(obj).attr('data-IdperItem');
//    var ActionId = $(obj).attr('id');
//    var OrderId = $(obj).attr('data-OrderID');
//    if (Status == 'Accepted')
//        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(POOrderItemStatusMsg);
//    else
//        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(POOrderItemRejectMsg);

//    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "UpdateItemStatus('" + Id + "','" + Status + "','" + ItemId + "','" + ActionId + "','" + OrderId + "')")
//    $('#CustomAlertOrderDelete').modal('show');
     
//}

function ConfirmItemStatus(obj) {
    var ShowHideAction = $(obj).parent().parent().children().find('span#Approve')
    var Id = $(obj).attr('data-itemid');
    var Status = $(obj).attr('data-status');
    var ItemId = $(obj).attr('data-IdperItem');
    var ActionId = $(obj).attr('id');
    var OrderId = $(obj).attr('data-OrderID');
    if (Status == 'Accepted')
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(POOrderItemStatusMsg);
    else
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(POOrderItemRejectMsg);

    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "UpdateItemStatus('" + Id + "','" + Status + "','" + ItemId + "','" + ActionId + "','" + OrderId + "')")
    $('#CustomAlertOrderDelete').modal('show');
     
         }

//function UpdateItemStatus(Id, Status, ItemId, ActionId, OrderId) {
//    if (ActionId == "Reject") {
//        $("span#" + ActionId + "[data-itemid='" + Id + "']").parent().parent().addClass('strike');
//        if ($("span#Approve[data-itemid= '" + Id + "']").is(':hidden') == true) {
//            $("span#Approve[data-itemid= '" + Id + "']").show();
//        }
//    }
//    else {
//        if ($("span#Reject[data-itemid='" + Id + "']").is(':hidden') == true) {
//            $("span#Reject[data-itemid='" + Id + "']").show();
//        }
//    }
//    $("span#" + ActionId + "[data-itemid= '" + Id + "' ]").hide();
//    $.ajax({
//        type: "POST",
//        url: 'ItemStatusUpdate',
//        data: { Id: Id, Status: Status, ItemId: ItemId, OrderId: OrderId },
//        beforeSend: function () {
//            ShowPreLoader();
//        },
//        success: function (data) {
            
//            if (data.Item == 'Accepted') {
//                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
//                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
//                $('#CustomOrderAlert').modal('show');
//                $('span #Approve').hide();
               
//                $("span#" + ActionId + "[data-itemid='" + Id + "']").parent().parent().removeClass('strike');
//            }
//            else if (data.Item == 'Rejected') {
//                if (data.Msg == "DistoryOrder") {
//                    location.reload();
//                }
//                else {
//                    $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
//                    $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
//                    $('#CustomOrderAlert').modal('show');
//                }
//            }
//        },
//        complete: function () {
//            _flagFormChanged = false;
//            HidePreLoader();
//        },
//        error: function (xhr, status, error) {
//            HidePreLoader();
//            var err = eval("(" + xhr.responseText + ")");
//            console.log(err.message);
//        }
//    });
//}

function UpdateItemStatus(Id, Status, ItemId, ActionId, OrderId) {
    if (ActionId == "Reject") {
        $("span#" + ActionId + "[data-itemid='" + Id + "']").parent().parent().addClass('strike');
        if ($("span#Approve[data-itemid= '" + Id + "']").is(':hidden') == true) {
            $("span#Approve[data-itemid= '" + Id + "']").show();
        }
    }
    else {
        if ($("span#Reject[data-itemid='" + Id + "']").is(':hidden') == true) {
            $("span#Reject[data-itemid='" + Id + "']").show();
        }
    }
    $("span#" + ActionId + "[data-itemid= '" + Id + "' ]").hide();
    $.ajax({
        type: "POST",
        url: 'ItemStatusUpdate',
        data: { Id: Id, Status: Status, ItemId: ItemId, OrderId: OrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'Accepted') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
                $('span #Approve').hide();
                $("span#" + ActionId + "[data-itemid='" + Id + "']").parent().parent().removeClass('strike');
                //location.reload();
            }
            else if (data.Item == 'Rejected')
            {
                if (data.Msg == "DistoryOrder" || data.Msg == "Order has been Rejected") {
                    $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                    $('#CustomOrderAlert').modal('show');
                  
                }
                else 
                {
                    $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                    $('#CustomOrderAlert').modal('show');
                    //$('span #Reject').hide();
                    //$("span#" + ActionId + "[data-itemid='" + Id + "']").parent().parent().removeClass('strike');
                     //location.reload();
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

function ClickEvent(obj) {   
    var ItemId = $(obj).parent().parent().find('td:hidden').text();
        window.open("/PurchaseOrder/AddEdit?id=" + ItemId, '_blank') 
}

function GetLastPoOrderNum(obj) {
    $('#UpdateCharges').modal('show');
    var ID = $(obj).attr('data-IdperItem');
    var _ItemOrderType = $(obj).attr('data-status'); 
    $.ajax({
        type: "GET",
        url: 'GetTopThreePOorderDetails',
        data: {
            Id: ID,
            ItemOrderType: _ItemOrderType
        },
        success: function (data) {
            $('#ItemName').val(data[0].ItemName);
            $('#ItemName').parent().addClass('input--filled');

            $('#UnitMeasure').val(data[0].UnitMeasures);
            $('#UnitMeasure').parent().addClass('input--filled');

            $('#DepartmentName').val(data[0].StockInItem);
            $('#DepartmentName').parent().addClass('input--filled');

            $('#SectionName').val(data[0].Rate);
            $('#SectionName').parent().addClass('input--filled');

            $("#ItemViewdetailgrid").kendoGrid({
                dataSource: data,
                height: 150,               
                sortable: true,                
                pageable: false,
                dataBound: function () {
                    $('#ItemViewdetailgrid').data('kendoGrid').wrapper.children(".k-grid-pager").find(".k-header").addClass("searchdropdown width35");
                },
                noRecords: {
                    template: "<b>No Record Found</b>"
                },
                rowTemplate: kendo.template($("#ItemOrderviewTemplate").html()),
                columns: [
                {
                    field: "MergeOrderID",
                    title: LastOrderno,
                    width: 110,
                },
                {
                     field: "ModifiedDate",
                     title: POOrderDate,
                     width: 110,
                },
                {
                     field: "Department",
                     title: DeptTitle,
                     width: 110,
                },
                {
                     field: "SectionName",
                     title: SectionName,
                     width: 110,
                },
                {
                     field: "RequestName",
                     title: PORequestBy,
                     width: 110,
                 },
                {
                      field: "RecievedQuantity",
                      title: ItemReceivedQuantity,
                      width: 110,
                  },
                {
                       field: "Rate",
                       title: PORate,
                       width: 110,
                   },                             
                ],
            });
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
    GetTopThreeIssuanceOrderDetail(obj)
}

function GetTopThreeIssuanceOrderDetail(obj) {
    $('#UpdateCharges').modal('show');
    var ID = $(obj).attr('data-IdperItem');
    var _ItemOrderType = $(obj).attr('data-status');
    $.ajax({
        type: "GET",
        url: 'GetTopThreeIssuanceOrderDetails',
        data: {
            Id: ID,
            ItemOrderType: _ItemOrderType
        },
        success: function (data) {
            $("#ItemIssuanceViewdetailgrid").kendoGrid({
                dataSource: data,
                height: 150,                
                sortable: true,
                pageable: false,
                dataBound: function () {
                    $('#ItemIssuanceViewdetailgrid').data('kendoGrid').wrapper.children(".k-grid-pager").find(".k-header").addClass("searchdropdown width35");
                },
                noRecords: {
                    template: "<b>No Record Found</b>"
                },
                rowTemplate: kendo.template($("#ItemIssuanceOrderviewTemplate").html()),
                columns: [
                {
                    field: "RequestNumber",
                    title: IssuanceNumber,
                    width: 110,
                },
                {
                     field: "ModifiedDate",
                     title: IssuanceDate,
                     width: 110,
                },
                {
                     field: "Department",
                     title: DeptTitle,
                     width: 110,
                },
                {
                     field: "SectionName",
                     title: SectionName,
                     width: 110,
                },
                {
                     field: "RequestName",
                     title: PORequestBy,
                     width: 110,
                },
                {
                      field: "Quantity",
                      title: POQuantity,
                      width: 110,
                },
                {
                       field: "IssuancePrice",
                       title: PORate,
                       width: 110,
                   },
                ],
            });
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function UpdateCommentItemwise(obj) {
    $('#UpdateComments').modal('show');
    $('#ItemId').val($(obj).attr('data-IdperItem'));
    SupplierTypes_ = $(obj).attr('data-SupplierTypes');
    $('#PurchaseDetailId').val($(obj).attr('data-itemid'));
}

function UpdateComments() {
    var ItemId_ = $('#ItemId').val();
    var PurchasedetailId_ = $('#PurchaseDetailId').val();
    var Remarks_ = $('#Remarks').val();
    $.ajax({
        type: "POST",
        url: 'UpdateCommentsItemwise',
        data: { ItemId: ItemId_, PurchasedetailId: PurchasedetailId_, Remarks: Remarks_, SupplierTypes: SupplierTypes_ },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            
            if (data.Item) {
                $('#UpdateComments').modal('hide');
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", " location.reload()")
                $('#CustomOrderAlert').modal('show'); 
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

function GetCommentsAutoFill()
{
    var Remarks = $("#Expression").data("kendoDropDownList").text();
    $("#Remarks").val(Remarks);
}
function Close()
{
    $("#Expression").data("kendoDropDownList").text('---Select---');
    $("#Remarks").val('');
}

function DeleteDataFilter() {
    var SearchID = $('#_OrderList').val();
    $("#PendingOrdergrid").kendoGrid('destroy').empty();
    LoadGrid(SearchID);
    var grid = $("#PendingOrdergrid").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
    grid.hideColumn(8);
          
}
