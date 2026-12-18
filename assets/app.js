const CONFIG = { siteName: 'RustLab', defaultLang: 'ru', discord: 'https://discord.gg/qjAJckRta' };
const PLAYER_API = '';

const I18N = {
  ru: {
    'nav.players': 'Игроки', 'nav.raid': 'Рейд-калькулятор', 'nav.tweaks': 'Твики',
    'hero.title': 'Всё для Rust в одном месте',
    'hero.sub': 'RustLab — неофициальный сайт для игроков Rust: быстрый поиск игроков по Steam ID, калькулятор рейдов с иконками предметов и твики для игры. Выберите раздел ниже.',
    'hero.cta': 'Найти игрока',
    'home.title': 'Разделы сайта',
    'ex.players': 'Вставьте SteamID64 или ссылку на профиль и получите быстрые ссылки на RustRadar, Steam и BattleMetrics.',
    'ex.raid': 'Выберите постройку и узнайте, сколько C4, ракет и сачелей нужно, и сколько это серы.',
    'ex.tweaks': 'Настройка ПК и графики, советы для новичков. Раздел в разработке.',
    'open': 'Открыть',
    'players.title': 'Поиск игроков', 'players.ph': 'SteamID64 или ссылка на профиль Steam…', 'players.btn': 'Найти',
    'players.bad': 'Введите SteamID64 (17 цифр, начинается с 7656119) или ссылку на профиль Steam.',
    'players.noapi': 'Расширенная статистика появится после подключения API. Пока доступны ссылки на профили.',
    'players.loading': 'Загрузка…', 'players.err': 'Не удалось получить данные игрока.',
    'p.created': 'Аккаунт создан', 'p.country': 'Страна', 'p.level': 'Уровень Steam', 'p.hours': 'Часов в Rust',
    'p.vac': 'VAC-баны', 'p.game': 'Игровые баны', 'p.comm': 'Бан сообщества', 'p.clean': 'Чисто', 'p.yes': 'Есть',
    'tweaks.dd': 'LabOpti — твикер с переключателями: HAGS, MMCSS, приоритеты, отключение Game DVR и телеметрии, схема питания, настройки Rust и другое. Любой твик можно откатить.', 'tweaks.dl': 'Скачать установщик LabOpti (.exe)', 'tweaks.warn': 'Windows 10/11, нужны права администратора. Перед использованием создайте точку восстановления (есть кнопка в программе). Exe не подписан, SmartScreen может предупредить.', 'raid.title': 'Калькулятор рейдов', 'raid.method': 'Способ', 'raid.count': 'Кол-во', 'raid.sulfur': 'Серы',
    'raid.note': 'Значения приблизительные: зависят от стороны, углов и урона по объекту.',
    'tweaks.pc': '💻 Установщик LabOpti можно скачать только с компьютера (Windows 10/11).',
    'tweaks.pcerr': '⛔ Ошибка: LabOpti работает только на ПК с Windows. Откройте эту страницу на компьютере, чтобы скачать установщик.',
    'tweaks.title': 'Твики', 'tweaks.d': 'Настройка ПК и графики, советы для новичков.',
    'soon': 'Скоро',
    'footer.disclaimer': 'Неофициальный проект. Не связан с Facepunch Studios. Rust является торговой маркой Facepunch Studios.'
  },
  en: {
    'nav.players': 'Players', 'nav.raid': 'Raid calculator', 'nav.tweaks': 'Tweaks',
    'hero.title': 'Everything for Rust in one place',
    'hero.sub': 'RustLab is an unofficial site for Rust players: quick player lookup by Steam ID, a raid calculator with item icons and game tweaks. Pick a section below.',
    'hero.cta': 'Find a player',
    'home.title': 'Site sections',
    'ex.players': 'Paste a SteamID64 or profile link to get quick links to RustRadar, Steam and BattleMetrics.',
    'ex.raid': 'Pick a structure and see how much C4, rockets and satchels you need, and the sulfur cost.',
    'ex.tweaks': 'PC and graphics setup, tips for new players. Work in progress.',
    'open': 'Open',
    'players.title': 'Player search', 'players.ph': 'SteamID64 or Steam profile link…', 'players.btn': 'Search',
    'players.bad': 'Enter a SteamID64 (17 digits, starts with 7656119) or a Steam profile link.',
    'players.noapi': 'Extended stats will appear once the API is connected. Profile links only for now.',
    'players.loading': 'Loading…', 'players.err': 'Could not load player data.',
    'p.created': 'Account created', 'p.country': 'Country', 'p.level': 'Steam level', 'p.hours': 'Rust hours',
    'p.vac': 'VAC bans', 'p.game': 'Game bans', 'p.comm': 'Community ban', 'p.clean': 'Clean', 'p.yes': 'Yes',
    'tweaks.dd': 'LabOpti is a tweaker with toggles: HAGS, MMCSS, priorities, Game DVR and telemetry off, power plan, Rust settings and more. Every tweak can be reverted.', 'tweaks.dl': 'Download LabOpti installer (.exe)', 'tweaks.warn': 'Windows 10/11, administrator rights required. Create a restore point first (button inside the app). The exe is unsigned, SmartScreen may warn you.', 'raid.title': 'Raid calculator', 'raid.method': 'Method', 'raid.count': 'Count', 'raid.sulfur': 'Sulfur',
    'raid.note': 'Approximate values: depend on side, corners and existing damage.',
    'tweaks.pc': '💻 The LabOpti installer can only be downloaded on a PC (Windows 10/11).',
    'tweaks.pcerr': '⛔ Error: LabOpti only works on Windows PCs. Open this page on a computer to download the installer.',
    'tweaks.title': 'Tweaks', 'tweaks.d': 'PC and graphics setup, tips for new players.',
    'soon': 'Coming soon',
    'footer.disclaimer': 'Unofficial project. Not affiliated with Facepunch Studios. Rust is a trademark of Facepunch Studios.'
  }
};

