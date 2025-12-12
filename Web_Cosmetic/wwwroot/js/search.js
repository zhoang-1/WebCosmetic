document.querySelectorAll('.filter-option').forEach(option => {
            option.addEventListener('click', function() {
                // Remove active class from siblings
                this.parentElement.querySelectorAll('.filter-option').forEach(sibling => {
                    sibling.classList.remove('active');
                });
                // Add active class to clicked option
                this.classList.add('active');
            });
        });
        
        // Search functionality
        document.querySelector('.search-box .btn').addEventListener('click', function() {
            const searchTerm = document.querySelector('.search-box input').value;
            if (searchTerm.trim() !== '') {
                alert(`Đang tìm kiếm: "${searchTerm}"`);
                // In a real application, you would submit the search form here
            }
        });
        
        // Allow pressing Enter to search
        document.querySelector('.search-box input').addEventListener('keypress', function(e) {
            if (e.key === 'Enter') {
                document.querySelector('.search-box .btn').click();
            }
        });