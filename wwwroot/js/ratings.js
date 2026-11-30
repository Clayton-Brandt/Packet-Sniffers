document.addEventListener("DOMContentLoaded", initRatingWidget);

async function initRatingWidget() {
    console.log("[ratings] script loaded");

    const widget = document.getElementById("communityRatingWidget");
    if (!widget) {
        console.warn("[ratings] widget not found on page");
        return;
    }

    console.log("[ratings] widget found");

    // Extract earbudId from the URL, ignoring empty segments.
    const pathParts = window.location.pathname
        .split("/")
        .filter(p => p.length > 0);
    const earbudId = pathParts[pathParts.length - 1];
    console.log("[ratings] earbudId =", earbudId);

    if (!/^\d+$/.test(earbudId) || Number(earbudId) < 1) {
        console.warn("[ratings] invalid earbudId, bailing");
        return;
    }

    const stars = widget.querySelectorAll(".rating-star");
    const avgEl = document.getElementById("communityAverage");
    const countEl = document.getElementById("communityCount");
    const removeBtn = document.getElementById("removeRatingButton");
    const statusEl = document.getElementById("ratingStatus");

    async function loadSummary() {
        try {
            const res = await fetch(`/api/earbuds/${earbudId}/ratings`);
            console.log("[ratings] fetch status:", res.status);

            if (!res.ok) {
                console.warn("[ratings] non-OK, bailing");
                return;
            }

            const data = await res.json();
            console.log("[ratings] data:", data);

            render(data);
            widget.style.display = "block";
            console.log("[ratings] widget shown");
        } catch (e) {
            console.error("[ratings] error:", e);
        }
    }

    stars.forEach(star => {
        star.addEventListener("click", async () => {
            statusEl.textContent = "";
            const value = parseInt(star.dataset.value, 10);

            try {
                const res = await fetch(`/api/earbuds/${earbudId}/ratings`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ value })
                });

                if (res.status === 401) {
                    statusEl.textContent = "Please log in to rate this earbud.";
                    return;
                }
                if (!res.ok) {
                    statusEl.textContent = "Could not submit rating.";
                    return;
                }

                render(await res.json());
                statusEl.textContent = "Rating saved.";
            } catch {
                statusEl.textContent = "Network error.";
            }
        });
    });

    removeBtn.addEventListener("click", async () => {
        statusEl.textContent = "";
        try {
            const res = await fetch(`/api/earbuds/${earbudId}/ratings`, {
                method: "DELETE"
            });
            if (!res.ok) {
                statusEl.textContent = "Could not remove rating.";
                return;
            }
            render(await res.json());
            statusEl.textContent = "Rating removed.";
        } catch {
            statusEl.textContent = "Network error.";
        }
    });

    function render({ average, count, myRating }) {
        avgEl.textContent = Number(average).toFixed(1);
        countEl.textContent = count;

        const mine = myRating || 0;
        stars.forEach(s => {
            const v = parseInt(s.dataset.value, 10);
            s.classList.toggle("filled", v <= mine);
        });

        removeBtn.style.display = myRating ? "inline-block" : "none";
    }

    loadSummary();
}