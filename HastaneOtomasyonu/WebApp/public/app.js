const state = {
  user: null,
  role: null,
  view: 'home',
  catalog: { hastaneler: [], poliklinikler: [], doktorlar: [] },
  appointments: [],
  filterDurum: 'Tümü',
  booking: {
    il: '',
    hastaneId: '',
    poliklinikId: '',
    doktorId: '',
    tarih: getDefaultWeekday(),
    saat: '',
    not: '',
    doluSaatler: []
  }
};

const ALL_SLOTS = [
  '09:00', '09:15', '09:30', '09:45',
  '10:00', '10:15', '10:30', '10:45',
  '11:00', '11:15', '11:30', '11:45',
  '13:00', '13:15', '13:30', '13:45',
  '14:00', '14:15', '14:30', '14:45',
  '15:00', '15:15', '15:30', '15:45',
  '16:00', '16:15', '16:30'
];

function getDefaultWeekday() {
  const d = new Date();
  while (d.getDay() === 0 || d.getDay() === 6) {
    d.setDate(d.getDate() + 1);
  }
  return d.toISOString().slice(0, 10);
}

function calcAge(birthDateStr) {
  if (!birthDateStr) return '-';
  const b = new Date(birthDateStr);
  if (Number.isNaN(b.getTime())) return '-';
  const today = new Date();
  let age = today.getFullYear() - b.getFullYear();
  const m = today.getMonth() - b.getMonth();
  if (m < 0 || (m === 0 && today.getDate() < b.getDate())) age--;
  return `${age} yaşında`;
}

function formatDateTr(isoDate) {
  if (!isoDate) return '-';
  const [y, m, d] = isoDate.split('-');
  return `${d}.${m}.${y}`;
}

function showToast(msg, type = 'info') {
  const c = document.getElementById('toastContainer');
  const el = document.createElement('div');
  el.className = `toast ${type}`;
  el.textContent = msg;
  c.appendChild(el);
  setTimeout(() => el.remove(), 3400);
}

async function api(url, options = {}) {
  const res = await fetch(url, {
    headers: { 'Content-Type': 'application/json', ...(options.headers || {}) },
    ...options
  });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) {
    throw new Error(data.error || 'İşlem başarısız oldu.');
  }
  return data;
}

function navigate(view) {
  state.view = view;
  render();
}

async function init() {
  try {
    const [me, catalog] = await Promise.all([
      api('/api/me'),
      api('/api/catalog')
    ]);
    state.catalog = catalog;
    if (me.authenticated) {
      state.user = me.user;
      state.role = me.role;
      await loadAppointments();
      state.view = me.role === 'doktor' ? 'doctor-panel' : 'appointments';
    }
  } catch (err) {
    showToast(err.message, 'error');
  }
  render();
}

async function loadAppointments() {
  const data = await api('/api/appointments');
  state.appointments = data.items || [];
}

function renderNav() {
  const nav = document.getElementById('navLinks');
  const brandLink = document.getElementById('brandLink');
  brandLink.onclick = (e) => {
    e.preventDefault();
    if (!state.user) navigate('home');
    else if (state.role === 'doktor') navigate('doctor-panel');
    else navigate('appointments');
  };

  if (!state.user) {
    nav.innerHTML = `
      <button class="nav-btn ${state.view === 'login' ? 'active' : ''}" data-nav="login">Hasta Girişi</button>
      <button class="nav-btn ${state.view === 'doctor-login' ? 'active' : ''}" data-nav="doctor-login">Doktor Girişi</button>
      <button class="nav-btn nav-cta ${state.view === 'register' ? 'active' : ''}" data-nav="register">Kayıt Ol</button>
    `;
  } else if (state.role === 'hasta') {
    nav.innerHTML = `
      <button class="nav-btn ${state.view === 'appointments' ? 'active' : ''}" data-nav="appointments">Randevularım</button>
      <button class="nav-btn ${state.view === 'book' ? 'active' : ''}" data-nav="book">Yeni Randevu Al</button>
      <button class="nav-btn ${state.view === 'profile' ? 'active' : ''}" data-nav="profile">Profilim</button>
      <button class="nav-btn" id="btnLogout">Çıkış Yap</button>
    `;
  } else {
    nav.innerHTML = `
      <button class="nav-btn ${state.view === 'doctor-panel' ? 'active' : ''}" data-nav="doctor-panel">Hasta Randevuları</button>
      <button class="nav-btn" id="btnLogout">Çıkış Yap</button>
    `;
  }

  nav.querySelectorAll('[data-nav]').forEach(btn => {
    btn.addEventListener('click', () => navigate(btn.dataset.nav));
  });

  const logoutBtn = document.getElementById('btnLogout');
  if (logoutBtn) {
    logoutBtn.addEventListener('click', async () => {
      await api('/api/auth/logout', { method: 'POST' });
      state.user = null;
      state.role = null;
      state.appointments = [];
      navigate('home');
      showToast('Oturumunuz kapatıldı.', 'info');
    });
  }
}

