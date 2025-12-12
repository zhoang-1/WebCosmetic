document.getElementById('password').addEventListener('input', function() {
            const password = this.value;
            const strengthBar = document.getElementById('passwordStrengthBar');
            let strength = 0;
            
            // Check password length
            if (password.length >= 8) strength += 25;
            
            // Check for lowercase letters
            if (/[a-z]/.test(password)) strength += 25;
            
            // Check for uppercase letters
            if (/[A-Z]/.test(password)) strength += 25;
            
            // Check for numbers
            if (/[0-9]/.test(password)) strength += 25;
            
            // Update strength bar
            strengthBar.style.width = strength + '%';
            
            // Update color based on strength
            if (strength < 50) {
                strengthBar.style.backgroundColor = '#dc3545'; // Red
            } else if (strength < 75) {
                strengthBar.style.backgroundColor = '#ffc107'; // Yellow
            } else {
                strengthBar.style.backgroundColor = '#28a745'; // Green
            }
        });
        
        // Form validation
document.getElementById('registerForm').addEventListener('submit', function (e) {
    e.preventDefault();

    const hovaten = document.getElementById('hovaten').value;
    const username = document.getElementById('username').value;
    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;
    const confirmPassword = document.getElementById('confirmPassword').value;

    if (password !== confirmPassword) {
        alert('Mật khẩu xác nhận không khớp!');
        return;
    }

    // Lấy token từ form
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    // Gửi request POST
    fetch('/account/RegisterSystem', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded'
        },
        credentials: 'same-origin', // gửi cookie cùng request
        body: new URLSearchParams({
            __RequestVerificationToken: token, // token bắt buộc
            hovaten: hovaten,
            username: username,
            email: email,
            password: password
        }).toString()
    })
        .then(async res => {
            const text = await res.text();
            if (!res.ok) {
                console.error('❌ Lỗi server:', res.status, text);
                throw new Error(`Request failed (${res.status})`);
            }
            return JSON.parse(text);
        })
        .then(data => {
            alert(data.message); // hiện thông báo
            if (data.status === 'success') {
                window.location.href = '/account/login'; // chuyển sang trang login
            }
        })
        .catch(err => console.error('⚠️ Lỗi fetch:', err));
});


