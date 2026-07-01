var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    LoadItems();

    $('#frmSaveDocument').on('submit', function (e) {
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
                        if (ActionName.indexOf('STEEdit') != -1) {
                            if (dat.resultID == 2) {
                                HidePreLoader();
                                $('#AlertMessgeModal').modal('show');
                                $('#AlertMessgeModal').find('#divAlertMessage').html('REP(s) has been updated successfully.');
                                $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'javascript: window.location.href = document.referrer ;');
                            }
                            else if (dat.resultID == 5) {
                                HidePreLoader();
                                $('#AlertMessgeModal').modal('show');
                                $('#AlertMessgeModal').find('#divAlertMessage').html('Please try again');
                                $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'return true;');
                            }
                            else if (dat.resultID == 3) {
                                $('#AlertMessgeModal').modal('show');
                                $('#AlertMessgeModal').find('#divAlertMessage').html('REP/Portal Name already exist.');
                                $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'return true;');
                                HidePreLoader();
                            } else if (dat.resultID == 4) {
                                $('#AlertMessgeModal').modal('show');
                                $('#AlertMessgeModal').find('#divAlertMessage').html('The selected API is already assigned');
                                $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'return true;');
                                HidePreLoader();
                            }
                            else if (dat.resultID == 6) {
                                $('#AlertMessgeModal').modal('show');
                                $('#AlertMessgeModal').find('#divAlertMessage').html('Plan exist against this REP you can not update Customer Type / Enrollment Type.');
                                $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'return true;');
                                HidePreLoader();
                            }
                        }

                    }

                };
                xhr.send(new FormData(form));
            }
        }

    });
})

function LoadItems() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllDepartments',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#DivListDepartments .k-grid-content table tr').length == 0)
                        $('#DivListDepartments .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
        pageSize: 15
    });



    $("#DivListDepartments").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        //noRecords: {
        //    template: "<b>No Record Found</b>"
        //},
        rowTemplate: kendo.template($("#DepartmentListTemplate").html()),
        dataBound: function () {
            //ContextMenuStop('DivListItems'),
            // ListingHeaderSet("#DivListItems")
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
                field: "DepartmentCode",
                title: Departmentcode,
                width: 80,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
            },
            {
                field: "Title",
                title: unitName,
                width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
            },

            {
                field: "UserLoginID",
                title: itemCreatedby,
                width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    }
                }
            },
            {
                field: "CreatedDate",
                title: itemCreateddate,
                width: 80,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "eq"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
            },
            {

                title: "Action",
                width: 90,
                headerAttributes: {
                     "class": "table-header-cell",
                     "style": "text-align: center; font-size: 14px"
                 }

            }
        ],


    });


}

function UnitClickEvent(e) {
    var ItemId = $(e).attr('data-ItemId');
    window.open("/Department/AddEdit?id=" + ItemId, '_blank')
}


function ConfirmDeleteUnit(e) {
    var ItemId = $(e).attr('data-ItemId');
    $('#CustomAlertDepartmentDelete').find('#divAlertMessage').html(DeleteMsg);
    $('#CustomAlertDepartmentDelete').find('#btnYes').attr("onclick", "UnitDelete(" + ItemId + ")")
    $('#CustomAlertDepartmentDelete').modal('show');
}
function UnitDelete(id) {
    // var ItemId = $(e).attr('data-ItemId');
    $.ajax({
        type: "POST",
        url: 'DeleteDepartment',
        data: { Id: id },
        success: function (data) {

            if (data.result == true) {

                LoadItems();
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
            array.push({ ID: $(row).find('.clsDepartmentId').val() })
        }
    });

    if (array.length > 0) {

        if (actions == "Change Status") {
            $('#CustomAlertDepartmentDelete').find('#divAlertMessage').html(ConfirmStatusMsg);
            $('#CustomAlertDepartmentDelete').find('#btnYes').html('Yes, ' + actions + '');
            $('#CustomAlertDepartmentDelete').modal('show');

            $('#CustomAlertSupplierDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#CustomAlertDepartmentDelete').find('#divAlertMessage').html(ConfirmDeleteMsg);
            $('#CustomAlertDepartmentDelete').find('#btnYes').html('Yes');
            $('#CustomAlertDepartmentDelete').modal('show');

            $('#CustomAlertDepartmentDelete').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#CustomDepartmentAlert').modal('show');
        $('#CustomDepartmentAlert').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#CustomDepartmentAlert').modal('show');
        $('#CustomDepartmentAlert').find('#divAlertMessage').html(Atleastone);
        $('#CustomDepartmentAlert').find('#btnOk').attr('onclick', "$('#CustomDepartmentAlert').modal('hide')");
    }
}
function btnYes_callback(actions) {
    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsDepartmentId').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'DepartmentAction',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {

                        $('#CustomDepartmentAlert').modal('show');

                        //if (actions == 'send credentials') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html('Email has been sent successfully');
                        //}
                        //else if (actions = 'Change Status') {
                        //    $('#CustomSupplierAlert').find('#divAlertMessage').html(updateMsg);
                        //}
                        if (actions = 'Delete') {
                            $('#CustomDepartmentAlert').find('#divAlertMessage').html(UnitDeleteMsg);
                        }
                        $('#CustomDepartmentAlert').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#CustomDepartmentAlert').modal('show');
                        $('#CustomDepartmentAlert').find('#divAlertMessage').html(data);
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

        $('#CustomDepartmentAlert').modal('show');
        $('#CustomDepartmentAlert').find('#divAlertMessage').html(Atleastone);
    }


}
function btnStatus_complete_callback() {
    $('#CustomDepartmentAlert').modal('hide');
    LoadItems();
};

function SaveDocument() {
    if (validateData()) {
        $('#frmSaveDocument').submit();
    }
}