const cacheName = 'nyx-chess-1-1-v2'
const files = ['chess.js','game.js','readme.html']
for(let n=1;n<=24;n++){
  files.push('sample'+n+'.html','sample'+n+'.webmanifest','icon'+n+'-192.png','icon'+n+'-512.png')
}
self.addEventListener('install',event=>event.waitUntil(
  caches.open(cacheName).then(cache=>cache.addAll(files)).then(()=>self.skipWaiting())
))
self.addEventListener('activate',event=>event.waitUntil(self.clients.claim()))
self.addEventListener('fetch',event=>{
  if(event.request.method==='GET') event.respondWith(
    caches.open(cacheName).then(cache=>cache.match(event.request)).then(hit=>hit||fetch(event.request))
  )
})