// [ru, en, C4, ракеты, сачели, иконка, разрывные патроны, пропановые бомбы]; null = нет данных
const TARGETS = [
  ['Деревянная стена', 'Wood wall', 1, 2, 4, 'wall-wood.png', 48, 2],
  ['Каменная стена', 'Stone wall', 2, 4, 10, 'wall-stone.png', 182, 4],
  ['Металлическая стена', 'Metal wall', 4, 8, 23, 'wall-metal.png', 399, 8],
  ['Бронированная стена', 'Armored wall', 8, 15, 46, 'wall-armored.png', 798, 15],
  ['Деревянная дверь', 'Wooden door', 1, 2, 2, 'door-wood.png', 19, null],
  ['Металлическая дверь', 'Sheet metal door', 2, 4, 4, 'door-metal.png', 63, null],
  ['Гаражная дверь', 'Garage door', 3, 6, 9, 'door-garage.png', 150, null],
  ['Бронированная дверь', 'Armored door', 4, 8, 12, 'door-armored.png', 250, null],
  ['Шкаф с инструментами', 'Tool cupboard', null, null, 1, 'tc.png', 10, null]
];
// [ru, en, индекс в TARGETS, сера за штуку, иконка]
const METHODS = [
  ['C4', 'C4', 2, 2200, 'c4.png'],
  ['Ракета', 'Rocket', 3, 1400, 'rocket.png'],
  ['Сачель', 'Satchel', 4, 480, 'satchel.png'],
  ['Разрывной патрон', 'Explosive ammo', 6, 25, 'explosive-ammo.png'],
  ['Пропановая бомба', 'Propane bomb', 7, 900, 'propane-bomb.png']
];

let LANG = 'ru';

