async function SaveFeedback() {
    var feedbacksubject = $('#txt_feedbackSubject').val();
    var feedbackdescription = $('#txt_feedbackDescription').val();
    if (feedbacksubject == "") {
        toastr["error"]("Please Enter Feedback Subject!..");
        return false;
    }
    else if (feedbackdescription == "") {
        toastr["error"]("Please Enter Feedback Description!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Support/api/FeedbackMaster/AddFeedback',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "FeedBAckSubject": feedbacksubject,
            "FeedBackDescription": feedbackdescription,
            "FeedBackId": 0,
            "CreateBy": 0,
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
                    toastr["success"](msg);
                    Reset();
                    
                } else {
                    toastr["error"](msg);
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

function Reset() {
    $('#txt_feedbackSubject').val('');
    $('#txt_feedbackDescription').val('');
}