document.querySelectorAll('.menu-item').forEach(item => {
            item.addEventListener('click', function() {
                document.querySelectorAll('.menu-item').forEach(i => {
                    i.classList.remove('active');
                });
                this.classList.add('active');
            });
        });



        // Copy promotion code
        document.querySelectorAll('.btn-copy').forEach(btn => {
            btn.addEventListener('click', function() {
                const promotionCode = this.closest('.promotion-card').querySelector('.promotion-code').textContent;
                navigator.clipboard.writeText(promotionCode).then(() => {
                    const originalHTML = this.innerHTML;
                    this.innerHTML = '<i class="fas fa-check"></i>';
                    this.style.background = '#28a745';
                    this.style.color = 'white';
                    
                    setTimeout(() => {
                        this.innerHTML = originalHTML;
                        this.style.background = '';
                        this.style.color = '';
                    }, 2000);
                });
            });
        });

        // Edit promotion
        document.querySelectorAll('.btn-edit').forEach(btn => {
            btn.addEventListener('click', function() {
                const promotionTitle = this.closest('.promotion-card').querySelector('.promotion-title').textContent;
                alert(`Chỉnh sửa khuyến mãi: ${promotionTitle}`);
                // In a real application, you would open an edit modal
            });
        });

        // Delete promotion
        document.querySelectorAll('.btn-delete').forEach(btn => {
            btn.addEventListener('click', function() {
                const promotionTitle = this.closest('.promotion-card').querySelector('.promotion-title').textContent;
                if (confirm(`Bạn có chắc muốn xóa khuyến mãi "${promotionTitle}"?`)) {
                    // In a real application, you would send a delete request
                    this.closest('.promotion-card').remove();
                }
            });
        });

        // Quick action cards
        document.querySelectorAll('.action-card').forEach(card => {
            card.addEventListener('click', function() {
                const actionTitle = this.querySelector('h4').textContent;
                alert(`Tạo khuyến mãi: ${actionTitle}`);
                // In a real application, you would open a specific creation form
            });
        });
document.addEventListener("DOMContentLoaded", function () {
    loadKhuyenMai();
});

async function loadKhuyenMai() {
    try {
        const response = await fetch('/admin/get-all-khuyen-mai');
        const data = await response.json();
        renderKhuyenMai(data);
    } catch (error) {
        console.error("Lỗi tải dữ liệu:", error);
    }
}

function renderKhuyenMai(list) {
    let html = "";

    list.forEach(function (km) {

        let status = "";
        let badgeClass = "";

        const now = new Date();
        const start = new Date(km.ngayBatDau);
        const end = new Date(km.ngayKetThuc);

        if (start > now) {
            status = "Sắp diễn ra";
            badgeClass = "badge-upcoming";
        }
        else if (end < now) {
            status = "Đã kết thúc";
            badgeClass = "badge-expired";
        }
        else {
            status = "Đang diễn ra";
            badgeClass = "badge-active";
        }

        html += `
<div class="promotion-card">

    <!-- Header -->
    <div class="promotion-header">
        <div>
            <div class="promotion-title">${km.tenKhuyenMai}</div>
            <div class="promotion-code">KM-${km.maKhuyenMai}</div>
        </div>

        <span class="promotion-badge ${badgeClass}">
            ${status}
        </span>
    </div>

    <!-- Content -->
    <div class="promotion-content">

        <div class="promotion-details">

            <div class="detail-item">
                <span class="detail-label">Loại</span>
                <span class="detail-value">${km.loaiKhuyenMai}</span>
            </div>

            <div class="detail-item">
                <span class="detail-label">Giá trị</span>
                <span class="detail-value discount-value">
                    ${(km.giaTri ?? 0).toLocaleString("vi-VN")}
                </span>
            </div>
            
            <div class="detail-item">
                <span class="detail-label">Bắt đầu</span>
                <span class="detail-value">${formatDate(km.ngayBatDau)}</span>
            </div>

            <div class="detail-item">
                <span class="detail-label">Kết thúc</span>
                <span class="detail-value">${formatDate(km.ngayKetThuc)}</span>
            </div>

        </div>

        <!-- Footer Actions -->
        <div class="promotion-footer">
            <div class="promotion-actions">
                <button class="btn-action btn-edit" data-id="${km.maKhuyenMai}">
                    <i class="fas fa-edit"></i>
            </button>

                <button class="btn-action btn-delete" data-id="${km.maKhuyenMai}">
                    <i class="fas fa-trash"></i>
                </button>
            </div>
        </div>

    </div>
</div>
`;

    });

    document.getElementById("promotionContainer").innerHTML = html;
}

