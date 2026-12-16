'use strict';
// A perspective UI test on a painted court. Distances are local to this preview.
function newDrill(){
 return {x:-1.32,z:.58,y:0,vy:0,phase:0,time:0,count:0,shield:35,guard:0,
   stars:[[-3.15,2.3],[.72,4.2],[2.5,1.1]].map(([x,z])=>({x,z,wait:0}))};
}

function mountCourt(p){
 const canvas=$('#court'), c=canvas.getContext('2d'), pad=$('#pad'), pin=$('#pin'), cross=$('.cross');
 const events=new AbortController(), keys=new Set(), fingers=new Map(), sparks=[];
 const reduce=pref.reduced||matchMedia('(prefers-reduced-motion: reduce)').matches;
 const jumpCode=pref.jump==='Space'?'Space':'Key'+pref.jump;
 const on=(node,name,fn)=>node.addEventListener(name,fn,{signal:events.signal});
 const held=key=>keys.has(key)||Array.from(fingers.values()).includes(key);
 const limit=(n,min,max)=>Math.max(min,Math.min(max,n));
 const image=name=>{const im=new Image();im.src=art+'Characters/'+name+'.png';return im};
 const poses=cast.map(name=>({still:image(name),run:image(name+'Run')}));
 let timer,previous=performance.now(),ax=0,az=1,dash=0,dx=0,dz=1,moving=false;
 c.setTransform(canvas.width/1920,0,0,canvas.height/1080,0,0);
 const keyButton=(code,label,caption)=>'<button class="btn dark" data-hold="'+code+'" aria-label="'+label+'">'+caption+'</button>';
 pad.innerHTML='<div class="padTitle"><div><b>SÂN TẬP HUD</b><h2>Sky Park</h2><p>Chạy qua sao vàng hoặc nhấp vào sao để thu thập.</p></div>'+pic('UI/Logo','','Star Rush Online')+'</div>'+
 '<div class="keys"><div class="padMove">'+
 keyButton('KeyW','Tiến',icon('next'))+keyButton('KeyA','Sang trái',icon('prev'))+keyButton('KeyS','Lùi',icon('next'))+keyButton('KeyD','Sang phải',icon('next'))+
 '</div><p>Giữ mũi tên hoặc WASD để chạy.</p><div class="padActions">'+keyButton('ShiftLeft','Chạy nhanh','Chạy nhanh')+btn('jump','Nhảy','gold')+btn('skill:2','Né','dark')+btn('recharge','Nạp','dark')+'</div></div>';
 function release(){
  keys.clear();fingers.clear();pad.querySelectorAll('.held').forEach(b=>b.classList.remove('held'));
 }
 on(window,'blur',release);
 on(document,'visibilitychange',release);
 on(window,'keydown',e=>{
  if(modal.open||e.metaKey||e.altKey||e.target.closest('input,select,textarea'))return;
  if(!['KeyW','KeyA','KeyS','KeyD','ArrowUp','ArrowDown','ArrowLeft','ArrowRight','ShiftLeft','ShiftRight',jumpCode].includes(e.code))return;
  if(e.ctrlKey&&!['KeyA','KeyD','KeyW','KeyS'].includes(e.code))return;
  e.preventDefault();
  if(e.code===jumpCode&&!e.repeat)jump();
  keys.add(e.code);
 });
 on(window,'keyup',e=>keys.delete(e.code));
 on(pad,'pointerdown',e=>{
  const b=e.target.closest('[data-hold]');
  if(!b||modal.open)return;
  e.preventDefault(); b.setPointerCapture(e.pointerId);
  fingers.set(e.pointerId,b.dataset.hold);b.classList.add('held');
 });
 on(pad,'lostpointercapture',e=>{
  fingers.delete(e.pointerId);
  e.target.closest('[data-hold]')?.classList.remove('held');
 });
 const point=(x,z,y=0)=>{
  const scale=1/(1+.155*z);
  return {u:960+x*218*scale,v:320+(568-y*224)*scale,k:scale};
 };
 const pos=e=>{
  const r=canvas.getBoundingClientRect();
  return [(e.clientX-r.left)*1920/r.width,(e.clientY-r.top)*1080/r.height];
 };
 function aim(u,v){cross.style.left=u+'px';cross.style.top=v+'px'}
 on(canvas,'pointermove',e=>aim(...pos(e)));
 on(canvas,'pointerleave',()=>aim(960,540));
 function starPoint(s,i){return point(s.x,s.z,.54+(reduce?0:.065*Math.sin(p.time*3+i)))}
 function collect(s){
  if(s.wait>0)return;
  const {u,v}=starPoint(s,0);
  sparks.push({u,v,age:0,bonus:true});
  s.wait=2.8;$('#stars').textContent=++p.count;
 }
 on(canvas,'click',e=>{
  if(modal.open)return;
  const [u,v]=pos(e);aim(u,v);
  if(ammo<=0){toast('Nhấn R hoặc bấm ô năng lượng để nạp');return}
  $('#ammo').textContent=--ammo;
  const src=point(p.x,p.z,p.y+1);
  const hit=p.stars.find((s,i)=>{
   const a=starPoint(s,i);return !s.wait&&Math.hypot(a.u-u,a.v-v)<Math.max(60,78*a.k);
  });
  if(hit)collect(hit);
  sparks.push({u,v,age:0,src});
 });
 function jump(){
  if(p.y<.001&&p.vy===0)p.vy=7.1;
 }
 function skill(i){
  if(i===0){
   p.stars.forEach(collect);
   toast('Hút sao · Đã thu các sao trên sân');
  }else if(i===1){
   p.guard=4;p.shield=50;
   $('#shieldValue').textContent='50';$('.stats .row .grow .bar i').style.width='100%';
   toast('Lá chắn · 4 giây');
  }else{
   dash=.18;dx=ax;dz=az;
   if(!moving){dx=p.x<0?1:-1;dz=0}
  }
 }
 function move(dt){
  p.time+=dt;
  const x=Number(held('KeyD')||held('ArrowRight'))-Number(held('KeyA')||held('ArrowLeft'));
  const z=Number(held('KeyW')||held('ArrowUp'))-Number(held('KeyS')||held('ArrowDown'));
  const n=Math.hypot(x,z);
  if(n){ax=x/n;az=z/n}
  const speed=held('ShiftLeft')||held('ShiftRight')?6.6:4.1;
  const boost=Math.min(dash,dt), step=(dt-boost)*speed;
  dash-=boost;
  const prevX=p.x,prevZ=p.z;
  p.z=limit(p.z+(n?az*step:0)+dz*boost*13,0,10);
  const side=Math.min(5.3,3.45*(1+.155*p.z));
  p.x=limit(p.x+(n?ax*step:0)+dx*boost*13,-side,side);
  const travel=Math.hypot(p.x-prevX,p.z-prevZ);
  moving=travel>.0001;
  p.phase+=travel*2.6;
  p.y+=p.vy*dt-11*dt*dt;p.vy-=22*dt;
  if(p.y<=0){p.y=0;p.vy=0}
  if(p.guard>0){
   p.guard=Math.max(0,p.guard-dt);
   if(!p.guard){p.shield=35;$('#shieldValue').textContent='35';$('.stats .row .grow .bar i').style.width='70%'}
  }
  for(const s of p.stars){
   if(s.wait>0){
    s.wait=Math.max(0,s.wait-dt);
    if(!s.wait){s.x=limit(s.x+.65*Math.sin(p.count+s.z),-3.5,3.5);s.z=1.6+((s.z+1.3)%5.8)}
   }else if(Math.hypot(p.x-s.x,p.z-s.z)<.62)collect(s);
  }
  pin.style.left=(50+6.8*p.x)+'%';pin.style.top=(70-p.z*4)+'%';
  for(let i=sparks.length-1;i>=0;i--){sparks[i].age+=dt;if(sparks[i].age>.68)sparks.splice(i,1)}
 }
 function oval(u,v,w,h,color){
  c.beginPath();c.ellipse(u,v,w,h,0,0,Math.PI*2);c.fillStyle=color;c.fill();
 }
 function token(u,v,r){
  c.save();c.translate(u,v);c.lineJoin='round';
  const gradient=c.createLinearGradient(0,-r,0,r);
  gradient.addColorStop(0,'#fffca3');gradient.addColorStop(.5,'#ffd43b');gradient.addColorStop(.9,'#ff9000');
  c.beginPath();
  for(let i=0;i<10;i++){
   const a=i*Math.PI/5,l=i%2?r*.54:r;
   c.lineTo(l*Math.sin(a),-l*Math.cos(a));
  }
  c.closePath();
  c.strokeStyle='#ac5400';c.lineWidth=10;c.stroke();c.strokeStyle='#fff';c.lineWidth=6;c.stroke();
  c.fillStyle=gradient;c.fill();
  c.beginPath();c.moveTo(0,-r*.84);c.lineTo(0,0);c.lineTo(-r*.32,-r*.26);c.fillStyle='#fff7ca';c.fill();
  c.restore();
 }
 function drawStar(s,i){
  const a=starPoint(s,i),foot=point(s.x,s.z);
  oval(foot.u,foot.v,60*a.k,11*a.k,'#b569263d');
  c.save();c.shadowColor='#fff557';c.shadowBlur=18;
  token(a.u,a.v,55*a.k+10);c.restore();
 }
 function drawActor(id,x,z,y,run,phase,self){
  const a=point(x,z,y),ground=point(x,z),h=470*a.k;
  const frames=poses[id];
  const useRun=run&&frames.run.naturalWidth;
  const im=useRun?frames.run:frames.still;
  if(!im.naturalWidth)return;
  const f=useRun?Math.floor(phase)%4:self?3:0;
  const sw=im.naturalWidth/4,sh=im.naturalHeight,w=h*sw/sh;
  oval(ground.u,ground.v,115*a.k,23*a.k,'#19356e35');
  oval(ground.u,ground.v,78*a.k,13*a.k,'#14295b38');
  c.save();if(self&&pref.tints[id])c.filter='hue-rotate('+pref.tints[id]+'deg)';
  c.drawImage(im,f*sw+2,0,sw-4,sh,a.u-w/2,a.v-h,w,h);c.restore();
  if(self&&p.guard>0){
   const g=c.createRadialGradient(a.u,a.v-h/2,h*.29,a.u,a.v-h/2,h*.57);
   g.addColorStop(0,'#64faff13');g.addColorStop(.9,'#48ddff5a');g.addColorStop(1,'#dcffffbb');
   oval(a.u,a.v-h/2,.56*h,.56*h,g);c.lineWidth=5;c.strokeStyle='#bfffff';c.stroke();
  }
  if(!self){
   const tagY=a.v-h-35;
   c.fillStyle='#093777ee';c.beginPath();c.roundRect(a.u-65,tagY-23,130,40,15);c.fill();
   c.textAlign='center';c.font='bold italic 24px "Segoe UI", sans-serif';c.fillStyle='#fff';c.fillText(cast[id],a.u,tagY+5);
   c.fillStyle='#33efff';c.beginPath();c.moveTo(a.u-11,tagY+18);c.lineTo(a.u+11,tagY+18);c.lineTo(a.u,tagY+29);c.fill();
  }
 }
 function drawEffects(){
  for(const f of sparks){
   const t=f.age/.68;
   c.save();c.globalAlpha=1-t;
   if(f.src&&t<.38){
    c.lineCap='round';c.beginPath();c.moveTo(f.src.u,f.src.v);c.lineTo(f.u,f.v);
    c.lineWidth=16;c.strokeStyle='#26cafa';c.stroke();c.lineWidth=7;c.strokeStyle='#ecffff';c.stroke();
   }
   if(f.bonus){
    c.font='italic 900 54px "Segoe UI",sans-serif';c.lineWidth=9;c.strokeStyle='#123174';c.fillStyle='#ffdf3d';
    c.strokeText('+1',f.u-28,f.v-42-t*125);c.fillText('+1',f.u-28,f.v-42-t*125);
   }
   for(let j=0;j<8;j++){
    const angle=Math.PI*j/4,dist=(reduce?25:120)*Math.sqrt(t);
    oval(f.u+dist*Math.cos(angle),f.v+dist*Math.sin(angle)+65*t*t,8,8,j%2?'#fff':'#ffcd36');
   }
   c.restore();
  }
 }
 function loop(now){
  const dt=limit((now-previous)/1000,0,.055);previous=now;
  timer=requestAnimationFrame(loop);
  if(document.hidden||modal.open){release();return}
  move(dt);
  c.clearRect(0,0,1920,1080);
  const order=[
   [7.8,()=>drawActor((hero+1)%3,-5.45,7.8,0,false,0,false)],
   [6.7,()=>drawActor((hero+2)%3,4.4,6.7,0,false,0,false)],
   [p.z,()=>drawActor(hero,p.x,p.z,p.y,moving||p.y>0,p.y>0?2:p.phase,true)]
  ];
  p.stars.forEach((s,i)=>{if(!s.wait)order.push([s.z,()=>drawStar(s,i)])});
  order.sort((a,b)=>b[0]-a[0]).forEach(a=>a[1]());
  drawEffects();
 }
 timer=requestAnimationFrame(loop);
 return {jump,skill,destroy(){cancelAnimationFrame(timer);events.abort();release();pad.replaceChildren()}};
}
