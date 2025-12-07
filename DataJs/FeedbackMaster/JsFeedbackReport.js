$(document).ready(function () {
    GetFeedbackReport();
});

async function GetFeedbackReport() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Support/api/FeedbackMaster/FeedbackReport',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "FeedBAckSubject": "",
            "FeedBackDescription": "",
            "FeedBackId": 0,
            "CreateBy": 0,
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
                if (response && response.length > 0) {
                    if ($.fn.dataTable.isDataTable("#tbl_feedback_report")) {
                        $("#tbl_feedback_report").DataTable().clear().destroy();
                        $("#tbl_feedback_report").empty();
                    }
                    var t = $("#tbl_feedback_report").DataTable({
                        processing: false,
                        serverSide: false,
                        bDestroy: true,
                        orderMulti: false,
                        data: response,
                        columns: [
                            { "data": "SNO", "name": "SNO", "autoWidth": true, "title": "SNo" },
                            { "data": "FeedBAckSubject", "name": "FeedBAckSubject", "autoWidth": true, "title": "Feedback Subject" },
                            { "data": "CreateBy", "name": "CreateBy", "autoWidth": true, "title": "Create By"},
                            { "data": "CreateAt", "name": "CreateAt", "autoWidth": true, "title": "Create At" },
                            { "data": "FeedBackDescription", "name": "FeedBackDescription", "autoWidth": true, "title": "Feedback Description" }
                        ],
                        lengthMenu: [[20, 50, 100, -1], ["20", "50", "100", "All"]]
                    });
                }
            }
        },
        error: function () {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}