function renderSplitShell(leftHtml) {
  return `
    <section class="split-page">
      <div class="split-left">${leftHtml}</div>
      <div class="split-right">
        <img src="/images/lobby.jpg" alt="DEMİRMED Modern Hastane Lobisi" />
      </div>
    </section>
  `;
}

function renderHome() {
  return renderSplitShell(`
    <div class="hero-card">
      <span class="hero-badge">MHRS UYUMLU ONLINE RANDEVU</span>
      <h1>DEMİRMED ONLİNE RANDEVU SİSTEMİNE HOŞGELDİNİZ</h1>
      <p>Türkiye'nin alanında uzman hekimleriyle görüşmek için doğru adrestesiniz.</p>
      <button class="btn btn-primary" id="heroBookBtn">Yeni Randevu Al</button>
      <div class="hero-features">
        <div class="hero-feature"><strong>7/24 Erişim</strong>Anlık slot seçimi</div>
        <div class="hero-feature"><strong>4 Şube</strong>Uzman poliklinikler</div>
        <div class="hero-feature"><strong>Hızlı Takip</strong>Tek tıkla iptal</div>
      </div>
    </div>
  `);
}

function renderLogin() {
  return renderSplitShell(`
    <div class="auth-card">
      <h2 class="auth-title">Giriş Yap</h2>
      <p class="auth-subtitle">Hasta randevu portalına erişin</p>
      <form id="loginForm">
        <div class="field">
          <label>T.C. Kimlik No</label>
          <input type="text" id="loginTc" maxlength="11" placeholder="11 haneli T.C. Kimlik No" required />
        </div>
        <div class="field">
          <label>Şifre</label>
          <input type="password" id="loginSifre" placeholder="Şifreniz" required />
        </div>
        <button type="submit" class="btn btn-primary btn-full">Giriş Yap</button>
      </form>
      <div class="demo-box">
        <span>Demo: <strong>11111111110</strong> / 123456</span>
        <button type="button" class="btn btn-secondary demo-fill-btn" id="fillDemoHasta">Doldur</button>
      </div>
      <div class="auth-footer">
        Hesabınız yok mu? <a href="#" id="goRegister">Şimdi kayıt olun.</a>
      </div>
    </div>
  `);
}

function renderDoctorLogin() {
  return renderSplitShell(`
    <div class="auth-card">
      <h2 class="auth-title">Doktor Girişi</h2>
      <p class="auth-subtitle">Hekim randevu ve muayene yönetim paneli</p>
      <form id="doctorLoginForm">
        <div class="field">
          <label>Hekim Kodu</label>
          <input type="text" id="docKod" placeholder="Örn: DR101" required />
        </div>
        <div class="field">
          <label>Şifre</label>
          <input type="password" id="docSifre" placeholder="Şifreniz" required />
        </div>
        <button type="submit" class="btn btn-primary btn-full">Hekim Girişi Yap</button>
      </form>
      <div class="demo-box">
        <span>Demo: <strong>DR101</strong> (Op. Dr. Ali Aslan) / 123456</span>
        <button type="button" class="btn btn-secondary demo-fill-btn" id="fillDemoDoc">Doldur</button>
      </div>
    </div>
  `);
}

