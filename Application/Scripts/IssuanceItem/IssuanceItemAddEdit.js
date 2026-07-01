
var Dateformate = "";
var SelectedDate = "";
var Price = 0;
var DataStock = 0;
$(document).ready(function () {
    $("#IssuanceStockDate").parent().parent().parent().addClass('input--filled');

    $('#IssuanceStockDate').keypress(function(e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
});
    
    BindValidation();
    $(".kendo-dropdown-custom").kendoDropDownList({
        filter: "contains",
       
    });
    //$('#ItemDetailsSave').prop('onclick', null).off('click');
    //$('#ItemDetailsSave').css("cursor", "not-allowed");
    if (CheckView == 'Edit')
    {
        $('#ItemDetailsSave').attr('onclick', 'SaveIssuanceItem();');
        $('#ItemDetailsSave').css("cursor", "pointer");
        $('#Quantity').attr('Disabled', false);
    }
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({

        format: Dateformate,
        value: new Date()

    });
    $(".datepicker").parent().addClass('input--filled');
    GetCode();
    LoadIssuanceItemDetail();
    $('#Quantity').keypress(function (event) {
        return isNumber(event, this)
    });
    $('#AmountReceived').keypress(function (event) {
            return isNumber(event, this)
    });
    $('#IssuanceProcess').val("").data("kendoDropDownList").text(Approval)
});
function isNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode != 46 || $(element).val().indexOf('.') != -1) && // “.” CHECK DOT, AND ONLY ONE.
      (charCode < 48 || charCode > 57))
        return false;

    return true;
}
function GetAllItems(obj) {

    var ID = $(obj).val();
    if (ID != "") {
        $("#ddItem").kendoDropDownList({
                        filter: "contain",
                        dataTextField: "Text",
                        dataValueField: "Value",
                        dataSource: {
                            type: "GET",
                            //serverFiltering: true,
                            transport: {
                                read: {
                                    url: "/IssuanceItem/GetItemBySubType",
                                    data: { Id: ID },
                                }
                            }
                        },
                        optionLabel: "---Select---"
                    });
    }
}

function GetAllItemsbyItemType(obj) {

    var ID = $(obj).val();
    if (ID != "") {
        $("#ddItem").kendoDropDownList({
            filter: "contain",
            dataTextField: "Text",
            dataValueField: "Value",
            dataSource: {
                type: "GET",
                //serverFiltering: true,
                transport: {
                    read: {
                        url: "/IssuanceItem/GetItemByItemType",
                        data: { Id: ID },
                    }
                }
            },
            optionLabel: "---Select---"
        });
    }
}

