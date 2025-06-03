class MenuHandler {
    constructor(categoryDetailsContainerId, basketItemsListId, basketTotalId, totalAmountId, checkoutBtnId, menuContainerSelector, orderButtonId, orderMessageId, payNowButtonId) {
        this.categoryDetailsContainer = document.getElementById(categoryDetailsContainerId);
        this.basketItemsList = document.getElementById(basketItemsListId);
        this.basketTotal = document.getElementById(basketTotalId);
        this.totalAmount = document.getElementById(totalAmountId);
        this.checkoutBtn = document.getElementById(checkoutBtnId);
        this.menuContainer = document.querySelector(menuContainerSelector);
        this.orderButton = document.getElementById(orderButtonId);
        this.orderMessage = document.getElementById(orderMessageId);
        this.payNowButton = document.getElementById(payNowButtonId);
        this.basket = this.loadBasket();
        this.updateBasketDisplay();
        this.initMenuScroller();
        this.attachEventListeners();
        this.attachCategoryFilterListeners();
        this.filterMenuItemsByCategory(""); 

    }

    attachEventListeners() {
        const addToBasketButtons = document.querySelectorAll(".add-to-basket-btn");
        addToBasketButtons.forEach(button => {
            button.addEventListener("click", this.addItemToBasket.bind(this));
        });

        const clearBasketButton = document.querySelector(".clear-basket-btn");
        if (clearBasketButton) {
            clearBasketButton.addEventListener("click", this.clearBasket.bind(this));
        }

        if (this.checkoutBtn) {
            this.checkoutBtn.addEventListener("click", this.checkout.bind(this));
        }

        if (this.orderButton && this.orderMessage) {
            this.orderButton.addEventListener("click", this.handleOrderNow.bind(this));
        }

        if (this.payNowButton) {
            this.payNowButton.addEventListener("click", this.handlePayNow.bind(this));
        }
    }

    handleOrderNow() {
        this.orderMessage.textContent = "Your order is being prepared.";
        this.orderMessage.style.display = "block";
    }

    handlePayNow(event) {
        event.preventDefault();
        window.location.href = "/Payment";
    }

    showCategory(categoryId) {
        if (!this.categoryDetailsContainer) return;
        const allCategoryDetails = this.categoryDetailsContainer.querySelectorAll('.category-details');
        allCategoryDetails.forEach(detail => {
            detail.style.display = 'none';
        });

        const selectedCategory = this.categoryDetailsContainer.querySelector(`#${categoryId}`);
        if (selectedCategory) {
            selectedCategory.style.display = 'block';
        }
    }

    showItemTab(tabId) {
        const detailList = document.getElementById(tabId);
        if (detailList) {
            detailList.style.display = detailList.style.display === 'block' ? 'none' : 'block';
        }
        let allDetails = document.querySelectorAll('.detail-lists');
        let tabButtons = document.querySelectorAll('.tab-content');
        allDetails.forEach(detail => {
            if (detail.id === tabId) {
                detail.style.display = detail.style.display === 'block' ? 'none' : 'block';
            } else {
                detail.style.display = 'none';
            }
        });

        tabButtons.forEach(button => {
            const baseId = button.id.split('-')[1];
            if (button.id === tabId) {
                button.style.textDecoration = document.getElementById(tabId).style.display === 'block' ? 'underline' : 'none';
            } else if (baseId && button.id.includes(baseId)) {
                button.style.textDecoration = 'none';
            }
        });
    }

    addItemToBasket(event) {
        const button = event.target;
        const name = button.dataset.name;
        const price = parseFloat(button.dataset.price);
        const item = { name: name, price: price };

        const existingItemIndex = this.basket.findIndex(basketItem => basketItem.name === item.name);
        if (existingItemIndex > -1) {
            this.basket[existingItemIndex].quantity++;
        } else {
            this.basket.push({ ...item, quantity: 1 });
        }
        this.saveBasket();
        this.updateBasketDisplay();
    }

    removeItemFromBasket(itemName) {
        const index = this.basket.findIndex(item => item.name === itemName);
        if (index > -1) {
            this.basket.splice(index, 1);
            this.saveBasket();
            this.updateBasketDisplay();
        }
    }

    clearBasket() {
        this.basket = [];
        this.saveBasket();
        this.updateBasketDisplay();
    }

    updateBasketDisplay() {
        if (!this.basketItemsList || !this.basketTotal || !this.totalAmount || !this.checkoutBtn) return;

        this.basketItemsList.innerHTML = '';

        if (this.basket.length > 0) {
            this.basket.forEach(item => {
                const listItem = document.createElement('li');
                listItem.classList.add('basket-item');
                listItem.innerHTML = `
                    <span class="item-name">${item.name}</span>
                    <span class="item-quantity">x${item.quantity}</span>
                    <span class="item-price">$${(item.price * item.quantity).toFixed(2)}</span>
                    <button class="remove-item-btn" data-name="${item.name}">Remove</button>
                `;
                this.basketItemsList.appendChild(listItem);
            });

            const removeButtons = this.basketItemsList.querySelectorAll(".remove-item-btn");
            removeButtons.forEach(button => {
                button.addEventListener("click", (event) => {
                    const itemName = event.target.dataset.name;
                    this.removeItemFromBasket(itemName);
                });
            });

            const total = this.basket.reduce((sum, item) => sum + (item.price * item.quantity), 0);
            this.totalAmount.textContent = `$${total.toFixed(2)}`;
            this.basketTotal.style.display = 'flex';
            this.checkoutBtn.style.display = 'block';
            const emptyMessage = this.basketItemsList.querySelector('.empty-basket-message');
            if (emptyMessage) {
                emptyMessage.remove();
            }
        } else {
            const emptyMessage = document.createElement('li');
            emptyMessage.classList.add('empty-basket-message');
            emptyMessage.textContent = 'Your basket is empty.';
            this.basketItemsList.appendChild(emptyMessage);
            this.basketTotal.style.display = 'none';
            this.checkoutBtn.style.display = 'none';
        }
    }

    checkout() {
        if (this.basket.length > 0) {
            alert('Proceeding to checkout with items: ' + JSON.stringify(this.basket));
        } else {
            alert('Your basket is empty. Please add items to your order.');
        }
    }

    loadBasket() {
        const storedBasket = localStorage.getItem('foodOrderBasket');
        return storedBasket ? JSON.parse(storedBasket) : [];
    }

    saveBasket() {
        localStorage.setItem('foodOrderBasket', JSON.stringify(this.basket));
    }

    initMenuScroller() {
        if (!this.menuContainer) {
            console.error("Menu container not found");
            return;
        }

        this.originalItems = Array.from(this.menuContainer.querySelectorAll('.scroll-item:not(.clone)'));
        if (this.originalItems.length === 0) {
            console.error("No scroll items found");
            return;
        }

        const firstItem = this.originalItems[0];
        const style = window.getComputedStyle(firstItem);
        this.itemWidth = firstItem.offsetWidth +
            parseInt(style.marginLeft) +
            parseInt(style.marginRight);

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
            const scrollWidth = this.menuContainer.scrollWidth;
            const sectionWidth = this.itemCount * this.itemWidth;

            if (scrollLeft < sectionWidth * 0.5) {
                this.jumpToMiddle(scrollLeft + sectionWidth);
            }

            else if (scrollLeft > sectionWidth * 1.5) {
                this.jumpToMiddle(scrollLeft - sectionWidth);
            }
        });
    }

    jumpToMiddle(newScrollLeft) {
        this.isJumping = true;
        this.menuContainer.scrollTo({
            left: newScrollLeft,
            behavior: 'auto'
        });

        setTimeout(() => {
            this.isJumping = false;
        }, 50);
    }
    attachCategoryFilterListeners() {
        const categoryButtons = document.querySelectorAll('.scroll-card');

        categoryButtons.forEach(button => {
            button.addEventListener('click', () => {
                const selectedCategory = button.getAttribute('data-category');
                this.filterMenuItemsByCategory(selectedCategory);
            });
        });
    }

    filterMenuItemsByCategory(category) {
        const allMenuItems = document.querySelectorAll('.menu-item');

        allMenuItems.forEach(item => {
            const itemCategory = item.getAttribute('data-category');
            if (!category || itemCategory === category) {
                item.style.display = 'block';
            } else {
                item.style.display = 'none';
            }
        });
    }

}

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

document.addEventListener("DOMContentLoaded", function () {
    const body = document.querySelector('body');
    const page = body ? body.dataset.page : null;

    window.addEventListener('load', function () {
        if (page === 'menu') {
            const menuHandler = new MenuHandler(
                'categoryDetails',
                'basketItems',
                'basketTotalDisplay',
                'totalAmountValue',
                'checkoutButton',
                '.scroll-container',
                'orderNowBtn',
                'orderMessageArea',
                'payNowBtn'
            );
            window.menuHandler = menuHandler;
        } else if (page === 'kitchen') {
            console.log("Kitchen page loaded, initializing kitchen features.");
        }
    });
});
