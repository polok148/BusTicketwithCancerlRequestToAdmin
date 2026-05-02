
function searchTicket() {
    const trn = document.getElementById('pnr').value.trim();
    const mobile = document.getElementById('mobile').value.trim();

    if (!trn || !mobile) {
        alert('Please enter both Ticket PNR and Mobile Number');
        return;
    }

    fetch(`/Booking/Search?trn=${encodeURIComponent(trn)}&mobile=${encodeURIComponent(mobile)}`)
        .then(r => r.json())
        .then(data => {


            if (!data.success) {
                Swal.fire({
                    icon: "warning",
                    title: data.title,
                    text: data.message,
                    confirmButtonText: "OK"
                });
                return;


            }

            document.getElementById('bookingSection').style.display = 'block';
            populateTable(data.ticket);

            document.getElementById('bookingSection')
                .scrollIntoView({ behavior: 'smooth', block: 'start' });
        })
        .catch(err => {

            alert('Something went wrong');
        });
}

function populateTable(tickets) {
    const tbody = document.getElementById('bookingTableBody');
    const infoGrid = document.getElementById('bookingInfoGrid');

    tbody.innerHTML = '';
    infoGrid.innerHTML = '';

    tickets.forEach(ticket => {
        const travelDate = formatDate(ticket.travelDate);
        const bookingDate = formatDate(ticket.bookingDate);
        const seats = (ticket.seatList || []).join(', ');
        const route = `${ticket.sourceCity} → ${ticket.destinationCity}`;
        const amount = Number(ticket.amount || 0);
        const trn = ticket.tran || ticket.Tran || '';
        const status = (ticket.bookingstatus || '-').toString().trim();
        const statusClass = getStatusClass(status);
        const refundStatus = (ticket.refundStatus || '-').toString().trim();

        const isCancelled = status.toLowerCase() === "cancelled";

        const row = `
        <tr>
            <td class="col-trn">
                <div class="trn-cell">${trn}</div>
            </td>
            <td class="col-passenger">${ticket.passengerName || '-'}</td>
            <td class="col-route">${route || '-'}</td>
            <td class="col-date">${travelDate}</td>
            <td class="col-seat">${seats || '-'}</td>
            <td class="col-amount"><strong>৳ ${amount.toLocaleString()}</strong></td>
            <td class="col-status">
                <span class="booking-status-badge ${statusClass}">${status}</span>
            </td>
             <td class="col-status">
                <span class="booking-status-badge ${statusClass}">${refundStatus}</span>
            </td>
            <td class="col-action">
                <button type="button" class="booking-cancel-btn" 
                onclick="cancelRequest('${trn}')"
                  ${isCancelled ? 'disabled style="opacity:0.5; cursor:not-allowed;"' : ''}
                >
                    Cancel Request
                </button>
            </td>
        </tr>
    `;

        tbody.innerHTML += row;

        if (infoGrid.innerHTML.trim() === '') {
            infoGrid.innerHTML = `
                    <div><span class="label">Operator:</span><span class="value">${ticket.busName || '-'}</span></div>
                    <div><span class="label">Bus Number:</span><span class="value">${ticket.busNumber || '-'}</span></div>
                    <div><span class="label">Coach Type:</span><span class="value">${ticket.busType || '-'}</span></div>
                    <div><span class="label">Total Seats:</span><span class="value">${(ticket.seatList || []).length}</span></div>
                    <div><span class="label">Booking Date:</span><span class="value">${bookingDate}</span></div>
                    <div><span class="label">Total Amount:</span><span class="value">৳ ${amount.toLocaleString()}</span></div>
                `;
        }
    });
}

function getStatusClass(status) {
    const s = (status || '').toString().toLowerCase();

    if (s === 'confirmed') return 'status-confirmed';
    if (s === 'pending') return 'status-pending';
    if (s === 'cancelled' || s === 'canceled') return 'status-cancelled';
    if (s === 'failed') return 'status-failed';

    return 'status-default';
}

function formatDate(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    if (isNaN(date.getTime())) return 'N/A';

    const d = date.toLocaleDateString('en-US', {
        day: '2-digit',
        month: 'short',
        year: 'numeric'
    });

    const t = date.toLocaleTimeString('en-US', {
        hour: '2-digit',
        minute: '2-digit',
        hour12: true
    });

    return `${d}<br><small>${t}</small>`;
}

function backToInfo() {
    document.getElementById('bookingSection').style.display = 'none';
    document.getElementById('pnr').value = '';
    document.getElementById('mobile').value = '';
}

function cancelRequest(trn) {
    // if (confirm(`Are you sure you want to cancel ticket: ${trn}?`)) {
    fetch(`/Booking/CancelTicket?trn=${encodeURIComponent(trn)}`, {
        method: 'POST'
    })
        .then(r => r.json())
        .then(data => {


            if (data.success) {

                Swal.fire({
                    icon: "success",
                    title: data.title,
                    text: data.message,
                    confirmButtonText: "OK"
                });


                backToInfo();

                return;
            }
        })
        .catch(() => alert('Request submitted'));
}
// }