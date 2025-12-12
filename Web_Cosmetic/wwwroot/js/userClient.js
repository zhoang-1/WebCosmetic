
        // Thêm hiệu ứng hover cho dropdown items
        document.querySelectorAll('.dropdown-item').forEach(item => {
            item.addEventListener('mouseenter', function() {
                this.style.transform = 'translateX(5px)';
            });
            
            item.addEventListener('mouseleave', function() {
                this.style.transform = 'translateX(0)';
            });
        });

        // Xử lý sự kiện đăng xuất
        document.querySelector('.dropdown-item.text-danger').addEventListener('click', function(e) {
            e.preventDefault();
            if (confirm('Bạn có chắc muốn đăng xuất?')) {
                // Thực hiện đăng xuất
                alert('Đã đăng xuất thành công!');
                // Chuyển hướng về trang chủ hoặc trang đăng nhập
                // window.location.href = '/login';
            }
        });
