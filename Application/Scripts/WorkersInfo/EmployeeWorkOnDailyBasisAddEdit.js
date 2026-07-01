var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var _PendingOrderId = "";
var EmpWorkDailyBasisApprovalDetailID = 0;
var EmpWorkDailyBasisApprovalMasterID = 0;

$(document).ready(function () {
    
    var RolesBound = $.Deferred();
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({

        format: Dateformate,
        //value: new Date()

    });
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {

        $('#CurrentStatus').change(function (event) {
            $("#CodeT").val("");
        });
        if ($('#btnDone').css('display') == 'none')
            $('#btnDone').css('display', 'inline');
        
    }
    else
    {
        GetCode();
        $('#CurrentStatus').val('4');
        GetList($('#CurrentStatus'))
       
    //$(".datepicker").parent().addClass('input--filled');
    }
   
    $("#CodeT ,#EmpWorkDailyBasisApproval ,#CurrentStatus ,#DepartmentId ,#_EmpWorkDailyBasisApproval,#_PerformanceStatus").kendoDropDownList({
        filter: "contains",
    });
    if (_UserID == 3109 || _UserID == 14295) {
        $("#div_ForOfficeUse").show();
    }
    else {
        $("#div_ForOfficeUse").hide();
    }
    if (OrderId == "")
        _PendingOrderId = 0;
    else
        _PendingOrderId = OrderId;
  
    LoadGridEmployeeWorkOnDailyBasisDetail(_PendingOrderId);
    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});

    $("#DateStartDuration, #DateEndDuration ,#_DateStartDuration ,#_DateEndDuration ,#EmpWorkHistoryDate").parent().parent().parent().addClass('input--filled');

    $('#DateStartDuration, #DateEndDuration ,#_DateStartDuration ,#_DateEndDuration ,#EmpWorkHistoryDate').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });
    jQuery('#Mobile').mask('9999-9999999');
    BindValidation();
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,
        max: moment(new Date()).add(100, 'years').toDate(),
        min: moment(new Date()).subtract(100, 'years').toDate(),
        value: new Date()
    });
})