function renderRegister() {
  return renderSplitShell(`
    <div class="auth-card auth-card-register">
      <h2 class="auth-title">Kayıt Ol</h2>
      <p class="auth-subtitle">Yeni hasta hesabı oluşturun</p>
      <form id="registerForm">
        <div class="form-grid-2">
          <div class="field">
            <label>Ad</label>
            <input type="text" id="regAd" required />
          </div>
          <div class="field">
            <label>Soyad</label>
            <input type="text" id="regSoyad" required />
          </div>
        </div>
        <div class="field">
          <label>T.C. Kimlik No</label>
          <input type="text" id="regTc" maxlength="11" placeholder="11 haneli T.C. Kimlik No" required />
        </div>
        <div class="field">
          <label>E-posta</label>
          <input type="email" id="regEposta" placeholder="ornek@mail.com" />
        </div>
        <div class="field">
          <label>Telefon</label>
          <input type="tel" id="regTel" placeholder="05XX XXX XX XX" />
        </div>
        <div class="field">
          <label>Doğum Tarihi</label>
          <input type="date" id="regDogum" required />
        </div>
        <div class="form-grid-2">
          <div class="field">
            <label>Boy (cm)</label>
            <input type="number" id="regBoy" min="50" max="250" placeholder="172" />
          </div>
          <div class="field">
            <label>Kilo (kg)</label>
            <input type="number" id="regKilo" min="15" max="300" placeholder="68" />
          </div>
        </div>
        <div class="form-grid-2">
          <div class="field">
            <label>Şifre</label>
            <input type="password" id="regSifre" minlength="6" required />
          </div>
          <div class="field">
            <label>Şifre Tekrar</label>
            <input type="password" id="regSifreTekrar" minlength="6" required />
          </div>
        </div>
        <button type="submit" class="btn btn-primary btn-full">Kayıt Ol</button>
      </form>
      <div class="auth-footer">
        Zaten hesabınız var mı? <a href="#" id="goLogin">Giriş yapın.</a>
      </div>
    </div>
  `);
}

function getStatusBadge(durum) {
  if (durum === 'Onaylandı') return '<span class="status-badge status-onaylandi">Onaylandı</span>';
  if (durum === 'Tamamlandı') return '<span class="status-badge status-tamamlandi">Tamamlandı</span>';
  return '<span class="status-badge status-iptal">İptal Edildi</span>';
}

function renderAppointments() {
  const filters = ['Tümü', 'Onaylandı', 'Tamamlandı', 'İptal Edildi'];
  const rows = state.appointments.filter(r => state.filterDurum === 'Tümü' || r.durum === state.filterDurum);

  return `
    <div class="page-container">
      <div class="section-card">
        <div class="page-header">
          <div>
            <h2>Randevularım</h2>
          </div>
          <div class="filter-pills">
            ${filters.map(f => `<button class="pill ${state.filterDurum === f ? 'active' : ''}" data-filter="${f}">${f}</button>`).join('')}
          </div>
          <button class="btn btn-primary" id="btnGoBook">+ Yeni Randevu Al</button>
        </div>

        ${rows.length === 0 ? `
          <div class="empty-state">
            <p>Seçili filtrede randevu bulunamadı.</p>
          </div>
        ` : `
          <div class="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Hastane</th>
                  <th>Poliklinik</th>
                  <th>Doktor</th>
                  <th>Tarih</th>
                  <th>Saat</th>
                  <th>Durum</th>
                  <th>İşlem</th>
                </tr>
              </thead>
              <tbody>
                ${rows.map(r => `
                  <tr>
                    <td><strong>${r.hastaneAd}</strong><br><small style="color:var(--text-muted)">${r.il}</small></td>
                    <td>${r.poliklinikAd}</td>
                    <td>${r.doktorAd}</td>
                    <td>${formatDateTr(r.tarih)}</td>
                    <td><strong>${r.saat}</strong></td>
                    <td>${getStatusBadge(r.durum)}</td>
                    <td>
                      ${r.durum === 'Onaylandı'
                        ? `<button class="btn btn-danger" data-cancel="${r.id}">İptal Et</button>`
                        : '<span style="color:var(--text-muted)">—</span>'}
                    </td>
                  </tr>
                `).join('')}
              </tbody>
            </table>
          </div>
        `}
      </div>
    </div>
  `;
}

