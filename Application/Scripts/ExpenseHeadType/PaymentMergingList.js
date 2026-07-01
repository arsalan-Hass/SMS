var dataSource1;
var lastRowIndex;
var dataSource;
var OrderType = "";
var MergOrderNum = "";
$(document).ready(function () {
    //localStorage.clear();
    LoadGrid(); 
    var grid = $("#PurchaseMastergrid").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);

    //CheckholidaySortingPaging();
    $("#_OrderList").kendoDropDownList({
        filter: "contains",

    });
    $("#_Supplier").kendoDropDownList({
        filter: "contains",

    });
  
})
function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow); 

}
function LoadGrid(ID_, _SupplierID) {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllOrdersDetailsByPaymentTypesList',
                data: {
                    ID: ID_,
                    SupplierID: _SupplierID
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
    $("#PurchaseMastergrid").kendoGrid({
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
        detailTemplate: kendo.template($("#Templete").html()),
        detailInit: PurchaseDetailInit,
        detailExpand: function (e) {
            //lastRowIndex = $(e.masterRow).index(".k-master-row");
            //localStorage.setItem('ExpendRow', lastRowIndex)
        },
        
        dataBound: function () {            
                this.expandRow(this.tbody.find("tr.k-master-row").first());
                if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                    //find the Grid row details based on row index
                    var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                    //If expand Row exists then it will expanded

                    this.expandRow(row);
                    this.expandRow(this.tbody.find("tr.k-master-row").first());
                    $("#PurchaseMastergrid tr td:contains('PO-')").each(function () {
                        $(this).parent().find('.deleteIcon').hide()
                    });

                }
                else {
                    //None of the Parent Grid row is expanded then,default First row is expanded
                    this.expandRow(this.tbody.find("tr.k-master-row").first());
                    $("#PurchaseMastergrid tr td:contains('PO-')").each(function(){
                             $(this).parent().find('.deleteIcon').hide()
                    });

                }                 
    },

        columns: [

            {
                field: "OrderType",
                hidden: true
            },          
            {              
                width: "40px",                             
                template: "<input type='checkbox' id='#:MergeOrderID#' name='radio-group' class='ClsOrder clsAction'> <label for='#:MergeOrderID#'></label>",
                attributes: {
                    "class": "statusactive",
                },
                
            },            
            {
                field: "MergeOrderID",
                width: "120px",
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
                 width: "120px",
                 title: POOrderDate,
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
                width: "120px",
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
                width: "120px",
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
                field: "Department",
                width: "120px",
                  title: DeptTitle,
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
                width: "120px",
                 title: SectinName,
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
                field: "Total",
                width: "110px",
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
                field: "Labor",
                title: Labor,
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
                field: "Commission",
                title: Commission,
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
                field: "Miscellaneous",
                title: Misc,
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
                width: "110px",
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
                width: "155px",
                command: [{
                    template: "<span class='messageicon newmsgicon' data-OrderType = '" + OrderType + "' title='" + ViewMode + "'  onclick='UpdateCharges(this)'><img src='../../images/eye-outline.png'></span>"
                }, 
                {
                    template: " <span class='newmsgicon approveicon' style='display:" + ViewMode + "' data-status = 'Received' title='" + PORecevied + "' onclick='ConfirmOrderStatus(this)'><img src='../../images/tick-symbol.svg'></span>"
                }, {
                    template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'PaymentforApprovalExpense'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                },
                {
                    template: "<span class='messageicon deleteIcon bg-red' data-OrderType = '" + OrderType + "' data-status = 'Reject'  title='" + POReject + "'  onclick='ConfirmDeleteOrder(this)'><img src='../../images/close.svg'></span>"
                }
                ]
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
    var Type = $(obj).attr('data-receipt')
    var _OrderType = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
     $.ajax({
        type: "GET",
        url: 'PrintOrder',
        data: { OrderId: Id, Type: Type, OrderType: _OrderType },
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
function PurchaseDetailInit(e) {

    var detailRow = e.detailRow;
    OrderType = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
 
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPaymentAndReceivedDetailList',
                data: function () {
                    return {
                        Id: ID,
                        OrderTypes: OrderType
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
    detailRow.find(".orders").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#PurchaseOrderTemplate").html()),

        columns: [
            {
                field: "RequestQuantity",
                title: POQuantity
            },
            {
                field: "ApprovedQuantity",
                title: POApproveQuantity
            },
            {
                field: "Name",
                title: POItemName
            },
            {
                field: "ItemWiseComment",
                title: ItemWiseDetail
               
            },
            //{
            //    field: "UnitMeasures",
            //    title: UnitMeasure
            //},
            {
                field: "Rate",
                title: PORate
            },
           
        ],

    });
  
}

function ConfirmDeleteOrder(obj) {
    var ItemId = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var _OrderTypes = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    $('#CustomAlertOrderDelete').find('#divAlertMessage').html(itemDeletemsg);
    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "DeleteRequestExpensePayment('" + ItemId + "' ,'" + _OrderTypes + "')")
    $('#CustomAlertOrderDelete').modal('show');
    //  }
}

function DeleteRequestExpensePayment(ItemId, OrderTypes) {
    $.ajax({
        type: "POST",
        url: 'DeleteRequestExpensePayments',
        data: { OrderIds: ItemId , _OrderTypes: OrderTypes },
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
function UpdateItem(obj) {
    
    $('#UpdateQuantity').modal('show');
    $('#UpateQuanity').val($(obj).parent().parent().find('td').first().next().text())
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
        data: { Id: ItemId, Quantity: ItemQuantity, Type: type, UnitPrice: UnitPrice, UnitId: UnitId },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            
            if (data.Item) {
                $('#UpdateQuantity').modal('hide');
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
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

function ConfirmOrderStatus(obj) {
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var Status = $(obj).attr('data-status');
    if (Status == 'Received')
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(POOrderStatusMsg);
        else
        $('#CustomAlertOrderDelete').find('#divAlertMessage').html(POOrderRejectMsg);

    //$('#CustomAlertOrderDelete').find('#divAlertMessage').html(POStatusConfirmMsg);
    $('#CustomAlertOrderDelete').find('#btnYes').attr("onclick", "UpdateMasterStatus('" + Id + "','" + Status + "')")
    $('#CustomAlertOrderDelete').modal('show');
    //  }
    }
function UpdateMasterStatus(Id, Status) {
    
    $.ajax({
        type: "POST",
        url: 'OrderStatusPaymentUpdate',
        data: { Id: Id, Status: Status },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            if (data.Item == 'Received') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Reject') {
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
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                $('#CustomOrderAlert').modal('show');
                $('span #Approve').hide();
               
                $("span#" + ActionId + "[data-itemid='" + Id + "']").parent().parent().removeClass('strike');
            }
            else if (data.Item == 'Rejected') {
                if (data.Msg == "DistoryOrder") {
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

function MergeOrder() {
    $('#CustomAlertOrderDelete').find('#divAlertMessage').html(MergeConfirmMsg);
            $('#CustomAlertOrderDelete').modal('show');
            $('#CustomAlertOrderDelete').find('#btnYes').attr('onclick', 'btnYes_callback()');
}

function btnYes_callback() {
    var array = [];
    $('table tr').each(function (index, row) {
        if ($(row).find('.ClsOrder').is(":checked")) {
            array.push({ ID: $(row).find('.ClsOrder').attr('id'), Name: OrderType })
        }
    });

    if (array.length >= 2) {
        for (var i = 0; i < array.length; i++) {
            var _OrderType = (array[i].Name);
        }
        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'InvoiceMergeOrder',
                data: { lst: newpar, OrderType: _OrderType },
                success: function (data) {
                    
                    if (data == true) {

                        $('#CustomOrderAlert').modal('show');
                        $('#CustomOrderAlert').find('#divAlertMessage').html(MergeOrderMsg);
                        $('#CustomOrderAlert').find('#btnOk').attr('onclick', 'location.reload()');
                        HidePreLoader();
                    }
                    else
                    {
                        $('#CustomOrderAlert').modal('show');
                        $('#CustomOrderAlert').find('#divAlertMessage').html(MergeOrderErrorMsg);
                        $('#CustomOrderAlert').find('#btnOk').attr('onclick', 'location.reload()');
                        HidePreLoader();
                    }

                },
                error: function (xhr, status, error) {
                    HidePreLoader();
                    var err = eval("(" + xhr.responseText + ")");
                    console.log(err.message);
                }
            });
        }

    } else {
        HidePreLoader();

        $('#CustomOrderAlert').modal('show');
        $('#CustomOrderAlert').find('#divAlertMessage').html(MergePlzMsg);
        $('#CustomOrderAlert').find('#btnOk').attr('onclick', '$("#CustomOrderAlert").modal("hide")');
    }


}

function GetOrderTypesList(obj) {
    var ID = $(obj).val();
    var SupplierID = $('#_Supplier').val();
    LoadGrid(ID, SupplierID);
    var grid = $("#PurchaseMastergrid").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);
   
    LoadGrid(ID, SupplierID);

}

function GetSupplierTypesList(obj) {
    var ID = $("#_OrderList").val();
    var SupplierID = $(obj).val();
    LoadGrid(ID, SupplierID);
    var grid = $("#PurchaseMastergrid").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);

    LoadGrid(ID, SupplierID);
}

function UpdateCharges(obj) {
    $('#UpdateCharges').modal('show');
    OrderType = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    MergOrderNum = $(obj).parent().parent().children()[3].innerHTML;
    $('#FarePrice').val($(obj).parent().parent().children()[10].innerText);
    $('#LaborPrice').val($(obj).parent().parent().children()[11].innerText);
    $('#CommissionPrice').val($(obj).parent().parent().children()[12].innerText);
    $('#MiscellaneousPrice').val($(obj).parent().parent().children()[13].innerText);
    $('#Discount').val($(obj).parent().parent().children()[14].innerText);

}

function UpdateChargesPO_RQNum(obj) {
    var _OrderType = OrderType;
    var _FarePrice = $('#FarePrice').val().trim();
    var _LaborPrice = $('#LaborPrice').val().trim();
    var _CommissionPrice = $('#CommissionPrice').val().trim();
    var _MiscellaneousPrice = $('#MiscellaneousPrice').val().trim();
    var _Discount = $('#Discount').val().trim();

    $.ajax({
        type: "POST",
        url: 'UpdateExpenseChargesAmount',
        data: { OrderNum: MergOrderNum, ExpensePayType: _OrderType, FarePrice: _FarePrice, LaborPrice: _LaborPrice, CommissionPrice: _CommissionPrice, MiscellaneousPrice: _MiscellaneousPrice, DiscountPrice: _Discount },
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

function btnDeleteIcon_hide() {
    //setTimeout(function () {
    //    $("#PurchaseMastergrid").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) {
    //        if (x.OrderType == 'PO') {
    //            $("#PurchaseMastergrid tr.k-master-row").eq(y).find('.deleteIcon').hide()
    //        }
    //    });
    //}, 2000);
}