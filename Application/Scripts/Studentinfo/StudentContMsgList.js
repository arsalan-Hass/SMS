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
                url: 'GetAllStudentContMsgLists',
                data: {
                    GenderType: '1'
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListSTDContMsg .k-grid-content table tr').length == 0)
                        $('#DivListSTDContMsg .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#DivListSTDContMsg").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#STDContMsgListTemplate").html()),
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
                field: "StudentContMsgCode",
                title: SystemCode,
                width: 90,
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
                  field: "StudentCode",
                  title: StudentCode,
                width: 70,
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
                 field: "FatherName",
                 title: FatherName,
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
                  field: "CurrentClass",
                  title: Class,
                  width: 70,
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
                field: "ContactDate",
                title: ContactDate,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "ContactDuration",
                title: ContactDuration,
                width: 80, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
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
                field: "ContactPermission",
                title: ContactPermission,
                 width: 90,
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
                field: "MessageDetails",
                title: MessageDetail,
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
                width: 110,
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
        window.open("/StudentInfo/StudentContMsgAddEdit?id=" + ItemId, '_blank')
    }
}

function ConfirmDeleteStudentContMsg(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertSTDContMsgDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertSTDContMsgDelete').find('#btnYes').attr("onclick", "StudentContMsgDelete(" + ItemId + ")")
        $('#CustomAlertSTDContMsgDelete').modal('show');
    }
}

function StudentContMsgDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteStudentContMsgs',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {
                $("#DivListSTDContMsg").data('kendoGrid').dataSource.read()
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

function PrintStudentContMsg(obj) {
    var Id = $(obj).attr('data-ItemId');;
    $.ajax({
        type: "GET",
        url: 'PrintSTDContMsg',
        data: { STDContMsgID_: Id },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/AccountPrint/" + data + ".pdf", "_blank");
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