function renderBook() {
  const iller = [...new Set(state.catalog.hastaneler.map(h => h.il))];
  if (!state.booking.il && iller.length) state.booking.il = iller[0];

  const hastaneler = state.catalog.hastaneler.filter(h => h.il === state.booking.il);
  if (!hastaneler.some(h => String(h.id) === String(state.booking.hastaneId))) {
    state.booking.hastaneId = hastaneler[0] ? String(hastaneler[0].id) : '';
  }

  const hastaneDoktorlari = state.catalog.doktorlar.filter(d => String(d.hastaneId) === String(state.booking.hastaneId));
  const poliklinikIds = [...new Set(hastaneDoktorlari.map(d => d.poliklinikId))];
  const poliklinikler = state.catalog.poliklinikler.filter(p => poliklinikIds.includes(p.id));
  if (!poliklinikler.some(p => String(p.id) === String(state.booking.poliklinikId))) {
    state.booking.poliklinikId = poliklinikler[0] ? String(poliklinikler[0].id) : '';
  }

  const doktorlar = hastaneDoktorlari.filter(d => String(d.poliklinikId) === String(state.booking.poliklinikId));
  if (!doktorlar.some(d => String(d.id) === String(state.booking.doktorId))) {
    state.booking.doktorId = doktorlar[0] ? String(doktorlar[0].id) : '';
  }

  const seciliDoktor = doktorlar.find(d => String(d.id) === String(state.booking.doktorId));
  const seciliHastane = hastaneler.find(h => String(h.id) === String(state.booking.hastaneId));
  const seciliPoliklinik = poliklinikler.find(p => String(p.id) === String(state.booking.poliklinikId));

  const dObj = new Date(state.booking.tarih + 'T00:00:00');
  const isWeekend = dObj.getDay() === 0 || dObj.getDay() === 6;
  const now = new Date();
  const todayStr = now.toISOString().slice(0, 10);

  return `
    <div class="page-container">
      <div class="booking-grid">
        <div class="section-card">
          <h2 style="font-size:1.3rem;font-weight:800;color:var(--brown-900);margin-bottom:18px;">1. Muayene Yeri ve Hekim</h2>
          <div class="field">
            <label>İl</label>
            <select id="bookIl">
              ${iller.map(il => `<option value="${il}" ${il === state.booking.il ? 'selected' : ''}>${il}</option>`).join('')}
            </select>
          </div>
          <div class="field">
            <label>Hastane</label>
            <select id="bookHastane">
              ${hastaneler.map(h => `<option value="${h.id}" ${String(h.id) === String(state.booking.hastaneId) ? 'selected' : ''}>${h.ad} (${h.ilce})</option>`).join('')}
            </select>
          </div>
          <div class="field">
            <label>Poliklinik</label>
            <select id="bookPoliklinik">
              ${poliklinikler.map(p => `<option value="${p.id}" ${String(p.id) === String(state.booking.poliklinikId) ? 'selected' : ''}>${p.ad}</option>`).join('')}
            </select>
          </div>
          <div class="field">
            <label>Hekim</label>
            <select id="bookDoktor">
              ${doktorlar.map(d => `<option value="${d.id}" ${String(d.id) === String(state.booking.doktorId) ? 'selected' : ''}>${d.unvan} ${d.adSoyad}</option>`).join('')}
            </select>
          </div>
          <div class="field">
            <label>Randevu Tarihi</label>
            <input type="date" id="bookTarih" min="${todayStr}" value="${state.booking.tarih}" />
          </div>
          <div class="field" style="margin-bottom:0">
            <label>Şikayet / Not (İsteğe Bağlı)</label>
            <textarea id="bookNot" rows="3" maxlength="250" placeholder="Kısa notunuzu yazabilirsiniz...">${state.booking.not}</textarea>
          </div>
        </div>

        <div class="section-card">
          <h2 style="font-size:1.3rem;font-weight:800;color:var(--brown-900);">2. Uygun Randevu Saatleri</h2>
          <p style="color:var(--text-muted);font-size:0.9rem;margin-top:4px;">
            ${seciliDoktor ? `${seciliDoktor.unvan} ${seciliDoktor.adSoyad} • ${formatDateTr(state.booking.tarih)}` : 'Hekim seçiniz'}
          </p>

          ${isWeekend ? `
            <div class="summary-box" style="margin-top:18px;">
              Hafta sonu poliklinik randevusu verilmemektedir. Lütfen hafta içi bir tarih seçiniz.
            </div>
          ` : `
            <div class="slots-grid">
              ${ALL_SLOTS.map(saat => {
                const dolu = state.booking.doluSaatler.includes(saat);
                const slotTime = new Date(`${state.booking.tarih}T${saat}:00`);
                const gecmis = slotTime <= now;
                const disabled = dolu || gecmis;
                const selected = state.booking.saat === saat && !disabled;
                return `<button type="button" class="slot-btn ${selected ? 'selected' : ''}" data-slot="${saat}" ${disabled ? 'disabled' : ''}>${dolu ? `${saat} (Dolu)` : saat}</button>`;
              }).join('')}
            </div>
          `}

          <div class="summary-box">
            ${state.booking.saat && !isWeekend && seciliDoktor
              ? `<strong>Seçili Randevu:</strong><br>${seciliHastane?.ad} / ${seciliPoliklinik?.ad}<br>${seciliDoktor.unvan} ${seciliDoktor.adSoyad} — <strong>${formatDateTr(state.booking.tarih)} ${state.booking.saat}</strong>`
              : 'Randevuyu tamamlamak için yukarıdan uygun bir saat dilimi seçiniz.'}
          </div>

          <button class="btn btn-primary btn-full" id="btnConfirmBooking" ${(!state.booking.saat || isWeekend) ? 'disabled' : ''}>
            Randevuyu Onayla
          </button>
        </div>
      </div>
    </div>
  `;
}