function SaveIssuanceItem() {
    var SubItemId = $('#ddItemSubType').val();
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveIssuanceItem").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                
                if (data != null) {
                    LoadIssuanceItemDetail();
                    $('#ItemComplete').css('display', 'inline-block');
                    $('#Quantity').val('');
                    $('#TotalAmount').val('');
                    $('#Stock').val('');
                    $("#ddItem").data("kendoDropDownList").text('---Select ---');
                    $("#UnitMeasures").data("kendoDropDownList").text('---Select ---');
                    //$("#IssuanceProcess").data("kendoDropDownList").text('---Select ---');
                    //$("#ApprovedBy").data("kendoDropDownList").text('---Select ---');
                }
                //else if (data.result == 2) {
                //    $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                //    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                //    $('#CustomItemAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                //}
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
function ItemComplete() {
    $('#CustomItemAlert').find('#divAlertMessage').html(IssuedItemMsg);
    $('#CustomItemAlert').find('#btnOk').unbind('onclick')
    $('#CustomItemAlert').find('#btnOk').attr('onclick', ' RedirectToList()');
    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
}
function GetEmployeeById(obj) {
    var ID = $(obj).val();
    var BY = $(obj).attr('data-by');
    if (ID != "") {
        $("#ddEmployee").kendoDropDownList({
            filter: "contain",
            dataTextField: "Text",
            dataValueField: "Value",
            dataSource: {
                type: "GET",
                //serverFiltering: true,
                transport: {
                    read: {
                        url: "/IssuanceItem/GetEmployeesById",
                        data: { Id: ID, By :BY },
                    }
                }
            },
            optionLabel: "---Select---"
        });
    }
}

function GetEmployee(obj) {
    $('#ItemDetailsSave').attr('onclick', 'SaveIssuanceItem();');
    $('#ItemDetailsSave').css("cursor", "pointer");
}

function GetItemQuantity(obj) {
    var ID = $(obj).val();
    $("#Discounts").data("kendoDropDownList").text('---Select ---');
    $("#Quantity").val('0');
    $('#Quantity').parent().addClass('input--filled');
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: 'GetItemQuantity',
            data: { Id: ID },
            success: function (data) {
                $('#UnitMeasures').data("kendoDropDownList").text(data.UnitMeasures);
                $('#UnitMeasures').parent().addClass('input--filled');
                //$('#Stock').val(data.CurrentStock);
                if (data != null) {
                    DataStock = data.stock
                    if (data.stock == 0 || data.stock == null) {
                       
                        $('#CustomItemAlert').find('#divAlertMessage').html(ItemStockMsg);
                        $('#CustomItemAlert').find('#btnOk').unbind('onclick')
                        $('#CustomItemAlert').find('#btnOk').attr('onclick', ' $("#CustomItemAlert").modal("hide")');
                        $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
                        $('#TotalAmount').attr("data_Total", data.price);
                        $("#Stock").val('0');

                    }
                    else {
                        $('#Quantity').bind('keyup', function () {                         
                            if ($(this).val() > DataStock) {

                                $('#CustomItemAlert').find('#divAlertMessage').html(Msg1 + ' ' + DataStock + ' ' + '</br>' + Msg2);
                                $('#CustomItemAlert').find('#btnOk').unbind('onclick')
                                $('#CustomItemAlert').find('#btnOk').attr('onclick', ' $("#CustomItemAlert").modal("hide")');
                                $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
                                $(this).addClass('input-validation-error');
                                $(this).val('');
                            }
                            else {
                               
                                $('#TotalAmount').attr("data_Total", data.price);
                                var Total = ($('#Quantity').val() * data.price);
                                $("#TotalAmount").val(Total.toFixed(2));
                                $('#TotalAmount').parent().addClass('input--filled');
                                Price = $("#TotalAmount").val();
                                $("#Discounts").data("kendoDropDownList").text('---Select ---');
                                
                               
                            }
                        });
                        price = data.price;
                        $('#Quantity').attr('Disabled', false);
                        $('#TotalAmount').attr("data_Total", data.price);
                        var Total = ($('#Quantity').val() * data.price);
                        $("#TotalAmount").val(Total.toFixed(2));
                        $('#TotalAmount').parent().addClass('input--filled');
                        $("#Stock").val(data.stock);
                    }

                }
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }

        });
    }
}


function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetIssuanceItemCount",
        dataType: "json",
        success: function (response) {
            
            $('#ItemIssuanceCode').val(response);
            $('#ItemIssuanceCode').parent().addClass('input--filled');

            //$('#IssuanceReceiptNo').val(response);
            //$('#IssuanceReceiptNo').parent().addClass('input--filled');
            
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
function RedirectToList(){
   window.location.href='/IssuanceItem/IssuanceItemList';
}

function LoadIssuanceItemDetail() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetIssuanceItemByMasterId',
                data: function () {
                    return {
                        Id: 0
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

                    if ($('#IssuanceItemgrid .k-grid-content table tr').length == 0)
                        $('#IssuanceItemgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
    $("#IssuanceItemgrid").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        pageable: true,
        noRecords: {
            template: "No data available"
        },

        dataBound: function (e) { onGridDataBound(e) },
        rowTemplate: kendo.template($("#IssuanceItemTemplate").html()),
        columns: [
             {
                 field: "ItemName",
                 title: ItemName,
                 width: "110px"
             },
            {
                field: "Quantity",
                title: Quanity,
                width: "110px"
            },
            {
    
                field: "TotalAmount",
                title: TotalAmount,
                width: "110px"
            },
            {
                field: "UserLoginID",
                title: Issueby,
                width: "110px"
            }

        ]
    });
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


function GetDiscountsRate(obj) {
    var Discounts = $(obj).find(":selected").text();
    var Total = ($('#Quantity').val() * price);
    $("#TotalAmount").val(Total.toFixed(2));
    $('#TotalAmount').parent().addClass('input--filled');
    if (Discounts != "---Select---") {
        var TotalDiscounts = (($('#TotalAmount').val() * Discounts) / 100);
        var TotalAmount = ($('#TotalAmount').val() - TotalDiscounts)
        $("#TotalAmount").val(TotalAmount.toFixed(2));
    }

}

function GetAmountReceived(obj) {
    var IssuanceProcess = $(obj).find(":selected").text();
    if (IssuanceProcess == Borrowed) {
        $("#AmountReceived").val('0');
        $('#AmountReceived').parent().addClass('input--filled');
    }
    else
    {
        $("#AmountReceived").val('');
        $('#AmountReceived').parent().addClass('input--filled');
    }
}
