//Country,State,City Bind DropDown
function BindDropDown(id, spmode, field_id) {
    $.ajax({
        url: '/UserManagement/api/UserManager/BindDropDown',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "id": id,
            "spmode": spmode
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var json_val = response.Table;
            $('#' + field_id).empty().append($('<option></option>').html('--Select--').val("0"));
            if (json_val.length > 0) {
                $.each(json_val, function (index, item) {
                    $('#' + field_id).append($('<option>', {
                        value: item.id,
                        text: item.name
                    }));
                });

            }

        },
        error: function (error) {
            toastr["error"]("Something went wrong. Please try again.");
        }
    });
}

$(document).on("input", ".numeric-only", function () {
    this.value = this.value.replace(/[^0-9]/g, '');
});


$(document).on("input", ".alpha-only", function () {
    this.value = this.value.replace(/[^a-zA-Z ]/g, '');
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


$(document).on("blur", ".txt_phone_no", function () {
    const mobile = $(this).val().trim();
    if (!Validator.isValidMobile(mobile)) {
        toastr["error"]("Please Enter Valiid Phone Number!..");
    }
});


$(document).on("blur", ".txt_email", function () {
    const email = $(this).val().trim();
    if (!Validator.isValidEmail(email)) {
        toastr["error"]("Please Enter Valiid Email-Id!..");
    }
});




