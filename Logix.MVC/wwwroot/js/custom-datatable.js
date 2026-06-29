
$(document).ready(function () {
    var customTableId = '#custom-table';
    var customTableConfig = {};
    customTableConfig.paging = true;
    customTableConfig.lengthChange = false;
    customTableConfig.searching = false;
    customTableConfig.lengthMenu = [[5, 10, 25, 50, 100, -1], [5, 10, 25, 50, 100, "All"]];
    customTableConfig.pageLength = 20;
    //tableConfig.pagingType= "full_numbers";
    $(customTableId).DataTable(customTableConfig);
});

        