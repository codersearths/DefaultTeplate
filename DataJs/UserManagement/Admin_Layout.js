//toastr["error"]("Passwords do not match. Please try again.");
//toastr["success"]("Passwords do not match. Please try again.");

$(document).ready(function () {



    document.addEventListener('DOMContentLoaded', function () {
        const selectElement = document.getElementById('mySelect');
        const choices = new Choices(selectElement, {
            removeItemButton: true,
            placeholder: true,
            placeholderValue: "Select ",
        });
    });

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('.singleselect').forEach(select => {
            new Choices(select, {
                removeItemButton: true,
                placeholder: true,
                placeholderValue: "Select an option",
            });
        });
    });

    toastr.options = {
        "closeButton": true,
        "debug": false,
        "newestOnTop": false,
        "progressBar": false,
        "positionClass": "toast-top-right",
        "preventDuplicates": false,
        "showDuration": "1000",
        "hideDuration": "1000",
        "timeOut": "5000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    };

    function showConfirmation(title, text, confirmButtonText, callback) {
        Swal.fire({
            title: title,
            text: text,
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: confirmButtonText,
            cancelButtonText: "Cancel"
        }).then((result) => {
            if (result.isConfirmed) {
                callback();
            } else {
                toastr.info("Action cancelled!");
            }
        });
    }
});