function renderProfile() {
  const u = state.user;
  const bmi = u.boy && u.kilo ? (u.kilo / Math.pow(u.boy / 100, 2)).toFixed(1) : '-';

  return `
    <div class="page-container">
      <div class="profile-card">
        <div class="profile-header">Profil Bilgilerim</div>
        <div class="profile-body">
          <div class="profile-layout">
            <div>
              <h3 class="profile-section-title">Kişisel ve Sağlık Bilgileri</h3>
              <div class="info-rows">
                <div class="info-row"><span class="info-label">Ad Soyad:</span><span>${u.ad} ${u.soyad}</span></div>
                <div class="info-row"><span class="info-label">T.C. Kimlik No:</span><span>${u.tc}</span></div>
                <div class="info-row"><span class="info-label">Yaş:</span><span>${calcAge(u.dogumTarihi)}</span></div>
                <div class="info-row"><span class="info-label">Boy:</span><span>${u.boy ? `${u.boy} cm` : '-'}</span></div>
                <div class="info-row"><span class="info-label">Kilo:</span><span>${u.kilo ? `${u.kilo} kg` : '-'}</span></div>
                <div class="info-row"><span class="info-label">Vücut Kitle İndeksi:</span><span>${bmi}</span></div>
              </div>
            </div>

            <div class="profile-form-box">
              <h3 class="profile-section-title">İletişim ve Ölçü Bilgilerini Güncelle</h3>
              <form id="profileForm">
                <div class="form-grid-2">
                  <div class="field">
                    <label>Telefon</label>
                    <input type="tel" id="profTel" value="${u.telefon || ''}" />
                  </div>
                  <div class="field">
                    <label>E-posta</label>
                    <input type="email" id="profEposta" value="${u.eposta || ''}" />
                  </div>
                  <div class="field">
                    <label>Boy (cm)</label>
                    <input type="number" id="profBoy" value="${u.boy || ''}" />
                  </div>
                  <div class="field">
                    <label>Kilo (kg)</label>
                    <input type="number" id="profKilo" value="${u.kilo || ''}" />
                  </div>
                </div>
                <button type="submit" class="btn btn-primary">Bilgileri Güncelle</button>
              </form>
            </div>
          </div>
        </div>
      </div>
    </div>
  `;
}

