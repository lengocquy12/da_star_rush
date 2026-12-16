'use strict';
const $=s=>document.querySelector(s), game=$('#game'), main=$('main'), modal=$('dialog');
$('#icons').innerHTML=symbols;
function resize(){game.style.transform='translate(-50%,-50%) scale('+Math.min(innerWidth/1920,innerHeight/1080)+')'}
resize(); addEventListener('resize',resize);
const art='../Assets/_Project/Art/', cast=['Nova','Pixie','Bolt'], roles=['Vanguard','Runner','Guardian'];
const powers=[['Nhịp sao','Tiếp sức','Giữ nhịp giao tranh và hồi lá chắn.'],['Lướt mây','Bật nhịp','Đổi hướng nhanh bằng đôi giày năng lượng.'],['Vòm sáng','Tiếp ứng','Che chắn và bảo vệ khu vực cho đội.']];
const names=['GióXanh','MâyHồng','KemCam','MinhChâu','SuMây','ChớpĐỏ','HảiĐăng','BánhGạo','HạtTiêu','Nắng'];
const screens=['loading','login','lobby','select','closet','bag','shop','rooms','wait','hud','score','result','settings'];
const defaults={hero:0,tints:[0,0,0],equipped:0,gems:620,owned:[],reduced:false,sensitivity:45,quality:'Low',volume:65,jump:'Space',fps:'60',server:'Việt Nam 01',pet:true};
let pref={...defaults};try{Object.assign(pref,JSON.parse(localStorage.getItem('rush-v1')))}catch{}
function save(){try{localStorage.setItem('rush-v1',JSON.stringify(pref))}catch{}}
const esc=s=>String(s).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;');
let page='',last='lobby',hero=pref.hero,frame=0,zoom=1,tint=pref.tints[hero],compare=false,item=pref.equipped,team=0,room=0,ready=false,chat='',channel=0,showDefeat=false;
let drill=null, courtState=null;
let tick,loader,toastTimer,clock=276,ammo=18,drag,matchTimer,restore;
let rooms=[['Bay cùng nhau',8,22],['Gió tháng tư',6,25],['Sân tập CLB',7,30,true],['Tân binh vui vẻ',9,36],['Hẹn sau giờ học',10,39]];
let invited=new Set(),cooldown={},stats=[ [16,5,9],[12,7,6],[10,9,8],[7,11,5],[5,11,3],[14,7,5],[11,8,4],[8,10,6],[6,12,2],[4,13,4] ];
const icon=k=>`<svg class="ico" aria-hidden="true"><use href="#${k}"/></svg>`;
const btn=(id,label,cls='',ic='',title='')=>`<button data-do="${id}" class="btn ${cls}" ${title?'title="'+title+'" aria-label="'+title+'"':''}>${ic?icon(ic):''}${label}</button>`;
const mini=(id,k,title)=>btn(id,'','mini',k,title);
const pic=(s,c='',alt='')=>`<img draggable="false" src="${art+s}.png" class="${c}" alt="${alt}">`;
const av=i=>`<span class="avatar ${cast[i%3].toLowerCase()}">${pic('Characters/'+cast[i%3])}</span>`;
const actor=(i=hero,pos=0,hue=0)=>`<div class="actor" style="--frame:${pos};filter:hue-rotate(${hue}deg)">${pic('Characters/'+cast[i],'',cast[i])}</div>`;
const model=()=>`<div class="spin" title="Kéo ngang để xem bốn góc" style="scale:${zoom}">${actor(hero,frame,compare?pref.tints[hero]:tint)}</div>`;
const equip=i=>`<span class="item"><img src="${art}Equipment/Gear.png" alt="${gear[i].name}" style="left:${-100*(i%4)}%;top:${-100*Math.floor(i/4)}%"></span>`;
const bar=(val,col='#54dfff')=>`<div class="bar"><i style="width:${val}%;background:${col}"></i></div>`;
const wallet=()=>`<div class="wallet abs row"><span class="currency">${icon('star')}12.840</span><span class="currency">${icon('gem')}${pref.gems}</span>${mini('news','bell','Thông báo')}${mini('mail','mail','Thư')}${mini('settings','gear','Cài đặt')}</div>`;
const logo=()=>pic('UI/Logo','logo','Star Rush Online');
const header=t=>`<div class="heading abs row">${mini('back','prev','Quay lại')}<h2 class="txt">${t}</h2></div>${logo()}${wallet()}`;
const link=`<a class="btn mini" title="Design Gallery" aria-label="Design Gallery" href="../gallery.html">${icon('album')}</a>`;
function toast(msg){clearTimeout(toastTimer);$('#toast').textContent=msg;toastTimer=setTimeout(()=>$('#toast').textContent='',2400)}
function pop(t,body){if(!modal.open)restore=document.activeElement;modal.innerHTML=`<div class="panel stack"><div class="row spread"><h2>${t}</h2>${mini('close','close','Đóng')}</div>${body}</div>`;if(!modal.open)modal.showModal()}
modal.onclose=()=>restore?.focus();
function go(p){if(!screens.includes(p))return;modal.close();if(location.hash!=='#'+p)location.hash=p;else render()}
function dashboard(){
 const nav=[['lobby','Sảnh','home'],['select','Nhân vật','shirt'],['bag','Kho đồ','box'],['gear','Trang bị','shield'],['shop','Cửa hàng','cart'],['guild','Bang hội','group'],['rank','Xếp hạng','cup']];
 const daily=[['quest','Nhiệm vụ','task'],['day','Điểm danh','calendar'],['event','Sự kiện','flag'],['pass','Battle Pass','pass'],['gift','Quà tặng','gift']];
 return `${logo()}${wallet()}<button data-do="profile" class="player abs glass">${av(hero)}<div class="row spread"><h3>GióXanh</h3><b style="color:#ffd447">Gold II</b></div><div class="row"><small>Lv.18</small><div class="grow">${bar(80)}</div><small>80%</small></div></button>
 <div class="events abs stack">${daily.map(([a,t,i])=>btn(a,t,'',i)).join('')}</div>
 ${model()}${pref.pet?pic('Props/PipSolo','pet abs','Pip'):''}
 <button class="heroTag abs strip row" data-do="closet">${icon('turn')} ${cast[hero].toUpperCase()} &nbsp; / &nbsp; Ngoại hình ${icon('shirt')}</button>
 <button class="banner abs" data-do="event"><small>MÙA 01</small><h2>ĐUA CÙNG<br>MÂY</h2></button>
 <div class="friends panel abs"><h3 class="row spread">${icon('group')} Bạn bè · 3/3 <button data-do="party" title="Tổ đội">${icon('plus')}</button></h3>${names.slice(1,4).map((n,i)=>`<div class="friend row">${av(i+1)}<div class="grow">${n}<br><small>${invited.has(i)?'Đã mời':'Trực tuyến'}</small></div>${btn('invite:'+i,'','',invited.has(i)?'check':'plus','Mời '+n)}</div>`).join('')}</div>
 <div class="play abs stack"><div class="row">${btn('rooms','Phòng đấu','strip','group')}${btn('create','Tạo phòng','strip','plus')}</div><button class="strip" data-do="mode">${icon('map')} Đấu đội 5v5 · Sky Park ${icon('next')}</button>${btn('queue','CHIẾN ĐẤU '+icon('next'),'fight gold')}</div>
 <div class="row abs chat">${link}<button data-do="chat" class="row strip">${icon('chat')}<b>${['Thế giới','Tổ đội','Bang hội'][channel]}</b>${esc(chat||'MâyHồng · Vào 5v5 nhé!')}</button></div>
 <div class="abs navbar row">${nav.map(([a,t,i],j)=>btn(a,t,j?'':'chosen',i)).join('')}</div>`
}
function select(){return header('CHỌN NHÂN VẬT')+`<div class="area stack"><div class="row center choose">${[1,0,2].map(i=>`<button class="champion ${hero===i?'active':''}" data-do="character:${i}">${actor(i,0,pref.tints[i])}<span class="btn ${i===hero?'chosen':''}">${cast[i]} · ${roles[i]}</span></button>`).join('')}</div>
<div class="info glass row spread"><div><h3>Q · ${powers[hero][0]} &nbsp; / &nbsp; E · ${powers[hero][1]}</h3>${powers[hero][2]}</div>${btn('custom','Ngoại hình','','shirt')}${btn('pick','CHỌN','gold','check')}</div></div>`}
const hues=[0,36,-36,90,162,-95];
function closet(){return header('NGOẠI HÌNH')+`<div class="area row"><div class="zoom">${model()}<div class="row center">${btn('turn:-1','‹')}${btn('zoom:-1','−')}${btn('zoom:1','+')}${btn('turn:1','›')}</div></div>
<div class="grow panel stack spread"><div class="row spread"><h2>${cast[hero]} · Bộ thi đấu</h2>${btn('select','Đổi nhân vật')}</div>
<div class="tiles" style="grid-template-columns:repeat(3,1fr)">${hues.map((h,i)=>`<button class="tile ${h===tint?'chosen':''}" data-do="dye:${i}"><span style="height:161px;display:flex">${actor(hero,0,h)}</span>${['Nguyên bản','Ánh chiều','Lam ngọc','Rực rỡ','Nắng hạ','Vườn mây'][i]}</button>`).join('')}</div>
<div class="row">Phối màu ${hues.map((h,i)=>`<button aria-label="Màu ${i+1}" class="tint ${tint===h?'active':''}" data-do="dye:${i}" style="background:hsl(${[222,324,36][hero]+h} 82% 62%)"></button>`).join('')}${btn('pet',pref.pet?'Ẩn Pip':'Hiện Pip','right')}</div>
<div class="row spread">${btn('compare',compare?'Xem bản thử':'So sánh',compare?'chosen':'')}${btn('fashion','Bộ sưu tập','','shirt')}${btn('save','LƯU BỘ','gold','check')}</div></div></div>`}
function tile(g){return `<button data-do="item:${g.id}" class="tile ${item===g.id?'chosen':''}">${equip(g.id)}<small>${g.name}${pref.equipped===g.id?' · Đã chọn':''}</small></button>`}
function bag(){const g=gear[item];return header('KHO ĐỒ')+`<div class="row area"><div class="panel grow stack" style="gap:34px"><div class="row spread"><h2>Trang bị</h2><select id="filter"><option>Tất cả</option><option>Thi đấu</option><option>Hỗ trợ</option></select><input id="search" type="search" placeholder="Tìm vật phẩm"></div><div class="tiles">${gear.map(tile).join('')}</div><div class="row spread">${btn('closet','Tủ trang phục','','shirt')}<small>8 / 8 thiết bị đã mở</small></div></div>
<div class="glass stack spread" style="width:546px;align-items:center;text-align:center"><h2>${g.name}</h2><div class="focusItem">${equip(item)}</div><h3 style="color:#ffd447">Cơ bản · ${g.skin}</h3><p>${g.role}<br>${g.tradeoff}</p><div>${g.capacity} năng lượng &nbsp; · &nbsp; ${g.interval} giây / nhịp</div>${btn('equip',pref.equipped===item?'ĐÃ TRANG BỊ':'TRANG BỊ','gold','shield')}</div></div>`}
const offers=[['Đua cùng mây',360],['Pip mùa hè',120],['Lam băng',160],['Thạch anh',140],['Sao mật',160]];
const product=i=>i===0?pic('Characters/Outfits','poster'):i===1?`<img style="height:190px" src="${art}Props/PipSolo.png" alt="Pip">`:equip([0,3,2][i-2]);
const price=i=>pref.owned.includes(i)?'Đã có':icon('gem')+' '+offers[i][1];
function shop(){return header('CỬA HÀNG')+`<div class="area row"><div class="glass stack shopArt"><small>GÓI TRANG PHỤC · MÙA 01</small><h1>ĐUA CÙNG MÂY</h1><div class="row spread"><h3>${price(0)}</h3>${btn('buy:0','XEM THỬ','gold')}</div></div><div class="panel grow stack"><h2>Bộ sưu tập trên mây</h2><div class="tiles grow" style="grid-template-columns:1fr 1fr">${offers.slice(1).map(([n],j)=>`<button class="tile" data-do="buy:${j+1}">${product(j+1)}<h3>${n}</h3><span class="strip">${price(j+1)}</span></button>`).join('')}</div></div></div>`}
function roomList(){return header('PHÒNG ĐẤU')+`<div class="row area"><div class="panel grow stack" style="gap:23px"><div class="row spread"><h2>Đấu đội 5v5</h2><label class="row"><input type="checkbox" id="openOnly"> Còn chỗ · Công khai</label></div><div class="listrow" style="background:#173774;color:#fff"><span>ID</span><span>Tên phòng</span><span>Bản đồ</span><span>Sĩ số</span>Ping</div>
${rooms.map(([n,num,p,lock],i)=>`<button class="listrow ${room===i?'chosen':''}" data-do="room:${i}"><b>0${i+1}</b><span>${esc(n)}</span><span>Sky Park</span><span>${num}/10</span><span>${p} ms</span>${lock?icon('lock'):''}</button>`).join('')}</div>
<div class="glass stack spread" style="width:556px"><h2>${esc(rooms[room][0])}</h2>${pic('Environments/SkyPark','poster')}<h3>Sky Park · Đấu đội</h3><p>8 phút &nbsp; / &nbsp; 50 điểm &nbsp; / &nbsp; 5v5</p><div class="row spread">${btn('create','Tạo phòng','','plus')}${btn('fast','Vào nhanh','','next')}</div>${btn('enter','VÀO PHÒNG','gold')}</div></div>`}
function waiting(){let list=[...names];if(team)[list[0],list[5]]=[list[5],list[0]];
const side=s=>`<div class="team panel stack spread" style="background:${s?'#ffbcc4':'#beddff'}"><h2>${s?'Đội Đỏ':'Đội Xanh'} · 5/5</h2>${list.slice(s*5,s*5+5).map(n=>`<div class="friend row">${av(n===names[0]?hero:names.indexOf(n))}<span class="grow">${n}</span><small>${n===names[0]&&!ready?'Chờ bạn':'Sẵn sàng'}</small>${n===names[0]&&!ready?'':icon('check')}</div>`).join('')}<div class="row spread">${s?btn('party','Mời bạn','','group'):btn('switch','Đổi đội','','turn')}${s?btn('mode','Bản đồ','','map'):btn('chat','Chat','','chat')}</div></div>`;
return header('PHÒNG CHỜ')+`<div class="area row">${side(0)}<div class="middle grow"><div class="strip" style="text-align:center">${esc(rooms[room][0])} · Sky Park<br><small>Đấu đội 5v5 &nbsp; / &nbsp; 08:00 &nbsp; / &nbsp; Mô phỏng</small></div>${model()}${btn(ready?'hud':'ready',ready?'BẮT ĐẦU':'SẴN SÀNG','gold','next')}</div>${side(1)}</div>`}
const clockText=()=>String(Math.floor(clock/60)).padStart(2,'0')+':'+String(clock%60).padStart(2,'0');
function hud(){
 const p=courtState;
 const jumpKey=pref.jump==='Space'?'Space':pref.jump;
 return `<canvas id="court" width="1536" height="864" aria-label="Sân tập Sky Park. Dùng WASD hoặc phím mũi tên để di chuyển, nhấp vào các ngôi sao."></canvas>
 <div class="score abs row"><b>24</b><b class="timer"><span id="clock">${clockText()}</span><small>MỤC TIÊU 50</small></b><b>19</b></div>
 <div class="radar abs row"><div class="radarMap"><img src="radar.svg" alt="Sky Park"><i id="pin"></i></div>
 <div class="stack"><div class="row">${[1,2,0,1].map((i,j)=>`<div>${av(i)}${bar(94-j*11,'#45d99a')}</div>`).join('')}</div>
 <div class="row drillScore">${icon('star')}<b id="stars">${p.count}</b> sao</div></div></div>
 <div class="abs row practiceNav">${btn('lobby','Về sảnh','strip','home')}${btn('menu','Cách chơi','strip','task')}</div>
 <div class="abs stack feed"><div class="strip"><b>KemCam</b> ${icon('star')} <em>HảiĐăng</em></div><div class="strip"><em>ChớpĐỏ</em> ${icon('star')} <b>SuMây</b></div></div>
 <div class="abs row guide"><strong>WASD</strong> Di chuyển <strong>${jumpKey}</strong> Nhảy <strong>Chuột</strong> Chạm sao</div>
 <svg viewBox="0 0 48 48" class="abs cross"><path d="M24 2v11M24 35v11M2 24h11M35 24h11" stroke="#152b54" stroke-width="8"/><path d="M24 2v11M24 35v11M2 24h11M35 24h11" stroke="white" stroke-width="4"/><circle cx="24" cy="24" r="3" fill="white"/></svg>
 <div class="stats abs row glass">${av(hero)}<div class="grow"><div class="row spread"><h3>${cast[hero].toUpperCase()}</h3>84 / 100</div>${bar(84,'#45d99a')}<div class="row">${icon('shield')}<b id="shieldValue">${p.shield}</b><div class="grow">${bar(2*p.shield)}</div></div></div></div>
 <div class="abilities abs stack"><div class="row">${['Q','E','Ctrl'].map((k,i)=>`<button class="btn dark" data-do="skill:${i}" title="${['Hút sao','Lá chắn','Né tránh'][i]}"><span id="cool${i}">${cooldown[i]||icon(['star','shield','next'][i])}</span><small>${k}</small></button>`).join('')}
 ${btn('jump',icon('prev')+'<small>'+jumpKey+'</small>','dark jumpBtn','','Nhảy')}</div>${bar(81,'#ffd447')}</div>
 <button data-do="recharge" class="abs glass ammo row" title="Nạp năng lượng (R)">${equip(0)}<span><b>Pulse Blaster</b><span class="capacity"><span id="ammo">${ammo}</span> / 24</span><small>R · Nạp năng lượng</small></span></button>
 <div class="abs hudnav row">${btn('score','Tab · Điểm','strip')}${btn('result','Kết quả','strip','next')}</div>`
}
function board(){const final=last==="result";const live=[[8,2,5],[6,3,3],[4,3,4],[4,5,1],[2,6,3],[7,3,1],[4,4,3],[4,5,2],[3,6,1],[1,6,2]];return `<div class="board panel stack spread"><div class="row spread"><h2>ĐẤU ĐỘI &nbsp; / &nbsp; SKY PARK</h2><h3>${final?(showDefeat?'43 – 50 · Tổng kết':'50 – 43 · Tổng kết'):'24 – 19 · '+clockText()}</h3>${mini('hud','close','Về HUD')}</div><table><thead><tr>${['Đội','Vận động viên','Lv.','Hạ gục','Bị hạ','Hỗ trợ','Điểm','Ping'].map(n=>'<th>'+n+'</th>').join('')}</tr></thead><tbody>${names.map((n,i)=>{let j=final&&showDefeat?(i+5)%10:i;let [k,d,a]=(final?stats:live)[j];return `<tr><td>${i<5?'Xanh':'Đỏ'}</td><td>${av(i)} &nbsp; ${n} ${j===0?(final?' · MVP':' · Dẫn đầu'):''}</td><td>${18+i}</td><td>${k}</td><td>${d}</td><td>${a}</td><td>${k*100+a*50}</td><td>${22+i*3} ms</td></tr>`}).join('')}</tbody></table><div class="row spread">${btn('hud','Về HUD','','prev')}${btn('result','Kết quả','gold')}</div></div>`}
function result(){return `<div class="result row spread"><div class="stack" style="align-items:center"><h1>${showDefeat?'THẤT BẠI':'CHIẾN THẮNG'}</h1>${actor(showDefeat?2:0)}<div class="strip">MVP &nbsp; / &nbsp; ${showDefeat?'ChớpĐỏ':'GióXanh'}</div></div><div class="stack panel">
<div class="row"><h1 style="font-size:69px">${showDefeat?'43 – 50':'50 – 43'}</h1>${btn('score','Bảng điểm','','cup')}</div><h2>${showDefeat?'14 / 7 / 5':'16 / 5 / 9'} &nbsp; · &nbsp; K / D / A</h2><div class="glass row"><h3>+420 EXP</h3><h3>${icon('star')} +120 Gold</h3></div><p>Hỗ trợ đồng đội &nbsp; 9 / 10</p>${bar(90,'#45d99a')}<p>Battle Pass · Bậc 07 &nbsp; 640 / 1.000</p>${bar(64,'#ffd447')}<small>Mô phỏng phần thưởng &nbsp; · &nbsp; <button data-do="flip"><u>Đổi kết quả</u></button></small><div class="row">${btn('lobby','Về sảnh','','home')}${btn('again','CHƠI TIẾP','gold','next')}</div></div></div>`}
function welcome(){return logo()+(page==='loading'?`<div class="loading abs glass stack"><h2>Đang tải Sky Park…</h2>${bar(100)}<div class="row spread">Mẹo · Đệm xanh đưa bạn lên cầu cao.${btn('login','Tiếp tục','','next')}</div></div>`:`<div class="login abs glass stack"><div class="row spread"><h3>Star Rush League</h3>${mini('settings','gear','Cài đặt')}</div><select id="server"><option>Việt Nam 01</option><option>Việt Nam 02</option></select>${btn('signin','ĐĂNG NHẬP','gold')}<div class="row spread"><small>Bản duyệt ngoại tuyến</small>${btn('signup','Đăng ký')}</div></div>`)}
function settings(){
const line=(t,c)=>`<label>${t}${c}</label>`,sel=(id,a)=>`<select id="${id}">${a.map(s=>'<option '+(pref[id]===s?'selected':'')+'>'+s+'</option>').join('')}</select>`;
return header('CÀI ĐẶT')+`<div class="area stack"><div class="row grow"><div class="panel stack grow fields"><h2>Hình ảnh & âm thanh</h2>${line('Chất lượng',sel('quality',['Low','Medium','High']))}${line('Độ phân giải',sel('res',['1920 × 1080','1366 × 768','1600 × 900','2560 × 1440','1280 × 720']))}${line('Giới hạn FPS',sel('fps',['30','60','120']))}${line('Đồng bộ dọc','<input id="vsync" type="checkbox" '+(pref.vsync?'checked':'')+'>')}${line('Âm lượng','<input id="volume" type="range" value="'+pref.volume+'">')}</div>
<div class="panel grow stack fields"><h2>Điều khiển & hỗ trợ</h2>${line('Độ nhạy chuột','<input id="sensitivity" type="range" value="'+pref.sensitivity+'">')}${line('Phím nhảy',sel('jump',['Space','F','C']))}${line('Giảm chuyển động','<input type="checkbox" id="reduced" '+(pref.reduced?'checked':'')+'>')}${line('Ngôn ngữ',sel('lang',['Tiếng Việt']))}${line('Thống kê mạng','<span>22 ms · 0% mất gói</span>')}</div></div>
<div class="row spread glass"><small>Lưu cục bộ · Mô phỏng thông số PC và mạng. Giảm chuyển động áp dụng ngay khi lưu.</small>${btn('login','Đăng xuất')}${btn('apply','LƯU CÀI ĐẶT','gold')}</div></div>`}
function draw(){
 drill?.destroy();drill=null;
 document.body.classList.toggle('inDrill',page==='hud');
 $('#pad').hidden=page!=='hud';
 game.classList.toggle('still',!!pref.reduced);
main.className=page==='lobby'?'lobby':['score','hud'].includes(page)?'hud':['login','loading'].includes(page)?'welcome':'sub';
main.innerHTML=({lobby:dashboard,loading:welcome,login:welcome,select,closet,bag,shop,rooms:roomList,wait:waiting,hud,score:board,result,settings})[page]();
if($('#server'))$('#server').value=pref.server;
 if(page==='hud')drill=mountCourt(courtState);
}
function render(){
 modal.close();clearInterval(tick);clearTimeout(loader);clearTimeout(matchTimer);$('#toast').textContent='';
 const id=location.hash.slice(1);last=page;page=screens.includes(id)?id:'lobby';frame=0;zoom=1;compare=false;hero=pref.hero;tint=pref.tints[hero];item=pref.equipped;
 if(page==='hud' && (!courtState||!['hud','score','settings'].includes(last))){
  clock=276;ammo=18;cooldown={};showDefeat=false;courtState=newDrill();
 }
 draw();
 if(page==='loading')loader=setTimeout(()=>go('login'),2300);
 if(page==='hud'){
  tick=setInterval(()=>{if(modal.open||document.hidden)return;if(--clock<=0){go('result');return}$('#clock').textContent=clockText();for(let i of Object.keys(cooldown)){if(cooldown[i]>0)$('#cool'+i).innerHTML=--cooldown[i]||icon(['star','shield','next'][i])}},1000);
 }}
