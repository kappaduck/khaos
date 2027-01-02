export default {
  iconLinks: [
    {
      icon: 'github',
      href: 'https://github.com/kappaduck/khaos',
      title: 'GitHub'
    },
    {
      icon: 'box-seam',
      href: 'https://www.nuget.org/packages/KappaDuck.Khaos',
      title: 'NuGet'
    }
  ],
  showLightbox: image => image.naturalWidth > image.clientWidth * 1.5,
  configureHljs: hljs => colorCSharp(hljs.getLanguage('csharp')),
  start: () => {
    for (const year of document.querySelectorAll('.copyright-year'))
      year.textContent = new Date().getFullYear()

    openIconLinksInNewTab()
    joinTypeSuffixes()
    keepNamesWhole()
    searchFromPage()
    replaceMissingGames()
  }
}

function colorCSharp(csharp) {
  if (!csharp)
    return

  const generic = String.raw`(?:<[^<>()]*>)?`

  const call = {
    scope: 'title.function.invoke',
    match: new RegExp(String.raw`\b[A-Z]\w*\b(?=\s*${generic}\s*\()`)
  }

  const type = {
    scope: 'title.class',
    match: new RegExp(String.raw`(?<![.\w])[A-Z]\w*\b(?!\s*${generic}\s*\()(?!\s*:(?!:))`)
  }

  const creation = {
    match: [/\bnew\b/, /\s+/, /[A-Z]\w*\b/],
    scope: { 1: 'keyword', 3: 'title.class' }
  }

  const keywords = csharp.contains.findIndex(mode => mode.beginKeywords?.split(' ').includes('new'))
  csharp.contains.splice(keywords < 0 ? csharp.contains.length : keywords, 0, creation)
  csharp.contains.push(call, type)

  const method = csharp.contains.find(mode => (mode.scope ?? mode.className) === 'function')
  if (!method)
    return

  method.contains.push(type)

  const parameters = method.contains.find(mode => (mode.scope ?? mode.className) === 'params')
  parameters?.contains?.push(creation, call, type)
}

function openIconLinksInNewTab() {
  const navbar = document.getElementById('navbar')
  if (!navbar)
    return

  const mark = () => {
    for (const link of navbar.querySelectorAll('form.icons a[href^="http"]')) {
      link.target = '_blank'
      link.rel = 'noopener'
    }
  }

  mark()
  new MutationObserver(mark).observe(navbar, { childList: true, subtree: true })
}

function replaceMissingGames() {
  for (const frame of document.querySelectorAll('article iframe[src*="/play/"]')) {
    fetch(frame.src, { method: 'HEAD' })
      .then(response => {
        if (response.status === 404)
          frame.src = '/play/coming-soon.html'
      })
      .catch(() => { })
  }
}

function searchFromPage() {
  const form = document.querySelector('.khaos-search')
  const query = document.getElementById('search-query')
  if (!form || !query)
    return

  form.addEventListener('submit', event => {
    event.preventDefault()
    query.value = form.querySelector('input').value
    query.dispatchEvent(new Event('input'))
  })
}

function keepNamesWhole() {
  for (const title of document.querySelectorAll('article h1[data-uid]')) {
    const text = title.textContent.trim()
    if (!text.startsWith('Namespace '))
      continue

    const parts = text.split(/(?<=\.)/)
    title.replaceChildren(...parts.flatMap(part => [part, document.createElement('wbr')]))
  }
}

function joinTypeSuffixes() {
  for (const link of document.querySelectorAll('article a.xref')) {
    const next = link.nextSibling
    if (next?.nodeType !== Node.TEXT_NODE)
      continue

    const suffix = /^(?:\[,*\]|\?)+/.exec(next.data)
    if (!suffix)
      continue

    link.append(suffix[0])
    next.data = next.data.slice(suffix[0].length)
  }
}
