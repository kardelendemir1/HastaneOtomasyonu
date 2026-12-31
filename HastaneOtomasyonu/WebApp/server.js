const http = require('http');
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');

const PORT = Number(process.env.PORT) || 3000;
const PUBLIC_DIR = path.join(__dirname, 'public');
const DATA_DIR = path.join(__dirname, 'data');
const DB_FILE = path.join(DATA_DIR, 'db.json');

const sessions = new Map();

function hashPassword(password) {
  return crypto.createHash('sha256').update(String(password || '')).digest('hex');
}

function createInitialDb() {
  return {
    hastaneler: [
      { id: 1, il: 'İstanbul', ilce: 'Kadıköy', ad: 'DEMİRMED Kadıköy Hastanesi' },
      { id: 2, il: 'İstanbul', ilce: 'Nişantaşı', ad: 'DEMİRMED Nişantaşı Tıp Merkezi' },
      { id: 3, il: 'Ankara', ilce: 'Çankaya', ad: 'DEMİRMED Ankara Hastanesi' },
      { id: 4, il: 'İzmir', ilce: 'Konak', ad: 'DEMİRMED İzmir Hastanesi' }
    ],
    poliklinikler: [
      { id: 1, ad: 'Beyin ve Sinir Cerrahisi' },
      { id: 2, ad: 'Dahiliye (İç Hastalıkları)' },
      { id: 3, ad: 'Kardiyoloji' },
      { id: 4, ad: 'Göz Hastalıkları' },
      { id: 5, ad: 'Ortopedi ve Travmatoloji' },
      { id: 6, ad: 'Dermatoloji (Cildiye)' }
    ],
    doktorlar: [
      { id: 1, hastaneId: 1, poliklinikId: 1, unvan: 'Op. Dr.', adSoyad: 'Ali Aslan', kullaniciKodu: 'DR101', sifreHash: hashPassword('123456') },
      { id: 2, hastaneId: 1, poliklinikId: 2, unvan: 'Uzm. Dr.', adSoyad: 'Ayşe Yılmaz', kullaniciKodu: 'DR102', sifreHash: hashPassword('123456') },
      { id: 3, hastaneId: 1, poliklinikId: 3, unvan: 'Prof. Dr.', adSoyad: 'Kemal Demir', kullaniciKodu: 'DR103', sifreHash: hashPassword('123456') },
      { id: 4, hastaneId: 2, poliklinikId: 4, unvan: 'Op. Dr.', adSoyad: 'Zeynep Arslan', kullaniciKodu: 'DR104', sifreHash: hashPassword('123456') },
      { id: 5, hastaneId: 2, poliklinikId: 5, unvan: 'Op. Dr.', adSoyad: 'Burak Çelik', kullaniciKodu: 'DR105', sifreHash: hashPassword('123456') },
      { id: 6, hastaneId: 3, poliklinikId: 2, unvan: 'Uzm. Dr.', adSoyad: 'Canan Aydın', kullaniciKodu: 'DR106', sifreHash: hashPassword('123456') },
      { id: 7, hastaneId: 3, poliklinikId: 6, unvan: 'Uzm. Dr.', adSoyad: 'Selin Yıldız', kullaniciKodu: 'DR107', sifreHash: hashPassword('123456') },
      { id: 8, hastaneId: 4, poliklinikId: 1, unvan: 'Doç. Dr.', adSoyad: 'Murat Aksoy', kullaniciKodu: 'DR108', sifreHash: hashPassword('123456') }
    ],
    hastalar: [
      {
        id: 1,
        tc: '11111111110',
        ad: 'Kardelen',
        soyad: 'Demir',
        eposta: 'kardelen.demir@ornek.com',
        telefon: '05383860423',
        dogumTarihi: '2003-09-03',
        boy: 172,
        kilo: 68,
        sifreHash: hashPassword('123456'),
        kayitTarihi: new Date().toISOString()
      }
    ],
    randevular: [
      {
        id: 1,
        hastaId: 1,
        doktorId: 1,
        tarih: getNextWeekday(2),
        saat: '10:15',
        durum: 'Onaylandı',
        not: 'Kontrol muayenesi',
        olusturmaTarihi: new Date().toISOString()
      }
    ]
  };
}

