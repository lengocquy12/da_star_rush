const $=s=>document.querySelector(s), dlg=$('dialog'), view=$('.canvas'), pic=$('.canvas img');
let visible,selected,zoom=1,x=0,y=0,drag;
const groups=['Tất cả',...new Set(galleryItems.map(i=>i[0]))];
function filter(group){
 visible=galleryItems.filter(i=>group===groups[0]||i[0]===group);
 $('nav').innerHTML=groups.map(g=>'<button class="'+(group===g?'active':'')+'">'+g+'</button>').join('');
 $('#grid').innerHTML=visible.map(([g,t,path,id],i)=>'<button data-i="'+i+'" class="'+(g==='Nhân vật'||id==='logo'?'art':'')+'"><img loading="lazy" src="'+path+'" alt=""><small>'+String(i+1).padStart(2,'0')+'</small>'+t+'</button>').join('');
}
function scale(to){
 zoom=Math.min(6,Math.max(1,to));if(zoom===1)x=y=0;
 const cx=(zoom-1)*view.clientWidth/2,cy=(zoom-1)*view.clientHeight/2;
 x=Math.min(cx,Math.max(-cx,x));y=Math.min(cy,Math.max(-cy,y));
 pic.style.transform='translate('+x+'px,'+y+'px) scale('+zoom+')';$('#fit').textContent=Math.round(zoom*100)+'%';
}
function show(i){
 selected=(i+visible.length)%visible.length;
 const [g,t,path,id]=visible[selected];pic.src=path;pic.alt=t;
 $('.caption span').textContent=(selected+1)+' / '+visible.length+'   ·   '+t;
 $('#demo').hidden=g!=='Màn hình'&&g!=='Duyệt UI';
 $('#demo').href='prototype/index.html#'+(id==='play'?'hud':id);
 $('.tools a').href=path;
 if(!dlg.open)dlg.showModal();scale(1);
}
$('nav').onclick=e=>{if(e.target.tagName==='BUTTON')filter(e.target.textContent)};
$('#grid').onclick=e=>{const b=e.target.closest('button');if(b)show(+b.dataset.i)};
$('.open').onclick=()=>{filter(groups[0]);show(0)};
$('#exit').onclick=()=>dlg.close();
$('.prev').onclick=()=>show(selected-1);$('.next').onclick=()=>show(selected+1);
$('#in').onclick=()=>scale(zoom+.5);$('#out').onclick=()=>scale(zoom-.5);$('#fit').onclick=()=>scale(1);
view.onwheel=e=>{e.preventDefault();scale(zoom-Math.sign(e.deltaY)*.25)};
view.ondblclick=()=>scale(zoom===1?2:1);
view.onpointerdown=e=>{view.setPointerCapture(e.pointerId);drag=[e.clientX-x,e.clientY-y]};
view.onpointermove=e=>{if(drag){x=e.clientX-drag[0];y=e.clientY-drag[1];scale(zoom)}};
view.onlostpointercapture=()=>drag=null;
dlg.onkeydown=e=>{if(e.key==='ArrowLeft')show(selected-1);if(e.key==='ArrowRight')show(selected+1);if(e.key==='+')scale(zoom+.5);if(e.key==='-')scale(zoom-.5)};
filter(groups[0]);
const at=visible.findIndex(i=>(i[3]===location.hash.slice(1)||i[0]==='Duyệt UI'&&'ui-'+i[3]===location.hash.slice(1)));if(at>=0)show(at);

