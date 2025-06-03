document.addEventListener("DOMContentLoaded", function () {
    // Your existing basket toggle code
    var basketToggle = document.getElementById("basketToggle");
    var basketDropdown = document.getElementById("basketDropdown");

    basketToggle?.addEventListener("click", function (event) {
        event.preventDefault();
        basketDropdown.classList.toggle("active");

        // NEW: Toggle between icons
        const defaultIcon = this.querySelector(".icon-default");
        const activeIcon = this.querySelector(".icon-active");

        if (basketDropdown.classList.contains("active")) {
            defaultIcon.style.display = "none";
            activeIcon.style.display = "block";
        } else {
            defaultIcon.style.display = "block";
            activeIcon.style.display = "none";
        }
    });

    // Your existing payment button code
    const payNowButton = document.getElementById("payNowButton");
    if (payNowButton) {
        payNowButton.addEventListener("click", function (event) {
            event.preventDefault();
            window.location.href = "/Payment";
        });
    }


});