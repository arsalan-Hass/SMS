$(document).ready(function () {
    //LoadItems();
    //LoadNoOfItems();
    //LoadTopIssuance();
    //LoadReceiptOrder();

    //$("#ExportBtn").on("click", function () {
    //    var draw = kendo.drawing;

    //    draw.drawDOM($("#export"), {
    //        //avoidLinks: true,
    //       // paperSize: "A4"
    //    })
    //    .then(function (root) {
    //        return draw.exportPDF(root, 
    //            {paperSize: "auto",
    //            margin: { left: "1cm", top: "1cm", right: "1cm", bottom: "1cm" }

    //    });
    //    })
    //    .done(function (data) {
    //        kendo.saveAs({
    //            dataURI: data,
    //            fileName: "Dashboard.pdf"
    //        });
    //    });
    //}); 

    while ($('.Total h1').height() > 77) {
        $('.Total h1').css('font-size', (parseInt($('.Total h1').css('font-size')) - 1) + "px");
    }

    $("#accordion").sortable();
    $('.ui-sortable-handle').css('cursor', 'move')
    $('#ExportBtn').click(function () {
        var draw = kendo.drawing;

        draw.drawDOM($("#accordion"), {
            avoidLinks: true,
           // DefaultFontFamily: "Arial Unicode MS",
            //paperSize: "A4"
        })
        .then(function (root) {
            return draw.exportPDF(root);
        })
        .done(function (data) {
            kendo.saveAs({
                dataURI: data,
                fileName: "avoid-links.pdf",

                
            });
        });
    });
   
});


function LoadItems() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: '/Dashboard/GetTopPendingOrderList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListItems .k-grid-content table tr').length == 0)
                        $('#DivListItems .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">'+ NoRecordFound +'</td>');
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
                    ModifiedDate: { type: "date" },
                   // PurchaseOrderMasterID: { type: "integer" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15
    });



    $("#NotReceivedgrid").kendoGrid({
       pdf: {
                    allPages: true,
                    avoidLinks: true,
                    paperSize: "A4",
                    margin: { top: "2cm", left: "1cm", right: "1cm", bottom: "1cm" },
                    landscape: true,
                    repeatHeaders: true,
                    template: $("#page-template").html(),
                    scale: 0.8
                    },
        dataSource: dataSource,
        height: 250,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>"+NoRecordFound+"</b>"
        },
        rowTemplate: kendo.template($("#NotReceivedgridTemplate").html()),
        dataBound: function () {
            //ContextMenuStop('DivListItems'),
            // ListingHeaderSet("#DivListItems")
            this.pager.element.hide();
        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()

            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)

        },
        //filterable: {
        //    mode: "row"
        //},

        columns: [
            {
                field: "MergeOrderID",
                title: PORequestNo,
                width: '130px',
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
        

            //{
            //    field: "Name",
            //    title: PORequestedBy,
            //    filterable: {
            //        cell: {
            //            delay: 10,
            //            showOperators: false,
            //            operator: "contains",
            //            template: function (e) {
            //                e.element.addClass("k-textbox")
            //            }
            //        }
            //    }

            //},
             {
                 field: "OrderStatus",
                 title: OrderStatus,
                 width: '240px',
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
                width: '120px',
                // template: "#= kendo.toString(ModifiedDate,'MM/dd/yyyy') #",

                filterable: {
                         cell: {
                             delay: 10,
                             showOperators: false,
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
                width: '85px',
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

            }
        ]


    });


}
function LoadNoOfItems() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: '/Dashboard/GetNoOfItems',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListItems .k-grid-content table tr').length == 0)
                        $('#DivListItems .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' +NoRecordFound+ '</td>');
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
            }
           
        },
        serverFiltering: false,
        pageSize: 5
    });

    $("#NoOfItemgrid").kendoGrid({
        pdf: {
            allPages: true,
            avoidLinks: true,
            paperSize: "A4",
            margin: { top: "2cm", left: "1cm", right: "1cm", bottom: "1cm" },
            landscape: true,
            repeatHeaders: true,
            template: $("#page-template").html(),
            scale: 0.8
        },
        dataSource: dataSource,
        height: 250,
        sortable: true,
        pageable: {
            buttonCount: 1,
            info: false,
            numeric:false
        },
        noRecords: {
            template: "<b>"+NoRecordFound+"</b>"
        },
       // rowTemplate: kendo.template($("#NoOfItemsTemplate").html()),
        dataBound: function () {

        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()

            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)

        },
        //filterable: {
        //    mode: "row"
        //},

        columns: [
            {
                field: Pagetype,
                title: ItemName,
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
        ]
    });

    $('.Total h1').css('font-size', '3em');
        while( $('.Total h1').height() > 77 ) {
        $('.Total h1').css('font-size', (parseInt($('.Total h1').css('font-size')) - 1) + "px" );
    }    

}
function LoadTopIssuance() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: '/Dashboard/GetTopIssuanceList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListItems .k-grid-content table tr').length == 0)
                        $('#DivListItems .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' +NoRecordFound+ '</td>');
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
            }

        },
        serverFiltering: false,
        pageSize: 5
    });



    $("#issuancegrid").kendoGrid({
        pdf: {
            allPages: true,
            avoidLinks: true,
            paperSize: "A4",
            margin: { top: "2cm", left: "1cm", right: "1cm", bottom: "1cm" },
            landscape: true,
            repeatHeaders: true,
            template: $("#page-template").html(),
            scale: 0.8
        },
        dataSource: dataSource,
        height: 250,
        sortable: true,
        pageable: {
            pageSize: 5,
            buttonCount: 3,
          
          
        },
        noRecords: {
            template: "<b>"+NoRecordFound+"</b>"
        },
        rowTemplate: kendo.template($("#TopIssuanceTemplate").html()),
        dataBound: function () {
            //ContextMenuStop('DivListItems'),
            // ListingHeaderSet("#DivListItems")
            this.pager.element.hide();
        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()

            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)

        },
        //filterable: {
        //    mode: "row"
        //},

        columns: [
            {
                field: "RequestNumber",
                title: PORequestNo,
                width: '100px',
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
                field: "ItemName_en",
                title: POItemName,
                width: '120px',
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
                 field: "Quantity",
                 title: Quanity,
                 width: '70px',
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
                 width: '90px',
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
                 template: "#if(Department != null){# #: Department # #}else{# #: 'N/A' # #}#"

             },
            {
                field: "Amount",
                title: POTotal,
                width: '80px',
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

            }
        ]


    });


}
function LoadReceiptOrder() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: '/Dashboard/GetTopReceiptList',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListItems .k-grid-content table tr').length == 0)
                        $('#DivListItems .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">'+NoRecordFound+'</td>');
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
                    ModifiedDate: { type: "date" },
                    // PurchaseOrderMasterID: { type: "integer" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15
    });



    $("#Receiptsgrid").kendoGrid({
        pdf: {
            allPages: true,
            avoidLinks: true,
            paperSize: "A4",
            margin: { top: "2cm", left: "1cm", right: "1cm", bottom: "1cm" },
            landscape: true,
            repeatHeaders: true,
            template: $("#page-template").html(),
            scale: 0.8
        },
        dataSource: dataSource,
        height: 250 ,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>"+NoRecordFound+"</b>"
        },
        rowTemplate: kendo.template($("#LastReceiptTemplate").html()),
        dataBound: function () {
            //ContextMenuStop('DivListItems'),
            // ListingHeaderSet("#DivListItems")
            this.pager.element.hide();
        },
        sort: function (e) {
            setTimeout(function () {
                //   ContextMenuStop('DivListItems')
                //  saveFilterState()

            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListItems')
                //  saveFilterState()
            }, 10)

        },
        //filterable: {
        //    mode: "row"
        //},

        columns: [
            {
                field: "MergeOrderID",
                title: PORequestNo,
                width: '120px',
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


            //{
            //    field: "Name",
            //    title: PORequestedBy,
            //    filterable: {
            //        cell: {
            //            delay: 10,
            //            showOperators: false,
            //            operator: "contains",
            //            template: function (e) {
            //                e.element.addClass("k-textbox")
            //            }
            //        }
            //    }

            //},
             //{
             //    field: "UserLoginID",
             //    title: POApprovedBy,
             //    filterable: {
             //        cell: {
             //            delay: 10,
             //            showOperators: false,
             //            operator: "contains",
             //            template: function (e) {
             //                e.element.addClass("k-textbox")
             //            }
             //        }
             //    }

             //},
            {
                field: "ModifiedDate",
                title: POOrderDate,
                template: "#= kendo.toString(ModifiedDate,'MM/dd/yyyy') #",
                width: '100px',
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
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

            },{
                field: "TotalQuantity",
                title: POQuantity,
                width: '100px',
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
                title: POTotal,
                width: '100px',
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

            }
        ]

    });
}
function ShowTable() {
    if ($('#NoOfItemgrid').css('display') == 'none') {
        $('#NoOfItemgrid').css('display', 'block');
        $('#TotalItemCount').parent().hide();
        $('.clsExport').css('display', 'none');
    }
    else {
        $('#NoOfItemgrid').css('display', 'none');
        $('#TotalItemCount').parent().show();
        $('.clsExport').css('display', 'inline-block');
    }
}


