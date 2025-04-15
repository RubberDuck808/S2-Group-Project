/*

Overview:

This script connects the kitchen view to the backend using WebSockets 
(via Socket.IO, idk what you guys want to use i can always change it)
It listens for new incoming orders from the server and allows kitchen staff to
mark orders as complete, which sends a message back to the backend.

Frontend Workflow:

1. On page load, a WebSocket connection is established via `const socket = io();`.
2. The frontend listens for `"newOrder"` events from the backend.
    - When received, it dynamically renders a new order card with a timer.
    - Orders are added to the left, maintaining the view of older orders.
3. When a staff member clicks the "Complete" button on an order:
    - The order is visually marked as complete and removed after a short delay.
    - A `completeOrder` event is sent to the backend via WebSocket with the order ID.

Backend Instructions:

To support this frontend logic, the backend should:
1. Set up a Socket.IO server (`io.on('connection', socket => { ... })`). (we can always change)
2. When a new order is placed and saved in the database:
    - Emit the order data to all relevant connected clients (e.g., kitchen displays):
      `io.emit('newOrder', orderData);`
      The `orderData` should include: `orderId`, `tableNumber`, `items` (with `name` and potentially `type`), `receivedTime`, `isPriority`.
3. Listen for the `'completeOrder'` event from javascript.
    socket.on('completeOrder', ({ orderId }) => {
    Update DB: mark order as completed (using the orderId)    
*/


// WebSocket connection
const socket = io();

// Reference to the container for orders
const ordersContainer = document.getElementById('orders-container');

// Role selection logic
let userRole = null; // Holds the current user role

// Handle role switch buttons
document.querySelectorAll('.role-btn').forEach(button => {
    button.addEventListener('click', function () {
        userRole = button.dataset.role;
        updateUIForRole(userRole);
        document.getElementById('roleSelection').style.display = 'none';
        document.getElementById('switchRoleBtn').style.display = 'inline-block';
    });
});

// Function to update the UI based on the selected role
function updateUIForRole(role) {
    const roleContainer = document.getElementById('orders-container');
    roleContainer.innerHTML = `<h3>You are now in the ${role} role</h3>`; 
    ordersContainer.innerHTML = ''; 

    if (role === 'waiter') {
        socket.on('newOrder', (order) => {
            renderOrder(order);
        });
    } else if (role === 'bar') {
        socket.on('newOrder', (order) => {
            if (order.items.some(item => item.type === 'drink')) {
                renderOrder(order);
            }
        });
    } else if (role === 'cook') {
        socket.on('newOrder', (order) => {
            if (order.items.some(item => item.type === 'food')) {
                renderOrder(order);
            }
        });
    }
}

// Handle "Complete" button clicks
document.addEventListener('click', function (e) {
    if (e.target.classList.contains('complete-btn')) {
        const orderCard = e.target.closest('.order-card');
        const orderId = orderCard.dataset.orderId;

        console.log('Complete button clicked for order:', orderId);

        e.target.classList.add('clicked');
        setTimeout(() => e.target.classList.remove('clicked'), 500);

        orderCard.classList.add('completed');
        setTimeout(() => orderCard.remove(), 1000);

        // Notify backend via WebSocket that the order was completed
        socket.emit('completeOrder', { orderId });
    }
});

// Render a new order card in the UI
function renderOrder(order) {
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

    ordersContainer.appendChild(orderElement);
    startOrderTimer(orderElement);
    scrollToNewOrder(orderElement);
}

// Smooth scroll to latest order
function scrollToNewOrder(orderElement) {
    orderElement.scrollIntoView({
        behavior: 'smooth',
        block: 'nearest',
        inline: 'end'
    });
}

// Timer function per order
function startOrderTimer(orderElement) {
    const receivedTime = parseInt(orderElement.dataset.receivedTime);
    const timerElement = orderElement.querySelector('.order-timer');

    const timerInterval = setInterval(() => {
        const now = Date.now();
        const elapsed = new Date(now - receivedTime);
        const minutes = elapsed.getMinutes().toString().padStart(2, '0');
        const seconds = elapsed.getSeconds().toString().padStart(2, '0');
        timerElement.textContent = `${minutes}:${seconds}`;

        if (elapsed.getMinutes() >= 5) {
            timerElement.style.color = '#ff5722';
            timerElement.style.fontWeight = 'bold';
        }
    }, 1000);

    orderElement.dataset.timerInterval = timerInterval;
}

// Switch role button functionality
document.getElementById('switchRoleBtn').addEventListener('click', function () {
    document.getElementById('roleSelection').style.display = 'flex';
    document.getElementById('switchRoleBtn').style.display = 'none';
});
