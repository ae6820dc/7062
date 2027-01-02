const cacheName = 'nyx-space-f112691a133b4352-v1';
const files = ['sample22.html', 'sample22.webmanifest', 'sample22-icon-192.png', 'sample22-icon-512.png', 'sample22-maskable.png', 'sample22-apple-touch-icon.png'];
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
