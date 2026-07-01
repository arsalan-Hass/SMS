var dataSource1;
var lastRowIndex;
var dataSource;
var _PageLoadCheck = true;
var _btnHide ='' ;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    LoadGrid();
    btnApproveIcon_hide();
    //var grid = $("#PaymentOrdergrid").data("kendoGrid");
    //grid.bind("detailExpand", grid_detailExpand);
    //grid.hideColumn(0);
    //CheckholidaySortingPaging();


})
function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}
//function LoadGrid(State) {
//    dataSource = new kendo.data.DataSource({
//        transport: {
//            read: {
//                async: true,
//                type: 'GET',
//                url: 'GetAllPaymentApprovedList',
//                contentType: 'application/json; charset=utf-8',
//                dataType: 'json',
//                beforeSend: function () {
//                    ShowPreLoader();
//                },
//                complete: function () {
//                    HidePreLoader();
//                    //EntireRowClickable();

//                    if ($('#PaymentOrdergrid .k-grid-content table tr').length == 0)
//                        $('#PaymentOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
//                },
//                cache: false
//            }
//        },
//        schema: {
//            data: function (resst) {
//                return resst;
//            },
//            total: function (resst) {
//                return resst.length; // total number of items
//            },
//            model: {
//                fields: {
//                    ModifiedDate: { type: "date" }
//                }
//            }
//        },
//        serverFiltering: false,
//        pageSize: 15,
//        filter: State.filter,
//        page: State.page,
//        sort: State.sort,
//    });
//    $("#PaymentOrdergrid").kendoGrid({
//        dataSource: dataSource,
//        height: 600,
//        sortable: true,
//        pageable: true,
//        page: OnPagingSorting,
//        filterable: {
//            mode: "row"
//        },
//        pageable: {
          
//            messages: {
//                empty: ""
//            }
//        },
//        detailTemplate: kendo.template($("#PaymentTemplete").html()),
//        detailInit: PaymentDetailInit,
//        detailExpand: function (e) {
//            lastRowIndex = $(e.masterRow).index(".k-master-row");
//            localStorage.setItem('ExpendRow', lastRowIndex)
//        },
//        dataBound: function (e) {
//            SaveGridState(e.sender.dataSource);
//            //this.expandRow(this.tbody.find("tr.k-master-row").first());
//            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
//                //find the Grid row details based on row index
//                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
//                $("#PaymentOrdergrid").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.IsAnonymous) { $('#PaymentOrdergrid .k-master-row').eq(y).css("background-color", "#fbea9a") } })
//                //If expand Row exists then it will expanded
//                this.expandRow(row);
//            }
//            else {

//                //None of the Parent Grid row is expanded then,default First row is expanded
//                $("#PaymentOrdergrid").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.IsAnonymous) { $('#PaymentOrdergrid .k-master-row').eq(y).css("background-color", "#fbea9a") } })
//                this.expandRow(this.tbody.find("tr.k-master-row").first());

//            }

//        },
//        columns: [

//            {
//                field: "PaymentMode",
//                width: "120px",
//                title: Status,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                },
//                attributes: {

//                    "class": "# if (PaymentMode == 'Pending') { #" +
//                              "statusactive" +
//                             "# } else { #" +
//                             "" +
//                             "# } #",
//                }
//            },

//            {
//                field: "MergeOrderID",
//                title: POOrderNo,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }
//            },
//            {
//                field: "ModifiedDate",
//                title: POReceivedDate,
//                //template: "#= kendo.toString(ModifiedDate,'dd/MM/yyyy') #",
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        template: function (args) {
//                            args.element.kendoDatePicker({
//                                format: "dd/MM/yyyy"
//                            });
//                        }
//                    },
//                    template: function (e) {
//                        e.element.addClass("k-textbox")
//                    },
//                    operators: {
//                        string: {
//                            eq: "Equal to",

//                        }
//                    }
//                }

//            },

//            {
//                field: "ApprovedBy",
//                title: ReportApproved,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operator: "contains",
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },

//             {
//                 field: "ReceivedBy",
//                 title: IssuanceReceived,
//                 filterable: {
//                     cell: {
//                         delay: 10,
//                         showOperators: false,
//                         operator: "contains",
//                         template: function (e) {
//                             e.element.addClass("k-textbox")
//                         }
//                     }
//                 }

//             },
//            {
//                field: "Total",
//                title: POTotal,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "AdvPaymentAmount",
//                title: POAdvPaymentAmount,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                field: "RemainingTotal",
//                title: Remaining,
//                filterable: {
//                    cell: {
//                        delay: 10,
//                        showOperators: false,
//                        operators: {
//                            string: {
//                                contains: "Contains",
//                                eq: "Is equal to",
//                                special: "Contains special characters",
//                            }
//                        },
//                        template: function (e) {
//                            e.element.addClass("k-textbox")
//                        }
//                    }
//                }

//            },
//            {
//                title: Action,
//                //command: [{
//                //    template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'Payment'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
//                //}

//                //]
//            },
//        ],
        
//        rowTemplate: kendo.template($("#PaymentMasterRowTemp").html())
        
        

        
//    });
//}

