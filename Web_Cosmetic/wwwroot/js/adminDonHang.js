document.querySelectorAll('.menu-item').forEach(item => {
            item.addEventListener('click', function() {
                document.querySelectorAll('.menu-item').forEach(i => {
                    i.classList.remove('active');
                });
                this.classList.add('active');
            });
        });

        // Status update functionality
        document.querySelectorAll('.btn-edit').forEach(btn => {
            btn.addEventListener('click', function() {
                const orderId = this.closest('tr').querySelector('.order-id').textContent;
                alert(`Chỉnh sửa trạng thái đơn hàng: ${orderId}`);
                // In a real application, you would open an edit modal
            });
        });

        // Delete order functionality
        document.querySelectorAll('.btn-delete').forEach(btn => {
            btn.addEventListener('click', function() {
                const orderId = this.closest('tr').querySelector('.order-id').textContent;
                if (confirm(`Bạn có chắc muốn xóa đơn hàng ${orderId}?`)) {
                    // In a real application, you would send a delete request
                    this.closest('tr').remove();
                }
            });
        });

        // Export functionality
        document.querySelector('.btn-outline').addEventListener('click', function() {
            alert('Đang xuất dữ liệu đơn hàng ra file Excel...');
        });