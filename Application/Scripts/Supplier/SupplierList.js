var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    LoadItems(OldState);
})

function LoadItems(State) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllSuppliers',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListSupplier .k-grid-content table tr').length == 0)
                        $('#DivListSupplier .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });



    $("#DivListSupplier").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#SupplierListTemplate").html()),
        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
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
        filterable: {
            mode: "row"
        },
        pageable: {

            messages: {
                empty: ""
            }
        },

        columns: [
             {
                 field: "Status",
                 title: Status,
                 width: 80,
                 filterable: {
                     cell: {
                         delay: 10,
                         showOperators: false,
                         operators: {
                             string: {
                                 contains: "Contains",
                                 eq: "Is equal to",
                                 special:"Contains special characters",
                             }
                         },
                         template: function (e) {
                             e.element.addClass("k-textbox")
                         }
                     }
                 }
             },
            {
                field: "CompanyName",
                title: CompanyName,
                width: 80,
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
                field: "ContactPerson",
                title: ContactName,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "ContactNumber1",
                title: ContactNo1,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "ContactNumber2",
                title: ContactNo2,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                 field: "Address",
                 title: Address,
                 width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                 field: "SupplierCode",
                 title: SupplierCode,
                 width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                title: CreatedDate,
                width: 80,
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
            
            //{
            //    field: "ModifiedDate",
            //    title: ModifiedDate,
            //    width: 80,
            //    filterable: {
            //        cell: {
            //            delay: 10,
            //            showOperators: false,
            //            operator: "eq",
            //             template: function (e) {
            //                e.element.addClass("k-textbox")
            //            }
            //        },

            //    }
            //},
            {

                title: Action,
                width: 90,
                headerAttributes: {
                     "class": "table-header-cell",
                     "style": "text-align: center"
                 }

            }
        ],


    });


}

function ItemClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var SupplierId = $(e).attr('data-ItemId');
        window.open("/Supplier/AddEdit?id=" + SupplierId, '_blank');
    }
}


function ConfirmDeleteItem(e) {
    if ($('#WritePrivledges').val() == "Allow") {
    var SupplierId = $(e).attr('data-ItemId');
    $('#CustomAlertSupplierDelete').find('#divAlertMessage').html(DeleteMsg);
    $('#CustomAlertSupplierDelete').find('#btnYes').attr("onclick", "SupplierDelete(" + SupplierId + ")")
    $('#CustomAlertSupplierDelete').modal('show');
    }
}
function SupplierDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteSupplier',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListSupplier").data('kendoGrid').dataSource.read()
                //LoadItems();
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
            array.push({ ID: $(row).find('.clsSupplierID').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertSupplierDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
           
            $('#CustomAlertSupplierDelete').modal('show');

            $('#CustomAlertSupplierDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertSupplierDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertSupplierDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertSupplierDelete').modal('show');

            $('#CustomAlertSupplierDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomSupplierAlert').modal('show');
        $('#CustomSupplierAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomSupplierAlert').modal('show');
        $('#CustomSupplierAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomSupplierAlert').find('#btnOk').attr('onclick', "$('#CustomSupplierAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsSupplierID').val() })
        }
    });

        if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'SupplierStatus',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomSupplierAlert').modal('show');

                        if (actions == 'send credentials') {
                            $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        }
                        else if (actions = 'Change Status') {
                            $('#CustomSupplierAlert').find('#divAlertMessage').html(SupplierStausMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#CustomSupplierAlert').find('#divAlertMessage').html(DeleteMsg);
                        }
                        $('#CustomSupplierAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomSupplierAlert').modal('show');
                        $('#CustomSupplierAlert').find('#divAlertMessage').html(data);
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

        $('#CustomSupplierAlert').modal('show');
        $('#CustomSupplierAlert').find('#divAlertMessage').html(Atleastone + actions + '');
    }


}
function btnStatus_complete_callback() {
    $('#CustomSupplierAlert').modal('hide');
    $("#DivListSupplier").data('kendoGrid').dataSource.read();
    //LoadItems();
};
function SaveGridState(e) {
    localStorage.page = JSON.stringify(e.page())
    localStorage.filter = JSON.stringify(e.filter())
    localStorage.sort = JSON.stringify(e.sort())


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