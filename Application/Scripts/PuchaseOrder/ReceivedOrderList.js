var dataSource1;
var lastRowIndex;
var dataSource;
var MergOrderNum = "";
var OrderType = "";
$(document).ready(function () {
    // localStorage.clear();
    LoadGrid();
    //var grid = $("#ReceivedOrdergrid").data("kendoGrid");
    //grid.bind("detailExpand", grid_detailExpand);
    //grid.hideColumn(0);
    //CheckholidaySortingPaging();


})
function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
   // window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type);
    $.ajax({
        type: "GET",
        url: 'PrintOrder',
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
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.nextElementSibling.textContent
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllReceivedItemList',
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

                   },
                cache: false
            }
        },
        serverFiltering: false,
        pageSize: 15
    });
    detailRow.find(".orders1").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#ReceivedItemTemplate").html()),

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
                field: "RequestQuantity",
                title: POApproveQuantity
            },
            {
                field: "ApprovedQuantity",
                title: POReceiveQuantity
            },
            {
                field: "OldPrice",
                title: POOLRate
            },
            {
                field: "Rate",
                title: PORate
            },
            {
                 field: "ItemTotal",
                 title: POTotal
                 //title: POReceivedItemTotal
            }

       
        ],

    });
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
    $('#ConfirmAlertOrder').find('#divAlertMessage').html(POPaymentConfirm);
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

            if (data.Item == 'Approve') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Reject') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Received') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "$('#CustomOrderAlert').modal('hide')")
                $('#CustomOrderAlert').modal('show');
            }
            else if (data.Item == 'Payment') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(data.Msg);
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

function LoadGrid() {
    dataSource = new kendo.data.DataSource({
                transport: {
                    read: {
                        async: true,
                        type: 'GET',
                        url: 'GetAllReceivedOrderList',
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        beforeSend: function () {
                            ShowPreLoader();
                        },
                        complete: function () {
                            HidePreLoader();
                            //EntireRowClickable();

                            if ($('#ReceivedOrdergrid .k-grid-content table tr').length == 0)
                                $('#ReceivedOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
            $("#ReceivedOrdergrid").kendoGrid({
                dataSource: dataSource,
                //height: 600,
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

        detailTemplate: kendo.template($("#template").html()),
        detailInit: detailInit,
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        columns: [

            {
                field: "InvoiceNumber",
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
                                 field: "CreatedDate",
                                 title: POReceivedDate,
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
                                field: "Supplier",
                                title: SupplierTitle,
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
                width: '211px',
                command: [{
                    template: " <span class='newmsgicon approveicon' style='display:" + ViewMode + "' data-status = 'Payment' title='" + POPaymentTitle + "' onclick='ConfirmOrderStatus(this)'><img src='../../images/tick-symbol.svg'></span>"
                }, {
                    template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'Received'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                }
                //{
                //    template: "<span class='messageicon newmsgicon bg-red reejectiicon' data-status = 'Reject'  title='" + POReject + "'  onclick='UpdateMasterStatus(this)'><img src='../../images/reject.png'></span>"
                //}
                ]
            },
           
        ]
    });
}

function detailInit(e) {
            var detailRow = e.detailRow;
            var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
            dataSource1 = new kendo.data.DataSource({
            transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllReceivedItemListInvNum',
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
            detailRow.find(".orders").kendoGrid({
        dataSource: dataSource1,
        //height: 600,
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

        detailTemplate: kendo.template($("#template1").html()),
        detailInit: PurchaseDetailInit,
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },

        columns: [

            {
                field: "OrderType",
                hidden: true
            }, 
            {
                field: "MergeOrderID",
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
                title: POReceivedDate,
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
                  field:"DepartmentName",
                  title: DeptTitle,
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
                 title: SectinName,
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
                 width:"60Px",
                 command: [{
                     template: "<span class='messageicon newmsgicon' title='" + ViewMode + "' onclick='UpdateCharges(this)'><img src='../../images/eye-outline.png'></span>"
                 },
                 ]
             },
           
        ]
    });
}

function UpdateCharges(obj) {
    $('#UpdateCharges').modal('show');
    OrderType = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    MergOrderNum = $(obj).parent().parent().children()[2].innerHTML;
    $('#FarePrice').val($(obj).parent().parent().children()[8].innerText);
    $('#LaborPrice').val($(obj).parent().parent().children()[9].innerText);
    $('#CommissionPrice').val($(obj).parent().parent().children()[10].innerText);
    $('#MiscellaneousPrice').val($(obj).parent().parent().children()[11].innerText);
    $('#Discount').val($(obj).parent().parent().children()[12].innerText);

}
function updateChargesagainstPONum() {
    var _OrderType = OrderType;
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



