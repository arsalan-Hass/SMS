var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";
var PaymentType = '';

$(document).ready(function () {
    var RolesBound = $.Deferred();
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy hh:mm:ss tt";
    else
        Dateformate = "MM/dd/yyyy"

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    
    $("#_WorkerCode ,#DepartmentId").kendoDropDownList({
        filter: "contains",
    });
    var $WorkerLeavesType = $('input:radio[name=WorkerLeavesType]');
    if ($WorkerLeavesType.is(':checked') == false) {
        $WorkerLeavesType.filter('[value=1]').attr('checked', true);
    }
    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $('.Workerleavesdiv').change(function (event) {
        PaymentType = event.target.value;
        if (PaymentType == '1') {
            $('input:radio[name=WorkerLeavesType]').val('1');
            $('#CollectionCode').removeClass('disablefield');
            $("#CollectionCode").prop("readonly", false);
            $("#_WorkerCode").data("kendoDropDownList").enable(true);

            $('#_WorkerName').addClass('disablefield');
            $('#_WorkerFatherName').addClass('disablefield');
            $('#_Class').addClass('disablefield');
            $('#_Area').addClass('disablefield');

        }
        else if (PaymentType == '2') {
            $('input:radio[name=WorkerLeavesType]').val('2');
            $('#CollectionCode').addClass('disablefield');
            $('#CollectionCode').val('');
            $("#_WorkerCode").data("kendoDropDownList").text('---All---');
            $("#CollectionCode").prop("readonly", true);
            $("#_WorkerCode").data("kendoDropDownList").enable(false);

            $('#_WorkerName').removeClass('disablefield');
            $('#_WorkerFatherName').removeClass('disablefield');
            $('#_Class').removeClass('disablefield');
            $('#_Area').removeClass('disablefield');
        }
    });
    jQuery('#Mobile').mask('9999-9999999');
    if (CheckView == 'Edit') {
        EditFormCheck()
        /*FetchByFieldCode($("#_WorkerCode"));*/
        $(".datepicker").kendoDateTimePicker({

            format: Dateformate,
            interval: 15

        });
    }
    else {
        GetCode();
        $(".datepicker").kendoDateTimePicker({

            format: Dateformate,
            value: new Date(),
            interval:15
           

        });
        $(".datepicker").parent().addClass('input--filled');
    }
    BindValidation();
})


function EditFormCheck() {
    
    if (CheckView == 'Edit') {

        //if (WorkerLeavesTypes_ == 'ForWorker') {
        //    $('input:radio[name=WorkerLeavesType]').filter('[value=1]').attr('checked', true);
        //    $('#WorkerLeavesTypes').val("1");
        //    $('#CollectionCode').removeClass('disablefield');
        //    $("#CollectionCode").prop("readonly", false);
        //    $("#_WorkerCode").data("kendoDropDownList").enable(true);

        //    $('#_WorkerName').addClass('disablefield');
        //    $('#_WorkerFatherName').addClass('disablefield');
        //    $('#_Class').addClass('disablefield');
        //    $('#_Area').addClass('disablefield');

        //}
        //else if (WorkerLeavesTypes_ == 'ForAdmission') {
        //    $('input:radio[name=WorkerLeavesType]').filter('[value=2]').attr('checked', true);
        //    $('#WorkerLeavesTypes').val("2");
        //    $('#CollectionCode').addClass('disablefield');
        //    $('#CollectionCode').val('');
        //    $("#_WorkerCode").data("kendoDropDownList").text('---All---');
        //    $("#CollectionCode").prop("readonly", true);
        //    $("#_WorkerCode").data("kendoDropDownList").enable(false);

        //    $('#_WorkerName').removeClass('disablefield');
        //    $('#_WorkerFatherName').removeClass('disablefield');
        //    $('#_Class').removeClass('disablefield');
        //    $('#_Area').removeClass('disablefield');
        //}


    }

}

