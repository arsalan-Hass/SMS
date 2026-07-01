var Dateformate = "";
var SelectedDate = "";
var _PendingOrderId = "";
var MergeOrderId = "";
var DeptID = 0;
$(document).ready(function () {
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"

    if (OrderDate == "")
        SelectedDate = new Date();
    else
        SelectedDate = OrderDate.split(' ')[0];

    if (OrderId == "")
        _PendingOrderId = 0;
    else
        _PendingOrderId = OrderId;

    $("#UnitMeasures,#RequestItem, #Section,#RequestBy, #Department ,#ServicesType ,#IssuanceProcess ,#AssetType ,#SupplierId ,#ddlListRequestOrderNo").kendoDropDownList({
        filter: "contains",
    });
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: SelectedDate,
        disableDates: function (date) {
            var Prevdate = new Date();
            Prevdate.setDate(Prevdate.getDate() - 1);

            if (date < Prevdate) {
                return true;
            } else {
                return false;
            }
        },
        Culture: ("en-US") //Set culture,
    });
    LoadGridPurchaseDetail(MergeOrderId);
    $(".datepicker").parent().addClass('input--filled');
    $('#RequestQuantity').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    $('#Rate').keypress(function (event) {
        return OnlyIntNumber(event, this)
    });
    if (PageView == 'Add')
        GetItemRequirementNo();
    else {
        $('#Rate').val('').parent().removeClass('input--filled');
        $('#RequestQuantity').val('').parent().removeClass('input--filled');
        $('#btnDone').css('display', 'inline');
    }
})