Object.assign(I18N.ru, {
  'nav.breed': 'Скрещивание', 'nav.cams': 'Коды камер',
  'ex.breed': 'Введите гены своих растений, укажите цель — калькулятор подберёт, что с чем скрестить, и покажет план по шагам.',
  'ex.cams': 'Все коды камер на монументах с сортировкой. Копирование в один клик — просто вставьте в компьютерную станцию.',
  'breed.title': 'Помощник скрещивания',
  'breed.d': 'Добавьте гены растений, которые у вас есть, задайте цель — и получите рецепт: какие клоны посадить вокруг семени и что получится.',
  'breed.pool': '1. Набор генов', 'breed.ph': 'Например: GGYHXW (можно несколько через пробел или запятую)',
  'breed.add': 'Добавить', 'breed.clear': 'Очистить', 'breed.demo': 'Пример',
  'breed.bad': 'Ген — это 6 букв из G, Y, H, W, X. Например: GYGHYX.',
  'breed.target': '2. Что нужно вырастить', 'breed.go': 'Подобрать рецепт',
  'breed.how': 'Цель — 6 букв, «?» означает «неважно». Справа — максимум растений-родителей вокруг семени.',
  'breed.empty': 'Сначала добавьте хотя бы 2 растения.',
  'breed.res': '3. Рецепты', 'breed.gen': 'Поколение', 'breed.parents': 'Посадите рядом', 'breed.result': 'Результат',
  'breed.match': 'совпадение', 'breed.rand': 'буква со знаком «?» — случайная из равных',
  'breed.steps': 'Как скрестить: посадите родителей в плантер вокруг пустой ячейки, затем посадите в неё семя. Когда семя дорастёт до стадии саженца (crossbreed), оно возьмёт самые сильные гены соседей. Срежьте клон и посадите его.',
  'breed.none': 'Из этого набора цель не получить. Добавьте больше растений с нужными генами.',
  'breed.got': 'Цель уже есть в наборе!',
  'g.G': 'рост', 'g.Y': 'урожай', 'g.H': 'стойкость', 'g.W': 'вода', 'g.X': 'ничего',
  'cams.title': 'Коды камер наблюдения',
  'cams.d': 'Нажмите на код — он скопируется. Вставьте его в компьютерную станцию (Computer Station). Коды подлодки (Underwater Labs) и военной базы генерируются на каждом сервере — их последние цифры смотрите на терминале на монументе.',
  'cams.ph': 'Поиск кода…', 'cams.all': 'Все монументы', 'cams.copied': 'Скопировано: ', 'cams.copyall': 'Скопировать все', 'cams.rnd': '+ 4 случайные цифры с терминала'
});
Object.assign(I18N.en, {
  'nav.breed': 'Crossbreeding', 'nav.cams': 'Camera codes',
  'ex.breed': 'Enter your plants\' genes, pick a goal — the calculator finds what to crossbreed and shows a step-by-step plan.',
  'ex.cams': 'Every monument camera code, sorted. One-click copy — just paste into a Computer Station.',
  'breed.title': 'Crossbreeding helper',
  'breed.d': 'Add the genes of plants you have, set a goal and get a recipe: which clones to plant around the seed and what you will get.',
  'breed.pool': '1. Gene pool', 'breed.ph': 'E.g. GGYHXW (several separated by space or comma)',
  'breed.add': 'Add', 'breed.clear': 'Clear', 'breed.demo': 'Example',
  'breed.bad': 'A genome is 6 letters of G, Y, H, W, X. E.g. GYGHYX.',
  'breed.target': '2. What to grow', 'breed.go': 'Find recipe',
  'breed.how': 'Goal is 6 letters, "?" means "any". On the right: max parent plants around the seed.',
  'breed.empty': 'Add at least 2 plants first.',
  'breed.res': '3. Recipes', 'breed.gen': 'Generation', 'breed.parents': 'Plant next to each other', 'breed.result': 'Result',
  'breed.match': 'match', 'breed.rand': 'a letter with "?" is random between tied genes',
  'breed.steps': 'How: plant the parents in a planter around an empty slot, then plant a seed in it. When the seed reaches the sapling (crossbreed) stage it takes the strongest genes from its neighbours. Take a clone and plant it.',
  'breed.none': 'The goal cannot be reached from this pool. Add more plants with the genes you need.',
  'breed.got': 'The goal is already in your pool!',
  'g.G': 'growth', 'g.Y': 'yield', 'g.H': 'hardiness', 'g.W': 'water', 'g.X': 'empty',
  'cams.title': 'CCTV camera codes',
  'cams.d': 'Click a code to copy it, then paste into a Computer Station. Underwater Labs and military base codes are generated per server — read their last digits on the terminal at the monument.',
  'cams.ph': 'Search code…', 'cams.all': 'All monuments', 'cams.copied': 'Copied: ', 'cams.copyall': 'Copy all', 'cams.rnd': '+ 4 random digits from the terminal'
});

