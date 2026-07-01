var lang = location.href.split('/')[3];
var PortalName = 'left to use it later';
        $("input[type='email']").focusout(function () {

            $('#txtEmail').val($('#txtEmail').val().trim())
            var val = $(this).val();
            var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            var tes = regex.test(val);
            if (val != "" && !tes) {
                $('#txtEmail').addClass('input-validation-error');
                $('#txtEmail').siblings("label").next("span").remove();
                $("<span style='color:red;'><small>Invalid email format</small></span>").insertAfter($('#txtEmail').siblings("label"))
                return false;
            }
            else {
                $('#txtEmail').siblings("label").next("span").remove();
                $('#txtEmail').removeClass("input-validation-error")
            }


        });
        $(document).ready(function () {
            localStorage.clear();
            localStorage.setItem('ddlLanguage', $('#LangDD :selected').text());
            
                    
            $("input[type='text']:visible").each(function () {
                var textlengthcheck = $(this).val();

                if (textlengthcheck.length > 0) {
                    $(this).parent().addClass("input--filled")
                }
            });
            $("input[type='password']:visible").each(function () {
                var textlengthcheck = $(this).val();

                if (textlengthcheck.length > 0) {
                    setTimeout(function () {
                        $(this).parent().addClass("input--filled")
                    },5)
                }
            });
            $('#div_ChangePass').hide();

            $('#btnSend').on('click', function () {
                if (forgetValidation())
                    ForgetPassword();
            });
        
            $('#matched').val(notmatch__);
            PwdNotMatched();

            $('input').keypress(function (e) {

                var username = 0; var password = 0;
                username = $("input[type='text']").val().length;
                password = $("input[type='password']").val().length;

                if (e.keyCode == 13) {

                    if (username == 0 || password == 0) {

                        ShowAlert('Please provide Username and Password.');
                        return false;
                    }
                    else {
                        
                        SubmitForm();
                    }
                }
            });
            
            //setInterval(function () {
            //    FilledClickEvent();
            //}, 1000)
            //setTimeout(function () {
            //    $("#Password").trigger('click');
            //}, 10);


            setTimeout(function () {
                try{
                
                    if ($("#Password").is(":-webkit-autofill")) {
                    
                        $("#Password").parent().addClass('input--filled');
                    }
                
                    else {
                        var form = $('form');
                        if (form) {
                            form[0].reset();
                            $("#UserLoginID").parent().removeClass('input--filled');
                        }
                    }
                    if ($("#UserLoginID").is(":-webkit-autofill")) {
                    
                        $("#UserLoginID").parent().addClass('input--filled');
                    }
                
                
                }
                catch (err)
                {
                
                }
            }, 100)
         
            //$('#Password').on('blur', function () {
            //    $(document).trigger('click')
            //});
        });

        function PwdNotMatched() {
            if ($('#matched').val() >= 1 && $('#matched').val() <= 4) {
                ShowAlert('The information you have entered is incorrect. Please try again.');
            }
            if ($('#matched').val() >= 5) {
                ShowAlert('This account is now locked. Please contact a Windrose administrator for access.');
            }
        }

        function ShowAlert(message) {
            $("#divAlertMessage").html(message);
            $('#CustomAlert').modal('show');
        }

       
        function SendPass2() {
          
            $('#divLogin').show();
            $('#div_ChangePass').hide();

        }
        

        function btnForgetPass() {

            $('#div_ChangePass').show();
            $('#divLogin').hide();
        }

        function SubmitForm() {
            ShowPreLoader();
            
            if ($("#UserLoginID").val() != "" && $("#Password").val() != "") {
                LoginComplete()
            }
            else {
                ShowAlert("Please provide Username and Password.");
            }
        }


        function ForgetPassword() {
            var id = $('#txtEmail').val().trim();

            $.ajax({
                url: "../Login/EmailForgotPassword",
                data: {
                    Email: id
                },
                cache: false,
                dataType: "json",
                type: 'GET',
                beforeSend: function () {
                    ShowPreLoader();
                },
                success: function (data) {
                    if (data.result == "Success") {


                        $("#divAlertMessage").html('Forget Password email has been sent please check your email account.');
                        $('#CustomAlert').modal('show');
                        
                        $('#divLogin').show();
                        $('#div_ChangePass').hide();

                        $('#txtEmail').val('');
                    }
                    else if (data.result == "Not Found") {
                        $("#divAlertMessage").html('Email address does not exist in Database.');
                        $('#CustomAlert').modal('show');
                    }
                    else {
                        $("#divAlertMessage").html('Please try again.');
                        $('#CustomAlert').modal('show');
                    }
                   
                },
                complete: function () {
                    HidePreLoader();
                },
                error: function () {
                        $("#divAlertMessage").html('Please try later.');
                        $('#CustomAlert').modal('show');
                }
            });
        }

        function isEmail(email) {
            var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            return regex.test(email);
        }
          
            
        function forgetValidation() {
                var result = true;

                if ($('#txtEmail').val().trim() == '') {
                    $('#txtEmail').addClass('input-validation-error');
                    $('#txtEmail').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>required</small></span>").insertAfter($('#txtEmail').siblings("label"))
                    result = false;
                    return false;

                }

                if (!isEmail($('#txtEmail').val().trim())) {
                    $('#txtEmail').addClass('input-validation-error');
                    $('#txtEmail').siblings("label").next("span").remove();
                    $("<span style='color:red;'><small>Invalid email format</small></span>").insertAfter($('#txtEmail').siblings("label"))
                    result = false;
                    $('#txtEmail').val($('#txtEmail').val().trim())
                    var val = $('#txtEmail').val();
                    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
                    var tes = regex.test(val);
                    if (val != "" && !tes) {
                        $('#txtEmail').addClass('input-validation-error');
                        $('#txtEmail').siblings("label").next("span").remove();
                        $("<span style='color:red;'><small>Invalid email format</small></span>").insertAfter($('#txtEmail').siblings("label"))
                        result = false;
                    }
                }

                return result;
            }

    

        function LoginComplete() {
           
            $.ajax({
                type: "POST",
                url: '/Login/CheckPassword',
                data: $("#Login").serialize(),
                success: function (data) {
                    resource = data;
                   
                    if (data == "Login") {
                                            if (localStorage.getItem(PortalName + 'login') == undefined || localStorage.getItem(PortalName + 'login') == null)
                                                localStorage.setItem(PortalName + 'login', 'true');

                                            document.location.href = location.origin +"/Dashboard";
                    } else if (data.Check == false) {
                                            HidePreLoader();
                                            ShowAlert(data.msg);
                        $('#btnOk').focus();
                    } else if (data >= 1 && data <= 4) {
                                            HidePreLoader();
                                            ShowAlert('The information you have entered is incorrect. Please try again.');
                                            $('#btnOk').focus();
                    } else if (data >  4) {//else if (data == "locked") {
                                            HidePreLoader();
                                            ShowAlert('This account is now locked. Please contact your administrator.');
                                            $('#btnOk').focus();
                    }
                    else if (data == "InActive") {
                        HidePreLoader();
                        ShowAlert('Your account is in-active please contact system administrator.');
                        $('#btnOk').focus();
                    }
                    else if (data == "locked") {
                        HidePreLoader();
                        ShowAlert('Your account is locked. Please contact your administrator.');
                        $('#btnOk').focus();
                    }
                },

            });
        }
        function FilledClickEvent() {
        
            $('#Password').trigger('click')
        }
     