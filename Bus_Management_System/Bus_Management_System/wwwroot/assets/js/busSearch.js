//Search page JS - custom select, calendar, seat selection, trip details, filters etc
document.addEventListener("DOMContentLoaded", function () {
    const months = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];

    // ===== CUSTOM SELECT LOGIC =====
    document.querySelectorAll('.cs-select').forEach(cs => {
        const targetId = cs.dataset.target;
        const hidden = document.getElementById(targetId);
        const trigger = cs.querySelector('.cs-trigger');
        const box = cs.closest('.search-inputresult');

        // Hover open
        box.addEventListener('mouseenter', () => {
            closeAllResult();
            box.classList.add('open');
        });
        box.addEventListener('mouseleave', () => box.classList.remove('open'));
        trigger.addEventListener('click', e => { e.stopPropagation(); closeAllResult(); box.classList.toggle('open'); });

        cs.querySelectorAll('.cs-option').forEach(opt => {
            opt.addEventListener('click', () => {
                hidden.value = opt.dataset.value;
                trigger.textContent = opt.dataset.value;
                trigger.classList.remove('placeholder');
                cs.querySelectorAll('.cs-option').forEach(o => o.classList.remove('active'));
                opt.classList.add('active');
                box.classList.remove('open');
            });
        });
    });

    // ===== CUSTOM CALENDAR LOGIC =====
    const dateBox = document.getElementById('dateBox');
    const dateTrigger = document.getElementById('dateTrigger');
    const dateReal = document.getElementById('dateReal');
    const calDays = document.getElementById('calDays');
    const calMonthYear = document.getElementById('calMonthYear');

    let currentMonth = new Date().getMonth();
    let currentYear = new Date().getFullYear();
    let selectedDate = dateReal.value ? new Date(dateReal.value + 'T00:00:00') : null;

    function renderResultCalendar() {
        calDays.innerHTML = '';
        calMonthYear.textContent = months[currentMonth] + ' ' + currentYear + ' ▾';

        const firstDay = new Date(currentYear, currentMonth, 1).getDay();
        const daysInMonth = new Date(currentYear, currentMonth + 1, 0).getDate();
        const daysInPrev = new Date(currentYear, currentMonth, 0).getDate();
        const today = new Date(); today.setHours(0, 0, 0, 0);

        // Prev month days
        for (let i = firstDay - 1; i >= 0; i--) {
            const btn = document.createElement('button');
            btn.type = 'button'; btn.className = 'cal-day other-month disabled';
            btn.textContent = daysInPrev - i; calDays.appendChild(btn);
        }

        // Current month
        for (let d = 1; d <= daysInMonth; d++) {
            const btn = document.createElement('button');
            btn.type = 'button'; btn.className = 'cal-day'; btn.textContent = d;
            const thisDate = new Date(currentYear, currentMonth, d); thisDate.setHours(0, 0, 0, 0);

            if (thisDate < today) btn.classList.add('disabled');
            if (thisDate.getTime() === today.getTime()) btn.classList.add('today');
            if (selectedDate && thisDate.getTime() === selectedDate.getTime()) btn.classList.add('selected');

            btn.addEventListener('click', () => {
                if (btn.classList.contains('disabled')) return;
                selectedDate = new Date(currentYear, currentMonth, d);
                const dispDay = String(d).padStart(2, '0');
                const dispMonth = months[currentMonth].substring(0, 3);
                dateTrigger.textContent = dispDay + ' ' + dispMonth + ' ' + currentYear;
                dateTrigger.classList.remove('placeholder');
                const m = String(currentMonth + 1).padStart(2, '0');
                dateReal.value = currentYear + '-' + m + '-' + dispDay;
                dateBox.classList.remove('open');
                renderResultCalendar();
            });
            calDays.appendChild(btn);
        }

        // Next month days
        const total = firstDay + daysInMonth;
        const rem = total <= 35 ? 35 - total : 42 - total;
        for (let i = 1; i <= rem; i++) {
            const btn = document.createElement('button');
            btn.type = 'button'; btn.className = 'cal-day other-month disabled';
            btn.textContent = i; calDays.appendChild(btn);
        }
    }

    document.getElementById('calPrev').addEventListener('click', e => { e.stopPropagation(); currentMonth--; if (currentMonth < 0) { currentMonth = 11; currentYear--; } renderResultCalendar(); });
    document.getElementById('calNext').addEventListener('click', e => { e.stopPropagation(); currentMonth++; if (currentMonth > 11) { currentMonth = 0; currentYear++; } renderResultCalendar(); });
    document.getElementById('calClear').addEventListener('click', e => { e.stopPropagation(); selectedDate = null; dateReal.value = ''; dateTrigger.textContent = 'Select Date'; dateTrigger.classList.add('placeholder'); renderResultCalendar(); });
    document.getElementById('calToday').addEventListener('click', e => {
        e.stopPropagation(); const today = new Date(); selectedDate = today; currentMonth = today.getMonth(); currentYear = today.getFullYear();
        const d = String(today.getDate()).padStart(2, '0'); const m = String(today.getMonth() + 1).padStart(2, '0');
        dateTrigger.textContent = d + ' ' + months[today.getMonth()].substring(0, 3) + ' ' + currentYear;
        dateTrigger.classList.remove('placeholder'); dateReal.value = currentYear + '-' + m + '-' + d;
        dateBox.classList.remove('open'); renderResultCalendar();
    });

    dateBox.addEventListener('mouseenter', () => { closeAllResult(); dateBox.classList.add('open'); });
    dateBox.addEventListener('mouseleave', () => dateBox.classList.remove('open'));
    dateTrigger.addEventListener('click', e => { e.stopPropagation(); closeAllResult(); dateBox.classList.toggle('open'); });
    document.getElementById('dateDropdown').addEventListener('click', e => e.stopPropagation());

    renderResultCalendar();

    // ===== SWAP FUNCTION =====
    window.swapResultValues = function () {
        const fromReal = document.getElementById('fromReal');
        const toReal = document.getElementById('toReal');
        const fromTrigger = document.getElementById('fromTrigger');
        const toTrigger = document.getElementById('toTrigger');

        const tempVal = fromReal.value;
        fromReal.value = toReal.value;
        toReal.value = tempVal;

        const tempText = fromTrigger.textContent;
        fromTrigger.textContent = toTrigger.textContent;
        toTrigger.textContent = tempText;

        // Update active classes
        document.querySelectorAll('.cs-option').forEach(o => o.classList.remove('active'));
        document.querySelectorAll('#fromBox .cs-option').forEach(o => { if (o.dataset.value === fromReal.value) o.classList.add('active'); });
        document.querySelectorAll('#toBox .cs-option').forEach(o => { if (o.dataset.value === toReal.value) o.classList.add('active'); });
    };

    function closeAllResult() {
        document.querySelectorAll('.search-inputresult.open, .date-groupresult.open').forEach(el => el.classList.remove('open'));
    }
    document.addEventListener('click', closeAllResult);
});


















