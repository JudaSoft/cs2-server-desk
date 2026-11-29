const copy = {
  subtitle:['Private server control','ניהול שרת פרטי'], session:['Current session','סשן נוכחי'], setup:['Server setup','הגדרות שרת'],
  players:['Players','שחקנים'], log:['Server log','יומן שרת'], start:['Start server','הפעלת שרת'], stop:['Stop server','עצירת שרת'],
  online:['Online','פעיל'], offline:['Offline','כבוי'], working:['Working…','בפעולה…'], localAdmin:['Local administration','ניהול מקומי'],
  sessionLead:['Live values come from CS2. Edit the next session in Server setup.','נתוני הסשן הפעיל נקראים מ־CS2. את הסשן הבא עורכים בהגדרות השרת.'],
  setupLead:['Choose match settings, then start the server or apply changes live.','בחר הגדרות למשחק, ואז הפעל את השרת או החל שינויים בזמן אמת.'],
  playersLead:['Manage connected players and bots.','נהל את השחקנים והבוטים שמחוברים לשרת.'],
  logLead:['Check startup messages and map loading.','בדוק הודעות הפעלה וטעינת מפות.'],
  next:['NEXT MATCH','המשחק הבא'], active:['ACTIVE MAP','מפה פעילה'], slots:['Player slots','מקומות בשרת'],
  humans:['Humans','שחקנים'], bots:['Bots','בוטים'], rules:['Match rules','חוקי המשחק'], ammo:['Ammunition','תחמושת'],
  grenades:['Unlimited purchased grenades','רימונים שנרכשו ללא הגבלה'],
  grenadeHelp:['Human players get the same grenade back after throwing it. Buy the grenade once after enabling this option. Requires the server add-on.',
    'שחקנים מקבלים בחזרה את אותו סוג רימון אחרי כל זריקה. קנה את הרימון פעם אחת אחרי הפעלת האפשרות. נדרש תוסף השרת.'],
  friendly:['Friendly fire','אש ידידותית'], balance:['Auto balance','איזון אוטומטי'], spectate:['Open spectating for both teams','פתיחת צפייה בשתי הקבוצות'],
  cheats:['Allow built-in practice commands','הפעלת פקודות אימון מובנות'], unverified:['Unverified','טרם אומת'], on:['On','פעיל'], off:['Off','כבוי'],
  quickConnect:['Quick connect','חיבור מהיר'], connectHint:['Paste the command into the CS2 developer console.','הדבק את הפקודה בקונסולת המפתחים של CS2.'],
  copyConnect:['Copy connection command','העתקת פקודת חיבור'], copyWithPassword:['Copy with join password','העתקה עם סיסמת הצטרפות'],
  vpnHint:['Friends join the same Radmin VPN network.','חברים צריכים להתחבר לאותה רשת Radmin VPN.'],
  vpnTokenHint:['Steam can restrict anonymous servers to LAN clients. Use a server token if friends cannot join.','Steam עשוי להגביל שרת אנונימי לחיבורי LAN. אם חברים לא מצליחים להתחבר, אפשר להזין טוקן שרת.'],
  teams:['Teams and bots','קבוצות ובוטים'], requested:['Requested','מבוקש'], actual:['On server','בשרת'],
  aliveBots:['Bots alive now','בוטים חיים כרגע'],
  mixed:['CS2 ran out of profiles at the preferred difficulty. Additional bots use nearby difficulties.','מלאי הבוטים ברמה שבחרת נגמר. הבוטים הנוספים משחקים ברמות קושי סמוכות.'],
  profiles:['CS2 ran out of bot profiles at the selected difficulty. Enable mixed difficulty to fill more places.',
    'מלאי הבוטים ברמת הקושי שבחרת נגמר. הפעל שילוב רמות קושי כדי למלא עוד מקומות.'],
  capacity:['CS2 hit its team or server limit. Check the active slots, team caps and mode.','CS2 הגיע למגבלת הקבוצה או השרת. בדוק את הקיבולת הפעילה, מגבלות הקבוצות ומצב המשחק.'],
  limited:['The engine accepted fewer bots. Check the team rules and the server log.','המנוע קיבל פחות בוטים מהמבוקש. בדוק את חוקי הקבוצות ואת יומן השרת.'],
  training:['X-ray and practice','רנטגן ואימון'], spectator:['Copy spectator X-ray','העתקת רנטגן לצופים'],
  xrayOn:['Enable training X-ray','הפעלת רנטגן באימון'], xrayOff:['Disable training X-ray','כיבוי רנטגן באימון'],
  warmup:['End warmup','סיום חימום'], restart:['Restart match','התחלת משחק מחדש'],
  install:['CS2 installation folder','תיקיית התקנת CS2'], serverName:['Server name','שם השרת'], map:['Map','מפה'], loadMaps:['Find maps','איתור מפות'],
  match:['Match and installation','משחק והתקנה'], mode:['Game mode','מצב משחק'], connection:['Connection','חיבור'], network:['Network','רשת'],
  local:['This PC only','המחשב הזה בלבד'], port:['UDP game port','פורט משחק UDP'], vpnAddress:['Host Radmin IPv4','כתובת IPv4 של המארח'],
  detect:['Detect','זיהוי'], joinPassword:['Join password','סיסמת הצטרפות'], steamToken:['Steam server token','טוקן לשרת Steam'],
  countT:['T bots','בוטים ב־T'], countCT:['CT bots','בוטים ב־CT'], difficultyT:['T difficulty','רמת קושי ב־T'], difficultyCT:['CT difficulty','רמת קושי ב־CT'],
  exactT:['Exact T bot count','מספר מדויק של בוטים ב־T'], exactCT:['Exact CT bot count','מספר מדויק של בוטים ב־CT'],
  botWeapons:['Bot weapons','נשק לבוטים'],
  botCapacity:['There is room for {limit} bots with one slot free for you. You selected {total}.',
    'יש מקום לעד {limit} בוטים כשמשאירים מקום אחד עבורך. בחרת {total}.'],
  capT:['T team cap','מקסימום שחקנים ב־T'], capCT:['CT team cap','מקסימום שחקנים ב־CT'],
  difference:['Allowed team-size difference','הפרש גודל מותר בין הקבוצות'], capsHint:['0 uses game rules for team caps and disables the size-difference limit.',
    'מגבלה של 0 משאירה את חוקי המשחק. הפרש של 0 מבטל את הגבלת ההפרש בין הקבוצות.'],
  mix:['Fill from nearby difficulties when needed','השלמה מרמות קושי סמוכות בעת הצורך'], money:['Starting money','כסף התחלתי'],
  freeze:['Freeze seconds','שניות הקפאה'], round:['Round minutes','דקות לסיבוב'], save:['Save profile','שמירת פרופיל'],
  applyRules:['Apply rules and bots','החלת חוקים ובוטים'], applyMap:['Apply map and mode','החלת מפה ומצב משחק'],
  restartApply:['Restart server and apply','הפעלה מחדש והחלת הגדרות'],
  restartHint:['Restarting reloads the map and disconnects current players.','ההפעלה מחדש תטען את המפה ותנתק את השחקנים שמחוברים כרגע.'],
  capacityPending:['The running server has {active} slots. The next server will start with {requested}.','בשרת הפעיל יש {active} מקומות. השרת יופעל מחדש עם {requested}.'],
  startupPending:['The new startup settings take effect when the server restarts.','ההגדרות החדשות ייכנסו לתוקף עם הפעלה מחדש של השרת.'],
  reconfigured:['Server restarted with the new settings. You can reconnect now.','השרת הופעל מחדש עם ההגדרות החדשות. אפשר להתחבר שוב.'],
  preset:['1 vs 60','1 מול 60'], presetHelp:['64 slots, 60 bots on the opposing team, and auto balance disabled.','64 מקומות, 60 בוטים בקבוצה היריבה ואיזון אוטומטי כבוי.'],
  playCT:['Play as CT','לשחק כ־CT'], playT:['Play as T','לשחק כ־T'],
  presetReady:['Preset loaded. Apply the settings and join the team you selected.','ההגדרות נטענו. החל אותן והצטרף לקבוצה שבחרת.'],
  name:['Name','שם'], team:['Team','קבוצה'], type:['Type','סוג'], bot:['Bot','בוט'], human:['Player','שחקן'],
  pick:['Select','בחירה'], health:['Set player health','שינוי חיים לשחקן'], hpHint:['Select a living participant, then enter 1–1000 HP.','בחר משתתף חי והזן 1–1000 HP.'],
  hpApply:['Apply HP','החלת HP'], noPlayers:['The server has no connected players.','אין משתתפים מחוברים לשרת.'],
  requiresAddon:['This action needs the server add-on.','הפעולה דורשת את תוסף השרת.'], refresh:['Refresh','רענון'],
  copyLog:['Copy log','העתקת יומן'], noLog:['Start the server to collect output.','הפעל את השרת כדי לאסוף הודעות.'],
  copied:['Copied to clipboard.','הועתק ללוח.'], saved:['Profile saved.','הפרופיל נשמר.'],
  last:['Last verified','עדכון אחרון'], noAddress:['An active Radmin address was not found.','לא נמצאה כתובת Radmin פעילה.'],
  access:['Open the dashboard from the Server Desk launcher or its tray icon.','פתח את הממשק מקובץ ההפעלה או מסמל Server Desk באזור ההודעות.']
};
const modes = [['Casual','קז׳ואל'],['Competitive','תחרותי'],['Deathmatch','דת׳מאץ׳'],['Wingman','ווינגמן'],['Arms Race','מרוץ חימוש'],['Custom','מותאם אישית']];
const levels = [['Easy','קל'],['Normal','רגיל'],['Hard','קשה'],['Expert','מומחה']];
const ammo = [['Standard','רגילה'],['No reload','ללא טעינה'],['Infinite reserve','מלאי אינסופי']];
const weaponModes = [['All weapons','כל הנשקים'],['Knives only','סכינים בלבד'],['Pistols only','אקדחים בלבד']];
let language = localStorage.getItem('desk-language') || 'he';
const languagePosition = () => language === 'he' ? 1 : 0;
const t = key => copy[key]?.[languagePosition()] ?? key;
const translate = pair => pair?.[languagePosition()] ?? '—';
const escape = value => String(value ?? '').replace(/[&<>"']/g, char => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[char]));
const byId = id => document.getElementById(id);
const fragment = location.hash.substring(1);
if (/^[a-f0-9]{64}$/.test(fragment)) {
  sessionStorage.setItem('desk-key', fragment);
  history.replaceState(null, '', location.pathname);
}
const key = sessionStorage.getItem('desk-key');
let state, draft, currentPage = 'session', picked, busy = false, polling = false, log = '';
let appliedSteamToken = '';
const validPages = new Set(['session','setup','players','log']);

async function api(path, data) {
  const options = {headers:{'X-Desk-Key': key || ''}, cache:'no-store'};
  if (data !== undefined) {
    options.method = 'POST';
    options.headers['Content-Type'] = 'application/json';
    options.body = JSON.stringify(data);
  }
  const response = await fetch('/api/' + path, options);
  if (response.status === 403) throw new Error(t('access'));
  const result = await response.json();
  if (!response.ok) throw new Error(result.error || response.statusText);
  return result;
}
function notice(message, error = false) {
  const element = byId('notice');
  element.textContent = message || '';
  element.hidden = !message;
  element.classList.toggle('error', error);
}
function heading(title, lead) {
  return '<div class="heading"><h1>' + t(title) + '</h1><p>' + t(lead) + '</p></div>';
}
function button(action, label, primary = false, disabled = false) {
  return '<button type="button" data-action="' + action + '"' + (primary ? ' class="primary"' : '') + (disabled ? ' disabled' : '') + '>' + t(label) + '</button>';
}
function pair(label, value) {
  return '<div><dt>' + escape(label) + '</dt><dd>' + escape(value) + '</dd></div>';
}
function panel(name, content, classes = '') {
  return '<div class="panel ' + classes + '"><h2>' + t(name) + '</h2>' + content + '</div>';
}
function updateChrome() {
  document.documentElement.lang = language;
  document.documentElement.dir = language === 'he' ? 'rtl' : 'ltr';
  document.querySelectorAll('[data-text]').forEach(el => { el.textContent = t(el.dataset.text); });
  byId('language').textContent = language === 'he' ? 'English' : 'עברית';
  const indicator = byId('indicator');
  indicator.className = 'indicator ' + (busy ? 'working' : state?.running ? 'online' : '');
  indicator.querySelector('b').textContent = t(busy ? 'working' : state?.running ? 'online' : 'offline');
  byId('toggle-server').textContent = t(state?.running ? 'stop' : 'start');
  byId('toggle-server').disabled = !state || busy;
  byId('updated').textContent = state?.running && state.updated ? t('last') + ' ' + state.updated : '';
  document.querySelectorAll('[data-page]').forEach(el => {
    const active = el.dataset.page === currentPage;
    el.classList.toggle('active', active);
    if (active) el.setAttribute('aria-current', 'page');
    else el.removeAttribute('aria-current');
  });
}
function drawSession() {
  if (!state) { byId('session').innerHTML = heading('session','sessionLead'); return; }
  const live = state.live;
  const applied = state.applied || state.profile;
  const vars = live?.variables || {};
  const rule = (key, fallback, format) => live ? (key in vars ? format(vars[key]) : t('unverified')) : format(fallback);
  const flag = value => t(value === true || value === 'true' || value === '1' || value === 1 ? 'on' : 'off');
  let html = heading('session','sessionLead') + '<div class="columns"><div class="stack">';
  html += '<div class="panel hero"><span class="eyebrow">' + t(live ? 'active' : 'next') + '</span><strong>' +
    escape(live?.map || applied.Map) + '</strong><small>' + escape(translate(modes[applied.Mode])) + ' / ' + escape(applied.Name) + '</small></div>';
  html += '<div class="stats">' + [['slots',live?.slots ?? applied.Slots],['humans',live?.humans],['bots',live?.bots]]
    .map(([label,val]) => '<div class="panel metric"><small>' + t(label) + '</small><strong>' + escape(val ?? '—') + '</strong></div>').join('') + '</div>';
  html += panel('rules','<dl class="pairs">' + pair(t('ammo'),rule('sv_infinite_ammo',applied.Ammo,value => translate(ammo[Number(value)]))) +
    pair(t('grenades'),live ? (live.grenades == null ? t('unverified') : flag(live.grenades)) : flag(applied.PurchasedGrenades)) +
    pair(t('friendly'),rule('mp_friendlyfire',applied.FriendlyFire,flag)) + pair(t('balance'),rule('mp_autoteambalance',applied.AutoBalance,flag)) +
    '</dl>' + (live ? '<div class="actions">' + button('warmup','warmup') + button('restart','restart') + '</div>' : ''));
  html += '</div><aside class="stack">' + panel('quickConnect','<p>' + t('connectHint') + '</p><code>' + escape(state.connect) +
    '</code><div class="actions">' + button('copy-connect',state.connect === state.invite ? 'copyConnect' : 'copyWithPassword',false,!live) + '</div>' +
    (applied.Network === 'radmin' ? '<p>' + t('vpnHint') + '</p>' : ''),'connection');
  const counts = (side, aliveOnly = false) => live?.addon ?
    live.players.filter(p => p.Bot && p.Team === side && (!aliveOnly || p.Health > 0)).length : '—';
  html += panel('teams','<dl class="pairs">' + pair('T · ' + t('requested'), applied.BotsT + ' / ' + translate(levels[applied.DifficultyT])) +
    pair('CT · ' + t('requested'), applied.BotsCt + ' / ' + translate(levels[applied.DifficultyCt])) +
    pair(t('botWeapons'), live && live.botWeapons == null ? t('unverified') : translate(weaponModes[live?.botWeapons ?? applied.BotWeapons])) +
    (live ? pair(t('actual') + ' · T / CT',counts('T') + ' / ' + counts('CT')) : '') +
    (live?.addon ? pair(t('aliveBots') + ' · T / CT',counts('T',true) + ' / ' + counts('CT',true)) : '') + '</dl>' +
    (live?.botMessage || (live && live.bots !== applied.BotsT + applied.BotsCt) ? '<p class="warn">' + t(live.botMessage || 'limited') + '</p>' : ''));
  html += panel('training','<div class="actions">' + button('spec','spectator') +
    (live?.addon ? button('xray',live.outlines ? 'xrayOff' : 'xrayOn') : '') + '</div>') + '</aside></div>';
  byId('session').innerHTML = html;
}
function input(name,label,options = {}) {
  const {type = 'text', min, max, wide, dir = 'ltr'} = options;
  return '<label class="' + (wide ? 'wide' : '') + '">' + t(label) + '<input dir="' + dir + '" name="' + name + '" type="' + type + '"' +
    (min !== undefined ? ' min="' + min + '"' : '') + (max !== undefined ? ' max="' + max + '"' : '') +
    ' value="' + escape(draft[name]) + '" autocomplete="off"></label>';
}
function select(name,label,values) {
  return '<label>' + t(label) + '<select name="' + name + '">' + values.map(([val,text]) =>
    '<option value="' + escape(val) + '"' + (String(val) === String(draft[name]) ? ' selected' : '') + '>' + escape(text) + '</option>').join('') +
    '</select></label>';
}
function check(name,label) {
  return '<label class="check"><input name="' + name + '" type="checkbox"' + (draft[name] ? ' checked' : '') + '>' + t(label) + '</label>';
}
function botCount(name,label,exactLabel) {
  const slider = name + '-slider';
  const count = escape(draft[name] < 0 ? '' : draft[name]);
  return '<div class="bot-count"><div class="bot-count-heading"><label for="' + slider + '">' + t(label) + '</label>' +
    '<input type="number" inputmode="numeric" dir="ltr" min="0" max="63" step="1" name="' + name + '" value="' + count +
    '" aria-label="' + t(exactLabel) + '"></div><input type="range" min="0" max="63" step="1" id="' + slider +
    '" name="' + name + '" value="' + escape(Math.max(0,draft[name])) + '"><div class="bot-count-scale" aria-hidden="true"><span>0</span><span>63</span></div></div>';
}
function updateBotCapacity() {
  const note = byId('bot-count-limit');
  if (!note) return;
  const total = draft.BotsT + draft.BotsCt;
  const limit = draft.Slots - 1;
  const exceeds = limit >= 1 && draft.BotsT >= 0 && draft.BotsCt >= 0 && total > limit;
  note.hidden = !exceeds;
  note.textContent = exceeds ? t('botCapacity').replace('{limit}',limit).replace('{total}',total) : '';
}
const numeric = (min,max) => ({type:'number',min,max});
const localizedOptions = values => values.map((entry,index) => [index,translate(entry)]);
const normalizedInstall = path => path.trim().replaceAll('/','\\').replace(/\\+$/,'').toLowerCase();
function needsServerRestart() {
  const active = state?.applied;
  return Boolean(active && (draft.Slots !== active.Slots || draft.Port !== active.Port || draft.Network !== active.Network ||
    normalizedInstall(draft.Install) !== normalizedInstall(active.Install) ||
    (draft.Network === 'radmin' && (draft.VpnAddress.trim() !== active.VpnAddress ||
      (draft.SteamToken && draft.SteamToken.trim() !== appliedSteamToken)))));
}
function updateSetupActions() {
  const actions = byId('setup-actions');
  if (!actions || !draft) return;
  const restart = needsServerRestart();
  const activeSlots = state?.live?.slots ?? state?.applied?.Slots;
  const capacityChanged = restart && draft.Slots >= 2 && draft.Slots <= 64 && draft.Slots !== activeSlots;
  const status = capacityChanged
    ? t('capacityPending').replace('{active}',activeSlots).replace('{requested}',draft.Slots)
    : t('startupPending');
  const signature = JSON.stringify([language,busy,state.running,restart,status]);
  if (actions.dataset.rendered === signature) return;
  actions.dataset.rendered = signature;
  actions.classList.toggle('panel',restart);
  actions.classList.toggle('restart-settings',restart);
  actions.innerHTML = (restart ? '<p class="warn">' + escape(status) + '</p><p>' + t('restartHint') + '</p>' : '') +
    '<div class="actions">' + button('save','save',false,busy) +
    (restart ? button('reconfigure','restartApply',true,busy) : button('rules','applyRules',false,busy || !state.running) +
    button('map','applyMap',false,busy || !state.running)) + '</div>';
}
function drawSetup() {
  if (!draft) { byId('setup').innerHTML = heading('setup','setupLead'); return; }
  const preset = '<div class="panel preset"><div><h2>' + t('preset') + '</h2><p>' + t('presetHelp') + '</p></div><div class="actions">' +
    button('preset-ct','playCT',true) + button('preset-t','playT') + '</div></div>';
  const dataList = '<datalist id="installed-maps">' + (state.maps || []).map(name => '<option value="' + escape(name) + '"></option>').join('') + '</datalist>';
  const mapField = '<label>' + t('map') + '<input name="Map" dir="ltr" list="installed-maps" value="' + escape(draft.Map) + '"></label>';
  const install = panel('match','<div class="fields">' + input('Install','install',{wide:true}) +
    input('Name','serverName',{wide:true,dir:'auto'}) + mapField + select('Mode','mode',localizedOptions(modes)) +
    input('Slots','slots',numeric(2,64)) + '<div class="inline">' + button('maps','loadMaps') + '</div></div>' + dataList);
  const vpn = draft.Network === 'radmin';
  const connection = panel('connection','<div class="fields">' + select('Network','network',[['local',t('local')],['radmin','Radmin VPN']]) +
    input('Port','port',numeric(1024,65535)) + (vpn ? '<div class="inline wide">' + input('VpnAddress','vpnAddress') + button('detect','detect') + '</div>' : '') +
    input('Password','joinPassword',{type:'password'}) + (vpn ? input('SteamToken','steamToken',{type:'password'}) : '') + '</div>' +
    (vpn ? '<p>' + t('vpnTokenHint') + '</p>' : ''));
  const teams = panel('teams','<div class="fields">' + botCount('BotsT','countT','exactT') + botCount('BotsCt','countCT','exactCT') +
    '<p id="bot-count-limit" class="wide warn" aria-live="polite" hidden></p>' +
    select('DifficultyT','difficultyT',localizedOptions(levels)) + select('DifficultyCt','difficultyCT',localizedOptions(levels)) +
    input('TeamT','capT',numeric(0,64)) + input('TeamCt','capCT',numeric(0,64)) + input('TeamDifference','difference',numeric(0,30)) +
    select('BotWeapons','botWeapons',localizedOptions(weaponModes)) +
    '</div><p>' + t('capsHint') + '</p>' + check('MixBotDifficulty','mix') + check('AutoBalance','balance'));
  const rules = panel('rules','<div class="fields">' + select('Ammo','ammo',localizedOptions(ammo)) + input('StartMoney','money',numeric(0,60000)) +
    input('FreezeTime','freeze',numeric(0,60)) + input('RoundTime','round',numeric(1,60)) + '</div>' +
    check('PurchasedGrenades','grenades') + '<p>' + t('grenadeHelp') + '</p>' + check('FriendlyFire','friendly') +
    check('OpenSpectating','spectate') + check('Cheats','cheats'));
  byId('setup').innerHTML = heading('setup','setupLead') + '<div id="setup-actions" class="save-row"></div>' +
    '<div class="stack">' + preset + '<div class="settings-grid"><div class="stack">' + install + connection +
    '</div><div class="stack">' + teams + rules + '</div></div></div>';
  updateSetupActions();
  updateBotCapacity();
}
function drawPlayers() {
  const live = state?.live;
  if (!byId('roster-content')) {
    byId('players').innerHTML = heading('players','playersLead') + '<div class="columns"><div id="roster-content" class="panel"></div>' +
      panel('health','<p>' + t('hpHint') + '</p><div class="actions"><input id="hp-entry" type="number" min="1" max="1000" value="500" aria-label="HP">' +
        button('hp','hpApply',true) + '</div><p id="hp-note"></p>') + '</div>';
  }
  byId('hp-note').textContent = live?.addon ? '' : t('requiresAddon');
  byId('players').querySelector('[data-action="hp"]').disabled = !live?.addon || !picked;
  let content = '<div class="actions">' + button('refresh','refresh') + '</div>';
  if (live?.players.length) {
    content += '<div class="table-scroll"><table class="roster"><thead><tr>' +
      ['name','team','type','HP'].map(s => '<th scope="col">' + t(s) + '</th>').join('') +
      '<th scope="col"></th></tr></thead><tbody>' + live.players.map(p => '<tr aria-selected="' + Boolean(p.SelectionKey && p.SelectionKey === picked) +
      '"><td>' + escape(p.Name) + '</td><td>' + escape(p.Team || '—') + '</td><td>' + t(p.Bot ? 'bot' : 'human') +
      '</td><td>' + escape(p.Health ?? '—') + '</td><td>' + (p.SelectionKey ? '<button data-player="' + escape(p.SelectionKey) + '">' + t('pick') + '</button>' : '') +
      '</td></tr>').join('') + '</tbody></table></div>';
  } else content += '<p>' + t('noPlayers') + '</p>';
  byId('roster-content').innerHTML = content;
}
function drawLog() {
  byId('log').innerHTML = heading('log','logLead') + '<div class="panel"><div class="actions">' + button('load-log','refresh') +
    button('copy-log','copyLog',false,!log) + '</div><pre>' + escape(log || t('noLog')) + '</pre></div>';
}
function show(page) {
  if (!validPages.has(page)) return;
  currentPage = page;
  validPages.forEach(id => { byId(id).hidden = id !== page; });
  if (page === 'setup') drawSetup();
  if (page === 'players') drawPlayers();
  if (page === 'log') { drawLog(); loadLog(); }
  updateChrome();
}
async function refresh() {
  if (busy || polling) return;
  polling = true;
  try {
    const snapshot = await api('state');
    if (busy) return;
    state = snapshot;
    if (!draft) {
      draft = {...state.profile};
      if (!localStorage.getItem('desk-language')) language = draft.Language || 'he';
      show(currentPage);
    }
    drawSession();
    if (currentPage === 'players' && !byId('roster-content')?.contains(document.activeElement)) drawPlayers();
    if (currentPage === 'setup') updateSetupActions();
    updateChrome();
  } catch (error) { if (!state) notice(error.message,true); }
  finally { polling = false; }
}
async function perform(action,data = {}) {
  if (busy) return;
  busy = true;
  updateSetupActions();
  updateChrome();
  notice('');
  try {
    state = await api(action,data);
    if (action === 'start' || action === 'reconfigure') {
      appliedSteamToken = data.Network === 'radmin' ? data.SteamToken?.trim() || appliedSteamToken : '';
      show('session');
    }
    if (action === 'stop') { appliedSteamToken = ''; show('session'); }
    if (action === 'save') notice(t('saved'));
    if (action === 'reconfigure') notice(t('reconfigured'));
    drawSession();
    if (currentPage === 'players') drawPlayers();
  } catch (error) {
    notice(error.message,true);
    if (action === 'reconfigure') {
      try { state = await api('state'); drawSession(); } catch { }
    }
  }
  finally { busy = false; updateSetupActions(); updateChrome(); }
}
function clipboard(text) {
  navigator.clipboard.writeText(text).then(() => notice(t('copied')), error => notice(error.message,true));
}
async function loadLog() {
  try { log = (await api('log')).log; drawLog(); }
  catch (error) { notice(error.message,true); }
}
byId('toggle-server').onclick = () => {
  if (!state) return;
  perform(state.running ? 'stop' : 'start',{...draft,Language:language});
};
byId('language').onclick = () => {
  language = language === 'he' ? 'en' : 'he';
  localStorage.setItem('desk-language',language);
  byId('players').innerHTML = '';
  drawSession();
  show(currentPage);
};
byId('setup').addEventListener('input', event => {
  const field = event.target;
  if (!draft || !(field.name in draft)) return;
  draft[field.name] = field.type === 'checkbox' ? field.checked :
    field.type === 'number' || typeof draft[field.name] === 'number' ? (field.value === '' ? -1 : Number(field.value)) : field.value;
  if (field.name === 'BotsT' || field.name === 'BotsCt') {
    const other = byId('setup').querySelector('input[name="' + field.name + '"][type="' + (field.type === 'range' ? 'number' : 'range') + '"]');
    other.value = field.value === '' ? '0' : field.value;
  }
  if (['BotsT','BotsCt','Slots'].includes(field.name)) updateBotCapacity();
  if (['Slots','Port','Network','Install','VpnAddress','SteamToken'].includes(field.name)) updateSetupActions();
});
byId('setup').addEventListener('change', event => { if (event.target.name === 'Network') drawSetup(); });
document.addEventListener('click', async event => {
  const el = event.target.closest('button');
  if (event.target.closest('.brand')) { event.preventDefault(); show('session'); }
  if (!el) return;
  if (el.dataset.page) { show(el.dataset.page); return; }
  if (el.dataset.player) { picked = el.dataset.player; drawPlayers(); return; }
  const action = el.dataset.action;
  if (!action) return;
  if (action === 'preset-t' || action === 'preset-ct') {
    Object.assign(draft,{Slots:64,Mode:0,BotsT:action === 'preset-ct' ? 60 : 0,BotsCt:action === 'preset-t' ? 60 : 0,
      AutoBalance:false,TeamDifference:0,TeamT:0,TeamCt:0,MixBotDifficulty:true});
    drawSetup(); notice(needsServerRestart() ? '' : t('presetReady')); return;
  }
  if (['save','rules','map','reconfigure'].includes(action)) { perform(action,{...draft,Language:language}); return; }
  if (action === 'copy-connect') { clipboard(state.invite); return; }
  if (action === 'spec') { clipboard('spec_show_xray 1'); return; }
  if (action === 'xray') { perform('xray',{on:state.live.outlines ? 0 : 1}); return; }
  if (action === 'hp') { perform('hp',{player:picked,hp:byId('hp-entry').value}); return; }
  if (action === 'warmup' || action === 'restart') { perform(action); return; }
  if (action === 'refresh') { await refresh(); if (currentPage === 'players') drawPlayers(); return; }
  if (action === 'load-log') { loadLog(); return; }
  if (action === 'copy-log') { clipboard(log); return; }
  try {
    if (action === 'maps') {
      state.maps = (await api('maps',{Install:draft.Install})).maps;
      drawSetup();
      byId('setup').querySelector('[name="Map"]').focus();
    }
    if (action === 'detect') {
      const result = await api('detect',{});
      if (!result.address) notice(t('noAddress'),true);
      else { draft.VpnAddress = result.address; drawSetup(); }
    }
  } catch (error) { notice(error.message,true); }
});
drawSession();
updateChrome();
if (key) { refresh(); setInterval(refresh,3000); }
else notice(t('access'),true);

