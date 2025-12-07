

$(document).ready(function () {

    $(".otp-box").on("input", function () {
        if (this.value.length === 1) {
            $(this).next(".otp-box").focus();
        }
    });
    $(".otp-box").on("keydown", function (e) {
        if (e.key === "Backspace" && this.value === "") {
            $(this).prev(".otp-box").focus();
        }
    });
    $(".otp-box").on("paste", function (e) {
        const pasteData = e.originalEvent.clipboardData.getData("text");
        if (/^\d{6}$/.test(pasteData)) {
            $(".otp-box").each(function (i) {
                $(this).val(pasteData[i]);
            });
            $(".otp-box").last().focus();
        }
        e.preventDefault();
    });
});
document.getElementById("togglePassword").addEventListener("click", function () {
    const passwordInput = document.getElementById("txt_password");
    const icon = this.querySelector("i");

    if (passwordInput.type === "password") {
        passwordInput.type = "text";
        icon.classList.remove("ri-eye-line");
        icon.classList.add("ri-eye-off-line");
    } else {
        passwordInput.type = "password";
        icon.classList.remove("ri-eye-off-line");
        icon.classList.add("ri-eye-line");
    }
    
});

class Validator {
    
    static isValidEmail(email) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }
}

$('#reg_form').on('keydown', function (e) {
    if (e.key === "Enter" || e.which === 13) {
        e.preventDefault();
        LoginAdmin();
    }
});


async function LoginAdmin() {
    var user_name = $("#txt_user_name").val();
    var password = $("#txt_password").val();
    var rememberMe = $("#rememberMe").is(":checked");
    if (user_name == "" && password == "") {
        toastr["error"]("Please enter your username and password!...");
        return;
    }
    if (user_name == "") {
        toastr["error"]("Please enter your username!...");
        return;
    }
    if (password == "") {
        toastr["error"]("Please enter your password!...");
        return;
    }
    var otp = 0;
    if ($("#div_verify_otp").is(":visible")) {
        otp = '';
        $(".otp-box").each(function () {
            otp += $(this).val();
        });

        if (otp.length !== 6) {
            toastr["error"]("Please enter complete 6-digit OTP.");
            return;
        }
        otp = parseInt(otp);
    }
    const recaptchaToken = await getRecaptchaToken("login");
    showloader();
    var settings = {
        "url": "/UserManagement/api/Employee/Login",
        "method": "POST",
        "headers": {
            "Content-Type": "application/json",
            "X-Recaptcha-Token": recaptchaToken
        },
        "data": JSON.stringify({
            "user_name": user_name,
            "password": password,
            "remeberMe": rememberMe,
            "otp": otp
        }),
    };
    $.ajax(settings).done(function (response) {
        hideloader();
        if (response != "" || response != null) {
            if (response.twoFactorAuth == 2) {
                toastr["error"](response.msg);
                return;
            }
            if (response.twoFactorAuth == 1) {
                $('#reg_form').hide();
                $('#div_verify_otp').show();
                toastr["success"](response.msg);
                return;
            }
            toastr["success"](response.msg);
            if (response.token != "" && response.token != null) {
                localStorage.setItem("Token", response.token);
            }
            if (response.refreshToken != "" && response.refreshToken != null) {
                localStorage.setItem("RefreshToken", response.refreshToken);
            }
            if ( response.type != null && response.type == 0) {
                window.location.href = "/Dashboard";
            }            
             
        }                   
    }).fail(function (xhr) {
        hideloader();
        let message = "Something went wrong. Please try again.";
        if (xhr.responseJSON && xhr.responseJSON.message) {
            message = xhr.responseJSON.message;
        } else if (xhr.responseText) {
            message = xhr.responseText;
        }
        toastr["error"](message);
    });
    hideloader();
}

async function ResendOtp() {
    var emailid = $('#txt_user_name').val();
    const recaptchaToken = await getRecaptchaToken("login");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/ResendOtp',
        type: 'POST',
        "headers": {
            "Content-Type": "application/json",
            "X-Recaptcha-Token": recaptchaToken
        },
        data: JSON.stringify({
            "Email_ID": emailid,
            "Otp": 0,
            "Spmode": 1
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            if (response != "") {
                let status = response[0].status;
                let msg = response[0].msg;
                if (status == 0) {
                    toastr["success"](msg);

                } else {
                    toastr["error"](msg);
                }
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            let message = response && response.message ? response.message : "Something went wrong. Please try again!...";
            toastr["error"](message);
        }
    });
}

function showloader() {
    $('#preloader').fadeIn();
}

function hideloader() {
    $('#preloader').fadeOut();
}

