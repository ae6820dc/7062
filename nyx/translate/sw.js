// Each registration covers one HTML file, even for siblings in the same folder.
const page = new URL(self.registration.scope);
const cacheName = "nyx-translate:" + page.pathname;
const files = [
  page.href,
  page.href.replace(/\.html$/, ".webmanifest"),
  ...["icon-192", "icon-512", "maskable", "apple-touch-icon", "favicon"]
    .map(name => new URL("icons/" + name + ".png", self.location.href).href)
];

self.addEventListener("install", event => {
  event.waitUntil((async () => {
    const cache = await caches.open(cacheName);
    await cache.addAll(files.map(url => new Request(url, { cache: "reload" })));
    await self.skipWaiting();
  })());
});

self.addEventListener("activate", event => event.waitUntil(self.clients.claim()));

self.addEventListener("fetch", event => {
  const request = event.request;
  if (request.method !== "GET") return;
  const url = new URL(request.url);
  if (url.pathname === page.pathname) url.search = "";
  url.hash = "";
  if (!files.includes(url.href)) return;

  const response = fetch(request);
  event.waitUntil(response.then(async result => {
    if (!result.ok || result.redirected || request.url !== url.href) return;
    const copy = result.clone();
    const cache = await caches.open(cacheName);
    await cache.put(url.href, copy);
  }).catch(() => {}));
  event.respondWith(response.catch(async () => {
    const cache = await caches.open(cacheName);
    return (await cache.match(url.href)) || Response.error();
  }));
});
