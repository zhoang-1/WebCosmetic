        document.addEventListener('DOMContentLoaded', function() {
            // Revenue Line Chart
            const revenueCtx = document.getElementById('revenueChart').getContext('2d');
            const revenueChart = new Chart(revenueCtx, {
                type: 'line',
                data: {
                    labels: ['Tháng 10', 'Tháng 11', 'Tháng 12', 'Tháng 1', 'Tháng 2', 'Tháng 3'],
                    datasets: [{
                        label: 'Doanh Thu (Triệu VNĐ)',
                        data: [185, 210, 245, 220, 235, 258],
                        borderColor: '#e83e8c',
                        backgroundColor: 'rgba(232, 62, 140, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: false
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            grid: {
                                drawBorder: false
                            }
                        },
                        x: {
                            grid: {
                                display: false
                            }
                        }
                    }
                }
            });

            // Revenue Pie Chart
            const revenuePieCtx = document.getElementById('revenuePieChart').getContext('2d');
            const revenuePieChart = new Chart(revenuePieCtx, {
                type: 'doughnut',
                data: {
                    labels: ['Chăm Sóc Da', 'Trang Điểm', 'Chăm Sóc Tóc', 'Nước Hoa', 'Khác'],
                    datasets: [{
                        data: [45, 25, 15, 10, 5],
                        backgroundColor: [
                            '#e83e8c',
                            '#ff6b9d',
                            '#ffc2d9',
                            '#6c757d',
                            '#dee2e6'
                        ],
                        borderWidth: 0
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom'
                        }
                    }
                }
            });

            // Orders Chart
            const ordersCtx = document.getElementById('ordersChart').getContext('2d');
            const ordersChart = new Chart(ordersCtx, {
                type: 'bar',
                data: {
                    labels: ['Chờ Xử Lý', 'Đang Xử Lý', 'Đang Giao', 'Đã Giao', 'Đã Hủy'],
                    datasets: [{
                        label: 'Số Lượng',
                        data: [48, 156, 89, 924, 31],
                        backgroundColor: [
                            '#ffc107',
                            '#17a2b8',
                            '#6f42c1',
                            '#28a745',
                            '#dc3545'
                        ],
                        borderWidth: 0
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: false
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            grid: {
                                drawBorder: false
                            }
                        },
                        x: {
                            grid: {
                                display: false
                            }
                        }
                    }
                }
            });

            // Customers Chart
            const customersCtx = document.getElementById('customersChart').getContext('2d');
            const customersChart = new Chart(customersCtx, {
                type: 'line',
                data: {
                    labels: ['Tuần 1', 'Tuần 2', 'Tuần 3', 'Tuần 4'],
                    datasets: [{
                        label: 'Khách Hàng Mới',
                        data: [32, 45, 38, 41],
                        borderColor: '#17a2b8',
                        backgroundColor: 'rgba(23, 162, 184, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.4
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            display: false
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            grid: {
                                drawBorder: false
                            }
                        },
                        x: {
                            grid: {
                                display: false
                            }
                        }
                    }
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

        // Refresh button
        document.querySelector('.btn-primary').addEventListener('click', function() {
            this.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang tải...';
            setTimeout(() => {
                this.innerHTML = '<i class="fas fa-sync"></i> Làm Mới';
                alert('Dữ liệu đã được cập nhật!');
            }, 1500);
        });

        // Export functionality
        document.querySelectorAll('.btn-outline').forEach(btn => {
            if (btn.textContent.includes('Tải về')) {
                btn.addEventListener('click', function() {
                    const reportTitle = this.closest('.report-card').querySelector('.report-title').textContent;
                    alert(`Đang tải về: ${reportTitle}`);
                });
            }
        });