function SaveEmployeeWorkOnDailyBasis() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'EmployeeWorkOnDailyBasisSaveAddEdit',
            data: $("form#frmSaveEmployeeWorkOnDailyBasis").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.RequestNumber != '') {
                    $('#EmpWorkDailyBasisCode').val(data.RequestNumber);
                }
                $('#EmpWorkDailyBasisHours').val('').parent().removeClass('input--filled');
                $('#EmpWorkDailyBasisWork').val('').parent().removeClass('input--filled');
                $('#EmpWorkDailyBasisPerformanceStatus').val('').parent().removeClass('input--filled');
                $('#EmpWorkDailyBasisDurationTime').val('').parent().removeClass('input--filled');
                $('#EmpWorkDailyBasisNatureWork').val('').parent().removeClass('input--filled');
                $('#EmpWorkDailyBasisPriority').val('').parent().removeClass('input--filled');
                $('#EmpWorkDailyBasisApproval').val("").data("kendoDropDownList").text("---Select---")
                LoadGridEmployeeWorkOnDailyBasisDetail(_PendingOrderId);
                //if (data.result == 1) {
                //    $('#CustomEmpDailyBasisAlert').find('#divAlertMessage').html(data.Msg);
                //    $('#CustomEmpDailyBasisAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                //    $('#CustomEmpDailyBasisAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                //}
                //else if (data.result == 2) {
                //    $('#CustomEmpDailyBasisAlert').find('#divAlertMessage').html(data.Msg);
                //    $('#CustomEmpDailyBasisAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                //    $('#CustomEmpDailyBasisAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                //}
                //else {
                //    HidePreLoader();
                //    ShowAlert('Please Try Again Later');
                //}
                if ($('#btnDone').css('display') == 'none')
                    $('#btnDone').css('display', 'inline');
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

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/WorkersInfo/EmployeeWorkOnDailyBasisList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetEmployeeWorkOnDailyBasisCounts",
        dataType: "json",
        success: function (response) {
            $('#EmpWorkDailyBasisCode').val(response);
            $('#EmpWorkDailyBasisCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function UnsaveChanges() {

    if ($('input, select').hasClass('DataChanged') == true) {
        $('#lblConfirmMessage').text(UnsaveChangesMsg);

        $('#btnConfirmYes').unbind("click");
        $('#btnConfirmYes').click(function () {
            window.onbeforeunload = null;
            $('#AlterConfirm').modal('hide');
            RedirectToList();
            return true;
        });
        $('#btnConfirmNo').unbind("click");
        $('#btnConfirmNo').click(function () {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
        RedirectToList();
}

function RedirectOnEdit(e) {

    window.location.href = "/StudentInfo/StudentContMsgAddEdit?id=" + e
}

function GetList(obj) {
    var ID = $(obj).val();
    //$("#CodeT").val("");

    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetJamiaListbyDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#CodeT").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Text",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function FetchByFieldCode(obj) {
    var Number = $(obj).val();
    var Type = $("#CurrentStatus").val();
    if (Number != "") {
        $.ajax({
            type: "GET",
            url: "GetFetchData2",
            data: { Number: Number, Type: Type },
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    var dep = data.Accounts.DepartmentId;

                    $('#_StudentName').val(data.Accounts.FieldCodeName);
                    $('#_StudentName').parent().addClass('input--filled');
                    

                    var dropdownlist = $("#DepartmentId").data("kendoDropDownList");
                    dropdownlist.value(dep);

                    $('#EmpWorkDailyBasisStatus').val(data.WorkerDailyBasisStatus);
                    $('#EmpWorkDailyBasisStatus').parent().addClass('input--filled');
                    
                }

                else {
                    HidePreLoader();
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

function LoadGridEmployeeWorkOnDailyBasisDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllEmployeeWorkOnDailyBasisDetails',
                data: function () {
                    return {
                        Id: ID
                    };
                },
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                complete: function () {
                    HidePreLoader();
                    //EntireRowClickable();

                    if ($('#PurchaseDetailgrid .k-grid-content table tr').length == 0)
                        $('#PurchaseDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    function onGridDataBound(e) {
        if (e.sender.dataSource.view().length == 0) {
            $('.k-pager-info').hide();
        } else {
            $('.k-pager-info').show();
        }
    }
    $("#PurchaseDetailgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: true,
        noRecords: {
            template: "" + NoRecordFound + ""
        },
        pageable: {

            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#PurchaseDetailTemplate").html()),
        columns: [
            {
                field: "Name",
                title: Name,
            },
            {
                field: "EmpWorkHistoryDate",
                title: WorkHistory,
            },
            {
                field: "EmpWorkDailyBasisHours",
                title: TimeRequired,
            },
            {
                field: "EmpWorkDailyBasisWork",
                title: JobDescription,
            },
            {
                field: "EmpWorkDailyBasisPerformanceStatus",
                title: PerformanceStatus,
            },
            {
                field: "EmpWorkDailyBasisDurationTime",
                title: DurationOfTime,
            },
            {
                field: "EmpWorkDailyBasisNatureWork",
                title: NatureOfWork,
            },
            {
                field: "EmpWorkDailyBasisApproval",
                title: Approval,
            },
            {
                field: "EmpWorkDailyBasisPriority",
                title: Priority,
            },
            {
                field: "EmpWorkDailyBasisStartDate",
                title: StartDate,
            },
            {
                field: "EmpWorkDailyBasisEndDate",
                title: DateEnd,
            },
            {
                field: " ",
                title: Action,

            }

        ]
    });
}

function PendingOrderUpdate(obj)
{
    if (CheckView == 'Add') {

        $('#CustomEmpDailyBasisAlert').find('#divAlertMessage').html(AddMsg);
        $('#CustomEmpDailyBasisAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomEmpDailyBasisAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
    }
    else

    {
        $('#CustomEmpDailyBasisAlert').find('#divAlertMessage').html(UpdateMsg);
        $('#CustomEmpDailyBasisAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomEmpDailyBasisAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
    }
}

function ConfirmDeleteOrder(obj) {

    //  if ($('#WritePrivledges').val() == "Allow") {
    //var grid = $(".orders").data("kendoGrid");
    //var $tr = $(obj).closest("tr");
    //grid.removeRow($tr);
    //$(".orders").data("kendoGrid").dataSource.read();
    //$(".orders").data("kendoGrid").refresh();
    var ItemId = $(obj).attr('data-ItemId');

    $('#ConfirmAlertOrder').find('#divAlertMessage').html(itemDeletemsg);
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "DeleteEmployeeWorkOnDailyBasisDetail('" + ItemId + "')")
    $('#ConfirmAlertOrder').modal('show');
    //  }
}

function DeleteEmployeeWorkOnDailyBasisDetail(obj) {
    $.ajax({
        type: "POST",
        url: 'DeleteEmployeeWorkOnDailyBasisItem',
        data: { Id: obj },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {

        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            location.reload();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function UpdateApprovalItem(obj) {
    EmpWorkDailyBasisApprovalDetailID = $(obj).attr('data-ItemId');
    EmpWorkDailyBasisApprovalMasterID = $(obj).attr('data-ItemMasterID');
    var JobDescription = $(obj).parent().parent().children()[3].innerHTML;
    var PerformanceStatus = $(obj).parent().parent().children()[4].innerHTML;
    var DurationTime = $(obj).parent().parent().children()[5].innerHTML;
    var NatureWork = $(obj).parent().parent().children()[6].innerHTML;
    var AprrovalItem = $(obj).parent().parent().children()[7].innerHTML;
    var Priority = $(obj).parent().parent().children()[8].innerHTML;
    var DateStartDuration = $(obj).parent().parent().children()[9].innerHTML;
    var DateEndDuration = $(obj).parent().parent().children()[10].innerHTML;
    $('#_EmpWorkDailyBasisApproval').data("kendoDropDownList").text(AprrovalItem);

    $('#_Priority').val(Priority);
    $('#_Priority').parent().addClass('input--filled');

    $('#_JobDescription').val(JobDescription);
    $('#_JobDescription').parent().addClass('input--filled');

    $('#_PerformanceStatus').val(PerformanceStatus);
    $('#_PerformanceStatus').parent().addClass('input--filled');

    $('#_NatureWork').val(NatureWork);
    $('#_NatureWork').parent().addClass('input--filled');

    $('#_DurationTime').val(DurationTime);
    $('#_DurationTime').parent().addClass('input--filled');

    $('#_DateStartDuration').val(DateStartDuration);
    $('#_DateStartDuration').parent().addClass('input--filled');

    $('#_DateEndDuration').val(DateEndDuration);
    $('#_DateEndDuration').parent().addClass('input--filled');

    $('#UpdateApproval').modal('show');
    
}

function UpdateApprovalPriorityWise() {
    var _EmpWorkDailyBasisApproval = $('#_EmpWorkDailyBasisApproval').val();
    var _Priority = $('#_Priority').val();
    var _JobDescription = $('#_JobDescription').val();
    var _PerformanceStatus = $('#_PerformanceStatus').val();
    var _NatureWork = $('#_NatureWork').val();
    var _DurationTime = $('#_DurationTime').val();
    var _DateStartDuration = $('#_DateStartDuration').val();
    var _DateEndDuration = $('#_DateEndDuration').val();

    //window.open('/PurchaseOrder/PrintOrder?OrderId=' + Id + '&Type=' + Type, '_blank');
    if ($('#_EmpWorkDailyBasisApproval').val() == "") {
        $('#_EmpWorkDailyBasisApproval').parent().find('.k-dropdown-wrap').children().first().addClass('input-validation-error')
    }
    else {

        $.ajax({
            type: "POST",
            url: 'UpdateApprovalPriorityWise',
            data: {
                DetailId: EmpWorkDailyBasisApprovalDetailID, EmpWorkDailyBasisApproval: _EmpWorkDailyBasisApproval,
                Priority: _Priority, PerformanceStatus: _PerformanceStatus, NatureWork: _NatureWork, DurationTime: _DurationTime,
                DateStartDuration: _DateStartDuration, DateEndDuration: _DateEndDuration, JobDescription: _JobDescription
            },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data == true) {
                    $('#UpdateApproval').modal('hide');
                    $('#CustomEmpDailyBasisAlert').find('#divAlertMessage').html('منظوری/ترجیح کو کامیابی سے اپ ڈیٹ کردیا گیا ہیں');
                    $('#CustomEmpDailyBasisAlert').find('#btnOk').attr("onclick", "LoadGridEmployeeWorkOnDailyBasisDetail('" + EmpWorkDailyBasisApprovalMasterID+"')")
                    $('#CustomEmpDailyBasisAlert').modal('show');
                }
                $('#btnOk').click(function () {
                    $('#CustomEmpDailyBasisAlert').modal('hide');
                    return true;
                });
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

function PageRedirectToList() {
    location.reload();
}