


    let today = new Date().toISOString().split("T")[0];
    document.getElementById("dateInput").setAttribute("min", today);


document.addEventListener("DOMContentLoaded", function () {

    // ===== CUSTOM SELECT LOGIC =====
    document.querySelectorAll('.cs-select').forEach(cs => {
        const targetId = cs.dataset.target;
        const hidden = document.getElementById(targetId);
        const trigger = cs.querySelector('.cs-trigger');
        const group = cs.closest('.input-group');

        group.addEventListener('mouseenter', () => {
            closeAll();
            group.classList.add('open');
        });
        group.addEventListener('mouseleave', () => group.classList.remove('open'));
        trigger.addEventListener('click', e => { e.stopPropagation(); closeAll(); group.classList.toggle('open'); });

        cs.querySelectorAll('.cs-option').forEach(opt => {
            opt.addEventListener('click', () => {
                hidden.value = opt.dataset.value;
                trigger.textContent = opt.dataset.value;
                trigger.classList.remove('placeholder');
                cs.querySelectorAll('.cs-option').forEach(o => o.classList.remove('active'));
                opt.classList.add('active');
                group.classList.remove('open');
            });
        });
    });

    // ===== CUSTOM CALENDAR LOGIC =====
    const dateGroup = document.getElementById('dateGroup');
    const dateTrigger = document.getElementById('dateTrigger');
    const calDays = document.getElementById('calDays');
    const calMonthYear = document.getElementById('calMonthYear');
    const hiddenDate = document.getElementById('dateInput');

    let currentMonth = new Date().getMonth();
    let currentYear = new Date().getFullYear();
    let selectedDate = null;

    const months = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];

    function renderCalendar() {
        calDays.innerHTML = '';
        calMonthYear.textContent = months[currentMonth] + ' ' + currentYear + ' ▾';

        const firstDay = new Date(currentYear, currentMonth, 1).getDay();
        const daysInMonth = new Date(currentYear, currentMonth + 1, 0).getDate();
        const daysInPrev = new Date(currentYear, currentMonth, 0).getDate();
        const today = new Date();
        today.setHours(0, 0, 0, 0);

        // Previous month days
        for (let i = firstDay - 1; i >= 0; i--) {
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'cal-day other-month disabled';
            btn.textContent = daysInPrev - i;
            calDays.appendChild(btn);
        }

        // Current month days
        for (let d = 1; d <= daysInMonth; d++) {
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'cal-day';
            btn.textContent = d;

            const thisDate = new Date(currentYear, currentMonth, d);
            thisDate.setHours(0, 0, 0, 0);

            // Disable past dates
            if (thisDate < today) btn.classList.add('disabled');

            // Today highlight
            if (thisDate.getTime() === today.getTime()) btn.classList.add('today');

            // Selected highlight
            if (selectedDate && thisDate.getTime() === selectedDate.getTime()) btn.classList.add('selected');

            btn.addEventListener('click', () => {
                if (btn.classList.contains('disabled')) return;
                selectedDate = new Date(currentYear, currentMonth, d);

                // Format for display: dd MMM yyyy
                const dispDay = String(d).padStart(2, '0');
                const dispMonth = months[currentMonth].substring(0, 3);
                dateTrigger.textContent = dispDay + ' ' + dispMonth + ' ' + currentYear;
                dateTrigger.classList.remove('placeholder');

                // Format for form: yyyy-MM-dd
                const m = String(currentMonth + 1).padStart(2, '0');
                hiddenDate.value = currentYear + '-' + m + '-' + dispDay;

                dateGroup.classList.remove('open');
                renderCalendar();
            });

            calDays.appendChild(btn);
        }

        // Next month days
        const totalCells = firstDay + daysInMonth;
        const remaining = totalCells <= 35 ? 35 - totalCells : 42 - totalCells;
        for (let i = 1; i <= remaining; i++) {
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'cal-day other-month disabled';
            btn.textContent = i;
            calDays.appendChild(btn);
        }
    }

    document.getElementById('calPrev').addEventListener('click', e => {
        e.stopPropagation();
        currentMonth--;
        if (currentMonth < 0) { currentMonth = 11; currentYear--; }
        renderCalendar();
    });

    document.getElementById('calNext').addEventListener('click', e => {
        e.stopPropagation();
        currentMonth++;
        if (currentMonth > 11) { currentMonth = 0; currentYear++; }
        renderCalendar();
    });

    document.getElementById('calClear').addEventListener('click', e => {
        e.stopPropagation();
        selectedDate = null;
        hiddenDate.value = '';
        dateTrigger.textContent = 'Select Date';
        dateTrigger.classList.add('placeholder');
        renderCalendar();
    });

    document.getElementById('calToday').addEventListener('click', e => {
        e.stopPropagation();
        const today = new Date();
        selectedDate = today;
        currentMonth = today.getMonth();
        currentYear = today.getFullYear();
        const d = String(today.getDate()).padStart(2, '0');
        const m = String(today.getMonth() + 1).padStart(2, '0');
        dateTrigger.textContent = d + ' ' + months[today.getMonth()].substring(0, 3) + ' ' + currentYear;
        dateTrigger.classList.remove('placeholder');
        hiddenDate.value = currentYear + '-' + m + '-' + d;
        dateGroup.classList.remove('open');
        renderCalendar();
    });

    // Date hover to open
    dateGroup.addEventListener('mouseenter', () => { closeAll(); dateGroup.classList.add('open'); });
    dateGroup.addEventListener('mouseleave', () => dateGroup.classList.remove('open'));
    dateTrigger.addEventListener('click', e => { e.stopPropagation(); closeAll(); dateGroup.classList.toggle('open'); });

    // Prevent dropdown close when clicking inside calendar
    document.getElementById('dateDropdown').addEventListener('click', e => e.stopPropagation());

    renderCalendar();

    // ===== CLOSE ALL =====
    function closeAll() {
        document.querySelectorAll('.input-group.open').forEach(g => g.classList.remove('open'));
    }
    document.addEventListener('click', closeAll);
});

