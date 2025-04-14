document.addEventListener("DOMContentLoaded", function () {
    var basketToggle = document.getElementById("basketToggle");
    var basketDropdown = document.getElementById("basketDropdown");

    basketToggle?.addEventListener("click", function (event) {
        event.preventDefault();
        basketDropdown.classList.toggle("active");
    });
});

document.addEventListener("DOMContentLoaded", function () {
    const payNowButton = document.getElementById("payNowButton");

    if (payNowButton) {
        payNowButton.addEventListener("click", function (event) {
            event.preventDefault();
            window.location.href = "/Payment";
        });
    }
});
