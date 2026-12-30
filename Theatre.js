(() => {
 if(location.origin!=='https://remainthankful.com')return;
 const style=document.createElement('style');
 style.textContent=`
 body:has(#room:not([hidden]) #player.rtWide){overflow:hidden!important}
 #room:has(#player.rtWide){--rtChat:clamp(285px,var(--rtWidth,28vw),52vw)}
 #room:has(#player.rtWide)>.talkslot {
 position:fixed!important;inset:0 0 0 auto!important;width:var(--rtChat)!important;
 display:block!important;height:100%!important;z-index:99999!important;background:var(--card);border-left:1px solid var(--edge)}
 #room:has(#player.rtWide) #talk{display:flex!important;height:100%!important;min-height:0!important}
 #room:has(#player.rtWide) #talk .chat{display:flex!important;flex-direction:column;flex:1 1 0!important;min-width:0;height:100%!important;max-height:none!important;border:0;border-radius:0}
 #room:has(#player.rtWide) #talk :is(.people,.headkey.back){display:none!important}
 #room:has(#player.rtWide) #player.rtWide:not(:fullscreen){width:calc(100% - var(--rtChat))!important;right:auto!important}
 @media(max-width:720px){
 #room:has(#player.rtWide)>.talkslot{inset:auto 0 0!important;width:100%!important;height:var(--rtHeight,45vh)!important}
 #room:has(#player.rtWide) #player.rtWide:not(:fullscreen){width:100%!important;height:calc(100% - var(--rtHeight,45vh))!important}
 }
 #room:not([hidden]) #player.rtWide {
 position:fixed!important; inset:0!important; margin:0!important; z-index:99999!important;
 width:100%!important;height:100%!important;display:flex!important;flex-direction:column!important;
 border:0!important;border-radius:0!important;background:black!important}
 #room #player.rtWide .screen{flex:1;min-height:0}
 #room #player.rtWide .screen :is(video,canvas){height:100%!important;max-height:none!important;min-height:0!important;aspect-ratio:auto!important;object-fit:contain}
 #room #player.rtWide .controls{flex:none}
 #room #player.rtWide :is(.phonetabs,.phonetitle){display:none!important}`;
 document.head.append(style);
 const player=document.querySelector('#player');
 if(!player)return;
 const $=s=>document.querySelector(s);
 const post=o=>chrome.webview.postMessage(JSON.stringify(o));
 const room=$('#room');
 const split=document.createElement('div');
 split.id='rtDivider';split.tabIndex=0;split.role='separator';
 split.title='Resize chat • Double-click to reset';
 split.setAttribute('aria-label','Resize chat');
 document.body.append(split);
 style.textContent+=`
 #rtDivider{display:none;position:fixed;top:0;height:100vh;width:9px;z-index:100000;cursor:col-resize;touch-action:none}
 #rtDivider:after{content:"";display:block;background:var(--rtColor);width:4px;height:56px;border-radius:4px;position:absolute;top:50%;left:2px;transform:translateY(-50%)}
 #rtDivider:is(:hover,:focus,.drag){background:var(--rtColor);opacity:.85}
 body:has(.rtWide):not(.rtMini) #rtDivider{display:block}
 @media(max-width:720px){#rtDivider{height:9px;width:100vw;cursor:row-resize}#rtDivider:after{left:50%;top:2px;height:4px;width:56px;transform:translateX(-50%)}}
 body.rtMini #room:has(#player.rtWide)>.talkslot{display:none!important}
 body.rtMini #room:has(#player.rtWide) #player.rtWide:not(:fullscreen){width:100%!important;height:100%!important}
 body.rtDim #room:has(.rtWide)>.talkslot{filter:brightness(.46);transition:filter .18s}
 body.rtDim #room:has(.rtWide)>.talkslot:is(:hover,:focus-within){filter:none}
 #talk .chat .log,#talk .chat .log p,#talk .chat textarea{font-size:var(--rtFont,inherit)!important}
 #player input[type=range]{accent-color:var(--rtColor)}
 body:has(.rtWide) #room .talkslot{overscroll-behavior:contain}
 `;
 let mini=false,prior=false,opts={},old='',ratio=28,height=45,quality=0;
 const small=()=>innerWidth<=720;
 function layout(){
   room.style.setProperty('--rtWidth',ratio+'vw');
   room.style.setProperty('--rtHeight',height+'vh');
   const narrow=small();
   split.style.top=narrow?'calc('+(100-height)+'vh - 5px)':'0';
   split.style.left=narrow?'0':'calc(100vw - clamp(285px,'+ratio+'vw,52vw) - 5px)';
   split.setAttribute('aria-orientation',narrow?'horizontal':'vertical');
   split.setAttribute('aria-valuenow',narrow?height:ratio);
 }
 function adjust(x,y){
   ratio=Math.round(Math.min(52,Math.max(20,x)));height=Math.round(Math.min(68,Math.max(25,y)));layout()
 }
 function save(){post({kind:'split',ratio,height})}
 split.onpointerdown=e=>{split.setPointerCapture(e.pointerId);split.classList.add('drag')};
 split.onpointermove=e=>{if(split.hasPointerCapture(e.pointerId))small()?adjust(ratio,100-e.clientY*100/innerHeight):adjust(100-e.clientX*100/innerWidth,height)};
 split.onlostpointercapture=()=>{split.classList.remove('drag');save()};
 split.ondblclick=()=>{adjust(28,45);save()};
 split.onkeydown=e=>{if(!e.key.startsWith('Arrow'))return;e.preventDefault();let d=['ArrowLeft','ArrowUp'].includes(e.key)?2:-2;small()?adjust(ratio,height+d):adjust(ratio+d,height);save()};
 addEventListener('resize',layout);
 /*PLAYER*/
 window.rtOptions=o=>{
    window.rtDirectoryLayout?.(o.Layout||0);paintSite(o.Colors);applyLayout(o.Layout||0);
    opts=o;adjust(o.Width,o.Height);
    document.body.classList.toggle('rtDim',o.Dim);
    document.body.style.setProperty('--rtColor',o.Color);
    document.body.style.setProperty('--rtFont',o.FontSize+'px');
    if(o.Theme===1 || o.Theme===2){
       const dark=o.Theme===2,sw=$('input[aria-label="Dark mode"]');
       if(sw && sw.checked!==dark)sw.click();
       else if(!sw)document.documentElement.classList.toggle('dark',dark);
    }
    sync()
 };
 window.rtMini=on=>{
    if(on&&!mini)prior=player.classList.contains('rtWide');
    mini=on;document.body.classList.toggle('rtMini',on);
    player.classList.toggle('rtWide',on||prior);sync()
 };
 window.rtAudio=()=>{
    const button=$('#quality');if(!button||button.disabled||!$('#ageGate')?.hidden)return;
    if(!$('.qualitybox'))button.click();
    const slider=$('.qualitybox input[type=range]');if(!slider)return;
    if(+slider.value>0){quality=+slider.value;slider.value=0}else slider.value=quality||slider.max;
    for(const name of ['input','change'])slider.dispatchEvent(new Event(name,{bubbles:true}));
    if($('.qualitybox'))button.click();
    sync()
 };
 // Keep every thank under the site's own account controls and click handler.
 let helping=false,roomPath=location.pathname;
 const noted=new Set();
 const tip=document.createElement('section');
 tip.id='rtHelp';tip.hidden=true;
 tip.innerHTML='<b>♥ Thanks</b><span>Hover over a name and choose Thank. Ctrl+Shift+Y focuses the button.</span><button type="button" class="btn small">Done</button>';
 document.body.append(tip);
 style.textContent+=`
 #rtHelp:not([hidden]){position:fixed;left:14px;bottom:60px;z-index:100003;display:flex;align-items:center;gap:10px;max-width:min(425px,95vw);padding:10px 14px;background:var(--card);color:var(--ink);border:1px solid var(--edge);border-radius:8px;box-shadow:0 4px 16px #0004}
 #rtHelp b{color:var(--link);white-space:nowrap}
 body.rtHelping .likebtn[aria-pressed=false]:not([aria-disabled=true]){box-shadow:0 0 0 3px var(--rtColor)!important;font-weight:bold;padding:5px 10px}
 body.rtHelping .likebtn[aria-pressed=true]{opacity:.75}
 body.rtHelping .name.rtNoted::after{content:' ✓';color:var(--good);font-weight:700}
 body.rtHelping :is(.facecard,#menu){z-index:100005!important}
 body.rtHelping #talk .name:hover{text-decoration:underline}
 `;
 const simple=n=>n?.trim().replace(/^@/,'').toLowerCase();
 function showNoted(){
    if(!helping)return;
    for(const button of document.querySelectorAll('.likebtn[aria-label^="Thank "][aria-pressed]')){
       if(!button.getClientRects().length)continue;
       const name=simple(button.getAttribute('aria-label').slice(6));
       if(!name)continue;
       if(button.getAttribute('aria-pressed')==='true')noted.add(name);else noted.delete(name)
    }
    for(const n of document.querySelectorAll('#talk .name,#nowName .name,#barName .name')){
       n.classList.toggle('rtNoted',noted.has(simple(n.textContent)))
    }
 }
 function help(enabled){
    helping=enabled;tip.hidden=!enabled;
    document.body.classList.toggle('rtHelping',enabled);
    if(!enabled){
       noted.clear();document.querySelectorAll('.rtNoted').forEach(n=>n.classList.remove('rtNoted'))
    }else showNoted();
    post({kind:'thanks',active:helping})
 }
 tip.querySelector('button').onclick=()=>help(false);
 window.rtThanks=()=>help(!helping);window.rtSyncThanks=showNoted;
 addEventListener('keydown',e=>{
    if(!helping||!e.ctrlKey||!e.shiftKey||e.code!=='KeyY')return;
    e.preventDefault();
    const buttons=Array.from(document.querySelectorAll('.likebtn[aria-pressed="false"]:not([disabled]):not([aria-disabled="true"])'))
      .filter(el=>el.getClientRects().length);
    if(buttons.length===1)buttons[0].focus({preventScroll:true})
 },true);
 new MutationObserver(changes=>{
    if(!helping)return;
    if(changes.some(c=>c.attributeName==='aria-pressed'||c.addedNodes.length))showNoted()
 }).observe(document.body,{subtree:true,childList:true,attributes:true,attributeFilter:['aria-pressed']});
 function artwork(performer,local=false){
    if((!local&&!opts.Photo)||!performer)return '';
    const el=$('#nowName a.name,#barName a.name');
    if(!el || simple(el.textContent)!==simple(performer))return '';
    const av=el.who?.av;
    if(typeof av!=='string' || !/^\/(media|avatar|avatars|av)\/[\w.\/-]+$/.test(av))return '';
    return av
 }
 window.rtMedia=key=>{
    if(room.hidden||!$('#ageGate')?.hidden||!$('#nowRow'))return;
    if($('#nowRow').hidden)return;
    const el=$('#video'),hold=$('#hold'),big=$('#bigPlay');
    const stopped=big && !big.hidden || navigator.mediaSession?.playbackState==='paused';
    if(key===46 && !stopped && !el?.paused || key===47 && stopped)return;
    if(big&&!big.hidden && key!==47)big.click();
    else if(hold&&!hold.hidden)hold.click();
    else if(key===47 || (key===14 && !el?.paused))el?.pause();
    else el?.play().catch(()=>{})
 };
 function sync(){
    const available=!!room && !room.hidden && !player.hidden && !!player.getClientRects().length;
    if(helping && (!available || mini || location.pathname!==roomPath))help(false);
    roomPath=location.pathname;
    if(helping)showNoted();
    if(!available)player.classList.remove('rtWide');
    const wide=player.classList.contains('rtWide');
    const allowed=available && $('#ageGate')?.hidden===true;
    if(compact && (!allowed||document.querySelector("dialog[open]")))window.rtCompact(false);
    const live=allowed && $('#nowRow')?.hidden===false;
    const link=$('#rooms a.roomlink[aria-current="page"]');
    const selected=allowed && link && link.pathname===location.pathname;
    const channel=selected?link.querySelector('.roomname > b')?.textContent.trim()||'':'';
    const performer=live && selected && !document.querySelector('#nowName.hasexplicit,#barName.hasexplicit')?(link.querySelector('.islive:not(.hasexplicit) span')?.textContent.trim()||document.querySelector('#nowName a.name,#barName a.name')?.textContent.trim()||''):'';
    const names=opts.Favorites?Array.from(document.querySelectorAll('#rooms .roomlink .islive:not(.hasexplicit) span'),x=>x.textContent.trim()).slice(0,150):[];
    let audio=false;try{audio=localStorage.getItem('quality')==='sound'}catch{}
    const data=JSON.stringify({kind:'room',available,wide,live,channel,performer,portrait:artwork(performer),path:selected?location.pathname:'',names,audio});
    if(data!==old){chrome.webview.postMessage(data);old=data}
 }
 window.rtToggle=()=>{if(!compact&&!mini){player.classList.toggle('rtWide');sync()}};
 addEventListener('keydown',e=>{
    if(compact && e.code!=='KeyM')return;
    if(e.ctrlKey && !e.altKey && ['KeyT','KeyM','KeyP','KeyD'].includes(e.code)){
      if(e.target.closest('input,textarea,[contenteditable=true]'))return;
      e.preventDefault();
      if(e.code==='KeyT')window.rtToggle();
      if(e.code==='KeyM')$('#mute')?.click();
      if(e.code==='KeyP'||e.code==='KeyD')post({kind:e.code==='KeyP'?'mini':'dim'});
    }
    if(e.key==='Escape'&&!document.fullscreenElement&&!document.querySelector('dialog[open]')){
       if(helping){help(false);return}
       if(mini)post({kind:'exit'});else{player.classList.remove('rtWide');sync()}
    }
 },true);
 new MutationObserver(sync).observe(document.body,{subtree:true,attributes:true,attributeFilter:['hidden']});
 const rooms=$('#rooms');
 if(rooms)new MutationObserver(sync).observe(rooms,{childList:true,subtree:true,characterData:true,attributes:true,attributeFilter:['aria-current']});
 setInterval(sync,1500);layout();sync();
})();
