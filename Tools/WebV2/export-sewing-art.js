// Bake PNG/animation sprite sheets and audio from the current v2 renderer, without modifying v2.
// node Tools/WebV2/export-sewing-art.js
const fs = require('fs'), path = require('path'), os = require('os'), { spawn } = require('child_process'), crypto = require('crypto');
const root = path.resolve(__dirname, '../..'), source = path.join(root, 'Prototype/web-v2');
// Một lần bake chỉ dùng một snapshot, kể cả khi bản web đang được sửa ở chat khác.
const scripts = Object.fromEntries(['core.js', 'levels.js', 'startgen.js', 'game.js'].map(name => [name, fs.readFileSync(path.join(source, name))]));
const out = path.join(root, 'Assets/Art/Sprites/SewingWebV2');
const audioOut = path.join(root, 'Assets/Audio/Sfx/SewingWebV2');
fs.mkdirSync(out, {recursive:true}); fs.mkdirSync(audioOut, {recursive:true});
const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'graphnode-sewing-'));
const chrome = spawn('C:/Program Files/Google/Chrome/Application/chrome.exe', ['--headless=new','--remote-debugging-port=9334','--user-data-dir='+profile,'--window-size=390,844','--force-device-scale-factor=2','about:blank'], {windowsHide:true,stdio:'ignore'});
const delay = n => new Promise(r=>setTimeout(r,n));
const hook = String.raw`
  window.GNSewingBake = {
    setup: function(pi) { S.pi=pi; clock=10; startReward(); R.phase='done'; R.reveal=1; R.pieces.forEach(function(p){p.placed=true;}); },
    canvas: function(draw) {
      var old=ctx,c=document.createElement('canvas');c.width=780;c.height=1688;
      ctx=c.getContext('2d',{willReadFrequently:true});ctx.scale(2,2);draw();ctx=old;return c;
    },
    product: function(pi, prefix, progress, maskOnly) {
      this.setup(pi); var dec=DECOR[product().id]||[];
      return this.canvas(function(){
        function decorations(filter){dec.forEach(function(d,i){if(i>=prefix||!filter(d))return;d.draw(d.at(),i===prefix-1?progress:1);});}
        backToFront().forEach(function(li){var tf=placeOf(li);
          if(maskOnly){outlinePath(LV[li].outline,tf.ox,tf.oy,tf.s);ctx.fillStyle='#FFFFFF';ctx.fill();return;}
          decorations(function(d){return d.before===li;});
          drawPiece(li,tf.ox,tf.oy,tf.s,1,false,1,1,function(){decorations(function(d){return d.clipTo===li;});});
          decorations(function(d){return d.after===li;});
        });
        if(!maskOnly)decorations(function(d){return d.before==null&&d.clipTo==null&&d.after==null;});
      });
    },
    background:function(pi){ this.setup(pi);var draw=drawPiece;drawPiece=function(){};
      var c=this.canvas(function(){ctx.beginPath();ctx.arc(195,395,168,0,7);ctx.clip();drawRewardScene();});drawPiece=draw;return c; },
    plate:function(){this.setup(0);R.phase='press';R.t=.2;return this.canvas(function(){var fill=ctx.fill,count=0;ctx.fill=function(){if(count++>0)fill.apply(ctx,arguments);};drawPressPlate();ctx.fill=fill;});},
    ring:function(){this.setup(0);R.ringT=9;return this.canvas(function(){drawPressRing();});},
    crop:function(c){var g=c.getContext('2d'),p=g.getImageData(0,0,c.width,c.height).data;
      var x0=c.width,y0=c.height,x1=0,y1=0;
      for(var y=0;y<c.height;y++)for(var x=0;x<c.width;x++)if(p[(y*c.width+x)*4+3]>0){x0=Math.min(x0,x);y0=Math.min(y0,y);x1=Math.max(x1,x);y1=Math.max(y1,y);}
      if(x1<x0||y1<y0)return {rect:[0,0,1,1],png:null};
      x0=Math.max(0,x0-2);y0=Math.max(0,y0-2);x1=Math.min(c.width-1,x1+2);y1=Math.min(c.height-1,y1+2);
      var t=document.createElement('canvas');t.width=x1-x0+1;t.height=y1-y0+1;t.getContext('2d').drawImage(c,-x0,-y0);
      return {rect:[x0/2,y0/2,t.width/2,t.height/2],png:t.toDataURL('image/png').split(',')[1]};
    },
    delta:function(before,after){
      var a=before.getContext('2d').getImageData(0,0,780,1688).data,b=after.getContext('2d').getImageData(0,0,780,1688),d=b.data;
      for(var i=0;i<a.length;i+=4){var same=true;for(var k=0;k<4;k++)if(a[i+k]!==d[i+k])same=false;
        if(same){d[i]=d[i+1]=d[i+2]=d[i+3]=0;continue;}
        var a0=a[i+3]/255,a1=d[i+3]/255,alpha=a0<.999?(a1-a0)/(1-a0):0;
        if(a0>=.999)for(var k=0;k<3;k++){var p=a[i+k]/255,q=d[i+k]/255;alpha=Math.max(alpha,q>=p?(q-p)/Math.max(1e-6,1-p):(p-q)/Math.max(1e-6,p));}
        if(alpha<1/255||alpha>1)alpha=1;
        for(var k=0;k<3;k++)d[i+k]=Math.round(Math.max(0,Math.min(1,(d[i+k]/255*a1-a[i+k]/255*a0*(1-alpha))/alpha))*255);
        d[i+3]=Math.round(alpha*255);
      }
      var c=document.createElement('canvas');c.width=780;c.height=1688;c.getContext('2d').putImageData(b,0,0);return c;
    },
    bake:function(pi){
      this.setup(pi);var p=product(),dec=DECOR[p.id]||[],result={id:p.id,top:R.top,bottom:R.base[1],decor:[]};
      result.base=this.crop(this.product(pi,0,1,false));result.mask=this.crop(this.product(pi,0,1,true));
      result.background=this.crop(this.background(pi));result.reference=this.crop(this.product(pi,dec.length,1,false));
      for(var j=0;j<dec.length;j++){
        var before=this.product(pi,j,1,false),frames=[],bounds=[780,1688,0,0];
        for(var f=0;f<10;f++){
          var t=(f+1)/10,k=easeBack(t),frame=this.delta(before,this.product(pi,j+1,k,false));frames.push(frame);
          var crop=this.crop(frame);if(crop.png){bounds[0]=Math.min(bounds[0],crop.rect[0]*2);bounds[1]=Math.min(bounds[1],crop.rect[1]*2);bounds[2]=Math.max(bounds[2],(crop.rect[0]+crop.rect[2])*2);bounds[3]=Math.max(bounds[3],(crop.rect[1]+crop.rect[3])*2);}
        }
        var w=Math.max(1,bounds[2]-bounds[0]),h=Math.max(1,bounds[3]-bounds[1]);
        var sheet=document.createElement('canvas');sheet.width=w*4;sheet.height=h*3;var sg=sheet.getContext('2d');
        frames.forEach(function(fr,i){sg.drawImage(fr,bounds[0],bounds[1],w,h,(i%4)*w,Math.floor(i/4)*h,w,h);});
        result.decor.push({at:dec[j].at(),global:dec[j].before==null&&dec[j].clipTo==null&&dec[j].after==null,rect:[bounds[0]/2,bounds[1]/2,w/2,h/2],frames:10,columns:4,png:sheet.toDataURL('image/png').split(',')[1]});
      }
      return result;
    },
    audio:async function(kind){AC=new OfflineAudioContext(1,96000,48000);soundOn=true;master=AC.createGain();master.gain.value=1;
      var comp=AC.createDynamicsCompressor();comp.threshold.value=-22;comp.knee.value=30;comp.ratio.value=4;comp.attack.value=.003;comp.release.value=.18;master.connect(comp);comp.connect(AC.destination);
      if(kind==='press_down'){noise(.18,.03,1400,'bandpass');noise(.12,.02,2600,'bandpass',.06);}
      if(kind==='press_hit'){pop(92,.16,0,.4);noise(.18,.07,450,'lowpass');}
      if(kind==='press_steam')noise(.3,.03,4200,'highpass');
      if(kind==='press_reveal')chord([0,2,4,7,9,12],.06,.06);
      if(kind==='product_done')chord([0,4,7,12,16],.07,.09);
      var rendered=await AC.startRendering(),samples=rendered.getChannelData(0),buf=new ArrayBuffer(44+samples.length*2),v=new DataView(buf);
      function str(o,s){for(var i=0;i<s.length;i++)v.setUint8(o+i,s.charCodeAt(i));}str(0,'RIFF');v.setUint32(4,36+samples.length*2,true);str(8,'WAVE');str(12,'fmt ');v.setUint32(16,16,true);v.setUint16(20,1,true);v.setUint16(22,1,true);v.setUint32(24,48000,true);v.setUint32(28,96000,true);v.setUint16(32,2,true);v.setUint16(34,16,true);str(36,'data');v.setUint32(40,samples.length*2,true);
      for(var i=0;i<samples.length;i++)v.setInt16(44+i*2,Math.max(-1,Math.min(1,samples[i]))*32767,true);
      var bytes=new Uint8Array(buf),s='';for(var i=0;i<bytes.length;i+=8192)s+=String.fromCharCode.apply(null,bytes.subarray(i,i+8192));AC=null;return btoa(s);
    }
  };
`;
(async()=>{
  let ws;
  try {
    let targets;
    for(let i=0;i<60;i++){try{targets=await(await fetch('http://127.0.0.1:9334/json')).json();break;}catch{await delay(100);}}
    if(!targets)throw Error('Headless Chrome did not start');
    ws=new WebSocket(targets.find(t=>t.type==='page').webSocketDebuggerUrl);await new Promise(r=>ws.addEventListener('open',r));
    let id=0;const pending=new Map();ws.addEventListener('message',m=>{const d=JSON.parse(m.data);if(pending.has(d.id)){pending.get(d.id)(d);pending.delete(d.id);}});
    const send=(method,params={})=>new Promise(r=>{const i=++id;pending.set(i,r);ws.send(JSON.stringify({id:i,method,params}));});
    const evaluate=async expression=>{const d=await send('Runtime.evaluate',{expression,awaitPromise:true,returnByValue:true});if(d.result?.exceptionDetails)throw Error(JSON.stringify(d.result.exceptionDetails).slice(0,1200));return d.result.result.value;};
    await send('Page.enable');await send('Page.navigate',{url:'data:text/html,<html><body style="margin:0"><div id="stage" style="width:390px;height:844px"><canvas id="game"></canvas></div></body></html>'});await delay(200);
    await evaluate('window.requestAnimationFrame=function(){return 0;};');
    for(const name of ['core.js','levels.js','startgen.js','game.js']){
      let js=scripts[name].toString('utf8');if(name==='game.js')js=js.replace('  loadProduct(0);',hook+'\n  loadProduct(0);');await evaluate(js);
    }
    const products=[],count=await evaluate('PRODUCTS.length');
    const save=(name,data)=>{fs.writeFileSync(path.join(out,name+'.png'),Buffer.from(data.png,'base64'));delete data.png;return {name,...data};};
    // chỉ bake sản phẩm web-v2 còn trong thứ tự chương 1.0 (Tools/ProductsV1/chapters.js); sản phẩm đã thay bị bỏ qua
    const {CHAPTERS}=require(path.join(root,'Tools/ProductsV1/chapters.js'));
    const shipped=new Set(CHAPTERS.filter(c=>c.source==='Prototype/web-v2').map(c=>c.id));
    for(let i=0;i<count;i++){
      if(!shipped.has(await evaluate(`PRODUCTS[${i}].id`)))continue;
      const result=await evaluate(`GNSewingBake.bake(${i})`);
      for(const key of ['base','mask','background','reference'])result[key]=save(result.id+'_'+key,result[key]);
      result.decor=result.decor.map((d,j)=>save(result.id+'_decor_'+j,d));products.push(result);console.log('baked '+result.id+': '+result.decor.length+' animated decor layers');
    }
    const shared={};for(const key of ['plate','ring'])shared[key]=save('press_'+key,await evaluate(`GNSewingBake.crop(GNSewingBake.${key}())`));
    for(const kind of ['press_down','press_hit','press_steam','press_reveal','product_done'])fs.writeFileSync(path.join(audioOut,kind+'.wav'),Buffer.from(await evaluate(`GNSewingBake.audio('${kind}')`),'base64'));
    const hashes=Object.fromEntries(Object.entries(scripts).map(([name,code])=>[name,crypto.createHash('sha256').update(code).digest('hex')]));
    fs.writeFileSync(path.join(out,'manifest.json'),JSON.stringify({source:'Prototype/web-v2',gameHash:hashes['game.js'],hashes,scale:2,shared,products},null,2)+'\n');
    if(Object.keys(scripts).some(name=>!scripts[name].equals(fs.readFileSync(path.join(source,name)))))console.warn('web-v2 changed during bake; manifest hashes identify the exact snapshot used.');
    console.log('Wrote sewing assets and five audio cues. Source web-v2 was read only.');
  } finally {if(ws)ws.close();chrome.kill();}
})().catch(e=>{console.error(e);process.exitCode=1;});
