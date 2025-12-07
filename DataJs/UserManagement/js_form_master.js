var page_no = 1, PageSize = 1000;
$(document).ready(function () {
    BindMenu();
    Search();
});

$(document).on('change', '#ddl_menu', function () {
    var menu_id = $(this).val();
    BindSubMenu(menu_id);
});
async  function SaveForm() {
    var Spmode = 0;
    var menu_id = $("#ddl_menu").val();
    var sub_menu_id = $("#ddl_submenu").val();
    var formName = $("#txt_form_name").val();
    var form_url = $("#txt_form_url").val();
    var priority = $("#txt_priority").val();
    var form_icon = $("#txt_form_icon").val();
    var is_visible = $("#ddl_is_visible").val();
    var description = $("#txt_desc").val();
    var status = $("#ddl_status").val();
    var hd_id = $("#hd_form").val();
    if (hd_id != 0) {
        Spmode = 1;
    }
    if (menu_id == "") {
        toastr["error"]("Please Select Menu!..");
        return false;
    } if (formName == "") {
        toastr["error"]("Please Enter Role Description!..");
        return false;
    } if (sub_menu_id != 0 && form_url == "") {
        toastr["error"]("Please Enter Form Url!..");
        return false;
    } if (priority == "") {
        toastr["error"]("Please Enter Priority!..");
        return false;
    } if (is_visible == "") {
        toastr["error"]("Please Select Is Menu Visible!..");
        return false;
    }
    if (description == "") {
        toastr["error"]("Please Enter Form Description!..");
        return false;
    }
    if (status == "-1") {
        toastr["error"]("Please Select Status!..");
        return false;
    }
    if (sub_menu_id != "0") {
        [menu_id, sub_menu_id] = [sub_menu_id, menu_id];
    }
    recaptchaToken = await getRecaptchaToken("global");
    if (confirm("Are you sure?")) {
        showloader();
        $.ajax({
            url: '/UserManagement/api/UserManager/SaveForm',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "id": hd_id,
                "menu_id": menu_id,
                "sub_menu_id": sub_menu_id,
                "form_name": formName,
                "from_url": form_url,
                "priority": priority,
                "is_visible": is_visible,
                "description": description,
                "Status": status,
                "CreatedBy": 0,
                "Spmode": Spmode,
                "form_icon": form_icon
            }),
            dataType: 'json',
            success: function (response) {
                hideloader();
                if (response == null || response == "") {
                    toastr["error"]("Something went wrong. Please try again.");
                    return false;
                }
                if (response.length > 0) {
                    let status = response[0].status;
                    let msg = response[0].msg;
                    toastr["success"](msg);
                    Reset();
                }

            },
            error: function () {
                hideloader();
                let response = xhr.responseJSON;
                toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
            }
        });
    }
}

function Reset() {
    $("#ddl_menu").val('0');
    $("#ddl_submenu").val(0);
    $("#txt_form_name").val('');
    $("#txt_form_url").val('');
    $("#txt_priority").val('');
    $("#txt_form_icon").val('');
    $("#ddl_is_visible").val('');
    $("#txt_desc").val('');
    $("#ddl_status").val('-1');
    $("#hd_form").val(0);
    BindMenu();
    BindSubMenu(-1);
}

function Search() {
    var search_text = $('#txt_search_form').val();
    var PageSize = 1000;
    var Status = $('#ddl_status_search option:selected').val();
    SearchForm(search_text, page_no, PageSize, Status);
}

function SearchReset() {
    $('#txt_search_form').val('');
    $('#ddl_status_search').val(-1);
    page_no = 1;
    var search_text = $('#txt_search_form').val();
    var PageSize = 1000;
    var Status = $('#ddl_status_search option:selected').val();
    SearchForm(search_text, page_no, PageSize, Status);
}

async  function SearchForm(search_text, PageNo, PageSize, Status) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SearchForm',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "id": 0,
            "name": search_text,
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
                        { "data": "m_name", "name": "m_name", "autoWidth": true, "title": "Menu Name" },
                        { "data": "sub_menu_name", "name": "sub_menu_name", "autoWidth": true, "title": "Sub Menu Name" },
                        { "data": "f_name", "name": "f_name", "autoWidth": true, "title": "Form Name" },
                        { "data": "f_desc", "name": "f_desc", "autoWidth": true, "title": "Form Desc" },
                        { "data": "is_visible_text", "name": "is_visible_text", "autoWidth": true, "title": "Visibility" },
                        { "data": "status", "name": "status", "autoWidth": true, "title": "Status" },
                        {
                            data: null,
                            title: "Action",
                            render: function (data, type, full) {
                                return '<a href="javascript:void(0)" onclick="EditForm(' + full.f_id + ')"  class="btn btn-light"><i class="bi bi-three-dots"></i></a > ';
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

async  function EditForm(id) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SearchForm',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "id": id,
            "name": '',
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
                BindSubMenu(table1[0].m_id);
                $("#media-tab").addClass("active");
                $("#schedule").removeClass("active").removeClass("show");
                $("#media").addClass("active").addClass("show");
                $("#schedule-tab").removeClass("active");
                $("#ddl_menu").val(table1[0].m_id);
                $("#txt_form_name").val(table1[0].f_name);
                $("#txt_form_url").val(table1[0].f_url);
                $("#txt_priority").val(table1[0].f_prority);
                $("#txt_form_icon").val(table1[0].form_icon);
                $("#ddl_is_visible").val(table1[0].is_visible);
                $("#txt_desc").val(table1[0].f_desc);
                $("#ddl_status").val(table1[0].f_status);
                $("#hd_form").val(table1[0].f_id);
                setTimeout(function () {
                $("#ddl_submenu").val(table1[0].m_parant_id);
                }, 600);
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

async  function BindMenu() {
    recaptchaToken = await getRecaptchaToken("global");
    $.ajax({
        url: '/UserManagement/api/UserManager/BindMenu',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "MId": 0,
            "ParentId": 0,
            "MenuName": "",
            "Priority": 0,
            "Status": 1,
            "CreatedBy": 0,
            "Spmode": 1
        }),
        dataType: 'json',
        success: function (response) {
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            if (response.length > 0) {
                $('#ddl_menu').empty();
                $('#ddl_menu').append($('<option></option>').html('--Select Menu--').val("0"));
                $.each(response, function (index, item) {
                    $('#ddl_menu').append($('<option>', {
                        value: item.m_id,
                        text: item.m_name
                    }));
                });

            }

        },
        error: function (error) {
            toastr["error"]("Something went wrong. Please try again.");
        }
    });
}

async  function BindSubMenu(menu_id) {
    recaptchaToken = await getRecaptchaToken("global");
    $.ajax({
        url: '/UserManagement/api/UserManager/BindMenu',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "MId": 0,
            "ParentId": menu_id,
            "MenuName": "",
            "Priority": 0,
            "Status": 0,
            "CreatedBy": 0,
            "Spmode": 3
        }),
        dataType: 'json',
        success: function (response) {

            $('#ddl_submenu').empty();
            $('#ddl_submenu').append($('<option></option>').html('--Select Sub Menu--').val("0"));
            if (response.length > 0) {
                $.each(response, function (index, item) {
                    $('#ddl_submenu').append($('<option>', {
                        value: item.m_id,
                        text: item.m_name
                    }));
                });

            }

        },
        error: function (xhr) {
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}