// ===== Коды камер =====
// [ru, en, коды, генерируемые на сервере]
const CAMS = [
  ['Большая нефтевышка', 'Large Oil Rig', ['OILRIG2HELI','OILRIG2DOCK','OILRIG2EXHAUST','OILRIG2L1','OILRIG2L2','OILRIG2L3A','OILRIG2L3B','OILRIG2L4','OILRIG2L5','OILRIG2L6A','OILRIG2L6B','OILRIG2L6C','OILRIG2L6D']],
  ['Малая нефтевышка', 'Small Oil Rig', ['OILRIG1HELI','OILRIG1DOCK','OILRIG1L1','OILRIG1L2','OILRIG1L3','OILRIG1L4']],
  ['Ракетная шахта', 'Missile Silo', ['SILOTOWER','SILOMISSILE','SILOSHIPPING','SILOEXIT1','SILOEXIT2']],
  ['Сфера', 'Dome', ['DOME1','DOMETOP']],
  ['Аэропорт', 'Airfield', ['AIRFIELDHELIPAD']],
  ['Мирный город (Outpost)', 'Outpost', ['COMPOUNDSTREET','COMPOUNDCRUDE','COMPOUNDMUSIC','COMPOUNDCHILL']],
  ['Лагерь бандитов', 'Bandit Camp', ['CASINO','TOWNWEAPONS']],
  ['Радтаун', 'Radtown', ['RADTOWNHOUSE','RADTOWNSBL','RADTOWNAPARTMENTS']],
  ['Паромный терминал', 'Ferry Terminal', ['FERRYDOCK','FERRYPARKING','FERRYUTILITIES','FERRYLOGISTICS']],
  ['Грузовой корабль', 'Cargo Ship', ['CARGODECK','CARGOBRIDGE','CARGOSTERN','CARGOHOLD1','CARGOHOLD2']],
  ['Подводная лаборатория', 'Underwater Labs', ['LAB','AUXPOWER','BRIG','CANTINA','CAPTAINQUARTER','SECURITYHALL','CREWQUARTERS','LOCKERROOM','INFIRMARY','OPERATIONS','TECHCABINET','HALLWAY','CLASSIFIED'], true]
];
const CAMIMG = ['lor','sor','silo','dome','air','outpost','bandit','','','cargo',''];
function camPrev(i, code) {
  const im = CAMIMG[i];
  return `<div class="cprev">${im ? `<img src="assets/cams/${im}.jpg" alt="" loading="lazy" decoding="async">` : '<b class="nosig">NO SIGNAL</b>'}<span class="rec">● REC</span><span class="clabel">${esc(code)}</span></div>`;
}
function toast(msg) { const el = $('toast'); if (!el) return; el.textContent = msg; el.classList.add('show'); clearTimeout(toast.t); toast.t = setTimeout(() => el.classList.remove('show'), 1600); }
async function copyText(s) {
  try { await navigator.clipboard.writeText(s); }
  catch (_) { const ta = document.createElement('textarea'); ta.value = s; document.body.appendChild(ta); ta.select(); document.execCommand('copy'); ta.remove(); }
  toast(t('cams.copied') + (s.length > 40 ? s.slice(0, 40) + '…' : s));
}
function renderCams() {
  const q = ($('cSearch').value || '').trim().toUpperCase(), mon = $('cMon').value;
  $('cList').innerHTML = CAMS.map((m, i) => {
    if (mon !== '' && +mon !== i) return '';
    const codes = m[2].filter(c => !q || c.includes(q) || (m[0] + m[1]).toUpperCase().includes(q));
    if (!codes.length) return '';
    return `<div class="card glass cams"><div class="camhead"><h3>${esc(LANG === 'ru' ? m[0] : m[1])} <small>${codes.length}</small></h3>` +
      (m[3] ? '' : `<button class="btn sm" data-all="${i}" type="button">${t('cams.copyall')}</button>`) + `</div>` + camPrev(i, codes[0] + (m[3] ? '####' : '')) +
      (m[3] ? `<p class="note">${t('cams.rnd')}</p>` : '') +
      `<div class="codes">` + codes.map(c => `<button class="code" type="button" data-code="${c}">${c}${m[3] ? '<i>####</i>' : ''}</button>`).join('') + `</div></div>`;
  }).join('');
}
function initCams() {
  const sel = $('cMon');
  const fill = () => { const v = sel.value; sel.innerHTML = `<option value="">${t('cams.all')}</option>` + CAMS.map((m, i) => `<option value="${i}">${esc(LANG === 'ru' ? m[0] : m[1])}</option>`).join(''); sel.value = v; renderCams(); };
  initCams.fill = fill;
  $('cSearch').addEventListener('input', renderCams); sel.addEventListener('input', renderCams);
  $('cList').addEventListener('click', e => {
    const b = e.target.closest('[data-code]'); if (b) { copyText(b.dataset.code); b.classList.add('ok'); setTimeout(() => b.classList.remove('ok'), 700); return; }
    const a = e.target.closest('[data-all]'); if (a) copyText(CAMS[+a.dataset.all][2].join('\n'));
  });
}

