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
                url: 'GetAllAllowanceRecordDetail',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListAllowanceRecord .k-grid-content table tr').length == 0)
                        $('#DivListAllowanceRecord .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    CreatedDate: { type: "date" },
                    StartDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });



    $("#DivListAllowanceRecord").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#AllowanceRecordListTemplate").html()),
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
                field: "AllowanceRecordCode",
                title: Code,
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
                field: "AllowanceRecordJamiaCode",
                title: JamiaCode,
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
            {
                field: "Name",
                title: Name,
                width: 90, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "AllowanceTypeTitle",
                title: AllowanceType,
                width: 90, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "AllowanceTypeDescriptions",
                title: Description,
                width: 200, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "Amount",
                title: Amount,
                width: 70, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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

function ClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/SalaryCreate/AllowanceRecordAddEdit?id=" + ItemId, '_blank')
    }
}

function ConfirmDeleteAllowanceRecord(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertAllowanceRecordDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertAllowanceRecordDelete').find('#btnYes').attr("onclick", "AllowanceRecordDelete(" + ItemId + ")")
        $('#CustomAlertAllowanceRecordDelete').modal('show');
    }
}

function AllowanceRecordDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'AllowanceRecordDeletes',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListAllowanceRecord").data('kendoGrid').dataSource.read()
                ///LoadItems();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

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