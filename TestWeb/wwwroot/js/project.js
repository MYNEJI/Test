var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": { url: '/project/getall' },
        "columns": [
            { data: 'name', "width": "25%" },
            {
                data: 'startDate',
                width: '15%',
                render: function (data) {
                    if (!data) return "";
                    var date = new Date(data);
                    var options = { year: 'numeric', month: 'short', day: '2-digit' };
                    return date.toLocaleDateString('en-US', options); // Jan 15, 2025
                }
            },
            {
                data: 'endDate',
                width: '10',
                render: function (data) {
                    if (!data) return "";
                    var date = new Date(data);
                    var options = { year: 'numeric', month: 'short', day: '2-digit' };
                    return date.toLocaleDateString('en-US', options); // Jan 15, 2025
                }
            },
            { data: 'priority', "width": "15%" },
            {
                data: null,
                render: function (data, type, row) {
                    return row.manager.firstName + ' ' + row.manager.lastName;
                },
                width: "10%"
            },
            {
                data: 'id',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                     <a href="/project/upsert?id=${data}" class="btn btn-primary mx-2"> <i class="bi bi-pencil-square"></i> Edit</a>               
                     <a onClick=Delete('/project/delete/${data}') class="btn btn-danger mx-2"> <i class="bi bi-trash-fill"></i> Delete</a>
                    </div>`
                },
                "width": "25%"
            }
        ]
    });
}

function Delete(url) {
    Swal.fire({
        title: 'Are you sure?',
        text: "You won't be able to revert this!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (data) {
                    dataTable.ajax.reload();
                    toastr.success(data.message);
                }
            })
        }
    })
}