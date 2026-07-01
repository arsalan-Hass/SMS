$(document).ready(function () {
    
    BindValidation();
    $(".kendo-dropdown-custom").kendoDropDownList({
        filter: "contains",

    });
    
    GetCode();
    $('#QuantityReturn').keypress(function (event) {
        return isNumber(event, this)
    });
});
function isNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (

      (charCode != 46 || $(element).val().indexOf('.') != -1) && // “.” CHECK DOT, AND ONLY ONE.
      (charCode < 48 || charCode > 57))
        return false;

    return true;
}
function SaveReturnItem() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveIssuanceReturn',
            data: $("form#frmSaveReturnItem").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {

                if (data == true) {
                    $('#CustomAlert').find('#divAlertMessage').html(ItemReturnedMsg);
                    $('#CustomAlert').modal({ backdrop: 'static', keyboard: false }, 'show')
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
function Reload() {   
    $("#CustomAlert").modal("hide")
    window.location.href = '/IssuanceItem/IssuanceReturn';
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

                $("#ReturnedBy").kendoDropDownList({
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
function GetCode() {
      $.ajax({
        type: "GET",
        url: "GetIssuanceReturnItemCount",
        dataType: "json",
        success: function (response) {
            
            $('#IssuanceReturnNumber').val(response);
            $('#IssuanceReturnNumber').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function GetDepartmentReturnPerson(obj) {
    
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetDepartmentReturnPerson",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $('#Department').data("kendoDropDownList").select(response[0].DepartmentID);
                $('#ReturnedBy').data("kendoDropDownList").text(response[0].IssuedTo);
                $('#QuantityReturn').val(response[0].Quantity);
                $('#QuantityReturn').parent().addClass('input--filled');
               
               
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

function GetItemAndDepartment(obj) {

    $('#ddItem').val("").data("kendoDropDownList").text("---Select---")
    $('#ddItem').val('').parent().removeClass('input--filled');

    $('#Department').val("").data("kendoDropDownList").text("---Select---")
    $('#Department').val('').parent().removeClass('input--filled');

    $('#ReturnedBy').val("").data("kendoDropDownList").text("---Select---")
    $('#ReturnedBy').val('').parent().removeClass('input--filled');
    if (obj.value != "") {
        var IssuanceNumber = $('#ddIssuanceCode').data("kendoDropDownList").text();
        $.ajax({
            type: "GET",
            url: "GetItemAndDepartment",
            data: { IssuanceNumber: IssuanceNumber },
            dataType: "json",
            success: function (response) {
                if (response != null) {
                    $('#ddItem').data("kendoDropDownList").value(response[0].ItemID);
                    $('#ddItem').parent().addClass('input--filled');

                    $('#Department').data("kendoDropDownList").value(response[0].DepartmentID);
                    $('#Department').parent().addClass('input--filled');

                    $('#ReturnedBy').data("kendoDropDownList").value(response[0].IssuedToId);
                    $('#ReturnedBy').parent().addClass('input--filled');

                    

                    $('#QuantityReturn').val(response[0].Quantity);
                    $('#QuantityReturn').parent().addClass('input--filled');

                 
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
