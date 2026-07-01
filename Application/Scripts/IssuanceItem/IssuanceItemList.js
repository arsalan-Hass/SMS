var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var _StartDate = "";
var _EndDate = "";
var dataSource;
$(document).ready(function () {
    LoadGrid();
    var grid = $("#DivIssuanceItemList").data("kendoGrid");
    grid.bind("detailExpand", grid_detailExpand);
    grid.hideColumn(0);

    function startChange() {
        var startDate = start.value(),
        endDate = end.value();

        if (startDate) {
            startDate = new Date(startDate);
            startDate.setDate(startDate.getDate());
            end.min(startDate);
        } else if (endDate) {
            start.max(new Date(endDate));
        } else {
            endDate = new Date();
            start.max(endDate);
            end.min(endDate);
        }
    }

    function endChange() {
        var endDate = end.value(),
        startDate = start.value();

        if (endDate) {
            endDate = new Date(endDate);
            endDate.setDate(endDate.getDate());
            start.max(endDate);
        } else if (startDate) {
            end.min(new Date(startDate));
        } else {
            endDate = new Date();
            start.max(endDate);
            end.min(endDate);
        }
    }

    var start = $("#StartDate").kendoDatePicker({
        change: startChange,
        // value: new Date()
    }).data("kendoDatePicker");

    var end = $("#EndDate").kendoDatePicker({
        change: endChange,
        // value: new Date()
    }).data("kendoDatePicker");

    start.max(end.value());
    end.min(start.value());

    $("#StartDate, #EndDate").parent().parent().parent().addClass('input--filled');

    $('#StartDate, #EndDate').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });


})

function grid_detailExpand(e) {
    console.log(e.masterRow, e.detailRow);

}
function LoadItems1() {

    //var dataSource = new kendo.data.DataSource({
    //    transport: {
    //        read: {
    //            async: true,
    //            type: 'GET',
    //            url: 'GetAllIssuanceItem',
    //            contentType: 'application/json; charset=utf-8',
    //            dataType: 'json',
    //            beforeSend: function () {
    //                ShowPreLoader();
    //            },
    //            complete: function () {
    //                HidePreLoader();
    //                //EntireRowClickable();

    //                if ($('#DivIssuanceItemList .k-grid-content table tr').length == 0)
    //                    $('#DivIssuanceItemList .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">No record found</td>');
    //            },
    //            cache: false
    //        }
    //    },
    //    schema: {
    //        data: function (resst) {
    //            return resst;
    //        },
    //        total: function (resst) {
    //            return resst.length; // total number of items
    //        },
    //        model: {
    //            fields: {
    //                IssueDate: { type: "date" }
    //            }
    //        }
    //    },
    //    serverFiltering: false,
    //    pageSize: 15
    //});



    //$("#DivIssuanceItemList").kendoGrid({
    //    dataSource: dataSource,
    //    height: 600,
    //    sortable: true,
    //    pageable: {
    //        pageSize: 15
    //    },
    //    noRecords: {
    //        template: "<b>No Record Found</b>"
    //    },
    //    rowTemplate: kendo.template($("#IssuanceItemListTemplate").html()),
    //    dataBound: function () {
    //        //ContextMenuStop('DivListItems'),
    //        // ListingHeaderSet("#DivListItems")
    //    },
    //    sort: function (e) {
    //        setTimeout(function () {
    //            //   ContextMenuStop('DivListItems')
    //            //  saveFilterState()

    //        }, 10)

    //    },
    //    page: function (e) {
    //        setTimeout(function () {
    //            // ContextMenuStop('DivListItems')
    //            //  saveFilterState()
    //        }, 10)

    //    },
    //    filterable: {
    //        mode: "row"
    //    },

    //    columns: [
    //        {
    //            field: "EmployeeName",
    //            title: IssuedTo,
    //            width: 80,
    //            filterable: {
    //                cell: {
    //                    delay: 10,
    //                    showOperators: false,
    //                    operators: {
    //                        string: {
    //                            contains: "Contains",
    //                            eq: "Is equal to",
    //                            special: "Contains special characters",
    //                        }
    //                    },
    //                    template: function (e) {
    //                        e.element.addClass("k-textbox")
    //                    }
    //                }
    //            }
    //        },
    //        {
    //            field: "ItemName",
    //            title: ItemName,
    //            width: 80,
    //            filterable: {
    //                cell: {
    //                    delay: 10,
    //                    showOperators: false,
    //                    operator: "contains",
    //                    template: function (e) {
    //                        e.element.addClass("k-textbox")
    //                    }
    //                }
    //            }
    //        },
    //        {
    //            field: "UserLoginID",
    //            title: Issuedby,
    //            width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
    //            filterable: {
    //                cell: {
    //                    delay: 10,
    //                    showOperators: false,
    //                    operator: "contains",
    //                    template: function (e) {
    //                        e.element.addClass("k-textbox")
    //                    }
    //                }
    //            }
    //        },
    //        {
    //            field: "Quantity",
    //            title: Quantity,
    //            width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
    //            filterable: {
    //                cell: {
    //                    delay: 10,
    //                    showOperators: false,
    //                    operators: {
    //                        string: {
    //                            contains: "Contains",
    //                            eq: "Is equal to",
    //                            special: "Contains special characters",
    //                        }
    //                    },
    //                    template: function (e) {
    //                        e.element.addClass("k-textbox")
    //                    }
    //                }
    //            }
    //        },
    //        {
    //            field: "IssueDate",
    //            title: IssuedDate,
    //            width: 80,
    //            filterable: {
    //                cell: {
    //                    delay: 10,
    //                    showOperators: false,
    //                },
    //                template: function (e) {
    //                    e.element.addClass("k-textbox")
    //                },
    //                operators: {
    //                    string: {
    //                        eq: "Equal to",

    //                    }
    //                }
    //            }
    //        },

    //        {

    //            title: Action,
    //            width: 90,
    //            headerAttributes: {
    //                "class": "table-header-cell",
    //                "style": "text-align: center"
    //            }

    //        }
    //    ],


    //});


}

