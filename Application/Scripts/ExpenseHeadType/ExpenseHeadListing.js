var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
     var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    LoadExpenseHeads(OldState);
})

function LoadExpenseHeads(State) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllExpenseHeadTypes',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListExpenseHead .k-grid-content table tr').length == 0)
                        $('#DivListExpenseHead .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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



    $("#DivListExpenseHead").kendoGrid({
       
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#ExpenseHeadTypeListTemplate").html()),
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
                field: "ExpenseHeadCode",
                title: ExpenseHeadCode,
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
                field: "ExpenseHeadTitle",
                title: ExpenseHeadTittle,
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
                field: "ExpenseHeadTypes",
                title: ExpenseHeadType,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
            //    field: "ExpenseHeadUtilityNo",
            //    title: ExpenseHeadUtilityNo,
            //    width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "UserLoginID",
                title: Createdby,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    },

                }
            },
            {
                field: "CreatedDate",
                title: Createddate,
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

function ExpenseHeadsTypeClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/ExpenseHeads/AddEdit?id=" + ItemId, '_blank');
    }
}

function ConfirmDeleteExpenseHeadType(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertExpenseHeadTypeDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertExpenseHeadTypeDelete').find('#btnYes').attr("onclick", "ExpenseHeadTypeDelete(" + ItemId + ")")
        $('#CustomAlertExpenseHeadTypeDelete').modal('show');
    }
}

function ExpenseHeadTypeDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteExpenseHeadsType',
        data: { Id: id },
        success: function (data) {
            
            if (data.result == true) {
                $("#DivListExpenseHead").data('kendoGrid').dataSource.read()
            }
            else {
                $('#CustomExpenseHeadTypeAlert').find('#divAlertMessage').html(AlreadyMsg);
                $('#CustomExpenseHeadTypeAlert').modal('show');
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
            array.push({ ID: $(row).find('.clsServicesId').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertExpenseHeadTypeDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertExpenseHeadTypeDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertExpenseHeadTypeDelete').modal('show');

            $('#CustomAlertExpenseHeadTypeDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertExpenseHeadTypeDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertExpenseHeadTypeDelete').find('#btnYes').html('Yes');
            $('#CustomAlertExpenseHeadTypeDelete').modal('show');

            $('#CustomAlertExpenseHeadTypeDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomExpenseHeadTypeAlert').modal('show');
        $('#CustomExpenseHeadTypeAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        
        $('#CustomExpenseHeadTypeAlert').modal('show');
        $('#CustomExpenseHeadTypeAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomExpenseHeadTypeAlert').find('#btnOk').attr('onclick', "$('#CustomExpenseHeadTypeAlert').modal('hide')");
    }
}

function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsServicesId').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'UnitAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomExpenseHeadTypeAlert').modal('show')                       
                        if (actions = 'Delete') {
                            $('#CustomExpenseHeadTypeAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomExpenseHeadTypeAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomExpenseHeadTypeAlert').modal('show');
                        $('#CustomExpenseHeadTypeAlert').find('#divAlertMessage').html(data);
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

        $('#CustomExpenseHeadTypeAlert').modal('show');
        $('#CustomExpenseHeadTypeAlert').find('#divAlertMessage').html(Atleastone);
    }


}

function btnStatus_complete_callback() {
    $('#CustomExpenseHeadTypeAlert').modal('hide');
    $("#DivListExpenseHead").data('kendoGrid').dataSource.read();
    //LoadServices();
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