addEventListener('hashchange',render);
function enter(){ready=false;team=0;go('wait')}
function controls(a,s){
 const i=Number(s);
 if(screens.includes(a)){go(a);return}
 switch(a){
 case 'close':modal.close();break;
 case 'back':go(page==='settings'&&['login','hud'].includes(last)?last:page==='wait'?'rooms':'lobby');break;
 case 'turn':frame=(frame+4+i)%4;draw();break;
 case 'zoom':zoom=Math.max(.7,Math.min(1.5,zoom+i*.15));draw();break;
 case 'character':hero=i;draw();break;
 case 'pick':case 'custom':pref.hero=hero;save();go(a==='pick'?'lobby':'closet');break;
 case 'pet':pref.pet=!pref.pet;save();draw();break;
 case 'dye':compare=false;tint=hues[i];draw();break;
 case 'compare':compare=!compare;draw();break;
 case 'save':pref.tints[hero]=tint;save();go('lobby');break;
 case 'fashion':pop('Đua cùng mây',pic('Characters/Outfits','poster')+btn('shop','Cửa hàng','gold'));break;
 case 'item':{let query=$('#search').value,filter=$('#filter').selectedIndex;item=i;draw();$('#filter').selectedIndex=filter;$('#search').value=query;filterGear();break}
 case 'equip':pref.equipped=item;save();draw();toast('Đã chọn '+gear[item].name);break;
 case 'buy':pop(offers[i][0],product(i)+`<p>Chỉ thay đổi diện mạo · ${price(i)}</p><small>Giao dịch mô phỏng, chỉ sử dụng Gem thử nghiệm.</small>`+(pref.owned.includes(i)?btn('close','Đóng'):btn('confirm:'+i,'XÁC NHẬN','gold')));break;
 case 'confirm':if(pref.owned.includes(i))return;if(pref.gems<offers[i][1]){pop('Không đủ Star Gem','Số dư thử nghiệm còn '+pref.gems);return}pref.gems-=offers[i][1];pref.owned.push(i);save();modal.close();draw();toast('Đã thêm vào bộ sưu tập thử nghiệm');break;
 case 'invite':if(invited.has(i))invited.delete(i);else invited.add(i);draw();break;
 case 'party':pop('Tổ đội · Mô phỏng',names.slice(1,4).map((n,j)=>`<button class="row line" data-do="add:${j}">${av(j+1)} ${n} <span class="right">${invited.has(j)?'Đã mời':'Mời vào đội'}</span></button>`).join(''));break;
 case 'add':controls('invite',s);controls('party');break;
 case 'chat':pop('Trò chuyện · Chỉ trên máy này',`<select id="channel"><option>Thế giới</option><option>Tổ đội</option><option>Bang hội</option></select><p>${esc(chat||'MâyHồng · Vào 5v5 nhé!')}</p><input id="message" maxlength="28" placeholder="Nhập tin nhắn thử">${btn('send','Gửi','gold')}`);$('#channel').selectedIndex=channel;$('#message').focus();break;
 case 'send':chat=$('#message').value.trim();channel=$('#channel').selectedIndex;modal.close();draw();toast('Tin nhắn chỉ lưu trong phiên duyệt');break;
 case 'mode':pop('Chọn chế độ',pic('Environments/SkyPark','poster')+'<h3>Sky Park · Đấu đội 5v5</h3><p>8 phút · 50 điểm · Hồi sinh sau 3 giây</p><small>Các chế độ khác đang ở giai đoạn thiết kế.</small>'+btn('close','Đã chọn','gold'));break;
 case 'queue':pop('Đang tìm trận…','Đấu đội 5v5 · Sky Park · Mô phỏng'+btn('close','Hủy tìm trận'));matchTimer=setTimeout(()=>{if(modal.open&&page==='lobby'){room=0;enter()}},1800);modal.onclose=()=>{clearTimeout(matchTimer);restore?.focus()};break;
 case 'room':{let f=$('#openOnly').checked;room=i;draw();$('#openOnly').checked=f;filterRooms();break}
 case 'create':pop('Tạo phòng',`<input id="roomName" maxlength="22" placeholder="Tên phòng" value="Cùng bay nào"><p>Sky Park · Đấu đội · Công khai</p>${btn('newroom','TẠO PHÒNG','gold')}`);break;
 case 'newroom':rooms[0]=[$('#roomName').value.trim()||'Cùng bay nào',1,22];room=0;enter();break;
 case 'fast':room=rooms.findIndex(r=>r[1]<10&&!r[3]);if(room>=0)enter();else{room=0;toast('Chưa có phòng trống')}break;
 case 'enter':if(rooms[room][1]===10)toast('Phòng đã đầy');else if(rooms[room][3])pop('Phòng riêng','Mật khẩu mẫu 1234<input id="code" maxlength="4">'+btn('unlock','Vào phòng','gold'));else enter();break;
 case 'unlock':if($('#code').value==='1234')enter();else $('#code').value='', $('#code').placeholder='Sai mã. Dùng 1234';break;
 case 'switch':team=1-team;ready=false;draw();break;
 case 'ready':ready=true;draw();break;
 case 'jump':drill?.jump();break;
 case 'recharge':if(drill){$('#ammo').textContent=ammo=24;toast('Năng lượng đã đầy')}break;
 case 'skill':if(drill&&!cooldown[i]){cooldown[i]=[14,10,4][i];$('#cool'+i).textContent=cooldown[i];drill.skill(i)}break;
 case 'flip':showDefeat=!showDefeat;draw();break;
 case 'again':enter();break;
 case 'apply':for(let key of ['quality','res','fps','vsync','volume','jump','sensitivity','reduced','lang']){const el=$('#'+key);pref[key]=el.type==='checkbox'?el.checked:el.value}save();draw();toast('Đã lưu trên máy này');break;
 case 'signin':pref.server=$('#server').value;save();go('lobby');break;
 case 'menu':pop('Sky Park · Sân tập HUD',`<p>Nhấp vào sao vàng hoặc chạy qua sao để thu thập. Số sao của bạn nằm cạnh bản đồ.</p>
 <div class="helpKeys"><p><b>WASD / mũi tên</b> Di chuyển</p><p><b>Giữ Shift</b> Chạy nhanh</p><p><b>${pref.jump}</b> Nhảy</p><p><b>Ctrl</b> Né theo hướng đi</p><p><b>Q / E</b> Hút sao / lá chắn</p><p><b>R</b> Nạp năng lượng</p></div>
 <small>Đang thử giao diện 2D. Đồng đội, điểm trận và phần thưởng là dữ liệu mẫu. Bản Windows có camera 3D.</small>
 <div class="row spread">${btn('lobby','Về sảnh','','home')+btn('settings','Cài đặt')+btn('close','Tiếp tục','gold')}</div>`);break;
 default:{let copy={
 quest:['Nhiệm vụ hôm nay','Hỗ trợ 10 lần · 9 / 10'+bar(90)+'Tham gia 3 trận · 2 / 3'+bar(67)],
 day:['Điểm danh','Ngày 4 / 7 · +60 Gold thử nghiệm'+bar(57)],
 event:['Đua cùng mây',pic('UI/KeyVisual','poster')+'Vượt qua Sky Park cùng tổ đội để nhận huy hiệu mùa 01.'+btn('shop','Xem bộ sưu tập','gold')],
 pass:['Battle Pass','Bậc 07 · 640 / 1.000'+bar(64)+'Bậc kế tiếp · Biểu cảm Chạm mây'],
 gift:['Hộp quà',pic('Props/PipSolo','poster')+'Pip chào bạn đến giải đấu.'],
 profile:['GióXanh · Lv.18','Gold II · 42 trận · 23 thắng'+bar(80)+'EXP 7.200 / 9.000'+btn('loading','Mở màn tải')+btn('login','Đăng xuất')],
 guild:['Bang hội · Cánh Mây','12 / 30 thành viên · Lịch tập 20h thứ Sáu'+btn('chat','Mở chat')],
 rank:['Xếp hạng',names.slice(0,5).map((n,j)=>`<div class="row line">${j+1} ${av(j)} ${n}<span class="right">${1420-j*12} điểm</span></div>`).join('')],
 news:['Thông báo','Giải Mùa 01 đã mở tại Sky Park.'+btn('event','Xem sự kiện')],
 mail:['Hộp thư','Chào mừng bạn gia nhập Star Rush League.'+btn('gift','Xem quà')],
 gear:['Bộ trang bị',equip(pref.equipped)+gear[pref.equipped].name+' · Ô chính'+btn('bag','Đổi trang bị','gold')],
 signup:['Đăng ký','Bản duyệt ngoại tuyến không thu thập thông tin cá nhân.'+btn('signin','Dùng hồ sơ mẫu','gold')]
 }[a];if(copy)pop(...copy)}
 }}
