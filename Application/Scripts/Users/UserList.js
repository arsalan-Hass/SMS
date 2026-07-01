var filterapplied = false;
var _PageLoadCheck = true;
var _pageforGridSet = 0;
var _sortforGridSet = null;
$(document).ready(function () {
    
    GetSavedSearch("Users");
    $("#searchbox").on("input", function (e) {

        var lengthcheck = $('#searchbox').val();

        if (lengthcheck.length > 1) {

            $("#searchresult_filter").hide();
            $("#search_autofill").show();

            $.ajax({
                type: 'GET',
                url: 'GetSearchResult',
                data: $("#UserFilter").serialize() + '&CurrentSearch=' + lengthcheck,
                success: function (data) {
                    if (data.length == 0) {
                        $('#NoRecordsFound').show();
                        $('#txtSearch-list').hide();
                    } else {
                        $('#NoRecordsFound').hide();
                        $('#txtSearch-list').show();
                        $("#txtSearch-list").kendoGrid({
                            dataSource: data,
                            height: 400,
                            rowTemplate: kendo.template($("#UserAutoCompleteTemplate").html()),
                            dataBound: function () {
                                ShowSearchResult();
                            },
                            columns: [
                                {
                                    field: "Name",
                                    title: "Name",
                                    width: 260
                                },
                                {
                                    field: "Email",
                                    title: "Email",
                                    hidden: true,
                                    width: 260
                                },
                                {
                                    field: "UserLoginID",
                                    title: "UserLoginID",
                                    hidden: true,
                                    width: 260
                                },
                                {
                                    field: "Status",
                                    title: "Name",
                                    width: 260
                                },
                                {
                                    field: "UserID",
                                    title: "UserID",
                                    hidden: true,
                                    width: 260
                                }

                            ],
                            scrollable: {
                                endless: true
                            },
                        });
                    }




                },

            })
           
        }

        else {
            $("#searchresult_filter").show();
            $("#search_autofill").hide();
        }

    });
 

    $("#searchbox").focusin(function () {

        $("#searchresult_filter").show();
    });
   // $('#txtSearch-list .k-grid-header').hide();
    //EntireRowClickable();
    
    var RolesBound = $.Deferred();



    $("#Roles").kendoDropDownList({
        
        filter: true,
        dataTextField: "Role",
        dataValueField: "Id",
        optionLabel: "All",
        dataSource: {
            transport: {
                read: {
                    dataType: "json",
                    url: "GetSearchDropDownData",
                    data: { ddl: 'Role' }
                }
            }
        },
        dataBound: function () {
            RolesBound.resolve();
        }
    });

    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    


})
function ShowSearchResult() {
    setTimeout(function () {
        $('#txtSearch-list .k-grid-header').hide();
        $('.rowauto').each(function (index, row) {

            $(row).children().first().children('span').each(function (index2, row2) {
                var d = $(row2).text().trim().toLowerCase();
                var value = $('#searchbox').val().trim().toLowerCase();

                if (d.indexOf(value) >= 0) {

                    $(row2).css('display', 'inherit');

                    $(row2).html(formatValue(d, value));

                    return false;
                }

            })

        })

    }, 100);
}
function LoadUsers() {
    if (setFilterState() && _PageLoadCheck) {
        var dataSource = new kendo.data.DataSource({
            transport: {
                read: {
                    async: true,
                    type: 'GET',
                    url: 'GetAllUsers',
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    complete: function () {
                        HidePreLoader();
                       // EntireRowClickable(); //UnComment for consolidated search

                        if ($('#DivListUsers .k-grid-content table tr').length == 0)
                            $('#DivListUsers .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                        CreatedDate: { type: "date" },
                        lastLogin: { type: "date" }     //Comment for consolidated search
                    }
                }
            },
            serverFiltering: false,
            pageSize: 15,
            // filter: FilterForDataSource(),           //UnComment for consolidated search
            page: _pageforGridSet,
            sort: _sortforGridSet
        });
        _PageLoadCheck = false;
    }
    else {
        var dataSource = new kendo.data.DataSource({
            transport: {
                read: {
                    async: true,
                    type: 'GET',
                    url: 'GetAllUsers',
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    beforeSend: function () {
                        ShowPreLoader();
                    },
                    complete: function () {
                        HidePreLoader();
                        //EntireRowClickable();  //UnComment for consolidated search

                        if ($('#DivListUsers .k-grid-content table tr').length == 0)
                            $('#DivListUsers .k-grid-content table').html('<td colspan="5" style="background-color:white; text-align: center">' + NoRecordFound + '</td>');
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
                        CreatedDate: { type: "date" },
                        lastLogin: { type: "date" }     //Comment for consolidated search
                    }
                }
            },
            serverFiltering: false,
            pageSize: 15
        });
    }
    

    $("#DivListUsers").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#UserListTemplate").html()),
        dataBound:function () {
            // ContextMenuStop('DivListUsers'),     //UnComment for consolidated search
            //ListingHeaderSet("#DivListUsers")     //UnComment for consolidated search
        },
        sort: function (e) {
            setTimeout(function () {
                // ContextMenuStop('DivListUsers')  //UnComment for consolidated search
                //saveFilterState()                 //UnComment for consolidated search

            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                //ContextMenuStop('DivListUsers')  //UnComment for consolidated search
                //saveFilterState()                //UnComment for consolidated search
            }, 10)

        },
        filterable: { mode: "row" },
        columns: [
          {
              field: "Status",
              title: status,
              width: 80,
              filterable: {
                  cell: {
                      delay: 10,
                      showOperators: false,
                      operators: {
                          string: {
                              contains: "Contains",
                              eq: "Is equal to",
                              special: "Contains special characters",
                          }
                      },
                      template: function (e) {
                          e.element.addClass("k-textbox")
                      }
                  }
              }
          },
          {
              field: "Fullname",
              title: FullName,
              width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
              filterable: {
                      cell: {
                              delay: 10,
                              showOperators: false,
                              operator: "contains",
                  template: function (e) {
                      e.element.addClass("k-textbox")
              }
          }
                }
          }, 
          {
              field: "IsMaster",
              title: "IsMaster",
              hidden: true,
                filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains"
                    },
                    template: function (e) {
                        e.element.addClass("k-textbox")
                    }
                }
          },
          {
              field: "UserLoginID",
              title: UserName,
              width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
              filterable: {
                  cell: {
                      delay: 10,
                      showOperators: false,
                      operator: "contains",
                      template: function (e) {
                          e.element.addClass("k-textbox")
                      }
                  },
                  
              }
          },
          {
              field: "RoleName",
              title: Role,
              width: 75,
             filterable: {
                    cell: {
                        delay: 10,
                        showOperators: false,
                        operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
                    }
                }
          },
          {
              field: "Email",
              title: Email,
              width: 110, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" },
              filterable: {
                        cell: {
                            delay: 10,
                            showOperators: false,
                                operator: "contains",
                        template: function (e) {
                            e.element.addClass("k-textbox")
                        }
          }
        }
          },
          {
              field: "lastLogin",
              title: LastLogin,
              width: 80,
              
               filterable: {
                   cell: {
                       delay: 10,
                       showOperators: false,
                   },
                   template: function (e) {
                       e.element.addClass("k-textbox")
                   },
                   operators: {
                       string: {
                           eq: "Equal to",

                       }
                   }
               }
          },
          {

              title: " ",
              width: 80

          }
        ],

    });

  
}
$(document).mouseup(function (e) {
    var container = $("#searchresult_filter,#searchbox");
    var container2 = $(".k-animation-container").children();

    if ((!container.is(e.target) && container.has(e.target).length === 0) && (!container2.is(e.target) && container2.has(e.target).length === 0)) {
        $("#searchresult_filter").hide();
        $("#search_autofill").hide();
    }
});
function formatValue(itemText, text) {

    var textMatcher = new RegExp(text, "ig");

    return itemText.replace(textMatcher, function (match) {
        return "<b>" + match + "</b>";
    });
}
function SaveSearch(keyword) {
    if (keyword) {
        ShowPreLoader();
        $.ajax({
            type: "GET",
            url: '/Base/SaveSearch',
            data: { KeyWord: keyword, Entity: "Users" },
            success: function (data) {
                $("<div class='searchrowmargin'><a href='javascript:void(0)' onclick='filterPast(this)'>" + keyword + "</a></div>").insertAfter($("#past_search"));
                if ($(".past-search-container div").length > 6) {
                    $(".past-search-container div").last().remove();
                }
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }
        });
        HidePreLoader();
    }
}
function GetSavedSearch(entity) {

    $.ajax({
        type: "GET",
        url: '/Base/GetSavedSearches',
        data: { Entity: entity },
        success: function (data) {
            if (data) {
                var searchList = "";
                for (var i = 0; i < data.length; i++) {
                    searchList += "<div class='searchrowmargin'><a href='javascript:void(0)' onclick='filterPast(this)'>" + data[i].Keyword + "</a></div>";
                }
            } else {

            }
            //$("#past_search").nextAll().remove(".searchrowmargin");
            $(searchList).insertAfter($("#past_search"));

        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}
function RecordsCheck() {

    var grid = $("#DivListUsers").data("kendoGrid");
    var dataSource = grid.dataSource;
    var recordsOnCurrentView = dataSource.view().length;
    var totalRecords = dataSource.total();
    if (totalRecords == 0) {
        $('#DivListUsers').hide();
        $('#NoResultonFilter').show();
    }
    else {
        $('#DivListUsers').show();
        $('#NoResultonFilter').hide();
    }
}
function AutoFillClick(Element) {

    var searchboxvalue = $('#searchbox').val();
    SaveSearch(searchboxvalue);
    window.open('/User/AddEdit/' + $(Element).attr('row-data'))
}
function UserClickEvent(e) {
    var UserId = $(e).parent().find('.clsUserID').val();
    var ModuleID = $(e).attr('data-ItemId');
    if (ModuleID == '2') {
        window.open("/User/AddEdit?id="+UserId+"&Type=" + false)
    }
    else {
        window.open("/User/AddEdit?id="+UserId +"&Type=" + true)
    }
}
function RedirectToList() {
window.open("/User/UserList")
}

// Actions
function SearchEnter(pastsearchcheck) {
    var d = $("#UserFilter").serialize();
    var filter = [];
    var Role;

    var searchboxvalue = $('#searchbox').val();

    filter.push({ field: "Fullname", operator: "contains", value: searchboxvalue },
                { field: "UserLoginID", operator: "contains", value: searchboxvalue },
                { field: "Email", operator: "contains", value: searchboxvalue }
                )
    $("#searchbox").blur();

    $(".searchresult").hide();
    if (filterapplied == false) {
        $("#DivListUsers").data("kendoGrid").dataSource.filter({
            logic: "or",
            filters: filter
        });
    }
    else {
        var Filter3 = []
        if ($("#Roles").val() != null && $("#Roles").val() !== "All" && $("#Roles").val() != "") {
            Role = $("#Roles").data('kendoDropDownList').text();
        }
        if (Role == null) {
            Role = "";
        }

        Filter3.push({ field: "RoleName", operator: "contains", value: Role })
        var Filter2 = []
        $("input[name='filtercheck']").each(function (index, row) {
            if ($(row).is(":checked")) {
                Filter2.push({ field: "Status", operator: "eq", value: $(row).attr('id') })
                if ($(row).attr('id') == 'Active') {
                    $('#ActiveStatusFilter').val('true');

                }
                else if ($(row).attr('id') == 'Inactive') {
                    $('#InactiveStatusFilter').val('true');
                }
            }
        })
        if (Filter2.length == 0) {

            Filter2.push({ field: "Status", operator: "contains", value: '' })
        }
        Filter3.push({ logic: "or", filters: Filter2 },
                      { logic: "or", filters: filter })
        $("#DivListUsers").data("kendoGrid").dataSource.filter({
            logic: "and",
            filters: Filter3
        });


    }
    //RecordsCheck();
    if (pastsearchcheck == 0) {
        SaveSearch(searchboxvalue);
    }


    $('#Searchtext').val(searchboxvalue);

    saveFilterState()
  
}
function ActionButtons(actions) {
    
    var array = [];
    var _IsMaster = true;
    $('table tr').each(function (index, row) {

        if ($(row).find('.clsAction').is(":checked")) {
            if ($(row).attr('data-master') == 1) {
                _IsMaster = false;
            }
            else {
                array.push({ ID: $(row).find('.clsUserID').val() })
            }

        }
    });

    if (array.length > 0 && _IsMaster) {

        if (actions == "Change Status") {
            $('#StatusModal').find('#divAlertMessage').html(UserChangestatus);
            //$('#StatusModal').find('#btnYes').html('Yes, ' + actions + '');
            $('#StatusModal').modal('show');

            $('#StatusModal').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }
        else if (actions == "Delete") {
            $('#StatusModal').find('#divAlertMessage').html(UserDeleteConfirm);
            $('#StatusModal').find('#btnYes').html(YesTitle);
            $('#StatusModal').find('#btnNo').html(NoTitle);
            $('#StatusModal').modal('show');

            $('#StatusModal').find('#btnYes').attr('onclick', 'btnYes_callback("' + actions + '");');
        }

    } else if (!_IsMaster) {
        $('#AlertMessgeModal').modal('show');
        $('#AlertMessgeModal').find('#divAlertMessage').html("You cannot perform any actions on windrose admin");
    }

    else {
        $('#AlertMessgeModal').modal('show');
        $('#AlertMessgeModal').find('#divAlertMessage').html(OneUser);
    }
}
function btnYes_callback(actions) {

    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsUserID').val() })
        }
    });

    if (array.length > 0) {

        var newpar = JSON.stringify(array);

        if (array.length > 0) {

            $.ajax({
                type: "GET",
                url: 'UserStatus',
                data: { lst: newpar, type: actions },
                success: function (data) {
                    if (data == "true") {
                        
                        $('#AlertMessgeModal').modal('show');

                        if (actions == 'send credentials') {
                            $('#AlertMessgeModal').find('#divAlertMessage').html(UserEmail);
                        }
                        else if (actions = 'Change Status') {
                            $('#AlertMessgeModal').find('#divAlertMessage').html(UserStatusUpdateMsg);
                        }
                        else if (actions = 'Delete') {
                            $('#AlertMessgeModal').find('#divAlertMessage').html(UserDelete);
                        }
                        $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

                    } else {
                        $('#AlertMessgeModal').modal('show');
                        $('#AlertMessgeModal').find('#divAlertMessage').html(data);
                        HidePreLoader();
                    }

                },
                error: function (xhr, status, error) {
                    HidePreLoader();
                    var err = eval("(" + xhr.responseText + ")");
                    console.log(err.message);
                }
            });
        }

    } else {
        HidePreLoader();

        $('#AlertMessgeModal').modal('show');
        $('#AlertMessgeModal').find('#divAlertMessage').html(OneUser);
    }

    
}
function SendCredentials(userid) {

    var array = [];
    array.push({ ID: userid });

    var newpar = JSON.stringify(array);


    $.ajax({
        type: "GET",
        url: 'UserStatus',
        data: { lst: newpar, type: 'send credentials' },
        beforeSend: function () {
            ShowPreLoader();
        },
        success: function (data) {
            HidePreLoader();
            $('#AlertMessgeModal').modal('show');
            if (data == "true") {
                $('#AlertMessgeModal').find('#divAlertMessage').html(UserCredentialEmail);
            } else {
                $('#AlertMessgeModal').find('#divAlertMessage').html('Please Try Again Later');
            }
            $('#AlertMessgeModal').find('#btnOk').attr('onclick', 'btnStatus_complete_callback();');

        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");

        }
    });

}
function btnExport_onclick() {

    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsUserID').val() })
        }
    });

    $("#ExportModal").modal("show");

    if (array.length == 0) {
        $('#exportall').prop('checked', true)
        $("#ExOnly").hide();
    }
    else {
        $("#ExOnly").show();
        $('#exportall').prop('checked', false)
        $('#exportonly').prop('checked', true)
    }

    $('#ExportModal').find('#btnYes').attr('onclick', 'btnExport_Callback();');

}
function btnExport_Callback() {

    var urlExport = "";
    var urlExportAll = "";


    ShowPreLoader();

    var date_ = new Date();
    var h = date_.getHours();
    var m = date_.getMinutes();
    var s = date_.getSeconds();
    var _month = date_.getMonth() + 1;
    var _day = date_.getDate();
    var _year = date_.getFullYear();
    var _FileDate = "_" + _month + _day + _year + "_" + h + m + s + "_";

    var array = [];

    $('table tr').each(function (index, row) {
        if ($(row).find('.clsAction').is(":checked")) {
            array.push({ ID: $(row).find('.clsUserID').val() })
        }
    });
    var newpar = "";
    if ($('#exportall').is(':checked') == true) {
        $.ajax({
            type: "GET",
            xhrFields: {
                responseType: 'arraybuffer'
            },
            url: "Export",
            data: $("#UserFilter").serialize() + '&lst=' + newpar + '&type=ALL',
            success: function (data) {

                HidePreLoader();

                var blob = new Blob([data], { type: 'application/vnd.ms-excel' });
                saveAs(blob, "Users_" + _FileDate + ".xls");
            },
            error: function (xhr, textStatus, errorThrown) {
                HidePreLoader();
                console.log('request failed');
            }
        });
    }
    else if ($('#exportonly').is(':checked') == true) {

        if (array.length > 0) {
            newpar = JSON.stringify(array);
            $.ajax({
                type: "GET",
                xhrFields: {
                    responseType: 'arraybuffer'
                },
                url: "Export",
                data: $("#UserFilter").serialize() + '&lst=' + newpar + '&type=Selected',
                success: function (data) {

                    HidePreLoader();

                    var blob = new Blob([data], { type: 'application/vnd.ms-excel' });
                    saveAs(blob, "Users_" + _FileDate + ".xls");
                },
                error: function (xhr, textStatus, errorThrown) {
                    HidePreLoader();
                    console.log('request failed');
                }
            });
        }
    }
    else {
        $('#AlertMessgeModal').modal('show');
        $('#AlertMessgeModal').find('#divAlertMessage').html('Please select export type');
        HidePreLoader();
    }
}
function btnStatus_complete_callback() {


    var grid = $("#DivListUsers").data("kendoGrid");
    var CurrentState = grid.getOptions();
    var Page = 0;
    var Sort = null;
    Page = $("#DivListUsers").data("kendoGrid").dataSource.page()
    Sort = $("#DivListUsers").data("kendoGrid").dataSource.sort()

    $('#DivListUsers').data('kendoGrid').dataSource.read();
    $('#DivListUsers').data('kendoGrid').refresh();
    $('#DivListUsers').data('kendoGrid').dataSource.filter(CurrentState.dataSource.filter);
    $('#DivListUsers').data('kendoGrid').dataSource.page(Page)
    $('#DivListUsers').data('kendoGrid').dataSource.sort(Sort)


    //$("#DivListUsers").data("kendoGrid").destroy()
    //GridStateonComplete(CurrentState, Page, Sort)
}
function Unlock(_userId) {
    if (_userId != "") {
        $('#StatusModal').find('#divAlertMessage').html('Are you sure you want to unlock this user?');
        $('#StatusModal').find('#btnYes').html("Yes, Unlock");
        $('#StatusModal').find('#btnYes').attr("onclick", "startUnlock(" + _userId + ")")
        $('#StatusModal').modal('show');
    }

}
function startUnlock(_Id) {
    $.ajax({
        type: "GET",
        url: '/User/UnlockUser',
        data: { userId: _Id },
        success: function (data) {
            if (data) {
                ShowAlert("User has been unlocked successfully");
                $('#DivListUsers').data('kendoGrid').dataSource.read();
                $('#DivListUsers').data('kendoGrid').refresh();
            }
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            console.log(err.message);
        }
    });
}

