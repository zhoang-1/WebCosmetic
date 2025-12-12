document.querySelectorAll(".product-thumbnail").forEach((thumbnail) => {
        thumbnail.addEventListener("click", function () {
          // Xóa class active từ tất cả thumbnail
          document.querySelectorAll(".product-thumbnail").forEach((item) => {
            item.classList.remove("active");
          });

          // Thêm class active cho thumbnail được click
          this.classList.add("active");

          // Thay đổi hình ảnh chính
          const mainImage = document.getElementById("main-product-image");
          mainImage.src = this.getAttribute("data-image");
        });
      });

      // Xử lý tăng/giảm số lượng sản phẩm
      document
        .getElementById("increase-qty")
        .addEventListener("click", function () {
          const quantityInput = document.getElementById("product-quantity");
          quantityInput.value = parseInt(quantityInput.value) + 1;
        });

      document
        .getElementById("decrease-qty")
        .addEventListener("click", function () {
          const quantityInput = document.getElementById("product-quantity");
          if (parseInt(quantityInput.value) > 1) {
            quantityInput.value = parseInt(quantityInput.value) - 1;
          }
        });