const overlay = document.getElementById('overlay');
const seatPanel = document.getElementById('seatPanel');
const tripPanel = document.getElementById('tripPanel');
const cancelPanel = document.getElementById('cancelPanel');

let currentBus = 0;
let currentTrip = 1;
let TICKET_PRICE = 0;
let selectedSeats = [];
const MAX_SEATS = 4;


function openSeatPanel(busId, tripId, price) {
    currentBus = busId;
    currentTrip = tripId;
    TICKET_PRICE = price;
    selectedSeats = [];

    fetch(`/BusTrip/GetSeats?busId=${busId}&tripId=${tripId}`)
        .then(res => res.json())
        .then(data => {

        
          

            // TRIP INFO
            document.getElementById("busName").innerText = data.trip.busName;
            document.getElementById("busType").innerText = data.trip.busType;
            document.getElementById("busNumber").innerText = data.trip.busNumber;

            document.getElementById("sourceCity").innerText = data.trip.sourceCity;
            document.getElementById("destinationCity").innerText = data.trip.destinationCity;

            document.getElementById("departureTime").innerText = data.trip.departureTime;
            document.getElementById("arrivalTime").innerText = data.trip.arrivalTime;
            document.getElementById("travelDate").innerText = data.trip.travelDate;

            document.getElementById("arrivalDate").innerText = data.trip.travelDate;

            // সিটগুলো সঠিক ক্রমে সাজানো (A1, A2, A3, A4, B1...)
            data.seats.sort((a, b) => a.seatName.localeCompare(b.seatName));

            const container = document.getElementById('seatsContainer');
            container.innerHTML = '';

            data.seats.forEach(seat => {
                const btn = document.createElement('button');
                btn.textContent = seat.seatName;
                btn.classList.add('seat-btn');


         

                if (seat.isBooked || (seat.isHeld && !seat.isMySeat)) {   // API থেকে আসা property নাম যাচাই করুন (IsBooked বা isBooked)
                    btn.disabled = true;
                    btn.classList.add('sold');
                }

             
                if (selectedSeats.includes(seat.seatName)) {
                    btn.classList.add('selected');
                }

                btn.onclick = () => toggleSeat(btn, seat.seatName, seat.seatId, seat.userId); //new code
            
                container.appendChild(btn);
            });
        });

    overlay.classList.add('open');
    seatPanel.classList.add('open');
    document.body.style.overflow = 'hidden';
}