function SaveWorkerLeaves() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'WorkerLeavesSaveAddEdit',
            data: $("form#frmSaveWorkerLeaves").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result >= 1 && CheckView == "") {
                    $('#CustomWorkerLeavesAlert').find('#divAlertMessage').html(AddMsg);
                    $('#CustomWorkerLeavesAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomWorkerLeavesAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result >= 1 && CheckView == 'Edit') {
                    $('#CustomWorkerLeavesAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomWorkerLeavesAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomWorkerLeavesAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/VisitorInfo/WorkerLeavesInfoList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetWorkerLeavesCounts",
        dataType: "json",
        success: function (response) {
            $('#WorkerLeavesCode').val(response);
            $('#WorkerLeavesCode').parent().addClass('input--filled');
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

    window.location.href = "/VisitorInfo/WorkerLeavesInfoAddEdit?id=" + e
}

function FetchByFieldCode(obj) {
    var Number = $(obj).val();
    var Type ="4";
    if (Number != "") {
        $.ajax({
            type: "GET",
            url: "GetFetchData2",
            data: { Number: Number, Type: Type },
            dataType: "json",
            success: function (data) {
                if (data != null) {
                    var dep = data.Accounts.DepartmentId;

                    $('#_WorkerName').val(data.Accounts.FieldCodeName);
                    $('#_WorkerName').parent().addClass('input--filled');


                    var dropdownlist = $("#DepartmentId").data("kendoDropDownList");
                    dropdownlist.value(dep);

                    $('#CollectionCode').val(data.CardNumber);
                    $('#CollectionCode').parent().addClass('input--filled');

                    //$('#EmpWorkDailyBasisStatus').val(data.WorkerDailyBasisStatus);
                    //$('#EmpWorkDailyBasisStatus').parent().addClass('input--filled');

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

jQuery(document).delegate('a.add-WorkerLeavesInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_WorkerLeavesInfoItemDeatils tr'),
        size = jQuery('#tbl_posts_WorkerLeavesInfoItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_WorkerLeavesInfoItemDeatils = size - 1;
    element.children()[1].children[0].name = 'WorkerLeavesInfoItemDeatils[' + size_WorkerLeavesInfoItemDeatils + '].WorkerLeavesItemName';
    element.children()[2].children[0].name = 'WorkerLeavesInfoItemDeatils[' + size_WorkerLeavesInfoItemDeatils + '].WorkerLeavesQuantity';
    element.children()[3].children[0].name = 'WorkerLeavesInfoItemDeatils[' + size_WorkerLeavesInfoItemDeatils + '].IsGoodTrust';
    element.children()[4].children[0].name = 'WorkerLeavesInfoItemDeatils[' + size_WorkerLeavesInfoItemDeatils + '].IsEquipmentIncluded';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.find('#IsGoodTrust').attr('checked', false);
    element.find('#IsEquipmentIncluded').attr('checked', false);
    //element.children()[3].children[0].value = '';
    //element.children()[4].children[0].value = '';
    element.attr('id', 'recitem2-' + size);
    element.find('.delete-WorkerLeavesInfoItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_WorkerLeavesInfoItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-WorkerLeavesInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recitem2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { WorkerLeavesInfoItemDeatils(did) }

        $('#tbl_posts_body_WorkerLeavesInfoItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'WorkerLeavesInfoItemDeatils[' + index + '].WorkerLeavesItemName';
            $(this).children()[2].children[0].name = 'WorkerLeavesInfoItemDeatils[' + index + '].WorkerLeavesQuantity';
            $(this).children()[3].children[0].name = 'WorkerLeavesInfoItemDeatils[' + index + '].IsGoodTrust';
            $(this).children()[4].children[0].name = 'WorkerLeavesInfoItemDeatils[' + index + '].IsEquipmentIncluded';
        });
        return true;
    } else {
        return false;
    }
});

function WorkerLeavesInfoItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteWorkerLeavesInfoItemDeatils',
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

jQuery(document).delegate('a.add-WorkerLeavesInfoDetails', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_WorkerLeavesInfoDetails tr'),
        size = jQuery('#tbl_posts_WorkerLeavesInfoDetails >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_WorkerLeavesInfoDetails = size - 1;
    element.children()[1].children[0].name = 'WorkerLeavesInfoDetails[' + size_WorkerLeavesInfoDetails + '].WorkerRelationShip';
    element.children()[2].children[0].name = 'WorkerLeavesInfoDetails[' + size_WorkerLeavesInfoDetails + '].WorkerRelationShipName';
    element.children()[3].children[0].name = 'WorkerLeavesInfoDetails[' + size_WorkerLeavesInfoDetails + '].WorkerRelationShipFatherName';
    element.children()[4].children[0].name = 'WorkerLeavesInfoDetails[' + size_WorkerLeavesInfoDetails + '].WorkerRelationShipCityName';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-WorkerLeavesInfoDetails').attr('data-id', size);
    element.appendTo('#tbl_posts_body_WorkerLeavesInfoDetails');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-WorkerLeavesInfoDetails', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { WorkerLeavesInfoDetails(did) }

        $('#tbl_posts_body_WorkerLeavesInfoDetails tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'WorkerLeavesInfoDetails[' + index + '].WorkerRelationShip';
            $(this).children()[2].children[0].name = 'WorkerLeavesInfoDetails[' + index + '].WorkerRelationShipName';
            $(this).children()[3].children[0].name = 'WorkerLeavesInfoDetails[' + index + '].WorkerRelationShipFatherName';
            $(this).children()[4].children[0].name = 'WorkerLeavesInfoDetails[' + index + '].WorkerRelationShipCityName';
        });
        return true;
    } else {
        return false;
    }
});

function WorkerLeavesInfoDetails(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteWorkerLeavesInfoDetails',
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

function FetchCardNumber(val) {
    if (val.length < 10) {

    }
    else {
        var CardNumber = $("#CollectionCode").val();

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


                        if (data.Name != "") {
                            $('#_WorkerName').val(data.Name);
                            $('#_WorkerName').parent().addClass('input--filled');
                        }
                        if (data.Code != "") {
                            $('#_WorkerCode').data("kendoDropDownList").text(data.Code);
                            $('#_WorkerCode').parent().addClass('input--filled');
                        }
                        if (data.DepartmentId != "") {
                            var dep = data.DepartmentId;
                            var dropdownlist = $("#DepartmentId").data("kendoDropDownList");
                            dropdownlist.value(dep);
                        }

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

