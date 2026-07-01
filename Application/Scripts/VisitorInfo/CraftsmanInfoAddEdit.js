var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var _CraftsmanInfoId = "";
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
        //$('#CurrentStatus').val('4');
        //GetList($('#CurrentStatus'))
       
    //$(".datepicker").parent().addClass('input--filled');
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
        _CraftsmanInfoId = 0;
    else
        _CraftsmanInfoId = OrderId;
  
    //LoadGridCraftsmanInfoDetail(_CraftsmanInfoId);
    
    $(".datepicker2").kendoDatePicker({
        format: Dateformate,       
    });
    $("#CraftsmanArrivalDate, #CraftsmanReturnDates").parent().parent().parent().addClass('input--filled');

    $('#CraftsmanArrivalDate, #CraftsmanReturnDates').keypress(function (e) {
        if (e.which < 37 || e.which > 40)
            e.preventDefault();
    });
    jQuery('#CraftsmanPhoneNumber').mask('9999-9999999');
    jQuery('#CraftsmanNIC').mask('99999-9999999-9');
    jQuery('#CraftsmanLabourPhoneNumber').mask('9999-9999999');
    BindValidation();

    if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
    }
})

function SaveCraftsmanInfo() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'CraftsmanInfoSaveAddEdit',
            data: $("form#frmSaveCraftsmanInfo").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.RequestNumber != '') {
                    $('#EmpWorkDailyBasisCode').val(data.RequestNumber);
                }
                //$('#CraftsmanRelationShip').val('').parent().removeClass('input--filled');
                //$('#CraftsmanRelationShipName').val('').parent().removeClass('input--filled');
                //$('#CraftsmanRelationShipFatherName').val('').parent().removeClass('input--filled');
                //$('#CraftsmanRelationShipCityName').val('').parent().removeClass('input--filled');
                                            
                //LoadGridCraftsmanInfoDetail(_CraftsmanInfoId);
                if (data.result > 0 && CheckView == 'Add') {
                    $('#CustomCraftsmanInfoAlert').find('#divAlertMessage').html(AddMsg);
                    $('#CustomCraftsmanInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCraftsmanInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 0 && CheckView == 'Edit'){
                    $('#CustomCraftsmanInfoAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomCraftsmanInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomCraftsmanInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/VisitorInfo/CraftsmanInfoList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetCraftsmanInfoCounts",
        dataType: "json",
        success: function (response) {
            $('#CraftsmanCode').val(response);
            $('#CraftsmanCode').parent().addClass('input--filled');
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

//function LoadGridCraftsmanInfoDetail(ID) {
//    var dataSource = new kendo.data.DataSource({
//        transport: {
//            read: {
//                async: true,
//                type: 'GET',
//                url: 'GetAllCraftsmanInfoDetails',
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
//                field: "CraftsmanRelationShip",
//                title: RelationshipCraftsman,
//            },
//            {
//                field: "CraftsmanRelationShipName",
//                title: CraftsmanName,
//            },
//            {
//                field: "CraftsmanRelationShipFatherName",
//                title: Father,
//            },
//            {
//                field: "CraftsmanRelationShipCityName",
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

        $('#CustomCraftsmanInfoAlert').find('#divAlertMessage').html(AddMsg);
        $('#CustomCraftsmanInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomCraftsmanInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
    }
    else

    {
        $('#CustomCraftsmanInfoAlert').find('#divAlertMessage').html(UpdateMsg);
        $('#CustomCraftsmanInfoAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
        $('#CustomCraftsmanInfoAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    $('#ConfirmAlertOrder').find('#btnYes').attr("onclick", "DeleteCraftsmanInfoDetail('" + ItemId + "')")
    $('#ConfirmAlertOrder').modal('show');
    //  }
}

function DeleteCraftsmanInfoDetail(obj) {
    $.ajax({
        type: "POST",
        url: 'DeleteECraftsmanInfoDetailItems',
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

jQuery(document).delegate('a.add-CraftsmanInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_CraftsmanInfoItemDeatils tr'),
        size = jQuery('#tbl_posts_CraftsmanInfoItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_CraftsmanInfoItemDeatils = size - 1;
    element.children()[1].children[0].name = 'CraftsmanInfoItemDeatils[' + size_CraftsmanInfoItemDeatils + '].CraftsmanInfoItemName';
    element.children()[2].children[0].name = 'CraftsmanInfoItemDeatils[' + size_CraftsmanInfoItemDeatils + '].CraftsmanInfoQuantity';
    element.children()[3].children[0].name = 'CraftsmanInfoItemDeatils[' + size_CraftsmanInfoItemDeatils + '].IsGoodTrust';
    element.children()[4].children[0].name = 'CraftsmanInfoItemDeatils[' + size_CraftsmanInfoItemDeatils + '].IsEquipmentIncluded';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'recGI2-' + size);
    element.find('.delete-CraftsmanInfoItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_CraftsmanInfoItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-CraftsmanInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recGI2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { CraftsmanInfoItemDeatils(did) }

        $('#tbl_posts_body_CraftsmanInfoItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'CraftsmanInfoItemDeatils[' + index + '].CraftsmanInfoItemName';
            $(this).children()[2].children[0].name = 'CraftsmanInfoItemDeatils[' + index + '].CraftsmanInfoQuantity';
            $(this).children()[3].children[0].name = 'CraftsmanInfoItemDeatils[' + index + '].IsGoodTrust';
            $(this).children()[4].children[0].name = 'CraftsmanInfoItemDeatils[' + index + '].IsEquipmentIncluded';
        });
        return true;
    } else {
        return false;
    }
});

function CraftsmanInfoItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteCraftsmanInfoItemDeatils',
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

jQuery(document).delegate('a.add-CraftsmanInfoDetails', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_CraftsmanInfoDetails tr'),
        size = jQuery('#tbl_posts_CraftsmanInfoDetails >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_CraftsmanInfoDetails = size - 1;
    element.children()[1].children[0].name = 'CraftsmanInfoDetails[' + size_CraftsmanInfoDetails + '].CraftsmanLabourName';
    element.children()[2].children[0].name = 'CraftsmanInfoDetails[' + size_CraftsmanInfoDetails + '].CraftsmanLabourFatherName';
    element.children()[3].children[0].name = 'CraftsmanInfoDetails[' + size_CraftsmanInfoDetails + '].CraftsmanLabourPhoneNumber';
    element.children()[4].children[0].name = 'CraftsmanInfoDetails[' + size_CraftsmanInfoDetails + '].CraftsmanLabourCityName';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-CraftsmanInfoDetails').attr('data-id', size);
    element.appendTo('#tbl_posts_body_CraftsmanInfoDetails');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-CraftsmanInfoDetails', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { CraftsmanInfoDetails(did) }

        $('#tbl_posts_body_CraftsmanInfoDetails tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'CraftsmanInfoDetails[' + index + '].CraftsmanLabourName';
            $(this).children()[2].children[0].name = 'CraftsmanInfoDetails[' + index + '].CraftsmanLabourFatherName';
            $(this).children()[3].children[0].name = 'CraftsmanInfoDetails[' + index + '].CraftsmanLabourPhoneNumber';
            $(this).children()[4].children[0].name = 'CraftsmanInfoDetails[' + index + '].CraftsmanLabourCityName';
        });
        return true;
    } else {
        return false;
    }
});

function CraftsmanInfoDetails(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteCraftsmanInfoDetails',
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

function FetchCraftsmanPhoneNumber(val) {
    if (val.length < 12) {   
    }
    else {        
        var CraftsmanPhoneNumber = $("#CraftsmanPhoneNumber").val();          
        if (CraftsmanPhoneNumber != "") {
                $.ajax({
                    type: "GET",
                    url: "GetFetchCraftsmanPhoneNumber",
                    data: { CraftsmanPhoneNumber: CraftsmanPhoneNumber },
                    dataType: "json",
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    success: function (data) {
                        if (data.length > 0) {
                            $('#CraftsmanName').val(data[0].ContractorName);
                            $('#CraftsmanName').parent().addClass('input--filled');

                            $('#CraftsmanFatherName').val(data[0].CraftsmanFatherName);
                            $('#CraftsmanFatherName').parent().addClass('input--filled');

                            $('#CraftsmanAddress').val(data[0].CraftsmanAddress);
                            $('#CraftsmanAddress').parent().addClass('input--filled');

                            $('#CityName').val(data[0].CityName);
                            $('#CityName').parent().addClass('input--filled');

                            $('#CraftsmanNIC').val(data[0].CraftsmanNIC);
                            $('#CraftsmanNIC').parent().addClass('input--filled');
                        }

                        else {
                            HidePreLoader();
                            $('#CraftsmanName').val('');                            
                            $('#CraftsmanFatherName').val('');
                            $('#CraftsmanAddress').val('');
                            $('#CityName').val('');
                            $('#CraftsmanNIC').val('');
                           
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

function FetchCraftsmanNIC(val) {
    if (val.length < 14) {
    }
    else {
        var CraftsmanNIC = $("#CraftsmanNIC").val();
        if (CraftsmanNIC != "") {
            $.ajax({
                type: "GET",
                url: "GetFetchCraftsmanNIC",
                data: { CraftsmanNIC: CraftsmanNIC },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.length > 0) {
                        $('#CraftsmanName').val(data[0].ContractorName);
                        $('#CraftsmanName').parent().addClass('input--filled');

                        $('#CraftsmanFatherName').val(data[0].CraftsmanFatherName);
                        $('#CraftsmanFatherName').parent().addClass('input--filled');

                        $('#CraftsmanAddress').val(data[0].CraftsmanAddress);
                        $('#CraftsmanAddress').parent().addClass('input--filled');

                        $('#CityName').val(data[0].CityName);
                        $('#CityName').parent().addClass('input--filled');

                        $('#CraftsmanPhoneNumber').val(data[0].CraftsmanPhoneNumber);
                        $('#CraftsmanPhoneNumber').parent().addClass('input--filled');
                    }

                    else {
                        HidePreLoader();
                        //$('#CraftsmanName').val('');
                        //$('#CraftsmanFatherName').val('');
                        //$('#CraftsmanAddress').val('');
                        //$('#CityName').val('');
                        //$('#CraftsmanPhoneNumber').val('');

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