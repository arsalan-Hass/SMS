var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var _GuestInfoId = "";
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
        value: new Date()
    });
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    var $GuestInfoType = $('input:radio[name=GuestInfoType]');
    if (CheckView == 'Edit') {
        $('input[name="GuestInfoType"][value="' + $('#GuestInfoType').val() + '"]')
            .prop('checked', true);
        $('#CurrentStatus').change(function (event) {
            $("#CodeT").val("");
        });
        if ($('#btnDone').css('display') == 'none')
            $('#btnDone').css('display', 'inline');
        
    }
    else
    {
        GetCode();
        if (!$GuestInfoType.is(':checked')) {
            $GuestInfoType.filter('[value="2"]').prop('checked', true);
        }
        
    }
   
    $("#CodeT ,#EmpWorkDailyBasisApproval ,#CurrentStatus ,#DepartmentId ,#_EmpWorkDailyBasisApproval").kendoDropDownList({
        filter: "contains",
    });
    
   
    if (_UserID == 3109 || _UserID == 14295) {
        $("#div_ForOfficeUse").show();
    }
    else {
        $("#div_ForOfficeUse").hide();
    }
    if (OrderId == "")
        _GuestInfoId = 0;
    else
        _GuestInfoId = OrderId;
  
    //LoadGridGuestInfoDetail(_GuestInfoId);
    
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,       
    });
    $("#GuestArrivalDate, #GuestReturnDates").parent().parent().parent().addClass('input--filled');

    $('#GuestArrivalDate, #GuestReturnDates').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });
    jQuery('#GuestPhoneNumber').mask('9999-9999999');
    jQuery('#GuestNIC').mask('99999-9999999-9');
    BindValidation();

    if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
    }
})

