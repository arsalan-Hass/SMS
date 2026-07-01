var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var _Date = "";
var _DateFormat = "";
var Dateformate = "";


$(document).ready(function () {
    
    var RolesBound = $.Deferred();
    if (Culture == "Urdu")
        Dateformate = "dd/MM/yyyy";
    else
        Dateformate = "MM/dd/yyyy"

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    if (CheckView == 'Edit') {
        GetAllStudentsByNames(StudName);
        //StudName = $("#_StudentName").val();
       
        $('#CurrentStatus').attr("disabled", "disabled");
        $('#CurrentStatus').trigger('change');

        $(".datepicker").kendoDatePicker({
            format: Dateformate

        });

        $(".datepicker1").kendoDatePicker({
            format: Dateformate

        });
        $(".datepicker1").parent().addClass('input--filled');
    }
    else
    {
        GetCode();
        $(".datepicker").kendoDatePicker({

        format: Dateformate,
        value: new Date()

    });
        $(".datepicker").parent().addClass('input--filled');

        $(".datepicker1").kendoDatePicker({

            format: Dateformate           
        });
        $(".datepicker1").parent().addClass('input--filled');
    }
    $("#_StudentName ,#_StaffName ,#CurrentStatus , #RecoveryEntryType").kendoDropDownList({
        filter: "contains",
    });
   
    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    jQuery('#CashSenderMobileNo').mask('9999-9999999');
    BindValidation();
})