/* ── Open Trip Details ── */
function openTripPanel(tab, tripId) {


    currentBus = tripId;
    fetch(`/BusTrip/GetTripPoints?tripId=${tripId}`)
        .then(res => res.json())
        .then(data => {
          

            const boarding = data.filter(p => p.type === 1);
            const dropping = data.filter(p => p.type === 2);

            const bCon = document.getElementById('boardingContent');
            bCon.innerHTML = '';
            //boarding point
            boarding.forEach(point => {
                bCon.innerHTML += `
         <div class="stop-row">
          <div class="stop-time"><span class="lbl">Starts at</span><span class="st">${point.stopTime}</span><span class="sd">${point.travelDate}</span></div>
          <div class="stop-dot-col"><div class="stop-dot"></div><div class="stop-connector"></div></div>
          <div class="stop-info"><div class="stop-name">${point.stopPointName}</div><div class="stop-sub">Gaibandha Counter</div></div>
        </div>`;
            });


            //droping point
            const dCon = document.getElementById('droppingContent');
            dCon.innerHTML = '';

            dropping.forEach(point => {
                dCon.innerHTML += `
              <div class="stop-row">
          <div class="stop-time"><span class="lbl">Starts at</span><span class="st">${point.stopTime}</span><span class="sd">${point.travelDate}</span></div>
          <div class="stop-dot-col"><div class="stop-dot"></div><div class="stop-connector"></div></div>
          <div class="stop-info"><div class="stop-name">${point.stopPointName}</div><div class="stop-sub">Gaibandha Counter</div></div>
        </div>`;
            });
        });



    closeAll(false);
    overlay.classList.add('open');
    tripPanel.classList.add('open');
    document.body.style.overflow = 'hidden';
    switchTab(tab);
}

/* ── Open Cancellation Policy ── */
function openCancelPanel() {
    closeAll(false);
    overlay.classList.add('open');
    cancelPanel.classList.add('open');
    document.body.style.overflow = 'hidden';
}


function releaseSeats() {

    selectedSeats.forEach(seat => {

        fetch('/BusTrip/ReleaseSeat', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                tripId: currentTrip,
                seatId: seat.seatId

            })
        });

    });

}


/* ── Close all panels ── */
function closeAll(restoreScroll = true) {


    //  user selected seat থাকলে release করো
    if (selectedSeats.length > 0) {
        releaseSeats();
    }

    overlay.classList.remove('open');
    seatPanel.classList.remove('open');
    tripPanel.classList.remove('open');
    cancelPanel.classList.remove('open');
    if (restoreScroll) document.body.style.overflow = '';



    selectedSeats = [];

    document.getElementById('selectedCount').innerText = '0 ticket(s) selected';
    document.getElementById('selectedPrice').innerText = '৳0';
    document.getElementById('continueBtn').disabled = true;

    const allSeats = document.querySelectorAll('#seatsContainer .seat-btn');
    allSeats.forEach(btn => btn.classList.remove('selected'));

}


//new code
function holdSeat(tripId, seatId,userId, callback) {

    fetch('/BusTrip/HoldSeat', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            tripId: tripId,
            seatId: seatId,
            userId: userId
        })
    })
        .then(res => res.json())
        .then(data => {
            callback(data);
        });

}








function updateFooter() {
    const count = selectedSeats.length;
    document.getElementById('selectedCount').innerText = `${count} ticket(s) selected`;
    document.getElementById('selectedPrice').innerText = `৳${count * TICKET_PRICE}`;
    document.getElementById('continueBtn').disabled = (count === 0);
}


