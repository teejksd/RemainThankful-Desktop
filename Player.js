const layoutSheet=document.createElement("style");
document.head.append(layoutSheet);
function applyLayout(mode){
 const r='html:root body #room:not([hidden]):not(:has(.rtWide))';
 const shared=`
 @media(min-width:981px){
 ${r}{display:grid!important;max-width:none!important;grid-template-rows:auto!important;align-items:start!important}
 ${r}>.stage{grid-area:stage!important;min-width:0}
 ${r}>.talkslot{grid-area:talk!important;min-width:0}
 ${r}>#rooms{grid-area:rooms!important;min-width:0}
 ${r} #talk{grid-template-columns:minmax(0,1fr)!important}
 ${r} #talk .people{display:flex!important;max-height:135px!important}
 ${r} #talk:not(.folded){grid-template-rows:minmax(0,1fr) 135px!important}
 }
 `;
 const styles=['',`
 body{font-family:"Segoe UI",sans-serif!important}
 ${r} :is(.box,.roombox,.player,.stagehead,.roomlink){border-radius:14px!important}
 ${r} .roomlink{padding:10px!important}
 ${r} .roomicon{border-radius:50%!important}
 @media(min-width:981px){
 ${r}{grid-template-areas:"rooms rooms" "stage talk"!important;grid-template-columns:minmax(0,1fr) clamp(320px,30vw,485px)!important;gap:16px!important;padding:16px!important}
 ${r}>#rooms:not([hidden]){position:static!important;display:block!important}
 ${r} .roombox{display:flex!important;align-items:center;max-height:82px!important;overflow-x:auto!important}
 ${r} .roombox ul{display:flex!important;overflow:visible!important;padding:6px!important}
 ${r} .roombox li{flex:0 0 175px!important}
 ${r} .roombox .boxhead{display:none!important}
 ${r} #talk{height:calc(100vh - 190px)!important}
 }`,`
 body{font-family:Consolas,monospace!important}
 ${r} :is(.box,.btn,.roomlink,.player,.roombox,.boxhead){border-radius:0!important;box-shadow:none!important}
 ${r} .boxhead{text-transform:uppercase;letter-spacing:1.4px}
 ${r} .roomlink{padding:4px!important;border-bottom:1px solid var(--edge)!important}
 @media(min-width:981px){
 ${r}{grid-template-areas:"talk stage rooms"!important;grid-template-columns:clamp(280px,25vw,420px) minmax(0,1fr) 185px!important;gap:6px!important;padding:6px!important}
 ${r}>#rooms:not([hidden]){display:block!important}
 }`,`
 body{font-family:Georgia,serif!important;font-size:15px!important}
 ${r} .boxhead{font-size:17px!important;padding:10px!important}
 ${r} .roomlink{padding:12px!important}
 ${r} .player{box-shadow:0 10px 26px #0003!important}
 @media(min-width:981px){
 ${r}{grid-template-areas:"rooms stage" "rooms talk"!important;grid-template-columns:240px minmax(0,1fr)!important;gap:22px!important;padding:22px!important;max-width:1260px!important}
 ${r}>#rooms:not([hidden]){display:block!important}
 ${r}>.talkslot{position:static!important}
 ${r} #talk:not(.folded){height:480px!important;grid-template-rows:1fr!important;grid-template-columns:minmax(0,1fr) 190px!important}
 ${r} #talk .people{display:flex!important;max-height:none!important}
 }`];
 layoutSheet.textContent=mode>0&&styles[mode]?shared+styles[mode]:'';
}