function SaveStudentFundDeposit() {
    if (validateData()) {
        window.onbeforeunload = null;
        var formData = new FormData(document.getElementById("frmSaveStudentFundDeposit"));
        $.ajax({
            type: "POST",
            url: 'StudentFundDepositSaveAddEdit',
            data: formData,
            processData: false,  // Important! Prevent jQuery from automatically processing the data
            contentType: false,  // Important! Set content type to false as FormData will handle it
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result > 0 && CheckView == 'Add') {
                    $('#CustomStudentFundDepositAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomStudentFundDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomStudentFundDepositAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
                }
                else if (data.result > 0 && CheckView == 'Edit') {
                    $('#CustomStudentFundDepositAlert').find('#divAlertMessage').html(UpdateMsg);
                    $('#CustomStudentFundDepositAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                    $('#CustomStudentFundDepositAlert').find('#btnOk').attr('onclick', 'RedirectToList()');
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
    window.location.href = '/StudentInfo/StudentFundDepositList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetStudentFundDepositCounts",
        dataType: "json",
        success: function (response) {
            $('#StudentFundDepositCode').val(response);
            $('#StudentFundDepositCode').parent().addClass('input--filled');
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

    window.location.href = "/StudentInfo/StudentFundDepositAddEdit?id=" + e
}

function GetAllStudentsByNames(_StudentCode) {
    debugger;
    if (_StudentCode) {
        $("#_StudentCode").val(_StudentCode);

        if (_StudentCode === '' || _StudentCode === null) {
            var dropdown = $('#_StudentName').data('kendoDropDownList');
            if (dropdown) {
                _StudentCode = dropdown.value(); // Correct method for Kendo dropdown
            }
        }
        var _GenderType = '1';
        if (_StudentCode != "") {
            $.ajax({

                type: "GET",
                url: "GetAllStudentsByName",
                data: { StudentCode: _StudentCode, GenderType: _GenderType },
                dataType: "json",
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data != null) {
                        //var e = document.getElementById("_StudentName");
                        //var value = e.value;
                        //if (value == '' || value == null) {
                        //    $('#_StudentName').data('kendoDropDownList').text();
                        //}
                        //else {
                        //    $('#_StudentName').data('kendoDropDownList').text(value);
                        //}
                        var dropdown = $("#_StudentName").data("kendoDropDownList");
                        if (dropdown) {
                            dropdown.value(data[0].StdCode); // ✅ Correct student code set karega
                            dropdown.text(data[0].Name); // ✅ Student ka naam show karega

                            $("#_StudentName").parent().addClass("input--filled"); // ✅ Styling update karega

                            // ⏳ Wait for UI rendering before applying focus
                            setTimeout(function () {
                                if (CheckView == 'Edit') {
                                    var dropdown = $("#_StudentName").data("kendoDropDownList");
                                    if (!dropdown) {
                                        console.error("Dropdown not found!");
                                        return;
                                    }

                                    dropdown.value(data[0].StdCode); // Set new value
                                    dropdown.trigger("change"); // Trigger change event to refresh UI
                                    dropdown.open(); // Explicitly open the dropdown


                                    setTimeout(function () {
                                        dropdown.close();
                                    }, 100);
                                }
                                }, 500);// Ensure Kendo UI has rendered // ⏳ 500ms delay to allow Kendo rendering
                        }
                    

                        $('#_StudentCode').val(data[0].StdCode);
                        $('#_StudentCode').parent().addClass('input--filled');

                        $('#_StudentFatherName').val(data[0].FatherName);
                        $('#_StudentFatherName').parent().addClass('input--filled');

                        $('#_Class').val(data[0].Class);
                        $('#_Class').parent().addClass('input--filled');

                        $('#_Area').val(data[0].CurrentAddress);
                        $('#_Area').parent().addClass('input--filled');

                        $('#_ContactNo1').val(data[0].HomePhone);
                        $('#_ContactNo1').parent().addClass('input--filled');

                        $('#_ContactNo2').val(data[0].EmergencyPhone);
                        $('#_ContactNo2').parent().addClass('input--filled');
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

jQuery(document).delegate('a.add-StudentFundDepositItemDeatils', 'click', function (e) {
    e.preventDefault();
    var content = jQuery('#sample_table_StudentFundDepositItemDeatils tr'),
        size = jQuery('#tbl_posts_StudentFundDepositItemDeatils >tbody >tr').length + 1,
        element = null,
        element = content.clone(true, true);
    var size_StudentFundDepositItemDeatils = size - 1;
    element.children()[1].children[0].name = 'StudentFundDepositItemDeatils[' + size_StudentFundDepositItemDeatils + '].StudentFundDepositItemName';
    element.children()[2].children[0].name = 'StudentFundDepositItemDeatils[' + size_StudentFundDepositItemDeatils + '].WhereToSafeURL';
    element.children()[1].children[0].value = '';
    element.children()[2].children[0].value = '';
   
    element.attr('id', 'recGI2-' + size);
    element.find('.delete-StudentFundDepositItemDeatils').attr('data-id', size);
    element.appendTo('#tbl_posts_body_StudentFundDepositItemDeatils');
    element.find('.sn2').html(size);
});

jQuery(document).delegate('a.delete-StudentFundDepositItemDeatils', 'click', function (e) {
    e.preventDefault();
    var didConfirm = confirm(ItemDeleteMsg);
    if (didConfirm == true) {
        var id = jQuery(this).attr('data-id');
        var targetDiv = jQuery(this).attr('targetDiv');
        jQuery('#recGI2-' + id).remove();
        var did = $(this).attr('id');
        if (did != "0" && did != "") { StudentFundDepositItemDeatils(did) }

        $('#tbl_posts_body_StudentFundDepositItemDeatils tr').each(function (index) {
            $(this).find('span.sn2').html(index + 1);
            $(this).children()[1].children[0].name = 'StudentFundDepositItemDeatils[' + index + '].StudentFundDepositItemName';
            $(this).children()[2].children[0].name = 'StudentFundDepositItemDeatils[' + index + '].StudentFundDepositWherSafeURL';
        });
        return true;
    } else {
        return false;
    }
});

function StudentFundDepositItemDeatils(id) {
    $.ajax({
        type: "POST",
        url: 'DeleteStudentFundDepositItemDeatils',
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
