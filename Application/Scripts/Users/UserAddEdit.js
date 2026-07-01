var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    ToggleButton();
    //var panelBar = $("#panelbar").kendoPanelBar().data("kendoPanelBar");
    var accordionsMenu = $('.cd-accordion-menu');
    $('#divpass_').show();
    if (accordionsMenu.length > 0) {
        accordionsMenu.each(function () {
            var accordion = $(this);
            //detect change in the input[type="checkbox"] value
            accordion.on('change', 'input[type="checkbox"]', function () {
                var checkbox = $(this);
                (checkbox.prop('checked')) ? checkbox.siblings('ul').attr('style', 'display:none;').slideDown(300) : checkbox.siblings('ul').attr('style', 'display:block;').slideUp(300);
            });
        });
    }
    $("#DivisionId").kendoDropDownList({
        filter: "contains",
    });
    
    jQuery('#PhoneNo').mask('(999) 99999999');
    if (userid__ != 0) {
        $("#divgenpass").hide();
        $("#divpass_").hide();

        // $("#lbl_Heading").html('Edit User');
        if ($('#IsMaster').val().toLocaleLowerCase() == "true" || $('#IsMaster').val() == true) {
            $('#UserDetailsSave').remove();
            $('#IsMaster').remove();
        }
    }
    else {
        $("span[data-span='view']").each(function () {
            this.innerHTML = "Not set";
            $(this).removeClass("smfailedbtn");
            $(this).removeClass("smcompltebtn");
            $(this).addClass("smnotset");
        });

        $("span[data-span='edit']").each(function () {
            this.innerHTML = "Not set";
            $(this).removeClass("smfailedbtn");
            $(this).removeClass("smcompltebtn");
            $(this).addClass("smnotset");
        });
    }
    SetPrivileges();
    if ($('#LoggedInUserCheck').val() == "DontAllow") {
        $('#UserDetailsSave').remove();
    }
    // ChangesDetect();

    $("#RoleID").change(function () {
        if ($("#RoleID option:selected").text() == "Door to Door") {
            $('.lockeddiv').show();
        }
        else {
            $('.lockeddiv').hide();
        }
    });

    //CheckDefault
    if ($("#RoleID option:selected").text() == "Door to Door") {
        $('.lockeddiv').show();
    }
    else {
        $('.lockeddiv').hide();
    }

    //SettingLimited

    $('span[menu-level="2"]').each(function () {
        SettingLimited(this)
    });
    $('span[menu-level="1"]').each(function () {
        SettingLimited(this)
    });
    //$('span[menu-level="0"]').each(function () {
    //    SettingLimited(this)
    //});

    $('span[menu-level="0"]').css('pointer-events', 'none');

    //$("#FirstName, #LastName, #UserLoginID").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $("#RoleID").kendoDropDownList({
        filter: "contains",
    });

    $("#DepartmentId").kendoDropDownList({
        filter: "contains",
    });
    //var dropdownlist = $("#DepartmentId").data("kendoDropDownList");
    //dropdownlist.wrapper.hide();
    if ($("#RoleID option:selected").text() == "Department") {
        $("#DepartmentDDL").show();
    }
    else {
        $("#DepartmentDDL").hide();
    }
    BindValidation();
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
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveUser").serialize() + "&List=" + newpar,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                _flagFormChanged = false;
                if (data) {
                    if (userid__ != 0) {
                        //$('#CustomAlertUserAdd').modal({ backdrop: 'static', keyboard: false }, 'show')
                        ////$('#CustomAlertUserAdd').find('#btnStay').attr('onclick', 'UserStay("' + data + '");');
                        //$('#divAlertMessage').html(UserUpdate)
                        $('#CustomMessgeModal').find('#divAlertMessage').html(UserUpdate);
                        $('#CustomMessgeModal').find('#btnOk').attr('onclick', 'RedirectToList();');
                        $('#CustomMessgeModal').modal('show');
                    } else {
                        // $('#CustomAlertUserAdd').modal({ backdrop: 'static', keyboard: false },'show')
                        //// $('#CustomAlertUserAdd').find('#btnStay').attr('onclick', 'UserStay("' + data + '");');
                        // $('#divAlertMessage').html(UserAddMsg)
                        $('#CustomMessgeModal').find('#divAlertMessage').html(UserAddMsg);
                        $('#CustomMessgeModal').find('#btnOk').attr('onclick', 'RedirectToList();');
                        $('#CustomMessgeModal').modal('show');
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

function SaveUser() {
    $.ajax({
        type: "GET",
        url: '/User/CheckUserName',
        data: { userName: $('#UserLoginID').val(), userID: userid__ },
        success: function (data) {
            if (data == true) {
                $('#UserLoginID').addClass('input-validation-error');
                $('#UserLoginID').siblings("label").next("span").remove();
                $("<span style='color:red;'><small>" + UserNameAlready + "</small></span>").insertAfter($('#UserLoginID').siblings("label"))
                isValidUser = false;
            }
            else {
                isValidUser = true;

                $('#UserLoginID').siblings("label").next("span").remove();
                $('#UserLoginID').removeClass("input-validation-error")
                UserCheck = "Allow";
            }
            HidePreLoader();
        },
        complete: function () {
            SaveEmailCheck();
        },
        error: function (xhr, status, error) {
            HidePreLoader();
            var err = eval("(" + xhr.responseText + ")");
            return false;
        }
    });
}

function ClickAll(select_) {
    if (select_ == "Page") {
        var pagercheker = $('#UserAddPager').attr('data-pager');
        if (pagercheker == "plus") {
            $('#UserAddPager').removeClass('plususer').addClass('crossuser').attr('data-pager', 'cross');
            $('li.has-children').find('input').prop('checked', false)
            $('li.has-children').find('input').trigger('click');
        }
        else if (pagercheker == "cross") {
            $('#UserAddPager').removeClass('crossuser').addClass('plususer').attr('data-pager', 'plus');
            $('li.has-children').find('input').prop('checked', true)
            $('li.has-children').find('input').trigger('click');
        }
    }
    else {
        $("span[data-span='" + select_ + "']").each(function (index, row) {
            var text_ = this.innerHTML;

            if (text_ == 'Granted') {
                $(this).trigger("click");
                //$(this).removeClass("smcompltebtn");
                //$(this).addClass("smfailedbtn");
            } else if (text_ == 'Restricted') {
                $(this).trigger("click");
                //$(this).addClass("smcompltebtn");
                //$(this).removeClass("smfailedbtn");
            } else if (text_ == 'Not set') {
                $(this).trigger("click");

                $(this).addClass("smcompltebtn");
            }
        });
    }
}

function validatepass() {
    if ($('#passwordn').val() == '') {
        $('#passwordn').addClass('input-validation-error');
        return false;
    } else if ($('#passwordn').val() != $('#Password').val()) {
        $('#passwordn').addClass('input-validation-error');
        $('#Password').addClass('input-validation-error');
        ShowAlert(PassordConfirmMsg)
        return false;
    } else {
        if ($('#passwordn').val() != '' && $('#Password').val() != '') {
            if ($('.bar-text')[0].innerText != 'Strong' && $('.bar-text')[0].innerText != 'Very Strong') {
                $('#passwordn').addClass('input-validation-error');
                $('#Password').addClass('input-validation-error');
                ShowAlert('Create a stronger password. <br /> At least one: number, upper-case letter, lower-case letter, and special character.<br /><br />Be at least 12 characters long')
                return false;
            } else {
                $('#passwordn').removeClass('input-validation-error');
                $('#Password').removeClass('input-validation-error');
                return true;
            }
        }
        else {
            $('#passwordn').removeClass('input-validation-error');
            $('#Password').removeClass('input-validation-error');
            return true;
        }
    }
}

function ChangeClick(e) {
    if ($('#InnerWritePrivs').val() != "Users") {
        var lol = e.id.split('_');
        if (typeof lol[0] != 'undefined') {
            if (e.innerHTML == 'Granted') {
                var splitid = e.id.split('_');
                if (splitid[0] == 'V') {
                    $('#E_' + splitid[1]).html("Restricted");
                    $('#E_' + splitid[1]).removeClass("smcompltebtn");
                    $('#E_' + splitid[1]).removeClass("smnotset");
                    $('#E_' + splitid[1]).addClass("smfailedbtn");
                }
                e.innerHTML = "Restricted";
                $(e).removeClass("smcompltebtn");
                $(e).addClass("smfailedbtn");
            }
            else {
                var splitid = e.id.split('_');
                if (splitid[0] == 'E') {
                    $('#V_' + splitid[1]).html("Granted");
                    $('#V_' + splitid[1]).removeClass("smfailedbtn");
                    $('#V_' + splitid[1]).removeClass("smnotset");
                    $('#V_' + splitid[1]).addClass("smcompltebtn");
                }
                e.innerHTML = "Granted";
                $(e).addClass("smcompltebtn");
                $(e).removeClass("smfailedbtn");
                $(e).removeClass("smnotset")
            }
        }

        var islimited = false;
        $('#' + e.id).parent().parent().siblings().each(function () {
            //  if (!$(this).hasClass('has-children')) {
            var div_ = $(this).children('div') //   $(this).children()[2];

            $(div_).children().each(function () {
                var splitid_ = e.id.split('_');

                var splitid = this.id.split('_');

                if (splitid[0] == splitid_[0]) {
                    var checkteext = this.innerHTML;
                    if (checkteext == e.innerHTML) {
                    } else {
                        islimited = true;
                    }
                }
            });

            // }
        });

        var parentdiv_ = $('#' + e.id).parent().parent().siblings().parent().parent().children()[2]
        var count = 0;
        //$(parentdiv_).children().each(function () {
        //    var splitid = e.id.split('_');
        //    if (splitid[0] == 'V' && count == 1) {
        //        if (islimited) {
        //            $(this).html("Limited");
        //            $(this).removeClass();
        //            $(this).addClass('smlmtdbtn')
        //        }
        //        else {
        //            $(this).html(e.innerHTML);
        //            $(this).removeClass();
        //            $(this).addClass(e.className);

        //        }

        //    }
        //    if (splitid[0] == 'E' && count == 0) {
        //        if (islimited) {
        //            $(this).html("Limited");
        //            $(this).removeClass();
        //            $(this).addClass('smlmtdbtn')
        //        }
        //        else {
        //            $(this).html(e.innerHTML);
        //            $(this).removeClass();
        //            $(this).addClass(e.className);

        //        }

        //    }
        //    count++;

        //});
    }

    $('span[menu-level="2"]').each(function () {
        SettingLimited(this)
    });
    $('span[menu-level="1"]').each(function () {
        SettingLimited(this)
    });
    //$('span[menu-level="0"]').each(function () {
    //    SettingLimited(this)
    //});
}

function GenerateRandom(e) {
    if (!$(e).is(":checked")) {
        $('#divpass_').show();
        $('#passwordn').val('')
        $('#Password').val('');
    } else {
        $('#divpass_').hide();
    }
}

function ShowAlertUser(message) {
    $("#lbl_message2").html(message);
    $('#CustomAlertUserAdd').modal('show');
}

function checkEmail(val) {
    var EmailCheck = false;

    if (val) {
        //Check valid email
        var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        var tes = regex.test(val);
        if (val != "" && !tes) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>Invalid email format</small></span>").insertAfter($(this).siblings("label"))
            return false;
        }

        $.ajax({
            type: "GET",
            url: '/User/CheckDuplicate',
            data: { userEmail: val, userID: userid__ },
            success: function (data) {
                if (data) {
                    $('#Email').addClass('input-validation-error');
                    $('#Email').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>User with this email already exists</small></span>").insertAfter($('#Email').siblings("label"))
                    isValidEmail = false;
                }
                else {
                    isValidEmail = true;
                    $('#Email').siblings("label").next("span").remove();
                    $('#Email').removeClass("input-validation-error")
                    EmailCheck = true;
                }
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                return false;
            }
        });
    }
    return EmailCheck;
}

function checkUserName(val) {
    var UserCheck = false;
    if (val) {
        $.ajax({
            type: "GET",
            url: '/User/CheckUserName',
            data: { userName: val, userID: userid__ },
            success: function (data) {
                if (data == true) {
                    $('#UserLoginID').addClass('input-validation-error');
                    $('#UserLoginID').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>Username already exists.Try different username</small></span>").insertAfter($('#UserLoginID').siblings("label"))
                    isValidUser = false;
                }
                else {
                    isValidUser = true;

                    $('#UserLoginID').siblings("label").next("span").remove();
                    $('#UserLoginID').removeClass("input-validation-error")
                    UserCheck = true;
                }
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                return false;
            }
        });
    }
    return UserCheck;
}

function myfunction() {
    var haschildrencount;
    $('li.has-children').each(function (row, item) {
        haschildrencount = $(item).find('ul').children().find('[data-span="edit"]').length
    })

    $('li.has-children').find('ul').children().find('[data-span="edit"]').each(function (row, index) {
        $(index).text()
    })
}

function SetPrivileges() {
    $('#RoleID').on('change', function () {
        if ($('#RoleID').val() == 1) {
            $('[data-span="view"]').removeClass("smnotset").removeClass("smfailedbtn").addClass("smcompltebtn").text("Granted");
            $('[data-span="edit"]').removeClass("smnotset").removeClass("smfailedbtn").addClass("smcompltebtn").text("Granted");
        }
        else if ($('#RoleID').val() == 1007) {
            $('[data-span="view"]').removeClass("smnotset").removeClass("smfailedbtn").addClass("smcompltebtn").text("Granted");
            $('[data-span="edit"]').removeClass("smnotset").removeClass("smcompltebtn").addClass("smfailedbtn").text("Restricted");
        }
        else {
            $('[data-span="view"]').removeClass("smcompltebtn").removeClass("smfailedbtn").addClass("smnotset").text("Not Set");
            $('[data-span="edit"]').removeClass("smcompltebtn").removeClass("smfailedbtn").addClass("smnotset").text("Not Set");
        }
    })
}

function Setter(e, spantext) {
    if ($(e).attr('menu-level') == 2) {
        //var spantext = $('#' + e.id).attr('data-span')
        var d = $('#' + e.id).parent().parent().parent().children().find('[data-span="' + spantext + '"]').length
        var counter = 0;
        $('#' + e.id).parent().parent().parent().children().find('[data-span="' + spantext + '"]').each(function (row, item) {
            if ($(item).text() == "Granted") { counter++; }
            if (counter == d) {
                $('#' + e.id).parent().parent().parent().parent().children().find('[menu-level="1"][data-span="' + spantext + '"]').removeClass("smnotset").removeClass("smfailedbtn").addClass("smcompltebtn").text("Granted");
            }
            else if (counter == 0) {
                $('#' + e.id).parent().parent().parent().parent().children().find('[menu-level="1"][data-span="' + spantext + '"]').removeClass("smnotset").removeClass("smcompltebtn").addClass("smfailedbtn").text("Restricted");
            }
            else {
                $('#' + e.id).parent().parent().parent().parent().children().find('[menu-level="1"][data-span="' + spantext + '"]').removeClass("smnotset").removeClass("smfailedbtn").removeClass("smcompltebtn").addClass("smnotset").text("Limited");
            }
        })

        var parentlength = $(e).parent().parent().parent().parent().parent().parent().children().find('[data-span="' + spantext + '"][menu-level="1"]').length
        var counter2 = 0;

        $(e).parent().parent().parent().parent().parent().parent().children().find('[data-span="' + spantext + '"][menu-level="1"]').each(function (row, item) {
            if ($(item).text() == "Granted") { counter2++; }
            if (counter2 == parentlength) {
                $('#' + e.id).parent().parent().parent().parent().parent().parent().find('[menu-level="0"][data-span="' + spantext + '"]').removeClass("smnotset").removeClass("smfailedbtn").addClass("smcompltebtn").text("Granted");
            }
            else if (counter2 == 0) {
                $('#' + e.id).parent().parent().parent().parent().parent().parent().find('[menu-level="0"][data-span="' + spantext + '"]').removeClass("smnotset").removeClass("smcompltebtn").addClass("smfailedbtn").text("Restricted");
            }
            else {
                $('#' + e.id).parent().parent().parent().parent().parent().parent().find('[menu-level="0"][data-span="' + spantext + '"]').removeClass("smnotset").removeClass("smfailedbtn").removeClass("smcompltebtn").addClass("smnotset").text("Limited");
            }
        })
    }

    if ($(e).attr('menu-level') == 1 && $(e).parent().parent().attr('class') == 'has-children') {
        var texttoset = '';
        if ($(e).text() == 'Restricted') {
            texttoset = 'Granted';
        }
        else {
            texttoset = 'Restricted';
        }

        $(e).parent().parent().children('ul').children().find('[menu-level="2"][data-span="' + spantext + '"]').text(texttoset).trigger('click')
    }
}

function SaveEmailCheck() {
    if ($('#Email').val()) {
        //Check valid email
        var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        var tes = regex.test($('#Email').val());
        if ($('#Email').val() != "" && !tes) {
            $(this).addClass('input-validation-error');
            $(this).siblings("label").next("span").remove();
            $("<span style='color:red;'><small>Invalid email format</small></span>").insertAfter($(this).siblings("label"))
            return false;
        }

        $.ajax({
            type: "GET",
            url: '/User/CheckDuplicate',
            data: { userEmail: $('#Email').val(), userID: userid__ },
            success: function (data) {
                if (data) {
                    $('#Email').addClass('input-validation-error');
                    $('#Email').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>" + UserEmailAlready + "</small></span>").insertAfter($('#Email').siblings("label"))
                    isValidEmail = false;
                }
                else {
                    isValidEmail = true;
                    $('#Email').siblings("label").next("span").remove();
                    $('#Email').removeClass("input-validation-error")
                    EmailCheck = "Allow";
                }
                HidePreLoader();
            },
            complete: function () {
                ValidationComplete()
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                return false;
            }
        });
    }
    validateData();
}
function ValidationComplete() {
    if (UserCheck == "Allow" && EmailCheck == "Allow") {
        if (validateData()) {
            if (!$('#IsLocked').is(":checked") && userid__ == 0) {
                if (validatepass()) {
                    window.onbeforeunload = null;
                    SaveUserSubmit();
                }
            }
            else {
                SaveUserSubmit();
            }
        }
    }
}
function RedirectToList() {
    window.location.href = '/User/Userlist';
}

//window.onbeforeunload = function (e) {
//    if (_flagFormChanged) {
//        return "Random message to trigger the browser's native alert.";
//    }

//}

function ChangesDetect() {
    $('input').on('input', function () {
        _flagFormChanged = true;
    })
    $('select').on('change', function () {
        _flagFormChanged = true;
    })
    $('span.smnotset,span.smcompltebtn,span.smfailedbtn').on('focusin click', function () {
        _flagFormChanged = true;
    })
    $(':checkbox').change(function () {
        _flagFormChanged = true;
    })
}

function SettingLimited(e) {
    var islimited = false;
    $('#' + e.id).parent().parent().siblings().each(function () {
        if (!$(this).hasClass('has-children')) {
            var div_ = $(this).children('div') //   $(this).children()[2];

            $(div_).children().each(function () {
                var splitid_ = e.id.split('_');

                var splitid = this.id.split('_');

                if (splitid[0] == splitid_[0]) {
                    var checkteext = this.innerHTML;
                    if (checkteext == e.innerHTML) {
                    } else {
                        islimited = true;
                    }
                }
            });
        }
    });

    var parentdiv_ = $('#' + e.id).parent().parent().siblings().parent().parent().children()[2]
    var count = 0;
    $(parentdiv_).children().each(function () {
        var splitid = e.id.split('_');
        if (splitid[0] == 'V' && count == 1) {
            if (islimited) {
                $(this).html("Limited");
                $(this).removeClass();
                $(this).addClass('smlmtdbtn')
            }
            else {
                $(this).html(e.innerHTML);
                $(this).removeClass();
                $(this).addClass(e.className);
            }
        }
        if (splitid[0] == 'E' && count == 0) {
            if (islimited) {
                $(this).html("Limited");
                $(this).removeClass();
                $(this).addClass('smlmtdbtn')
            }
            else {
                $(this).html(e.innerHTML);
                $(this).removeClass();
                $(this).addClass(e.className);
            }
        }
        count++;
    });
}
function UserStay(e) {
    _flagFormChanged = false;
    window.location.href = "/User/AddEdit?id=" + e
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
    else {
        RedirectToList();
        return true;
    }
}

function GetDepartmentDDL(obj) {
    if ($("#RoleID option:selected").text() == "Department") {
        $("#DepartmentDDL").show();
    }
    else {
        $("#DepartmentDDL").hide();
    }
}

function OnManagementClick(e) {
    window.location.href = "/User/AddEdit?id= &Type=" + e;

}

