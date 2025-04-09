document.addEventListener("DOMContentLoaded", () => {
    const counters = document.querySelectorAll<HTMLElement>('.count');
    counters.forEach(counter => {
        const target = parseInt(counter.dataset.count ?? "0");
        let count = 0;
        const speed = 20;
        const updateCount = () => {
            const increment = Math.ceil(target / speed);
            count += increment;
            if (count >= target) {
                counter.textContent = target.toString();
            } else {
                counter.textContent = count.toString();
                requestAnimationFrame(updateCount);
            }
        };
        updateCount();
    });
    
    const countdownEl = document.getElementById("countdown") as HTMLElement | null;
    if (countdownEl) {
        const deadlineString = countdownEl.dataset.deadline;
        if (deadlineString) {
            const deadline = new Date(deadlineString).getTime();

            setInterval(() => {
                const now = new Date().getTime();
                const distance = deadline - now;
                const days = Math.max(0, Math.floor(distance / (1000 * 60 * 60 * 24)));
                countdownEl.textContent = `${days} dagen`;
            }, 1000);
        }
    }
});