function renderDoctorPanel() {
  const u = state.user;
  return `
    <div class="page-container">
      <div class="section-card">
        <div class="page-header">
          <div>
            <h2>${u.unvan} ${u.adSoyad}</h2>
            <p style="color:var(--text-muted);margin-top:4px;">${u.hastaneAd} • ${u.poliklinikAd}</p>
          </div>
        </div>

        ${state.appointments.length === 0 ? `
          <div class="empty-state"><p>Henüz kayıtlı hasta randevunuz bulunmamaktadır.</p></div>
        ` : `
          <div class="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Hasta</th>
                  <th>T.C.</th>
                  <th>Yaş / Boy / Kilo</th>
                  <th>Tarih</th>
                  <th>Saat</th>
                  <th>Not</th>
                  <th>Durum</th>
                  <th>İşlem</th>
                </tr>
              </thead>
              <tbody>
                ${state.appointments.map(r => `
                  <tr>
                    <td><strong>${r.hastaAd}</strong></td>
                    <td>${r.hastaTc}</td>
                    <td>${calcAge(r.hastaDogumTarihi)} • ${r.hastaBoy || '-'} cm • ${r.hastaKilo || '-'} kg</td>
                    <td>${formatDateTr(r.tarih)}</td>
                    <td><strong>${r.saat}</strong></td>
                    <td>${r.not || '-'}</td>
                    <td>${getStatusBadge(r.durum)}</td>
                    <td>
                      ${r.durum === 'Onaylandı'
                        ? `<button class="btn btn-success" data-complete="${r.id}">Muayene Tamamlandı</button>`
                        : '<span style="color:var(--text-muted)">—</span>'}
                    </td>
                  </tr>
                `).join('')}
              </tbody>
            </table>
          </div>
        `}
      </div>
    </div>
  `;
}

async function fetchSlotsForCurrentDoctor() {
  if (!state.booking.doktorId || !state.booking.tarih) return;
  try {
    const data = await api(`/api/slots?doktorId=${state.booking.doktorId}&tarih=${state.booking.tarih}`);
    state.booking.doluSaatler = data.dolu || [];
    render();
  } catch (err) {
    showToast(err.message, 'error');
  }
}

