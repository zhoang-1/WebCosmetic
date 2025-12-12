document.querySelectorAll('.menu-item').forEach(item => {
            item.addEventListener('click', function() {
                document.querySelectorAll('.menu-item').forEach(i => {
                    i.classList.remove('active');
                });
                this.classList.add('active');
            });
        });

        // Save settings functionality
        document.querySelectorAll('.btn-primary').forEach(btn => {
            btn.addEventListener('click', function() {
                const tabContent = this.closest('.tab-pane');
                const tabTitle = tabContent.querySelector('.section-title').textContent;
                
                // Show loading state
                const originalText = this.innerHTML;
                this.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang lưu...';
                this.disabled = true;
                
                setTimeout(() => {
                    this.innerHTML = originalText;
                    this.disabled = false;
                    alert(`Đã lưu cài đặt ${tabTitle} thành công!`);
                }, 1500);
            });
        });

        // File upload functionality
        document.querySelectorAll('.file-upload').forEach(upload => {
            upload.addEventListener('click', function() {
                const input = document.createElement('input');
                input.type = 'file';
                input.accept = 'image/*';
                input.onchange = function(e) {
                    if (e.target.files && e.target.files[0]) {
                        const reader = new FileReader();
                        reader.onload = function(e) {
                            alert('Đã tải lên hình ảnh thành công!');
                        };
                        reader.readAsDataURL(e.target.files[0]);
                    }
                };
                input.click();
            });
        });

        // System reboot confirmation
        document.querySelector('.btn-danger').addEventListener('click', function() {
            if (confirm('Bạn có chắc muốn khởi động lại hệ thống? Hệ thống sẽ tạm thời ngừng hoạt động trong vài phút.')) {
                this.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang khởi động lại...';
                this.disabled = true;
                
                setTimeout(() => {
                    alert('Hệ thống đã khởi động lại thành công!');
                    this.innerHTML = '<i class="fas fa-power-off"></i> Khởi Động Lại';
                    this.disabled = false;
                }, 3000);
            }
        });

        // Backup functionality
        document.querySelectorAll('.backup-card .btn-outline').forEach(btn => {
            btn.addEventListener('click', function() {
                const action = this.closest('.backup-card').querySelector('h5').textContent;
                
                this.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang xử lý...';
                this.disabled = true;
                
                setTimeout(() => {
                    this.innerHTML = this.innerHTML.replace('fa-spinner fa-spin', 'fa-check');
                    setTimeout(() => {
                        this.innerHTML = this.innerHTML.replace('fa-check', 'fa-download').replace('Đang xử lý...', 'Tạo Sao Lưu');
                        this.disabled = false;
                        alert(`${action} thành công!`);
                    }, 1000);
                }, 2000);
            });
        });

        // Color picker preview
        document.querySelector('input[type="color"]').addEventListener('input', function(e) {
            document.querySelector('.color-preview').style.backgroundColor = e.target.value;
        });

        // Tab persistence
        const settingsTabs = document.querySelectorAll('#settingsTabs .nav-link');
        settingsTabs.forEach(tab => {
            tab.addEventListener('click', function() {
                localStorage.setItem('activeSettingsTab', this.getAttribute('href'));
            });
        });

        // Restore active tab on page load
        document.addEventListener('DOMContentLoaded', function() {
            const activeTab = localStorage.getItem('activeSettingsTab');
            if (activeTab) {
                const tab = document.querySelector(`[href="${activeTab}"]`);
                if (tab) {
                    new bootstrap.Tab(tab).show();
                }
            }
        });