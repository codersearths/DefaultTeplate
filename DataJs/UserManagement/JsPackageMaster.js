var page_no = 1, PageSize = 1000;

async function SavePackage() {
    var Spmode = 0;
    var PackageName = $("#txt_package_name").val();
    var PackageDuration = $("#txt_package_duration").val();
    var PackageDescription = $("#txt_packageDescription").val();
    var Is_Default = $("#txt_is_default").prop("checked") ? 1 : 0;
    var status = $("#ddl_status").val();
    var hd_id = $("#hd_package").val();
    if (hd_id != 0) {
        Spmode = 1;
    }
    if (PackageName == "") {
        toastr["error"]("Please Enter Package Name!..");
        return false;
    }
    if (PackageDuration == "") {
        toastr["error"]("Please Enter Package Duration!..");
        return false;
    }
    if (PackageDescription == "") {
        toastr["error"]("Please Enter Package Description!..");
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
            url: '/PackageMaster/api/PackageMaster/SavePackageMaster',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                "PackageId": hd_id,
                "PackageName": PackageName,
                "PackageDuration": PackageDuration,
                "Is_Default": Is_Default,
                "PackageDescription": PackageDescription,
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
                    if (status == 0) {
                        Reset();
                    }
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
    $("#txt_package_name").val('');
    $("#txt_package_duration").val('');
    $("#txt_packageDescription").val('');
    $("#txt_is_default").prop("checked", false);
    $("#ddl_status").val('-1');
    $("#hd_package").val(0);
}

function Search() {    
    var Status = $('#ddl_status_search option:selected').val();
    SearcPackage(Status);
}

function SearchReset() {
    $('#ddl_status_search').val(-1);   
    var Status = $('#ddl_status_search option:selected').val();
    SearcPackage(Status);
}

async function SearcPackage(Status) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/PackageMaster/api/PackageMaster/BindPackageMaster',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "PackageId": 0,
            "PackageName": "",
            "PackageDuration": 0,
            "Is_Default": 0,
            "PackageDescription": "",
            "Status": Status,
            "CreatedBy": 0,
            "Spmode": 2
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
            let table1 = response;
            if (table1.length > 0) {
                var t = $("#table_menu").DataTable({
                    processing: false,
                    serverSide: false,
                    bDestroy: true,
                    orderMulti: false,
                    data: table1,
                    columns: [
                        { "data": "sno", "name": "SNo", "autoWidth": true, "title": "SNo" },                       
                        { "data": "PackageName", "name": "PackageName", "autoWidth": true, "title": "Package Name" },
                        { "data": "PackageDuration", "name": "PackageDuration", "autoWidth": true, "title": "Package Duration" },
                        { "data": "PackageStatus", "name": "PackageStatus", "autoWidth": true, "title": "Status" },
                        { "data": "Is_default", "name": "Is_default", "autoWidth": true, "title": "Default" },
                        { "data": "Packade_Desc", "name": "Packade_Desc", "autoWidth": true, "title": "Package Description" },
                        {
                            data: null,
                            title: "Action",
                            render: function (data, type, full) {
                                return '<a href="javascript:void(0)" onclick="EditPackage(' + full.PackageId + ')"  class="btn btn-light"><i class="bi bi-three-dots"></i></a > ';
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

async function EditPackage(id) {
    recaptchaToken = await getRecaptchaToken("global");
    showloader();
    $.ajax({
        url: '/PackageMaster/api/PackageMaster/EditPackage',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            "PackageId": id,
            "PackageName": "",
            "PackageDuration": 0,
            "Is_Default": 0,
            "PackageDescription": "",
            "Status": 0,
            "CreatedBy": 0,
            "Spmode": 3
        }),
        dataType: 'json',
        success: function (response) {
            hideloader();
            if (response == null || response == "") {
                toastr["error"]("Something went wrong. Please try again.");
                return false;
            }
            let table1 = response;
            if (table1.length > 0) {
                $("#media-tab").addClass("active");
                $("#schedule").removeClass("active").removeClass("show");
                $("#media").addClass("active").addClass("show");
                $("#schedule-tab").removeClass("active");

                $("#txt_package_name").val(table1[0].PackageName);
                $("#txt_package_duration").val(table1[0].PackageDuration);
                $("#txt_packageDescription").val(table1[0].Packade_Desc);
                $("#txt_is_default").prop("checked", table1[0].Is_default == 1);
                $("#ddl_status").val(table1[0].PackageStatus);
                $("#hd_package").val(table1[0].PackageId);
            }

        },
        error: function (xhr) {
            hideloader();
            let response = xhr.responseJSON;
            toastr["error"](response && response.message ? response.message : "Something went wrong. Please try again.");
        }
    });
}
