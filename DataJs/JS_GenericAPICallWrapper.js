async function callApi(url, method = "GET", data = null) {
    try {
        let options = {
            url: url,
            type: method,
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        };

        // ✅ Sirf POST/PUT me hi body bhejna hai
        if (data && (method.toUpperCase() === "POST" || method.toUpperCase() === "PUT")) {
            options.data = JSON.stringify(data);
        }

        let response = await $.ajax(options);
        return response; // Success
    } catch (xhr) {
        console.error("API Error:", xhr.responseText || xhr.statusText);
        throw xhr; // Error ko caller function handle karega
    }
}
