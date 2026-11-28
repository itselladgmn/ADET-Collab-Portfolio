// Highlights the nav pill of the section currently on screen.
(function () {
    var links = document.querySelectorAll(".pills a[data-section]");
    var sections = document.querySelectorAll("section[id]");

    function setActive(id) {
        links.forEach(function (a) {
            a.classList.toggle("active", a.dataset.section === id);
        });
    }

    links.forEach(function (a) {
        a.addEventListener("click", function () { setActive(a.dataset.section); });
    });

    if ("IntersectionObserver" in window) {
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) setActive(entry.target.id);
            });
        }, { threshold: 0.45 });
        sections.forEach(function (s) { observer.observe(s); });
    }
})();
