// ===== Настройки сайта =====
const CONFIG = { siteName: 'RustLab', defaultLang: 'ru' };

// Адрес своего прокси для данных игрока (Cloudflare Worker и т.п.), который хранит Steam API key.
// Ожидаемый ответ на GET PLAYER_API + '?q=<steamid|ник>':
// {steamid, name, avatar, profileUrl, created(ISO), country, level, vacBans, gameBans, communityBanned, rustHours}
// Пока пусто — показываем только ссылки на профили.
const PLAYER_API = '';

const I18N = {
  ru: {
    'nav.players': 'Игроки', 'nav.raid': 'Рейд-калькулятор', 'nav.tweaks': 'Твики',
    'hero.title': 'Всё для Rust в одном месте',
    'hero.sub': 'Поиск игроков по Steam ID, калькулятор рейдов и твики для игры.',
    'hero.cta': 'Найти игрока',
    'players.title': 'Поиск игроков', 'players.ph': 'SteamID64 или ссылка на профиль Steam…', 'players.btn': 'Найти',
    'players.bad': 'Введите SteamID64 (17 цифр, начинается с 7656119) или ссылку на профиль Steam.',
    'players.noapi': 'Расширенная статистика появится после подключения API. Пока доступны ссылки на профили.',
    'players.loading': 'Загрузка…', 'players.err': 'Не удалось получить данные игрока.',
    'p.created': 'Аккаунт создан', 'p.country': 'Страна', 'p.level': 'Уровень Steam', 'p.hours': 'Часов в Rust',
    'p.vac': 'VAC-баны', 'p.game': 'Игровые баны', 'p.comm': 'Бан сообщества', 'p.clean': 'Чисто', 'p.yes': 'Есть',
    'raid.title': 'Калькулятор рейдов', 'raid.method': 'Способ', 'raid.count': 'Кол-во', 'raid.sulfur': 'Серы',
    'raid.note': 'Значения приблизительные: зависят от стороны, углов и урона по объекту.',
    'tweaks.title': 'Твики', 'tweaks.d': 'Настройка ПК и графики, советы для новичков.',
    'soon': 'Скоро',
    'footer.disclaimer': 'Неофициальный проект. Не связан с Facepunch Studios. Rust является торговой маркой Facepunch Studios.'
  },
  en: {
    'nav.players': 'Players', 'nav.raid': 'Raid calculator', 'nav.tweaks': 'Tweaks',
    'hero.title': 'Everything for Rust in one place',
    'hero.sub': 'Player lookup by Steam ID, raid calculator and game tweaks.',
    'hero.cta': 'Find a player',
    'players.title': 'Player search', 'players.ph': 'SteamID64 or Steam profile link…', 'players.btn': 'Search',
    'players.bad': 'Enter a SteamID64 (17 digits, starts with 7656119) or a Steam profile link.',
    'players.noapi': 'Extended stats will appear once the API is connected. Profile links only for now.',
    'players.loading': 'Loading…', 'players.err': 'Could not load player data.',
    'p.created': 'Account created', 'p.country': 'Country', 'p.level': 'Steam level', 'p.hours': 'Rust hours',
    'p.vac': 'VAC bans', 'p.game': 'Game bans', 'p.comm': 'Community ban', 'p.clean': 'Clean', 'p.yes': 'Yes',
    'raid.title': 'Raid calculator', 'raid.method': 'Method', 'raid.count': 'Count', 'raid.sulfur': 'Sulfur',
    'raid.note': 'Approximate values: depend on side, corners and existing damage.',
    'tweaks.title': 'Tweaks', 'tweaks.d': 'PC and graphics setup, tips for new players.',
    'soon': 'Coming soon',
    'footer.disclaimer': 'Unofficial project. Not affiliated with Facepunch Studios. Rust is a trademark of Facepunch Studios.'
  }
};

// ===== Рейд: [название ru, en, C4, ракеты, сатчели] =====
const TARGETS = [
  ['Деревянная стена', 'Wood wall', 1, 2, 3],
  ['Каменная стена', 'Stone wall', 2, 4, 10],
  ['Металлическая стена', 'Metal wall', 4, 8, 23],
  ['Бронированная стена', 'Armored wall', 8, 15, 46],
  ['Деревянная дверь', 'Wooden door', 1, 2, 2],
  ['Металлическая дверь', 'Sheet metal door', 2, 4, 4],
  ['Гаражная дверь', 'Garage door', 3, 6, 9],
  ['Бронированная дверь', 'Armored door', 4, 8, 12]
];
const METHODS = [['C4', 'C4', 2, 2200, 'c4.png'], ['Ракета', 'Rocket', 3, 1400, 'rocket.png'], ['Сачель', 'Satchel', 4, 480, 'satchel.png']];

let LANG = 'ru';
const t = k => I18N[LANG][k] || k;
const esc = s => String(s).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));

