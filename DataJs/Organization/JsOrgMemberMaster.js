$(document).ready(function () {
    GetPermissionListReport(4, 0);
    GetMemberDetails();
});
$(document).on("change", "#ddl_role", function () {
    var role_id = $(this).val();
    GetPermissionListReport(role_id, -1);
});
async function GetPermissionListReport(Role_Id, type) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Org_MemberMaster/api/Org_MemberMaster/GetTeamMemberDetatils',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Role_Id": Role_Id,
            "Spmode": 6
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("No Records.");
                return false;
            }
            var result = response.Table;
            var result1 = response.Table1;
            $('#tbl_MemberPermission').empty();
            if (result && result.length > 0) {
                let rows = '';
                result.forEach(item => {
                    rows += `
                     <tr data-id="${item.m_id}">
                         <td >${item.m_name}</td>
                         <td><input type="checkbox" class="chk-add" ${item.f_write ? 'checked' : 'disabled'}></td>
                         <td><input type="checkbox" class="chk-view" ${item.f_read ? 'checked' : 'disabled'}></td>
                         <td><input type="checkbox" class="chk-delete" ${item.f_delete ? 'checked' : 'disabled'}></td>
                     </tr>
                    `;
                });
                $("#tbl_MemberPermission").html(rows);
            }
            if (result1 && result1.length > 0 && type == 0) {
                let $ddl = $("#ddl_role");
                $ddl.empty();
                result1.forEach(item => {
                    $ddl.append(`<option value="${item.r_id}">${item.r_name}</option>`);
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

async function SaveMemberDetails() {
    var member_name = $('#txt_member_name').val();
    var member_email = $('#txt_member_email').val();
    var member_role = $('#ddl_role').val();
    var member_password = $('#txt_password').val();
    const xmlFromTable = buildXmlFromTable($("#tbl_MemberPermission"));
    if (member_name == "") {
        toastr["error"]("Please Enter Member Name!..");
        return false;
    }
    else if (member_email == "") {
        toastr["error"]("Please Enter Member Email-Id!..");
        return false;
    }
    else if (member_role == "") {
        toastr["error"]("Please Select Member Role!..");
        return false;
    }
    else if (member_password == "") {
        toastr["error"]("Please Enter Member Password!..");
        return false;
    }
    else if (xmlFromTable == "<Elements></Elements>") {
        toastr["error"]("Please Select Permission!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Org_MemberMaster/api/Org_MemberMaster/AddTeamMember',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Member_ID": 0,
            "OrgId": 0,
            "Member_Name": member_name,
            "Member_Email_ID": member_email,
            "Role_Id": member_role,
            "Password": member_password,
            "Status": 0,
            "IS_Deleted": 0,
            "xml": xmlFromTable,
            "Spmode": 0
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var result = response.Table;
            if (result && result.length > 0) {
                let status = result[0].status;
                let msg = result[0].msg;
                if (status == 0) {
                    toastr["success"](msg);
                    BtnBack();
                    GetMemberDetails();
                } else {
                    toastr["error"](msg);
                }
            }
        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

function buildXmlFromTable($table) {
    var Per_FileApprovalRequired = $('#approval1').is(":checked") ? 1 : 0;
    var Per_FileApprovalPermission = $('#approval2').is(":checked") ? 1 : 0;
    var Per_RestrictAccess = $('#restricted').is(":checked") ? 1 : 0;
    let xml = "<Elements>";
    $table.find("tr").each(function () {
        const $tr = $(this);
        const m_id = $tr.data("id");
        const m_name = $tr.data("m_name") || $tr.find(".name").text().trim();
        const view = $tr.find(".chk-view").is(":checked") ? 1 : 0;
        const add = $tr.find(".chk-add").is(":checked") ? 1 : 0;
        const del = $tr.find(".chk-delete").is(":checked") ? 1 : 0;

        xml += `<Element  Menu_Id='${m_id}' Per_Create='${add}' Per_View='${view}' Per_Delete='${del}'
        Per_FileApprovalRequired='${Per_FileApprovalRequired}' Per_FileApprovalPermission='${Per_FileApprovalPermission}'
        Per_RestrictAccess='${Per_RestrictAccess}'>`;
        xml += "</Element>";
    });
    xml += "</Elements>";
    return xml;
}

async function GetMemberDetails() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Org_MemberMaster/api/Org_MemberMaster/GetTeamMemberDetatils',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Member_ID": 0,
            "OrgId": 0,
            "Member_Name": '',
            "Member_Email_ID": '',
            "Role_Id": 0,
            "Password": '',
            "Status": 0,
            "IS_Deleted": 0,
            "xml": '',
            "Spmode": 5
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if ($.fn.dataTable.isDataTable("#tbl_member_report")) {
                $("#tbl_member_report").DataTable().clear().destroy();
                $("#tbl_member_report").empty();
            }
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var result = response.Table;
            if (result && result.length > 0) {
                var t = $("#tbl_member_report").DataTable({
                    processing: false,
                    serverSide: false,
                    bDestroy: true,
                    orderMulti: false,
                    data: result,
                    columns: [
                        { "data": "sno", "name": "sno", "autoWidth": true, "title": "SNo" },
                        { "data": "Member_Name", "name": "Member_Name", "autoWidth": true, "title": "Member Name" },
                        { "data": "Member_Email_ID", "name": "Member_Email_ID", "autoWidth": true, "title": "Member Email Id" },
                        { "data": "rolename", "name": "rolename", "autoWidth": true, "title": "Role" },
                        { "data": "CreateAt", "name": "CreateAt", "autoWidth": true, "title": "Create At" },
                        {
                            data: null,
                            title: "Status",
                            render: function (data, type, full) {
                                let isChecked = full.status === 1 ? "checked" : "";
                                return `<div class="form-check form-switch">
                                    <input class="form-check-input toggle-status" type="checkbox" data-id="${full.Member_ID}" ${isChecked}>
                                </div> `;
                            }

                        },
                        {
                            data: null,
                            title: "Action",
                            render: function (data, type, full) {
                                return `<button type="button" onclick="EditMember(${full.Member_ID})" class="btn btn-sm "><i class="fa-solid fa-pen-to-square"></i></button>
										<button type="button" onclick="DeleteMember(${full.Member_ID})" class="btn btn-sm "><i class="fa-solid fa-trash"></i></button> `;
                            }

                        },
                    ],
                    lengthMenu: [[20, 50, 100, -1], ["20", "50", "100", "All"]]
                });
            }
        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message :"Something went wrong. Please try again.");
            return false;
        }
    });
}

$(document).on("click", ".nav-link", function () {
    $('#div_goback').addClass("d-none");
    $('#div_goback').addClass("d-none");
    $('#btn_save_member').show();
    $('#btn_update_member,#div_update_password_text').hide();
    GetPermissionListReport(4, -1);
    $('#hdn_member_id').val('');
    $('#txt_member_name').val('');
    $('#txt_member_email').val('');
    $('#txt_password').val('');
});

$(document).on("change", ".toggle-status",async function () {
    let Member_Id = $(this).data("id");
    let newStatus = $(this).is(":checked") ? 1 : 0;
    showloader();
    recaptchaToken = await getRecaptchaToken("global");
    $.ajax({
        url: '/Org_MemberMaster/api/Org_MemberMaster/ChangeStatusTeamMember',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Member_ID": Member_Id,
            "OrgId": 0,
            "Member_Name": '',
            "Member_Email_ID": '',
            "Role_Id": 0,
            "Password": '',
            "Status": newStatus,
            "IS_Deleted": 0,
            "xml": '',
            "Spmode": 2
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var result = response.Table;
            if (result != "") {
                let status = result[0].status;
                let msg = result[0].msg;
                if (status == 0) {
                    toastr["success"](msg);
                    GetMemberDetails();
                } else {
                    toastr["error"](msg);
                }

            }

        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
});

async function DeleteMember(Member_Id) {
    recaptchaToken = await getRecaptchaToken("global");
    if (confirm("Are you sure you want to delete?")) {
        showloader();
        $.ajax({
            url: '/Org_MemberMaster/api/Org_MemberMaster/DeleteTeamMember',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "Member_ID": Member_Id,
                "Spmode": 3
            }),
            dataType: 'json',
            success: function (response) {
                hideloader();
                if (response == null || response == "") {
                    toastr["error"]("Something went wrong. Please try again.");
                    return false;
                }
                var result = response.Table;
                if (result != "") {
                    let status = result[0].status;
                    let msg = result[0].msg;
                    if (status == 0) {
                        toastr["success"](msg);
                        GetMemberDetails();
                    } else {
                        toastr["error"](msg);
                    }

                }

            },
            error: function (xhr, status, error) {
                hideloader();
                let response = xhr.responseJSON;
                toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
            }
        });
    }
}

async function EditMember(Member_Id) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/Org_MemberMaster/api/Org_MemberMaster/EditTeamMember',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Member_ID": Member_Id,
            "Spmode": 4
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var result = response.Table;
            var result1 = response.Table1;
            if (result != "") {
                $('#div_goback').removeClass("d-none");
                $('#btn_save_member').hide();
                $('#btn_update_member,#div_update_password_text').show();
                $('#newmember-tab').addClass("active");
                $('#members-tab').removeClass("active");
                $('#members').removeClass("active show");
                $('#newmember').addClass("active show");

                $('#hdn_member_id').val(result[0].Member_ID);
                $('#txt_member_name').val(result[0].Member_Name);
                $('#txt_member_email').val(result[0].Member_Email_ID);
                $('#ddl_role').val(result[0].Role_Id);

                $("#tbl_MemberPermission tr").each(function () {
                    var row = $(this);
                    var menuId = row.data("id");;
                    var data = result1.find(x => x.Menu_Id == menuId);
                    if (data) {
                        row.find(".chk-add").prop("checked", data.Per_Create == 1);
                        row.find(".chk-view").prop("checked", data.Per_View == 1);
                        row.find(".chk-delete").prop("checked", data.Per_Delete == 1);
                    } else {
                        row.find("input[type='checkbox']").prop("checked", false);
                    }
                });
                $('#approval1').prop("checked", result1[0].Per_FileApprovalRequired == 1);
                $('#approval2').prop("checked", result1[0].Per_FileApprovalPermission == 1);
                $('#restricted').prop("checked", result1[0].Per_RestrictAccess == 1);
            }

        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

 async function UpdateMemberDetails() {
    var Member_ID = $('#hdn_member_id').val();
    var member_name = $('#txt_member_name').val();
    var member_email = $('#txt_member_email').val();
    var member_role = $('#ddl_role').val();
    var member_password = $('#txt_password').val();
    const xmlFromTable = buildXmlFromTable($("#tbl_MemberPermission"));
    if (member_name == "") {
        toastr["error"]("Please Enter Member Name!..");
        return false;
    }
    else if (member_email == "") {
        toastr["error"]("Please Enter Member Email-Id!..");
        return false;
    }
    else if (member_role == "") {
        toastr["error"]("Please Select Member Role!..");
        return false;
    }
    else if (xmlFromTable == "<Elements></Elements>") {
        toastr["error"]("Please Select Permission!..");
        return false;
    }
    showloader();
    recaptchaToken = await getRecaptchaToken("global");
    $.ajax({
        url: '/Org_MemberMaster/api/Org_MemberMaster/UpdateTeamMember',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "Member_ID": Member_ID,
            "OrgId": 0,
            "Member_Name": member_name,
            "Member_Email_ID": member_email,
            "Role_Id": member_role,
            "Password": member_password,
            "Status": 0,
            "IS_Deleted": 0,
            "xml": xmlFromTable,
            "Spmode": 1
        }),
        dataType: 'json',
        async: false,
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var result = response.Table;
            if (result && result.length > 0) {
                let status = result[0].status;
                let msg = result[0].msg;
                if (status == 0) {
                    toastr["success"](msg);
                    GetMemberDetails();
                    BtnBack();
                } else {
                    toastr["error"](msg);
                }
            }
        },
        error: function (xhr, status, error) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message :"Something went wrong. Please try again.");
            return false;
        }
    });
}

function BtnBack() {
    $('#newmember-tab').removeClass("active");
    $('#members-tab').addClass("active");
    $('#members').addClass("active show");
    $('#newmember').removeClass("active show");
    $('#div_goback').addClass("d-none");
    $('#div_goback').addClass("d-none");
    $('#btn_save_member').show();
    $('#btn_update_member,#div_update_password_text').hide();
    GetPermissionListReport(4, -1);
    $('#hdn_member_id').val('');
    $('#txt_member_name').val('');
    $('#txt_member_email').val('');
    $('#txt_password').val('');
}