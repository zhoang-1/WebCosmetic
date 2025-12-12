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

        // Create post button
        document.querySelector('.btn-primary').addEventListener('click', function() {
            alert('Mở trình soạn thảo bài viết mới');
            // In a real application, you would open a rich text editor
        });

        // Edit post
        document.querySelectorAll('.btn-edit').forEach(btn => {
            btn.addEventListener('click', function() {
                const postTitle = this.closest('.post-card').querySelector('.post-title').textContent;
                alert(`Chỉnh sửa bài viết: ${postTitle}`);
                // In a real application, you would open an edit modal
            });
        });

        // Delete post
        document.querySelectorAll('.btn-delete').forEach(btn => {
            btn.addEventListener('click', function() {
                const postTitle = this.closest('.post-card').querySelector('.post-title').textContent;
                if (confirm(`Bạn có chắc muốn xóa bài viết "${postTitle}"?`)) {
                    // In a real application, you would send a delete request
                    this.closest('.post-card').remove();
                }
            });
        });

        // Quick action cards
        document.querySelectorAll('.action-card').forEach(card => {
            card.addEventListener('click', function() {
                const actionTitle = this.querySelector('h4').textContent;
                alert(`Mở tính năng: ${actionTitle}`);
                // In a real application, you would navigate to the corresponding section
            });
        });