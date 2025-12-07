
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
    BindDropDownCountry(1);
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

$(document).on("input", ".numeric-only", function () {
    this.value = this.value.replace(/[^0-9]/g, '');
});

$(document).on("input", ".alpha-only", function () {
    this.value = this.value.replace(/[^a-zA-Z]/g, '');
});

class Validator {
    static isValidMobile(mobile) {
        const mobileRegex = /^[0-9]{10}$/;
        return mobileRegex.test(mobile);
    }
    static isValidEmail(email) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }
}


$(document).on("blur", "#txt_phone_no", function () {
    const mobile = $(this).val().trim();
    if (!Validator.isValidMobile(mobile)) {
        toastr["error"]("Please Enter Valiid Phone Number!..");
    }
});


$(document).on("blur", "#txt_email", function () {
    const email = $(this).val().trim();
    if (!Validator.isValidEmail(email)) {
        toastr["error"]("Please Enter Valiid Email-Id!..");
    }
});

function Registration() {
    var name=$('#txt_name').val();
    var emailid=$('#txt_email').val();
    var isdcode=$('#ddl_isdcode').val();
    var phone_no=$('#txt_phone_no').val();
    var company_name=$('#txt_company_name').val();
    var password = $('#txt_password').val();
    if (name == "") {
        toastr["error"]("Please Enter Name!..");
        return false;
    }
    else if (emailid == "") {
        toastr["error"]("Please Enter Email-Id!..");
        return false;
    }
    else if (emailid == "") {
        toastr["error"]("Please Enter Name!..");
        return false;
    }
    else if (!Validator.isValidEmail(emailid)) {
        toastr["error"]("Please Enter Valiid Email-Id!..");
        return false;
    }
    else if (isdcode == "") {
        toastr["error"]("Please Select ISD-Code!..");
        return false;
    }
    else if (phone_no == "") {
        toastr["error"]("Please Enter Phone Number!..");
        return false;
    }
    else if (!Validator.isValidMobile(phone_no)) {
        toastr["error"]("Please Enter Valiid Phone Number!..");
        return false;
    }
    else if (company_name == "") {
        toastr["error"]("Please Enter Company Name!..");
        return false;
    }
    else if (password == "") {
        toastr["error"]("Please Enter Password!..");
        return false;
    }
    else if ($('#chkterm').prop('checked') == false) {
        toastr["error"]("Please Accept Term & Condition!..");
        return false;
    }
    const recaptchaToken = await getRecaptchaToken("register");
    if (confirm("Are you sure?")) {
        showloader();
        $.ajax({
            url: '/api/OrgRegistrationMaster/Registration',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "Org_Id":0,
                "AccountHolderName": name,
                "Email_ID": emailid,
                "ISDCode": isdcode,
                "MobileNo": phone_no,
                "Org_Name": company_name,
                "TwoFactorAuth":0,
                "Password": password,
                "Status": 1,
                "Spmode": 0
            }),
            dataType: 'json',
            "headers": {
                "Content-Type": "application/json",
                "X-Recaptcha-Token": recaptchaToken
            },
            success: function (response) {
                hideloader();
                if (response == null || response == "") {
                    toastr["error"]("Something went wrong. Please try again.");
                    return false;
                }
                if (response != "") {
                    let status = response[0].status;
                    let msg = response[0].msg;
                    let TwoFactorAuth = response[0].TwoFactorAuth;
                    if (status == 0) {
                        toastr["success"](msg);
                        if (TwoFactorAuth == 1) {
                            $('#reg_form').hide();
                            $('#div_verify_otp').show();
                            $('#hdn_temp_val').val(response[0].temp_val);
                        }
                    } else {
                        toastr["error"](msg);
                    }
                }

            },
            error: function () {
                hideloader();
                toastr["error"]("Something went wrong. Please try again.");
            }
        });
    }
}

async function VerifyOtp() {
    let otp = "";
    var emailid = $('#txt_email').val();    
    var Org_Id = $('#hdn_temp_val').val();
    $(".otp-box").each(function () {
        otp += $(this).val();
    });

    if (otp.length !== 6) {
        toastr["error"]("Please enter complete 6-digit OTP.");
    }
    const recaptchaToken = await getRecaptchaToken("register");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/VerifyOtp',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Org_Id": Org_Id,
            "Org_Member_Id": 0,
            "Email_ID": emailid,
            "Otp": otp,
            "Spmode": 0
        }),
        dataType: 'json',
        "headers": {
            "Content-Type": "application/json",
            "X-Recaptcha-Token": recaptchaToken
        },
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
        error: function () {
            hideloader();
            toastr["error"]("Something went wrong. Please try again.");
        }
    });
}

async function ResendOtp() {
    var emailid = $('#txt_email').val();
    var Org_Id = $('#hdn_temp_val').val();   
    const recaptchaToken = await getRecaptchaToken("register");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/GetCountry',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Org_Id": Org_Id,
            "Org_Member_Id": 0,
            "Email_ID": emailid,
            "Otp": 0,
            "Spmode": 1
        }),
        dataType: 'json',
        "headers": {
            "Content-Type": "application/json",
            "X-Recaptcha-Token": recaptchaToken
        },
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
        error: function () {
            hideloader();
            toastr["error"]("Something went wrong. Please try again.");
        }
    });
}

async function BindDropDownCountry(spmode) {
    const recaptchaToken = await getRecaptchaToken("register");
    $.ajax({
        url: '/api/OrgRegistrationMaster/GetCountry',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Spmode": spmode
        }),
        dataType: 'json',
        "headers": {
            "Content-Type": "application/json",
            "X-Recaptcha-Token": recaptchaToken
        },
        async: false,
        success: function (response) {
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var json_val = response.Table;
            $('#ddl_isdcode').empty();
            if (json_val.length > 0) {
                $.each(json_val, function (index, item) {
                    $('#ddl_isdcode').append(`<option value="${item.id}">
                     ${item.id}
                     </option>`);
                });

            }

        },
        error: function (xhr, error) {
            let response = xhr.responseJSON;
            console.log(response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

function showloader() {
    $('#preloader').fadeIn();
}

function hideloader() {
    $('#preloader').fadeOut();
}