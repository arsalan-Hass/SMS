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
    $('#frmFeeCollectionDocImport').on('submit', function (e) {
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
                            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'location.reload()')
                            $('#CustomFeeCollectionAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#CustomFeeCollectionAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#CustomFeeCollectionAlert').modal('show');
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
                url: 'GetAllFeeCollection',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListFeeCollection .k-grid-content table tr').length == 0)
                        $('#DivListFeeCollection .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListFeeCollection").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#FeeCollectionListTemplate").html()),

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
                field: "FeeCollect_Code",
                title: FeeCollect_Code,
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
                 field: "StudCode",
                 title: StudCode,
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
                 field: "StudName",
                 title: StudName,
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
                field: "CollectType",
                title: CollectType,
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
                field: "FeeType",
                title: Fee,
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
                         operator: "equals",
                         template: function (e) {
                             e.element.addClass("k-textbox")
                         }
                     }
                 }
             },
            {
                title: Action,
                width: 50,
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
function FeeCollectionClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/FeeCollectionAddEdit?id=" + ItemId, '_blank');
        // GridDocumentItems(ItemId);
    }
}
function ConfirmDeleteFeeCollection(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertFeeCollectionDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertFeeCollectionDelete').find('#btnYes').attr("onclick", "FeeCollectionDelete(" + ItemId + ")")
        $('#CustomAlertFeeCollectionDelete').modal('show');
    }
}
function FeeCollectionDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteFeeCollection',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListFeeCollection").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.FeeCollectID').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertFeeCollectionDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertFeeCollectionDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertFeeCollectionDelete').modal('show');

            $('#CustomAlertFeeCollectionDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertFeeCollectionDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertFeeCollectionDelete').modal('show');

            $('#CustomAlertFeeCollectionDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertFeeCollectionDelete').modal('show');
        $('#CustomAlertFeeCollectionDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomFeeCollectionAlert').modal('show');
        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', "$('#CustomFeeCollectionAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.FeeCollectID').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'FeeCollectionAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#CustomFeeCollectionAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(FeeCollectionDeleteMsg);
                        }
                        $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#CustomFeeCollectionAlert').modal('show');
                        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(data);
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

        $('#CustomFeeCollectionAlert').modal('show');
        $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(Atleastone);
    }
}
function btnStatus_complete_callback() {
    $('#CustomFeeCollectionAlert').modal('hide');
    //LoadItems();
    $("#DivListFeeCollection").data('kendoGrid').dataSource.read()
};
function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetFeeCollection',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomFeeCollectionAlert').modal('show');
                } else {
                    $('#CustomFeeCollectionAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#CustomFeeCollectionAlert').modal('show');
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
function FeeCollectionClickEventEdit(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        window.open("/Accounts/FeeCollectionAddEdit?id=" + ItemId + "&&type=edit", '_blank');
    }
}
function PrintFeeSlip(obj) {
    var _FeeCode = $(obj).attr('data-code');;
    $.ajax({
        type: "GET",
        url: 'FeeSlipPrint',
        data: { FeeCode: _FeeCode },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/AccountPrint/" + data + ".pdf", "_blank");
        },
        complete: function () {
            // _flagFormChanged = false;
            HidePreLoader();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}