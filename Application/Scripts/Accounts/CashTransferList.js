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
                            $('#CustomCashTransferAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomCashTransferAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomCashTransferAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashTransferAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomCashTransferAlert').modal('show');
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
                url: 'GetAllCashTransfer',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListCashTransfer .k-grid-content table tr').length == 0)
                        $('#DivListCashTransfer .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListCashTransfer").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#CashTransferListTemplate").html()),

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
            field: "Acc_Transfer_Code",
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
            field: "AccountNumberFrom",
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
            field: "AccountTitleFrom",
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
            field: "AccountNumberTo",
            title: AccountNumberTo,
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
            field: "AccountTitleTo",
            title: AccountTitleTo,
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
            field: "CurrencyCode",
            title: Currency,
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
            field: "Amount",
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

function ConfirmDeleteCashTransfer(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertCashTransferDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertCashTransferDelete').find('#btnYes').attr("onclick", "CashTransferDelete(" + ItemId + ")")
        $('#CustomAlertCashTransferDelete').modal('show');
    }
}
function CashTransferDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteCashTransfer',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListCashTransfer").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.Acc_Transfer_ID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertCashTransferDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertCashTransferDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertCashTransferDelete').modal('show');

            $('#CustomAlertCashTransferDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertCashTransferDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertCashTransferDelete').modal('show');

            $('#CustomAlertCashTransferDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertCashTransferDelete').modal('show');
        $('#CustomAlertCashTransferDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomCashTransferAlert').modal('show');
        $('#CustomCashTransferAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', "$('#CustomCashTransferAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.Acc_Transfer_ID').val() })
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
                        $('#CustomCashTransferAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomCashTransferAlert').find('#divAlertMessage').html(CashTransferDeleteMsg);
                        }
                        $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomCashTransferAlert').modal('show');
                        $('#CustomCashTransferAlert').find('#divAlertMessage').html(data);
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

        $('#CustomCashTransferAlert').modal('show');
        $('#CustomCashTransferAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomCashTransferAlert').modal('hide');
    //LoadItems();
    $("#DivListCashTransfer").data('kendoGrid').dataSource.read()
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
                    $('#CustomCashTransferAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashTransferAlert').modal('show');
                } else {
                    $('#CustomCashTransferAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomCashTransferAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashTransferAlert').modal('show');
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
function CashTransferClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/CashTransferAddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}
function CashWithDrawalClickEventEdit(e) {
    var Currency = e.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/CashTransferAddEdit?id=" + ItemId + "&&type=edit", '_blank');
        //if (Currency == 'PKR') {
        //    window.open("/Accounts/CashTransferAddEdit?id=" + ItemId + "&&type=edit", '_blank');
        //}
        //else {
        //    window.open("/Accounts/CashWithdrawalAddEditForeign?id=" + ItemId + "&&type=edit", '_blank');
        //}
    }
}