function getNextWeekday(offsetDays) {
  const d = new Date();
  d.setDate(d.getDate() + offsetDays);
  while (d.getDay() === 0 || d.getDay() === 6) {
    d.setDate(d.getDate() + 1);
  }
  return d.toISOString().slice(0, 10);
}

function ensureDb() {
  if (!fs.existsSync(DATA_DIR)) fs.mkdirSync(DATA_DIR, { recursive: true });
  if (!fs.existsSync(DB_FILE)) {
    fs.writeFileSync(DB_FILE, JSON.stringify(createInitialDb(), null, 2), 'utf8');
  }
}

function readDb() {
  ensureDb();
  return JSON.parse(fs.readFileSync(DB_FILE, 'utf8'));
}

function writeDb(db) {
  fs.writeFileSync(DB_FILE, JSON.stringify(db, null, 2), 'utf8');
}

function parseCookies(req) {
  const header = req.headers.cookie || '';
  const map = {};
  for (const part of header.split(';')) {
    const idx = part.indexOf('=');
    if (idx > 0) {
      map[part.slice(0, idx).trim()] = decodeURIComponent(part.slice(idx + 1).trim());
    }
  }
  return map;
}

function getSession(req) {
  const cookies = parseCookies(req);
  const sid = cookies.dm_sid;
  if (!sid || !sessions.has(sid)) return null;
  return { sid, ...sessions.get(sid) };
}

function sendJson(res, statusCode, payload, extraHeaders = {}) {
  const body = JSON.stringify(payload);
  res.writeHead(statusCode, {
    'Content-Type': 'application/json; charset=utf-8',
    'Cache-Control': 'no-store',
    ...extraHeaders
  });
  res.end(body);
}

function readBody(req) {
  return new Promise((resolve, reject) => {
    let raw = '';
    req.on('data', chunk => {
      raw += chunk;
      if (raw.length > 1e6) {
        req.destroy();
        reject(new Error('İstek boyutu çok büyük.'));
      }
    });
    req.on('end', () => {
      if (!raw) return resolve({});
      try {
        resolve(JSON.parse(raw));
      } catch {
        reject(new Error('Geçersiz JSON gövdesi.'));
      }
    });
    req.on('error', reject);
  });
}

function verifyTc(tc) {
  return typeof tc === 'string' && /^[1-9][0-9]{10}$/.test(tc);
}

function sanitizeHasta(h) {
  const { sifreHash, ...safe } = h;
  return safe;
}

function sanitizeDoktor(d) {
  const { sifreHash, ...safe } = d;
  return safe;
}

function enrichAppointment(r, db) {
  const doktor = db.doktorlar.find(d => d.id === r.doktorId);
  const hastane = doktor ? db.hastaneler.find(h => h.id === doktor.hastaneId) : null;
  const poliklinik = doktor ? db.poliklinikler.find(p => p.id === doktor.poliklinikId) : null;
  const hasta = db.hastalar.find(h => h.id === r.hastaId);
  return {
    ...r,
    hastaneAd: hastane ? hastane.ad : '-',
    il: hastane ? hastane.il : '-',
    poliklinikAd: poliklinik ? poliklinik.ad : '-',
    doktorAd: doktor ? `${doktor.unvan} ${doktor.adSoyad}` : '-',
    hastaAd: hasta ? `${hasta.ad} ${hasta.soyad}` : '-',
    hastaTc: hasta ? hasta.tc : '-',
    hastaBoy: hasta ? hasta.boy : null,
    hastaKilo: hasta ? hasta.kilo : null,
    hastaDogumTarihi: hasta ? hasta.dogumTarihi : null
  };
}