function LoadGrid() {
    dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllIssuanceItemMaster',
                data:{StartDate: _StartDate, EndDate:_EndDate},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();
                    if ($('#DivIssuanceItemList .k-grid-content table tr').length == 0)
                        $('#DivIssuanceItemList .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#DivIssuanceItemList").kendoGrid({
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
        detailTemplate: kendo.template($("#IssuanceMasterTemplete").html()),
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
                field: "ItemIssuanceMasterId", 
            },
            {
                field: "RequestNumber",
                title: IssuanceCountNo,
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
                 field: "IssuedBy",
                 title: Issuedby,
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
                field: "IssuedTo",
                title: IssuedTo,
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
                    field: "Explanation",
                    title: Explanation,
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
                    field: "IssuanceReceiptNo",
                    title: IssuanceReceiptNo,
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
                    field: "IssuanceRqNumber",
                    title: RequestNumber,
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
                title: IssuedDate,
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
                title: Action,
                command: [
                {
                    template: "<span class='messageicon newmsgicon bg-red printicon' data-receipt = 'IssuanceItem'  title='" + PrintTitle + "'  onclick='PrintOrder(this)'><img src='../../images/print-icon.png'></span>"
                }]
            },
            
           
        ]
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
                url: 'GetIssuanceItemByMasterId',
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
    detailRow.find(".IssuanceItemgrid").kendoGrid({
        dataSource: dataSource1,
        scrollable: false,
        sortable: true,
        pageable: {  
        //refresh: true,  
        alwaysVisible:false,  
        //pageSizes: [20, 40, 60, 80,100],    
                            
        },
       
        rowTemplate: kendo.template($("#IssuanceItemListTemplate").html()),

        columns: [
            {
                field: "ItemName",
                title: ItemName
            },
            //{
            //    field: "ItemType",
            //    title: ItemTypeLable
            //},
            //{
            //    field: "ItemSubType",
            //    title: ItemSubTypeLable
            //},
             {
                field: "UnitMeasures",
                title: UnitMeasures
            },
            {
                field: "Quantity",
                title: Quantity
            },
           
            
            
        ],

    });
}

function PrintOrder(obj) {
    
    var Type = $(obj).attr('data-receipt')
    var Id = obj.parentElement.parentElement.firstChild.nextElementSibling.textContent;
    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    $.ajax({
        type: "GET",
        url: 'PrintIssuanceItem',
        data: { IssuanceId: Id, Type: Type },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/IssuanceItemPrint/" + data + ".pdf", "_blank");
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
function ItemClickEvent(e) {
    //if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/IssuanceItem/AddEdit?id=" + ItemId, '_blank')
   // }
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

function PrintIssuedItem(obj) {
    var Id = $(obj).attr('data-ItemId');
    // window.open('/IssuanceItem/PrintIssuedItem?IssuedId='+Id );
    $.ajax({
        type: "GET",
        url: 'PrintIssuedItem',
        data: { IssuedId: Id },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/IssuanceItemPrint/" + data + ".pdf", "_blank");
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

function ConfirmDeleteItem(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertItemDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertItemDelete').find('#btnYes').attr("onclick", "ItemDelete(" + ItemId + ")")
        $('#CustomAlertItemDelete').modal('show');
    }
}
function ItemDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteItem',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {

                LoadItems();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function ActionButtons(actions) {
    var array = [];
    var _IsMaster = true;
    $('table tr').each(function (index, row) {

        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsItemID').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertItemDelete').find('#divAlertMessage').html(ConfirmStatusMsg);

            $('#CustomAlertItemDelete').modal('show');

            $('#CustomAlertItemDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertItemDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertItemDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertItemDelete').modal('show');

            $('#CustomAlertItemDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomItemAlert').modal('show');
        $('#CustomItemAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomItemAlert').modal('show');
        $('#CustomItemAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomItemAlert').find('#btnOk').attr('onclick', "$('#CustomItemAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsItemID').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'ItemsStatus',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomItemAlert').modal('show');

                        if (actions == 'send credentials') {
                            $('#CustomItemAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        }
                        else if (actions = 'Change Status') {
                            $('#CustomItemAlert').find('#divAlertMessage').html(ItemStatusMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#CustomItemAlert').find('#divAlertMessage').html(DeleteMsg);
                        }
                        $('#CustomItemAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomItemAlert').modal('show');
                        $('#CustomItemAlert').find('#divAlertMessage').html(data);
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

        $('#CustomItemAlert').modal('show');
        $('#CustomItemAlert').find('#divAlertMessage').html(Atleastone + actions + '');
    }


}
function btnStatus_complete_callback() {
    $('#CustomItemAlert').modal('hide');
    LoadItems();
};

function IssuanceDateFilter() {
    _StartDate = $('#StartDate').val();
    _EndDate = $('#EndDate').val();
    $("#DivIssuanceItemList").kendoGrid('destroy').empty();
    LoadGrid();
    $("#DivIssuanceItemList").data("kendoGrid").hideColumn(0);
}