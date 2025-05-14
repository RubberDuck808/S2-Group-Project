document.addEventListener("DOMContentLoaded", function () {
    const basketToggle = document.getElementById("basketToggle");
    const basketDropdown = document.getElementById("basketDropdown");

    basketToggle?.addEventListener("click", function (event) {
        event.preventDefault();
        basketDropdown.classList.toggle("active");

        // 🔁 If basket just opened and MenuHandler is ready, bind basket logic
        const nowVisible = basketDropdown.classList.contains("active");

        if (nowVisible && window.menuHandler && !window.menuHandler.basketElementsReady) {
            window.menuHandler.enableBasketHandlers(
                'basketItems',
                'basketTotalDisplay',
                'totalAmountValue',
                'checkoutButton',
                'orderNowBtn',
                'orderMessageArea',
                'payNowBtn'
            );
        }
    });

    const payNowButton = document.getElementById("payNowButton");

    payNowButton?.addEventListener("click", function (event) {
        event.preventDefault();
        window.location.href = "/Payment";
    });
});
