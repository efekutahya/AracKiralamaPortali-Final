// ──────────────────────────────────────────────────────
// RentaCar — Global JavaScript
// ──────────────────────────────────────────────────────

$(function () {
    buildNavbar();

    // ── Global 401 yakalayıcı — token süresi dolduysa otomatik çıkış
    $(document).ajaxError(function (e, xhr) {
        if (xhr.status === 401) {
            sessionStorage.removeItem('cr_token');
            sessionStorage.removeItem('cr_user');
            window.location.href = '/Account/Logout';
        }
    });
});

// ── Navbar dinamik güncelleme ──────────────────────────
function buildNavbar() {
    const $nav = $('#authNav');
    $nav.empty();

    if (isLoggedIn()) {
        const u = getUser();
        let html = '';

        if (isAdmin()) {
            html += `<li class="nav-item">
                <a class="nav-link text-warning" href="/Admin/Dashboard">
                    <i class="fas fa-tachometer-alt me-1"></i>Admin
                </a>
            </li>`;
        }

        html += `<li class="nav-item">
            <a class="nav-link" href="/Rental/MyRentals">
                <i class="fas fa-list me-1"></i>Kiralamalarım
            </a>
        </li>
        <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" data-bs-toggle="dropdown">
                <i class="fas fa-user-circle me-1 text-warning"></i>${u.fullName || u.email}
            </a>
            <ul class="dropdown-menu dropdown-menu-end">
                <li><span class="dropdown-item-text small text-muted">${u.email}</span></li>
                <li><hr class="dropdown-divider"></li>
                <li><a class="dropdown-item" href="/Account/Profile">
                    <i class="fas fa-user-edit me-2"></i>Profilim
                </a></li>
                <li><a class="dropdown-item text-danger" href="#" onclick="logout()">
                    <i class="fas fa-sign-out-alt me-2"></i>Çıkış Yap
                </a></li>
            </ul>
        </li>`;

        $nav.html(html);
    } else {
        $nav.html(`
            <li class="nav-item"><a class="nav-link" href="/Account/Login">Giriş Yap</a></li>
            <li class="nav-item"><a class="nav-link btn btn-warning text-white px-3 ms-2 rounded" href="/Account/Register">Kayıt Ol</a></li>
        `);
    }
}

// ── Çıkış ─────────────────────────────────────────────
function logout() {
    sessionStorage.removeItem('cr_token');
    sessionStorage.removeItem('cr_user');
    window.location.href = '/Account/Logout';
}
