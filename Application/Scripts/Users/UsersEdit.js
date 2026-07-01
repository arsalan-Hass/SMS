var _flagFormChanged = false;
$(document).ready(function () {
   
    ChangesDetect()
    //ShowPreLoader();
    $(".showPass")
  .click(function () {
      if ($(this).parent().siblings().attr('type') == 'password') {
          $(this).parent().siblings().attr('type', 'text');
          $(this).addClass('fa-eye-slash')
      }
      else {
          $(this).parent().siblings().attr('type', 'password');
          $(this).removeClass('fa-eye-slash')
      }


  })


    if ($('#InnerWritePrivs').val() == "EditProfile") {
       
    } else {
        var dropzone = document.getElementById("container");

        FileReaderJS.setupDrop(dropzone, {
            readAsDefault: "DataURL",
            on: {
                beforestart: function (e, file) {
                    var size = parseInt(e.size)
                    if (size > 1024000) {
                        ShowAlert("Maximum file size allowed for upload 1mb")
                        return false;
                    }
                },
                load: function (e, file) {
                    var IsvalidImage = true;
                    var img = document.getElementById("image-holder");

                    img.onload = function () {

                        document.getElementById("image-holder").appendChild(img);

                    };
                    if (IsvalidImage) {
                        img.src = e.target.result;
                        $('#PictureSrc').val(e.target.result);
                        _flagFormChanged = true;
                    }
                },

            }
        });
    }
   
    $('#PhoneNo').mask('(999) 99999999');

 if (picturesSource != '') {
        $('#image-holder').addClass('move');
        $('.imgcontainer').css('background', 'white');
    }


    $('#btnSaveUser').on('click', function () {
       
        if (validateData() && formValidation()) {
            window.onbeforeunload = null;
            $('#frmSaveUser').submit();
        }
    })

     $('#frmSaveUser').on('submit', function (e) {
         SaveUser(e);
    });
     //setTimeout(function () {
     //    HidePreloader();
    //},500)
     BindValidation();
})
 function formValidation() {

        var result = true;
        
        $('.require').each(function () {
            if ($(this).val().trim() == '') {
                $(this).addClass('input-validation-error');
                result = false;
              
            }
        });

        if (!isEmail($('#Email').val().trim())) {
            $('#Email').addClass('input-validation-error');
            return false;
        }
        if ($('#passwordn').val() != '') {
            if ($('.bar-text')[0].innerText != 'Strong' && $('.bar-text')[0].innerText != 'Very Strong') {
                ShowAlert('Create a stronger password. <br /> At least one: number, upper-case letter, lower-case letter, and special character.<br/> Be at least 12 characters long.')
                return false;
            }
        }

            if ( $('#passwordn').val() != $('#tbNewPass2').val() )
            {
                ShowAlert('Confirm password do not match!')
                return false;

            }
            //else {
            //    if ($('#passwordn').val() != '' &&  $('#tbNewPass2').val() !='' )
            //    {
            //        if ($('.bar-text')[0].innerText != 'Strong' && $('.bar-text')[0].innerText != 'Very Strong') {
            //            ShowAlert('Create a stronger password. <br /> At least one: number, upper-case letter, lower-case letter, and special character.')
            //            return false;
            //        }
            //    }
                
            //}
            
       
        return result;

    }



  function SaveUser(e) {
      ShowPreLoader();
        var form = e.target;
        if (form.getAttribute("enctype") === "multipart/form-data") {
            if (form.dataset.ajax) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var xhr = new XMLHttpRequest();
                xhr.open(form.method, form.action);
                xhr.onreadystatechange = function (data) {
                    _flagFormChanged = false;
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        var res = xhr.responseText;//.replace('"', '').replace('"', '');                    
                        dat = JSON.parse(res);
                        console.log(dat);;
                        if (dat.result) {
                            $('#ResponseMessage').text("User profile has been updated successfully.")
                            $('#ProfilePictureDelete').modal('show')

                            
                        } else {
                             ShowAlert('Please Try Again later')
                           
                        }
                        if (dat.Image != null) {
                            $('#ProfileImage').attr('src', dat.Image)
                        }
                       
                    }
                };
                xhr.send(new FormData(form));
                
            }
        }
        HidePreLoader();
  }
  function isEmail(email) {
      var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
      return regex.test(email);
  }
  function ChangesDetect() {
      $('input').not('#SearchESSID').on('input', function () {
          _flagFormChanged = true;
      })
  }
  //window.onbeforeunload = function (e) {
  //    if (_flagFormChanged) {
  //        return "Random message to trigger the browser's native alert.";
  //    }

  //}
  function ProfilePictureDelete() {
      
      $.ajax({
          type: "GET",
          url: 'ProfilePictureDelete',
          success: function (data) {
              if (data == true)
              {
                  $('#ResponseMessage').text(ProfileDeleteMsg)
                  $('#ProfilePictureDelete').modal('show');
                  $('.image-holder').removeClass('move')
                  $('.imgcontainer').removeAttr('style')
                  $('#PictureUrl').val('')
                  $('#image-holder').attr('src', '')
                  $('.imgcontainer').removeClass('file-over')
                  $('.box').children().first().removeClass('complete')
              }
              else
              {
                  ShowAlert(TryAgainMsg)
              }

          },
          error: function (xhr, status, error) {
              var err = eval("(" + xhr.responseText + ")");
              console.log(err.message);
          }
      });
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
              // $('.removeprofileimg').show()
              $('.delpic').css('display', 'block');
              $('.imgcontainer:hover ~  .removeprofileimg , .delpic:hover + .removeprofileimg , .removeprofileimg:hover').css('display', 'block');
          }
          else {
              $('.delpic').css('display', 'none');
          }

      }
      else if (eventCheck == 'hide') {
          $('.removeprofileimg').hide()

      }

  }
  function RedirectToList() {
      window.location.href = '/Dashboard/Index';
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
  function LocationReload() {
      window.onbeforeunload = null;
      location.reload();
  }