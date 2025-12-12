document.querySelectorAll('.view-btn').forEach(btn => {
            btn.addEventListener('click', function() {
                // Remove active class from all buttons
                document.querySelectorAll('.view-btn').forEach(b => {
                    b.classList.remove('active');
                });
                // Add active class to clicked button
                this.classList.add('active');
                
                // Show/hide views
                const view = this.getAttribute('data-view');
                const gridView = document.getElementById('gridView');
                const tableView = document.getElementById('tableView');
                
                if (view === 'grid') {
                    gridView.classList.remove('d-none');
                    tableView.classList.add('d-none');
                } else {
                    gridView.classList.add('d-none');
                    tableView.classList.remove('d-none');
                }
            });
        });

        // Menu active state
        document.querySelectorAll('.menu-item').forEach(item => {
            item.addEventListener('click', function() {
                document.querySelectorAll('.menu-item').forEach(i => {
                    i.classList.remove('active');
                });
                this.classList.add('active');
            });
        });

        // Add customer button
        document.querySelector('.btn-primary').addEventListener('click', function() {
            alert('Chức năng thêm khách hàng mới sẽ được mở');
            // In a real application, you would open a modal or redirect to add customer page
        });

        // View customer details
        document.querySelectorAll('.btn-view').forEach(btn => {
            btn.addEventListener('click', function() {
                const customerName = this.closest('tr').querySelector('h6').textContent;
                alert(`Xem chi tiết khách hàng: ${customerName}`);
                // In a real application, you would open a customer details modal
            });
        });

        // Delete customer functionality
        document.querySelectorAll('.btn-delete').forEach(btn => {
            btn.addEventListener('click', function() {
                const customerName = this.closest('tr').querySelector('h6').textContent;
                if (confirm(`Bạn có chắc muốn xóa khách hàng ${customerName}?`)) {
                    // In a real application, you would send a delete request
                    this.closest('tr').remove();
                }
            });
        });