function toggleSeat(button, seatName, seatId, userId) {
    if (button.disabled || button.classList.contains('sold')) return;

    // CASE 1: already selected → RELEASE
    if (button.classList.contains('selected')) {

        fetch('/BusTrip/ReleaseSeat', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                tripId: currentTrip,
                seatId: seatId
            })
        })
            .then(response => response.json())   
            .then(data => {
                if (!data.success) {
                 
                    if (data.redirectUrl) {
                        window.location.href = data.redirectUrl;
                        return;  
                    } else {
                        console.error('ReleaseSeat failed:', data.message);
                    }
                    return;  
                }

                    button.classList.remove('selected');
                    selectedSeats = selectedSeats.filter(s => s.seatId !== seatId);

                    updateFooter();
               
               
              });

    }
    //  CASE 2: new select → HOLD
    else {

        if (selectedSeats.length >= 4) {
            Swal.fire({
                icon: "warning",
                title: "Limit Reached",
                text: "You can select a maximum of 4 seats.",
                confirmButtonText: "OK"
            });
            return;
        }

        holdSeat(currentTrip, seatId, userId, function (res) {

            if (!res.success) {
                
                Swal.fire({
                    icon: "error",
                    title: "Seat Unavailable",
                    text:"Please try selecting a different seat.",
                    confirmButtonText: "OK"
                });

             
                return;
            }

            button.classList.add('selected');
            selectedSeats.push({
                seatId: seatId,
                seatName: seatName
            });

            updateFooter();
        });
    }
}


// Continue to booking
function proceedBooking() {

   
    if (selectedSeats.length === 0) {
        Swal.fire({
            icon: "error",
            title: "Error",
            text: "Please select at least one seat to continue."
        });
        return;
    }

    fetch('/BusTrip/Info', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            tripId: currentTrip,
            seats: selectedSeats   // [{seatId, seatName}]
           
        })
    })
        .then(res => res.json())
        .then(data => {

          

            if (!data.success) {
                Swal.fire({
                    icon: "error",
                    title: data.title,
                    text: data.message
                });

               
                selectedSeats = [];

                document.querySelectorAll('.seat-btn.selected')
                    .forEach(btn => btn.classList.remove('selected'));

                updateFooter();
               
                return;
            }

            //  success → next page
            window.location.href = data.redirectUrl;
        });

}








function filterBuses() {

            let selectedType =
                document.querySelector("input[name='bus_type']:checked")?.value;

            let selectedBus =
                document.querySelector("select[name='operator']").value;

            let cards = document.querySelectorAll(".bus-card");

            cards.forEach(card => {

                let type = card.dataset.type;
                let name = card.dataset.name;

                let show = true;

               
                if (selectedBus && selectedBus !== "") {

                    if (name !== selectedBus) {
                        show = false;
                    }

                }

                
                else if (selectedType) {

                    if (type !== selectedType) {
                        show = false;
                    }

                }

                card.style.display = show ? "" : "none";

            });
        }


// Bus Type change
document.querySelectorAll("input[name='bus_type']")
    .forEach(radio => {
        radio.addEventListener("change", filterBuses);
    });

// Operator select
document.querySelector("select[name='operator']")
    .addEventListener("change", filterBuses);




// 🔹 RADIO ENABLE / DISABLE LOGIC
document.addEventListener("DOMContentLoaded", function () {

    let cards = document.querySelectorAll(".bus-card");

    let hasAC = false;
    let hasNonAC = false;

    cards.forEach(card => {

        let type = card.dataset.type;

        if (type === "AC") {
            hasAC = true;
        }

        if (type === "Non AC") {
            hasNonAC = true;
        }

    });

    let acRadio = document.getElementById("acRadio");
    let nonAcRadio = document.getElementById("nonAcRadio");

    if (hasAC && !hasNonAC) {
        nonAcRadio.disabled = true;
    }
    else if (!hasAC && hasNonAC) {
        acRadio.disabled = true;
    }
    else {
        acRadio.disabled = false;
        nonAcRadio.disabled = false;
    }

});

function resetFilters() {

    // 🔹 Bus type radio uncheck
    document.querySelectorAll("input[name='bus_type']")
        .forEach(radio => {
            radio.checked = false;
        });

    // 🔹 Operator dropdown reset
    document.querySelector("select[name='operator']").value = "";

  
    document.querySelectorAll(".bus-card")
        .forEach(card => {
            card.style.display = "";
        });

}










/* ── Switch Boarding / Dropping tabs ── */
function switchTab(tab) {
    const bBtn = document.getElementById('boardingBtn');
    const dBtn = document.getElementById('droppingBtn');
    const bCon = document.getElementById('boardingContent');
    const dCon = document.getElementById('droppingContent');

    if (tab === 'boarding') {
        bBtn.classList.add('active'); dBtn.classList.remove('active');
        bCon.classList.add('active'); dCon.classList.remove('active');
    } else {
        dBtn.classList.add('active'); bBtn.classList.remove('active');
        dCon.classList.add('active'); bCon.classList.remove('active');
    }
}

/* ── Escape key ── */
document.addEventListener('keydown', e => {
    if (e.key === 'Escape') closeAll();
});








