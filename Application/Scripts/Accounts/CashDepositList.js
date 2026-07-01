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
    $('#frmCashDepositDocImport').on('submit', function (e) {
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
                            $('#CustomCashDepositAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomCashDepositAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomCashDepositAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashDepositAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomCashDepositAlert').modal('show');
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
                url: 'GetAllCashDeposit',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListCashDeposit .k-grid-content table tr').length == 0)
                        $('#DivListCashDeposit .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListCashDeposit").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#CashDepositListTemplate").html()),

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
                field: "CashDepositCode",
                title: CashDepositCode,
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
                            field: "AccountNumber",
                            title: AccountNumber,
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
                 width: 50,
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
                              width: 50,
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
                               field: "CashDeposit_DateTime",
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
function CashDepositClickEvent(e) {
    var Currency = e.parentElement.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        if (Currency == 'PKR') {
            window.open("/Accounts/CashDepositAddEdit?id=" + ItemId, '_blank');
        }
        else {
            window.open("/Accounts/CashDepositAddEditForeign?id=" + ItemId, '_blank');
        }
    }
}
function CashDepositClickEventEdit(e) {
    var Currency = e.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        if (Currency == 'PKR') {
            window.open("/Accounts/CashDepositAddEdit?id=" + ItemId + "&&type=edit", '_blank');
        }
        else {
            window.open("/Accounts/CashDepositAddEditForeign?id=" + ItemId + "&&type=edit", '_blank');
        }
    }
}

function ConfirmDeleteCashDeposit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertCashDepositDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertCashDepositDelete').find('#btnYes').attr("onclick", "CashDepositDelete(" + ItemId + ")")
        $('#CustomAlertCashDepositDelete').modal('show');
    }
}
function CashDepositDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteCashDeposit',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListCashDeposit").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.CashDepositId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertCashDepositDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertCashDepositDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertCashDepositDelete').modal('show');

            $('#CustomAlertCashDepositDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertCashDepositDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertCashDepositDelete').modal('show');

            $('#CustomAlertCashDepositDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertCashDepositDelete').modal('show');
        $('#CustomAlertCashDepositDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomCashDepositAlert').modal('show');
        $('#CustomCashDepositAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', "$('#CustomCashDepositAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.CashDepositId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'CashDepositAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomCashDepositAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomCashDepositAlert').find('#divAlertMessage').html(CashDepositDeleteMsg);
                        }
                        $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomCashDepositAlert').modal('show');
                        $('#CustomCashDepositAlert').find('#divAlertMessage').html(data);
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

        $('#CustomCashDepositAlert').modal('show');
        $('#CustomCashDepositAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomCashDepositAlert').modal('hide');
    //LoadItems();
    $("#DivListCashDeposit").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetCashDeposit',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashDepositAlert').modal('show');
                } else {
                    $('#CustomCashDepositAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashDepositAlert').modal('show');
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
function PrintCashDeposit(obj) {
    var Id = $(obj).attr('data-ItemId');;
    $.ajax({
        type: "GET",
        url: 'PrintCashDeposit',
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
    dataView = $("#DivListCashDeposit").data('kendoGrid').dataSource.view();
    for (var i = 0; i < dataView.length; i++) {
        // check if the fields match and apply a class to the row if so
        var mydate = kendo.toString(kendo.parseDate(dataView[i].CashDeposit_DateTime), "yyyy-MM-dd"); // eliminate the time from the date
        if (mydate != currentDate) { // compare dates           
            $("#DivListCashDeposit").find('tr[data-id="' + dataView[i].CashDepositID + '"]').find('td').find('.editicon').last().hide();
            $("#DivListCashDeposit").find('tr[data-id="' + dataView[i].CashDepositID + '"]').find('td').find('.deleteicon').last().hide();
        }
    }
}