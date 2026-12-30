document.addEventListener("DOMContentLoaded", function () {
    const currentRole = sessionStorage.getItem("userRole");
    const menuLinks = document.querySelectorAll(".sidebar-menu a[data-roles]");

    menuLinks.forEach(function (link) {
        const allowedRoles = link.dataset.roles.split(",");
        if (currentRole && !allowedRoles.includes(currentRole)) {
            link.style.display = "none";
        }
    });

    const userRoleName = sessionStorage.getItem("userRoleName");
    const userName = sessionStorage.getItem("userName");
    const sidebarUserName = document.getElementById("sidebarUserName");
    const sidebarUserRole = document.getElementById("sidebarUserRole");
    if (userName) {
        sidebarUserName.textContent = userName;
        sidebarUserRole.textContent = userRoleName || "Pengguna";
    } 
    else {
        sidebarUserName.textContent = "Pengguna";
        sidebarUserRole.textContent = "Belum memilih peran";
    }

    const headerUserRole = document.getElementById("headerUserRole");
    if (headerUserRole) {
        headerUserRole.textContent = userRoleName || "Pengguna";
    }

    const logoutButton = document.getElementById("logoutButton");
    if (logoutButton) {
        logoutButton.addEventListener("click", function () {
            sessionStorage.removeItem("userName");
            sessionStorage.removeItem("userRole");
            sessionStorage.removeItem("userRoleName");
            window.location.href = "/Peran";
        });
    }
});