function bindViewEvents() {
  const heroBtn = document.getElementById('heroBookBtn');
  if (heroBtn) heroBtn.onclick = () => navigate('login');

  const goReg = document.getElementById('goRegister');
  if (goReg) goReg.onclick = (e) => { e.preventDefault(); navigate('register'); };

  const goLog = document.getElementById('goLogin');
  if (goLog) goLog.onclick = (e) => { e.preventDefault(); navigate('login'); };

  const fillDemoHasta = document.getElementById('fillDemoHasta');
  if (fillDemoHasta) {
    fillDemoHasta.onclick = () => {
      document.getElementById('loginTc').value = '11111111110';
      document.getElementById('loginSifre').value = '123456';
    };
  }

  const fillDemoDoc = document.getElementById('fillDemoDoc');
  if (fillDemoDoc) {
    fillDemoDoc.onclick = () => {
      document.getElementById('docKod').value = 'DR101';
      document.getElementById('docSifre').value = '123456';
    };
  }

  const loginForm = document.getElementById('loginForm');
  if (loginForm) {
    loginForm.onsubmit = async (e) => {
      e.preventDefault();
      try {
        const res = await api('/api/auth/login', {
          method: 'POST',
          body: JSON.stringify({
            tc: document.getElementById('loginTc').value.trim(),
            sifre: document.getElementById('loginSifre').value
          })
        });
        state.user = res.user;
        state.role = res.role;
        await loadAppointments();
        showToast(`Hoş geldiniz, ${res.user.ad} ${res.user.soyad}`, 'success');
        navigate('appointments');
      } catch (err) {
        showToast(err.message, 'error');
      }
    };
  }

  const doctorLoginForm = document.getElementById('doctorLoginForm');
  if (doctorLoginForm) {
    doctorLoginForm.onsubmit = async (e) => {
      e.preventDefault();
      try {
        const res = await api('/api/auth/doctor-login', {
          method: 'POST',
          body: JSON.stringify({
            kod: document.getElementById('docKod').value.trim(),
            sifre: document.getElementById('docSifre').value
          })
        });
        state.user = res.user;
        state.role = res.role;
        await loadAppointments();
        showToast(`Hoş geldiniz, ${res.user.unvan} ${res.user.adSoyad}`, 'success');
        navigate('doctor-panel');
      } catch (err) {
        showToast(err.message, 'error');
      }
    };
  }

  const registerForm = document.getElementById('registerForm');
  if (registerForm) {
    registerForm.onsubmit = async (e) => {
      e.preventDefault();
      const sifre = document.getElementById('regSifre').value;
      const tekrar = document.getElementById('regSifreTekrar').value;
      if (sifre !== tekrar) {
        showToast('Şifreler eşleşmiyor.', 'error');
        return;
      }
      try {
        const res = await api('/api/auth/register', {
          method: 'POST',
          body: JSON.stringify({
            ad: document.getElementById('regAd').value.trim(),
            soyad: document.getElementById('regSoyad').value.trim(),
            tc: document.getElementById('regTc').value.trim(),
            eposta: document.getElementById('regEposta').value.trim(),
            telefon: document.getElementById('regTel').value.trim(),
            dogumTarihi: document.getElementById('regDogum').value,
            boy: document.getElementById('regBoy').value,
            kilo: document.getElementById('regKilo').value,
            sifre
          })
        });
        state.user = res.user;
        state.role = res.role;
        await loadAppointments();
        showToast('Kaydınız oluşturuldu!', 'success');
        navigate('appointments');
      } catch (err) {
        showToast(err.message, 'error');
      }
    };
  }

  const btnGoBook = document.getElementById('btnGoBook');
  if (btnGoBook) {
    btnGoBook.onclick = () => {
      navigate('book');
      fetchSlotsForCurrentDoctor();
    };
  }

  document.querySelectorAll('[data-filter]').forEach(btn => {
    btn.onclick = () => {
      state.filterDurum = btn.dataset.filter;
      render();
    };
  });

  document.querySelectorAll('[data-cancel]').forEach(btn => {
    btn.onclick = async () => {
      if (!confirm('Bu randevuyu iptal etmek istediğinize emin misiniz?')) return;
      try {
        await api(`/api/appointments/${btn.dataset.cancel}`, {
          method: 'PATCH',
          body: JSON.stringify({ durum: 'İptal Edildi' })
        });
        await loadAppointments();
        showToast('Randevu iptal edildi.', 'info');
        render();
      } catch (err) {
        showToast(err.message, 'error');
      }
    };
  });

  document.querySelectorAll('[data-complete]').forEach(btn => {
    btn.onclick = async () => {
      try {
        await api(`/api/appointments/${btn.dataset.complete}`, {
          method: 'PATCH',
          body: JSON.stringify({ durum: 'Tamamlandı' })
        });
        await loadAppointments();
        showToast('Muayene tamamlandı olarak işaretlendi.', 'success');
        render();
      } catch (err) {
        showToast(err.message, 'error');
      }
    };
  });

  // Booking events
  const bookIl = document.getElementById('bookIl');
  if (bookIl) {
    bookIl.onchange = () => {
      state.booking.il = bookIl.value;
      state.booking.hastaneId = '';
      state.booking.poliklinikId = '';
      state.booking.doktorId = '';
      state.booking.saat = '';
      render();
      fetchSlotsForCurrentDoctor();
    };
  }
  const bookHastane = document.getElementById('bookHastane');
  if (bookHastane) {
    bookHastane.onchange = () => {
      state.booking.hastaneId = bookHastane.value;
      state.booking.poliklinikId = '';
      state.booking.doktorId = '';
      state.booking.saat = '';
      render();
      fetchSlotsForCurrentDoctor();
    };
  }
  const bookPoliklinik = document.getElementById('bookPoliklinik');
  if (bookPoliklinik) {
    bookPoliklinik.onchange = () => {
      state.booking.poliklinikId = bookPoliklinik.value;
      state.booking.doktorId = '';
      state.booking.saat = '';
      render();
      fetchSlotsForCurrentDoctor();
    };
  }
  const bookDoktor = document.getElementById('bookDoktor');
  if (bookDoktor) {
    bookDoktor.onchange = () => {
      state.booking.doktorId = bookDoktor.value;
      state.booking.saat = '';
      fetchSlotsForCurrentDoctor();
    };
  }
  const bookTarih = document.getElementById('bookTarih');
  if (bookTarih) {
    bookTarih.onchange = () => {
      state.booking.tarih = bookTarih.value;
      state.booking.saat = '';
      fetchSlotsForCurrentDoctor();
    };
  }
  const bookNot = document.getElementById('bookNot');
  if (bookNot) {
    bookNot.oninput = () => { state.booking.not = bookNot.value; };
  }

  document.querySelectorAll('[data-slot]').forEach(btn => {
    btn.onclick = () => {
      state.booking.saat = btn.dataset.slot;
      render();
    };
  });

  const btnConfirmBooking = document.getElementById('btnConfirmBooking');
  if (btnConfirmBooking) {
    btnConfirmBooking.onclick = async () => {
      try {
        await api('/api/appointments', {
          method: 'POST',
          body: JSON.stringify({
            doktorId: Number(state.booking.doktorId),
            tarih: state.booking.tarih,
            saat: state.booking.saat,
            not: state.booking.not
          })
        });
        state.booking.saat = '';
        state.booking.not = '';
        await loadAppointments();
        showToast('Randevunuz onaylandı!', 'success');
        navigate('appointments');
      } catch (err) {
        showToast(err.message, 'error');
        fetchSlotsForCurrentDoctor();
      }
    };
  }

  const profileForm = document.getElementById('profileForm');
  if (profileForm) {
    profileForm.onsubmit = async (e) => {
      e.preventDefault();
      try {
        const res = await api('/api/profile', {
          method: 'PUT',
          body: JSON.stringify({
            telefon: document.getElementById('profTel').value.trim(),
            eposta: document.getElementById('profEposta').value.trim(),
            boy: document.getElementById('profBoy').value,
            kilo: document.getElementById('profKilo').value
          })
        });
        state.user = res.user;
        showToast('Profil bilgileriniz güncellendi.', 'success');
        render();
      } catch (err) {
        showToast(err.message, 'error');
      }
    };
  }
}

function render() {
  renderNav();
  const app = document.getElementById('app');

  if (state.view === 'home') app.innerHTML = renderHome();
  else if (state.view === 'login') app.innerHTML = renderLogin();
  else if (state.view === 'doctor-login') app.innerHTML = renderDoctorLogin();
  else if (state.view === 'register') app.innerHTML = renderRegister();
  else if (state.view === 'appointments') app.innerHTML = renderAppointments();
  else if (state.view === 'book') app.innerHTML = renderBook();
  else if (state.view === 'profile') app.innerHTML = renderProfile();
  else if (state.view === 'doctor-panel') app.innerHTML = renderDoctorPanel();

  bindViewEvents();
}

init();
