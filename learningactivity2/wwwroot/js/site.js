$(function () {
    // ask before logging out
    $('#logoutForm').on('submit', function (e) {
        e.preventDefault();
        var form = this;

        bootbox.confirm('Are you sure you want to log out?', function (result) {
            if (result) {
                form.submit();
            }
        });
    });
});