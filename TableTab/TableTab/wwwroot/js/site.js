(function () {
    if (typeof window.MenuHandler !== 'function') {
        class MenuHandler {
            constructor(categoryDetailsContainerId, menuContainerSelector) {
                this.categoryDetailsContainer = document.getElementById(categoryDetailsContainerId);
                this.menuContainer = document.querySelector(menuContainerSelector);
                this.basketElementsReady = false;

                this.basket = this.loadBasket();
                this.initMenuScroller();
                this.showCategory('sushi');
                //this.attachScrollEventListeners();
            }

            attachScrollEventListeners() {
                const addToBasketButtons = document.querySelectorAll(".add-to-basket-btn");
                addToBasketButtons.forEach(button => {
                    button.addEventListener("click", this.addItemToBasket.bind(this));
                });
            }

            enableBasketHandlers(basketItemsId, basketTotalId, totalAmountId, checkoutBtnId, orderButtonId, orderMessageId, payNowButtonId) {
                this.basketItemsList = document.getElementById(basketItemsId);
                this.basketTotal = document.getElementById(basketTotalId);
                this.totalAmount = document.getElementById(totalAmountId);
                this.checkoutBtn = document.getElementById(checkoutBtnId);
                this.orderButton = document.getElementById(orderButtonId);
                this.orderMessage = document.getElementById(orderMessageId);
                this.payNowButton = document.getElementById(payNowButtonId);

                this.updateBasketDisplay();
                this.attachBasketEventListeners();
                this.basketElementsReady = true;
            }

            attachBasketEventListeners() {
                if (this.checkoutBtn) this.checkoutBtn.addEventListener("click", this.checkout.bind(this));
                if (this.orderButton) {
                    this.orderButton.addEventListener("click", this.handleOrderNow.bind(this));
                }
                if (this.payNowButton) this.payNowButton.addEventListener("click", this.handlePayNow.bind(this));

                const clearBasketButton = document.querySelector(".clear-basket-btn");
                if (clearBasketButton) clearBasketButton.addEventListener("click", this.clearBasket.bind(this));
            }

            handleOrderNow() {
                fetch("/Basket?handler=SyncBasket", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(this.basket)
                })
                    .then(response => {
                        if (response.ok) {
                            console.log("🛒 [handleOrderNow] Basket synced. Preparing form...");

                            sessionStorage.removeItem('foodOrderBasket');

                            const qr = new URLSearchParams(window.location.search).get("qr");

                            const form = document.createElement("form");
                            form.method = "POST";
                            form.action = qr ? `/Basket?qr=${encodeURIComponent(qr)}` : "/Basket";

                            // Optional: include QR in form data too (if backend reads from body)
                            if (qr) {
                                const input = document.createElement("input");
                                input.type = "hidden";
                                input.name = "qr";
                                input.value = qr;
                                form.appendChild(input);
                            }

                            console.log(`📨 [handleOrderNow] Submitting form to backend with QR: ${qr}`);
                            document.body.appendChild(form);
                            form.submit();
                        } else {
                            alert("Failed to sync basket with server.");
                        }
                    });
            }


            handlePayNow(event) {
                event.preventDefault();
                window.location.href = "/Payment";
            }

            addItemToBasket(event) {
                const button = event.target;
                const name = button.dataset.name;
                const price = parseFloat(button.dataset.price);

                console.log("Adding to basket:", name, price);

                const existingIndex = this.basket.findIndex(i =>
                    (i.ItemName ?? i.Name) === name
                );



                if (existingIndex > -1) {
                    this.basket[existingIndex].itemQuantity = (this.basket[existingIndex].itemQuantity || 0) + 1;
                } else {
                    this.basket.push({
                        ItemName: name,
                        ItemPrice: price,
                        ItemQuantity: 1
                    });

                }

                this.saveBasket();

                fetch("/Basket?handler=SyncBasket", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(this.basket)
                }).then(() => {
                    // ✅ Just refresh the whole page (Index) after sync
                    window.location.reload();
                });


            }



            removeItemFromBasket(ItemName) {
                this.basket = this.basket.filter(i => i.ItemName !== ItemName);
                this.saveBasket();
                if (this.basketElementsReady) this.updateBasketDisplay();
            }

            clearBasket() {
                this.basket = [];
                this.saveBasket();
                if (this.basketElementsReady) this.updateBasketDisplay();
            }

            updateBasketDisplay() {
                if (!this.basketItemsList || !this.basketTotal || !this.totalAmount || !this.checkoutBtn) return;

                this.basketItemsList.innerHTML = '';

                if (this.basket.length > 0) {
                    this.basket.forEach(item => {
                        const listItem = document.createElement('li');
                        listItem.classList.add('basket-item');
                        listItem.innerHTML = `
                            <span class="item-name">${item.ItemName}</span>
                            <span class="item-quantity">x${item.ItemQuantity}</span>
                            <span class="item-price">$${(item.ItemPrice * item.ItemQuantity).toFixed(2)}</span>
                            <button class="remove-item-btn" data-name="${item.ItemName}">Remove</button>                    
                        `;
                        this.basketItemsList.appendChild(listItem);
                    });

                    this.basketItemsList.querySelectorAll(".remove-item-btn").forEach(button => {
                        button.addEventListener("click", e => this.removeItemFromBasket(e.target.dataset.name));
                    });

                    const total = this.basket.reduce((sum, item) => sum + item.ItemPrice * item.ItemQuantity, 0);
                    this.totalAmount.textContent = `$${total.toFixed(2)}`;
                    this.basketTotal.style.display = 'flex';
                    this.checkoutBtn.style.display = 'block';
                } else {
                    const emptyMessage = document.createElement('li');
                    emptyMessage.classList.add('empty-basket-message');
                    emptyMessage.textContent = 'Your basket is empty.';
                    this.basketItemsList.appendChild(emptyMessage);
                    this.basketTotal.style.display = 'none';
                    this.checkoutBtn.style.display = 'none';
                }
            }

            loadBasket() {
                const stored = sessionStorage.getItem('foodOrderBasket');
                return stored ? JSON.parse(stored) : [];
            }


            saveBasket() {
                sessionStorage.setItem('foodOrderBasket', JSON.stringify(this.basket));
            }


            showCategory(categoryId) {
                if (!this.categoryDetailsContainer) return;
                this.categoryDetailsContainer.querySelectorAll('.category-details').forEach(d => d.style.display = 'none');
                const selected = this.categoryDetailsContainer.querySelector(`#${categoryId}`);
                if (selected) selected.style.display = 'block';
            }

            initMenuScroller() {
                if (!this.menuContainer) return;
                this.originalItems = Array.from(this.menuContainer.querySelectorAll('.scroll-item:not(.clone)'));
                if (!this.originalItems.length) return;

                const first = this.originalItems[0];
                const style = window.getComputedStyle(first);
                this.itemWidth = first.offsetWidth + parseInt(style.marginLeft) + parseInt(style.marginRight);
                this.itemCount = this.originalItems.length;
                this.isJumping = false;

                this.setupClones();
                this.setInitialScroll();
                this.addScrollListener();
            }

            setupClones() {
                this.menuContainer.querySelectorAll('.clone').forEach(el => el.remove());
                this.originalItems.slice().reverse().forEach(item => {
                    const clone = item.cloneNode(true);
                    clone.classList.add('clone');
                    this.menuContainer.insertBefore(clone, this.menuContainer.firstChild);
                });
                this.originalItems.forEach(item => {
                    const clone = item.cloneNode(true);
                    clone.classList.add('clone');
                    this.menuContainer.appendChild(clone);
                });
            }

            setInitialScroll() {
                this.menuContainer.scrollLeft = this.itemCount * this.itemWidth;
            }

            addScrollListener() {
                this.menuContainer.addEventListener('scroll', () => {
                    if (this.isJumping) return;
                    const scrollLeft = this.menuContainer.scrollLeft;
                    const sectionWidth = this.itemCount * this.itemWidth;
                    if (scrollLeft < sectionWidth * 0.5) {
                        this.jumpToMiddle(scrollLeft + sectionWidth);
                    } else if (scrollLeft > sectionWidth * 1.5) {
                        this.jumpToMiddle(scrollLeft - sectionWidth);
                    }
                });
            }

            jumpToMiddle(newScrollLeft) {
                this.isJumping = true;
                this.menuContainer.scrollTo({ left: newScrollLeft, behavior: 'auto' });
                setTimeout(() => { this.isJumping = false; }, 50);
            }
        }

        // Assign to global scope
        window.MenuHandler = MenuHandler;
    }
})();


function showTab(tabId, buttonId) {
    const tab = document.getElementById(tabId);
    const button = document.getElementById(buttonId);
    const allDetails = document.querySelectorAll('.detail-lists');
    const allButtons = document.querySelectorAll('.tab-content');

    const isActive = tab.style.display === 'block';
    allDetails.forEach(d => d.style.display = 'none');
    allButtons.forEach(b => b.style.textDecoration = 'none');

    if (isActive) {
        tab.style.display = 'none';
        button.style.textDecoration = 'none';
    } else {
        tab.style.display = 'block';
        button.style.textDecoration = 'underline';
    }
}


window.addEventListener("DOMContentLoaded", () => {
    if (document.body.dataset.page === 'menu') {
        window.menuHandler = new MenuHandler('categoryDetails', '.scroll-container');
        window.menuHandler.attachScrollEventListeners(); 
        setTimeout(() => {
            window.menuHandler.enableBasketHandlers(
                'basketItems',
                'basketTotalDisplay',
                'totalAmountValue',
                'checkoutButton',
                'orderNowButton',
                'orderMessageArea',
                'payNowBtn'
            );
        }, 50); 
    }
});
