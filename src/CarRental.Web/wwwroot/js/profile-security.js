(() => {
    "use strict";

    const password = document.getElementById("NewPassword");
    const confirmation = document.getElementById("ConfirmPassword");
    const label = document.getElementById("passwordStrengthLabel");
    const match = document.getElementById("passwordMatch");

    const segments = document.querySelectorAll(
        ".password-strength span"
    );

    document.querySelectorAll(
        "[data-password-target]"
    ).forEach(button => {

        button.addEventListener("click", () => {

            const input = document.getElementById(
                button.dataset.passwordTarget
            );

            if (!input) return;

            const show = input.type === "password";

            input.type = show ? "text" : "password";

            button.textContent = show ? "Hide" : "Show";

            button.setAttribute(
                "aria-pressed", String(show)
            );
        });
    });

    if (!password || !confirmation || !label || !match)
        return;

    function updateStrength() {

        const value = password.value;

        let score = 0;

        if (value.length >= 12) score++;
        if (value.length >= 16) score++;

        if (/[a-z]/.test(value) &&
            /[A-Z]/.test(value)) score++;

        if (/[0-9]/.test(value) &&
            /[^a-zA-Z0-9]/.test(value)) score++;

        if (value.length < 12)
            score = Math.min(score, 1);

        const labels = [
            "Very weak",
            "Weak",
            "Fair",
            "Good",
            "Strong"
        ];

        const colors = [
            "#29364b",
            "#f87171",
            "#fbbf24",
            "#d5b681",
            "#4ade80"
        ];

        segments.forEach((segment, index) => {

            segment.style.backgroundColor =
                index < score
                    ? colors[score]
                    : colors[0];
        });

        if (!value) {

            label.textContent = "Minimum 12 characters";
            label.style.color = "#94a3b8";

        } else if (value.length < 12) {

            label.textContent =
                "Too short - " + value.length + "/12";

            label.style.color = "#f87171";

        } else {

            label.textContent = labels[score];
            label.style.color = colors[score];
        }

        updateMatch();
    }

    function updateMatch() {

        if (!confirmation.value) {
            match.textContent = "";
            return;
        }

        const equal =
            password.value === confirmation.value;

        match.textContent = equal
            ? "Passwords match"
            : "Passwords do not match";

        match.style.color = equal
            ? "#4ade80"
            : "#f87171";
    }

    password.addEventListener("input", updateStrength);

    confirmation.addEventListener("input", updateMatch);

    updateStrength();

})();