function PrintOrder(obj) {
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.textContent;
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

function PaymentDetailInit(e) {
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPaymentApprovedItemList',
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
    detailRow.find(".orders1").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: true,
        rowTemplate: kendo.template($("#PaymentItemTemplate").html()),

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
                field: "Received_Quanity",
                title: POReceiveQuantity
            },
            {
                field: "Rate",
                title: UnitPrice
            },
            {
                 field: "ItemTotal",
                 title: TotalRate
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

function ConfirmPaymentProcess(obj) {
    var Order = {
        Id: obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.textContent,
        //Status: $(obj).attr('data-status')
    }
    $('#ConfirmAlertOrder').find('#divAlertMessage').html(ConfirmPaymentStatus);
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "UpdatePaymentMasterStatus('" + Order.Id + "')")
    $('#ConfirmAlertOrder').modal('show');
}
function UpdatePaymentMasterStatus(Id) {
    //var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //var Status = $(obj).attr('data-status');
    $.ajax({
        type: "GET",
        url: 'PaymentProcess',
        data: { Id: Id},
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (actions) {
            if (actions = 'Paid') {
                $('#CustomOrderAlert').find('#divAlertMessage').html(Orderpaymentprocess);
                $('#CustomOrderAlert').find('#btnOk').attr("onclick", "location.reload()")
                $('#CustomOrderAlert').modal('show');
                btnApproveIcon_hide();
            }
            else {
                $('#CustomOrderAlert').find('#divAlertMessage').html(Orderpaymentprocess);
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

function GetGridState() {
    var page = '';
    var sort = '';
    var filter = '';
    if (localStorage.page && localStorage.page != "undefined") {
        page = JSON.parse(localStorage.page);
    }
    if (localStorage.sort && localStorage.sort != "undefined") {
        sort = JSON.parse(localStorage.sort);
    }
    if (localStorage.filter && localStorage.filter != "undefined") {
        filter = JSON.parse(localStorage.filter);
    }
    return { page, filter, sort }
}

function SaveGridState(e) {
    localStorage.page = JSON.stringify(e.page())
    localStorage.filter = JSON.stringify(e.filter())
    localStorage.sort = JSON.stringify(e.sort())


}

function LoadGrid() {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPaymentOrderByInvNumList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#PaymentOrdergrid .k-grid-content table tr').length == 0)
                        $('#PaymentOrdergrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#PaymentOrdergrid").kendoGrid({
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

        detailTemplate: kendo.template($("#PaymentTemplete").html()),
        detailInit: detailInit,
        dataBound: function (e) {          
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
       
        columns: [

            {
             field: "PaymentMode",
             width: "140px",
             title: Status,
             filterable: {
                 cell: {
                     delay: 10,
                     showOperators: false,
                     operator: "contains",
                     template: function (e) {
                         e.element.addClass("k-textbox")
                     }
                 }
             },
             attributes: {

                 "class": "# if (PaymentMode == '"+ Pending +"') { #" +
                           "statusactive " + 
                          "# } else { #" +
                          "statusinactive" +
                          "# } #",
               
             }

         },           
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
                    template: "<span class='newmsgicon approveicon ' title='" + ViewMode + "' onclick='ConfirmPaymentProcess(this)'><img src='../../images/tick-symbol.svg'></span>",
             
                    },
                {               
                    template: "<span class='messageicon newmsgicon bg-red printicon' style='display:" + ViewMode + "' data-receipt = 'Payment'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
 
                }
                ]
               
            },

        ]
    });
}

function detailInit(e) {
    var detailRow = e.detailRow;
    var ID = e.masterRow[0].firstElementChild.nextElementSibling.nextElementSibling.textContent;
    dataSource1 = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllPaymentApprovedList',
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
    detailRow.find(".PaymentItemgrid").kendoGrid({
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

        detailTemplate: kendo.template($("#PaymentMasterRowTemp").html()),
        detailInit: PaymentDetailInit,
        dataBound: function () {
            // this.expandRow(this.tbody.find("tr.k-master-row").first());
            if (localStorage.getItem('ExpendRow') != null && localStorage.getItem('ExpendRow') != undefined) {
                //find the Grid row details based on row index
                var row = $(this.tbody).find("tr.k-master-row:eq(" + localStorage.getItem('ExpendRow') + ")");
                $("#PaymentOrdergrid").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.IsAnonymous) { $('#PaymentOrdergrid .k-master-row').eq(y).css("background-color", "#fbea9a") } })
                //If expand Row exists then it will expanded
                this.expandRow(row);
            }
            else {

                //None of the Parent Grid row is expanded then,default First row is expanded
                $("#PaymentOrdergrid").data('kendoGrid').dataSource._pristineData.forEach(function (x, y) { if (x.IsAnonymous) { $('#PaymentOrdergrid .k-master-row').eq(y).css("background-color", "#fbea9a") } })
                this.expandRow(this.tbody.find("tr.k-master-row").first());

            }
        },

        columns: [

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
                field: "DepartmentName",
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
                                field: "AdvPaymentAmount",
                                title: POAdvPaymentAmount,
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
                                field: "RemainingTotal",
                                title: Remaining,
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

function btnApproveIcon_hide() {
    setTimeout(function(){
        $(".statusinactive").each(function () {
        $(this).parent().find('.approveicon').hide()
    });
    }, 2000);
}

function UpdateCharges(obj) {
    $('#UpdateCharges').modal('show');
    MergOrderNum = $(obj).parent().parent().children()[1].innerHTML;
    $('#FarePrice').val($(obj).parent().parent().children()[9].innerText);
    $('#LaborPrice').val($(obj).parent().parent().children()[10].innerText);
    $('#CommissionPrice').val($(obj).parent().parent().children()[11].innerText);
    $('#MiscellaneousPrice').val($(obj).parent().parent().children()[12].innerText);
    $('#Discount').val($(obj).parent().parent().children()[13].innerText);

}


