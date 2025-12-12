document.addEventListener('DOMContentLoaded', function () {
    // View Toggle
    const viewButtons = document.querySelectorAll('.view-btn');
    const gridView = document.getElementById('gridView');
    const listView = document.getElementById('listView');

    viewButtons.forEach(button => {
        button.addEventListener('click', function () {
            const viewType = this.getAttribute('data-view');

            viewButtons.forEach(btn => btn.classList.remove('active'));
            this.classList.add('active');

            if (viewType === 'grid') {
                gridView.style.display = 'block';
                listView.style.display = 'none';
            } else {
                gridView.style.display = 'none';
                listView.style.display = 'block';
            }
        });
    });

    // Filter functionality
    const searchInput = document.getElementById('searchInput');
    const categoryFilter = document.getElementById('categoryFilter');
    const statusFilter = document.getElementById('statusFilter');
    const sortSelect = document.getElementById('sortSelect');

    function filterProducts() {
        const searchTerm = searchInput.value.toLowerCase();
        const category = categoryFilter.value;
        const status = statusFilter.value;

        document.querySelectorAll('.product-card, .product-list-card').forEach(card => {
            const title = card.querySelector('.product-title, .product-list-title').textContent.toLowerCase();
            const cardCategory = card.getAttribute('data-category');
            const cardStatus = card.getAttribute('data-status');

            const matchesSearch = title.includes(searchTerm);
            const matchesCategory = !category || cardCategory === category;
            const matchesStatus = !status || cardStatus === status;

            if (matchesSearch && matchesCategory && matchesStatus) {
                card.style.display = '';
                card.style.animation = 'fadeInUp 0.4s ease-out';
            } else {
                card.style.display = 'none';
            }
        });
    }

    [searchInput, categoryFilter, statusFilter].forEach(element => {
        element.addEventListener('input', filterProducts);
        element.addEventListener('change', filterProducts);
    });

    // Quick view functionality
    document.querySelectorAll('.btn-quickview, .btn-preview').forEach(btn => {
        btn.addEventListener('click', function () {
            // Implement quick view modal here
            alert('Quick view feature coming soon!');
        });
    });

    // Select all functionality
    const selectAllBtn = document.getElementById('selectAllBtn');
    if (selectAllBtn) {
        selectAllBtn.addEventListener('click', function () {
            const checkboxes = document.querySelectorAll('.product-checkbox');
            const allChecked = Array.from(checkboxes).every(checkbox => checkbox.checked);

            checkboxes.forEach(checkbox => {
                checkbox.checked = !allChecked;
            });

            this.innerHTML = allChecked ?
                '<i class="fas fa-check-square"></i> Chọn tất cả' :
                '<i class="fas fa-times"></i> Bỏ chọn tất cả';
        });
    }
});