$(document).ready(function () {

});


async function SearchOrgReport() {
    var fromdate = $('#txt_from_date').val();
    var todate = $('#txt_to_date').val();
    var from = new Date(fromdate);
    var to = new Date(todate);
    var status = $('#ddl_status').val();
    if (fromdate == "") {
        toastr["error"]("Please select from date!..");
        return false;
    }
    else if (todate == "") {
        toastr["error"]("Please select to date!..");
        return false;
    }
    else if (to < from) {
        toastr["error"]("To Date cannot be earlier than From Date!..");
        return false;
    }
    else if (status == "") {
        toastr["error"]("Please select status!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();

    $.ajax({
        url: '/api/OrgRegistrationMaster/GetOrgDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "fromdate": fromdate,
            "todate": todate,
            "status": status,
            "OrgId": 0,
            "Spmode": 0
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if ($.fn.dataTable.isDataTable("#tbl_org_report")) {
                $("#tbl_org_report").DataTable().clear().destroy();
                $("#tbl_org_report").empty();
            }
            if (response == null || response == "") {
                alert("No Records.");
                return false;
            }
            var result = response;

            if (result && result.length > 0) {
                
                var t = $("#tbl_org_report").DataTable({
                    processing: false,
                    serverSide: false,
                    bDestroy: true,
                    orderMulti: false,
                    data: result,
                    columns: [
                        { "data": "sno", "name": "sno", "autoWidth": true, "title": "SNo" },
                        { "data": "Org_Name", "name": "Org_Name", "autoWidth": true, "title": "Organization Name" },
                        { "data": "AccountHolderName", "name": "AccountHolderName", "autoWidth": true, "title": "Organization Owner Name" },
                        { "data": "Email_ID", "name": "Email_ID", "autoWidth": true, "title": "Email Id" },
                        { "data": "MobileNo", "name": "MobileNo", "autoWidth": true, "title": "Mobile No." },
                        {
                            data: "MemberCount",
                            name: "MemberCount",
                            autoWidth: true,
                            title: "Team Member",
                            render: function (data, type, full) {
                                if (data == 0) {
                                    return `<a href="javascript:void(0)" class="btn btn-sm btn-light">${data} </a>`;
                                } else {
                                    return `
                                <a href="javascript:void(0)" data-bs-toggle="modal" data-bs-target="#orgMebDetails" onclick="fun_MemberDetails(${full.Org_Id})" class="btn btn-sm btn-light">
                                    <i class="bi bi-eye"></i> ${data}
                                </a>
                               
                            `;
                                }
                            }
                        },
                        {
                            data: null,
                            title: "Status",
                            render: function (data, type, full) {
                                if (full.status == 0) {
                                    return '<span class="badge light badge-danger" ><i class="fa fa-circle text-danger me-1" ></i>' + full.status_name + '</span>';
                                } else {
                                    return '<span class="badge light badge-success"><i class="fa fa-circle text-success me-1" ></i>' + full.status_name + '</span>';
                                }
                            }
                        },
                        {
                            data: null,
                            title: "Action",
                            render: function (data, type, full) {
                                let isChecked = full.status === 1 ? "checked" : "";
                                return `<div class="form-check form-switch">
                                    <input class="form-check-input toggle-status" type="checkbox" data-id="${full.Org_Id}" ${isChecked}>
                                </div> `;
                            }

                        },
                    ],
                    lengthMenu: [[20, 50, 100, -1], ["20", "50", "100", "All"]]
                });
            }
        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async function fun_MemberDetails(ord_id) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/GetOrgDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "fromdate": '',
            "todate": '',
            "status": 0,
            "OrgId": ord_id,
            "Spmode": 1
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if ($.fn.dataTable.isDataTable("#tbl_org_member_report")) {
                $("#tbl_org_member_report").DataTable().clear().destroy();
                $("#tbl_org_member_report").empty();
            }
            if (response == null || response == "") {
                //toastr["error"]("Something went wrong. Please try again.");
                return;
            }
            var result = response;

            if (result && result.length > 0) {
                
                var t = $("#tbl_org_member_report").DataTable({
                    processing: false,
                    serverSide: false,
                    bDestroy: true,
                    orderMulti: false,
                    data: result,
                    columns: [
                        { "data": "sno", "name": "sno", "autoWidth": true, "title": "SNo" },
                        { "data": "Org_Name", "name": "Org_Name", "autoWidth": true, "title": "Organization Name" },
                        { "data": "Member_Name", "name": "Member_Name", "autoWidth": true, "title": "Organization Member Name" },
                        { "data": "Member_Email_ID", "name": "Member_Email_ID", "autoWidth": true, "title": "Email Id" },
                        {
                            data: null,
                            title: "Status",
                            render: function (data, type, full) {
                                if (full.status == 0) {
                                    return '<span class="badge light badge-danger" ><i class="fa fa-circle text-danger me-1" ></i>' + full.status_name + '</span>';
                                } else {
                                    return '<span class="badge light badge-success"><i class="fa fa-circle text-success me-1" ></i>' + full.status_name + '</span>';
                                }
                            }
                        },
                    ],
                    lengthMenu: [[20, 50, 100, -1], ["20", "50", "100", "All"]]
                });
            }
        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

$(document).on("change", ".toggle-status", async function () {
    let orgId = $(this).data("id");
    let newStatus = $(this).is(":checked") ? 1 : 0;
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/api/OrgRegistrationMaster/GetAccountDetails',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Org_Id": orgId,
            "AccountHolderName": "",
            "Email_ID": "",
            "ISDCode": "",
            "MobileNo": "",
            "Org_Name": "",
            "TwoFactorAuth": 0,
            "Password": "",
            "Status": newStatus,
            "Spmode": 3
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
                    SearchOrgReport();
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
});