async function handleApi(req, res, urlPath) {
  const method = req.method;

  if (method === 'GET' && urlPath === '/api/me') {
    const sess = getSession(req);
    if (!sess) return sendJson(res, 200, { authenticated: false });
    const db = readDb();
    if (sess.role === 'hasta') {
      const hasta = db.hastalar.find(h => h.id === sess.userId);
      if (!hasta) return sendJson(res, 200, { authenticated: false });
      return sendJson(res, 200, { authenticated: true, role: 'hasta', user: sanitizeHasta(hasta) });
    }
    if (sess.role === 'doktor') {
      const doktor = db.doktorlar.find(d => d.id === sess.userId);
      if (!doktor) return sendJson(res, 200, { authenticated: false });
      const hastane = db.hastaneler.find(h => h.id === doktor.hastaneId);
      const poliklinik = db.poliklinikler.find(p => p.id === doktor.poliklinikId);
      return sendJson(res, 200, {
        authenticated: true,
        role: 'doktor',
        user: {
          ...sanitizeDoktor(doktor),
          hastaneAd: hastane ? hastane.ad : '',
          poliklinikAd: poliklinik ? poliklinik.ad : ''
        }
      });
    }
    return sendJson(res, 200, { authenticated: false });
  }

  if (method === 'POST' && urlPath === '/api/auth/register') {
    const body = await readBody(req);
    const tc = String(body.tc || '').trim();
    const ad = String(body.ad || '').trim();
    const soyad = String(body.soyad || '').trim();
    const eposta = String(body.eposta || '').trim();
    const telefon = String(body.telefon || '').trim();
    const dogumTarihi = String(body.dogumTarihi || '').trim();
    const boy = Number(body.boy) || null;
    const kilo = Number(body.kilo) || null;
    const sifre = String(body.sifre || '');

    if (!verifyTc(tc)) return sendJson(res, 400, { error: 'Geçerli 11 haneli bir T.C. Kimlik No giriniz.' });
    if (!ad || !soyad) return sendJson(res, 400, { error: 'Ad ve soyad zorunludur.' });
    if (!dogumTarihi) return sendJson(res, 400, { error: 'Doğum tarihi zorunludur.' });
    if (sifre.length < 6) return sendJson(res, 400, { error: 'Şifre en az 6 karakter olmalıdır.' });

    const db = readDb();
    if (db.hastalar.some(h => h.tc === tc)) {
      return sendJson(res, 409, { error: 'Bu T.C. Kimlik No ile kayıtlı bir hesap zaten var.' });
    }

    const nextId = db.hastalar.reduce((m, h) => Math.max(m, h.id), 0) + 1;
    const yeniHasta = {
      id: nextId,
      tc,
      ad,
      soyad,
      eposta,
      telefon,
      dogumTarihi,
      boy,
      kilo,
      sifreHash: hashPassword(sifre),
      kayitTarihi: new Date().toISOString()
    };
    db.hastalar.push(yeniHasta);
    writeDb(db);

    const sid = crypto.randomBytes(24).toString('hex');
    sessions.set(sid, { role: 'hasta', userId: yeniHasta.id });
    return sendJson(res, 201, { role: 'hasta', user: sanitizeHasta(yeniHasta) }, {
      'Set-Cookie': `dm_sid=${sid}; HttpOnly; Path=/; SameSite=Lax`
    });
  }

  if (method === 'POST' && urlPath === '/api/auth/login') {
    const body = await readBody(req);
    const tc = String(body.tc || '').trim();
    const sifre = String(body.sifre || '');
    const db = readDb();
    const hasta = db.hastalar.find(h => h.tc === tc && h.sifreHash === hashPassword(sifre));
    if (!hasta) {
      return sendJson(res, 401, { error: 'T.C. Kimlik No veya şifre hatalı.' });
    }
    const sid = crypto.randomBytes(24).toString('hex');
    sessions.set(sid, { role: 'hasta', userId: hasta.id });
    return sendJson(res, 200, { role: 'hasta', user: sanitizeHasta(hasta) }, {
      'Set-Cookie': `dm_sid=${sid}; HttpOnly; Path=/; SameSite=Lax`
    });
  }

  if (method === 'POST' && urlPath === '/api/auth/doctor-login') {
    const body = await readBody(req);
    const kod = String(body.kod || '').trim().toUpperCase();
    const sifre = String(body.sifre || '');
    const db = readDb();
    const doktor = db.doktorlar.find(d => d.kullaniciKodu.toUpperCase() === kod && d.sifreHash === hashPassword(sifre));
    if (!doktor) {
      return sendJson(res, 401, { error: 'Hekim kodu veya şifre hatalı.' });
    }
    const hastane = db.hastaneler.find(h => h.id === doktor.hastaneId);
    const poliklinik = db.poliklinikler.find(p => p.id === doktor.poliklinikId);
    const sid = crypto.randomBytes(24).toString('hex');
    sessions.set(sid, { role: 'doktor', userId: doktor.id });
    return sendJson(res, 200, {
      role: 'doktor',
      user: {
        ...sanitizeDoktor(doktor),
        hastaneAd: hastane ? hastane.ad : '',
        poliklinikAd: poliklinik ? poliklinik.ad : ''
      }
    }, {
      'Set-Cookie': `dm_sid=${sid}; HttpOnly; Path=/; SameSite=Lax`
    });
  }

  if (method === 'POST' && urlPath === '/api/auth/logout') {
    const sess = getSession(req);
    if (sess) sessions.delete(sess.sid);
    return sendJson(res, 200, { ok: true }, {
      'Set-Cookie': 'dm_sid=; HttpOnly; Path=/; Max-Age=0; SameSite=Lax'
    });
  }

  if (method === 'GET' && urlPath === '/api/catalog') {
    const db = readDb();
    return sendJson(res, 200, {
      hastaneler: db.hastaneler,
      poliklinikler: db.poliklinikler,
      doktorlar: db.doktorlar.map(sanitizeDoktor)
    });
  }

  if (method === 'GET' && urlPath.startsWith('/api/slots')) {
    const u = new URL(req.url, `http://localhost:${PORT}`);
    const doktorId = Number(u.searchParams.get('doktorId'));
    const tarih = u.searchParams.get('tarih');
    const db = readDb();
    const dolu = db.randevular
      .filter(r => r.doktorId === doktorId && r.tarih === tarih && r.durum === 'Onaylandı')
      .map(r => r.saat);
    return sendJson(res, 200, { dolu });
  }

  const sess = getSession(req);
  if (!sess) return sendJson(res, 401, { error: 'Oturum açmanız gerekiyor.' });

  if (method === 'PUT' && urlPath === '/api/profile') {
    if (sess.role !== 'hasta') return sendJson(res, 403, { error: 'Yetkisiz işlem.' });
    const body = await readBody(req);
    const db = readDb();
    const hasta = db.hastalar.find(h => h.id === sess.userId);
    if (!hasta) return sendJson(res, 404, { error: 'Hasta bulunamadı.' });
    hasta.telefon = String(body.telefon || '').trim();
    hasta.eposta = String(body.eposta || '').trim();
    if (body.boy) hasta.boy = Number(body.boy);
    if (body.kilo) hasta.kilo = Number(body.kilo);
    writeDb(db);
    return sendJson(res, 200, { user: sanitizeHasta(hasta) });
  }

  if (method === 'GET' && urlPath === '/api/appointments') {
    const db = readDb();
    const list = sess.role === 'hasta'
      ? db.randevular.filter(r => r.hastaId === sess.userId)
      : db.randevular.filter(r => r.doktorId === sess.userId);
    list.sort((a, b) => `${b.tarih} ${b.saat}`.localeCompare(`${a.tarih} ${a.saat}`));
    return sendJson(res, 200, { items: list.map(r => enrichAppointment(r, db)) });
  }

  if (method === 'POST' && urlPath === '/api/appointments') {
    if (sess.role !== 'hasta') return sendJson(res, 403, { error: 'Sadece hastalar randevu alabilir.' });
    const body = await readBody(req);
    const doktorId = Number(body.doktorId);
    const tarih = String(body.tarih || '').trim();
    const saat = String(body.saat || '').trim();
    const not = String(body.not || '').trim();

    if (!doktorId || !tarih || !saat) {
      return sendJson(res, 400, { error: 'Doktor, tarih ve saat seçimi zorunludur.' });
    }

    const db = readDb();
    const doktor = db.doktorlar.find(d => d.id === doktorId);
    if (!doktor) return sendJson(res, 404, { error: 'Hekim bulunamadı.' });

    const slotTaken = db.randevular.some(
      r => r.doktorId === doktorId && r.tarih === tarih && r.saat === saat && r.durum === 'Onaylandı'
    );
    if (slotTaken) {
      return sendJson(res, 409, { error: 'Seçtiğiniz saat dilimi dolu. Lütfen başka bir saat seçiniz.' });
    }

    const sameClinicSameDay = db.randevular.some(r => {
      if (r.hastaId !== sess.userId || r.tarih !== tarih || r.durum !== 'Onaylandı') return false;
      const d = db.doktorlar.find(x => x.id === r.doktorId);
      return d && d.poliklinikId === doktor.poliklinikId;
    });
    if (sameClinicSameDay) {
      return sendJson(res, 409, { error: 'Aynı gün içinde aynı poliklinikten birden fazla aktif randevu alamazsınız.' });
    }

    const nextId = db.randevular.reduce((m, r) => Math.max(m, r.id), 0) + 1;
    const yeni = {
      id: nextId,
      hastaId: sess.userId,
      doktorId,
      tarih,
      saat,
      durum: 'Onaylandı',
      not,
      olusturmaTarihi: new Date().toISOString()
    };
    db.randevular.push(yeni);
    writeDb(db);
    return sendJson(res, 201, { item: enrichAppointment(yeni, db) });
  }

  if (method === 'PATCH' && urlPath.startsWith('/api/appointments/')) {
    const id = Number(urlPath.split('/')[3]);
    const body = await readBody(req);
    const db = readDb();
    const randevu = db.randevular.find(r => r.id === id);
    if (!randevu) return sendJson(res, 404, { error: 'Randevu bulunamadı.' });

    if (sess.role === 'hasta') {
      if (randevu.hastaId !== sess.userId) return sendJson(res, 403, { error: 'Yetkisiz işlem.' });
      if (body.durum !== 'İptal Edildi') return sendJson(res, 400, { error: 'Geçersiz durum.' });
      randevu.durum = 'İptal Edildi';
    } else if (sess.role === 'doktor') {
      if (randevu.doktorId !== sess.userId) return sendJson(res, 403, { error: 'Yetkisiz işlem.' });
      if (!['Tamamlandı', 'İptal Edildi'].includes(body.durum)) {
        return sendJson(res, 400, { error: 'Geçersiz durum.' });
      }
      randevu.durum = body.durum;
    }

    writeDb(db);
    return sendJson(res, 200, { item: enrichAppointment(randevu, db) });
  }

  return sendJson(res, 404, { error: 'Uç nokta bulunamadı.' });
}