// Filter

function FilterForDataSource() {

    var Role = "";
    var Filter2 = [];
    var _FlagActive = false;
    var _FlagInActive = false;
    var SearchEnterFilter = [];
    $("input[name='filtercheck']").each(function (index, row) {
        if ($(row).is(":checked")) {
            Filter2.push({ field: "Status", operator: "eq", value: $(row).attr('id') })
            if ($(row).attr('id') == 'Active') {
                $('#ActiveStatusFilter').val('true');
                _FlagActive = true;
            }
            else if ($(row).attr('id') == 'Inactive') {
                $('#InactiveStatusFilter').val('true');
                _FlagInActive = true;
            }
        }
    })
    if (Filter2.length == 0) {

        Filter2.push({ field: "Status", operator: "contains", value: '' })
    }
    StatusesCheck(_FlagActive, _FlagInActive)

    var SearchBoxText = $('#searchbox').val();
    if (SearchBoxText.length > 0) {
        $('#Searchtext').val(SearchBoxText);
        SearchEnterFilter.push(
                                { field: "Fullname", operator: "contains", value: SearchBoxText },
                                { field: "UserLoginID", operator: "contains", value: SearchBoxText },
                                { field: "Email", operator: "contains", value: SearchBoxText }
                              )
                                 }
    else {
        SearchEnterFilter.push({ field: "Fullname", operator: "contains", value: "" })
    }


    if ($("#Roles").val() != null && $("#Roles").val() !== "All" && $("#Roles").val() != "") {
        Role = $("#Roles").data('kendoDropDownList').text();

        $('#RoleIdFilter').val($("#Roles").val());
    }
    var filter = [
         { field: "RoleName", operator: "contains", value: Role }
    ];


    filter.push({ logic: "or", filters: Filter2 },
                { logic: 'or', filters: SearchEnterFilter })
    console.log(filter)
    return filter;
}
function StatusesCheck(Active, Inactive) {
    if (Active == false) {
        $('#ActiveStatusFilter').val("");
    }
    if (Inactive == false) {
        $('#InactiveStatusFilter').val("");
    }

}
function ApplyFilters() {

    ShowPreLoader();
    // var Status = "";
    var Role = "";
    var Filter2 = [];
    var SearchEnterFilter = [];
    var _FlagActive = false;
    var _FlagInActive = false;

    $("input[name='filtercheck']").each(function (index, row) {
        if ($(row).is(":checked")) {
            Filter2.push({ field: "Status", operator: "eq", value: $(row).attr('id') })
            if ($(row).attr('id') == 'Active') {
                $('#ActiveStatusFilter').val('true');
                _FlagActive = true;
            }
            else if ($(row).attr('id') == 'Inactive') {
                $('#InactiveStatusFilter').val('true');
                _FlagInActive = true;
            }
        }
    })

    if (Filter2.length == 0) {

        Filter2.push({ field: "Status", operator: "contains", value: '' })
    }

    StatusesCheck(_FlagActive, _FlagInActive)
    if ($("#Roles").val() != null && $("#Roles").val() !== "All" && $("#Roles").val() != "") {
        Role = $("#Roles").data('kendoDropDownList').text();

        $('#RoleIdFilter').val($("#Roles").val());
    }
    var filter = [
         { field: "RoleName", operator: "contains", value: Role }
    ];
    var SearchBoxText = $('#searchbox').val();
    if (SearchBoxText.length > 0) {
        $('#Searchtext').val(SearchBoxText);
        SearchEnterFilter.push(
                                { field: "Fullname", operator: "contains", value: SearchBoxText },
                                { field: "UserLoginID", operator: "contains", value: SearchBoxText },
                                { field: "Email", operator: "contains", value: SearchBoxText }
                              )
    }
    else {
        SearchEnterFilter.push({ field: "Fullname", operator: "contains", value: "" })
    }




    filter.push({ logic: "or", filters: Filter2 },
                { logic: 'or', filters: SearchEnterFilter })
    $("#DivListUsers").data("kendoGrid").dataSource.filter({
        logic: "and",
        filters: filter
    });
 
  
    $('#searchresult_filter').hide();
    filterapplied = true;
    saveFilterState()
    HidePreLoader();

}
function ClearFilter() {
    ShowPreLoader();

    // Clear Filter Fields

    $("#searchbox").val("");
    $("#Roles").data("kendoDropDownList").value("");
    $("input[name='filtercheck']").each(function (index, row) {
        $(row).prop('checked', false);
    });

    // Clear Grid Filters
    $("#DivListUsers").data("kendoGrid").dataSource.filter({});

    $('#DivListUsers').show();
    $('#NoResultonFilter').hide();



    // Clear FormData For Filter and Export
    $('#ActiveStatusFilter').val("");
    $('#InactiveStatusFilter').val("");
    $('#Searchtext').val("");
    $('#RoleIdFilter').val("");
    $("#DivListUsers").data("kendoGrid").dataSource.sort('')
    filterapplied = false;
    saveFilterState()
    HidePreLoader();

}
function filterPast(obj) {
    $('#searchbox').val($(obj).text())

    SearchEnter('1');

}