// ===== Скрещивание =====
// Механика Rust: у семени в каждой из 6 позиций побеждает ген с наибольшим суммарным весом среди соседей.
// Красные (W, X) весят 1.0, зелёные (G, Y, H) — 0.6. При равенстве — случайный из лидеров.
const GW = { G: .6, Y: .6, H: .6, W: 1, X: 1 };
let POOL = JSON.parse(localStorage.getItem('breedPool') || '[]');
const geneHtml = s => [...s].map(c => `<span class="g g${c === '?' ? 'Q' : c}">${c}</span>`).join('');
function crossSlot(parents, k) {
  const w = {}; for (const p of parents) w[p[k]] = (w[p[k]] || 0) + GW[p[k]];
  const max = Math.max(...Object.values(w));
  return Object.keys(w).filter(g => Math.abs(w[g] - max) < 1e-9);
}
function cross(parents) { const r = []; for (let k = 0; k < 6; k++) r.push(crossSlot(parents, k)); return r; }
function matchProb(res, target) {
  let p = 1, m = 0;
  for (let k = 0; k < 6; k++) { if (target[k] === '?') { m++; continue; } const opts = res[k]; const hit = opts.includes(target[k]) ? 1 / opts.length : 0; p *= hit; m += hit; }
  return { p, m };
}
function multisets(n, size, start = 0, cur = [], out = []) {
  if (cur.length === size) { out.push(cur.slice()); return out; }
  for (let i = start; i < n; i++) { cur.push(i); multisets(n, size, i, cur, out); cur.pop(); }
  return out;
}
function solve(pool, target, maxP) {
  if (pool.some(g => [...target].every((c, k) => c === '?' || c === g[k]))) return { done: true };
  const best = (genes) => {
    const all = [];
    for (let s = 2; s <= maxP; s++) for (const ix of multisets(genes.length, s)) {
      if (new Set(ix).size < 2) continue;
      const ps = ix.map(i => genes[i]); const res = cross(ps); const sc = matchProb(res, target);
      all.push({ ps, res, ...sc });
    }
    all.sort((a, b) => b.p - a.p || b.m - a.m || a.ps.length - b.ps.length);
    return all;
  };
  const g1 = best(pool.slice(0, 14));
  const plans = g1.slice(0, 3).map(r => ({ steps: [r], p: r.p, m: r.m }));
  if (!g1.length || g1[0].p < 1) {
    // второе поколение: берём лучшие детерминированные результаты первого шага и скрещиваем снова
    const seen = new Set(pool), extra = [];
    for (const r of g1) { if (r.res.some(o => o.length > 1)) continue; const s = r.res.map(o => o[0]).join(''); if (!seen.has(s)) { seen.add(s); extra.push({ s, r }); } if (extra.length >= 6) break; }
    if (extra.length) {
      const pool2 = pool.slice(0, 10).concat(extra.map(e => e.s));
      for (const r of best(pool2).slice(0, 40)) {
        const need = r.ps.map(g => extra.find(e => e.s === g)).filter(Boolean);
        if (!need.length) continue;
        plans.push({ steps: [...new Map(need.map(e => [e.s, e.r])).values(), r], p: r.p, m: r.m });
        if (plans.length > 8) break;
      }
    }
  }
  plans.sort((a, b) => b.p - a.p || b.m - a.m || a.steps.length - b.steps.length);
  const uniq = [], keys = new Set();
  for (const pl of plans) { const k = pl.steps.map(s => s.ps.join('+')).join('|'); if (!keys.has(k)) { keys.add(k); uniq.push(pl); } }
  return { plans: uniq.slice(0, 4) };
}
function renderPool() {
  localStorage.setItem('breedPool', JSON.stringify(POOL));
  $('bPool').innerHTML = POOL.map((g, i) => `<div class="pg"><small>#${i + 1}</small>${geneHtml(g)}<button type="button" class="x" data-del="${i}" aria-label="del">×</button></div>`).join('');
}
function runBreed() {
  const out = $('bOut'), target = ($('bTarget').value || '').toUpperCase().replace(/[^GYHWX?]/g, '');
  if (POOL.length < 2) { out.innerHTML = `<p class="note">${t('breed.empty')}</p>`; return; }
  if (target.length !== 6) { out.innerHTML = `<p class="note">${t('breed.bad')}</p>`; return; }
  const r = solve(POOL, target, +$('bMax').value);
  if (r.done) { out.innerHTML = `<div class="card glass"><h3>✔ ${t('breed.got')}</h3></div>`; return; }
  const ok = r.plans.filter(p => p.m > 0);
  if (!ok.length || ok[0].p === 0 && ok[0].m < 3) { out.innerHTML = `<div class="card glass"><p>${t('breed.none')}</p></div>`; return; }
  out.innerHTML = `<h3>${t('breed.res')}</h3>` + ok.map((pl, n) => `<div class="card glass recipe">` +
    `<div class="camhead"><h3>#${n + 1}</h3><span class="soon">${Math.round(pl.p * 100)}% · ${pl.m.toFixed(1).replace('.0', '')}/6 ${t('breed.match')}</span></div>` +
    pl.steps.map((s, i) => `<div class="step"><small>${t('breed.gen')} ${i + 1} — ${t('breed.parents')}:</small>` +
      `<div class="pars">${s.ps.map(geneHtml).map(h => `<div class="pg">${h}</div>`).join('')}</div>` +
      `<small>${t('breed.result')}:</small><div class="pg res">${s.res.map(o => o.length > 1 ? `<span class="g gQ" title="${o.join('/')}">?</span>` : geneHtml(o[0])).join('')}</div></div>`).join('') +
    `</div>`).join('') + `<p class="note">${t('breed.steps')}<br>${t('breed.rand')}</p>`;
}
function initBreed() {
  const add = s => {
    const items = s.toUpperCase().split(/[\s,;]+/).filter(Boolean);
    const bad = items.filter(g => !/^[GYHWX]{6}$/.test(g));
    $('bNote').textContent = bad.length ? t('breed.bad') : '';
    items.filter(g => /^[GYHWX]{6}$/.test(g)).forEach(g => { if (!POOL.includes(g)) POOL.push(g); });
    renderPool();
  };
  $('bForm').addEventListener('submit', e => { e.preventDefault(); add($('bInput').value); $('bInput').value = ''; });
  $('bPool').addEventListener('click', e => { const b = e.target.closest('[data-del]'); if (b) { POOL.splice(+b.dataset.del, 1); renderPool(); } });
  $('bClear').addEventListener('click', () => { POOL = []; renderPool(); $('bOut').innerHTML = ''; });
  $('bDemo').addEventListener('click', () => { add('GYGHYX XGHXGX YGYXWG HGYWGH GGXYXW WYHGGY XHGYGG'); $('bTarget').value = 'GGGYYY'; runBreed(); });
  $('bGo').addEventListener('click', runBreed);
  $('bTarget').addEventListener('input', e => { e.target.value = e.target.value.toUpperCase().replace(/[^GYHWX?]/g, ''); });
  renderPool();
}
const PAGE = document.body.dataset.page || 'home';
const t = k => I18N[LANG][k] || k;
const esc = s => String(s).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));
const $ = id => document.getElementById(id);

