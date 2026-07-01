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
        Dateformate = "MM/dd/yyyy";

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    
    $("#_StudentCode ,#_StaffName").kendoDropDownList({
        filter: "contains",
    });
    var $StudentLeavesType = $('input:radio[name=StudentLeavesType]');
    if ($StudentLeavesType.is(':checked') == false) {
        $StudentLeavesType.filter('[value=1]').attr('checked', true);
    }
    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $('.studentleavesdiv').change(function (event) {
        PaymentType = event.target.value;
        if (PaymentType == '1') {
           /* $('input:radio[name=StudentLeavesType]').val('');*/
            $('#CollectionCode').removeClass('disablefield');
            $("#CollectionCode").prop("readonly", false);
            $("#_StudentCode").data("kendoDropDownList").enable(true);

            $('#_StudentName').addClass('disablefield');
            $('#_StudentFatherName').addClass('disablefield');
            $('#_Class').addClass('disablefield');
            $('#_Area').addClass('disablefield');

        }
        else if (PaymentType == '2') {
           /* $('input:radio[name=StudentLeavesType]').val('');*/
            $('#CollectionCode').addClass('disablefield');
            $('#CollectionCode').val('');
            $("#_StudentCode").data("kendoDropDownList").text('---All---');
            $("#CollectionCode").prop("readonly", true);
            $("#_StudentCode").data("kendoDropDownList").enable(false);

            $('#_StudentName').removeClass('disablefield');
            $('#_StudentFatherName').removeClass('disablefield');
            $('#_Class').removeClass('disablefield');
            $('#_Area').removeClass('disablefield');
        }
    });
    jQuery('#Mobile').mask('9999-9999999');
    if (CheckView == 'Edit') {
        EditFormCheck()
        GetAllStudentsByCode($("#_StudentCode").val());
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
            interval: 15

        });
        $(".datepicker").parent().addClass('input--filled');
    }
    $('#StaffName').val('کر بلا ئی صاحب');
    $('#StaffName').parent().addClass('input--filled');
    BindValidation();
})


function EditFormCheck() {
    
    if (CheckView == 'Edit') {

        if (StudentLeavesTypes_ == 'ForStudent') {
            $('input:radio[name=StudentLeavesType]').filter('[value=1]').attr('checked', true);
            $('#StudentLeavesTypes').val("1");
            $('#CollectionCode').removeClass('disablefield');
            $("#CollectionCode").prop("readonly", false);
            $("#_StudentCode").data("kendoDropDownList").enable(true);

            $('#_StudentName').addClass('disablefield');
            $('#_StudentFatherName').addClass('disablefield');
            $('#_Class').addClass('disablefield');
            $('#_Area').addClass('disablefield');

        }
        else if (StudentLeavesTypes_ == 'ForAdmission') {
            $('input:radio[name=StudentLeavesType]').filter('[value=2]').attr('checked', true);
            $('#StudentLeavesTypes').val("2");
            $('#CollectionCode').addClass('disablefield');
            $('#CollectionCode').val('');
            $("#_StudentCode").data("kendoDropDownList").text('---All---');
            $("#CollectionCode").prop("readonly", true);
            $("#_StudentCode").data("kendoDropDownList").enable(false);

            $('#_StudentName').removeClass('disablefield');
            $('#_StudentFatherName').removeClass('disablefield');
            $('#_Class').removeClass('disablefield');
            $('#_Area').removeClass('disablefield');
        }


    }

}

