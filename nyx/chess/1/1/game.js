function nyxChess(){
const $ = id => document.getElementById(id)
const id = document.body.dataset.id
const embedded = $('archive') ? JSON.parse($('archive').textContent) : null
const key = 'nyx.chess.' + id + (embedded ? '.' + embedded.token : '')
const picker = $('games')
let games = embedded?.games || []
let selected = -1

function storageError(){
  $('notice').textContent = 'Browser storage unavailable. Save a copy before closing.'
}

function storeGames(){
  try { localStorage.setItem(key, JSON.stringify(games)) }
  catch { storageError() }
}
const glyph = {k:'♚',q:'♛',r:'♜',b:'♝',n:'♞',p:'♟'}
const board = $('board'), score = $('score')
let game, running = false

let historyMoves = [], cursor = 0

function renderBoard(position, board) {
  board.replaceChildren()
  position.board().flat().forEach((piece,i) => {
    const cell = document.createElement('span')
    cell.className = ((i + (i>>3))%2 ? 'dark ' : '') + (piece?.color || '')
    if(piece) cell.textContent = glyph[piece.type]
    if(i%8===0) cell.dataset.rank = 8-(i>>3)
    if(i>=56) cell.dataset.file = 'abcdefgh'[i%8]
    board.append(cell)
  })
}

function replay(index) {
  cursor = index
  const position = index ? new Rules.Chess(historyMoves[index-1].after) : new Rules.Chess()
  renderBoard(position, board)
  $('start').disabled = $('prev').disabled = !index
  $('next').disabled = selected < 0 || (index === historyMoves.length && selected === games.length-1)
  try { localStorage.setItem(key+'.position', JSON.stringify({selected,cursor})) }
  catch { storageError() }
  score.querySelector('.active')?.classList.remove('active')
  if(!index){
    score.scrollTop = 0
    return
  }
  const row = score.children[Math.floor((index-1)/2)]
  row.children[index%2 ? 1 : 2].classList.add('active')
  const offset = row.getBoundingClientRect().top - score.getBoundingClientRect().top
  if(offset < 0) score.scrollTop += offset
  else if(offset + row.offsetHeight > score.clientHeight)
    score.scrollTop += offset + row.offsetHeight - score.clientHeight
}

$('start').onclick = () => replay(0)
$('prev').onclick = () => replay(cursor-1)
$('next').onclick = () => {
  if(cursor < historyMoves.length) replay(cursor+1)
  else if(selected+1 < games.length) openGame(selected+1)
}

function draw(step = 0) {
  historyMoves = game.history({verbose:true})
  const moves = historyMoves.map(move=>move.san)
  score.replaceChildren()
  for(let i=0;i<moves.length;i+=2){
    const row = document.createElement('div')
    row.innerHTML = '<small>'+(1+i/2)+'.</small><span>'+moves[i]+'</span><span>'+(moves[i+1]||'')+'</span>'
    score.append(row)
  }
  replay(Math.min(step, moves.length))
  $('status').textContent = game.isCheckmate() ? (game.turn()==='w'?'0–1':'1–0')+' · Checkmate'
    : game.isStalemate() ? '½–½ · Stalemate'
    : game.isInsufficientMaterial() ? '½–½ · Insufficient material'
    : game.isThreefoldRepetition() ? '½–½ · Threefold repetition'
    : game.isDrawByFiftyMoves() ? '½–½ · Fifty-move rule' : 'White to move'
  $('save').disabled = !games.length
  $('count').textContent = Math.ceil(moves.length/2)
}

function openGame(number, step = 0, generated = null){
  selected = number
  game = generated || new Rules.Chess()
  if(!generated && number >= 0) game.loadPgn(games[number])
  picker.replaceChildren()
  if(number < 0) picker.add(new Option('New game', '-1'))
  games.forEach((_,i)=>picker.add(new Option('Game '+(i+1)+' / '+games.length, i)))
  picker.value = String(number)
  picker.disabled = !games.length
  draw(step)
}

function restore(){
  let position = embedded
  try {
    const saved = localStorage.getItem(key)
    if(saved){
      // Older versions stored one PGN directly.
      if(saved.startsWith('["') || saved === '[]') games = JSON.parse(saved)
      else games = [saved]
    }
    position = JSON.parse(localStorage.getItem(key+'.position')) || position
  } catch { storageError() }
  const number = position?.selected
  const valid = Number.isInteger(number) && number >= -1 && number < games.length
  openGame(valid ? number : games.length-1, valid ? position.cursor : 0)
}
picker.onchange = () => openGame(Number(picker.value))
$('new').onclick = () => openGame(-1)
$('clear').onclick = () => {
  $('more').open = false
  games = []
  storeGames()
  openGame(-1)
}
restore()
$('generate').onclick = async () => {
  if(running) return
  running = true
  picker.disabled = true
  $('more').open = false
  document.querySelectorAll('button').forEach(b=>b.disabled=true)
  $('status').textContent = 'Generating…'
  game = new Rules.Chess()
  let ply = 0
  while(!game.isGameOver()){
    if(ply++%20===0) await new Promise(resolve=>setTimeout(resolve,0))
    const moves = game.moves()
    game.move(moves[Math.floor(Math.random()*moves.length)])
  }
  game.header('Result',game.isCheckmate()?(game.turn()==='w'?'0-1':'1-0'):'1/2-1/2')
  games.push(game.pgn())
  storeGames()
  running = false
  document.querySelectorAll('button').forEach(b=>b.disabled=false)
  openGame(games.length-1, 0, game)
}
$('about').onclick = () => {
  $('more').open = false
  $('info').showModal()
}
document.addEventListener('click', e=>{
  if(!$('more').contains(e.target)) $('more').open=false
})
$('save').onclick = () => {
  const page = document.documentElement.cloneNode(true)
  page.querySelectorAll('script,link').forEach(el=>el.remove())
  page.querySelector('#notice').textContent = ''
  page.querySelector('#more').open = false
  const data = document.createElement('script')
  data.type = 'application/json'
  data.id = 'archive'
  const token = Array.from(crypto.getRandomValues(new Uint32Array(4))).join('-')
  data.textContent = JSON.stringify({token,games,selected,cursor}).replaceAll('<','\\u003c')
  page.querySelector('body').append(data)
  const code = document.createElement('script')
  code.textContent = chessEngine.toString() + '\nvar Rules = chessEngine()\n' + nyxChess.toString() + '\nnyxChess()'
  page.querySelector('body').append(code)
  const icon = document.createElement('link')
  icon.rel='icon'
  icon.href='data:image/png;base64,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'
  page.querySelector('head').append(icon)
  const link = document.createElement('a')
  link.download = Math.floor(Date.now()/1000)+'.html'
  link.href = URL.createObjectURL(new Blob(['<!doctype html>',page.outerHTML],{type:'text/html;charset=utf-8'}))
  link.click()
  setTimeout(()=>URL.revokeObjectURL(link.href),30000)
}
if(!embedded && 'serviceWorker' in navigator && location.protocol!=='file:') navigator.serviceWorker.register('./sw.js')
}
nyxChess()
