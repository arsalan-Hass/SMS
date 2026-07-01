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
    $('#frmCashVaultDocImport').on('submit', function (e) {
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
                            $('#CustomCashVaultAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomCashVaultAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomCashVaultAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomCashVaultAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomCashVaultAlert').modal('show');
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
                url: 'GetAllCashInVault',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListCashVault .k-grid-content table tr').length == 0)
                        $('#DivListCashVault .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListCashVault").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#CashVaultListTemplate").html()),

        dataBound: function (e) {
            SaveGridState(e.sender.dataSource);
            $("#DivListCashVault tr td").each(function () {
                if($(this).attr("data-date") != undefined)
                {                    
                    var td_date = $(this).attr("data-date");
                    var sDate = new Date(Date.parse(td_date, "MM/dd/yyyy"));
                    var dd = String(sDate.getDate()).padStart(2, '0');
                    var mm = String(sDate.getMonth() + 1).padStart(2, '0'); //January is 0!
                    var yyyy = sDate.getFullYear();
                    td_date = sDate
                    td_date = mm + '/' + dd + '/' + yyyy;
                    var today = new Date();
                    var dd1 = String(today.getDate()).padStart(2, '0');
                    var mm1 = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
                    var yyyy1 = today.getFullYear();
                    today = mm1 + '/' + dd1 + '/' + yyyy1;
                    if(td_date == today)
                    {
                        $(this).parent().find('.deleteIcon').show();
                        $(this).parent().find('.EditIcon').show();
                    }
                    else
                    {
                        $(this).parent().find('.deleteIcon').hide();
                        $(this).parent().find('.EditIcon').hide();
                    }
                }
            });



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
                field: "CashVault_Code",
                title: CashVaultCode,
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
                field: "CreatedAt",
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
                 field: "UserLoginID",
                 title: CreatedBy,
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
function CashVaultClickEvent(e) {
    // var Currency = e.parentElement.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.innerText
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Cash/CashInVaultAddEdit?id=" + ItemId + "&&type=view", '_blank');
        // GridDocumentItems(ItemId);
    }
}
function CashVaultClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Cash/CashInVaultAddEdit?id=" + ItemId + "&&type=edit", '_blank');
    }
}

function ConfirmDeleteCashVault(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertCashVaultDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertCashVaultDelete').find('#btnYes').attr("onclick", "CashVaultDelete(" + ItemId + ")")
        $('#CustomAlertCashVaultDelete').modal('show');
    }
}
function CashVaultDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteCashInVault',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListCashVault").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.CashVaultId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertCashVaultDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertCashVaultDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertCashVaultDelete').modal('show');

            $('#CustomAlertCashVaultDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertCashVaultDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertCashVaultDelete').modal('show');

            $('#CustomAlertCashVaultDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertCashVaultDelete').modal('show');
        $('#CustomAlertCashVaultDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomCashVaultAlert').modal('show');
        $('#CustomCashVaultAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', "$('#CustomCashVaultAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.CashVaultId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'CashVaultAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomCashVaultAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomCashVaultAlert').find('#divAlertMessage').html(CashVaultDeleteMsg);
                        }
                        $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomCashVaultAlert').modal('show');
                        $('#CustomCashVaultAlert').find('#divAlertMessage').html(data);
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

        $('#CustomCashVaultAlert').modal('show');
        $('#CustomCashVaultAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomCashVaultAlert').modal('hide');
    //LoadItems();
    $("#DivListCashVault").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetCashVault',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomCashVaultAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashVaultAlert').modal('show');
                } else {
                    $('#CustomCashVaultAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomCashVaultAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomCashVaultAlert').modal('show');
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