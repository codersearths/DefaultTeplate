var page_no = 1, PageSize = 1000;
$(document).ready(function () {
    BindMenu();
    Search();
    $("input[name='menuType']").on('change', function () {
        if ($(this).val() != 0) {
            $("#div_menu").removeClass("d-none");
        } else {
            $("#div_menu").addClass("d-none");
        }
    });

});
async  function SaveMenu() {
    var Spmode = 0;
    var menuType = $("input[name='menuType']:checked").val();
    var parent_id = $("#ddl_menu").val();
    var menuName = $("#txt_menu_name").val();
    var priority = $("#txt_priority").val();
    var status = $("#ddl_status").val();
    var hd_id = $("#hd_menu").val();
    if (hd_id != 0) {
        Spmode = 2;
    }
    if (menuType == 0) {
        parent_id = 0;
    }
    if (menuType != 0 && parent_id == "0") {
        toastr["error"]("Please Select Menu!..");
        return false;
    }
    if (menuName == "") {
        toastr["error"]("Please Enter Menu/Sub Menu Name!..");
        return false;
    }
    if (priority == "") {
        toastr["error"]("Please Enter Priority!..");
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
            url: '/UserManagement/api/UserManager/SaveMenu',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "MId": hd_id,
                "ParentId": parent_id,
                "MenuName": menuName,
                "Priority": priority,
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

async  function BindMenu() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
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
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}

function Reset() {
   
    $("input[name='menuType'][value='0']").prop('checked', true);
    $("#ddl_menu").val('0');
    $("#txt_menu_name").val('');
    $("#txt_priority").val('');
    $("#ddl_status").val('-1');
    $("#hd_menu").val(0)
}

function Search() {
    var search_menu = $('#txt_search_menu').val();
    var PageSize = 1000;
    var Status = $('#ddl_status_search option:selected').val();
    SearchMenu(search_menu, page_no, PageSize, Status);
}

function SearchReset() {
    $('#txt_search_menu').val('');
    $('#ddl_status_search').val(-1);
    page_no = 1;
    var search_menu = $('#txt_search_menu').val();
    var PageSize = 1000;
    var Status = $('#ddl_status_search option:selected').val();
    SearchMenu(search_menu, page_no, PageSize, Status);
}

async  function SearchMenu(MenuName, PageNo, PageSize, Status) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SearchMenu',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "MId": 0,
            "MenuName": MenuName,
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
                        
                        { "data": "m_priority", "name": "m_priority", "autoWidth": true, "title": "Priority" },
                        { "data": "status", "name": "status", "autoWidth": true, "title": "Status" },
                        {
                            data: null,
                            title: "Action",
                            render: function (data, type, full) {
                                return '<a href="javascript:void(0)" onclick="EditMenu('+full.m_id+')"  class="btn btn-light"><i class="bi bi-three-dots"></i></a > ';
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

async  function EditMenu(id) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SearchMenu',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "MId": id,
            "MenuName": '',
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
                $("input[name='menuType'][value='0']").prop('checked', true);
                $("#div_menu").addClass("d-none");
                $("#schedule").removeClass("active").removeClass("show");
                $("#media").addClass("active").addClass("show");
                $("#tab-menulist").removeClass("active");
                $("#schedule-tab").removeClass("active");
                $("#media-tab").addClass("active");
                if (table1[0].parent_id != 0) {
                    $("#div_menu").removeClass("d-none");
                    $("input[name='menuType'][value='1']").prop('checked', true);
                }
                $("#ddl_menu").val(table1[0].parent_id);
                $("#txt_menu_name").val(table1[0].m_name);
                $("#txt_priority").val(table1[0].m_priority);
                $("#ddl_status").val(table1[0].m_status);
                $("#hd_menu").val(table1[0].m_id)
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}
