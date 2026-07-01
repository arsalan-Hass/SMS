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
    $('#frmCashWithdrawalDocImport').on('submit', function (e) {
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
                            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomCashWithdrawalAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashWithdrawalAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomCashWithdrawalAlert').modal('show');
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
                url: 'GetAllCashWithdrawal',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListCashWithdrawal .k-grid-content table tr').length == 0)
                        $('#DivListCashWithdrawal .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListCashWithdrawal").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#CashWithdrawalListTemplate").html()),

        dataBound: function (e) {
            checkDates();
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
            field: "CashWithdrawalCode",
            title: CashWithdrawalCode,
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
            field: "AccountTitle",
            title: AccountTitle,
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
            width: 70,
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
            field: "CashWithDrawal_DateTime",
            title: Dates,
            width: 70,
            template: "#= kendo.toString(CashDeposit_DateTime,'dd/MM/yyyy') #",
            filterable: {
                cell: {
                    delay: 10,
                    showOperators: false,
                    operator: "contains",
                    template: function (args) {
                        args.element.kendoDatePicker({
                            format: "dd/MM/yyyy"
                        });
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
function CashWithdrawalClickEvent(e) {
    var Currency = e.parentElement.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        if (Currency == 'PKR') {
            window.open("/Accounts/CashWithdrawalAddEdit?id=" + ItemId, '_blank');
        }
        else {
            window.open("/Accounts/CashWithdrawalAddEditForeign?id=" + ItemId, '_blank');
        }
    }
}
function ConfirmDeleteCashWithdrawal(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertCashWithdrawalDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertCashWithdrawalDelete').find('#btnYes').attr("onclick", "CashWithdrawalDelete(" + ItemId + ")")
        $('#CustomAlertCashWithdrawalDelete').modal('show');
    }
}
function CashWithdrawalDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteCashWithdrawal',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListCashWithdrawal").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.CashWithDrawalID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertCashWithdrawalDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertCashWithdrawalDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertCashWithdrawalDelete').modal('show');

            $('#CustomAlertCashWithdrawalDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertCashWithdrawalDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertCashWithdrawalDelete').modal('show');

            $('#CustomAlertCashWithdrawalDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertCashWithdrawalDelete').modal('show');
        $('#CustomAlertCashWithdrawalDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomCashWithdrawalAlert').modal('show');
        $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', "$('#CustomCashWithdrawalAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.CashWithDrawalID').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'CashWithdrawalAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomCashWithdrawalAlert').modal('show');

                        if (actions = 'Delete') {
                            $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(CashWithdrawalDeleteMsg);
                        }
                        $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomCashWithdrawalAlert').modal('show');
                        $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(data);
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

        $('#CustomCashWithdrawalAlert').modal('show');
        $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomCashWithdrawalAlert').modal('hide');
    //LoadItems();
    $("#DivListCashWithdrawal").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetCashWithdrawal',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashWithdrawalAlert').modal('show');
                } else {
                    $('#CustomCashWithdrawalAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomCashWithdrawalAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashWithdrawalAlert').modal('show');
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
function CashWithDrawalClickEventEdit(e) {
    var Currency = e.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        if (Currency == 'PKR') {
            window.open("/Accounts/CashWithdrawalAddEdit?id=" + ItemId + "&&type=edit", '_blank');
        }
        else {
            window.open("/Accounts/CashWithdrawalAddEditForeign?id=" + ItemId + "&&type=edit", '_blank');
        }
    }
}
function PrintCashWithDrawal(obj) {
    var Id = $(obj).attr('data-ItemId');;
    $.ajax({
        type: "GET",
        url: 'PrintCashWithDrawal',
        data: { ReportID_: Id },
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

function checkDates() {
    var currentDate = new Date().toISOString().slice(0, 10);
    //currentDate = currentDate.setHours(0, 0, 0, 0); // eliminate the time from the date
    dataView = $("#DivListCashWithdrawal").data('kendoGrid').dataSource.view();
    for (var i = 0; i < dataView.length; i++) {
        // check if the fields match and apply a class to the row if so
        var mydate = kendo.toString(kendo.parseDate(dataView[i].CashWithDrawal_DateTime), "yyyy-MM-dd"); // eliminate the time from the date
        if (mydate != currentDate) { // compare dates           
            $("#DivListCashWithdrawal").find('tr[data-id="' + dataView[i].CashWithDrawalID + '"]').find('td').find('.editicon').last().hide();
            $("#DivListCashWithdrawal").find('tr[data-id="' + dataView[i].CashWithDrawalID + '"]').find('td').find('.deleteicon').last().hide();
        }
    }
}