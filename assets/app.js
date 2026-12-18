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
    `<span></span>` +
    `<a class="home${PAGE === 'home' ? ' on' : ''}" href="index.html" aria-label="Home">${HOUSE}</a>` +
    `<div class="right"><a class="dc" target="_blank" rel="noopener" href="${CONFIG.discord}" aria-label="Discord">${DISCORD}</a>` +
    `<div class="lang"><button data-lang="ru">RU</button><button data-lang="en">EN</button></div></div>`;
  document.querySelectorAll('.lang button').forEach(b => b.addEventListener('click', () => setLang(b.dataset.lang)));
}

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
}

renderHeader();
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
    for(let i=0;i<14;i++){
      const s=document.createElement('div');s.className='spark';
      const a=Math.random()*Math.PI*2,d=40+Math.random()*60;
      s.style.left=e.clientX+'px';s.style.top=e.clientY+'px';
      s.style.setProperty('--dx',Math.cos(a)*d+'px');s.style.setProperty('--dy',Math.sin(a)*d+'px');
      s.style.background=cols[i%cols.length];s.style.boxShadow='0 0 10px '+cols[i%cols.length];
      document.body.appendChild(s);setTimeout(()=>s.remove(),800);
    }
  });
  for(let i=0;i<50;i++){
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
  const N=innerWidth<700?55:120;
  // спрайты шестиконечных снежинок (рисуются один раз, потом просто копируются — быстро)
  function flake(col,glow){const c=document.createElement('canvas');c.width=c.height=64;const g=c.getContext('2d');g.translate(32,32);g.strokeStyle=col;g.lineWidth=3;g.lineCap='round';g.shadowColor=glow;g.shadowBlur=8;for(let i=0;i<6;i++){g.beginPath();g.moveTo(0,0);g.lineTo(0,-24);g.moveTo(0,-10);g.lineTo(-7,-17);g.moveTo(0,-10);g.lineTo(7,-17);g.moveTo(0,-17);g.lineTo(-5,-22);g.moveTo(0,-17);g.lineTo(5,-22);g.stroke();g.rotate(Math.PI/3);}return c;}
  const SW=flake('#ffffff','#ffffff'),SG=flake('#ffd400','#ffb300');
  function size(){const r=Math.min(devicePixelRatio||1,2);W=document.documentElement.clientWidth||innerWidth;H=innerHeight;cv.style.setProperty('width',W+'px','important');cv.style.setProperty('height',H+'px','important');cv.style.setProperty('max-width','none','important');cv.width=Math.round(W*r);cv.height=Math.round(H*r);x.setTransform(r,0,0,r,0,0);}
  addEventListener('orientationchange',()=>setTimeout(size,200));if(window.visualViewport)visualViewport.addEventListener('resize',()=>size());
  function mk(top){const k=Math.random()<.55,r=k?6+Math.random()*16:.8+Math.random()*2.2;return{k,r,x:Math.random()*W,y:top?-30:Math.random()*H,s:.3+r*.05+Math.random()*.7,w:Math.random()*6.28,a:k?.35+Math.random()*.5:.4+Math.random()*.6,gold:Math.random()<.18,rot:Math.random()*6.28,vr:(Math.random()-.5)*.03}}
  size();addEventListener('resize',size);
  for(let i=0;i<N;i++)F.push(mk(false));
  let mx=0;addEventListener('mousemove',e=>{mx=(e.clientX/W-.5)*.8});
  (function tick(){
    x.clearRect(0,0,W,H);
    for(const f of F){
      f.y+=f.s;f.w+=.02;f.x+=Math.sin(f.w)*.5+mx;
      if(f.y>H+10||f.x<-20||f.x>W+20)Object.assign(f,mk(true));
      f.rot+=f.vr;
      if(f.k){x.save();x.shadowBlur=0;x.globalAlpha=f.a;x.translate(f.x,f.y);x.rotate(f.rot);x.drawImage(f.gold?SG:SW,-f.r,-f.r,f.r*2,f.r*2);x.restore();continue;}
      x.beginPath();x.arc(f.x,f.y,f.r,0,6.28);
      x.fillStyle=f.gold?'rgba(255,215,60,'+f.a+')':'rgba(255,255,255,'+f.a+')';
      x.shadowColor=f.gold?'#ffd400':'#fff';x.shadowBlur=f.r*3;x.fill();
    }
    requestAnimationFrame(tick);
  })();
})();
