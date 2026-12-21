(() => {
    "use strict";

    function initialize() {
        if (document.body.dataset.motion === "off") return;

        const dashboard = document.querySelector(
            ".motion-dashboard"
        );

        if (!dashboard) return;

        if (window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches) return;

        // Staggered KPI entrance

        const cards = dashboard.querySelectorAll(
            ".admin-stats article, .overview-kpis article"
        );

        cards.forEach((card, index) => {

            card.style.animationDelay =
                `${Math.min(index * 100, 500)}ms`;

            card.classList.add("motion-reveal");
        });

        // Reveal panels when they enter the viewport

        const panels = dashboard.querySelectorAll(
            ".overview-panel, " +
            ".admin-table-panel, " +
            ".analytics-panel, " +
            ".analytics-card, " +
            ".analytics-section"
        );

        const reveal = element => {

            element.classList.add("motion-reveal");

            const bars = element.querySelectorAll(
                '[style*="width:"]'
            );

            bars.forEach((bar, index) => {

                const width = bar.style.width;

                if (!width.endsWith("%")) return;

                if (!/bar|fill|segment/i.test(
                    bar.className.toString()
                )) return;

                bar.style.animationDelay =
                    `${Math.min(index * 90, 450)}ms`;

                bar.classList.add("motion-bar");
            });
        };

        if ("IntersectionObserver" in window) {

            const observer = new IntersectionObserver(
                entries => {

                    entries.forEach(entry => {

                        if (!entry.isIntersecting) return;

                        reveal(entry.target);

                        observer.unobserve(entry.target);
                    });
                },
                { threshold: 0.05 }
            );

            panels.forEach(panel => observer.observe(panel));

        } else {

            panels.forEach(reveal);
        }

        // Animated numerical indicators

        const counters = dashboard.querySelectorAll(
            ".admin-stats h2, .overview-kpis h2"
        );

        counters.forEach(element => {

            const original = element.textContent.trim();

            const match = original.match(
                /^([\d,.]+)(\s*(?:RON|%|km))?$/i
            );

            if (!match) return;

            const numeric = match[1];
            const suffix = match[2] || "";

            // Accept English-style number formatting only.
            // Other formats remain unchanged.

            if (!/^(?:\d+|\d{1,3}(?:,\d{3})+)(?:\.\d+)?$/
                .test(numeric)) return;

            const target = Number(
                numeric.replace(/,/g, "")
            );

            if (!Number.isFinite(target)) return;

            const decimals = numeric.includes(".")
                ? numeric.split(".")[1].length
                : 0;

            const formatter = new Intl.NumberFormat(
                "en-US",
                {
                    minimumFractionDigits: decimals,
                    maximumFractionDigits: decimals
                }
            );

            const duration = 1300;
            const start = performance.now();

            function animate(now) {

                const progress = Math.min(
                    (now - start) / duration,
                    1
                );

                const eased =
                    1 - Math.pow(1 - progress, 3);

                element.textContent =
                    formatter.format(target * eased) +
                    suffix;

                if (progress < 1) {

                    requestAnimationFrame(animate);

                } else {

                    element.textContent = original;
                }
            }

            requestAnimationFrame(animate);
        });
    }

    if (document.readyState === "loading") {

        document.addEventListener(
            "DOMContentLoaded",
            initialize,
            { once: true }
        );

    } else {

        initialize();
    }

})();