function SaveGuestInfo() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'GuestInfoSaveAddEdit',
            data: $("form#frmSaveGuestInfo").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.RequestNumber != '') {
                    $('#EmpWorkDailyBasisCode').val(data.RequestNumber);
                }
                //$('#GuestRelationShip').val('').parent().removeClass('input--filled');
                //$('#GuestRelationShipName').val('').parent().removeClass('input--filled');
                //$('#GuestRelationShipFatherName').val('').parent().removeClass('input--filled');
                //$('#GuestRelationShipCityName').val('').parent().removeClass('input--filled');
                                            
                //LoadGridGuestInfoDetail(_GuestInfoId);
                if (data.result > 0 && CheckView == 'Add') {
                    $('#CustomGuestInfoAlert').find('#divAlertMessage').html(AddMsg);
                    $('#CustomGuestInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomGuestInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 0 && CheckView == 'Edit'){
                    $('#CustomGuestInfoAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomGuestInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomGuestInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/VisitorInfo/GuestInfoList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetGuestInfoCounts",
        dataType: "json",
        success: function (response) {
            $('#GuestCode').val(response);
            $('#GuestCode').parent().addClass('input--filled');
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

//function LoadGridGuestInfoDetail(ID) {
//    var dataSource = new kendo.data.DataSource({
//        transport: {
//            read: {
//                async: true,
//                type: 'GET',
//                url: 'GetAllGuestInfoDetails',
//                data: function () {
//                    return {
//                        Id: ID
//                    };
//                },
//                contentType: 'application/json; charset=utf-8',
//                dataType: 'json',
//                beforeSend: function () {
//                    ShowPreLoader();
//                },
//                complete: function () {
//                    HidePreLoader();
//                    //EntireRowClickable();

//                    if ($('#PurchaseDetailgrid .k-grid-content table tr').length == 0)
//                        $('#PurchaseDetailgrid .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
//                },
//                cache: false
//            }
//        },
//        schema: {
//            data: function (resst) {
//                return resst;
//            },
//            total: function (resst) {
//                return resst.length; // total number of items
//            },
//            model: {
//                fields: {
//                    CreatedDate: { type: "date" }
//                }
//            }
//        },
//        serverFiltering: false,
//        pageSize: 15
//    });
//    function onGridDataBound(e) {
//        if (e.sender.dataSource.view().length == 0) {
//            $('.k-pager-info').hide();
//        } else {
//            $('.k-pager-info').show();
//        }
//    }
//    $("#PurchaseDetailgrid").kendoGrid({
//        dataSource: dataSource,
//        scrollable: false,
//        sortable: true,
//        pageable: true,
//        noRecords: {
//            template: "" + NoRecordFound + ""
//        },
//        pageable: {

//            messages: {
//                empty: "" + NoRecordFound + ""
//            }
//        },
//        dataBound: function (e) { onGridDataBound(e) },
//        rowTemplate: kendo.template($("#PurchaseDetailTemplate").html()),
//        columns: [
//            {
//                field: "GuestRelationShip",
//                title: RelationshipGuest,
//            },
//            {
//                field: "GuestRelationShipName",
//                title: GuestName,
//            },
//            {
//                field: "GuestRelationShipFatherName",
//                title: Father,
//            },
//            {
//                field: "GuestRelationShipCityName",
//                title: CityName,
//            },            
//            {
//                field: " ",
//                title: Action,

//            }

//        ]
//    });
//}

function PendingOrderUpdate(obj)
{
    if (CheckView == 'Add') {

        $('#CustomGuestInfoAlert').find('#divAlertMessage').html(AddMsg);
        $('#CustomGuestInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomGuestInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
    }
    else

    {
        $('#CustomGuestInfoAlert').find('#divAlertMessage').html(UpdateMsg);
        $('#CustomGuestInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomGuestInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "DeleteGuestInfoDetail('" + ItemId + "')")
    $('#ConfirmAlertOrder').modal('show');
    //  }
}

function DeleteGuestInfoDetail(obj) {
    $.ajax({
        type: "POST",
        url: 'DeleteEGuestInfoDetailItems',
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
    var PerformanceStatus = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var DurationTime = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var NatureWork = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var AprrovalItem = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var Priority = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var DateStartDuration = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    var DateEndDuration = obj.parentElement.parentElement.firstChild.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.nextElementSibling.textContent;
    $('#_EmpWorkDailyBasisApproval').data("kendoDropDownList").text(AprrovalItem);
    $('#_Priority').val(Priority);
    $('#_Priority').parent().addClass('input--filled');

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

function PageRedirectToList() {
    location.reload();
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

jQuery(document).delegate('a.add-GuestInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_GuestInfoItemDeatils tr'),
        size = jQuery('#tbl_posts_GuestInfoItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_GuestInfoItemDeatils = size - 1;
    element.children()[1].children[0].name = 'GuestInfoItemDeatils[' + size_GuestInfoItemDeatils + '].GuestInfoItemName';
    element.children()[2].children[0].name = 'GuestInfoItemDeatils[' + size_GuestInfoItemDeatils + '].GuestInfoQuantity';
    element.children()[3].children[0].name = 'GuestInfoItemDeatils[' + size_GuestInfoItemDeatils + '].IsGoodTrust';
    element.children()[4].children[0].name = 'GuestInfoItemDeatils[' + size_GuestInfoItemDeatils + '].IsEquipmentIncluded';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'recGI2-' + size);
    element.find('.delete-GuestInfoItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_GuestInfoItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-GuestInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recGI2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { GuestInfoItemDeatils(did) }

        $('#tbl_posts_body_GuestInfoItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'GuestInfoItemDeatils[' + index + '].GuestInfoItemName';
            $(this).children()[2].children[0].name = 'GuestInfoItemDeatils[' + index + '].GuestInfoQuantity';
            $(this).children()[3].children[0].name = 'GuestInfoItemDeatils[' + index + '].IsGoodTrust';
            $(this).children()[4].children[0].name = 'GuestInfoItemDeatils[' + index + '].IsEquipmentIncluded';
        });
        return true;
    } else {
        return false;
    }
});

function GuestInfoItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteGuestInfoItemDeatils',
        data: { Id: id },
        success: function (data) {
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

jQuery(document).delegate('a.add-GuestInfoDetails', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_GuestInfoDetails tr'),
        size = jQuery('#tbl_posts_GuestInfoDetails >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_GuestInfoDetails = size - 1;
    element.children()[1].children[0].name = 'GuestInfoDetails[' + size_GuestInfoDetails + '].GuestRelationShip';
    element.children()[2].children[0].name = 'GuestInfoDetails[' + size_GuestInfoDetails + '].GuestRelationShipName';
    element.children()[3].children[0].name = 'GuestInfoDetails[' + size_GuestInfoDetails + '].GuestRelationShipFatherName';
    element.children()[4].children[0].name = 'GuestInfoDetails[' + size_GuestInfoDetails + '].GuestRelationShipCityName';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-GuestInfoDetails').attr('data-id', size);
    element.appendTo('#tbl_posts_body_GuestInfoDetails');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-GuestInfoDetails', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { GuestInfoDetails(did) }

        $('#tbl_posts_body_GuestInfoDetails tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'GuestInfoDetails[' + index + '].GuestRelationShip';
            $(this).children()[2].children[0].name = 'GuestInfoDetails[' + index + '].GuestRelationShipName';
            $(this).children()[3].children[0].name = 'GuestInfoDetails[' + index + '].GuestRelationShipFatherName';
            $(this).children()[4].children[0].name = 'GuestInfoDetails[' + index + '].GuestRelationShipCityName';
        });
        return true;
    } else {
        return false;
    }
});

function GuestInfoDetails(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteGuestInfoDetails',
        data: { Id: id },
        success: function (data) {
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

function FetchGuestPhoneNumber(val) {
    if (val.length < 12) {   
    }
    else {        
        var GuestPhoneNumber = $("#GuestPhoneNumber").val();          
        if (GuestPhoneNumber != "") {
                $.ajax({
                    type: "GET",
                    url: "GetFetchByPhoneNumber",
                    data: { GuestPhoneNumber: GuestPhoneNumber },
                    dataType: "json",
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    success: function (data) {
                        if (data.length > 0) {
                            $('#GuestName').val(data[0].GuestName);
                            $('#GuestName').parent().addClass('input--filled');

                            $('#GuestFatherName').val(data[0].GuestFatherName);
                            $('#GuestFatherName').parent().addClass('input--filled');

                            $('#GuestAddress').val(data[0].GuestAddress);
                            $('#GuestAddress').parent().addClass('input--filled');

                            $('#CityName').val(data[0].CityName);
                            $('#CityName').parent().addClass('input--filled');

                            $('#GuestNIC').val(data[0].GuestNIC);
                            $('#GuestNIC').parent().addClass('input--filled');
                        }

                        else {
                            HidePreLoader();
                            $('#GuestName').val('');                            
                            $('#GuestFatherName').val('');
                            $('#GuestAddress').val('');
                            $('#CityName').val('');
                            $('#GuestNIC').val('');
                           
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

function FetchGuestNIC(val) {
    if (val.length < 14) {
    }
    else {
        var GuestNIC = $("#GuestNIC").val();
        if (GuestNIC != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchByGuestNIC",
                data: { GuestNIC: GuestNIC },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.length > 0) {
                        $('#GuestName').val(data[0].GuestName);
                        $('#GuestName').parent().addClass('input--filled');

                        $('#GuestFatherName').val(data[0].GuestFatherName);
                        $('#GuestFatherName').parent().addClass('input--filled');

                        $('#GuestAddress').val(data[0].GuestAddress);
                        $('#GuestAddress').parent().addClass('input--filled');

                        $('#CityName').val(data[0].CityName);
                        $('#CityName').parent().addClass('input--filled');

                        $('#GuestPhoneNumber').val(data[0].GuestPhoneNumber);
                        $('#GuestPhoneNumber').parent().addClass('input--filled');
                    }

                    else {
                        HidePreLoader();
                        //$('#GuestName').val('');
                        //$('#GuestFatherName').val('');
                        //$('#GuestAddress').val('');
                        //$('#CityName').val('');
                        //$('#GuestPhoneNumber').val('');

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

$('input[name="GuestInfoType"]').on('change', function () {
    $('#GuestInfoType').val(this.value);
});