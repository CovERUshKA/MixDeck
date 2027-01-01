'use strict';

const $ = selector => document.querySelector(selector);
const $$ = selector => document.querySelectorAll(selector);
const project = 'https://github.com/CovERUshKA/MixDeck';
const language = $('#language select');
const caption = $('.caption');
const preview = $('#preview');
const modal = $('dialog');
const screens = { overview: 'mixdeck', hotkeys: 'hotkeys', ducking: 'ducking' };
let selected = 'overview';

function changeLanguage(code) {
  const valid = Array.from(language.options).some(option => option.value === code);
  const lang = valid ? code : 'en';
  const text = translations[lang];
  language.value = lang;
  document.documentElement.lang = lang;
  document.title = text.title;
  $('meta[name=description]').content = text.intro;
  $('#lang-code').textContent = lang.slice(0, 2).toUpperCase();
  for (const item of $$('[data-t]')) item.textContent = text[item.dataset.t];
  for (const item of $$('[data-label]')) item.setAttribute('aria-label', text[item.dataset.label]);
  for (const input of document.querySelectorAll('.theme-switch input')) input.title = input.getAttribute('aria-label');
  for (const link of $$('[data-wiki]')) {
    let path = link.dataset.wiki;
    if (lang === 'ru') path += '-ru';
    else if (lang !== 'en' && path !== 'Privacy') path = 'Quick-start-' + lang;
    link.href = project + '/wiki/' + path;
  }
  preview.alt = 'MixDeck — ' + text[selected];
}

function initialLanguage() {
  const param = new URL(location.href).searchParams.get('lang');
  if (param) return param;
  try { return localStorage.getItem('mixdeck-language'); }
  catch { return 'en'; }
}
changeLanguage(initialLanguage());
$('#language').hidden = false;
language.addEventListener('change', () => {
  changeLanguage(language.value);
  const url = new URL(location.href);
  url.searchParams.set('lang', language.value);
  try { history.replaceState(null, '', url); } catch { /* Local copy */ }
  try { localStorage.setItem('mixdeck-language', language.value); } catch { /* Storage disabled */ }
});

function showScreenshot() {
  const suffix = document.documentElement.dataset.theme === 'light' ? '-light.png' : '.png';
  preview.src = 'images/' + screens[selected] + suffix;
  $('.shot').href = preview.src;
  if (modal.open) modal.querySelector('img').src = preview.src;
}
window.addEventListener('themechange', showScreenshot);
showScreenshot();
$('.tabs').hidden = false;
for (const tab of $$('[data-tab]')) {
  tab.addEventListener('click', () => {
    selected = tab.dataset.tab;
    const text = translations[language.value];
    for (const item of $$('[data-tab]')) item.setAttribute('aria-pressed', String(item === tab));
    showScreenshot();
    preview.alt = 'MixDeck — ' + text[selected];
    caption.dataset.t = selected + 'Text';
    caption.textContent = text[caption.dataset.t];
  });
}
$('.shot').addEventListener('click', event => {
  if (!modal.showModal || event.ctrlKey || event.metaKey || event.shiftKey) return;
  event.preventDefault();
  const image = modal.querySelector('img');
  image.src = preview.src;
  image.alt = preview.alt;
  modal.showModal();
  const area = modal.querySelector('.zoom-area');
  area.scrollLeft = selected === 'overview' ? 0 : (area.scrollWidth - area.clientWidth) / 2;
});
modal.addEventListener('click', event => {
  if (event.target === modal) modal.close();
});

// Static wave traces render once. No sound or microphone access is needed.
for (let i = 0; i < 40; ++i) {
  const t = i / 39;
  const trace = document.createElementNS('http://www.w3.org/2000/svg', 'path');
  trace.setAttribute('d', [
    'M', 0, 388 - t * 80,
    'C', 200, 470 - t * 330, 205, 48 + t * 475, 418, 282 + t * 55,
    'S', 714, 570 - t * 515, 900, 245 + t * 121,
    'S', 1060, 212 - t * 80, 1100, 200
  ].join(' '));
  trace.setAttribute('opacity', (0.25 + 0.45 * Math.pow(1 - t, 3)).toFixed(2));
  $('#waves').append(trace);
}

// Only the optional version label uses the API. Downloads always go directly to Releases.
if (location.protocol === 'https:') {
  fetch('https://api.github.com/repos/CovERUshKA/MixDeck/releases/latest', {
    credentials: 'omit', referrerPolicy: 'no-referrer'
  }).then(response => response.ok ? response.json() : null).then(release => {
    if (!release || !/^v?\d+\.\d+\.\d+$/.test(release.tag_name)) return;
    $('#version').textContent = release.tag_name;
    $('#version').hidden = false;
  }).catch(() => { /* Keep the release link when GitHub is offline or rate-limited. */ });
}
