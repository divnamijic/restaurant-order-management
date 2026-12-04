
const $ = id => document.getElementById(id);

const API_URL = '/api';

let menu = [];
let orders = [];
let qty = {};

let filter = 'all';
let sortBy = 'newest';

const statuses = {
    0: 'Pending',
    1: 'Preparing',
    2: 'Completed'
};

const paymentMethods = {
    0: 'Cash',
    1: 'Card',
    2: 'DebitCard',
    3: 'MobilePayment'
};


// HELPER FUNCTIONS

function getStatusName(status) {
    return statuses[Number(status)] ?? 'Unknown';
}

function escapeHtml(value) {
    return String(value ?? '').replace(/[&<>"']/g, character => ({
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#39;'
    }[character]));
}

function money(amount) {
    return new Intl.NumberFormat(undefined, {
        style: 'currency',
        currency: 'EUR'
    }).format(amount);
}


// LOAD MENU ITEMS

async function loadMenu() {
    const response = await fetch(`${API_URL}/MenuItems`);

    if (!response.ok) {
        throw new Error('Could not load menu items.');
    }

    menu = await response.json();

    renderMenu();
}


// LOAD ORDERS

async function loadOrders() {
    const response = await fetch(`${API_URL}/Restaurant/orders`);

    if (!response.ok) {
        throw new Error('Could not load orders.');
    }

    orders = await response.json();

    renderList();
}


// CALCULATE ORDER TOTAL

function calculateTotal() {
    return menu.reduce((sum, item) => {
        return sum + (qty[item.id] || 0) * item.price;
    }, 0);
}


// DISPLAY MENU

function renderMenu() {
    $('menu').innerHTML = menu.map(item => `
        <div class="item">

            <span class="n">
                ${escapeHtml(item.name)}
            </span>

            <span class="p">
                ${money(item.price)}
            </span>

            <div class="qty">

                <button type="button"
                    data-m="${item.id}"
                    data-d="-1">
                    -
                </button>

                <span>${qty[item.id] || 0}</span>

                <button type="button"
                    data-m="${item.id}"
                    data-d="1">
                    +
                </button>

            </div>

        </div>
    `).join('') || '<div class="empty">No menu items available.</div>';

    $('total').textContent = money(calculateTotal());
}


// DISPLAY ORDERS

function renderList() {

    // 1. CALCULATE STATISTICS FROM ALL ORDERS

    const pending = orders.filter(order => order.status === 0);

    const completed = orders.filter(order => order.status === 2);

    $('sTotal').textContent = orders.length;

    $('sPend').textContent = pending.length;

    const revenue = completed.reduce(
        (sum, order) => sum + order.totalAmount,
        0
    );

    $('sRev').textContent = revenue.toFixed(2);


    // 2. FILTER ORDERS BY STATUS

    const filteredOrders = orders.filter(order =>
        filter === 'all' || order.status === Number(filter)
    );


    // 3. SORT THE FILTERED ORDERS

    const rows = [...filteredOrders];

    if (sortBy === 'newest') {

        rows.sort((a, b) =>
            new Date(b.orderTime) - new Date(a.orderTime)
        );

    } else if (sortBy === 'highest') {

        rows.sort((a, b) =>
            b.totalAmount - a.totalAmount
        );

    } else if (sortBy === 'lowest') {

        rows.sort((a, b) =>
            a.totalAmount - b.totalAmount
        );

    }


    // 4. DISPLAY THE ORDERS

    $('list').innerHTML = rows.map(order => {

        const date = new Date(order.orderTime).toLocaleString();

        const itemsHtml = order.items.map(item => `
            <li>

                <span>
                    ${item.quantity} x ${escapeHtml(item.itemName)}
                </span>

                <span>
                    ${money(item.totalPrice)}
                </span>

            </li>
        `).join('');


        // DETERMINE AVAILABLE STATUS ACTION

        let actionButton = '';

        if (order.status === 0) {

            actionButton = `
                <button class="sm" data-t="${order.id}">
                    Start preparing
                </button>
            `;

        } else if (order.status === 1) {

            actionButton = `
                <button class="sm" data-t="${order.id}">
                    Mark completed
                </button>
            `;

        }


        // ORDER HTML

        return `
            <article class="order ${order.status === 2 ? 'done' : ''}">

                <div class="top">

                    <div>

                        <h3>
                            ${escapeHtml(order.customerName)}
                        </h3>

                        <span class="id">
                            #${order.id} · ${escapeHtml(date)}
                        </span>

                    </div>

                    <div class="amt">
                        ${money(order.totalAmount)}
                    </div>

                </div>


                <div class="meta">

                    ${escapeHtml(order.contactPhone || '—')}

                    ·

                    ${escapeHtml(
            paymentMethods[order.paymentMethod] ?? 'Unknown'
        )}

                    <br>

                    ${escapeHtml(order.deliveryAddress || '—')}

                </div>


                <ul class="lines">
                    ${itemsHtml}
                </ul>


                ${order.note ? `
                    <div class="note">
                        ${escapeHtml(order.note)}
                    </div>
                ` : ''}


                <div class="act">

                    <span class="pill">
                        ${getStatusName(order.status)}
                    </span>

                    ${actionButton}

                </div>

            </article>
        `;

    }).join('') || '<div class="empty">No orders here yet.</div>';
}