function SaveItemRequirementOrder() {
    if (validateData()) {
        var array = [];
        $('[data-save="true"]').each(function (index, row) {
            if ($(this).children().eq(0).attr('data-ItemId') != '') {
                array.push({ ID: $(this).children().eq(0).attr('data-ItemId'), Name: $(this).children().eq(0).text(), UnitMeasures: $(this).children().eq(1).text(), ApprovedQuantity: $(this).children().eq(2).text(), Rate: $(this).children().eq(3).text(), TotalRate: $(this).children().eq(4).text() })
            }
        });

        var newpar = JSON.stringify(array);
        if (array.length > 0) {
            $.ajax({
                type: "POST",
                url: 'SaveAddEdit',
                data: $("form#frmItemRequirementOrder").serialize() + "&List=" + newpar,      //data: { List: newpar },
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data == -1) {
                        $('#CustomItemAlert').find('#divAlertMessage').html(TryAgainMsg);
                        $('#CustomItemAlert').find('#btnOk').attr("onclick", "location.reload()");
                        $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    }
                    else if (data != null) {
                        PrintOrder(data);
                        $('#ConfirmAlertOrder').find('#divAlertMessage').html(ConfirmItemReqOrderMsg);
                        $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "RedirectToList()");
                        $('#ConfirmAlertOrder').modal({ backdrop: 'static', keyboard: false }, 'show');
                    }
                    else {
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
        else {
            ShowAlert('Please give atleast one access.');
        }
    }
}

function LoadGridPurchaseDetail(ID) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllRequirementItemDetailList',
                data: function () {
                    return {
                        MergeOrderId: ID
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

                    if ($('#RequirementItemDetailgrid .k-grid-content table tr').length == 0)
                        $('#RequirementItemDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#RequirementItemDetailgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: true,
        noRecords: {
            template: "No data available"
        },
        pageable: {
            messages: {
                empty: "" + NoRecordFound + ""
            }
        },
        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#RequirementItemDetailTemplate").html()),
        columns: [
            {
                field: "Name",
                title: POItemName,
            },
            {
                field: "UnitMeasures",
                title: UnitMeasure,
            },
            {
                field: "RecievedQuantity",
                title: RequirementQuantity,
            },
            {
                field: "Rate",
                title: PORate,
            },
            {
                field: "TotalRate",
                title: TotalRate,
            },
            {
                field: " ",
                title: Action,
            }

        ]
    });
}

function GetItemRequirementNo() {
    $.ajax({
        type: "GET",
        url: "GetItemRequirementOrderCount",
        dataType: "json",
        success: function (response) {
            $('#RequestNumber').val(response);
            $('#RequestNumber').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetItemRate(obj) {
    $('#Rate').val('');
    $('#Rate').parent().removeClass('input--filled');

    $('#Stock').val('');
    $('#Stock').parent().removeClass('input--filled');
    DeptID = $('#Department').val();
    if (obj.value != "") {
        var ID = $(obj).val();
        $.ajax({
            type: "GET",
            url: "GetItemRate",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                if (response != null) {
                    $('#UnitMeasures').data("kendoDropDownList").text(response.UnitMeasures);
                    $('#UnitMeasures').parent().addClass('input--filled');

                    $('#Rate').val(response.Rate);
                    $('#Rate').parent().addClass('input--filled');

                    $('#Stock').val(response.ItemInstock);
                    //$('#Stock').parent().addClass('input--filled');

                    if ($('#btnAddSingleItem').css('display') == 'none')
                        $('#btnAddSingleItem').css('display', 'inline');
                }
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
        GetLastItemRQOrderDetail(ID, DeptID)
    }
}

function GetLastItemRQOrderDetail(ID, DeptID) {
    //var ID = $(obj).val();
    $.ajax({
        type: "GET",
        url: "GetLastItemRQOrderNUm",
        data: { Id: ID, RqDepartmentId: DeptID },
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                $('#LastOrderNum').val(response[0].RQRequestNumber);
                $('#LastOrderNum').parent().addClass('input--filled');

                $('#LastOrderDate').val(response[0].ModifiedDate);
                $('#LastOrderDate').parent().addClass('input--filled');

                $('#LastQty').val(response[0].RQRequestQuantity);
                $('#LastQty').parent().addClass('input--filled');

                $('#LastRate').val(response[0].RQRate);
                $('#LastRate').parent().addClass('input--filled');
            }
            else {
                $('#LastOrderNum').val('');
                $('#LastOrderNum').parent().addClass('input--filled');

                $('#LastOrderDate').val('');
                $('#LastOrderDate').parent().addClass('input--filled');

                $('#LastQty').val('');
                $('#LastQty').parent().addClass('input--filled');

                $('#LastRate').val('');
                $('#LastRate').parent().addClass('input--filled');
            }
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetEmployees(obj) {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployeesByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#RequestBy").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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

function OnlyIntNumber(evt, element) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode < 46 || charCode > 57))
        return false;

    return true;
}

function ItemRqPrint(obj) {
    var ItemId = $("select[id=RequestItem] :selected").val();
    var Name = $("select[id=RequestItem] :selected").text();
    var UnitMeasures = $("select[id=UnitMeasures] :selected").text();
    var RequestQuantity = $("input[id=RequestQuantity]").val();
    var Rate = $("input[id=Rate]").val();
    var TotalAmount = ($("input[id=RequestQuantity]").val() * $("input[id=Rate]").val());

    $('#RequirementItemDetailgrid tbody').append("<tr class='pointer table' data-save='true' data-id='" + ItemId + "'>" +
        "<td data-itemid='" + ItemId + "' title='" + Name + "' valign='middle' align='center'>" + Name + "</td>" +
        "<td data-itemid='" + ItemId + "' title='" + UnitMeasures + "' valign='middle' align='center'>" + UnitMeasures + "</td>" +
        "<td data-itemid='" + ItemId + "' title='" + RequestQuantity + "' valign='middle' align='center'>" + RequestQuantity + "</td>" +
        "<td data-itemid='" + ItemId + "' title='" + Rate + "' valign='middle' align='center'>" + Rate + "</td>" +
        "<td data-itemid='" + ItemId + "' title='" + TotalAmount + "' valign='middle' align='center'>" + TotalAmount + "</td>" +
        "<td class='text-rightuser' style='display:'>" +
        "<span class='messageicon newmsgicon bg-red' data-view='Disbale' title='حذف' data-itemid='" + ItemId + "' onclick='ConfirmDeleteOrder(this)'><img src='../../images/close.svg'></span>" +
        "</td><input class='PurchaseDetailId' type='hidden' value='9997'></tr>")

    GridCount();
    $('#Rate').val('').parent().removeClass('input--filled');
    $('#RequestQuantity').val('').parent().removeClass('input--filled');
    $('#UnitMeasures').val("").data("kendoDropDownList").text("---Select---")
    $('#RequestItem').val("").data("kendoDropDownList").text("---Select---")
}

function GridCount() {
    var grid = $("#RequirementItemDetailgrid").data("kendoGrid");
    var dataSource = grid.dataSource;

    //records on current view / page
    var recordsOnCurrentView = $('#RequirementItemDetailgrid tbody tr').length;//dataSource.view().length;
    //total records
    var totalRecords = dataSource.total();
    totalRecords++;
    $('.k-pager-info').show();
    $('.k-pager-info').html('1 - 1 of ' + recordsOnCurrentView + ' item');
    $('.k-state-selected').html("1");
    $('.k-grid-norecords').html("");
}

function PrintOrder(Id) {
    $.ajax({
        type: "GET",
        url: 'PrintOrder',
        data: { OrderId: Id },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            window.open("/Files/OrderPrint/" + data + ".pdf", "_blank");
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

function ConfirmDeleteOrder(e) {
    var ItemDetailId = $(e).attr('data-ItemId');
    $('*[data-id="' + ItemDetailId + '"]').remove();
    GridCount
}

function DeleteItemRequirementOrder(obj) {
    $.ajax({
        type: "POST",
        url: 'DeleteItemRequirementsOrder',
        data: { Id: obj },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
        },
        complete: function () {
            _flagFormChanged = false;
            HidePreLoader();
            LoadGridPurchaseDetail(_PendingOrderId)
            //location.reload();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function RedirectToList() {
    window.location.href = '/ItemRequirementOrder/ItemRequirementOrderList';
}


function GetPOOrderAutoFillData(obj) {
    var ID = $(obj).val();
    PurchaseMasterOrderId = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetPOOrderAutoFillData",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $('#Department').data("kendoDropDownList").text(response[0].DepartmentName);
                $('#Department').parent().addClass('input--filled');

                //$("#RequestDate").data("kendoDatePicker").value(response[0].CreatedDate);

                $('#RQItemReceiptNo').val(response[0].ItemReceiptNo);
                $('#RQItemReceiptNo').parent().addClass('input--filled');

                $('#Observation').val(response[0].Explanation);
                $('#Observation').parent().addClass('input--filled');
                DeptID = $('#Department').val();
                GetEmployeeByLaastOrderNo(DeptID)
                GetDepartmentList(DeptID)
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
    else {
        window.onbeforeunload = null;
        ////window.location.href = '/ItemRequirementOrder/AddEdit';
    }
    $('#RequirementItemDetailgrid').data("kendoGrid").destroy();
    LoadGridPurchaseDetail(ID)
}

function GetEmployee(obj) {
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployeeByDepart",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#SupplierId").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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
    GetDepartmentList(ID)
}

function GetDepartmentList(ID) {
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetSectionByDepartment",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#Section").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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

function GetEmployeeByLaastOrderNo(DeptID) {
    //var ID = $(obj).val();
    if (DeptID != "") {
        $.ajax({
            type: "GET",
            url: "GetEmployeeByDepart",
            data: { Id: DeptID },
            dataType: "json",
            success: function (response) {
                $("#SupplierId").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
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

function UnsaveChanges() {
    location.reload();
}