function detectLang() {
  const saved = localStorage.getItem('lang');
  if (saved && I18N[saved]) return saved;
  return (navigator.language || '').toLowerCase().startsWith('ru') ? 'ru' : 'en';
}

function renderRaid() {
  const sel = document.getElementById('rTarget');
  const idx = +sel.value || 0;
  const qty = Math.max(1, +document.getElementById('rQty').value || 1);
  const tg = TARGETS[idx];
  document.getElementById('rRows').innerHTML = METHODS.map(m =>
    `<div class="row"><span class="n"><img class="ico" src="assets/img/${m[4]}" alt="">${LANG === 'ru' ? m[0] : m[1]}</span><span>${tg[m[2]] * qty}</span><span>${(tg[m[2]] * qty * m[3]).toLocaleString()}</span></div>`).join('');
}

function fillTargets() {
  const sel = document.getElementById('rTarget'), cur = sel.value || 0;
  sel.innerHTML = TARGETS.map((x, i) => `<option value="${i}">${esc(LANG === 'ru' ? x[0] : x[1])}</option>`).join('');
  sel.value = cur;
}

// ===== Игроки =====
function parseSteam(q) {
  q = q.trim();
  const m = q.match(/7656119\d{10}/);
  return m ? m[0] : null;
}

function links(id) {
  const L = [
    ['RustRadar', `https://rustradar.gg/players/${id}`],
    ['Steam', `https://steamcommunity.com/profiles/${id}`],
    ['BattleMetrics', `https://www.battlemetrics.com/players?filter%5Bsearch%5D=${id}`]
  ];
  return `<div class="plinks">` + L.map(([n, u]) => `<a class="btn" target="_blank" rel="noopener" href="${u}">${n}</a>`).join('') + `</div>`;
}

function stat(k, v) { return `<div class="stat"><small>${t(k)}</small><b>${esc(v)}</b></div>`; }

async function searchPlayer(e) {
  e.preventDefault();
  const out = document.getElementById('pResult'), note = document.getElementById('pNote');
  const id = parseSteam(document.getElementById('pInput').value);
  out.innerHTML = ''; note.textContent = '';
  if (!id) { note.textContent = t('players.bad'); return; }
  if (!PLAYER_API) {
    out.innerHTML = `<div class="card glass"><h3>${id}</h3>${links(id)}</div>`;
    note.textContent = t('players.noapi');
    return;
  }
  note.textContent = t('players.loading');
  try {
    const r = await fetch(PLAYER_API + '?q=' + encodeURIComponent(id));
    if (!r.ok) throw 0;
    const p = await r.json();
    const ban = n => n ? `${n}` : t('p.clean');
    out.innerHTML = `<div class="card glass pcard">` +
      (p.avatar ? `<img class="ava" src="${esc(p.avatar)}" alt="">` : '') +
      `<div><h3>${esc(p.name || id)}</h3><small>${id}</small></div>` +
      `<div class="stats">` +
      stat('p.created', p.created ? new Date(p.created).toLocaleDateString() : '—') +
      stat('p.country', p.country || '—') +
      stat('p.level', p.level ?? '—') +
      stat('p.hours', p.rustHours ?? '—') +
      stat('p.vac', ban(p.vacBans)) + stat('p.game', ban(p.gameBans)) +
      stat('p.comm', p.communityBanned ? t('p.yes') : t('p.clean')) +
      `</div>${links(id)}</div>`;
    note.textContent = '';
  } catch (_) {
    out.innerHTML = `<div class="card glass">${links(id)}</div>`;
    note.textContent = t('players.err');
  }
}

function setLang(lang) {
  if (!I18N[lang]) lang = CONFIG.defaultLang;
  LANG = lang;
  localStorage.setItem('lang', lang);
  document.documentElement.lang = lang;
  document.querySelectorAll('[data-i18n]').forEach(el => { const v = I18N[lang][el.dataset.i18n]; if (v !== undefined) el.textContent = v; });
  document.querySelectorAll('[data-i18n-ph]').forEach(el => { el.placeholder = I18N[lang][el.dataset.i18nPh] || ''; });
  document.querySelectorAll('.lang button').forEach(b => b.classList.toggle('active', b.dataset.lang === lang));
  document.title = CONFIG.siteName + ' — ' + I18N[lang]['hero.title'];
  fillTargets();
  renderRaid();
}

document.getElementById('siteName').textContent = CONFIG.siteName;
document.querySelectorAll('.lang button').forEach(b => b.addEventListener('click', () => setLang(b.dataset.lang)));
document.getElementById('pForm').addEventListener('submit', searchPlayer);
['rTarget', 'rQty'].forEach(id => document.getElementById(id).addEventListener('input', renderRaid));

const io = new IntersectionObserver(es => es.forEach(e => { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } }), { threshold: .12 });
document.querySelectorAll('.reveal').forEach(el => io.observe(el));

setLang(detectLang());
