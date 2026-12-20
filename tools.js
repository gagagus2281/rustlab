'use strict';

(() => {
  // Names and values belong to the video game Rust. Datasets adapted from the original RustLab frontend.
  const RAID_TARGETS = [
    ['wood-wall', 'Деревянная стена', 'Wood wall', [1, 2, 4, 48, 2]],
    ['stone-wall', 'Каменная стена', 'Stone wall', [2, 4, 10, 182, 4]],
    ['metal-wall', 'Металлическая стена', 'Metal wall', [4, 8, 23, 399, 8]],
    ['armored-wall', 'Бронированная стена', 'Armored wall', [8, 15, 46, 798, 15]],
    ['wood-door', 'Деревянная дверь', 'Wooden door', [1, 2, 2, 19, null]],
    ['metal-door', 'Металлическая дверь', 'Sheet metal door', [2, 4, 4, 63, null]],
    ['garage-door', 'Гаражная дверь', 'Garage door', [3, 6, 9, 150, null]],
    ['armored-door', 'Бронированная дверь', 'Armored door', [4, 8, 12, 250, null]],
    ['cupboard', 'Шкаф с инструментами', 'Tool cupboard', [null, null, 1, 10, null]]
  ];
  const RAID_METHODS = [
    ['C4', 'C4', 2200],
    ['Ракеты', 'Rockets', 1400],
    ['Сачели', 'Satchels', 480],
    ['Разрывные патроны', 'Explosive ammo', 25],
    ['Пропановые бомбы', 'Propane bombs', 900]
  ];
  const CAMERAS = [
    ['large-oil-rig', 'Большая нефтевышка', 'Large Oil Rig', ['OILRIG2HELI','OILRIG2DOCK','OILRIG2EXHAUST','OILRIG2L1','OILRIG2L2','OILRIG2L3A','OILRIG2L3B','OILRIG2L4','OILRIG2L5','OILRIG2L6A','OILRIG2L6B','OILRIG2L6C','OILRIG2L6D']],
    ['small-oil-rig', 'Малая нефтевышка', 'Small Oil Rig', ['OILRIG1HELI','OILRIG1DOCK','OILRIG1L1','OILRIG1L2','OILRIG1L3','OILRIG1L4']],
    ['missile-silo', 'Ракетная шахта', 'Missile Silo', ['SILOTOWER','SILOMISSILE','SILOSHIPPING','SILOEXIT1','SILOEXIT2']],
    ['dome', 'Сфера', 'Dome', ['DOME1','DOMETOP']],
    ['airfield', 'Аэропорт', 'Airfield', ['AIRFIELDHELIPAD']],
    ['outpost', 'Мирный город', 'Outpost', ['COMPOUNDSTREET','COMPOUNDCRUDE','COMPOUNDMUSIC','COMPOUNDCHILL']],
    ['bandit-camp', 'Лагерь бандитов', 'Bandit Camp', ['CASINO','TOWNWEAPONS']],
    ['radtown', 'Радтаун', 'Radtown', ['RADTOWNHOUSE','RADTOWNSBL','RADTOWNAPARTMENTS']],
    ['ferry', 'Паромный терминал', 'Ferry Terminal', ['FERRYDOCK','FERRYPARKING','FERRYUTILITIES','FERRYLOGISTICS']],
    ['cargo', 'Грузовой корабль', 'Cargo Ship', ['CARGODECK','CARGOBRIDGE','CARGOSTERN','CARGOHOLD1','CARGOHOLD2']],
    ['underwater-labs', 'Подводная лаборатория', 'Underwater Labs', ['LAB','AUXPOWER','BRIG','CANTINA','CAPTAINQUARTER','SECURITYHALL','CREWQUARTERS','LOCKERROOM','INFIRMARY','OPERATIONS','TECHCABINET','HALLWAY','CLASSIFIED'], true]
  ];

  const COPY = {
    ru: {
      skip: 'К инструментам', siteNav: 'Меню сайта', home: 'Главная', tools: 'Инструменты', language: 'Язык',
      download: 'Скачать LabOpti', login: 'Войти', logout: 'Выйти', kicker: 'RUSTLAB / ПОЛЕВОЙ НАБОР', headline: 'Инструменты для Rust',
      lede: 'Проверь профиль, сравни расход серы, подбери клоны или найди код камеры. Всё в одном месте, без аккаунта RustLab.',
      toolsNav: 'Инструменты RustLab', players: 'Игроки', raid: 'Рейд-калькулятор', breed: 'Скрещивание', cameras: 'Коды камер',
      playerTag: '01 / STEAM', playerTitle: 'Профиль игрока', playerIntro: 'Вставь SteamID64 или числовую ссылку Steam. Дадим прямые ссылки на публичные профили и сервисы поиска.',
      playerLabel: 'SteamID64 или ссылка на профиль', playerSubmit: 'Найти профиль', playerHint: 'Подходит ссылка steamcommunity.com/profiles/…',
      playerPrivacyTag: 'КАК ЭТО РАБОТАЕТ', playerPrivacy: 'RustLab не запрашивает данные Steam и не передаёт SteamID, пока ты не откроешь одну из ссылок.',
      playerBad: 'Введи SteamID64: 17 цифр, начиная с 7656119, или вставь ссылку вида steamcommunity.com/profiles/…',
      playerVanity: 'В ссылке steamcommunity.com/id/… нет числового ID. Вставь SteamID64 или ссылку вида steamcommunity.com/profiles/…',
      opensTab: 'откроется в новой вкладке',
      raidTag: '02 / ПОСТРОЙКИ', raidTitle: 'Калькулятор рейдов', raidIntro: 'Сравни игровые затраты для стен, дверей и шкафа с инструментами. Расчёт по одному способу на все выбранные объекты.',
      raidTarget: 'Игровой объект', raidQty: 'Количество', raidDecrease: 'Уменьшить количество', raidIncrease: 'Увеличить количество',
      raidBestLabel: 'МИНИМУМ СЕРЫ', raidMethodsCaption: 'Сравнение игровых способов', raidMethod: 'Способ', raidNeeded: 'Кол-во', raidSulfur: 'Сера',
      raidNote: 'Оценки из таблицы RustLab, только для игры Rust. Сторона стены, урон и настройки сервера могут изменить затраты. «—» означает, что в таблице нет данных.',
      best: 'Минимум серы',
      breedTag: '03 / ФЕРМА', breedTitle: 'Скрещивание растений', breedIntro: 'Укажи гены имеющихся клонов и желаемый результат. RustLab сравнит варианты посадки и покажет шансы.',
      breedStep1: 'ШАГ 1', breedPoolTitle: 'Твои клоны', breedInputLabel: 'Шестибуквенные гены через пробел или запятую',
      breedAdd: 'Добавить', breedExample: 'Загрузить пример', breedClear: 'Очистить', breedStep2: 'ШАГ 2', breedGoalTitle: 'Что вырастить',
      breedTarget: 'Целевые гены', breedParents: 'Макс. соседей', breedWildcard: 'Знак «?» в цели значит, что ген на этой позиции не важен.',
      breedSubmit: 'Подобрать рецепт', breedLegend: 'Обозначения генов', geneG: 'Рост', geneY: 'Урожай', geneH: 'Стойкость', geneW: 'Вода', geneX: 'Пустой',
      breedHowTitle: 'Как работает расчёт?', breedHow: 'Посади указанные клоны рядом с центральной ячейкой, а затем посади семя в центре. На стадии скрещивания проверь гены и сними нужный клон. В расчёте берётся набор из 14 уникальных генотипов и до двух поколений; учитываются только веса генов соседей. При равных весах показаны возможные варианты.',
      breedBad: 'У каждого клона должно быть ровно 6 букв G, Y, H, W или X.',
      breedEmpty: 'Пока пусто. Добавь свои гены или загрузи пример.', breedCap: 'В расчёте помещается до 14 уникальных клонов.',
      breedRemove: 'Убрать клон', breedMissing: 'Для расчёта добавь хотя бы два разных клона, если ни один из имеющихся не подходит.',
      breedBadTarget: 'Введи ровно 6 символов: G, Y, H, W, X или «?».',
      breedBusy: 'Подбираем варианты…', breedReady: 'Расчёт готов', breedAlready: 'Нужный клон уже в наборе.',
      breedNoResult: 'Среди проверенных вариантов нет совпадений. Попробуй добавить другие клоны.',
      breedPartial: 'В проверенных вариантах нет точного совпадения. Ниже ближайшие комбинации.',
      breedRecipe: 'Вариант', breedChance: 'шанс точного совпадения', breedPartialChance: 'совпадений по указанным позициям в среднем',
      breedPlace: 'Посади по соседству', breedOutcome: 'Потомок', breedGeneration: 'Поколение',
      breedRandom: 'Возможные гены', breedCount: 'Клонов в наборе',
      cameraTag: '04 / МОНИТОРИНГ', cameraTitle: 'Коды игровых камер', cameraIntro: 'Найди монумент или введи часть кода. Нажми на нужный код, чтобы скопировать его для компьютерной станции в Rust.',
      cameraSearch: 'Что ищем', cameraPlaceholder: 'Нефтевышка или OILRIG', cameraMonument: 'Монумент',
      cameraManual: 'Автокопирование недоступно. Скопируй выделенный текст.', cameraAll: 'Все монументы',
      cameraCount: 'НАЙДЕНО КОДОВ', cameraCopy: 'Скопировать список', cameraCopied: 'Скопировано', cameraClear: 'Сбросить поиск',
      cameraNoResult: 'Ничего не найдено. Попробуй название монумента или часть кода.',
      cameraDynamic: 'Это префиксы, а не готовые коды: последние четыре цифры указаны на терминале внутри монумента и зависят от сервера.',
      disclaimer: 'Неофициальный проект. Не связан с Facepunch Studios.'
    },
    en: {
      skip: 'Skip to tools', siteNav: 'Site menu', home: 'Home', tools: 'Tools', language: 'Language',
      download: 'Download LabOpti', login: 'Sign in', logout: 'Sign out', kicker: 'RUSTLAB / FIELD KIT', headline: 'Tools for Rust',
      lede: 'Look up a profile, compare sulfur costs, plan a cross, or find a camera code. All in one place, no RustLab account required.',
      toolsNav: 'RustLab tools', players: 'Players', raid: 'Raid calculator', breed: 'Crossbreeding', cameras: 'Camera codes',
      playerTag: '01 / STEAM', playerTitle: 'Player lookup', playerIntro: 'Paste a SteamID64 or a numeric Steam profile link to get direct links to public profiles and lookup services.',
      playerLabel: 'SteamID64 or profile link', playerSubmit: 'Find profile', playerHint: 'Links in the form steamcommunity.com/profiles/… work here.',
      playerPrivacyTag: 'HOW IT WORKS', playerPrivacy: 'RustLab doesn’t request Steam data or send your SteamID unless you follow one of the links.',
      playerBad: 'Enter a 17-digit SteamID64 starting with 7656119, or a steamcommunity.com/profiles/… link.',
      playerVanity: 'A steamcommunity.com/id/… link does not contain the numeric ID. Enter a SteamID64 or use a steamcommunity.com/profiles/… link.',
      opensTab: 'opens in a new tab',
      raidTag: '02 / BUILDINGS', raidTitle: 'Raid calculator', raidIntro: 'Compare in-game costs for walls, doors and tool cupboards. Each estimate uses a single method for all selected objects.',
      raidTarget: 'In-game object', raidQty: 'Quantity', raidDecrease: 'Decrease quantity', raidIncrease: 'Increase quantity',
      raidBestLabel: 'LOWEST SULFUR COST', raidMethodsCaption: 'In-game method comparison', raidMethod: 'Method', raidNeeded: 'Count', raidSulfur: 'Sulfur',
      raidNote: 'Estimates are from the RustLab table and only apply in Rust. Wall side, existing damage and server settings can change the cost. “—” means no data.',
      best: 'Lowest sulfur cost',
      breedTag: '03 / FARM', breedTitle: 'Plant crossbreeding', breedIntro: 'Enter the genes of the clones you have and the result you want. RustLab compares planting combinations and displays the odds.',
      breedStep1: 'STEP 1', breedPoolTitle: 'Your clones', breedInputLabel: 'Six-letter genomes, separated by spaces or commas',
      breedAdd: 'Add', breedExample: 'Load example', breedClear: 'Clear', breedStep2: 'STEP 2', breedGoalTitle: 'What to grow',
      breedTarget: 'Target genes', breedParents: 'Max neighbors', breedWildcard: '“?” in the target means any gene is fine in that slot.',
      breedSubmit: 'Find a recipe', breedLegend: 'Gene key', geneG: 'Growth', geneY: 'Yield', geneH: 'Hardiness', geneW: 'Water', geneX: 'Empty',
      breedHowTitle: 'How does the estimate work?', breedHow: 'Plant the listed clones around the center, then plant a seed in the center. At the crossbreeding stage, check the genes and take the clone you need. The calculator checks up to 14 distinct genotypes and two generations, using only neighbor gene weights. Equal weights show the possible genes.',
      breedBad: 'Each clone must have exactly six letters from G, Y, H, W and X.',
      breedEmpty: 'No clones yet. Enter your own genes or load an example.', breedCap: 'The calculator handles up to 14 distinct clones.',
      breedRemove: 'Remove clone', breedMissing: 'If none of your clones already matches, add at least two different clones to calculate a cross.',
      breedBadTarget: 'Enter exactly six characters: G, Y, H, W, X or “?”.',
      breedBusy: 'Checking combinations…', breedReady: 'Calculation complete', breedAlready: 'A clone in your pool already matches.',
      breedNoResult: 'None of the checked combinations matches. Try adding other clones.',
      breedPartial: 'None of the checked combinations is an exact match. Here are the closest.',
      breedRecipe: 'Option', breedChance: 'chance of an exact match', breedPartialChance: 'matching specified slots on average',
      breedPlace: 'Plant next to the center', breedOutcome: 'Offspring', breedGeneration: 'Generation',
      breedRandom: 'Possible genes', breedCount: 'Clones in the pool',
      cameraTag: '04 / MONITORING', cameraTitle: 'In-game camera codes', cameraIntro: 'Find a monument or search by code. Click a code to copy it for a Computer Station in Rust.',
      cameraSearch: 'Search', cameraPlaceholder: 'Oil Rig or OILRIG', cameraMonument: 'Monument',
      cameraManual: 'Automatic copying is unavailable. Copy the selected text.', cameraAll: 'All monuments',
      cameraCount: 'CODES FOUND', cameraCopy: 'Copy list', cameraCopied: 'Copied', cameraClear: 'Clear search',
      cameraNoResult: 'No matches. Try a monument name or part of a code.',
      cameraDynamic: 'These are prefixes, not complete codes. The four digits are listed on the in-game terminal and vary by server.',
      disclaimer: 'Unaffiliated project. Not associated with Facepunch Studios.'
    }
  };

  const id = name => document.getElementById(name);
  const pick = (ru, en) => lang === 'ru' ? ru : en;
  const t = key => COPY[lang][key];
  const fmt = (value, maximumFractionDigits = 0) => Number(value).toLocaleString(lang === 'ru' ? 'ru-RU' : 'en-US', { maximumFractionDigits });
  const node = (tag, text, className) => {
    const el = document.createElement(tag);
    if (text !== undefined) el.textContent = text;
    if (className) el.className = className;
    return el;
  };
  const action = (text, className = 'tool-button') => {
    const button = node('button', text, className);
    button.type = 'button';
    return button;
  };
  const getStorage = key => {
    try { return localStorage.getItem(key); } catch { return null; }
  };
  const setStorage = (key, value) => {
    try { localStorage.setItem(key, value); } catch { /* Optional persistence only. */ }
  };
  const notice = (target, key, suffix = '') => {
    const element = id(target);
    element.textContent = key ? t(key) + suffix : '';
    element.hidden = !key;
  };

  let lang = getStorage('lang') === 'en' ? 'en' : 'ru';
  const tabs = [...document.querySelectorAll('[data-tool-tab]')];
  const panes = [...document.querySelectorAll('[data-tool-pane]')];
  const selectOptions = (select, rows, selected) => {
    select.replaceChildren(...rows.map(([value, label]) => new Option(label, value)));
    select.value = selected || '';
  };
  const syncPane = ({ resetScroll = false } = {}) => {
    const hash = location.hash.toLowerCase().slice(1);
    const named = hash === 'cams' ? 'cameras' : hash;
    if (named === 'tools-main') return;
    const active = panes.some(pane => pane.dataset.toolPane === named) ? named : 'players';
    for (const pane of panes) pane.hidden = pane.dataset.toolPane !== active;
    for (const tab of tabs) {
      if (tab.dataset.toolTab === active) tab.setAttribute('aria-current', 'page');
      else tab.removeAttribute('aria-current');
    }
    document.title = t(active) + ' — RustLab';
    if (resetScroll && window.scrollY > 12) window.scrollTo(0, 0);
  };

  // Players: no requests are made by RustLab. Lookup goes to the explicit chosen URL.
  const STEAM_ID = /^7656119\d{10}$/;
  const parsePlayer = raw => {
    if (STEAM_ID.test(raw)) return { steamID: raw };
    if (!raw || raw.length > 512) return {};
    try {
      const url = new URL(/^[a-z][a-z\d+.-]*:\/\//i.test(raw) ? raw : 'https://' + raw);
      if (!['https:', 'http:'].includes(url.protocol) || !['steamcommunity.com', 'www.steamcommunity.com'].includes(url.hostname) ||
          url.username || url.password || url.port) return {};
      const parts = url.pathname.match(/^\/profiles\/(7656119\d{10})\/?$/i);
      if (parts) return { steamID: parts[1] };
      if (/^\/id\/[^/]+\/?$/i.test(url.pathname)) return { vanity: true };
    } catch { /* The field is free-form; a bad URL is a recoverable error. */ }
    return {};
  };
  let playerID = '';
  let playerError = '';
  const renderPlayer = () => {
    id('player-results').hidden = !playerID;
    notice('player-error', playerError);
    if (playerError) id('player-input').setAttribute('aria-invalid', 'true');
    else id('player-input').removeAttribute('aria-invalid');
    if (!playerID) return;
    id('player-id').textContent = playerID;
    const sources = [
      ['Steam', 'https://steamcommunity.com/profiles/'],
      ['RustRadar', 'https://rustradar.gg/players/'],
      ['BattleMetrics', 'https://www.battlemetrics.com/players?filter%5Bsearch%5D=']
    ];
    id('player-links').replaceChildren(...sources.map(([name, href]) => {
      const link = node('a', name, 'tool-button');
      link.href = href + playerID;
      link.target = '_blank';
      link.rel = 'noopener noreferrer';
      link.setAttribute('aria-label', name + ', ' + t('opensTab'));
      const arrow = node('span', '↗');
      arrow.setAttribute('aria-hidden', 'true');
      link.append(arrow);
      return link;
    }));
  };
  id('player-form').addEventListener('submit', event => {
    event.preventDefault();
    const parsed = parsePlayer(id('player-input').value.trim());
    playerID = parsed.steamID || '';
    playerError = playerID ? '' : parsed.vanity ? 'playerVanity' : 'playerBad';
    renderPlayer();
    if (playerID) id('player-id').focus();
    else id('player-input').focus();
  });
  id('player-input').addEventListener('input', () => {
    if (!playerID && !playerError) return;
    playerID = '';
    playerError = '';
    renderPlayer();
  });

  // Raid estimates reproduce the existing in-game table, not mixed-method optimization.
  const raidTarget = id('raid-target');
  const raidQty = id('raid-qty');
  const raidSteps = [...document.querySelectorAll('[data-raid-step]')];
  const boundQty = count => Math.max(1, Math.min(1000, Math.trunc(Number(count)) || 1));
  const renderRaid = () => {
    const target = RAID_TARGETS.find(row => row[0] === raidTarget.value) || RAID_TARGETS[1];
    const qty = boundQty(raidQty.value);
    const rows = RAID_METHODS.map(([ru, en, sulfur], index) => {
      const base = target[3][index];
      return { label: pick(ru, en), count: base === null ? null : base * qty, total: base === null ? null : base * qty * sulfur };
    });
    const best = Math.min(...rows.filter(row => row.total !== null).map(row => row.total));
    id('raid-best').textContent = fmt(best) + pick(' ед. · ', ' units · ') + rows.filter(row => row.total === best).map(row => row.label).join(' / ');
    id('raid-results').replaceChildren(...rows.map(row => {
      const tr = node('tr');
      const label = node('th', row.label);
      label.scope = 'row';
      if (row.total === best) {
        tr.className = 'tool-best-row';
        const star = node('span', '★', 'tool-row-mark');
        star.setAttribute('aria-hidden', 'true');
        label.append(star, node('span', ' ' + t('best'), 'tool-sr'));
      }
      tr.append(label, node('td', row.count === null ? '—' : fmt(row.count)), node('td', row.total === null ? '—' : fmt(row.total)));
      return tr;
    }));
    for (const button of raidSteps) button.disabled = Number(button.dataset.raidStep) < 0 ? qty <= 1 : qty >= 1000;
  };
  const fillRaid = () => {
    const selected = raidTarget.value || 'stone-wall';
    selectOptions(raidTarget, RAID_TARGETS.map(([key, ru, en]) => [key, pick(ru, en)]), selected);
    renderRaid();
  };
  raidTarget.addEventListener('change', renderRaid);
  raidQty.addEventListener('input', renderRaid);
  raidQty.addEventListener('change', () => { raidQty.value = boundQty(raidQty.value); renderRaid(); });
  for (const button of raidSteps) {
    button.addEventListener('click', () => { raidQty.value = boundQty(boundQty(raidQty.value) + Number(button.dataset.raidStep)); renderRaid(); });
  }

  // Neighbor weights are scaled by five to compare ties exactly.
  const WEIGHTS = { G: 3, Y: 3, H: 3, W: 5, X: 5 };
  const GENE_KEYS = Object.keys(WEIGHTS);
  const CLONE = /^[GYHWX]{6}$/;
  const GOAL = /^[GYHWX?]{6}$/;
  const POOL_LIMIT = 14;
  const DEMO = ['GYGHYX', 'XGHXGX', 'YGYXWG', 'HGYWGH', 'GGXYXW', 'WYHGGY', 'XHGYGG'];
  const readPool = () => {
    try {
      const saved = JSON.parse(getStorage('breedPool') || '[]');
      return Array.isArray(saved) ? [...new Set(saved.filter(gene => typeof gene === 'string' && CLONE.test(gene)))].slice(0, POOL_LIMIT) : [];
    } catch { return []; }
  };
  let pool = readPool();
  let breedPoolNotice = '';
  let breedError = '';
  let breedOutput = null;
  let breedVersion = 0;

  const matches = (genome, goal) => [...goal].every((letter, i) => letter === '?' || letter === genome[i]);
  const quality = (a, b) => b.chance - a.chance || b.expected - a.expected || a.parents.length - b.parents.length;
  function candidates(available, target, limit) {
    const out = [];
    const combination = [];
    const count = Array.from({ length: 6 }, () => Object.fromEntries(GENE_KEYS.map(gene => [gene, 0])));
    function descend(start, remaining) {
      if (remaining === 0) {
        if (combination[0] === combination[combination.length - 1]) return;
        const genome = count.map(slot => {
          const best = Math.max(...Object.values(slot));
          return GENE_KEYS.filter(gene => slot[gene] === best);
        });
        let chance = 1, expected = 0;
        for (let index = 0; index < 6; index++) {
          if (target[index] === '?') continue;
          const hit = genome[index].includes(target[index]) ? 1 / genome[index].length : 0;
          chance *= hit;
          expected += hit;
        }
        out.push({ parents: combination.map(i => available[i]), genome, chance, expected });
        return;
      }
      for (let i = start; i < available.length; i++) {
        const gene = available[i];
        for (let slot = 0; slot < 6; slot++) count[slot][gene[slot]] += WEIGHTS[gene[slot]];
        combination.push(i);
        descend(i, remaining - 1);
        combination.pop();
        for (let slot = 0; slot < 6; slot++) count[slot][gene[slot]] -= WEIGHTS[gene[slot]];
      }
    }
    for (let length = 2; length <= limit; length++) descend(0, length);
    return out.sort(quality);
  }
  function solve(available, target, maxParents) {
    const found = available.find(genome => matches(genome, target));
    if (found) return { found };
    const first = candidates(available, target, maxParents);
    const plans = first.slice(0, 6).map(final => ({ preludes: [], final }));
    if (first[0]?.chance !== 1) {
      const developed = new Map();
      for (const cross of first) {
        if (cross.genome.some(slot => slot.length > 1)) continue;
        const child = cross.genome.map(slot => slot[0]).join('');
        if (available.includes(child) || developed.has(child)) continue;
        developed.set(child, cross);
        if (developed.size === 6) break;
      }
      if (developed.size) {
        const next = candidates([...available, ...developed.keys()], target, maxParents);
        let count = 0;
        for (const final of next) {
          const preludes = [...new Set(final.parents)].filter(genome => developed.has(genome)).map(genome => developed.get(genome));
          if (!preludes.length) continue;
          plans.push({ preludes, final });
          if (++count === 8) break;
        }
      }
    }
    plans.sort((a, b) => b.final.chance - a.final.chance || b.final.expected - a.final.expected ||
      a.preludes.length - b.preludes.length || a.final.parents.length - b.final.parents.length);
    const positive = plans.filter(plan => plan.final.expected > 0);
    const exact = positive.some(plan => plan.final.chance > 0);
    return { plans: positive.filter(plan => !exact || plan.final.chance > 0).slice(0, 4), exact,
      specified: target.replaceAll('?', '').length };
  }

  const geneTiles = genome => {
    const genes = node('span', undefined, 'tool-genes');
    for (const item of genome) {
      const options = typeof item === 'string' ? [item] : item;
      const gene = node('span', options.length === 1 ? options[0] : options.join('/'), 'tool-gene');
      gene.dataset.gene = options.length === 1 ? options[0] : '?';
      if (options.length > 1) {
        gene.classList.add('tool-gene-tie');
        gene.title = t('breedRandom') + ': ' + options.join(' / ');
      }
      genes.append(gene);
    }
    return genes;
  };
  const renderBreedPool = () => {
    const list = id('breed-pool');
    id('breed-clear').disabled = !pool.length;
    notice('breed-pool-notice', breedPoolNotice);
    if (!pool.length) {
      list.replaceChildren(node('p', t('breedEmpty'), 'tool-help'));
      return;
    }
    list.replaceChildren(...pool.map((genome, i) => {
      const row = node('div', undefined, 'tool-gene-row');
      const num = node('span', '#' + (i + 1), 'tool-gene-index');
      const remove = action('×', 'tool-button tool-quiet');
      remove.setAttribute('aria-label', t('breedRemove') + ' ' + genome);
      remove.addEventListener('click', () => {
        pool.splice(i, 1);
        refreshPool();
        const next = list.querySelectorAll('button');
        (next[Math.min(i, next.length - 1)] || id('breed-input')).focus();
      });
      row.append(num, geneTiles(genome), remove);
      return row;
    }));
    list.append(node('p', t('breedCount') + ': ' + pool.length + '/' + POOL_LIMIT, 'tool-help'));
  };

  const renderRecipeStep = (cross, step) => {
    const layout = node('div', undefined, 'tool-recipe-step');
    layout.append(node('p', t('breedGeneration') + ' ' + step + ' · ' + t('breedPlace')));
    const neighbors = node('div', undefined, 'tool-recipe-sequence');
    neighbors.append(...cross.parents.map(geneTiles));
    layout.append(neighbors, node('p', t('breedOutcome')), geneTiles(cross.genome));
    return layout;
  };
  const renderBreedResult = () => {
    const result = id('breed-results');
    notice('breed-error', breedError);
    if (breedError === 'breedBadTarget') id('breed-target').setAttribute('aria-invalid', 'true');
    else id('breed-target').removeAttribute('aria-invalid');
    result.hidden = !breedOutput;
    id('breed-status').textContent = breedOutput ? (breedOutput.loading ? t('breedBusy') : t('breedReady')) : '';
    result.replaceChildren();
    if (!breedOutput) return;
    if (breedOutput.loading || breedOutput.found || !breedOutput.plans.length) {
      const card = node('div', undefined, 'tool-card');
      card.append(node('p', t(breedOutput.loading ? 'breedBusy' : breedOutput.found ? 'breedAlready' : 'breedNoResult'), 'tool-empty'));
      if (breedOutput.found) card.append(geneTiles(breedOutput.found));
      result.append(card);
      return;
    }
    if (!breedOutput.exact) result.append(node('p', t('breedPartial'), 'tool-help tool-breed-partial'));
    for (const [index, plan] of breedOutput.plans.entries()) {
      const card = node('article', undefined, 'tool-card tool-recipe');
      const heading = node('div', undefined, 'tool-breed-result-head');
      const qualityText = breedOutput.exact ? fmt(plan.final.chance * 100, 1) + '% · ' + t('breedChance') :
        fmt(plan.final.expected, 1) + '/' + breedOutput.specified + ' · ' + t('breedPartialChance');
      heading.append(node('h3', t('breedRecipe') + ' ' + (index + 1)), node('p', qualityText));
      card.append(heading, ...plan.preludes.map(cross => renderRecipeStep(cross, 1)), renderRecipeStep(plan.final, plan.preludes.length ? 2 : 1));
      result.append(card);
    }
  };
  const resetBreed = () => {
    breedVersion++;
    breedError = '';
    breedOutput = null;
    renderBreedResult();
  };
  const refreshPool = (message = '') => {
    breedPoolNotice = message;
    setStorage('breedPool', JSON.stringify(pool));
    renderBreedPool();
    resetBreed();
  };
  const addGenomes = items => {
    const bad = items.some(genome => !CLONE.test(genome));
    const next = [...new Set([...pool, ...items.filter(genome => CLONE.test(genome))])];
    pool = next.slice(0, POOL_LIMIT);
    refreshPool(bad ? 'breedBad' : next.length > POOL_LIMIT ? 'breedCap' : '');
    return !bad;
  };
  const calculateBreed = () => {
    resetBreed();
    const target = id('breed-target').value.toUpperCase().trim();
    if (!GOAL.test(target)) { breedError = 'breedBadTarget'; renderBreedResult(); id('breed-target').focus(); return; }
    if (!pool.some(gene => matches(gene, target)) && pool.length < 2) { breedError = 'breedMissing'; renderBreedResult(); return; }
    const version = breedVersion;
    const maxParents = Math.max(2, Math.min(5, Number(id('breed-parents').value) || 4));
    breedOutput = { loading: true };
    renderBreedResult();
    setTimeout(() => {
      if (version !== breedVersion) return;
      breedOutput = solve(pool, target, maxParents);
      renderBreedResult();
    }, 32);
  };
  id('breed-add-form').addEventListener('submit', event => {
    event.preventDefault();
    const input = id('breed-input');
    const items = input.value.toUpperCase().split(/[\s,;]+/).filter(Boolean);
    if (!items.length) return;
    if (addGenomes(items)) input.value = '';
  });
  id('breed-clear').addEventListener('click', () => { pool = []; refreshPool(); id('breed-input').focus(); });
  id('breed-example').addEventListener('click', () => {
    addGenomes(DEMO);
    id('breed-target').value = 'GGGYYY';
    calculateBreed();
  });
  id('breed-target-form').addEventListener('submit', event => { event.preventDefault(); calculateBreed(); });
  id('breed-target').addEventListener('input', event => { event.target.value = event.target.value.toUpperCase(); resetBreed(); });
  id('breed-parents').addEventListener('change', resetBreed);

  // Camera codes belong to monuments in Rust; the site does not connect to any cameras.
  const cameraSearch = id('camera-search');
  const cameraMonument = id('camera-monument');
  const cameraGroups = id('camera-groups');
  const manual = id('camera-manual-copy');
  const manualValue = id('camera-manual-value');
  let copyRequest = 0;
  async function copyCodes(value, button) {
    const request = ++copyRequest;
    const feedback = id('camera-status');
    feedback.textContent = '';
    manual.hidden = true;
    let copied = false;
    try {
      await navigator.clipboard.writeText(value);
      copied = true;
    } catch {
      if (request !== copyRequest) return;
      const field = node('textarea', undefined, 'tool-copy-fallback');
      field.value = value;
      field.setAttribute('readonly', '');
      field.tabIndex = -1;
      document.body.append(field);
      field.select();
      try { copied = document.execCommand('copy'); } catch { /* Explicit fallback follows. */ }
      field.remove();
      if (button.isConnected) button.focus({ preventScroll: true });
    }
    if (request !== copyRequest) return;
    if (copied) {
      feedback.textContent = t('cameraCopied') + ': ' + (value.includes('\n') ? value.split('\n').length : value);
      button.setAttribute('data-copied', '');
      setTimeout(() => button.removeAttribute('data-copied'), 1500);
    } else {
      manual.hidden = false;
      manualValue.value = value;
      manualValue.focus();
      manualValue.select();
    }
  }
  function renderCameras() {
    copyRequest++;
    manual.hidden = true;
    id('camera-status').textContent = '';
    const query = cameraSearch.value.trim().toUpperCase();
    const selected = cameraMonument.value;
    let count = 0;
    const groups = [];
    for (const [key, ru, en, all, dynamic] of CAMERAS) {
      if (selected && key !== selected) continue;
      const matchTitle = (ru + ' ' + en).toUpperCase().includes(query);
      const visible = matchTitle ? all : all.filter(code => code.includes(query));
      if (!visible.length) continue;
      count += visible.length;
      const card = node('article', undefined, 'tool-card tool-camera-group');
      const heading = node('div', undefined, 'tool-camera-head');
      heading.append(node('h3', pick(ru, en)));
      if (!dynamic && visible.length > 1) {
        const copy = action(t('cameraCopy'));
        copy.setAttribute('aria-label', t('cameraCopy') + ': ' + pick(ru, en));
        copy.addEventListener('click', () => copyCodes(visible.join('\n'), copy));
        heading.append(copy);
      }
      const list = node('div', undefined, 'tool-code-list');
      for (const code of visible) {
        if (dynamic) {
          const prefix = node('code', code);
          prefix.append(node('small', '####'));
          list.append(prefix);
        } else {
          const copy = action(code, 'tool-camera-code');
          copy.addEventListener('click', () => copyCodes(code, copy));
          list.append(copy);
        }
      }
      card.append(heading, list);
      if (dynamic) card.append(node('p', t('cameraDynamic'), 'tool-help'));
      groups.push(card);
    }
    id('camera-count').textContent = t('cameraCount') + ' / ' + fmt(count);
    if (!groups.length) {
      const card = node('div', undefined, 'tool-card tool-empty');
      card.append(node('p', t('cameraNoResult'), 'tool-empty'));
      const clear = action(t('cameraClear'), 'tool-button tool-clear-filter');
      clear.addEventListener('click', () => {
        cameraSearch.value = '';
        cameraMonument.value = '';
        renderCameras();
        cameraSearch.focus();
      });
      card.append(clear);
      groups.push(card);
    }
    cameraGroups.replaceChildren(...groups);
  }
  const fillCameras = () => {
    const selected = cameraMonument.value;
    selectOptions(cameraMonument, [['', t('cameraAll')], ...CAMERAS.map(([key, ru, en]) => [key, pick(ru, en)])], selected);
    renderCameras();
  };
  cameraSearch.addEventListener('input', renderCameras);
  cameraMonument.addEventListener('change', renderCameras);

  function renderLocale() {
    document.documentElement.lang = lang;
    for (const el of document.querySelectorAll('[data-tool-text]')) el.textContent = t(el.dataset.toolText);
    for (const el of document.querySelectorAll('[data-tool-placeholder]')) el.placeholder = t(el.dataset.toolPlaceholder);
    for (const el of document.querySelectorAll('[data-tool-label]')) el.setAttribute('aria-label', t(el.dataset.toolLabel));
    for (const el of document.querySelectorAll('[data-tool-lang]')) el.setAttribute('aria-pressed', String(el.dataset.toolLang === lang));
    renderPlayer();
    fillRaid();
    renderBreedPool();
    renderBreedResult();
    fillCameras();
    syncPane();
  }
  for (const button of document.querySelectorAll('[data-tool-lang]')) button.addEventListener('click', () => {
    lang = button.dataset.toolLang === 'en' ? 'en' : 'ru';
    setStorage('lang', lang);
    renderLocale();
  });
  window.addEventListener('hashchange', () => syncPane());
  renderLocale();
})();