function formatDate(dateStr) {
    const d = new Date(dateStr);
    return d.toLocaleDateString("vi-VN");
}
// Thêm mới Khuyến Mãi
document.getElementById("btnAddKhuyenMai").addEventListener("click", function () {
    const form = document.getElementById("formAddKhuyenMai");
    form.reset(); // reset form
    form.removeAttribute("data-edit-id"); // xóa id cũ nếu có

    document.getElementById("addKhuyenMaiLabel").innerText = "Thêm Khuyến Mãi Mới";

    const modal = new bootstrap.Modal(document.getElementById("addKhuyenMaiModal"));
    modal.show();
});

// Event delegation cho nút Edit (cho dynamic content)
document.addEventListener("click", function (e) {
    if (e.target.closest(".btn-edit")) {
        const btn = e.target.closest(".btn-edit");
        const id = btn.getAttribute("data-id");
        const form = document.getElementById("formAddKhuyenMai");

        // Gán id vào form để biết là update
        form.setAttribute("data-edit-id", id);

        document.getElementById("addKhuyenMaiLabel").innerText = "Cập Nhật Khuyến Mãi";

        // Load dữ liệu từ server và gán vào form
        fetch(`/admin/get-khuyen-mai/${id}`)
            .then(res => res.json())
            .then(data => {
                form.querySelector("[name='TenKhuyenMai']").value = data.tenKhuyenMai;
                form.querySelector("[name='MaSanPham']").value = data.maSanPham;
                form.querySelector("[name='LoaiKhuyenMai']").value = data.loaiKhuyenMai;
                form.querySelector("[name='GiaTri']").value = data.giaTri ?? "";
                form.querySelector("[name='SoLuong']").value = data.soLuong ?? "";
                form.querySelector("[name='NgayBatDau']").value = data.ngayBatDau.split("T")[0];
                form.querySelector("[name='NgayKetThuc']").value = data.ngayKetThuc.split("T")[0];

                // Hiển thị modal
                const modal = new bootstrap.Modal(document.getElementById("addKhuyenMaiModal"));
                modal.show();
            });
    }
});

// Lưu/Add hoặc Update
document.getElementById("btnSaveKhuyenMai").addEventListener("click", function () {
    const form = document.getElementById("formAddKhuyenMai");
    const formData = new FormData(form);

    const editId = form.getAttribute("data-edit-id"); // nếu có → update, nếu không → add
    const url = editId ? `/admin/update-khuyen-mai/${editId}` : "/admin/create-khuyen-mai";

    fetch(url, {
        method: "POST",
        body: formData
    })
        .then(res => res.json())
        .then(res => {
            if (res.success) {
                alert(editId ? "Cập nhật thành công!" : "Thêm thành công!");

                const modal = bootstrap.Modal.getInstance(
                    document.getElementById("addKhuyenMaiModal")
                );
                modal.hide();

                location.reload();
            } else {
                alert("Lỗi: " + res.message);
            }
        });
});

// Xóa khuyến mãi
function deleteKhuyenMai(id) {
    if (!confirm("Bạn có chắc muốn xóa khuyến mãi này?")) return;

    fetch(`/admin/delete-khuyen-mai/${id}`, {
        method: "DELETE",
    })
        .then(res => res.json())
        .then(result => {
            if (result.success) {
                alert(result.message);

                // Remove thẻ promotion-card tương ứng
                const card = document.querySelector(`.btn-delete[data-id='${id}']`).closest(".promotion-card");
                if (card) card.remove();
            } else {
                alert("Lỗi: " + result.message);
            }
        })
        .catch(err => alert("Xảy ra lỗi khi xóa khuyến mãi!"));
}


// Gắn sự kiện cho nút delete
document.addEventListener("click", function (e) {
    if (e.target.closest(".btn-delete")) {
        const id = e.target.closest(".btn-delete").getAttribute("data-id");
        deleteKhuyenMai(id);
    }
});

