
let recaptchaToken = null;
$.ajaxSetup({
    beforeSend: function (xhr) {
        var token = localStorage.getItem('Token');
        if (token) {
            xhr.setRequestHeader('Authorization', 'Bearer ' + token);
        }
        if (recaptchaToken) {
            xhr.setRequestHeader('X-Recaptcha-Token', recaptchaToken);
        } 
    }
});
// Store the original fetch
const originalFetch = window.fetch;
window.fetch = async function (url, options = {}) {
    const token = localStorage.getItem("Token");
    options = options || {};
    options.headers = options.headers || {};
    if (token) {
        options.headers["Authorization"] = "Bearer " + token;
    }
    if (recaptchaToken) {
        options.headers['X-Recaptcha-Token']= recaptchaToken;
    } 
    let response = originalFetch(url, options);
    if (response.status === 401) {
        const refreshToken = localStorage.getItem("RefreshToken");
        if (!refreshToken) {
            window.location.href = "/Login";
            return response;
        }
        const refreshData = await refreshAccessToken();
        if (refreshData && refreshData.accessToken) {
            setToken(response.accessToken);
            options.headers["Authorization"] = "Bearer " + refreshData.accessToken;
            response = await originalFetch(url, options);
        } else {
            window.location.href = "/Login";
            return response;
        } 
    }
    return response;
};


// Handle global AJAX errors
$(document).ajaxError(function (event, xhr, settings, thrownError) {
    console.log(xhr);
    if (xhr.status === 401) {      
        try {
            refreshAccessToken().done(function (response) {
                setToken(response.accessToken);
                $.ajax(settings);
            }).fail(function () {
                window.location.href = "/Login";
            });
        } catch (e) {
           
        }
    }
    else {
        console.log("Unhandled error: " + thrownError);
    }
});


function refreshAccessToken() {
    return $.ajax({
        url: "/UserManagement/api/Employee/RefreshToken",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({
            Token:"",
            RefreshToken: localStorage.getItem("RefreshToken")
        })
    });
}

function setToken(token) {
    localStorage.setItem("Token", token);
}

function showloader() {
    $('#preloader').fadeIn();
}

function hideloader() {
    $('#preloader').fadeOut();
}

$("#headersearch").on("keyup", function () {
    if (this.value.length > 0) {
        $('.SearchMenu').find("li").hide().filter(function () {
            return $(this).text().toLowerCase().indexOf($("#headersearch").val().toLowerCase()) != -1;
        }).show();
    }
    else {
        $('.SearchMenu').find("li").show();
    }
});


