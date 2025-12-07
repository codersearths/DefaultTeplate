$(document).ready(function () {
    SearchRole_vs_Employee();
});

$(document).on('change', '.isvisible', function () {
    var secondCheckbox = $(this).closest('tr').find('.isread');
    if ($(this).prop('checked')) {
        secondCheckbox.prop('checked', true);
    } else {
        secondCheckbox.prop('checked', false);
    }
});

async  function SaveRoleVsEmployee() {
    var xml = createXML();
    if (xml == "<Elements></Elements>") {
        toastr["error"]("Please Atleast One Isvisible Checked!..");
        return false;
    }
    recaptchaToken = await getRecaptchaToken("global");
    if (confirm("Are you sure?")) {
        showloader();
        $.ajax({
            url: '/UserManagement/api/UserManager/SaveRole_vs_employee',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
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



async  function SearchRole_vs_Employee() {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/UserManagement/api/UserManager/SaveRole_vs_employee',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "xml": '',
            "pageno": 1,
            "pagesize": 1000,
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
                $.each(table1, function (index, item) {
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
                            {
                                data: "e_name",
                                title: "Employee Name",
                                render: function (data, type, row) {
                                    return `${data}<input type="hidden" value="${row.e_id}"/>`;
                                }
                            },
                            {
                                data: null, 
                                title: "Role Name",
                                render: function (data, type, row) {
                                    let r_ids = row.r_ids.split(',');
                                    let r_names = row.r_names.split(',');
                                    let is_visible = row.is_visible_values.split(',');

                                    let html = "";
                                    r_ids.forEach((rid, index) => {
                                        let rname = r_names[index];
                                        let visible = is_visible[index];
                                        html += `<label class="me-2">
                        <input class="form-check-input me-2 isvisible" 
                               type="checkbox" 
                               value="${rid}" 
                               ${visible == 1 ? 'checked' : ''}>${rname}
                    </label>`;
                                    });
                                    return html;
                                }
                            }
                            
                        ],
                        lengthMenu: [[20, 50, 100, -1], ["20 Screen", "50 Screen", "100 Screen", "All Screen"]]
                    }); 
                    $('#table_menu').on('change', '.row-master', function () {
                        let row = $(this).closest('tr');
                        let checked = $(this).is(':checked');
                        row.find('input[type=checkbox]').prop('checked', checked);
                    });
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


function createXML() {
    var xmlString = '<Elements>';
    $("#table_menu tbody tr").each(function () {
        var e_id = $(this).find("td:eq(2) input[type='hidden']").val();
        $(this).find("td:eq(3) input[type='checkbox']").each(function () {
            var r_id = $(this).val();
            var isChecked = $(this).prop("checked") ? 1 : 0;
            xmlString += `<Element r_id="${r_id}" emp_id="${e_id}" is_visible="${isChecked}" />`;
        });
    });
    xmlString += '</Elements>';
    return xmlString;
}
