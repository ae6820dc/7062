// Connect only to the local CI instance of the published WPF application.
import { writeFile, mkdir } from 'node:fs/promises';
import { setTimeout as wait } from 'node:timers/promises';
import { once } from 'node:events';
const timeout = setTimeout(() => { console.error('WebView2 capture timeout'); process.exit(1); }, 90000);
let page;
while (!page) {
  await wait(500);
  const tabs = await fetch('http://127.0.0.1:9333/json/list').then(r=>r.json()).catch(()=>[]);
  page = tabs.find(t=>t.url.startsWith('https://nyx.example/2/1/sample1.html'));
}
const ws = new WebSocket(page.webSocketDebuggerUrl);
await once(ws,'open');
let id = 0;
async function call(method, params={}) {
  ws.send(JSON.stringify({id:++id,method,params}));
  for (;;) {
    const [event] = await once(ws,'message');
    const data = JSON.parse(event.data);
    if (data.id !== id) continue;
    if (data.error || data.result.exceptionDetails) throw Error(JSON.stringify(data));
    return data.result;
  }
}
async function run(expression) {
  return (await call('Runtime.evaluate',{expression,returnByValue:true})).result.value;
}
async function until(expression) {
  while (!await run(expression)) await wait(200);
}
const dir = 'screenshots';
await mkdir(dir,{recursive:true});
async function capture(name) {
  await wait(700);
  const {data} = await call('Page.captureScreenshot',{format:'png',fromSurface:true});
  const png = Buffer.from(data,'base64');
  const w = png.readUInt32BE(16), h = png.readUInt32BE(20);
  console.log(name,w,h);
  if(w<1366 || h<768) throw Error('Small capture');
  await writeFile(dir+'/'+name+'.png',png);
}
await call('Emulation.setDeviceMetricsOverride',{width:1600,height:900,deviceScaleFactor:1,mobile:false});
await until("document.querySelector('#nyxInfo button') != null && !opening");
await capture('01-start');
await run("document.getElementById('demoBtn').click()");
await until("document.getElementById('progressText').textContent.includes('fejezet') && !opening");
await capture('02-reading');
await run("document.getElementById('settingsBtn').click()");
await until("!!document.querySelector('#nyxInfo button').offsetWidth");
await capture('03-settings');
ws.close();
clearTimeout(timeout);
