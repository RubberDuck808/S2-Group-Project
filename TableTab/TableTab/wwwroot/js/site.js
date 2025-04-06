// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


// Menu Page Class (Handles scrolling behavior)

class MenuScroller {
    constructor() {
        this.container = document.querySelector('.menu-container');
        if (!this.container) return;

        this.originalItems = Array.from(this.container.querySelectorAll('.menu-item:not(.clone)'));
        this.itemCount = this.originalItems.length;
        this.itemWidth = this.originalItems[0].offsetWidth + 20;
        this.isJumping = false;

        this.setupClones();
        this.setInitialScroll();
        this.addScrollListener();
    }

    setupClones() {
        const items = this.originalItems;

        // Left clones
        items.slice().reverse().forEach(item => {
            const clone = item.cloneNode(true);
            clone.classList.add('clone');
            this.container.insertBefore(clone, this.container.firstChild);
        });

        // Right clones
        items.forEach(item => {
            const clone = item.cloneNode(true);
            clone.classList.add('clone');
            this.container.appendChild(clone);
        });
    }

    setInitialScroll() {
        
        this.container.scrollLeft = this.itemCount * this.itemWidth;
    }

    addScrollListener() {
        this.container.addEventListener('scroll', () => {
            if (this.isJumping) return;

            const scrollLeft = this.container.scrollLeft;
            const totalWidth = this.container.scrollWidth;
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
        this.container.scrollLeft = newScrollLeft;

        setTimeout(() => {
            this.isJumping = false;
        }, 20);
    }
}

class KitchenOrders {
    constructor() {
        this.kitchenContainer = document.querySelector('.kitchen-container');
        if (!this.kitchenContainer) return;

        

    }
}




document.addEventListener('DOMContentLoaded', () => {
    const page = document.body.dataset.page;

    if (page === 'menu') {
        new MenuScroller();
    } else if (page === 'kitchen') {
        new KitchenOrders();
    }
});