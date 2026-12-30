document.addEventListener("DOMContentLoaded", function () {

    const searchInput =
        document.getElementById("serviceOrderSearch");

    const statusFilter =
        document.getElementById("serviceOrderStatusFilter");

    const typeFilter =
        document.getElementById("serviceOrderTypeFilter");

    const resetButton =
        document.getElementById("resetServiceOrderFilters");

    const table =
        document.getElementById("serviceOrdersTable");

    const resultCount =
        document.getElementById("serviceOrdersResultCount");

    const noResults =
        document.getElementById("noServiceOrdersResults");

    if (!table) {
        return;
    }

    const rows = table.querySelectorAll("tbody tr");


    // Filter service orders

    function filterServiceOrders() {

        const searchValue =
            searchInput.value.toLowerCase().trim();

        const selectedStatus = statusFilter.value;
        const selectedType = typeFilter.value;

        let visibleCount = 0;

        rows.forEach(function (row) {

            const rowText = row.textContent.toLowerCase();

            const rowStatus = row.dataset.status;
            const rowType = row.dataset.serviceType;

            const matchesSearch =
                rowText.includes(searchValue);

            const matchesStatus =
                selectedStatus === "" ||
                rowStatus === selectedStatus;

            const matchesType =
                selectedType === "" ||
                rowType === selectedType;

            const isVisible =
                matchesSearch &&
                matchesStatus &&
                matchesType;

            row.hidden = !isVisible;

            if (isVisible) {
                visibleCount++;
            }
        });

        resultCount.textContent =
            `מציג ${visibleCount} מתוך ${rows.length} הזמנות שירות`;

        noResults.hidden = visibleCount !== 0;
    }


    // Reset filters

    function resetServiceOrderFilters() {

        searchInput.value = "";
        statusFilter.value = "";
        typeFilter.value = "";

        filterServiceOrders();
    }


    // Event listeners

    searchInput.addEventListener(
        "input",
        filterServiceOrders
    );

    statusFilter.addEventListener(
        "change",
        filterServiceOrders
    );

    typeFilter.addEventListener(
        "change",
        filterServiceOrders
    );

    resetButton.addEventListener(
        "click",
        resetServiceOrderFilters
    );

});