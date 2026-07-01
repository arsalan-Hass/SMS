var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    var RolesBound = $.Deferred();
    if (CheckView != 'Edit')
        GetCode();

    //$("#Title").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    BindValidation();
})


function SaveUnit() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveUnit").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomUnitAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomUnitAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomUnitAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomUnitAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetUnitCount",
        dataType: "json",
        success: function (response) {
            $('#UnitCode').val(response);
            $('#UnitCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}
function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function RedirectToList() {
    window.location.href = '/Unit/UnitList';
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
        $('#btnConfirmNo').click(function() {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
      RedirectToList();
}

// Grid State




function GridStateonComplete(CurrentState, Page, Sort) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllItems',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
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
        pageSize: 15,
        filter: GridState.dataSource.filter,
        page: Page,
        sort: Sort
    });
    $("#DivListItems").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#ItemListTemplate").html()),
        dataBound: function () {
            ContextMenuStop('DivListItems'),
            ListingHeaderSet("#DivListItems")
        },
        sort: function (e) {
            setTimeout(function () {
                ContextMenuStop('DivListItems')
                saveFilterState()
            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                ContextMenuStop('DivListItems')
                saveFilterState()
            }, 10)

        },
        columns: [
          {
              field: "ItemCode",
              title: "Item Code",
              width: 80
          },
          {
              field: "ItemName_en" + "ItemName_ur",
              title: "Item Name",
              width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "CreatedBy",
              title: "Created By",
              width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "CreatedDate",
              title: "Created Date",
              width: 80
          },
          {
              field: "ModifiedBy",
              title: "Modified By",
              width: 120, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "ModifiedDate",
              title: "Modified Date",
              width: 80
          },
          {

              title: " ",
              width: 90

          }
        ],

    });





}