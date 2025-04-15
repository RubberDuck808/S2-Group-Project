
//class MenuHandler {
//    constructor(categoryDetailsContainerId, basketItemsListId, basketTotalId, totalAmountId, checkoutBtnId, menuContainerSelector, orderButtonId, orderMessageId, payNowButtonId) {
//        this.categoryDetailsContainer = document.getElementById(categoryDetailsContainerId);
//        this.basketItemsList = document.getElementById(basketItemsListId);
//        this.basketTotal = document.getElementById(basketTotalId);
//        this.totalAmount = document.getElementById(totalAmountId);
//        this.checkoutBtn = document.getElementById(checkoutBtnId);
//        this.menuContainer = document.querySelector(menuContainerSelector);
//        this.orderButton = document.getElementById(orderButtonId);
//        this.orderMessage = document.getElementById(orderMessageId);
//        this.payNowButton = document.getElementById(payNowButtonId);
//        this.basket = this.loadBasket();
//        this.updateBasketDisplay();
//        this.initMenuScroller();
//        this.attachEventListeners();
//        this.showCategory('sushi'); // Show the first category by default
//    }

//    initMenuScroller() {
//        if (!this.menuContainer) return;

//        this.originalItems = Array.from(this.menuContainer.querySelectorAll('.menu-item:not(.clone)'));
//        this.itemCount = this.originalItems.length;
//        if (this.originalItems.length > 0) {
//            this.itemWidth = this.originalItems[0].offsetWidth + 20;
//            this.isJumping = false;
//            this.setupClones();
//            this.setInitialScroll();
//            this.addScrollListener();
//        }
//    }

//    setupClones() {
//        const items = this.originalItems;

//        items.slice().reverse().forEach(item => {
//            const clone = item.cloneNode(true);
//            clone.classList.add('clone');
//            this.menuContainer.insertBefore(clone, this.menuContainer.firstChild);
//        });

//        items.forEach(item => {
//            const clone = item.cloneNode(true);
//            clone.classList.add('clone');
//            this.menuContainer.appendChild(clone);
//        });
//    }

//    setInitialScroll() {
//        this.menuContainer.scrollLeft = this.itemCount * this.itemWidth;
//    }

//    addScrollListener() {
//        this.menuContainer.addEventListener('scroll', () => {
//            if (this.isJumping) return;

//            const scrollLeft = this.menuContainer.scrollLeft;
//            const sectionWidth = this.itemCount * this.itemWidth;

//            if (scrollLeft < sectionWidth * 0.5) {
//                this.jumpToMiddle(scrollLeft + sectionWidth);
//            } else if (scrollLeft > sectionWidth * 1.5) {
//                this.jumpToMiddle(scrollLeft - sectionWidth);
//            }
//        });
//    }

//    jumpToMiddle(newScrollLeft) {
//        this.isJumping = true;
//        this.menuContainer.scrollLeft = newScrollLeft;

//        setTimeout(() => {
//            this.isJumping = false;
//        }, 20);
//    }

//    attachEventListeners() {
//        const addToBasketButtons = document.querySelectorAll(".add-to-basket-btn");
//        addToBasketButtons.forEach(button => {
//            button.addEventListener("click", this.addItemToBasket.bind(this));
//        });

//        const clearBasketButton = document.querySelector(".clear-basket-btn");
//        if (clearBasketButton) {
//            clearBasketButton.addEventListener("click", this.clearBasket.bind(this));
//        }

//        if (this.checkoutBtn) {
//            this.checkoutBtn.addEventListener("click", this.checkout.bind(this));
//        }

//        if (this.orderButton && this.orderMessage) {
//            this.orderButton.addEventListener("click", this.handleOrderNow.bind(this));
//        }

//        if (this.payNowButton) {
//            this.payNowButton.addEventListener("click", this.handlePayNow.bind(this));
//        }
//    }

//    handleOrderNow() {
//        this.orderMessage.textContent = "Your order is being prepared.";
//        this.orderMessage.style.display = "block";
//    }

//    handlePayNow(event) {
//        event.preventDefault();
//        window.location.href = "/Payment";
//    }

//    showCategory(categoryId) {
//        if (!this.categoryDetailsContainer) return;
//        const allCategoryDetails = this.categoryDetailsContainer.querySelectorAll('.category-details');
//        allCategoryDetails.forEach(detail => {
//            detail.style.display = 'none';
//        });

//        const selectedCategory = this.categoryDetailsContainer.querySelector(`#${categoryId}`);
//        if (selectedCategory) {
//            selectedCategory.style.display = 'block';
//        }
//    }

//    showItemTab(tabId) {
//        const detailList = document.getElementById(tabId);
//        if (detailList) {
//            detailList.style.display = detailList.style.display === 'block' ? 'none' : 'block';
//        }
//        let allDetails = document.querySelectorAll('.detail-lists');
//        let tabButtons = document.querySelectorAll('.tab-content');
//        allDetails.forEach(detail => {
//            if (detail.id === tabId) {
//                detail.style.display = detail.style.display === 'block' ? 'none' : 'block';
//            } else {
//                detail.style.display = 'none';
//            }
//        });