// Runs in the same closure as Theatre.js. Keep native controls in charge of playback.
const customSheet=document.createElement('style');
document.head.append(customSheet);
function paintSite(p){
  if(!p){customSheet.textContent='';return}
  const [base,card,ink,accent,bar,chat,button,muted]=p;
  const contrast=c=>{
    const [r,g,b]=c.slice(1).match(/../g).map(x=>parseInt(x,16)/255).map(x=>x<.04045?x/12.92:((x+.055)/1.055)**2.4);
    return .2126*r+.7152*g+.0722*b>.18?'#101317':'#ffffff'
  };
  const edge='color-mix(in srgb,'+ink+' 23%,'+card+')', soft='color-mix(in srgb,'+base+' 44%,'+card+')';
  const choose='color-mix(in srgb,'+accent+' 22%,'+card+')';
  customSheet.textContent=`
  html:root,html:root body,html:root body #room,html:root body :is(#bar,#talk,.box,.dialog,dialog,.menu,.dropbox,.roombox){
    --ink:${ink}!important;--card:${card}!important;--soft:${soft}!important;--chip:${button}!important;
    --line:${edge}!important;--edge:${edge}!important;--edge2:${edge}!important;--hair:${edge}!important;
    --bar-bg:${bar}!important;--blue:${accent}!important;--link:${accent}!important;--sel:${choose}!important;
    --seledge:${accent}!important;--btn:${button}!important;--btn2:${button}!important;--dim:${muted}!important;
    --dim2:${muted}!important;--head:${soft}!important;--emboss:none!important;
    color-scheme:${contrast(base)==='#ffffff'?'dark':'light'}!important;
  }
  html:root body,html:root body :is(main,#room,.stage,.talkslot,footer){background:${base}!important;color:${ink}!important}
  html:root body #bar,html:root body #player .controls{background:${bar}!important;color:${contrast(bar)}!important;border-color:${edge}!important}
  html:root body #bar :is(.logo,.item:not(.dropbox *),.dropbtn){color:${contrast(bar)}!important;text-shadow:none!important}
  html:root body :is(.roombox,.box,.roomhead,.stagehead,.people,.dropbox,.menu,.facecard,dialog,.qualitybox,.sayform,.linebody,.pad,.talk,.roomlink){
    background:${card}!important;color:${ink}!important;border-color:${edge}!important;text-shadow:none!important}
  html:root body :is(.boxhead,.headkey,.box>h2,.roomsub,.hint,.sys,.about){color:${muted}!important;text-shadow:none!important}
  html:root body :is(.boxhead,.box>h2){background:${soft}!important}
  html:root body #talk :is(.chat,.log,.log p:not(.ann,.sys),.log .msg){background:${chat}!important;color:${ink}!important}
  html:root body :is(textarea,select,input:not([type=range],[type=checkbox],[type=radio])){background:${base}!important;color:${ink}!important;border-color:${edge}!important}
  html:root body :is(.btn,.dropbtn,.mi,.headkey),html:root body #bar .btn{
    background:${button}!important;color:${contrast(button)}!important;border-color:${edge}!important;text-shadow:none!important;box-shadow:none!important}
  html:root body #rooms li .roomlink{background:${card}!important;color:${ink}!important;text-shadow:none!important}
  html:root body #rooms li.on .roomlink,html:root body #rooms li .roomlink:hover,html:root body .mi:hover{
    background:${choose}!important;color:${ink}!important;border-color:${accent}!important;box-shadow:none!important}
  html:root body :is(.btn.blue,.btn.go,.btn:hover,.likebtn.liked),html:root body #bar .btn:hover{background:${accent}!important;color:${contrast(accent)}!important}
  html:root body :is(.log,.people,.roombox) a.name,html:root body footer a{color:${accent}!important}
  html:root body #rooms .islive:not(.hasexplicit) span{color:var(--link)!important}
  html:root body #rooms .roomcount{background:var(--btn)!important;color:${contrast(button)}!important}
  html:root body :focus-visible{outline-color:${accent}!important}
  html:root body *{scrollbar-color:${muted} ${base}}
  `;
}
let compact=false,restoreVideo=false,deckWide=false;
const host=document.createElement('div');
host.id='rtDeck';
document.body.append(host);
const deck=host.attachShadow({mode:'open'});
const control=s=>deck.querySelector(s);
const svg=d=>'<svg viewBox="0 0 24 24" width="20" height="20" fill="currentColor" aria-hidden="true"><path d="'+d+'"/></svg>';
const icons={
  play:svg('M6 3v18l15-9z'),pause:svg('M5 4h5v16H5zM14 4h5v16h-5z'),
  sound:svg('M3 9h4l6-5v16l-6-5H3zM16 7q5 5 0 10l-1.4-1.4q3.6-3.6 0-7.2zM19 4q8 8 0 16l-1.4-1.4q6.6-6.6 0-13.2z'),
  mute:svg('M3 9h4l6-5v16l-6-5H3zM16 8l2.5 2.5L21 8l1.5 1.5L20 12l2.5 2.5L21 16l-2.5-2.5L16 16l-1.5-1.5L17 12l-2.5-2.5z'),
  expand:svg('M3 3h8v2H5v6H3zM13 3h8v8h-2V5h-6zM3 13h2v6h6v2H3zM19 13h2v8h-8v-2h6z')
};
deck.innerHTML=`
<style>
:host{display:none;position:fixed;inset:0;z-index:100010;font:14px "Segoe UI",sans-serif;color:var(--text,#fff);background:var(--bg,#11181c)}
:host(.open){display:grid;align-content:center;padding:12px 18px;box-sizing:border-box}
.row{display:flex;align-items:center;gap:14px}
.art{width:82px;height:82px;display:grid;place-items:center;border-radius:13px;background:linear-gradient(145deg,#395668,#14212d);flex:none;box-shadow:0 5px 13px #0003;overflow:hidden}
.art img{width:90%;height:100%;object-fit:contain}.art img.photo{width:100%;object-fit:cover}
.meta{min-width:0;flex:1}.meta div{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
#title{outline:none;font-size:19px;font-weight:700;letter-spacing:-.4px;margin:4px 0 2px}
#sub{opacity:.75;font-size:13px}
#tag{color:var(--accent,#72ebbf);font-size:10px;letter-spacing:1.6px;font-weight:800}
button{border:0;display:grid;place-items:center;border-radius:100%;width:32px;height:32px;background:none;color:inherit;padding:0;cursor:pointer}
button:hover{background:#8883}button:focus-visible{outline:2px solid currentColor}
#toggle{width:50px;height:50px;background:var(--text,#fff);color:var(--bg,#11181c);flex:none}
#toggle:hover{transform:scale(1.05)}#toggle:disabled{opacity:.35;cursor:default}
#toggle svg{width:26px;height:26px}
.bottom{display:flex;align-items:center;gap:10px;margin-top:12px}
input{margin:0;flex:1;min-width:50px;height:5px;cursor:pointer;accent-color:var(--accent,#72ebbf)}
output{font-size:12px;font-variant-numeric:tabular-nums;opacity:.8;width:34px;text-align:right}
#return{width:auto;padding:0 12px;border-radius:18px;display:flex;gap:6px;background:#8882;font-size:12px;font-weight:600}
#return svg{width:15px}#return:hover{background:#8884}
</style>
<div class="row"><div class="art"><img alt="" src="/logo-bar.png"></div><div class="meta"><div id="tag"></div><div id="title"></div><div id="sub"></div></div>
<button id="toggle" aria-label="Play"></button></div>
<div class="bottom"><button id="sound" aria-label="Mute"></button><input aria-label="Volume" type="range" min="0" max="1" step="0.05"><output></output><button id="return">${icons.expand}Return</button></div>`;
const image=control('img');
image.onerror=()=>{if(image.className){image.className='';image.src='/logo-bar.png'}};
function renderDeck(){
 if(!compact)return;
 const play=control('#toggle'),hold=$('#hold'),big=$('#bigPlay'),volume=$('#vol'),mute=$('#mute');
 const live=!$('#nowRow')?.hidden;
 const paused=big&&!big.hidden||hold?.getAttribute('data-icon')==='play'||navigator.mediaSession?.playbackState==='paused';
 const muted=/unmute/i.test(mute?.title)||/off|mute|silent/.test(mute?.dataset.icon||'')||Number(volume?.value)===0;
 const name=$('#rooms a[aria-current=page] .roomname b')?.textContent.trim()||'Remain Thankful';
 const artist=$('#nowName a.name,#barName a.name')?.textContent.trim();
 const roomImage=$('#rooms a[aria-current=page] img.roomicon');
 const art=(live&&artist?artwork(artist,true):'')||(roomImage?.src?.startsWith(location.origin+'/media/')?roomImage.src:'');
 if(image.dataset.key!==art){image.dataset.key=art;image.className=art?'photo':'';image.src=art||'/logo-bar.png'}
 control('#title').textContent=live?(artist||$('#nowName .acttitle')?.textContent.trim()||name):name;
 control('#sub').textContent=live&&artist?name:live?'Remain Thankful':'Waiting for a live performance';
 control('#tag').textContent=live?(paused?'Ⅱ  PAUSED':'●  LIVE AUDIO'):'○  OFF AIR';
 const colors=opts.Colors;
 host.style.setProperty('--bg',colors?.[0]||'#10171c');host.style.setProperty('--text',colors?.[2]||'#f5f9fb');
 host.style.setProperty('--accent',colors?.[3]||'#75ebba');
 play.disabled=!live;play.innerHTML=paused||!live?icons.play:icons.pause;
 play.setAttribute('aria-label',paused||!live?'Play':'Pause');
 control('#sound').innerHTML=muted?icons.mute:icons.sound;
 control('#sound').setAttribute('aria-label',muted?'Unmute':'Mute');
 const range=control('input');if(!range.matches(':active'))range.value=volume?.value||0;
 control('output').textContent=Math.round(100*range.value)+'%';
}
control('#toggle').onclick=()=>{window.rtMedia(14);setTimeout(renderDeck,100)};
control('#sound').onclick=()=>{$('#mute')?.click();renderDeck()};
control('input').oninput=e=>{
 const v=$('#vol');if(!v)return;v.value=e.target.value;
 v.dispatchEvent(new Event('input',{bubbles:true}));control('output').textContent=Math.round(v.value*100)+'%'
};
control('input').onchange=()=>$('#vol')?.dispatchEvent(new Event('change',{bubbles:true}));
control('#return').onclick=()=>window.rtCompact(false);
window.rtCompact=on=>{
 if(on===compact)return;
 if(on && (mini||document.fullscreenElement||room.hidden||!$('#ageGate')?.hidden||document.querySelector('dialog[open]')))return;
 if(on){
    restoreVideo=localStorage.getItem('quality')!=='sound';
    if(restoreVideo)window.rtAudio();
    if(localStorage.getItem('quality')!=='sound')return;
    if(helping)help(false);
    deckWide=player.classList.contains("rtWide");
    player.classList.remove('rtWide');
 }
 compact=on;host.classList.toggle('open',on);
 if(!on&&restoreVideo&&localStorage.getItem('quality')==='sound'&&$('#ageGate')?.hidden)window.rtAudio();
 if(!on && deckWide && !room.hidden)player.classList.add('rtWide');
 post({kind:'compact',active:on});renderDeck();sync();
 if(on){control('#title').setAttribute('tabindex','-1');control('#title').focus({preventScroll:true})}
};
setInterval(renderDeck,500);
addEventListener('keydown',e=>{
 if(e.ctrlKey&&e.shiftKey&&e.code==='KeyP'){e.preventDefault();e.stopImmediatePropagation();window.rtCompact(!compact);return}
 if(!compact)return;
 if(e.key==='Tab'){
    const els=[...deck.querySelectorAll('button:not([disabled]),input')];
    const index=els.indexOf(deck.activeElement);e.preventDefault();e.stopImmediatePropagation();els[(index+els.length+(e.shiftKey?-1:1))%els.length].focus();return
 }
 if(e.key==='Escape'){e.preventDefault();e.stopImmediatePropagation();window.rtCompact(false)}
 if(e.code==='Space'&&!e.composedPath().some(el=>el instanceof HTMLButtonElement||el instanceof HTMLInputElement)){
    e.preventDefault();e.stopImmediatePropagation();control('#toggle').click()
 }
},true);
