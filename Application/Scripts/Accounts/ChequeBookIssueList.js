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
    $('#frmChequeBookIssueDocImport').on('submit', function (e) {
        var form = e.target;
        if (form.getAttribute("enctype") === "multipart/form-data") {
            if (form.dataset.ajax) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var xhr = new XMLHttpRequest();
                xhr.open(form.method, form.action);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        var res = xhr.responseText;
                        var dat = JSON.parse(res);
                        if (dat.resultID == 1) {
                            $('#ItemImport').modal('hide');
                            $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomChequeBookIssueAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomChequeBookIssueAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomChequeBookIssueAlert').modal('show');
                        }
                    }
                };
                xhr.send(new FormData(form));
            }
        }
    });
})
function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllChequeBookIssue',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListChequeBookIssue .k-grid-content table tr').length == 0)
                        $('#DivListChequeBookIssue .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                    CreatedAt: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: State.filter,
        page: State.page,
        sort: State.sort,
    });

    $("#DivListChequeBookIssue").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#ChequeBookIssueListTemplate").html()),

        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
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
                field: "ChequeBookIssueCode",
                title: SystemCode,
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
                field: "ChequeBookIssueDate",
                title: DateOfIssued,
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
                 field: "AccountNumber",
                 title: AccountNumber,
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
                field: "ChequeBookCharges",
                title: ServiceCharges,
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
                field: "ChequeBookNoFrom",
                title: ChequeBookNoFrom,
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
                field: "ChequeBookNoTo",
                title: ChequeBookNoTo,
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
function DateTimeFilter(control) {
    $(control).kendoDateTimePicker({
        format: "MM/dd/yyyy",
    });
}
function ChequeBookIssueClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/ChequeBookIssueAddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}
function ConfirmDeleteChequeBookIssue(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertChequeBookIssueDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertChequeBookIssueDelete').find('#btnYes').attr("onclick", "ChequeBookIssueDelete(" + ItemId + ")")
        $('#CustomAlertChequeBookIssueDelete').modal('show');
    }
}
function ChequeBookIssueDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteChequeBookIssue',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListChequeBookIssue").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.ChequeBookIssueID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertChequeBookIssueDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertChequeBookIssueDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertChequeBookIssueDelete').modal('show');

            $('#CustomAlertChequeBookIssueDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertChequeBookIssueDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertChequeBookIssueDelete').modal('show');

            $('#CustomAlertChequeBookIssueDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertChequeBookIssueDelete').modal('show');
        $('#CustomAlertChequeBookIssueDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomChequeBookIssueAlert').modal('show');
        $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', "$('#CustomChequeBookIssueAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.ChequeBookIssueID').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'ChequeBookIssueAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomChequeBookIssueAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(ChequeBookIssueDeleteMsg);
                        }
                        $('#CustomChequeBookIssueAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomChequeBookIssueAlert').modal('show');
                        $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(data);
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

        $('#CustomChequeBookIssueAlert').modal('show');
        $('#CustomChequeBookIssueAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomChequeBookIssueAlert').modal('hide');
    //LoadItems();
    $("#DivListChequeBookIssue").data('kendoGrid').dataSource.read()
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
function ChequeBookIssueClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/ChequeBookIssueAddEdit?id=" + ItemId + "&&type=edit", '_blank');

    }
}