//        tabButtons.forEach(button => {
//            const baseId = button.id.split('-')[1];
//            if (button.id === tabId) {
//                button.style.textDecoration = document.getElementById(tabId).style.display === 'block' ? 'underline' : 'none';
//            } else if (baseId && button.id.includes(baseId)) {
//                button.style.textDecoration = 'none';
//            }
//        });
//    }

//    addItemToBasket(event) {
//        const button = event.target;
//        const name = button.dataset.name;
//        const price = parseFloat(button.dataset.price);
//        const item = { name: name, price: price };

//        const existingItemIndex = this.basket.findIndex(basketItem => basketItem.name === item.name);
//        if (existingItemIndex > -1) {
//            this.basket[existingItemIndex].quantity++;
//        } else {
//            this.basket.push({ ...item, quantity: 1 });
//        }
//        this.saveBasket();
//        this.updateBasketDisplay();
//    }

//    removeItemFromBasket(itemName) {
//        const index = this.basket.findIndex(item => item.name === itemName);
//        if (index > -1) {
//            this.basket.splice(index, 1);
//            this.saveBasket();
//            this.updateBasketDisplay();
//        }
//    }

//    clearBasket() {
//        this.basket = [];
//        this.saveBasket();
//        this.updateBasketDisplay();
//    }


//    updateBasketDisplay() {
//        if (!this.basketItemsList || !this.basketTotal || !this.totalAmount || !this.checkoutBtn) return;

//        this.basketItemsList.innerHTML = '';

//        if (this.basket.length > 0) {
//            this.basket.forEach(item => {
//                const listItem = document.createElement('li');
//                listItem.classList.add('basket-item');
//                listItem.innerHTML = `
//                    <span class="item-name">${item.name}</span>
//                    <span class="item-quantity">x${item.quantity}</span>
//                    <span class="item-price">$${(item.price * item.quantity).toFixed(2)}</span>
//                    <button class="remove-item-btn" data-name="${item.name}">Remove</button>
//                `;
//                this.basketItemsList.appendChild(listItem);
//            });

//            const removeButtons = this.basketItemsList.querySelectorAll(".remove-item-btn");
//            removeButtons.forEach(button => {
//                button.addEventListener("click", (event) => {
//                    const itemName = event.target.dataset.name;
//                    this.removeItemFromBasket(itemName);
//                });
//            });

//            const total = this.basket.reduce((sum, item) => sum + (item.price * item.quantity), 0);
//            this.totalAmount.textContent = `$${total.toFixed(2)}`;
//            this.basketTotal.style.display = 'flex';
//            this.checkoutBtn.style.display = 'block';
//            const emptyMessage = this.basketItemsList.querySelector('.empty-basket-message');
//            if (emptyMessage) {
//                emptyMessage.remove();
//            }
//        } else {
//            const emptyMessage = document.createElement('li');
//            emptyMessage.classList.add('empty-basket-message');
//            emptyMessage.textContent = 'Your basket is empty.';
//            this.basketItemsList.appendChild(emptyMessage);
//            this.basketTotal.style.display = 'none';
//            this.checkoutBtn.style.display = 'none';
//        }
//    }

//    checkout() {
//        if (this.basket.length > 0) {
//            alert('Proceeding to checkout with items: ' + JSON.stringify(this.basket));
//            // In a real application, you would send the basket data to the server.
//        } else {
//            alert('Your basket is empty. Please add items to your order.');
//        }
//    }

//    loadBasket() {
//        const storedBasket = localStorage.getItem('foodOrderBasket');
//        return storedBasket ? JSON.parse(storedBasket) : [];
//    }

//    saveBasket() {
//        localStorage.setItem('foodOrderBasket', JSON.stringify(this.basket));
//    }

//}

//document.addEventListener("DOMContentLoaded", function () {
//    const menuHandler = new MenuHandler(
//        "category-details-container",
//        "basket-items-list",
//        "basket-total",
//        "total-amount",
//        "checkout-btn",
//        ".menu-container",
//        "orderNowButton",
//        "orderMessage",
//        "payNowButton"
//    );

//    window.menuHandler = menuHandler;
//});

//function showTab(tabId, buttonId) {
//    let tab = document.getElementById(tabId);
//    let button = document.getElementById(buttonId);
//    let allDetails = document.querySelectorAll('.detail-lists');
//    let allButtons = document.querySelectorAll('.tab-content');

//    let isActive = tab.style.display === 'block';

//    // Hide all detail sections and remove underline from all buttons
//    allDetails.forEach(detail => detail.style.display = 'none');
//    allButtons.forEach(btn => btn.style.textDecoration = 'none');

//    window.menuHandler = menuHandler;
//});


    function showTab(tabId, buttonId) {
        let tab = document.getElementById(tabId);
    let button = document.getElementById(buttonId);
    let allDetails = document.querySelectorAll('.detail-lists');
    let allButtons = document.querySelectorAll('.tab-content');

    let isActive = tab.style.display === 'block';

        // Hide all detail sections and remove underline from all buttons
        allDetails.forEach(detail => detail.style.display = 'none');
        allButtons.forEach(btn => btn.style.textDecoration = 'none');

    // Toggle visibility and underline
    if (isActive) {
        tab.style.display = 'none'; // Keep the details visible
    button.style.textDecoration = 'none'; // Remove underline
        } else {
        tab.style.display = 'block'; // Show the selected details
    button.style.textDecoration = 'underline'; // Underline the button
        }
    }

