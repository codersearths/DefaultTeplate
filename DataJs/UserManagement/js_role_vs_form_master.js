var page_no = 1, PageSize = 1000;
$(document).ready(function () {
    BindRole();

});

$(document).on('change', '.isvisible', function () {
    var secondCheckbox = $(this).closest('tr').find('.isread');
    if ($(this).prop('checked')) {
        secondCheckbox.prop('checked', true);
    } else {
        secondCheckbox.prop('checked', false);
    }
});

async  function SaveRoleVsForm() {
    var Spmode = 0;
    var r_id = $('#ddl_role').val();
    var xml = createXML(r_id);
    if (r_id == "") {
        toastr["error"]("Please Select Role!..");
        return false;
    }
    if (xml == "<Elements></Elements>") {
        toastr["error"]("Please Atleast One Isvisible Checked!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    if (confirm("Are you sure?")) {
        showloader();
        $.ajax({
            url: '/UserManagement/api/UserManager/SaveRole_vs_form',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "r_id": r_id,
                "xml": xml,
                "pageno": 0,
                "pagesize": 0,
                "create_by": 0,
                "spmode": 0
            }),
            dataType: 'json',
            success: function (response) {
                hideloader();
                if (response == null || response == "") {
                    toastr["error"]("Something went wrong. Please try again.");
                    return false;
                }
                if (response != "") {
                    let status = response.Table[0].status;
                    let msg = response.Table[0].msg;
                    toastr["success"](msg);
                    Search();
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


function Search() {
    var id = $('#ddl_role').val();
    if (id == 0) {
        toastr["error"]("Please Select Role!..");
        return false;
    }
    var PageSize = 1000;
    SearchRole_vs_Form(id, page_no, PageSize);
    $('#btn_save').removeClass('d-none');
}

function SearchReset() {
    $('#ddl_role').val(0);
    $('#btn_save').addClass('d-none');
    page_no = 1;
}

async  function SearchRole_vs_Form(id, PageNo, PageSize) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SaveRole_vs_form',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "r_id": id,
            "xml": '',
            "pageno": PageNo,
            "pagesize": PageSize,
            "create_by": 0,
            "spmode": 1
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
                        {
                            data: null,
                            orderable: false,
                            render: () => `<input type="checkbox" class="row-master"/>`
                        },
                        { "data": "rownumber", "name": "SNo", "autoWidth": true, "title": "SNo" },
                        { "data": "role_name", "name": "role_name", "autoWidth": true, "title": "Role Name" },
                        {
                            data: "menu",
                            title: "Menu Name",
                            render: function (data, type, row) {
                                return `${data}<input type="hidden" value="${row.m_id}"/>`;
                            }
                        },
                        { "data": "sub_menu_name", "name": "sub_menu_name", "autoWidth": true, "title": "Sub Menu Name" },
                        { "data": "form_name", "name": "form_name", "autoWidth": true, "title": "Form Name" },
                        {
                            title:"Visible",
                            data: "is_visible",
                            render: d => `<input class="form-check-input isvisible" type="checkbox" ${d == 1 ? 'checked' : ''}>`
                        },
                        {
                            title: "Read",
                            data: "f_read",
                            render: d => `<input class="form-check-input isread" type="checkbox" ${d == 1 ? 'checked' : ''}>`
                        },
                        {
                            title: "Write",
                            data: "f_write",
                            render: d => `<input class="form-check-input iswrite" type="checkbox" ${d == 1 ? 'checked' : ''}>`
                        },
                        {
                            title: "Delete",
                            data: "f_delete",
                            render: d => `<input class="form-check-input isdelete" type="checkbox" ${d == 1 ? 'checked' : ''}>`
                        },
                        {
                            title: "Download",
                            data: "f_download",
                            render: d => `<input class="form-check-input isdownload" type="checkbox" ${d == 1 ? 'checked' : ''}>`
                        },
                        {
                            title: "Upload",
                            data: "f_upload",
                            render: d => `<input class="form-check-input isupload" type="checkbox" ${d == 1 ? 'checked' : ''}>`
                        },
                    ],
                    initComplete: function () {
                        let api = this.api();
                        // set header checkboxes manually
                        $(api.column(6).header()).html(`Visible<br><input type="checkbox" id="checkAllVisible"/>`);
                        $(api.column(7).header()).html(`Read<br><input type="checkbox" id="checkAllRead"/>`);
                        $(api.column(8).header()).html(`Write<br><input type="checkbox" id="checkAllWrite"/>`);
                        $(api.column(9).header()).html(`Delete<br><input type="checkbox" id="checkAllDelete"/>`);
                        $(api.column(10).header()).html(`Download<br><input type="checkbox" id="checkAllDownload"/>`);
                        $(api.column(11).header()).html(`Upload<br><input type="checkbox" id="checkAllUpload"/>`);
                    },
                    lengthMenu: [[20, 50, 100, -1], ["20 Screen", "50 Screen", "100 Screen", "All Screen"]]
                }); 

                $('#table_menu').on('change', '.row-master', function () {
                    let row = $(this).closest('tr');
                    let checked = $(this).is(':checked');
                    row.find('input[type=checkbox]').prop('checked', checked);
                });

                // Header master checkboxes (column wise)
                $('#checkAllVisible').on('change', function () {
                    $('.isvisible').prop('checked', this.checked);
                });

                $('#checkAllRead').on('change', function () {
                    $('.isread').prop('checked', this.checked);
                });

                $('#checkAllWrite').on('change', function () {
                    $('.iswrite').prop('checked', this.checked);
                });

                $('#checkAllDelete').on('change', function () {
                    $('.isdelete').prop('checked', this.checked);
                });

                $('#checkAllDownload').on('change', function () {
                    $('.isdownload').prop('checked', this.checked);
                });

                $('#checkAllUpload').on('change', function () {
                    $('.isupload').prop('checked', this.checked);
                });

                // Header row master → all checkboxes in table
                $('#checkAllRow').on('change', function () {
                    $('.row-master').prop('checked', this.checked).trigger('change');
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


async  function BindRole() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SaveRole_vs_form',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "r_id": 0,
            "xml": '',
            "pageno": 0,
            "pagesize": 0,
            "create_by": 0,
            "spmode": 2
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            var table = response.Table;
            if (table.length > 0) {
                $('#ddl_role').empty();
                $('#ddl_role').append($('<option></option>').html('--Select Role--').val("0"));
                $.each(table, function (index, item) {
                    $('#ddl_role').append($('<option>', {
                        value: item.r_id,
                        text: item.r_name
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

function createXML(r_id) {
    var xmlString = '<Elements>';
    $("#table_menu tbody tr").each(function () {
        var isChecked = $(this).find('td:eq(6)').find("input[type='checkbox']").prop("checked") ? 1 : 0;
            var m_id = $(this).find("input[type='hidden']").val();
            var read = $(this).find('td:eq(7)').find("input[type='checkbox']").prop("checked") ? 1 : 0;
            var write = $(this).find('td:eq(8)').find("input[type='checkbox']").prop("checked") ? 1 : 0;
            var delete_id = $(this).find('td:eq(9)').find("input[type='checkbox']").prop("checked") ? 1 : 0;
            var Download = $(this).find('td:eq(10)').find("input[type='checkbox']").prop("checked") ? 1 : 0;
            var upload = $(this).find('td:eq(11)').find("input[type='checkbox']").prop("checked") ? 1 : 0;
            xmlString += `<Element r_id="${r_id}" m_id="${m_id}" is_visible="${isChecked}" f_read="${read}" f_write="${write}" f_delete="${delete_id}" f_upload="${upload}" f_download="${Download}" />`;
       
    });
    xmlString += '</Elements>';
    return xmlString;
}