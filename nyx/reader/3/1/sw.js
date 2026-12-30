const cacheName = "olvaso-szotar-reader3-24minta-v1";
const files = ["../../icons/icon-192.png", "../../icons/icon-512.png"];

self.addEventListener("install", event => {
  event.waitUntil((async () => {
    const cache = await caches.open(cacheName);
    await cache.addAll(files.map(f => new Request(f, { cache: "reload" })));
    await self.skipWaiting();
  })());
});

// A többi minta könyvmentései ugyanazon az originen találhatók.
self.addEventListener("activate", event => {
  event.waitUntil(self.clients.claim());
});

self.addEventListener("fetch", event => {
  const request = event.request;
  const url = new URL(request.url);
  // Az API-kérésekben e-mail is lehet. Csak saját alkalmazásfájlokat tárolunk.
  if (request.method !== "GET" || url.origin !== self.location.origin ||
      !['document','manifest','image'].includes(request.destination)) return;
  event.respondWith((async () => {
    const cache = await caches.open(cacheName);
    try {
      const fresh = await fetch(request, {cache:'no-cache'});
      if (fresh.ok) {
        try { await cache.put(url.origin + url.pathname, fresh.clone()); } catch {}
      }
      return fresh;
    } catch (error) {
      const hit = await cache.match(request, {ignoreSearch:true});
      if (hit) return hit;
      throw error;
    }
  })());
});
