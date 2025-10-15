window.addEventListener('DOMContentLoaded', function () {
        var alert = document.getElementById('auto-hide-alert');
        if (alert) {
            setTimeout(function () {
                alert.style.transition = 'opacity 0.6s';
                alert.style.opacity = '0';
                setTimeout(function(){
                    alert.style.display = 'none';
                }, 600);
            }, 5000);
        }
    });