function detectLang() {
  const saved = localStorage.getItem('lang');
  if (saved && I18N[saved]) return saved;
  return (navigator.language || '').toLowerCase().startsWith('ru') ? 'ru' : 'en';
}

// ===== Шапка =====
const HOUSE = '<svg viewBox="0 0 24 24" width="34" height="34" fill="currentColor"><path d="M12 3 2 12h3v8h5v-6h4v6h5v-8h3z"/></svg>';
const DISCORD = '<svg viewBox="0 0 24 24" width="22" height="22" fill="currentColor"><path d="M20.3 4.4A19.8 19.8 0 0 0 15.4 3l-.2.5a18 18 0 0 0-6.4 0L8.6 3a19.8 19.8 0 0 0-4.9 1.4C.6 9 -.2 13.5.2 18a19.9 19.9 0 0 0 6 3l1.3-2.1c-.7-.3-1.4-.6-2-1l.5-.4a14.2 14.2 0 0 0 12.1 0l.5.4c-.6.4-1.300.7-2 1L17.900 21a19.900 19.900 0 0 0 6-3c.5-5.200-.8-9.700-3.600-13.600ZM8.500 15.300c-1.200 0-2.100-1.100-2.100-2.400s.9-2.400 2.100-2.400 2.100 1.100 2.100 2.400-.9 2.400-2.100 2.400Zm7 0c-1.200 0-2.100-1.100-2.100-2.400s.9-2.400 2.100-2.400 2.100 1.100 2.100 2.400-.9 2.400-2.100 2.400Z"/></svg>';
function renderHeader() {
  const a = p => PAGE === p ? ' class="on"' : '';
  $('top').className = 'top glass';
  $('top').innerHTML =
    `<span class="fxwrap"><button type="button" id="fxBtn" class="fx" aria-label="Design mode"></button></span>` +
    `<a class="home${PAGE === 'home' ? ' on' : ''}" href="index.html" aria-label="Home">${HOUSE}</a>` +
    `<div class="right"><a class="dc" target="_blank" rel="noopener" href="${CONFIG.discord}" aria-label="Discord">${DISCORD}</a>` +
    `<div class="lang"><button data-lang="ru">RU</button><button data-lang="en">EN</button></div></div>`;
  document.querySelectorAll('.lang button').forEach(b => b.addEventListener('click', () => setLang(b.dataset.lang)));
  fxPaint();
  $('fxBtn').addEventListener('click', () => { localStorage.setItem('fx', document.documentElement.classList.contains('lite') ? 'pretty' : 'lite'); location.reload(); });
}
const FX_PRETTY = '<svg viewBox="0 0 24 24" width="22" height="22" fill="currentColor"><path d="M12 2l1.9 5.6L19.5 9.5l-5.6 1.9L12 17l-1.9-5.6L4.5 9.5l5.6-1.9z"/><path d="M19 14l.9 2.1L22 17l-2.1.9L19 20l-.9-2.1L16 17l2.1-.9zM5 15l.7 1.6 1.6.7-1.6.7L5 19.6l-.7-1.6-1.6-.7 1.6-.7z"/></svg>';
const FX_LITE = '<svg viewBox="0 0 24 24" width="22" height="22" fill="currentColor"><path d="M13.5 2L4 13.5h6.5L9 22l10-12.5h-6.6z"/></svg>';
function fxPaint() { const b = $('fxBtn'); if (!b) return; const lite = document.documentElement.classList.contains('lite'); b.innerHTML = lite ? FX_LITE : FX_PRETTY; b.classList.toggle('isLite', lite); b.title = LANG === 'en' ? (lite ? 'Performance mode — tap for full design' : 'Full design — tap for performance mode') : (lite ? 'Быстрый режим — нажми для красивого дизайна' : 'Красивый дизайн — нажми для быстрого режима'); }

// ===== Рейд =====
function renderRaid() {
  if (!$('rTarget')) return;
  const tg = TARGETS[+$('rTarget').value || 0];
  const qty = Math.max(1, +$('rQty').value || 1);
  $('rIcon').src = 'assets/img/' + tg[5];
  const rows = METHODS.map(m => { const n = tg[m[2]]; return { m, n, s: n == null ? null : n * qty * m[3] }; });
  const best = Math.min(...rows.filter(r => r.s != null).map(r => r.s));
  $('rRows').innerHTML = rows.map(r => {
    const b = r.s != null && r.s === best;
    return `<div class="row${b ? ' best' : ''}"><span class="n"><img class="ico" src="assets/img/${r.m[4]}" alt="">${LANG === 'ru' ? r.m[0] : r.m[1]}${b ? ' ★' : ''}</span><span>${r.n == null ? '—' : r.n * qty}</span><span>${r.s == null ? '—' : r.s.toLocaleString()}</span></div>`;
  }).join('');
}
function fillTargets() {
  const sel = $('rTarget'); if (!sel) return;
  const cur = sel.value || 0;
  sel.innerHTML = TARGETS.map((x, i) => `<option value="${i}">${esc(LANG === 'ru' ? x[0] : x[1])}</option>`).join('');
  sel.value = cur;
}

