var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    var RolesBound = $.Deferred();

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    $('#ContactNumber1').mask('(999) 99999999');
    $('#ContactNumber2').mask('(9999) 9999999');
    if (CheckView != 'Edit')
        GetCode();
    BindValidation();
    //$("#CompanyName, #ContactPerson").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)  ) return false;
    //});
 
})

function SaveUserSubmit() {

    var array = [];

    $('[data-save="true"]').each(function (index, row) {

        if ($(this)[0].id != '') {

            array.push({ ID: $(this)[0].id, privledge: $(this)[0].innerText })
        }

    });


    var newpar = JSON.stringify(array);

    if (array.length > 0) {

        $.ajax({
            type: "GET",
            url: 'SaveAddEdit',
            data: $("form#frmSaveUser").serialize() + "&List=" + newpar,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                _flagFormChanged = false;
                if (data) {

                    if (userid__ != 0) {
                        $('#CustomAlertUserAdd').modal({ backdrop: 'static', keyboard: false }, 'show')
                        $('#CustomAlertUserAdd').find('#btnStay').attr('onclick', 'UserStay("' + data + '");');
                        $('#divAlertMessage').html('User has been updated successfully')

                    } else {
                        $('#CustomAlertUserAdd').modal({ backdrop: 'static', keyboard: false }, 'show')
                        $('#CustomAlertUserAdd').find('#btnStay').attr('onclick', 'UserStay("' + data + '");');
                        $('#divAlertMessage').html('User has been added successfully')
                    }

                } else {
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
    } else {
        ShowAlert('Please give atleast one access.');
    }




}

function SaveItem() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveSupplier").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomSupplierAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomSupplierAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomSupplierAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomSupplierAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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
    window.location.href = '/Supplier/Supplierlist';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetSupplierCount",
        dataType: "json",
        success: function (response) {
            $('#SupplierCode').val(response);
            $('#SupplierCode').parent().addClass('input--filled');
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