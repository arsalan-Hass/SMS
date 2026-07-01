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
                url: 'GetAllSections',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListSection .k-grid-content table tr').length == 0)
                        $('#DivListSection .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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



    $("#DivListSection").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#SectionListTemplate").html()),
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
            //         "class": "table-header-cell",
            //         "style": "text-align: center"
            //     }

            //},
            {
                field: "SectionCode",
                title: Seccode,
                width: 80,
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
                 field: "DepartName",
                 title: SecDpt,
                 width: 80,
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
                field: "Title",
                title: SecName,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                    },
                   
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
                     "style": "text-align: center"
                 }

            }
        ],


    });


}

function SectionClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow")
    {
    var ItemId = $(e).attr('data-ItemId');
    window.open("/Section/AddEdit?id=" + ItemId, '_blank');
    }
}


function ConfirmDeleteSection(e) {
if ($('#WritePrivledges').val() == "Allow") {
    var ItemId = $(e).attr('data-ItemId');
    $('#CustomAlertSectionDelete').find('#divAlertMessage').html(DeleteMsg);
    $('#CustomAlertSectionDelete').find('#btnYes').attr("onclick", "SectionDelete(" + ItemId + ")")
    $('#CustomAlertSectionDelete').modal('show');
    }
}
function SectionDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteSection',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListSection").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.DivisionId').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertSectionDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertSectionDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertSectionDelete').modal('show');

            $('#CustomAlertSectionDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertSectionDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertSectionDelete').modal('show');

            $('#CustomAlertSectionDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomAlertSectionDelete').modal('show');
        $('#CustomAlertSectionDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {

        $('#CustomSectionAlert').modal('show');
        $('#CustomSectionAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomSectionAlert').find('#btnOk').attr('onclick', "$('#CustomSectionAlert').modal('hide')");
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
                url: 'SectionAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomSectionAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomSectionAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomSectionAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomSectionAlert').modal('show');
                        $('#CustomSectionAlert').find('#divAlertMessage').html(data);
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

        $('#CustomSectionAlert').modal('show');
        $('#CustomSectionAlert').find('#divAlertMessage').html(Atleastone);
    }


}
function btnStatus_complete_callback() {
    $('#CustomSectionAlert').modal('hide');
    $("#DivListSection").data('kendoGrid').dataSource.read();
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
