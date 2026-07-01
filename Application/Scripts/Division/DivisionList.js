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
                url: 'GetAllDivisions',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListDivision .k-grid-content table tr').length == 0)
                        $('#DivListDivision .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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



    $("#DivListDivision").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#DivisionListTemplate").html()),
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
             //{

             //    title: Select,
             //    width: 80,
             //    headerAttributes: {
             //        "class": "table-header-cell",
             //        "style": "text-align: center; font-size: 14px"
             //    }
             //},
            {
                field: "DivisionCode",
                title: BRcode,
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
                 field: "UnitName",
                 title: Brunit,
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
                field: "Title",
                title: BrName,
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
                field: "UserLoginID",
                title: itemCreatedby,
                width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                title: itemCreateddate,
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
                     "style": "text-align: center; font-size: 14px"
                 }

            }
        ],


    });


}

function DivisionClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow")
    {
    var ItemId = $(e).attr('data-ItemId');
    window.open("/Division/AddEdit?id=" + ItemId, '_blank');
    }
}


function ConfirmDeleteDivision(e) {
    if ($('#WritePrivledges').val() == "Allow") {
    var ItemId = $(e).attr('data-ItemId');
    $('#CustomAlertDivisionDelete').find('#divAlertMessage').html(DeleteMsg);
    $('#CustomAlertDivisionDelete').find('#btnYes').attr("onclick", "DivisionDelete(" + ItemId + ")")
    $('#CustomAlertDivisionDelete').modal('show');
    }
}
function DivisionDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteDivision',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListDivision").data('kendoGrid').dataSource.read()
                //LoadItems();
            }
            else {
                $('#CustomDivisionAlert').find('#divAlertMessage').html(AlreadyMsg);
                $('#CustomDivisionAlert').modal('show');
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
            array.push({ ID: $(row).find('.DivisionId').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertDivisionDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertDivisionDelete').modal('show');

            $('#CustomAlertBranchDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertDivisionDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
           // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertDivisionDelete').modal('show');

            $('#CustomAlertDivisionDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomAlertDivisionDelete').modal('show');
        $('#CustomAlertDivisionDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        
        $('#CustomDivisionAlert').modal('show');
        $('#CustomDivisionAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomDivisionAlert').find('#btnOk').attr('onclick', "$('#CustomDivisionAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.DivisionId').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'DivisionAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomDivisionAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomDivisionAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomDivisionAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomDivisionAlert').modal('show');
                        $('#CustomDivisionAlert').find('#divAlertMessage').html(data);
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

        $('#CustomDivisionAlert').modal('show');
        $('#CustomDivisionAlert').find('#divAlertMessage').html(Atleastone);
    }


}
function btnStatus_complete_callback() {
    $('#CustomDivisionAlert').modal('hide');
    $("#DivListDivision").data('kendoGrid').dataSource.read();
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