// CHANGE MENU QUANTITIES

$('menu').onclick = event => {

    const button = event.target.closest('button[data-m]');

    if (!button) return;

    const id = Number(button.dataset.m);

    const difference = Number(button.dataset.d);

    qty[id] = Math.max(
        0,
        (qty[id] || 0) + difference
    );

    renderMenu();
};


// SORT ORDERS

$('sortOrders').onchange = () => {
    console.log('Sort by:', $('sortOrders').value);

    sortBy = $('sortOrders').value;

    renderList();
};


// CREATE ORDER

$('save').onclick = async () => {

    $('err').textContent = '';

    const customerName = $('name').value.trim();

    const contactPhone = $('phone').value.trim();

    const deliveryAddress = $('addr').value.trim();

    const note = $('note').value.trim();


    // GET SELECTED MENU ITEMS

    const selectedItems = menu

        .filter(item => (qty[item.id] || 0) > 0)

        .map(item => ({
            menuItemId: item.id,
            quantity: qty[item.id]
        }));


    // VALIDATION

    if (!customerName || !contactPhone || !deliveryAddress) {

        $('err').textContent =
            'Please fill in all required fields.';

        return;
    }

    if (selectedItems.length === 0) {

        $('err').textContent =
            'Please select at least one menu item.';

        return;
    }


    // CREATE REQUEST

    const request = {
        customerName: customerName,
        paymentMethod: Number($('pay').value),
        deliveryAddress: deliveryAddress,
        contactPhone: contactPhone,
        note: note || null,
        items: selectedItems
    };


    // SEND REQUEST TO API

    try {

        const response = await fetch(
            `${API_URL}/Restaurant/orders`,
            {
                method: 'POST',

                headers: {
                    'Content-Type': 'application/json'
                },

                body: JSON.stringify(request)
            }
        );

        if (!response.ok) {

            const error = await response.text();

            throw new Error(
                error || 'Could not create order.'
            );
        }


        // CLEAR FORM

        $('name').value = '';

        $('phone').value = '';

        $('addr').value = '';

        $('note').value = '';

        qty = {};


        // RELOAD ORDERS

        await loadOrders();

        renderMenu();

    } catch (error) {

        console.error(error);

        $('err').textContent = error.message;
    }
};


// UPDATE ORDER STATUS

async function updateOrderStatus(orderId) {

    const order = orders.find(item => item.id === orderId);

    if (!order) return;

    const nextStatus = order.status + 1;

    if (nextStatus > 2) return;


    try {

        const response = await fetch(
            `${API_URL}/Restaurant/orders/${orderId}/status`,
            {
                method: 'PUT',

                headers: {
                    'Content-Type': 'application/json'
                },

                body: JSON.stringify({
                    status: nextStatus
                })
            }
        );

        if (!response.ok) {

            throw new Error(
                'Could not update order status.'
            );
        }

        await loadOrders();

    } catch (error) {

        console.error(error);

        $('err').textContent = error.message;
    }
}


// HANDLE ORDER STATUS BUTTONS

$('list').onclick = event => {

    const button = event.target.closest('button[data-t]');

    if (!button) return;

    const orderId = Number(button.dataset.t);

    updateOrderStatus(orderId);
};


// FILTER ORDERS BY STATUS

$('tabs').onclick = event => {

    const button = event.target.closest('button[data-f]');

    if (!button) return;

    filter = button.dataset.f;


    // UPDATE ACTIVE TAB STYLE

    document.querySelectorAll('.tab').forEach(tab => {

        tab.classList.toggle('on', tab === button);

    });


    // REDRAW ORDER LIST

    renderList();
};


// INITIALIZE APPLICATION

async function initialize() {

    try {

        await Promise.all([
            loadMenu(),
            loadOrders()
        ]);

    } catch (error) {

        console.error('Initialization failed:', error);

        $('err').textContent =
            'Could not connect to the server. Check that the API is running.';
    }
}

initialize();