// ===== Игроки =====
function parseSteam(q) { const m = q.trim().match(/7656119\d{10}/); return m ? m[0] : null; }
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
  const out = $('pResult'), note = $('pNote');
  const id = parseSteam($('pInput').value);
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
      `<div><h3>${esc(p.name || id)}</h3><small>${id}</small></div><div class="stats">` +
      stat('p.created', p.created ? new Date(p.created).toLocaleDateString() : '—') +
      stat('p.country', p.country || '—') + stat('p.level', p.level ?? '—') + stat('p.hours', p.rustHours ?? '—') +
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
  document.title = CONFIG.siteName + ' — ' + I18N[lang]['nav.' + PAGE] ;
  if (PAGE === 'home') document.title = CONFIG.siteName + ' — ' + I18N[lang]['hero.title'];
  fillTargets(); renderRaid();
  if (initCams.fill) initCams.fill();
}

renderHeader();
if (PAGE === 'breed') initBreed();
if (PAGE === 'cams') initCams();
if ($('siteName')) $('siteName').textContent = CONFIG.siteName;
if ($('pForm')) $('pForm').addEventListener('submit', searchPlayer);
['rTarget', 'rQty'].forEach(id => $(id) && $(id).addEventListener('input', renderRaid));
document.querySelectorAll('img.ico,#rIcon').forEach(i => i.addEventListener('error', () => { i.style.visibility = 'hidden'; }));
const io = new IntersectionObserver(es => es.forEach(e => { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } }), { threshold: .12 });
document.querySelectorAll('.reveal').forEach(el => io.observe(el));
setLang(detectLang());

// ===== LabOpti: скачивание только с ПК =====
const IS_MOBILE = /Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent) || (navigator.maxTouchPoints > 1 && /Mac/i.test(navigator.platform));
if ($('dlBtn') && IS_MOBILE) {
  const b = $('dlBtn');
  b.classList.add('off'); b.setAttribute('aria-disabled', 'true'); b.removeAttribute('download');
  b.addEventListener('click', e => {
    e.preventDefault();
    const er = $('dlErr'); er.hidden = false;
    er.classList.remove('shake'); void er.offsetWidth; er.classList.add('shake');
  });
}