function filterGear(){let q=$('#search').value.toLowerCase(),f=$('#filter').selectedIndex;$('.tiles').innerHTML=gear.filter(g=>g.name.toLowerCase().includes(q)&&(!f||(f===1?g.id<6:g.id>=6))).map(tile).join('')||'Không có vật phẩm phù hợp.'}
function filterRooms(){document.querySelectorAll('button.listrow').forEach((b,i)=>b.style.display=$('#openOnly').checked&&(rooms[i][3]||rooms[i][1]>=10)?'none':'grid')}
document.oninput=e=>{if(['filter','search'].includes(e.target.id))filterGear();if(e.target.id==='openOnly')filterRooms()};
document.onclick=e=>{const b=e.target.closest('[data-do]');if(b)controls(...b.dataset.do.split(':'))};
main.onpointerdown=e=>{if(!e.target.closest('.spin'))return;main.setPointerCapture(e.pointerId);drag=e.clientX};
main.onpointermove=e=>{if(drag==null)return;if(Math.abs(e.clientX-drag)>46){frame=(frame+(e.clientX>drag?1:3))%4;drag=e.clientX;$('.spin .actor').style.setProperty('--frame',frame)}};
main.onlostpointercapture=()=>drag=null;
document.onkeydown=e=>{
 if(modal.open){if(e.key==='Enter'&&e.target.id==='message')controls('send');return}
 if(e.target.matches('input,select'))return;
 if(e.key==='Escape')controls(page==='hud'?'menu':page==='lobby'?'settings':page==='score'?'hud':'back');
 if(e.key==='Enter'&&page==='lobby'&&e.target===document.body)controls('chat');
 if(page==='hud'||page==='score'){
 if(e.key==='Tab'){e.preventDefault();if(!e.repeat)go(page==='hud'?'score':'hud')}
 if(page==='hud' && !e.repeat){
  const i=['KeyQ','KeyE','ControlLeft','ControlRight'].indexOf(e.code);
  if(i>=0)controls('skill',Math.min(2,i));
  if(e.code==='KeyR'&&!e.ctrlKey&&!e.metaKey)controls('recharge');
 }}
};
render();


