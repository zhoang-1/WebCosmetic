function token() {
    return $('input[name=__RequestVerificationToken]').val();
}
function loginAccount(userInput) {
    userInput.__RequestVerificationToken = token();
    $.ajax({
        type: "POST",
        url: "/Account/LoginToSystem",
        data: userInput,
        dataType: 'json',
        success: function (res) {
            if (res.status === 'success') {
                location.href = '/';
            }
            else {
                Swal.fire({
                    icon: "error",
                    title: "Lỗi đăng nhập",
                    text: res.message
                });
            }
        },
        error: function () {
            var x = 3;
        }
    });
}
function forgotPassword(email) {
    $.ajax({
        type: "POST",
        url: "/Account/ForgotPasswordSystem",
        data: {
            __RequestVerificationToken: token(),
            email: email
        },
        dataType: 'json',
        success: function (res) {
            if (res.status === 'success') {
                Swal.fire({
                    icon: "success",
                    title: "Thành công",
                    text: "Liên kết đặt lại mật khẩu đã được gửi tới email của bạn."
                });
                $('#forgot_form')[0].reset();
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Lỗi",
                    text: res.message
                });
            }
        },
        error: function () {
            Swal.fire({
                icon: "error",
                title: "Lỗi hệ thống",
                text: "Không thể kết nối đến máy chủ!"
            });
        }
    });
}
//document.addEventListener("DOMContentLoaded", function () {

//    //Login form
//    $(document).off('submit', '#login_form');
//    $(document).on('submit', '#login_form', function (e) {
//        e.preventDefault();
//        loginAccount({
//            username: $('#username').val(),
//            password: $('#password').val()
//        });
//    });
//});
$(document).ready(function () {

    // Submit login form
    $(document).on('submit', '#login_form', function (e) {
        e.preventDefault();
        loginAccount({
            username: $('#username').val(),
            password: $('#password').val()
        });
    });

    // Submit forgot password form
    $(document).on('submit', '#forgot_form', function (e) {
        e.preventDefault();
        forgotPassword($('#email').val());
    });

    // Toggle giữa login và forgot password
    $('#show-forgot').click(function (e) {
        e.preventDefault();
        $('#login-section').hide();
        $('#forgot-section').fadeIn(200);
    });

    $('#back-login').click(function (e) {
        e.preventDefault();
        $('#forgot-section').hide();
        $('#login-section').fadeIn(200);
    });
});