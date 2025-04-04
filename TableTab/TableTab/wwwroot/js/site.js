// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.addEventListener("DOMContentLoaded", function () {
    var basketToggle = document.getElementById("basketToggle");
    var basketDropdown = document.getElementById("basketDropdown");

    basketToggle.addEventListener("click", function (event) {
        event.preventDefault();
        basketDropdown.classList.toggle("active");
    });
});
document.addEventListener("DOMContentLoaded", function () {
    const orderButton = document.getElementById("orderNowButton");
    const orderMessage = document.getElementById("orderMessage");

    orderButton.addEventListener("click", function () {
        orderMessage.textContent = "Your order is being prepared.";
        orderMessage.style.display = "block"; // Show the message
    });
});
document.addEventListener("DOMContentLoaded", function () {
    // Get the Pay Now button
    const payNowButton = document.getElementById("payNowButton");

    if (payNowButton) {
        payNowButton.addEventListener("click", function (event) {
            event.preventDefault(); // Prevents default anchor behavior
            window.location.href = "/Payment"; // Redirects to the Payment page
        });
    }
});

