const profileTabs = document.querySelectorAll('#profileTabs .nav-link');
        profileTabs.forEach(tab => {
            tab.addEventListener('click', function() {
                localStorage.setItem('activeProfileTab', this.getAttribute('href'));
            });
        });

        // Restore active tab on page load
        document.addEventListener('DOMContentLoaded', function() {
            const activeTab = localStorage.getItem('activeProfileTab');
            if (activeTab) {
                const tab = document.querySelector(`[href="${activeTab}"]`);
                if (tab) {
                    new bootstrap.Tab(tab).show();
                }
            }
        });

        // Save profile information
        document.querySelectorAll('.btn-primary').forEach(btn => {
            if (btn.textContent.includes('Cập nhật')) {
                btn.addEventListener('click', function() {
                    const originalText = this.innerHTML;
                    this.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Đang lưu...';
                    
                    setTimeout(() => {
                        this.innerHTML = originalText;
                        alert('Thông tin đã được cập nhật thành công!');
                    }, 1500);
                });
            }
        });

        // Address actions
        document.querySelectorAll('.address-actions .btn').forEach(btn => {
            btn.addEventListener('click', function() {
                const action = this.querySelector('i').className;
                const addressTitle = this.closest('.address-card').querySelector('.address-title').textContent;
                
                if (action.includes('trash')) {
                    if (confirm(`Bạn có chắc muốn xóa địa chỉ "${addressTitle}"?`)) {
                        this.closest('.col-md-6').remove();
                    }
                } else if (action.includes('star')) {
                    // Remove default from all addresses
                    document.querySelectorAll('.address-card').forEach(card => {
                        card.classList.remove('default');
                        const defaultBadge = card.querySelector('.address-default');
                        if (defaultBadge) {
                            defaultBadge.remove();
                        }
                    });
                    
                    // Add default to current address
                    const currentCard = this.closest('.address-card');
                    currentCard.classList.add('default');
                    const addressHeader = currentCard.querySelector('.address-header div:first-child');
                    const defaultBadge = document.createElement('span');
                    defaultBadge.className = 'address-default';
                    defaultBadge.textContent = 'Mặc định';
                    addressHeader.appendChild(defaultBadge);
                    
                    alert(`Đã đặt "${addressTitle}" làm địa chỉ mặc định`);
                }
            });
        });

        // Security toggle switches
        document.querySelectorAll('.form-check-input').forEach(switchEl => {
            switchEl.addEventListener('change', function() {
                const settingName = this.nextElementSibling.textContent.trim();
                const status = this.checked ? 'bật' : 'tắt';
                console.log(`Đã ${status} ${settingName}`);
            });
        });