// ===== Design boost: курсор, клики, звёзды =====
const FX_SAVED = localStorage.getItem('fx');
const MOBILE = FX_SAVED ? FX_SAVED === 'lite' : matchMedia('(hover:none),(pointer:coarse),(max-width:700px)').matches;
if (MOBILE) document.documentElement.classList.add('lite');
fxPaint();
(function(){
  if(matchMedia('(hover:hover) and (pointer:fine)').matches){
  const glow=document.createElement('div');glow.id='cursorGlow';
  const dot=document.createElement('div');dot.id='cursorDot';
  document.body.append(glow,dot);
  let tx=innerWidth/2,ty=innerHeight/2,gx=tx,gy=ty;
  addEventListener('mousemove',e=>{
    tx=e.clientX;ty=e.clientY;
    dot.style.transform=`translate(${tx}px,${ty}px)`;
    const c=e.target.closest&&e.target.closest('.card');
    if(c){const r=c.getBoundingClientRect();c.style.setProperty('--mx',(e.clientX-r.left)+'px');c.style.setProperty('--my',(e.clientY-r.top)+'px');}
  });
  (function loop(){gx+=(tx-gx)*.12;gy+=(ty-gy)*.12;glow.style.transform=`translate(${gx}px,${gy}px)`;requestAnimationFrame(loop);})();
  }
  const cols=['#ffd400','#ffb300','#ffe680','#ffffff'];
  addEventListener('click',e=>{
    const ring=document.createElement('div');ring.className='ring';ring.style.left=e.clientX+'px';ring.style.top=e.clientY+'px';document.body.appendChild(ring);setTimeout(()=>ring.remove(),700);
    for(let i=0;i<(MOBILE?6:14);i++){
      const s=document.createElement('div');s.className='spark';
      const a=Math.random()*Math.PI*2,d=40+Math.random()*60;
      s.style.left=e.clientX+'px';s.style.top=e.clientY+'px';
      s.style.setProperty('--dx',Math.cos(a)*d+'px');s.style.setProperty('--dy',Math.sin(a)*d+'px');
      s.style.background=cols[i%cols.length];s.style.boxShadow='0 0 10px '+cols[i%cols.length];
      document.body.appendChild(s);setTimeout(()=>s.remove(),800);
    }
  });
  for(let i=0;i<(MOBILE?0:50);i++){
    const s=document.createElement('div');s.className='star';
    s.style.left=Math.random()*100+'vw';s.style.top=Math.random()*100+'vh';
    s.style.animationDelay=(-Math.random()*4)+'s';s.style.animationDuration=(3+Math.random()*4)+'s';
    document.body.appendChild(s);
  }
})();
// ===== Новогодний фон: снег, гирлянда =====
(function(){
  const g=document.createElement('div');g.className='garland';
  const cl=['#ffd400','#ff3b3b','#3bff7a','#3bb0ff','#ff9a00'];
  for(let i=0;i<22;i++){const b=document.createElement('i');b.style.setProperty('--c1',cl[i%cl.length]);b.style.setProperty('--d',(i%3)*.5+'s');g.appendChild(b);}
  const hill=document.createElement('div');hill.className='ny';
  const cv=document.createElement('canvas');cv.id='snow';
  document.body.append(cv,hill,g);
  if(matchMedia('(prefers-reduced-motion:reduce)').matches)return;
  const x=cv.getContext('2d');let W,H,F=[];
  const N=MOBILE?32:110;
  // спрайты шестиконечных снежинок (рисуются один раз, потом просто копируются — быстро)
  function flake(col,glow){const c=document.createElement('canvas');c.width=c.height=64;const g=c.getContext('2d');g.translate(32,32);g.strokeStyle=col;g.lineWidth=3;g.lineCap='round';g.shadowColor=glow;g.shadowBlur=8;for(let i=0;i<6;i++){g.beginPath();g.moveTo(0,0);g.lineTo(0,-24);g.moveTo(0,-10);g.lineTo(-7,-17);g.moveTo(0,-10);g.lineTo(7,-17);g.moveTo(0,-17);g.lineTo(-5,-22);g.moveTo(0,-17);g.lineTo(5,-22);g.stroke();g.rotate(Math.PI/3);}return c;}
  const SW=flake('#ffffff','#ffffff'),SG=flake('#ffd400','#ffb300');
  // точки снега тоже заранее нарисованы со свечением — без shadowBlur в каждом кадре
  function dot(col){const c=document.createElement('canvas');c.width=c.height=24;const g=c.getContext('2d');const gr=g.createRadialGradient(12,12,0,12,12,12);gr.addColorStop(0,col);gr.addColorStop(.35,col);gr.addColorStop(1,'rgba(0,0,0,0)');g.fillStyle=gr;g.fillRect(0,0,24,24);return c;}
  const DW=dot('#ffffff'),DG=dot('#ffd73c');
  function size(){const r=MOBILE?1:Math.min(devicePixelRatio||1,1.5);W=document.documentElement.clientWidth||innerWidth;H=innerHeight;cv.style.setProperty('width',W+'px','important');cv.style.setProperty('height',H+'px','important');cv.style.setProperty('max-width','none','important');cv.width=Math.round(W*r);cv.height=Math.round(H*r);x.setTransform(r,0,0,r,0,0);}
  addEventListener('orientationchange',()=>setTimeout(size,200));if(window.visualViewport)visualViewport.addEventListener('resize',()=>size());
  function mk(top){const k=Math.random()<.55,r=k?6+Math.random()*16:.8+Math.random()*2.2;return{k,r,x:Math.random()*W,y:top?-30:Math.random()*H,s:.3+r*.05+Math.random()*.7,w:Math.random()*6.28,a:k?.35+Math.random()*.5:.4+Math.random()*.6,gold:Math.random()<.18,rot:Math.random()*6.28,vr:(Math.random()-.5)*.03}}
  size();addEventListener('resize',size);
  for(let i=0;i<N;i++)F.push(mk(false));
  let mx=0;addEventListener('mousemove',e=>{mx=(e.clientX/W-.5)*.8});
  // на телефоне 30 кадров/с; во фоновой вкладке анимация стоит
  const STEP=MOBILE?1000/30:0;let last=0,run=true;
  document.addEventListener('visibilitychange',()=>{run=!document.hidden;if(run)requestAnimationFrame(tick);});
  function tick(now){
    if(!run)return;
    requestAnimationFrame(tick);
    if(STEP&&now-last<STEP)return;
    const k=last?Math.min((now-last)/16.7,3):1;last=now;
    x.setTransform(x.getTransform().a,0,0,x.getTransform().a,0,0);x.globalAlpha=1;x.clearRect(0,0,W,H);
    for(const f of F){
      f.y+=f.s*k;f.w+=.02*k;f.x+=(Math.sin(f.w)*.5+mx)*k;
      if(f.y>H+30||f.x<-30||f.x>W+30)Object.assign(f,mk(true));
      f.rot+=f.vr*k;x.globalAlpha=f.a;
      if(f.k){const c=Math.cos(f.rot)*f.r,s=Math.sin(f.rot)*f.r,d=x.getTransform().a;x.setTransform(c/32*d,s/32*d,-s/32*d,c/32*d,f.x*d,f.y*d);x.drawImage(f.gold?SG:SW,-32,-32);x.setTransform(d,0,0,d,0,0);continue;}
      const R=f.r*3;x.drawImage(f.gold?DG:DW,f.x-R,f.y-R,R*2,R*2);
    }
  }
  requestAnimationFrame(tick);
})();
