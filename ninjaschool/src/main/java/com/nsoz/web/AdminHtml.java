package com.nsoz.web;

/**
 * Single-page admin dashboard. Vanilla JS + minimal CSS, no build step.
 * All values from API are HTML-escaped via esc() before being interpolated into innerHTML
 * to prevent XSS from player/bot names persisted in the DB.
 */
final class AdminHtml {
    private AdminHtml() {}

    static final String PAGE = "<!doctype html>\n" +
            "<html lang=\"vi\"><head><meta charset=\"utf-8\"/>\n" +
            "<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"/>\n" +
            "<title>Ninja School — Admin Panel</title>\n" +
            "<style>\n" +
            "  :root{--bg:#0f1115;--card:#1b1e26;--line:#2a2f3a;--fg:#e6e6e6;--mut:#9aa0aa;--acc:#5cc8ff;--ok:#7bd88f;--warn:#f5b342;--err:#ff6b6b}\n" +
            "  *{box-sizing:border-box}body{margin:0;font:14px/1.4 system-ui,Segoe UI,Roboto,sans-serif;background:var(--bg);color:var(--fg)}\n" +
            "  header{padding:14px 22px;border-bottom:1px solid var(--line);display:flex;align-items:center;gap:18px}\n" +
            "  header h1{margin:0;font-size:18px}\n" +
            "  nav{display:flex;gap:6px}\n" +
            "  nav button{background:transparent;color:var(--mut);border:1px solid transparent;padding:6px 12px;border-radius:6px;cursor:pointer}\n" +
            "  nav button.active{color:var(--fg);border-color:var(--line);background:var(--card)}\n" +
            "  main{padding:18px;max-width:1100px;margin:0 auto}\n" +
            "  .grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(220px,1fr));gap:14px}\n" +
            "  .card{background:var(--card);border:1px solid var(--line);border-radius:10px;padding:14px}\n" +
            "  .card h3{margin:0 0 8px;font-size:13px;text-transform:uppercase;color:var(--mut);letter-spacing:.5px}\n" +
            "  .stat{font-size:24px;font-weight:600}\n" +
            "  table{width:100%;border-collapse:collapse;font-size:13px}\n" +
            "  th,td{text-align:left;padding:8px 10px;border-bottom:1px solid var(--line)}\n" +
            "  th{color:var(--mut);font-weight:500}\n" +
            "  tr:hover td{background:#1a1d24}\n" +
            "  input,select,button,textarea{background:#0f1218;color:var(--fg);border:1px solid var(--line);border-radius:6px;padding:8px 10px;font:inherit}\n" +
            "  input:focus,select:focus{outline:none;border-color:var(--acc)}\n" +
            "  button.primary{background:var(--acc);color:#062a3d;border:0;font-weight:600;cursor:pointer}\n" +
            "  button.primary:hover{filter:brightness(1.1)}\n" +
            "  button.danger{background:var(--err);color:#fff;border:0;cursor:pointer}\n" +
            "  button.ghost{background:transparent;cursor:pointer}\n" +
            "  .row{display:flex;gap:8px;flex-wrap:wrap;align-items:center}\n" +
            "  .row label{display:flex;flex-direction:column;gap:4px;font-size:12px;color:var(--mut)}\n" +
            "  .row label input,.row label select{min-width:120px}\n" +
            "  section{display:none;margin-top:18px}\n" +
            "  section.active{display:block}\n" +
            "  .toolbar{display:flex;justify-content:space-between;align-items:center;gap:8px;margin-bottom:12px}\n" +
            "  .pill{display:inline-block;padding:2px 8px;border-radius:99px;background:#252a35;color:var(--mut);font-size:11px}\n" +
            "  .ok{color:var(--ok)} .warn{color:var(--warn)} .err{color:var(--err)} .mut{color:var(--mut)}\n" +
            "  #toast{position:fixed;right:20px;bottom:20px;background:var(--card);border:1px solid var(--line);padding:10px 14px;border-radius:8px;display:none;max-width:340px}\n" +
            "  #toast.show{display:block}\n" +
            "</style></head><body>\n" +
            "<header>\n" +
            "  <h1>Ninja School Admin</h1>\n" +
            "  <nav>\n" +
            "    <button data-tab=\"dashboard\" class=\"active\">Dashboard</button>\n" +
            "    <button data-tab=\"bots\">Bots</button>\n" +
            "    <button data-tab=\"players\">Players</button>\n" +
            "    <button data-tab=\"settings\">Settings</button>\n" +
            "  </nav>\n" +
            "  <span style=\"flex:1\"></span>\n" +
            "  <button class=\"ghost\" id=\"btnToken\" title=\"Set X-Admin-Token\">Token</button>\n" +
            "  <button class=\"ghost\" id=\"btnRefresh\">Refresh</button>\n" +
            "</header>\n" +
            "<main>\n" +
            "  <section id=\"dashboard\" class=\"active\">\n" +
            "    <div class=\"grid\" id=\"infoCards\"></div>\n" +
            "  </section>\n" +
            "  <section id=\"bots\">\n" +
            "    <div class=\"card\">\n" +
            "      <h3>Spawn bot</h3>\n" +
            "      <div class=\"row\">\n" +
            "        <label>Tên<input id=\"bName\" value=\"WebBot\"/></label>\n" +
            "        <label>Level<input id=\"bLevel\" type=\"number\" value=\"1\" min=\"1\" max=\"160\"/></label>\n" +
            "        <label>Class\n" +
            "          <select id=\"bClass\">\n" +
            "            <option value=\"0\">0 – Tân thủ</option>\n" +
            "            <option value=\"1\">1 – Kiếm</option>\n" +
            "            <option value=\"2\">2 – Tiêu</option>\n" +
            "            <option value=\"3\">3 – Kunai</option>\n" +
            "            <option value=\"4\">4 – Cung</option>\n" +
            "            <option value=\"5\">5 – Đao</option>\n" +
            "            <option value=\"6\">6 – Quạt</option>\n" +
            "          </select>\n" +
            "        </label>\n" +
            "        <label>Map ID<input id=\"bMap\" type=\"number\" value=\"22\" min=\"0\"/></label>\n" +
            "        <label>X<input id=\"bX\" type=\"number\" value=\"100\"/></label>\n" +
            "        <label>Y<input id=\"bY\" type=\"number\" value=\"240\"/></label>\n" +
            "        <label>Số lượng<input id=\"bCount\" type=\"number\" value=\"1\" min=\"1\" max=\"50\"/></label>\n" +
            "        <label>Mode\n" +
            "          <select id=\"bMode\">\n" +
            "            <option value=\"farm\">Farm mob</option>\n" +
            "            <option value=\"quest\">Auto-quest + đập đồ</option>\n" +
            "          </select>\n" +
            "        </label>\n" +
            "        <button class=\"primary\" id=\"btnSpawn\">Spawn</button>\n" +
            "      </div>\n" +
            "    </div>\n" +
            "    <div class=\"toolbar\" style=\"margin-top:18px\">\n" +
            "      <div><span class=\"pill\" id=\"botCount\">0 bot</span></div>\n" +
            "      <button class=\"danger\" id=\"btnClear\">Xoá tất cả</button>\n" +
            "    </div>\n" +
            "    <div class=\"card\" style=\"padding:0;overflow:auto\">\n" +
            "      <table id=\"botTable\"><thead><tr><th>ID</th><th>Tên</th><th>Lv</th><th>Class</th><th>Map</th><th>HP</th><th>Type</th><th></th></tr></thead><tbody></tbody></table>\n" +
            "    </div>\n" +
            "  </section>\n" +
            "  <section id=\"players\">\n" +
            "    <div class=\"toolbar\">\n" +
            "      <div><span class=\"pill\" id=\"playerCount\">0 online</span></div>\n" +
            "      <input id=\"playerFilter\" placeholder=\"Lọc theo tên...\" style=\"min-width:240px\"/>\n" +
            "    </div>\n" +
            "    <div class=\"card\" style=\"padding:0;overflow:auto\">\n" +
            "      <table id=\"playerTable\"><thead><tr><th>ID</th><th>Tên</th><th>Lv</th><th>Class</th><th>Map</th><th>HP</th><th>Bot?</th></tr></thead><tbody></tbody></table>\n" +
            "    </div>\n" +
            "  </section>\n" +
            "  <section id=\"settings\">\n" +
            "    <div class=\"card\">\n" +
            "      <h3>Game tunables</h3>\n" +
            "      <div class=\"row\">\n" +
            "        <label>EXP rate<input id=\"sExp\" type=\"number\" min=\"1\" max=\"1000\" value=\"1\"/></label>\n" +
            "        <label>Drop rate<input id=\"sDrop\" type=\"number\" min=\"0\" max=\"100\" step=\"0.1\" value=\"1\"/></label>\n" +
            "        <label>Shinwa\n" +
            "          <select id=\"sShinwa\"><option value=\"true\">on</option><option value=\"false\">off</option></select>\n" +
            "        </label>\n" +
            "        <label>Arena\n" +
            "          <select id=\"sArena\"><option value=\"true\">on</option><option value=\"false\">off</option></select>\n" +
            "        </label>\n" +
            "      </div>\n" +
            "      <div class=\"row\" style=\"margin-top:10px\">\n" +
            "        <label style=\"flex:1\">Notification (banner thế giới)<textarea id=\"sNoti\" rows=\"2\" style=\"width:100%\"></textarea></label>\n" +
            "      </div>\n" +
            "      <div class=\"row\" style=\"margin-top:10px\">\n" +
            "        <button class=\"primary\" id=\"btnSaveSettings\">Lưu</button>\n" +
            "        <span class=\"mut\" id=\"settingsMsg\"></span>\n" +
            "      </div>\n" +
            "    </div>\n" +
            "  </section>\n" +
            "</main>\n" +
            "<div id=\"toast\"></div>\n" +
            "<script>\n" +
            "const $=(s,r=document)=>r.querySelector(s);const $$=(s,r=document)=>[...r.querySelectorAll(s)];\n" +
            "const ESC_MAP={'&':'&amp;','<':'&lt;','>':'&gt;','\"':'&quot;',\"'\":'&#39;'};\n" +
            "const esc=v=>String(v==null?'':v).replace(/[&<>\"']/g,c=>ESC_MAP[c]);\n" +
            "let TOKEN=localStorage.getItem('admin.token')||'';\n" +
            "function api(path,opts){opts=opts||{};const h={'Content-Type':'application/json'};if(TOKEN)h['X-Admin-Token']=TOKEN;return fetch(path,Object.assign({headers:h},opts)).then(async r=>{if(!r.ok){const t=await r.text();throw new Error(r.status+' '+t)}const ct=r.headers.get('content-type')||'';return ct.indexOf('json')>=0?r.json():r.text()})}\n" +
            "function toast(msg,kind){const t=$('#toast');t.textContent=msg;t.className='show'+(kind?' '+kind:'');clearTimeout(toast._t);toast._t=setTimeout(()=>t.className='',3500)}\n" +
            "$$('nav button').forEach(b=>b.onclick=()=>{$$('nav button').forEach(x=>x.classList.toggle('active',x===b));$$('main section').forEach(s=>s.classList.toggle('active',s.id===b.dataset.tab));load(b.dataset.tab)});\n" +
            "$('#btnRefresh').onclick=()=>load(currentTab());\n" +
            "$('#btnToken').onclick=()=>{const t=prompt('X-Admin-Token (rỗng = không xác thực)',TOKEN||'');if(t!==null){TOKEN=t;localStorage.setItem('admin.token',t);toast('Đã lưu token')}};\n" +
            "function currentTab(){return $$('nav button').find(b=>b.classList.contains('active')).dataset.tab}\n" +
            "function load(tab){if(tab==='dashboard')return loadInfo();if(tab==='bots')return loadBots();if(tab==='players')return loadPlayers();if(tab==='settings')return loadSettings()}\n" +
            "async function loadInfo(){try{const d=await api('/api/info');const cards=[['Online',d.online],['Bots active',d.botsActive],['Memory',d.memUsedMB+' / '+d.memTotalMB+' MB'],['EXP rate','x'+d.expRate],['Drop rate','x'+d.dropRate],['Shinwa',d.shinwa?'on':'off'],['Arena',d.arena?'on':'off']];$('#infoCards').innerHTML=cards.map(([k,v])=>'<div class=\"card\"><h3>'+esc(k)+'</h3><div class=\"stat\">'+esc(v)+'</div></div>').join('')}catch(e){toast('loadInfo: '+e.message,'err')}}\n" +
            "async function loadBots(){try{const arr=await api('/api/bots');$('#botCount').textContent=arr.length+' bot';const tb=$('#botTable tbody');tb.innerHTML=arr.map(b=>'<tr><td>'+esc(b.id)+'</td><td>'+esc(b.name)+'</td><td>'+esc(b.level)+'</td><td>'+esc(b.classId)+'</td><td>'+esc(b.mapId)+'</td><td>'+esc(b.hp)+'/'+esc(b.maxHP)+(b.isDead?' <span class=\"err\">(dead)</span>':'')+'</td><td>'+esc(b.type)+'</td><td><button class=\"ghost\" data-kill=\"'+esc(b.id)+'\">x</button></td></tr>').join('');tb.querySelectorAll('button[data-kill]').forEach(btn=>btn.onclick=async()=>{await api('/api/bots',{method:'POST',body:JSON.stringify({action:'despawn',id:+btn.dataset.kill})});toast('Đã gỡ bot');loadBots()})}catch(e){toast('loadBots: '+e.message,'err')}}\n" +
            "$('#btnSpawn').onclick=async()=>{try{const body={name:$('#bName').value,level:+$('#bLevel').value,classId:+$('#bClass').value,mapId:+$('#bMap').value,x:+$('#bX').value,y:+$('#bY').value,count:+$('#bCount').value,questing:$('#bMode').value==='quest'};const r=await api('/api/bots',{method:'POST',body:JSON.stringify(body)});toast('Spawn '+r.spawned+' bot','ok');loadBots()}catch(e){toast('Spawn: '+e.message,'err')}};\n" +
            "$('#btnClear').onclick=async()=>{if(!confirm('Xoá tất cả bot?'))return;const r=await api('/api/bots',{method:'POST',body:JSON.stringify({action:'clear'})});toast('Đã gỡ '+r.removed+' bot');loadBots()};\n" +
            "async function loadPlayers(){try{const arr=await api('/api/players');const f=$('#playerFilter').value.toLowerCase();const list=arr.filter(p=>!f||(p.name||'').toLowerCase().indexOf(f)>=0);$('#playerCount').textContent=arr.length+' online';const tb=$('#playerTable tbody');tb.innerHTML=list.map(p=>'<tr><td>'+esc(p.id)+'</td><td>'+esc(p.name||'')+'</td><td>'+esc(p.level)+'</td><td>'+esc(p.classId)+'</td><td>'+esc(p.mapId)+'</td><td>'+esc(p.hp)+'</td><td>'+(p.isBot?'yes':'')+'</td></tr>').join('')}catch(e){toast('loadPlayers: '+e.message,'err')}}\n" +
            "$('#playerFilter').oninput=()=>loadPlayers();\n" +
            "async function loadSettings(){try{const d=await api('/api/info');$('#sExp').value=d.expRate;$('#sDrop').value=d.dropRate;$('#sShinwa').value=d.shinwa;$('#sArena').value=d.arena;$('#sNoti').value=d.notification||''}catch(e){toast('loadSettings: '+e.message,'err')}}\n" +
            "$('#btnSaveSettings').onclick=async()=>{try{const body={expRate:+$('#sExp').value,dropRate:+$('#sDrop').value,shinwa:$('#sShinwa').value==='true',arena:$('#sArena').value==='true',notification:$('#sNoti').value};await api('/api/config',{method:'POST',body:JSON.stringify(body)});$('#settingsMsg').textContent='Đã lưu lúc '+new Date().toLocaleTimeString();toast('Saved','ok')}catch(e){toast('Save: '+e.message,'err')}};\n" +
            "loadInfo();setInterval(()=>{if(currentTab()==='dashboard')loadInfo();else if(currentTab()==='bots')loadBots()},5000);\n" +
            "</script></body></html>";
}
