$(document).ready(function () {
    BindDropDownCountry(1);
    GetAccountDetails();
    Getdate();
    GetDeviceDetails();
    GetAccountDropdown();
    $("#btn_phone_no").on("click", function () {
        var $select = $("#ddl_isdcode");
        if ($select.hasClass("d-none")) {
            $select.removeClass("d-none").focus();
            $select[0].size = 6;
        } else {
            $select.addClass("d-none");
            $select[0].size = 0;
        }
    });
    $("#ddl_isdcode").on("change", function () {
        var selectedText = $(this).find("option:selected").text();
        var selectedVal = $(this).val();
        $("#btn_phone_no").text(selectedVal); // Button shows country code
        $(this).addClass("d-none");
        this.size = 0;
    });
    $("#ddl_isdcode").on("blur", function () {
        $(this).addClass("d-none");
        this.size = 0;
    });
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

$(document).on("click", ".toggle-password", function () {
    let input = $(this).siblings("input.password-field");
    let icon = $(this).find("i");

    if (input.attr("type") === "password") {
        input.attr("type", "text");
        icon.removeClass("bi-eye-slash").addClass("bi-eye");
    } else {
        input.attr("type", "password");
        icon.removeClass("bi-eye").addClass("bi-eye-slash");
    }
});




$(document).on("change", "#flexSwitchCheckDefault", function () {
    if ($(this).is(':checked')) {
        $('#btn_enable_and_disable').removeClass("bg-danger").addClass("bg-success").text('Enabled');
    } else {
        $('#btn_enable_and_disable').removeClass("bg-success").addClass("bg-danger").text('Disabled');
    }
});
document.getElementById("txt_account_holder_name").addEventListener("input", function () {
    let words = this.value;
    let firstLetters = words.split(' ')
        .map(word => word.charAt(0).toUpperCase()).join('');
    $('#txt_name_Initials').text(firstLetters);
});

async function BindDropDownCountry(spmode) {
    recaptchaToken = await getRecaptchaToken("global");
    $.ajax({
        url: '/ScreenMaster/api/ScreenMaster/PackageMaster',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Spmode": spmode
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            if (response == null || response == "") {
                alert("Something went wrong. Please try again.");
                return false;
            }
            var json_val = response.Table;
            $('#ddl_isdcode').empty();
            if (json_val.length > 0) {
                $.each(json_val, function (index, item) {
                    $('#ddl_isdcode').append(`<option value="${item.id}">
                     ${item.name}
                     </option>
                    `);
                });

            }
        },
        error: function (xhr) {
            let response = xhr.responseJSON;
            console.log(response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function GetAccountDetails() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/GetAccountDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Org_Id": 0,
            "AccountHolderName": "",
            "Email_ID": "",
            "ISDCode": "",
            "MobileNo": "",
            "Org_Name": "",
            "TwoFactorAuth": 0,
            "Password": "",
            "Status": 0,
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
                $('#txt_name_Initials').text(response[0].AccountHolderInitials);
                $('#txt_account_holder_name').val(response[0].AccountHolderName);
                $('#txt_email').text(response[0].Email_ID);
                $('#ddl_isdcode').val(response[0].ISDCode);
                $('#btn_phone_no').text(response[0].ISDCode);
                $('#txt_phone_no').val(response[0].MobileNo);
                $('#txt_org_name').val(response[0].Org_Name);
                if (response[0].TwoFactorAuth == 1) {
                    $('#flexSwitchCheckDefault').prop('checked', true);
                    $('#btn_enable_and_disable').removeClass("bg-danger").addClass("bg-success").text('Enabled');
                }

            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function UpdateAccountDetails() {
    var TwoFactorAuth = 0;
    var AccountHolderName = $('#txt_account_holder_name').val();
    var Email_ID = $('#txt_email').text();
    var ISDCode = $('#btn_phone_no').text();
    var MobileNo = $('#txt_phone_no').val();
    var Org_Name = $('#txt_org_name').val();

    if (AccountHolderName == "") {
        toastr["error"]("Please Enter Name!..");
        return false;
    }
    else if (Email_ID == "") {
        toastr["error"]("Please Enter Email-Id!..");
        return false;
    }
    else if (Org_Name == "") {
        toastr["error"]("Please Enter Organziation Name!..");
        return false;
    }
    else if (ISDCode == "") {
        toastr["error"]("Please Select ISD Code!..");
        return false;
    }
    else if (MobileNo == "") {
        toastr["error"]("Please Enter Mobile Number!..");
        return false;
    }
    if ($('#flexSwitchCheckDefault').is(':checked')) {
        TwoFactorAuth = 1
    }

    recaptchaToken = await getRecaptchaToken("global");
    if (confirm("Are you sure you want to update your account?")) {
        showloader();
        $.ajax({
            url: '/api/OrgRegistrationMaster/UpdateAccountDetails',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "Org_Id": 0,
                "AccountHolderName": AccountHolderName,
                "Email_ID": Email_ID,
                "ISDCode": ISDCode,
                "MobileNo": MobileNo,
                "Org_Name": Org_Name,
                "TwoFactorAuth": TwoFactorAuth,
                "Password": "",
                "Status": 0,
                "Spmode": 2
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
                toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
            }
        });
    }
}

async function GetOtp() {
    var EmailId = $('#txt_update_email').val();
    if (EmailId == "") {
        toastr["error"]("Please Enter Email-Id!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/GetOtpForEmail',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "EmailId": EmailId,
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
                    $('#div_email').hide();
                    $('#div_verify_otp').show();
                    toastr["success"](msg);
                } else {
                    toastr["error"](msg);
                }

            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function UpdateEmail() {
    var EmailId = $('#txt_update_email').val();
    if (EmailId == "") {
        toastr["error"]("Please Enter Email-Id!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/UpdateEmail',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "EmailId": EmailId,
            "Spmode": 2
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
                    $('#txt_email').text(EmailId);
                    Fun_CloseUpdateEmail();
                    toastr["success"](msg);
                } else {
                    toastr["error"](msg);
                }

            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}


async function VerifyOtp() {
    let otp = "";
    var emailid = $('#txt_update_email').val();
    $(".otp-box").each(function () {
        otp += $(this).val();
    });

    if (otp.length !== 6) {
        toastr["error"]("Please enter complete 6-digit OTP.");
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/VerifyEmailOtp',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Org_Id": 0,
            "Org_Member_Id": 0,
            "Email_ID": emailid,
            "Otp": otp,
            "Spmode": 2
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
                    $('#txt_update_email').attr("readonly", true);
                    $('#bt_sentotp_forEmail').hide();
                    $('#btn_update_email').show();
                    $('#div_email').show();
                    $('#div_verify_otp').hide();
                    toastr["success"](msg);
                } else {
                    toastr["error"](msg);
                }
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

function Fun_CloseUpdateEmail() {
    $('#txt_update_email').attr("readonly", false).val('');
    $('#bt_sentotp_forEmail').show();
    $('#btn_update_email').hide();
    $('#div_email').show();
    $('#div_verify_otp').hide();
}

async function ChangePassword() {
    var oldPassword = $('#txt_oldPassword').val();
    var newPassword = $('#txt_newPassword').val();
    var confirmPassword = $('#txt_confirmPassword').val();
    if (oldPassword == "") {
        toastr["error"]("Please enter old password!...");
    }
    if (newPassword == "") {
        toastr["error"]("Please enter new password!...");
        return false;
    }
    if (confirmPassword == "") {
        toastr["error"]("Please enter confirm Password!...");
        return false;
    }
    if (oldPassword == newPassword) {
        toastr["error"]("Old Password can not be same new password!...");
        return false;
    }
    if (newPassword !== confirmPassword) {
        toastr["error"]("New Password is not same confirm password.");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/UpdatePassword',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "OldPassword": oldPassword,
            "NewPassword": confirmPassword,
            "Spmode": 0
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
                    $('#txt_oldPassword').val('');
                    $('#txt_newPassword').val('');
                    $('#txt_confirmPassword').val('');
                    $(".password-field").each(function () {
                        $(this).val("").attr("type", "password");
                    });
                    $(".toggle-password i").removeClass("bi-eye").addClass("bi-eye-slash");
                    toastr["success"](msg);
                } else {
                    toastr["error"](msg);
                }
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function GetLogsDetails() {
    if ($.fn.dataTable.isDataTable("#tbl_logs_report")) {
        $("#tbl_logs_report").DataTable().clear().destroy();
        $("#tbl_logs_report").empty();
    }
    var fromdate = $("#txt_fromdate").val();
    var todate = $("#txt_todate").val();
    var category = $('#ddltype').val();
    //recaptchaToken = await getRecaptchaToken("global");
    $('#tbl_logs_report').DataTable({
        processing: true,
        serverSide: true,
        ajax: {
            url: 'Account/api/Account/GetLogsDetails',
            type: 'POST',
            contentType: 'application/json',
            data: function (d) {
                d.Empid = 0;
                d.Org_id = 0;
                d.Category = category;
                d.Spmode = 2;
                d.Type = 0;
                d.fromdate = fromdate;
                d.todate = todate;
                d.pageno = (d.start / d.length) + 1;
                d.pagesize = d.length;
                d.searchValue = d.search.value;
                d.draw = d.draw;
                return JSON.stringify(d);
            }
            , error: function (xhr, status, error) {
                let response = xhr.responseJSON;
                toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
            }
        },
        columns: [
            { data: 'sno', title: 'Sno' },
            { data: 'user_name', title: 'Name' },
            { data: 'email', title: 'Email' },
            { data: 'Category', title: 'Type' },
            { data: 'remarks', title: 'Message' },
            { data: 'CreatedAt', title: 'Created Datetime' }
        ],
        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
        order: [],
        language: {
            emptyTable: "No data available in table",
            loadingRecords: "Please wait - loading..."
        }
    });
}

function Getdate() {
    const today = new Date();
    const firstDay = new Date(today.getFullYear(), today.getMonth() - 3, 1);
    const formatDate = (date) => {
        const year = date.getFullYear();
        const month = ("0" + (date.getMonth() + 1)).slice(-2);
        const day = ("0" + date.getDate()).slice(-2);
        return `${year}-${month}-${day}`;
    };
    $("#txt_fromdate").val(formatDate(firstDay));
    $("#txt_todate").val(formatDate(today));
}



async function GetDeviceDetails() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Account/api/Account/GetDeviceDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Empid": 0,
            "Org_id": 0,
            "Category": '',
            "Spmode": 3,
            "Type": 0,
            "fromdate": '',
            "todate": '',
            "pageno": 0,
            "pagesize": 0
        }),
        dataType: 'json',
        success: function (data) {
            hideloader();
            data = data.Table;
            let html = '';
            if (data.length > 0) {
                data.forEach((item, i) => {
                    const viewBtn = item.screen_count > 0
                        ? `<button type="button" onclick="viewScreens('${item.app_version}')" 
            class="btn btn-primary btn-sm me-2">
            <i class="bi bi-eye"></i> View Screen
           </button>`
                        : '';
                    html += `
          <div class="col-lg-6 col-md-6 col-sm-12 mb-4">
            <div class="device-card-software">
              <div class="device-header">
                <div class="device-title">
                  <i class="bi bi-display device-icon"></i>
                  <div>
                    <h5 class="mb-0">${item.full_app_name}</h5>
                    <small>Full App Name </small>
                  </div>
                </div>
                <span class="badge-status">${item.app_type}</span>
              </div>
              <div class="card-body">
              <div class="d-flex justify-content-between align-items-center mb-2">
              <span><i class="bi bi-cpu text-primary"></i> <strong>App Name:</strong></span>
              <span>${item.app_name}</span>
            </div>

            <div class="d-flex justify-content-between align-items-center mb-2">
              <span><i class="bi bi-tv text-success"></i> <strong>Screen:</strong></span>
              <span>${item.screen_count}</span>
            </div>

            <div class="d-flex justify-content-between align-items-center mb-2">
              <span><i class="bi bi-gear text-info"></i> <strong>Version:</strong></span>
              <span>${item.app_version}</span>
            </div>

            <div class="d-flex justify-content-between align-items-center mb-2">
              <span><i class="bi bi-code-slash text-warning"></i> <strong>Version Code:</strong></span>
              <span>${item.version_Code}</span>
            </div>

            <div class="d-flex justify-content-between align-items-center mb-2">
              <span><i class="bi bi-globe2 text-danger"></i> <strong>App Mode:</strong></span>
              <span>${item.app_mode}</span>
            </div>

            <div class="d-flex justify-content-between align-items-center mb-2">
              <span><i class="bi bi-speedometer2 text-secondary"></i> <strong>App Type:</strong></span>
              <span>${item.app_type}</span>
            </div>
                 <div class="text-center mt-4">
              ${viewBtn}
              </div>
              </div>
            </div>
          </div>
        `;
                });
                
            }
            $("#deviceCards").html(html);
            $('#sm_total_variations').text(data.length);
        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}


async function viewScreens(code) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Account/api/Account/GetDeviceDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Empid": 0,
            "Org_id": 0,
            "Category": code,
            "Spmode": 4,
            "Type": 0,
            "fromdate": '',
            "todate": '',
            "pageno": 0,
            "pagesize": 0
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if ($.fn.dataTable.isDataTable("#tbl_screen_report")) {
                $("#tbl_screen_report").DataTable().clear().destroy();
                $("#tbl_screen_report").empty();
            }
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again after sometime.");
                return false;
            }
            var result = response.Table;
            if (result && result.length > 0) {
                var t = $("#tbl_screen_report").DataTable({
                    processing: false,
                    serverSide: false,
                    bDestroy: true,
                    orderMulti: false,
                    data: result,
                    columns: [
                        { "data": "sno", "name": "sno", "autoWidth": true, "title": "S.No." },
                        { "data": "sceen_id", "name": "sceen_id", "autoWidth": true, "title": "Screen Id" },
                        { "data": "ScreenName", "name": "ScreenName", "autoWidth": true, "title": "Screen Name" },
                        {
                            data: null,
                            title: "Status",
                            render: function (data, type, full) {
                                if (full.Status == 0) {
                                    return '<span class="badge light badge-danger" ><i class="fa fa-circle text-danger me-1" ></i>' + full.status_name + '</span>';
                                } else {
                                    return '<span class="badge light badge-success"><i class="fa fa-circle text-success me-1" ></i>' + full.status_name + '</span>';
                                }
                            }
                        }
                    ],
                    lengthMenu: [[20, 50, 100, -1], ["20", "50", "100", "All"]]
                });
                $('#Account_Screen_Report').modal('show');
            }

        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function GetAccountDropdown() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Account/api/Account/GetAccountDropdownDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Empid": 0,
            "Org_id": 0,
            "Category": '',
            "Spmode": 0,
            "Type": 0,
            "fromdate": '',
            "todate": '',
            "pageno": 0,
            "pagesize": 0
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again after sometime.");
                return false;
            }
            $('#ddltype').empty();
            var result = response.Table1;
            if (result && result.length > 0) {
                $.each(result, function (i, item) {
                    $('#ddltype').append(`<option value="${item.value}">${item.name}</option>`);
                });
            }

        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function ExcelExport() {
    var fromdate = $("#txt_fromdate").val();
    var todate = $("#txt_todate").val();
    var category = $('#ddltype').val();
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Account/api/Account/ExcelExport',
        type: 'POST',
        contentType: 'application/json',
        xhrFields: {
            responseType: 'blob' // Important for binary files
        },
        data: JSON.stringify({
            "Empid": 0,
            "Org_id": 0,
            "Category": category,
            "Spmode": 2,
            "Type": 0,
            "fromdate": fromdate,
            "todate": todate,
            "pageno": 1,
            "pagesize": 100000
        }),
        success: function (data, status, xhr) {
            hideloader();
            // Get filename from header
            var disposition = xhr.getResponseHeader('Content-Disposition');
            var filename = "LogsReport.xlsx";
            if (disposition) {
                // Try UTF-8 encoded filename first
                let utf8Match = disposition.match(/filename\*=UTF-8''([^;]+)/);
                if (utf8Match && utf8Match.length > 1) {
                    filename = decodeURIComponent(utf8Match[1]);
                } else {
                    // Fallback: normal filename
                    let match = disposition.match(/filename="?([^"]+)"?/);
                    if (match && match.length > 1) {
                        filename = match[1];
                    }
                }
            }

            // Create blob and download
            var blob = new Blob([data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
            var link = document.createElement('a');
            link.href = window.URL.createObjectURL(blob);
            link.download = filename;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        },
        error: function (xhr) {
            hideloader();
            toastr["error"](xhr.responseText || "Something went wrong while exporting Excel.");
        }
    });
}