function OrderClickEvent(e) {
    //alert('order');
   // if ($('#WritePrivledges').val() == "Allow") {
    var ItemId = $(e).attr('data-ItemId');
    var Status = $(e).attr('data-Status');
    if (Status == 'Approved for Purchase')
        window.open("/PurchaseOrder/ApproveOrderList?ViewMode=1&POid=" + ItemId, '_blank');
    else if (Status == 'Generate Order')
        window.open("/PurchaseOrder/GenerateOrderList?ViewMode=1&POid=" + ItemId, '_blank');
    else if (Status == 'Received Order')
        window.open("/PurchaseOrder/ReceivedOrderList?ViewMode=1&POid=" + ItemId, '_blank');
    else if (Status == 'Approval Pending')
        window.open("/PurchaseOrder/PurchaseOrderList?ViewMode=1&POid=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    //}
}

function TopIssuanceClickEvent(e) {
    //alert('order');
    // if ($('#WritePrivledges').val() == "Allow") {
    var ItemId = $(e).attr('data-ItemId');
    window.open("/IssuanceItem/AddEdit?id=" + ItemId+"&ViewMode=1", '_blank');
    // GridDocumentItems(ItemId);
    //}
}

function lastDayReceiptClickEvent(e) {
   
    //var ItemId = $(e).attr('data-ItemId');
    //window.open("/PurchaseOrder/AddEdit?id=" + ItemId + "&ViewMode=1", '_blank');
    var ItemId = $(e).attr('data-ItemId');
    var Status = $(e).attr('data-Status');
    window.open("/PurchaseOrder/PaymentApprovedList?ViewMode=1&POid=" + ItemId, '_blank');
}

function NoOfItems() {
    window.open("/Dashboard/ExportNoOfItems");
}


