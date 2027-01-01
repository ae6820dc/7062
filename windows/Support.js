(programId => {
  const panel = document.getElementById('settingsPanel');
  if (!panel || panel.querySelector('#nyxInfo')) return;
  const about = panel.querySelector('#about');
  about.querySelector('.program-id').textContent = 'Program ID: ' + programId;
  document.querySelectorAll('#start .program-id, #drawer .drawer-foot').forEach(el => {
    if (el.textContent.includes(programId)) el.remove();
  });
  const info = document.createElement('div');
  info.id = 'nyxInfo';
  info.innerHTML = `
    <button class="nav-btn" type="button">Önkéntes támogatás · 1,99 €</button>
    <div class="badge" hidden>☾ ✦ &nbsp; Nyx támogató</div>`;
  panel.append(info);
  const buy = info.querySelector('button');
  buy.addEventListener('click', event => {
    if (event.isTrusted) window.chrome.webview.postMessage('nyx-support');
  });
  const themes = panel.querySelector('#themeSeg');
  const moon = document.createElement('button');
  moon.type = 'button';
  moon.id = 'nyxMoon';
  moon.hidden = true;
  moon.textContent = '☾  Nyx éjféli ibolyakék  ✦';
  themes.after(moon);
  const style = document.createElement('style');
  style.textContent = `
    #nyxInfo { margin-top:14px; font:12px/1.55 "Segoe UI",sans-serif; color:var(--muted); text-align:center }
    #nyxInfo button { font-size:13px; color:var(--ink); margin-bottom:5px }
    #nyxInfo .badge { display:inline-block; padding:5px 14px; border-radius:20px; margin-bottom:5px;
      color:#ffdfaa; background:linear-gradient(115deg,#242047,#494589); font-weight:600 }
    #bottombar { display:grid; grid-template-columns:1fr minmax(0,auto) 1fr }
    #prevBtn { justify-self:start }
    #nextBtn { justify-self:end }
    #nyxMoon { width:100%; margin-top:6px; padding:9px; border:1px solid #736fa7; border-radius:10px;
      background:linear-gradient(110deg,#161836,#363370); color:#ece8ff; font-size:13px; font-weight:600 }
    #nyxMoon[aria-pressed=true] { outline:2px solid var(--accent); outline-offset:1px }
    body[data-theme=dark].nyx-midnight {
      --bg:#0c0e25; --sheet:#1a1c3a; --ink:#ece8ff; --muted:#bbb8d9;
      --bar:#13152f; --border:#383a62; --hover:#313462;
      --accent:#beb4ff; --accent-ink:#15112f; --mark:#594585;
    }
    .nyx-midnight[data-theme=dark] #reader {
      background:
        url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 160 152'%3E%3Cpath fill='%23f8e9c3' d='M96 27a43 43 0 1 0 35 65A48 48 0 0 1 96 27Z'/%3E%3Cpath fill='%23e3d9ff' d='M117 36l2 9 8 2-8 2-2 9-2-9-8-2 8-2ZM34 93l2 6 6 2-6 2-2 6-2-6-6-2 6-2Z'/%3E%3C/svg%3E") 5% 7% / clamp(90px,11vw,170px) auto no-repeat,
        radial-gradient(circle at 8% 16%,#c9bfff 1px,transparent 1.6px) 0 0/143px 179px,
        radial-gradient(circle at 63% 74%,#c8d4ff99 .9px,transparent 1.5px) 0 0/89px 127px,
        radial-gradient(circle at 33% 48%,#cebaff88 1.2px,transparent 1.8px) 0 0/217px 247px,
        radial-gradient(ellipse at 12% 18%,#413b7a 0%,transparent 42%),
        linear-gradient(155deg,#151537,#090d23 65%,#282454);
    }
    .nyx-midnight[data-theme=dark] #page { box-shadow:0 6px 40px #06061666; border:1px solid #41436a }
    .nyx-midnight[data-theme=dark] #content h2:first-child::before { content:'☾   ✦'; display:block; font-size:18px; color:#e4cfaa; margin-bottom:10px }
  `;
  document.head.append(style);
  const key = 'nyx.midnight.selected';
  let owned = false, selected = false;
  try { selected = localStorage.getItem(key) === 'yes'; } catch {}
  function sync() {
    const active = owned && selected && document.body.dataset.theme === 'dark';
    document.body.classList.toggle('nyx-midnight', active);
    moon.setAttribute('aria-pressed', String(active));
    if (active) themes.querySelector('[data-theme-value=dark]').classList.remove('active');
  }
  function select(on) {
    selected = on;
    try { localStorage.setItem(key, on ? 'yes' : 'no'); } catch {}
    sync();
  }
  themes.addEventListener('click', e => {
    if (e.target.closest('button')) select(false);
  }, true);
  moon.addEventListener('click', () => {
    if (!owned) return;
    themes.querySelector('[data-theme-value=dark]').click();
    select(true);
  });
  new MutationObserver(sync).observe(document.body,{attributes:true,attributeFilter:['data-theme']});
  window.chrome.webview.addEventListener('message', ({data}) => {
    if (data.price) buy.textContent = 'Önkéntes támogatás · ' + data.price;
    if (typeof data.owned !== 'boolean') return;
    owned = data.owned;
    buy.hidden = owned;
    moon.hidden = info.querySelector('.badge').hidden = !owned;
    sync();
  });
})('@PROGRAM@')
