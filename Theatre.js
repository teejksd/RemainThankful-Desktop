(() => {
 if(location.origin!=='https://remainthankful.com')return;
 const style=document.createElement('style');
 style.textContent=`
 body:has(#room:not([hidden]) #player.rtWide){overflow:hidden!important}
 #room:has(#player.rtWide){--rtChat:clamp(300px,28vw,440px)}
 #room:has(#player.rtWide)>.talkslot {
 position:fixed!important;inset:0 0 0 auto!important;width:var(--rtChat)!important;
 display:block!important;height:100%!important;z-index:99999!important;background:var(--card);border-left:1px solid var(--edge)}
 #room:has(#player.rtWide) #talk{display:flex!important;height:100%!important;min-height:0!important}
 #room:has(#player.rtWide) #talk .chat{display:flex!important;flex-direction:column;flex:1 1 0!important;min-width:0;height:100%!important;max-height:none!important;border:0;border-radius:0}
 #room:has(#player.rtWide) #talk :is(.people,.headkey.back){display:none!important}
 #room:has(#player.rtWide) #player.rtWide:not(:fullscreen){width:calc(100% - var(--rtChat))!important;right:auto!important}
 @media(max-width:720px){
 #room:has(#player.rtWide)>.talkslot{inset:auto 0 0!important;width:100%!important;height:45%!important}
 #room:has(#player.rtWide) #player.rtWide:not(:fullscreen){width:100%!important;height:55%!important}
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
 function sync(){
 const room=document.querySelector('#room');
 const available=!!room && !room.hidden && !player.hidden && !!player.getClientRects().length;
 if(!available)player.classList.remove('rtWide');
 const wide=player.classList.contains('rtWide');
 const live=available && document.querySelector('#nowRow')?.hidden===false && document.querySelector('#ageGate')?.hidden===true;
 const link=document.querySelector('#rooms a.roomlink[aria-current="page"]');
 const channel=available && link && link.pathname===location.pathname && document.querySelector('#ageGate')?.hidden
 ? link.querySelector('.roomname > b')?.textContent.trim() || '' : '';
 const value=(available?'1':'0')+(wide?'1':'0')+(live?'1':'0')+channel;
 if(value!==sync.previous){chrome.webview.postMessage(value);sync.previous=value;}
 }
 window.rtToggle=()=>{player.classList.toggle('rtWide');sync()};
 addEventListener('keydown',e=>{
 if(e.ctrlKey && e.code==='KeyT'){e.preventDefault();window.rtToggle()}
 if(e.key==='Escape'&&!document.fullscreenElement&&!document.querySelector('dialog[open]')){player.classList.remove('rtWide');sync()}
 },true);
 new MutationObserver(sync).observe(document.body,{subtree:true,attributes:true,attributeFilter:['hidden']});
 const rooms=document.querySelector('#rooms');
 if(rooms)new MutationObserver(sync).observe(rooms,{childList:true,subtree:true,characterData:true,attributes:true,attributeFilter:['aria-current']});
 setInterval(sync,1500);
 sync();
})();