function SaveStudentLeaves() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'StudentLeavesSaveAddEdit',
            data: $("form#frmSaveStudentLeaves").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result > 1 && CheckView == "") {
                    $('#CustomStudentLeavesAlert').find('#divAlertMessage').html(AddMsg);
                    $('#CustomStudentLeavesAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomStudentLeavesAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 1 && CheckView == 'Edit') {
                    $('#CustomStudentLeavesAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomStudentLeavesAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomStudentLeavesAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/StudentInfo/StudentLeavesList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStudentLeavesCounts",
        dataType: "json",
        success: function (response) {
            $('#StudentLeavesCode').val(response);
            $('#StudentLeavesCode').parent().addClass('input--filled');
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

    window.location.href = "/StudentInfo/StudentLeavesAddEdit?id=" + e
}

function GetAllStudentsByCode(val) {

    var _StudentCode = $("#_StudentCode").val();
    var _GenderType =  '1'
    if (_StudentCode != "" && _StudentCode != null)
    {
        $.ajax({

                    type: "GET",
                    url: "GetAllStudentsByCode",
                    data: { StudentCode: _StudentCode, GenderType: _GenderType },
                    dataType: "json",
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    success: function (data) {
                        if (data != null) {
                            $('#_StudentName').val(data[0].Name);
                            $('#_StudentName').parent().addClass('input--filled');

                            $('#_StudentFatherName').val(data[0].FatherName);
                            $('#_StudentFatherName').parent().addClass('input--filled');

                            $('#_Class').val(data[0].Class);
                            $('#_Class').parent().addClass('input--filled');

                            $('#_Area').val(data[0].CurrentAddress);
                            $('#_Area').parent().addClass('input--filled');

                            $('#CollectionCode').val(data[0].CardNumber);
                            $('#CollectionCode').parent().addClass('input--filled');

                            $("#DateLeaveFrom").focus(function () {
                                $("#DateLeaveFrom").data("kendoDateTimePicker").open();

                            });
                            $('#DateLeaveFrom').focus();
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

jQuery(document).delegate('a.add-StudentLeavesInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StudentLeavesInfoItemDeatils tr'),
        size = jQuery('#tbl_posts_StudentLeavesInfoItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_StudentLeavesInfoItemDeatils = size - 1;
    element.children()[1].children[0].name = 'StudentLeavesInfoItemDeatils[' + size_StudentLeavesInfoItemDeatils + '].StudentLeavesItemName';
    element.children()[2].children[0].name = 'StudentLeavesInfoItemDeatils[' + size_StudentLeavesInfoItemDeatils + '].StudentLeavesQuantity';
    element.children()[3].children[0].name = 'StudentLeavesInfoItemDeatils[' + size_StudentLeavesInfoItemDeatils + '].IsGoodTrust';
    element.children()[4].children[0].name = 'StudentLeavesInfoItemDeatils[' + size_StudentLeavesInfoItemDeatils + '].IsEquipmentIncluded';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.find('#IsGoodTrust').attr('checked', false);
    element.find('#IsEquipmentIncluded').attr('checked', false);
    element.attr('id', 'rec2-' + size);
    element.find('.delete-StudentLeavesInfoItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StudentLeavesInfoItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-StudentLeavesInfoItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StudentLeavesInfoItemDeatils(did) }

        $('#tbl_posts_body_StudentLeavesInfoItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'StudentLeavesInfoItemDeatils[' + index + '].StudentLeavesItemName';
            $(this).children()[2].children[0].name = 'StudentLeavesInfoItemDeatils[' + index + '].StudentLeavesQuantity';
            $(this).children()[3].children[0].name = 'StudentLeavesInfoItemDeatils[' + index + '].IsGoodTrust';
            $(this).children()[4].children[0].name = 'StudentLeavesInfoItemDeatils[' + index + '].IsEquipmentIncluded';
        });
        return true;
    } else {
        return false;
    }
});

function StudentLeavesInfoItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStdLeavesInfoItemDeatils',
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

jQuery(document).delegate('a.add-StudentLeavesInfoDetails', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StudentLeavesInfoDetails tr'),
        size = jQuery('#tbl_posts_StudentLeavesInfoDetails >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_StudentLeavesInfoDetails = size - 1;
    element.children()[1].children[0].name = 'StudentLeavesInfoDetails[' + size_StudentLeavesInfoDetails + '].StudentRelationShip';
    element.children()[2].children[0].name = 'StudentLeavesInfoDetails[' + size_StudentLeavesInfoDetails + '].StudentRelationShipName';
    element.children()[3].children[0].name = 'StudentLeavesInfoDetails[' + size_StudentLeavesInfoDetails + '].StudentRelationShipFatherName';
    element.children()[4].children[0].name = 'StudentLeavesInfoDetails[' + size_StudentLeavesInfoDetails + '].StudentRelationShipCityName';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
    element.children()[3].children[0].value = '';
    element.children()[4].children[0].value = '';
    element.attr('id', 'rec2-' + size);
    element.find('.delete-StudentLeavesInfoDetails').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StudentLeavesInfoDetails');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-StudentLeavesInfoDetails', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#rec2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StudentLeavesInfoDetails(did) }

        $('#tbl_posts_body_StudentLeavesInfoDetails tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'StudentLeavesInfoDetails[' + index + '].StudentRelationShip';
            $(this).children()[2].children[0].name = 'StudentLeavesInfoDetails[' + index + '].StudentRelationShipName';
            $(this).children()[3].children[0].name = 'StudentLeavesInfoDetails[' + index + '].StudentRelationShipFatherName';
            $(this).children()[4].children[0].name = 'StudentLeavesInfoDetails[' + index + '].StudentRelationShipCityName';
        });
        return true;
    } else {
        return false;
    }
});

function StudentLeavesInfoDetails(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStdLeavesInfoDetails',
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

function FetchByPOS(val) {
    if (val.length < 10) {
       
        $('#_StudentCode').val('');
        $('#_StudentName').val('');
        $('#_Class').val('');
    }
    else {
        var CollectionCode = $("#CollectionCode").val();
        if (CollectionCode != "") {
            //$("#_StudentCode").removeClass("disablefield");
            //$("#_StudentName").removeClass("disablefield");
            //$("#_Class").removeClass("disablefield");

            $.ajax({
                type: "GET",
                url: "FetchByPOS",
                data: { Number: CollectionCode },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.AccountTitle != null) {    

                        $('#_StudentCode').data("kendoDropDownList").text(data.FeeCollections.StudCode);
                        $('#_StudentCode').parent().addClass('input--filled');

                        $('#_StudentName').val(data.FeeCollections.StudName);
                        $('#_StudentName').parent().addClass('input--filled');

                        $('#_Class').val(data.FeeCollections.StudClass);
                        $('#_Class').parent().addClass('input--filled');

                        $('#_StudentFatherName').val(data.FatherName);
                        $('#_StudentFatherName').parent().addClass('input--filled');

                        $('#_Area').val(data.CurrentAddress);
                        $('#_Area').parent().addClass('input--filled');

                        //
                        $("#DateLeaveFrom").focus(function () {
                            $("#DateLeaveFrom").data("kendoDateTimePicker").open();
                          
                        });
                        $('#DateLeaveFrom').focus();
                        //if ($('#_StudentCode').val() != "") {
                        //    $("#_StudentCode").addClass("disablefield");
                        //    $("#_StudentName").addClass("disablefield");
                        //    $("#_Class").addClass("disablefield");
                        //}
                    }

                    else {
                        HidePreLoader();
                        $("#_StudentCode").data("kendoDropDownList").text('---All---');
                        $('#_StudentName').val('');
                        $('#_Class').val('');
                        $('#_StudentFatherName').val('');
                        $('#_Area').val('');
                        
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
            $('#CustomFeeCollectionAlert').find('#divAlertMessage').html("SelectType");
            $('#CustomFeeCollectionAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
            $('#CustomFeeCollectionAlert').find('#btnOk').attr('onclick', 'HideModelCustomCashDepositAlert()');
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

document.getElementById("CollectionCode").tabIndex = 1;
document.getElementById("_StudentCode").tabIndex = 2;
document.getElementById("_StudentName").tabIndex = 3;
document.getElementById("_StudentFatherName").tabIndex = 4;
document.getElementById("_Class").tabIndex = 5;
document.getElementById("_Area").tabIndex = 6;
document.getElementById("DateLeaveFrom").tabIndex = 7;
document.getElementById("DateLeaveTo").tabIndex = 8;
document.getElementById("ReturnDate").tabIndex = 9;
document.getElementById("DepartureDate").tabIndex = 10;
document.getElementById("StaffName").tabIndex = 11;
document.getElementById("Remarks").tabIndex = 12;