const MIME_TYPES = {
  '.html': 'text/html; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.svg': 'image/svg+xml',
  '.json': 'application/json; charset=utf-8'
};

function serveStatic(res, urlPath) {
  let reqPath = urlPath === '/' ? '/index.html' : urlPath;
  const safePath = path.normalize(reqPath).replace(/^(\.\.[/\\])+/, '');
  let filePath = path.join(PUBLIC_DIR, safePath);
  if (!fs.existsSync(filePath) || fs.statSync(filePath).isDirectory()) {
    filePath = path.join(PUBLIC_DIR, 'index.html');
  }
  const ext = path.extname(filePath).toLowerCase();
  res.writeHead(200, { 'Content-Type': MIME_TYPES[ext] || 'application/octet-stream' });
  fs.createReadStream(filePath).pipe(res);
}

ensureDb();

const server = http.createServer(async (req, res) => {
  const urlPath = new URL(req.url, `http://localhost:${PORT}`).pathname;
  try {
    if (urlPath.startsWith('/api/')) {
      await handleApi(req, res, urlPath);
    } else {
      serveStatic(res, urlPath);
    }
  } catch (err) {
    console.error(err);
    sendJson(res, 500, { error: err.message || 'Sunucu hatası.' });
  }
});

server.listen(PORT, () => {
  console.log(`DEMIRMED Online Randevu Sistemi calisiyor: http://localhost:${PORT}`);
});
