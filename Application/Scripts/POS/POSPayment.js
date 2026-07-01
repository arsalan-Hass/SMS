var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var PaymentType = '';
var fTotalAmount = 0;
var _POSOrderId = "";
var DataStock = 0;
var ItemID = 0;
$(document).ready(function () {
    $('#div_MRNO').hide();
    var $PaymentType = $('input:radio[name=PaymentType]');
    if ($PaymentType.is(':checked') == false) {
        $PaymentType.filter('[value=1]').attr('checked', true);
    }
    $("#CreatedAt").parent().parent().parent().addClass('input--filled');
    if (Culture == "ur-PK")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"
    $(".datepicker").kendoDatePicker({
        format: Dateformate,
        value: new Date()
    });
   
    if (POSId == "")
        _POSOrderId = 0;
    else
        _POSOrderId = POSId;
    $(".datepicker").parent().addClass('input--filled');
    jQuery('#NIC1').mask('99999-9999999-9');
    jQuery('#NICd1').mask('99999-9999999-9');
    jQuery('#NICd2').mask('99999-9999999-9');
    jQuery('#NICd3').mask('99999-9999999-9');
    jQuery('#Phone').mask('(999) 99999999');
    jQuery('#Mobile').mask('9999 9999999');
    jQuery('#NIC').mask('99999-9999999-9');
    $('#POSPayments_PaymentTypes').val("Card");
    $('#CardNumber').removeClass('disablefield');
    $("#CardNumber").prop("readonly", false);
    $('#div_CardNo').show();

    $('#ItemBarCode').removeClass('disablefield');
    $("#ItemBarCode").prop("readonly", false);

    // GridDocumentItems();
    if (POSPaymentID_ == '0') {
        POSPaymentKey();
        $("#CardNumber").attr("data_required", true);
        $(".error-span").remove();
        $('#CardNumber').addClass('input-validation-error');
        $("<span class='error-span' style='color:red;'><small>" + Required + "</small></span>").insertAfter($("#CardNumber").parent("span"))

    }
    $("#ShopID").kendoDropDownList({
        filter: "contains",
    });
    $("#ddItem").kendoDropDownList({
        filter: "contains",
    });
    $("#UnitMeasures").kendoDropDownList({
        filter: "contains",
    });
    $('#ShopID').on('change', function () {
        if ($('#ShopID').val() == '3' && PaymentType == '2') {
            $('#div_CardNo').hide();
            $('#div_MRNO').show();
        }
        else {
            $('#div_CardNo').show();
            $('#div_MRNO').hide();
        }

    });
    $('.wasoliradiodiv').change(function (event) {
        PaymentType = event.target.value;
        if (PaymentType == '1') {
            $("#CardNumber").prop("readonly", false);
            $('#CardNumber').removeClass('disablefield');
            $("#CardNumber").attr("data_required", true);
            $('#CardNumber').addClass('input-validation-error');
            $("<span class='error-span' style='color:red;'><small>" + Required + "</small></span>").insertAfter($("#CardNumber").parent("span"))
            $('#POSPayments_PaymentTypes').val("Card")
            $('#div_CardNo').show();
            $('#div_MRNO').hide();
        }
        else if (PaymentType == '2') {
            $("#CardNumber").prop("readonly", true);
            $('#CardNumber').addClass('disablefield');
            $('#CardNumber').val('');
            $("#CardNumber").attr("data_required", false);
            $('#CardNumber').removeClass('input-validation-error');
            $(".error-span").remove();
            //$("#CardNumber").parent().next().next().remove();
            $('#POSPayments_PaymentTypes').val("Cash")
            if ($('#ShopID').val() == '3') {
                $('#div_CardNo').hide();
                $('#div_MRNO').show();
                
            }
        }
    });
   
    $('#TotalAmount').val(0.00);
    $('#TotalAmount').parent().addClass('input--filled');

    BindValidation();
    LoadIssuanceItemDetail(_POSOrderId);
    EditFormCheck();
    $("[aria-owns='ddItem_listbox']").val("ITM-")
})
function EditFormCheck() {
    if (POSPaymentID_ != '0' && POSPaymentID_ != '' && CheckView == 'View') {
        $("#CashDepositDetailsSave").hide();
        $("#CardNumber").prop("readonly", true);
        $("#CardNumber").prop("onkeyup", false);
        $("#Amount").prop("readonly", true);
        $("#Code").prop("readonly", true);

        $("#CardNumber").parent().parent().addClass('input--filled');
        $('#CardNumber').addClass('disablefield');
        $('#DepartmentID2').removeClass('DDRequired');
        $('#DepartmentID2').removeClass('kendo-dropdown-custom');
        $("#DepartmentID2").prop("readonly", true);
        $("#DepartmentID2").prop("disabled", true);
        $('#DepartmentID2').addClass('disablefield');
        FetchCardNumber($("#CardNumber").val());
        $('#Amount').addClass('disablefield');
        $('span.k-select').remove();
        $("#IssuanceItemgrid").data("kendoGrid").hideColumn(5);
        $("#ddItem").data("kendoDropDownList").enable(false);
        //if (PictureSrc_ != '') {
        //    $('#image-holder').attr('src', dataPictureSrc_);
        //    $('#image-holder').addClass('move');
        //    $('.imgcontainer').css('background', 'white');
        //}
    }
    if (POSPaymentID_ != '0' && POSPaymentID_ != '' && CheckView == 'Edit') {

        $("#Amount").prop("readonly", false);
        $('#Amount').removeClass('disablefield');

        $("#CardNumber").prop("readonly", false);
        $('#CardNumber').removeClass('disablefield');
        $("#CardNumber").parent().parent().addClass('input--filled');

        //FetchCardNumber($("#CardNumber").val());

        $("#CashDepositDetailsSave").show();


    }

}
function SaveCashDeposit() {
    if (validateData()) {
        window.onbeforeunload = null;
        var array = [];
        $('[data-save="true"]').each(function (index, row) {

            if ($(this).children().eq(0).attr('data-ItemId') != '') {

                array.push({ ID: $(this).children().eq(0).attr('data-ItemId'), ItemBarCode: $(this).children().eq(0).text(), Name: $(this).children().eq(1).text(), UnitMeasures: $(this).children().eq(2).text(), Quantity: $(this).children().eq(3).text(), Rate: $(this).children().eq(4).text(), TotalRate: $(this).children().eq(5).text() })
            }

        });

        var newpar = JSON.stringify(array);
        if (array.length > 0) {
            $.ajax({
                type: "POST",
                url: 'POSPaymentAddEdit',
                data: $("form#frmSaveCashDeposit").serialize() + "&POSDetailList=" + newpar,     //data: { List: newpar },
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data == 'RPTPOS01' && data != 'false') {
                        RedirectToSamepage();
                        window.open("/Files/AccountPrint/" + data + ".pdf", "_blank");
                    }
                    else if (data != 'false' && data.Msg != null) {
                        $('#CustomCashDepositAlert').find('#divAlertMessage').html(data.Msg);
                        $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
                    }
                    else if (data == 'false') {
                        $('#CustomCashDepositAlert').find('#divAlertMessage').html(TryAgainMsg_);
                        $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                        $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', 'RedirectToSamepage()');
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
function RedirectOnEdit(e) {
    window.location.href = "/POS/POSPaymentAddEdit?id=" + e
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/POS/POSPaymentAddEdit?id=" + e
}
function RedirectToList() {
    window.location.href = '/POS/POSPaymentList';
}
function RedirectToSamepage() {
    window.location.href = '/POS/POSPaymentAddEdit';
}
function POSPaymentKey() {
    $.ajax({
        type: "GET",
        url: "GetPOSPaymentCount",
        dataType: "json",
        success: function (response) {
            $('#POSPaymentCode').val(response);
            $('#POSPaymentCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
//var val2 = $("#NIC1").val();
//if (val2.length < $('#NIC1').attr('maxlength')) {
//    $('#NIC1').addClass('input-validation-error');
//    $('#NIC1').siblings("label").next("span").remove();
//    $("<span style='color:red;'><small>" + NicValidMsg + "</small></span>").insertAfter($('#NIC1').siblings("label"))
//        result = false;
//}
function FetchCardNumber(val) {
    if (val.length < 10) {
        $('#AccountTitle').val('');
    }
    else {
        var CardNumber = $("#CardNumber").val();

        if (CardNumber != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByCardNumber",
                data: { CardNumber: CardNumber },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                        if (data.PictureSrc != "" && data.PictureSrc != null) {
                            $('#image-holder').attr('src', data.PictureSrc);
                            $('#image-holder').addClass('move');
                            $('.imgcontainer').css('background', 'white');
                        }
                        else {
                            $('#image-holder').attr('src', '');
                            $('#image-holder').removeClass('move');
                            $('.imgcontainer').css('background', '#0080ff');
                        }
                        if (data.SignatureSrc != "" && data.SignatureSrc != null) {
                            $('#image-holder1').attr('src', data.SignatureSrc);
                            $('#image-holder1').addClass('move');
                            $('.imgcontainer1').css('background', 'white');
                        }
                        else {
                            $('#image-holder1').attr('src', '');
                            $('#image-holder1').removeClass('move');
                            $('.imgcontainer1').css('background', '#0080ff');
                        }
                        if (data.Name != "") {
                            $('#Name').val(data.Name);
                            $('#Name').parent().addClass('input--filled');
                        }
                        if (data.Code != "") {
                            $('#Code').val(data.Code);
                            $('#Code').parent().addClass('input--filled');
                        }
                        if (data.Balance != "") {
                            $('#AccountBalance').val(data.Balance);
                            $('#AccountBalance').parent().addClass('input--filled');
                        }
                        $("#CardNumber").parent().parent().addClass('input--filled');
                        $('#CardNumber').addClass('disablefield');
                        $("#CardNumber").prop("readonly", true);
                        $('#CardNumber').removeClass('input-validation-error');
                        $(".error-span").remove();
                        //$("#CardNumber").parent().next().next().remove();
                        //  $("#CardNumber").prop("onkeyup", false);
                        // $("#CardNumber").prop("disabled", true);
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
    }
}
function DigitsOnly() {
    var charCode = event.keyCode;

    if (charCode > 31 && (charCode < 48 || charCode > 57))

        return false;
    else

        return true;
}
function lettersOnly() {
    var charCode = event.keyCode;

    if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 8)

        return true;
    else
        return false;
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
function imageDelete(eventCheck) {
    var Imagecheck = "";
    var attr = $('#image-holder').attr('src');
    if ((typeof attr !== typeof undefined && attr !== false) || attr != "") {
        Imagecheck = $('#image-holder').attr('src')
    }
    if (eventCheck == 'check') {
        if (attr == undefined)
            Imagecheck = "";
        if (Imagecheck.length > 0) {
            $('.delpicStd').css('display', 'block');
            $('.imgcontainerSTD:hover ~  .removeprofileimg , .delpicStd:hover + .removeprofileimg , .removeprofileimg:hover').css('display', 'block');
        }
        else {
            $('.delpicStd').css('display', 'none');
        }
    }
    else if (eventCheck == 'hide') {
        $('.removeprofileimg').hide()
    }
}
$("#reset").click(function () {
    $('#CardNumber').val('');
    $("#CardNumber").parent().parent().removeClass('input--filled');
    $('#CardNumber').removeClass('disablefield');
    $("#CardNumber").prop("readonly", false);
    //$("#CardNumber").prop("onkeyup", true);
    //$("#CardNumber").prop("disabled", false);
    //$('#CardNumber').attr('onkeyup', 'FetchCardNumber(this.value);');

    $('#Name').val('');
    $('#Code').val('');
    $('#image-holder').attr('src', '');
    $('#image-holder').removeClass('move');
    $('.imgcontainer').css('background', '#0080ff');
});

$("#reset1").click(function () {
    $('#ItemBarCode').val('');
    $("#ItemBarCode").parent().parent().removeClass('input--filled');
    $('#ItemBarCode').removeClass('disablefield');
    $("#ItemBarCode").prop("readonly", false);

    $('#Quantity').val('');
   
});

function GetItemQuantity(obj) {
    $('#Rate').val('');
    $('#Rate').parent().removeClass('input--filled');

    $('#Stock').val('');
    $('#Stock').parent().removeClass('input--filled');

    if (obj.value != "") {
        var _ItemBarCode = obj
        $.ajax({
            type: "GET",
            url: "GetItemQuantity",
            data: { ItemBarCode: _ItemBarCode },
            dataType: "json",
            success: function (response) {
                if (response != null && response !='false') {

                    $('#ddItem').data("kendoDropDownList").text(response.ItemName);
                    $('#ddItem').parent().addClass('input--filled');

                    $('#UnitMeasures').data("kendoDropDownList").text(response.UnitMeasures);
                    $('#UnitMeasures').parent().addClass('input--filled');

                    $('#Rate').val(response.price);
                    $('#Rate').parent().addClass('input--filled');

                    $('#Stock').val(response.stock);
                    $('#Stock').parent().addClass('input--filled');

                    ItemID = response.ItemIDS;

                    $("#ItemBarCode").parent().parent().addClass('input--filled');
                    $('#ItemBarCode').addClass('disablefield');
                    $("#ItemBarCode").prop("readonly", true);
                    //$('#CardNumber').removeClass('input-validation-error');
                    //$(".error-span").remove();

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

    }
}

function LoadIssuanceItemDetail(ID) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetIssuanceItemByMasterId',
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
                field: "ItemBarCode",
                title: ItemBarCode,
            },
            {
                field: "ItemName",
                title: ItemName,

            },
            {
                field: "UnitMeasures",
                title: UnitMeasures,

            },
            {
                field: "Quantity",
                title: Qunatity,

            },
            {
                field: "Rate",
                title: PurchasePrice,

            },
            {
                field: "TotalAmount",
                title: TotalRate,

            },
            {

                field: " ",
                title: Action,

            }

        ]
    });
}

function ItemRqPrint(obj) {
    DataStock = $('#Stock').val();
    if ($('#Stock').val() > 0) {
        var ItemId = ItemID; // $("select[id=ddItem] :selected").val();
        if ($('#IssuanceItemgrid tr[data-id= "' + ItemId + '"]').length != 1) {
            var ItemBarCode = $("input[id=ItemBarCode]").val();
            var Name = $('#ddItem').data("kendoDropDownList").text();
            var UnitMeasures = $("select[id=UnitMeasures] :selected").text();
            var RequestQuantity = $("input[id=Quantity]").val();
            var Rate = $("input[id=Rate]").val();
            var TotalAmount = ($("input[id=Quantity]").val() * $("input[id=Rate]").val());
            fTotalAmount += TotalAmount;



            $('#IssuanceItemgrid tbody').append("<tr class='pointer table' data-save='true' data-id='" + ItemId + "'>" +
                "<td data-itemid='" + ItemId + "' title='" + ItemBarCode + "' valign='middle' align='center'>" + ItemBarCode + "</td>" +
                "<td data-itemid='" + ItemId + "' title='" + Name + "' valign='middle' align='center'>" + Name + "</td>" +
                "<td data-itemid='" + ItemId + "' title='" + UnitMeasures + "' valign='middle' align='center'>" + UnitMeasures + "</td>" +
                "<td data-itemid='" + ItemId + "' title='" + RequestQuantity + "' valign='middle' align='center'>" + RequestQuantity + "</td>" +
                "<td data-itemid='" + ItemId + "' title='" + Rate + "' valign='middle' align='center'>" + Rate + "</td>" +
                "<td data-itemid='" + ItemId + "' title='" + TotalAmount + "' valign='middle' align='center'>" + TotalAmount.toFixed(2) + "</td>" +

                "<td class='text-rightuser' style='display:'>" +
                "<span class='messageicon newmsgicon bg-red' data-view='Disbale' title='حذف' data-itemid='" + ItemId + "' onclick='ConfirmDeleteOrder(this)'><img src='../../images/close.svg'></span>" +
                "</td><input class='PurchaseDetailId' type='hidden'></tr>")

            GridCount();

            //$('#Quantity').val('').parent().removeClass('input--filled');
            //$('#UnitMeasures').val("").data("kendoDropDownList").text("---Select---")

            $('#TotalAmount').val(fTotalAmount.toFixed(2));
            $('#TotalAmount').parent().addClass('input--filled');

            $('#Amount').val(fTotalAmount.toFixed(2));
            $('#Amount').parent().addClass('input--filled');

            $('#ItemBarCode').val('');
            $("#ItemBarCode").parent().parent().removeClass('input--filled');
            $('#ItemBarCode').removeClass('disablefield');
            $("#ItemBarCode").prop("readonly", false);
        }
        else {
            $("#ddItem").data("kendoDropDownList").text('---Select---');
            $('#Quantity').val('');
            $('#CustomCashDepositAlert').find('#divAlertMessage').html(IsExistItem);
            $('#CustomCashDepositAlert').find('#btnOk').unbind('onclick')
            $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', ' $("#CustomCashDepositAlert").modal("hide")');
            $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
        }     
        /*  fTotalAmount = fTotalAmount;*/
    }
    else {
        $('#CustomCashDepositAlert').find('#divAlertMessage').html(Msg1 + ' ' + DataStock + ' ' + '</br>' + Msg2);
        $('#CustomCashDepositAlert').find('#btnOk').unbind('onclick')
        $('#CustomCashDepositAlert').find('#btnOk').attr('onclick', ' $("#CustomCashDepositAlert").modal("hide")');
        $('#CustomCashDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
        //ShowAlert('Please Try Again Later');
    }
}

function GridCount() {
    var grid = $("#IssuanceItemgrid").data("kendoGrid");
    var dataSource = grid.dataSource;

    //records on current view / page  
    var recordsOnCurrentView = $('#IssuanceItemgrid tbody tr').length;//dataSource.view().length;
    //total records
    var totalRecords = dataSource.total();
    totalRecords++;
    $('.k-pager-info').show();
    $('.k-pager-info').html('1 - 1 of ' + recordsOnCurrentView + ' item');
    //$('.k-state-selected').html("1");
    $('.k-grid-norecords').html("");
}

function ConfirmDeleteOrder(e) {
    var _CradNumber = $("#CardNumber").val();
    var _ShopID = $("#ShopID").val();
    var ItemDetailId = $(e).attr('data-ItemId');
    if (POSPaymentID_ != '0' && POSPaymentID_ != '' && CheckView == 'Edit') {

        // var ItemId = $(e).attr('data-ItemId');
        $.ajax({
            type: "POST",
            url: 'DeletePOSPayments',
            data: { Id: ItemDetailId, CradNumber: _CradNumber, GLAccNo: _ShopID},
            success: function (data) {
                if (data.result == true) {
                    $("#IssuanceItemgrid").data('kendoGrid').dataSource.read()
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
    else {     
        $('*[data-id="' + ItemDetailId + '"]').remove();
        $('#TotalAmount').val((fTotalAmount.toFixed(2) - parseInt($(e).parent().parent().children()[5].title)).toFixed(2));
        $('#TotalAmount').parent().addClass('input--filled');

        $('#Amount').val((fTotalAmount.toFixed(2) - parseInt($(e).parent().parent().children()[5].title)).toFixed(2));
        $('#Amount').parent().addClass('input--filled');

        fTotalAmount = ~~document.getElementById("TotalAmount").value;
        fTotalAmount = ~~document.getElementById("Amount").value;
        GridCount
    }
}

function checkQtyInStock(val, Msg, type) {
    var _Quantity = $('#Quantity').val();
    var _Stock = $('#Stock').val();
    if (parseFloat(_Stock) < parseFloat(_Quantity)) {
        $('#Quantity').val('');
        $('#Quantity').addClass('input-validation-error');
        $('#Quantity').siblings("label").next("span").remove();
        $("<span style='color:red;'><small>" + Msg2 + "</small></span>").insertAfter($('#Quantity').siblings("label"))
        return false;
    }
    else {
        $('#Quantity').removeClass('input-validation-error');
        $('#Quantity').siblings("label").next("span").remove();
        return true;
    }
}