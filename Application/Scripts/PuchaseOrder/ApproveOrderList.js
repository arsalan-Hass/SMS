var dataSource1;
var lastRowIndex;
var dataSource;
var Link = "";
var MergeOrderId = "";
var MergOrderNum = "";
var Dateformate = "";
$(document).ready(function () {
    // localStorage.clear();
    LoadGrid();
    //var grid = $("#ApproveOrdergrid").data("kendoGrid");
    //grid.bind("detailExpand", grid_detailExpand);
    //grid.hideColumn(0);
    //CheckholidaySortingPaging();
    $('#UpateQuanity, #UnitPrice').on('keypress', function (event) {
        //return (((event.which > 46) || (event.which < 57)));
        return isNumberKey(event, this)
    });

})

function isNumberKey(evt, element) {
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

    return true;
}

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}
function LoadGrid() {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllApproveOrderList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#ApproveOrdergrid .k-grid-content table tr').length == 0)
                        $('#ApproveOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    ModifiedDate: { type: "date" }
                   
                }
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    $("#ApproveOrdergrid").kendoGrid({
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
        detailTemplate: kendo.template($("#ApproveTemplete").html()),
        detailInit: PurchaseDetailInit,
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
                field: "MergeOrderID",
                title: RequestPurchaseNo,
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
                field: "RequestNumber",
                title: POOrderNo,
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
                field: "ModifiedDate",
                title: POOrderDate,
                //template: "#= kendo.toString(ModifiedDate,'MM/dd/yyyy') #",
                template: "#= kendo.toString(ModifiedDate,'dd/MM/yyyy') #",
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
                field: "RequestBy",
                title: PORequestedBy,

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
                field: "Supplier",
                title: SupplierTitle,
                template: "# if (Supplier == null) { #" +
                          "<span >N/A</span>" +
                          "# } else { #" +
                          "<span> #: Supplier#</span>" +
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
                field: "ApprovedBy",
                title: POApprovedBy,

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
                field: "Total",
                title: OrderTotal,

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
                field: "Fare",
                title: Fare,
                hidden: true,
                width: "80Px",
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
                field: "Labor",
                title: Labor,
                hidden: true,
                width: "80Px",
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
                field: "Commission",
                title: Commission,
                hidden: true,
                width: "80Px",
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
                field: "Miscellaneous",
                title: Misc,
                hidden: true,
                width: "80Px",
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
                field: "TotalDiscount",
                title: TotalDiscount,
                hidden: true,
                width: "40Px",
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
                field: "GrandTotal",
                title: POTotal,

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
                    template: "<span class='messageicon newmsgicon' title='" + Edit + "'  onclick='UpdateCharges(this)'><img src='../../images/eye-outline.png'></span>"
                },
                    {
                        template: " <span class='newmsgicon approveicon' style='display:" + ViewMode + "' data-status = 'MergedPayments' title='" + PORecevied + "' onclick='ConfirmOrderStatus(this)'><img src='../../images/tick-symbol.svg'></span>"
                    }, {
                        template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'ApprovePurchase'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                    }
                //{
                //    template: "<span class='messageicon newmsgicon bg-red reejectiicon' data-status = 'Reject'  title='" + POReject + "'  onclick='UpdateMasterStatus(this)'><img src='../../images/reject.png'></span>"
                //}
                ]
            },
        ]
    });
}

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
   // window.open('/PurchaseOrder/PrintOrder?OrderId='+Id +'&Type='+Type);
    $.ajax({
        type: "GET",
        url: '/PurchaseOrder/PrintOrder',
        data: { OrderId: Id, Type: Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/OrderPrint/" + data + ".pdf", "_blank")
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
function PurchaseDetailInit(e) {

    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllApproveItemList',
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
    detailRow.find(".ApproveItemgrid").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#ApproveOrderTemplate").html()),

        columns: [
            {
                field: "Name",
                title: POItemName
            },
            {
                field: "ItemWiseComment",
                title: ItemWiseDetail

            },
            {
                field: "ApprovedQuantity",
                title: POQuantiyOrder
            },
            {
                field: "ReceivedQuantity",
                title: POReceiveQuantity
            },
            {
                field: "Rate",
                title: PONewRate
            },
             {
                 field: "NewRate",
                 title: POOldRate
             },
             
            {
                title: Action,

            }
        ],

    });
}

function UpdateCharges(obj) {
    $('#UpdateCharges').modal('show');
    MergOrderNum = $(obj).parent().parent().children()[1].innerHTML;
    $('#FarePrice').val($(obj).parent().parent().children()[8].innerText);
    $('#LaborPrice').val($(obj).parent().parent().children()[9].innerText);
    $('#CommissionPrice').val($(obj).parent().parent().children()[10].innerText);
    $('#MiscellaneousPrice').val($(obj).parent().parent().children()[11].innerText);
    $('#Discount').val($(obj).parent().parent().children()[12].innerText);
     
}
function updateChargesagainstPONum() {
    var _OrderType = 'PO';
    var _FarePrice = $('#FarePrice').val().trim();
    var _LaborPrice = $('#LaborPrice').val().trim();
    var _CommissionPrice = $('#CommissionPrice').val().trim();
    var _MiscellaneousPrice = $('#MiscellaneousPrice').val().trim();
    var _Discount = $('#Discount').val().trim();
    $.ajax({
        type: "POST",
        url: 'UpdateChargesAmount',
        data: { OrderNum: MergOrderNum, OrderType: _OrderType, FarePrice: _FarePrice, LaborPrice: _LaborPrice, CommissionPrice: _CommissionPrice, MiscellaneousPrice: _MiscellaneousPrice, DiscountPrice: _Discount },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateCharges').modal('hide');
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').unbind('click');
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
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
}
function UpdateItem(obj) {
    $('#UpdateQuantity').modal('show');
    $('#UpateQuanity').val($(obj).parent().parent().children()[3].innerText);
    $('#ItemId').val($(obj).attr('data-ItemId'));
    $('#Update_type').val($(obj).attr('data-type'));
    $('#UnitID').val($(obj).attr('data-UnitId'));
    $('#UnitPrice').val($(obj).attr('data-rate'));
    MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
}
function UpdateOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateQuanity').val().trim();
    var type = $('#Update_type').val();
    var UnitPrice = $('#UnitPrice').val();
    var UnitId = $('#UnitID').val();
    //if ($('#UpateQuanity').val() != "" || $('#UnitPrice').val() != "") {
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
                    $('#CustomOrderAlert').find('#btnOk').unbind('click');
                    $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                    $('#CustomOrderAlert').modal('show');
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
   // }

}

function UpdateServices(obj) {
    $('#UpdateServiceQuantity').modal('show');
    $('#UpateQuanityService').val($(obj).parent().parent().children()[3].innerText);
    $('#ItemIdService').val($(obj).attr('data-ItemId'));
    $('#Update_typeService').val($(obj).attr('data-type'));
    $('#UnitIDService').val($(obj).attr('data-UnitId'));
    $('#UnitPriceService').val($(obj).attr('data-rate'));
    MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
}
function UpdateServiceOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateQuanityService').val().trim();
    var type = $('#Update_typeService').val();
    var UnitPrice = $('#UnitPriceService').val();
    var UnitId = $('#UnitIDService').val();
    //if ($('#UpateQuanity').val() != "" || $('#UnitPrice').val() != "") {
    $.ajax({
        type: "POST",
        url: 'UpdateServiceOrder',
        data: { Id: ItemId, Quantity: ItemQuantity, Type: type, UnitPrice: UnitPrice, UnitId: UnitId, OrderId: MergeOrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateServiceQuantity').modal('hide');
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').unbind('click');
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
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
    // }

}

function UpdateAsset(obj) {
    $('#UpdateAssetQuantity').modal('show');
    $('#UpateQuanityAsset').val($(obj).parent().parent().children()[3].innerText);
    $('#ItemIdAsset').val($(obj).attr('data-ItemId'));
    $('#Update_typeAsset').val($(obj).attr('data-type'));
    $('#UnitIDAsset').val($(obj).attr('data-UnitId'));
    $('#UnitPriceAsset').val($(obj).attr('data-rate'));
    MergeOrderId = $(obj).parent().parent().parentsUntil('.k-detail-row').parent().prev().children()[1].innerHTML;
}
function UpdateAssetOrder() {
    var ItemId = 0;//$('#ItemId').val();
    var ItemQuantity = $('#UpateQuanityAsset').val().trim();
    var type = $('#Update_typeAsset').val();
    var UnitPrice = $('#UnitPriceAsset').val();
    var UnitId = $('#UnitIDAsset').val();
    //if ($('#UpateQuanity').val() != "" || $('#UnitPrice').val() != "") {
    $.ajax({
        type: "POST",
        url: 'UpdateAssetOrder',
        data: { Id: ItemId, Quantity: ItemQuantity, Type: type, UnitPrice: UnitPrice, UnitId: UnitId, OrderId: MergeOrderId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item) {
                $('#UpdateAssetQuantity').modal('hide');
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').unbind('click');
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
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
    // }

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
    var Order = {
        Id : obj.parentElement.parentElement.firstChild.nextElementSibling.textContent,
        Status: $(obj).attr('data-status')
    }
    if (Order.Status == 'MergedPayments')
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POReceivedOrderMsg);

    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "UpdateMasterStatus('" + Order.Id + "','" + Order.Status + "')")
    $('#ConfirmAlertOrder').modal('show');
}
function UpdateMasterStatus(Id, Status) {
    //var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //var Status = $(obj).attr('data-status');
    $.ajax({
        type: "POST",
        url: 'OrderStatusUpdate',
        data: { Id: Id, Status: Status },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'MergedPayments') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", " $('#CustomOrderAlert').modal('hide')")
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

function ConfirmUpdateItem(obj) {
    var Item = {
        ID: $(obj).attr('data-itemid'),
        Status: $(obj).attr('data-status'),
        ItemId: $(obj).attr('data-IdperItem'),
        ActionId: $(obj).attr('id'),
        OrderId : $(obj).attr('data-OrderID')
    }
  
    if (Item.Status == 'Received')
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POReceivedOrderItemMsg);
    else
        $('#ConfirmAlertOrder').find('#divAlertMessage').html(POOrderItemPendingMsg);



  
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "UpdateItemStatus('" + Item.ID + "','" + Item.Status + "','" + Item.ItemId + "','" + Item.ActionId + "','" + Item.OrderId + "')")
    $('#ConfirmAlertOrder').modal('show');
}

function UpdateItemStatus(Id, Status, ItemId, ActionId, OrderId) {
    $("span#" + ActionId + "[data-itemid='" + Id + "']").hide()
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
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Rejected') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Received') {
                
                    $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                    $('#CustomOrderAlert').modal('show');
                
            }
    else if (data.Item == 'Pending') {
        if (data.Msg == 'DistoryOrder') {
            location.reload();
        }
        else {
            $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
            $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
            $('#CustomOrderAlert').modal('show');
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

function ItemsReceiveOrderClick() {
    window.open("/ItemsReceiveOrder/AddEdit", '_blank');
}

function ConfirmDeleteOrder(obj) {

    //  if ($('#WritePrivledges').val() == "Allow") {
    //var grid = $(".orders").data("kendoGrid");
    //var $tr = $(obj).closest("tr");
    //grid.removeRow($tr);
    //$(".orders").data("kendoGrid").dataSource.read();
    //$(".orders").data("kendoGrid").refresh();
    //var ItemId = $(obj).attr('data-ItemId');
    //var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent,
    var ItemId = $(obj).attr('data-itemid');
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

function orderDateFilter(element) {
    element.kendoDatePicker({
        format: "dd/MM/YYYY" // set custom defined format
    });
}



