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
    $('#frmCashTransferDocImport').on('submit', function (e) {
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
                            $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomLedgerAccTransferLAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomLedgerAccTransferLAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomLedgerAccTransferLAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomLedgerAccTransferLAlert').modal('show');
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
                url: 'GetAllAccountLedgerTransfer',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListLedgerAccTransfer .k-grid-content table tr').length == 0)
                        $('#DivListLedgerAccTransfer .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListLedgerAccTransfer").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#LedgerAccTransferListTemplate").html()),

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
                field: "GLAcc_Transfer_Code",
                title: Acc_Transfer_Code,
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
                field: "GLAccountNumberFrom",
                title: AccountNumberFrom,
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
                             field: "GLAccountTitleFrom",
                             title: AccountTitleFrom,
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
                 field: "GLAmount",
                 title: Amount,
                 width: 80,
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
                    field: "CurrencyCode",
                    title: Currency,
                    width: 80,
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
function DateTimeFilter(control) {
    $(control).kendoDateTimePicker({
        format: "MM/dd/yyyy",
    });
}
function GLAccTransferClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/LedgerAccount/LedgerAccountTransferAddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}

function GLAccTransferClickEventEdit(e) {
    var Currency = e.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');    
        window.open("/LedgerAccount/LedgerAccountTransferAddEdit?id=" + ItemId + "&&type=edit", '_blank');

        // GridDocumentItems(ItemId);
    }
}
function ConfirmDeleteGLAccTransfer(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertLedgerAccTransferDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertLedgerAccTransferDelete').find('#btnYes').attr("onclick", "GLAccTransferDelete(" + ItemId + ")")
        $('#CustomAlertLedgerAccTransferDelete').modal('show');
    }
}
function GLAccTransferDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteGLAccTransfer',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListLedgerAccTransfer").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.GLAcc_Transfer_ID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertLedgerAccTransferDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertLedgerAccTransferDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertLedgerAccTransferDelete').modal('show');

            $('#CustomAlertLedgerAccTransferDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertLedgerAccTransferDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertLedgerAccTransferDelete').modal('show');

            $('#CustomAlertLedgerAccTransferDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertLedgerAccTransferDelete').modal('show');
        $('#CustomAlertLedgerAccTransferDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomLedgerAccTransferLAlert').modal('show');
        $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomLedgerAccTransferLAlert').find('#btnOk').attr('onclick', "$('#CustomLedgerAccTransferLAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.GLAcc_Transfer_ID').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'CashTransferAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomLedgerAccTransferLAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(CashTransferDeleteMsg);
                        }
                        $('#CustomLedgerAccTransferLAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomLedgerAccTransferLAlert').modal('show');
                        $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(data);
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

        $('#CustomLedgerAccTransferLAlert').modal('show');
        $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomLedgerAccTransferLAlert').modal('hide');
    //LoadItems();
    $("#DivListLedgerAccTransfer").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetCashTransfer',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomLedgerAccTransferLAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomLedgerAccTransferLAlert').modal('show');
                } else {
                    $('#CustomLedgerAccTransferLAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomLedgerAccTransferLAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomLedgerAccTransferLAlert').modal('show');
                }
            } else {
                HidePreLoader();
                ShowAlert('Please Try Again Later');
            }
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