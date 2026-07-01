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
                url: 'GetAllItemSubTypes',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListSubItems .k-grid-content table tr').length == 0)
                        $('#DivListSubItems .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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



    $("#DivListSubItems").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#SubItemListTemplate").html()),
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
                field: "ItemSubTypeCode",
                title: Subitemcode,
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
                 field: "DepartmentName",
                 title: DeptTitle,
                 width: 100,
                 headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                  field: "ItemTypeName",
                  title: itemName,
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
                field: "Title",
                title: SubitemName,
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
                title: Createdby,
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

function ItemSubTypeClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/ItemSubType/AddEdit?id=" + ItemId, '_blank');
    }
}


function ConfirmDeleteItemSubType(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertISTDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertISTDelete').find('#btnYes').attr("onclick", "ItemSubTypeDelete(" + ItemId + ")")
        $('#CustomAlertISTDelete').modal('show');
    }
}
function ItemSubTypeDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteItemSubType',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListSubItems").data('kendoGrid').dataSource.read()
                //LoadItems();
            }
            else {
                $('#CustomISTAlert').find('#divAlertMessage').html(AlreadyMsg);
                $('#CustomISTAlert').modal('show');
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
            array.push({ ID: $(row).find('.clsItemTypeID').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertItemTypeDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertItemTypeDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertItemTypeDelete').modal('show');

            $('#CustomAlertItemTypeDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertItemTypeDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertItemTypeDelete').find('#btnYes').html('Yes');
            $('#CustomAlertItemTypeDelete').modal('show');

            $('#CustomAlertItemTypeDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomItemTypeAlert').modal('show');
        $('#CustomItemTypeAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {

        $('#CustomItemTypeAlert').modal('show');
        $('#CustomItemTypeAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomItemTypeAlert').find('#btnOk').attr('onclick', "$('#CustomItemTypeAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsItemTypeID').val() })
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

                        $('#CustomItemTypeAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomItemTypeAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomItemTypeAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomItemTypeAlert').modal('show');
                        $('#CustomItemTypeAlert').find('#divAlertMessage').html(data);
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

        $('#CustomItemTypeAlert').modal('show');
        $('#CustomItemTypeAlert').find('#divAlertMessage').html(Atleastone);
    }


}
function btnStatus_complete_callback() {
    $('#CustomItemTypeAlert').modal('hide');
    $("#DivListSubItems").data('kendoGrid').dataSource.read();
   // LoadItems();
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
