"""python test.py <published directory>   (Playwright, Chromium)"""
from pathlib import Path
import tempfile,sys,shutil
from playwright.sync_api import sync_playwright
web=Path(sys.argv[1]).resolve()/'web'
origin='https://nyx-dd2cbb9b09cc1a00.example'
with tempfile.TemporaryDirectory() as profile,sync_playwright() as pw:
    for restart in (False,True):
        ctx=pw.chromium.launch_persistent_context(profile,executable_path=shutil.which('chromium'),has_touch=True)
        page=ctx.pages[0]
        page.route(origin+'/**',lambda r:r.fulfill(path=web/r.request.url.split('?')[0][len(origin)+1:]))
        page.goto(origin+'/1/1/sample1.html')
        if not restart:
            page.tap('#demoBtn')
            page.wait_for_function('currentChapter===0 && !!book')
            page.click('#nextBtn')
        page.wait_for_function('currentChapter===1 && !!book',timeout=5500)
        page.set_viewport_size(dict(width=480,height=680))
        page.wait_for_timeout(1200)
        print(restart,page.inner_text('#chapterTitle'),page.evaluate('localStorage.length'))
        assert page.evaluate('indexedDB.databases().then(d=>d.length>0)')
        ctx.close()

# A local two-chapter EPUB must survive without reselecting the original file.
import zipfile
with tempfile.TemporaryDirectory() as folder,sync_playwright() as pw:
    path=Path(folder)/'probe.epub'
    with zipfile.ZipFile(path,'w') as z:
        z.writestr('mimetype','application/epub+zip')
        z.writestr('META-INF/container.xml','<container><rootfiles><rootfile full-path="book.opf"/></rootfiles></container>')
        z.writestr('book.opf','''<package><metadata><title>Nyx Test</title></metadata><manifest>
        <item id="a" href="a.xhtml" media-type="application/xhtml+xml"/>
        <item id="b" href="b.xhtml" media-type="application/xhtml+xml"/>
        </manifest><spine><itemref idref="a"/><itemref idref="b"/></spine></package>''')
        for label in ('a','b'):
            extra = '<p lang="zh">我喜欢读书。</p><p lang="ar">مرحبا بالعالم</p>' if label == 'b' else ''
            z.writestr(label+'.xhtml',f'<html xmlns="http://www.w3.org/1999/xhtml"><body><h1>{label}</h1><p>Probe {label}</p>{extra}</body></html>',zipfile.ZIP_DEFLATED)
    for restart in (False,True):
        ctx=pw.chromium.launch_persistent_context(Path(folder)/'profile',executable_path=shutil.which('chromium'))
        page=ctx.pages[0]
        page.route(origin+'/**',lambda r:r.fulfill(path=web/r.request.url.split('?')[0][len(origin)+1:]))
        page.goto(origin+'/1/1/sample1.html')
        if not restart:
            page.set_input_files('#fileInput',path)
            page.wait_for_function('!!book && !opening',timeout=6000)
            page.click('#nextBtn')
            path.unlink()
        page.wait_for_function('currentChapter===1 && book.title==="Nyx Test"',timeout=6000)
        page.wait_for_timeout(1200)
        assert 'Probe b' in page.inner_text('body')
        if not restart:
            assert page.evaluate("indexWords().slice(-5).map(w=>wordRange(w).toString())") == ['我','喜欢','读书','مرحبا','بالعالم']
            page.evaluate("settings.speed=600;play.click()")
            page.wait_for_function("wordIndex===4")
            page.evaluate("play.click()")
            page.wait_for_timeout(300)
        assert page.evaluate("!session && wordIndex===4 && [...CSS.highlights.get('news-reading-fragment')][0].toString()==='喜欢'")
        assert page.evaluate("getComputedStyle(contentEl.querySelector('[lang=ar]')).direction==='rtl'")
        print('EPUB restart=',restart,'PASS')
        ctx.close()