// Grid State
function GridStateonComplete(CurrentState, Page, Sort) {
   
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllUsers',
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
    $("#DivListUsers").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#UserListTemplate").html()),
        dataBound: function () {
            ContextMenuStop('DivListUsers'),
            ListingHeaderSet("#DivListUsers")
        },
        sort: function (e) {
            setTimeout(function () {
                ContextMenuStop('DivListUsers')
                saveFilterState()
            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                ContextMenuStop('DivListUsers')
                saveFilterState()
            }, 10)

        },
        columns: [
          {
              field: "Status",
              title: "Status",
              width: 80
          },
          {
              field: "Fullname",
              title: "Full Name",
              width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "UserLoginID",
              title: "Username",
              width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "RoleName",
              title: "Role",
              width: 80
          },
          {
              field: "Email",
              title: "Email",
              width: 120, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "lastLogin",
              title: "Last Login",
              width: 80
          },
          {

              title: " ",
              width: 90

          }
        ],

    });

  



}
function saveFilterState() {
    var StatusFilter = [];
    $("input[name='filtercheck']").each(function (index, row) {
        if ($(row).is(":checked")) {
            StatusFilter.push({ value: $(row).attr('id') })
        }
    })
    var FilterObject = {
        'Roles': $("#Roles").val(),
        Statuses: StatusFilter,
        SearchText: $('#searchbox').val(),
        Page: $("#DivListUsers").data("kendoGrid").dataSource.page(),
        Sort: $("#DivListUsers").data("kendoGrid").dataSource.sort(),
    }
    console.log(FilterObject)
    localStorage.setItem('UserFilter', JSON.stringify(FilterObject));
}
function setFilterState() {

    var retrievedObject = localStorage.getItem('UserFilter');
    var ObjectAccess = JSON.parse(retrievedObject);
    if (ObjectAccess != null) {
       

        if (ObjectAccess.Statuses.length) {
            for (var i = 0; i < ObjectAccess.Statuses.length; i++) {
                $('#' + ObjectAccess.Statuses[i].value).prop('checked', true);

            }
        }
        if (ObjectAccess.SearchText) {
            $("#searchbox").val(ObjectAccess.SearchText)
        }
        if (ObjectAccess.Page) {
            _pageforGridSet = ObjectAccess.Page;
        }
        if (ObjectAccess.Sort) {
            _sortforGridSet = ObjectAccess.Sort;
        }
        if (ObjectAccess.Roles) {

            
                for (var i = 0; i < $("#Roles").data("kendoDropDownList").dataSource.data().length; i++) {

                    if ($("#Roles").data("kendoDropDownList").dataSource.data()[i].Id == parseInt(ObjectAccess.Roles)) {
                 
                        $("#Roles").data("kendoDropDownList").select(i + 1)

                    }
                }
            
        }
        return true;
    }
    return false;


}