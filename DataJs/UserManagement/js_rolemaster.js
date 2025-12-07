var page_no = 1, PageSize = 1000;

async function SaveRole() {
    var Spmode = 0;
    var roleName = $("#txt_role_name").val();
    var roleDescription = $("#txt_roleDescription").val();
    var status = $("#ddl_status").val();
    var hd_id = $("#hd_role").val();
    if (hd_id != 0) {
        Spmode = 1;
    }
    if (roleName == "") {
        toastr["error"]("Please Enter Role Name!..");
        return false;
    }
    if (roleDescription == "") {
        toastr["error"]("Please Enter Role Description!..");
        return false;
    }
    if (status == "-1") {
        toastr["error"]("Please Select Status!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    if (confirm("Are you sure?")) {
        showloader();
        $.ajax({
            url: '/UserManagement/api/UserManager/SaveRole',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "r_id": hd_id,
                "role_name": roleName,
                "roleDescription": roleDescription,
                "Status": status,
                "CreatedBy": 0,
                "Spmode": Spmode
            }),
            dataType: 'json',
            success: function (response) {                
                hideloader();
                if (response == null || response == "") {
                    toastr["error"]("Something went wrong. Please try again.");
                    return false;
                }
                console.log(response);
                if (response.length > 0) {
                    let status = response[0].status;
                    let msg = response[0].msg;
                    toastr["success"](msg);
                    Reset();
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

function Reset() {    
    $("#txt_role_name").val('');
    $("#txt_roleDescription").val('');
    $("#ddl_status").val('-1');
    $("#hd_role").val(0);
}

function Search() {
    var search_role = $('#txt_search_role').val();
    var PageSize = 1000;
    var Status = $('#ddl_status_search option:selected').val();
    SearchRole(search_role, page_no, PageSize, Status);
}

function SearchReset() {
    $('#txt_search_role').val('');
    $('#ddl_status_search').val(-1);
    page_no = 1;
    var search_role = $('#txt_search_role').val();
    var PageSize =1000;
    var Status = $('#ddl_status_search option:selected').val();
    SearchRole(search_role, page_no, PageSize, Status);
}

async function SearchRole(search_role, PageNo, PageSize, Status) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SearchRole',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "r_id": 0,
            "role_name": search_role,
            "PageNo": PageNo,
            "PageSize": PageSize,
            "Status": Status,
            "Spmode": 0
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if ($.fn.dataTable.isDataTable("#table_menu")) {
                $("#table_menu").DataTable().clear().destroy();
            }
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            let table1 = response.Table;
            let table2 = response.Table1;
            if (table1.length > 0) {
                var t = $("#table_menu").DataTable({
                    processing: false,
                    serverSide: false,
                    bDestroy: true,
                    orderMulti: false,
                    data: table1,
                    columns: [
                        { "data": "rownumber", "name": "SNo", "autoWidth": true, "title": "SNo" },
                        { "data": "r_name", "name": "r_name", "autoWidth": true, "title": "Role Name" },
                        { "data": "r_desc", "name": "r_desc", "autoWidth": true, "title": "Role Description" },
                        { "data": "status", "name": "status", "autoWidth": true, "title": "Status" },
                        {
                            data: null,
                            title: "Action",
                            render: function (data, type, full) {
                                return '<a href="javascript:void(0)" onclick="EditRole(' + full.r_id + ')"  class="btn btn-light"><i class="bi bi-three-dots"></i></a > ';
                            }
                        },
                    ],
                    lengthMenu: [[20, 50, 100, -1], ["20 Screen", "50 Screen", "100 Screen", "All Screen"]]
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

async function EditRole(id) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SearchRole',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "r_id": id,
            "role_name": '',
            "PageNo": 0,
            "PageSize": 0,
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
            let table1 = response.Table;
            
            if (table1.length > 0) {
                $("#media-tab").addClass("active");
                $("#schedule").removeClass("active").removeClass("show");
                $("#media").addClass("active").addClass("show");
                $("#schedule-tab").removeClass("active");
               
                $("#txt_role_name").val(table1[0].r_name);
                $("#txt_roleDescription").val(table1[0].r_desc);
                $("#ddl_status").val(table1[0].r_status);
                $("#hd_role").val(table1[0].r_id)
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}
