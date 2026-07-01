var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    var OldState = 0;
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }

    LoadItems(OldState);
    GetCashTillbyUser();
})
function LoadItems(State) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllCashINLog',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    if ($('#DivListAccountLog .k-grid-content table tr').length == 0)
                        $('#DivListAccountLog .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListAccountLog").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#AccountLogListTemplate").html()),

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
                field: "CashTill_Code",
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
                             title: itemCreateddate,
                             format: "{0:HH:mm:ss}",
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

        ],
    });
}
function DateTimeFilter(control) {
    $(control).kendoDateTimePicker({
        format: "MM/dd/yyyy  HH:mm",
    });
}
function AccountLogClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/AccountLogAddEdit?id=" + ItemId, '_blank');
    }
}
function ActionButtons(actions) {
    var array = [];
    var _IsMaster = true;
    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.ActivityId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertAccountLogDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertAccountLogDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertAccountLogDelete').modal('show');

            $('#CustomAlertAccountLogDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertAccountLogDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertAccountLogDelete').modal('show');

            $('#CustomAlertAccountLogDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertAccountLogDelete').modal('show');
        $('#CustomAlertAccountLogDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomAccountLogAlert').modal('show');
        $('#CustomAccountLogAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomAccountLogAlert').find('#btnOk').attr('onclick', "$('#CustomAccountLogAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.ActivityId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'AccountLogAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomAccountLogAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomAccountLogAlert').find('#divAlertMessage').html(AccountLogDeleteMsg);
                        }
                        $('#CustomAccountLogAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomAccountLogAlert').modal('show');
                        $('#CustomAccountLogAlert').find('#divAlertMessage').html(data);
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

        $('#CustomAccountLogAlert').modal('show');
        $('#CustomAccountLogAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomAccountLogAlert').modal('hide');
    //LoadItems();
    $("#DivListAccountLog").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetAccountLog',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomAccountLogAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomAccountLogAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomAccountLogAlert').modal('show');
                } else {
                    $('#CustomAccountLogAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomAccountLogAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomAccountLogAlert').modal('show');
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
function SaveGridState(e) {
    localStorage.page = JSON.stringify(e.page())
    localStorage.filter = JSON.stringify(e.filter())
    localStorage.sort = JSON.stringify(e.sort())
}
function GetCashTillbyUser() {
    $.ajax({
        type: "GET",
        url: "GetCashTillbyUser",
        //data: { Search_Currency: Search_Currency, Search_Date: "" },
        dataType: "json",
        success: function (data) {
            if (data != null && data != 'false') {
                $('#CashinTill').val(data["CashTillsAmount"]);
                // $("#CashTillsAmount").parent().addClass('input--filled');
            }
            else {
                HidePreLoader();
                $('#CashinTill').val('');
                //$("#CashTillsAmount").parent().addClass('input--filled');
            }
        },
        failure: function (data) {
            alert(data.responseText);
        },
        error: function (data) {
            alert(data.responseText);
        }
    });
}
function SaveCashTill() {
    if (validateData()) {
        //if ($('#Diff').val() == '0') {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'EndOfDay',
            //data: $("form#frmSaveCashTill").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == '1' && data.Msg != null) {
                    $('#CustomCashTillAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'HideModel()');
                }
                else if (data.result != '1' && data.Msg != null) {
                    $('#CustomCashTillAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'HideModel()');
                }
                else {
                    HidePreLoader();
                    $('#CustomCashTillAlert').find('#divAlertMessage').html(TryAgainMsg_);
                    $('#CustomCashTillAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCashTillAlert').find('#btnOk').attr('onclick', 'HideModel()');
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
}
function HideModel() {
    $('#CustomCashTillAlert').modal('hide');
}