var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
var OldState = 0;
var _InstitutionNameCode = '';
$(document).ready(function () {
    if (_PageLoadCheck) {
        OldState = GetGridState();
    }
    $("#_GenderType").kendoDropDownList({
        filter: "contains",
    });
    $("#_InstitutionName").kendoDropDownList({
        filter: "contains",
    });
    LoadItems(OldState);
    $('#frmAttendanceRecordInfoDocImport').on('submit', function (e) {
        var form = e.target;
        if (form.getAttribute("enctype") === "multipart/form-data") {
            if (form.dataset.ajax) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var xhr = new XMLHttpRequest();
                xhr.open(form.method, form.action);
                ShowPreLoader();
                xhr.onreadystatechange = function () {
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        var res = xhr.responseText;
                        var dat = JSON.parse(res);
                        if (dat.resultID == 1) {
                            HidePreLoader();
                            $('#ItemImport').modal('hide');
                            $('#InOutRecordInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#InOutRecordInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#InOutRecordInfoAlert').modal('show');
                        }
                        else {
                            $('#ItemImport').modal('hide');
                            $('#InOutRecordInfoAlert').find('#divAlertMessage').html(dat.Msg);
                            $('#InOutRecordInfoAlert').find('#btnOk').attr("onclick", "location.reload()")
                            $('#InOutRecordInfoAlert').modal('show');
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
                url: 'GetAllInOutRecordMasteDetailInfos',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListInOutRecordInfo .k-grid-content table tr').length == 0)
                        $('#DivListInOutRecordInfo .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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

    $("#DivListInOutRecordInfo").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#InOutRecordInfoListTemplate").html()),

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
                field: "InOutRecordStatusType",
                title: Status,
                width: 100,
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
               field: "InOutRecordSystemCode",
               title: Code,
               width: 100,     
               filterable: {
                       cell: {
                           delay: 10,
                           showOperators: false,
                           operator: "contains",
                           template: function (e) {
                               e.element.addClass("k-textbox")
                       },
                           
                   }
               }
            },
            {
                field: "InOutRecordCardNumber",
                title: CardNo,
                width: 100,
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
               field: "InOutRecordName",
               title: Name,
               width: 100,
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
               field: "InOutRecordDeptName",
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
                field: "InOutRecordDataType",
                title: CardType,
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
                field: "InOutRecordStatusAffairs",
                title: PersonalesAffairs,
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
               title: Action,
               width: 130,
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

function InOutRecordInfoClickEvent(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');       
        window.location.href = "/VisitorInfo/InOutRecordAddEdit?id=" + ItemId
        
    }
}

function ConfirmDeleteInOutRecordInfo(e) {
    if ($('#WritePrivledges').val() == "Allow") {
        var ItemId = $(e).attr('data-ItemId');
        $('#CustomAlertInOutRecordInfoDelete').find('#divAlertMessage').html(DeleteMsg);
        $('#CustomAlertInOutRecordInfoDelete').find('#btnYes').attr("onclick", "InOutRecordInfoDelete(" + ItemId + ")")
        $('#CustomAlertInOutRecordInfoDelete').modal('show');
    }
}

function InOutRecordInfoDelete(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteInOutRecordInfoDetails',
        data: { Id: id },
        success: function (data) {
            if (data.result == true) {
                $("#DivListInOutRecordInfo").data('kendoGrid').dataSource.read()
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
            array.push({ ID: $(row).find('.StudentInfoId').val() })
        }
    });

    if (array.length > 0) {
        if (actions == "Change Status") {
            $('#CustomAlertInOutRecordInfoDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertInOutRecordInfoDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertInOutRecordInfoDelete').modal('show');

            $('#CustomAlertInOutRecordInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertInOutRecordInfoDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            // $('#CustomAlertDivisionDelete').find('#btnYes').html('Yes');
            $('#CustomAlertInOutRecordInfoDelete').modal('show');

            $('#CustomAlertInOutRecordInfoDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
    } else if (!_IsMaster) {
        $('#CustomAlertInOutRecordInfoDelete').modal('show');
        $('#CustomAlertInOutRecordInfoDelete').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#InOutRecordInfoAlert').modal('show');
        $('#InOutRecordInfoAlert').find('#divAlertMessage').html(Atleastone);
        $('#InOutRecordInfoAlert').find('#btnOk').attr('onclick', "$('#InOutRecordInfoAlert').modal('hide')");
    }
}

function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.StudentInfoId').val() })
        }
    });

    if (array.length > 0) {
        var newpar = JSON.stringify(array);

        if (array.length > 0) {
            $.ajax({
                type: "GET",
                url: 'StudentInfoAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        $('#InOutRecordInfoAlert').modal('show');
                        if (actions = 'Delete') {
                            $('#InOutRecordInfoAlert').find('#divAlertMessage').html(StudentInfoDeleteMsg);
                        }
                        $('#InOutRecordInfoAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');
                    } else {
                        $('#InOutRecordInfoAlert').modal('show');
                        $('#InOutRecordInfoAlert').find('#divAlertMessage').html(data);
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

        $('#InOutRecordInfoAlert').modal('show');
        $('#InOutRecordInfoAlert').find('#divAlertMessage').html(Atleastone);
    }
}

function btnStatus_complete_callback() {
    $('#InOutRecordInfoAlert').modal('hide');
    //LoadItems();
    $("#DivListInOutRecordInfo").data('kendoGrid').dataSource.read()
};

function AddGrantUser(e) {
    var EmpId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'GetStudentInfoInfo',
        data: { EmpId: EmpId },

        success: function (data) {
            _flagFormChanged = false;
            if (data) {
                if (data.result_ == 0) {
                    $('#InOutRecordInfoAlert').find('#divAlertMessage').html(UserUpdate);
                    $('#InOutRecordInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#InOutRecordInfoAlert').modal('show');
                } else {
                    $('#InOutRecordInfoAlert').find('#divAlertMessage').html(UserAddMsg);
                    $('#InOutRecordInfoAlert').find('#btnOk').attr('onclick', 'location.reload()');
                    $('#InOutRecordInfoAlert').modal('show');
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

