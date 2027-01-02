const cacheName = 'nyx-space-f17f36dba30b09c5-v1';
const files = ['sample9.html', 'sample9.webmanifest', 'sample9-icon-192.png', 'sample9-icon-512.png', 'sample9-maskable.png', 'sample9-apple-touch-icon.png'];
self.addEventListener('install', event => event.waitUntil(
  caches.open(cacheName).then(cache => cache.addAll(files.map(file => new Request(file, {cache: 'reload'})))).then(() => self.skipWaiting())
));
self.addEventListener('activate', event => event.waitUntil(self.clients.claim()));
self.addEventListener('fetch', event => {
  const request = event.request;
  if (request.method !== 'GET' || !files.some(file => new URL(file, self.location).href === request.url)) return;
  event.respondWith((async () => {
    const cache = await caches.open(cacheName);
    try {
      const response = await fetch(request);
      if (response.ok) await cache.put(request, response.clone());
      return response;
    } catch {
      return cache.match(request);
    }
  })());
});
