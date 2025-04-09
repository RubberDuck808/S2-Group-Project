let orderCount = 0;
const ordersContainer = document.getElementById('orders-container');
const roleSelection = document.getElementById('roleSelection');
const testPanel = document.getElementById('testPanel');
const switchRoleBtn = document.getElementById('switchRoleBtn');

// Function to update the order count display
function updateOrderCount() {
    const orderCountElement = document.getElementById('orderCount');
    if (orderCountElement) {
        orderCountElement.textContent = `Orders: ${orderCount}`;
    }
}

// Generate a test order with random items
function generateTestOrder() {
    const itemCount = parseInt(document.getElementById('testItemCount').value) || 4;
    const items = generateRandomItems(itemCount);

    const mockOrder = {
        orderId: generateOrderId(),
        receivedTime: new Date().toISOString(),
        tableNumber: generateRandomTableNumber(),
        items: items,
        status: 'pending',
        isPriority: Math.random() > 0.8
    };

    renderTestOrder(mockOrder);
    orderCount++; // Increment the order count
    updateOrderCount(); // Update the order count display
}

// Render the test order on the page
function renderTestOrder(order) {
    const orderElement = createOrderElement(order);
    ordersContainer.appendChild(orderElement);
    startOrderTimer(orderElement);
    ordersContainer.scrollLeft = 0;
}

// Clear all orders
function clearAllOrders() {
    ordersContainer.innerHTML = '';
    orderCount = 0;
    updateOrderCount();
}

// Create the HTML for an order element
function createOrderElement(order) {
    const orderElement = document.createElement('div');
    orderElement.className = `order-card ${order.isPriority ? 'priority' : ''}`;
    orderElement.dataset.orderId = order.orderId;
    orderElement.dataset.receivedTime = new Date(order.receivedTime).getTime();

    orderElement.innerHTML = `
        <div class="order-header">
          <div>
            <h3>#${order.orderId}</h3>
            <span class="order-table">Table ${order.tableNumber}</span>
          </div>
          <span class="order-timer">00:00</span>
        </div>
        <ul class="order-items">
          ${order.items.map(item => `
            <li class="order-item">
              <span class="item-quantity">${item.quantity}x</span>
              <span class="item-name">${item.name}</span>
            </li>
          `).join('')}
        </ul>
        <div class="order-actions">
          <button class="complete-btn">✓</button>
        </div>
    `;
    return orderElement;
}

// Event listener for the role selection buttons
document.querySelectorAll('.role-btn').forEach(button => {
    button.addEventListener('click', function () {
        const selectedRole = this.dataset.role;

        // Hide role selection and show orders container
        roleSelection.style.display = 'none';
        ordersContainer.style.display = 'block';

        // Show test panel for testing orders
        testPanel.style.display = 'block';

        // Display role-specific logic if necessary
        if (selectedRole === 'waiter') {
            console.log("Waiter role selected");
        } else if (selectedRole === 'bar') {
            console.log("Bar role selected");
        } else if (selectedRole === 'cook') {
            console.log("Cook role selected");
        }

        // Switch role button will be visible after role selection
        switchRoleBtn.style.display = 'block';
    });
});

// Event listener for switching roles
switchRoleBtn.addEventListener('click', function () {
    roleSelection.style.display = 'flex';
    ordersContainer.style.display = 'none';
    testPanel.style.display = 'none';
    switchRoleBtn.style.display = 'none';
});

// Initialize test controls
document.getElementById('testOrderBtn').addEventListener('click', generateTestOrder);
document.getElementById('clearOrdersBtn').addEventListener('click', clearAllOrders);

// Helper functions for random data generation
function generateRandomItems(itemCount) {
    const itemNames = ["Chicken Nuggets", "Pizza", "Salad", "Burger", "Fries"];
    return Array.from({ length: itemCount }, () => {
        return {
            quantity: Math.floor(Math.random() * 3) + 1,
            name: itemNames[Math.floor(Math.random() * itemNames.length)]
        };
    });
}

function generateOrderId() {
    return Math.floor(Math.random() * 1000);
}

function generateRandomTableNumber() {
    return Math.floor(Math.random() * 20) + 1;
}

function startOrderTimer(orderElement) {
    const timerElement = orderElement.querySelector('.order-timer');
    let time = 0;
    const timerInterval = setInterval(() => {
        time++;
        const minutes = Math.floor(time / 60);
        const seconds = time % 60;
        timerElement.textContent = `${minutes}:${seconds < 10 ? '0' + seconds : seconds}`;
    }, 1000);
}

function scrollToNewOrder(orderElement) {
    ordersContainer.scrollLeft = ordersContainer.scrollWidth;
}
