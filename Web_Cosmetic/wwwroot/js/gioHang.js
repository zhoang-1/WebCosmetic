document.querySelectorAll('.increase-btn').forEach(button => {
            button.addEventListener('click', function() {
                const input = this.parentElement.querySelector('.quantity-input');
                input.value = parseInt(input.value) + 1;
                updateCartSummary();
            });
        });
        
        document.querySelectorAll('.decrease-btn').forEach(button => {
            button.addEventListener('click', function() {
                const input = this.parentElement.querySelector('.quantity-input');
                if (parseInt(input.value) > 1) {
                    input.value = parseInt(input.value) - 1;
                    updateCartSummary();
                }
            });
        });
        
        // Xử lý xóa sản phẩm
        document.querySelectorAll('.remove-btn').forEach(button => {
            button.addEventListener('click', function() {
                const cartItem = this.closest('.cart-item');
                cartItem.remove();
                updateCartSummary();
                
                // Kiểm tra nếu giỏ hàng trống
                if (document.querySelectorAll('.cart-item').length === 0) {
                    showEmptyCart();
                }
            });
        });
        
        // Cập nhật tóm tắt đơn hàng
        function updateCartSummary() {
            // Trong thực tế, bạn sẽ tính toán dựa trên giá và số lượng sản phẩm
            // Ở đây chúng ta chỉ cập nhật số lượng sản phẩm
            const itemCount = document.querySelectorAll('.cart-item').length;
            const itemCountElement = document.querySelector('.summary-row .summary-label');
            itemCountElement.textContent = `Tạm tính (${itemCount} sản phẩm)`;
        }
        
        // Hiển thị giỏ hàng trống
        function showEmptyCart() {
            const cartContainer = document.querySelector('.cart-container');
            const emptyCartHTML = `
                <div class="empty-cart">
                    <div class="empty-cart-icon">
                        <i class="fas fa-shopping-cart"></i>
                    </div>
                    <h3 class="empty-cart-title">Giỏ hàng của bạn đang trống</h3>
                    <p class="empty-cart-message">Hãy khám phá các sản phẩm của chúng tôi và thêm vào giỏ hàng</p>
                    <a href="#" class="btn-shopping">Tiếp tục mua sắm</a>
                </div>
            `;
            cartContainer.innerHTML = emptyCartHTML;
        }
        
        // Xử lý mã giảm giá
        document.querySelector('.promo-btn').addEventListener('click', function() {
            const promoCode = document.querySelector('.promo-input').value;
            if (promoCode) {
                alert(`Mã giảm giá "${promoCode}" đã được áp dụng!`);
                // Trong thực tế, bạn sẽ gửi yêu cầu đến server để xác thực mã giảm giá
            } else {
                alert('Vui lòng nhập mã giảm giá');
            }
        });