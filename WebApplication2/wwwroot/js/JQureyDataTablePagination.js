function fillDataTable(Searchpr, dtcolumns, ajaxrul, sortcolumnindex)
{
  try {
        $('.dataTables_filter input').attr('placeholder', 'Search...').hide();
        var table = $("#example").DataTable({
           // "rowReorder": { selector: 'td:nth-child(2)' },
            "aaSorting": [[sortcolumnindex, 'asc']],
            "responsive": true,
            "searching": true,
            "orderCellsTop": true,
            "bDestroy": true,
            "lengthMenu": [[10, 25, 50, 100], [10, 25, 50, 100]],
            "pageLength": 100,
            "scrollY": 400,
            "scrollX": true,
            "processing": true,
            "serverSide": true,
            "filter": true,
            "orderMulti": false,
            "ajax":
            {
                "url": ajaxrul,
                "type": "POST",
                // "dataType": "JSON",
                "data": function (data)
                {
                    data.Searchpr = JSON.stringify(Searchpr);
                }
            },
            "columns": dtcolumns
        });

        $('.search-input').on('keyup change', function () {
            var index = $(this).attr('data-column'),
                val = $(this).val();
            table.columns(index).search(val.trim()).draw();
        });
    }
    catch (err) { alert(err); }
};

function Decleor_DataTable_Columns(cmd, ajaxrul, Searchpr, dtcolumns, sortcolumnindex)
{

    //var dtcolumns = [{ "data": "id", "name": "id", "autowidth": true },
    //{ "data": "FIRST_NAME", "name": "FIRST_NAME", "autowidth": true },
    //{ "data": "LAST_NAME", "name": "LAST_NAME", "autowidth": true },
    //{ "data": "EMAIL", "name": "EMAIL", "autowidth": true },
    //{ "data": "PHONE", "name": "PHONE", "autowidth": true },
    //{ "data": "ADDRESS", "name": "ADDRESS", "autowidth": true },
    //{ "data": "LEVEL", "name": "LEVEL", "autowidth": true },
    //{ "data": "id", "name": "id", "autowidth": true }
    //];


    fillDataTable(Searchpr, dtcolumns, ajaxrul, sortcolumnindex);
}
