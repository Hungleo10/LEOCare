document.addEventListener("DOMContentLoaded", function () {
    const mobileToggle = document.getElementById("mobileToggle");
    const mainNav = document.getElementById("mainNav");
    const accountToggle = document.getElementById("accountToggle");
    const accountDropdown = document.querySelector(".account-dropdown");
    const backToTop = document.getElementById("backToTop");
    const navDropdown = document.querySelector(".nav-dropdown");

    
    if (mobileToggle && mainNav) {
        mobileToggle.addEventListener("click", function () {
            const isOpen = mainNav.classList.toggle("active");

            mobileToggle.setAttribute("aria-expanded", String(isOpen));
            mobileToggle.innerHTML = isOpen
                ? '<i class="fa-solid fa-xmark"></i>'
                : '<i class="fa-solid fa-bars"></i>';
        });

        
        mainNav.querySelectorAll("a").forEach(function (link) {
            link.addEventListener("click", function () {
                if (window.innerWidth <= 850 &&
                    !link.classList.contains("dropdown-toggle")) {
                    mainNav.classList.remove("active");
                    mobileToggle.setAttribute("aria-expanded", "false");
                    mobileToggle.innerHTML = '<i class="fa-solid fa-bars"></i>';
                }
            });
        });
    }

    
    if (navDropdown) {
        const dropdownToggle = navDropdown.querySelector(".dropdown-toggle");

        if (dropdownToggle) {
            dropdownToggle.addEventListener("click", function (event) {
                if (window.innerWidth <= 850) {
                    event.preventDefault();
                    navDropdown.classList.toggle("open");
                }
            });
        }
    }

    
    if (accountToggle && accountDropdown) {
        accountToggle.addEventListener("click", function (event) {
            event.stopPropagation();

            const isOpen = accountDropdown.classList.toggle("open");
            accountToggle.setAttribute("aria-expanded", String(isOpen));
        });

        document.addEventListener("click", function (event) {
            if (!accountDropdown.contains(event.target)) {
                accountDropdown.classList.remove("open");
                accountToggle.setAttribute("aria-expanded", "false");
            }
        });
    }

    
    if (backToTop) {
        window.addEventListener("scroll", function () {
            if (window.scrollY > 350) {
                backToTop.classList.add("show");
            } else {
                backToTop.classList.remove("show");
            }
        });

        backToTop.addEventListener("click", function (event) {
            event.preventDefault();
            window.scrollTo({
                top: 0,
                behavior: "smooth"
            });
        });
    }
});