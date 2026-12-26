// Offline art exporter. Node 22 and Chromium. Only writes art layers and concept stills.
import {readFileSync, writeFileSync, mkdtempSync, mkdirSync, existsSync, rmSync} from 'node:fs'
import {spawnSync} from 'node:child_process'
import {tmpdir} from 'node:os'
import {join} from 'node:path'
import {fileURLToPath, pathToFileURL} from 'node:url'
process.chdir(fileURLToPath(new URL('.',import.meta.url)))
const chrome=process.env.CHROME || ['C:/Program Files/Google/Chrome/Application/chrome.exe',
  'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe','/usr/bin/chromium'].find(p=>existsSync(p))
if(!chrome) throw Error('Set CHROME to a Chromium executable')
const files={},root='../../Invisible Wars/Assets/'
function add(path,keys) {
  for (const key of keys.split(' ')) files[key]='data:image/png;base64,'+readFileSync(path+key+'.png').toString('base64')
}
add('source/','jonah elias mairi mateo daniel banners ornaments icons paper')
add(root+'Resources/','StatusAtlas GearAtlas MerchantAtlas')
add(root+'Resources/Celestial/Genesis/','Watch_00')
add(root+'Resources/Battlefields/','Genesis')
add(root+'Content/Resources/PrototypeArt/','GiltBibleVestmentGuard_00 BoardWarrior BoardBowman CastSwineBound_00 BoardProphet')
add(root+'Content/Resources/Story/','MinisterOrigin1 Mairi1 Bread3 Mateo4 ProdigalSonOrigin1')
const temp=mkdtempSync(join(tmpdir(),'iw-manuscript-'))
const page=join(temp,'compose.html')
try {
  writeFileSync(page,'<!doctype html><meta charset="utf-8"><body><script>const inputs='+JSON.stringify(files)+';\n'+readFileSync('compose.js','utf8')+'</script>')
  const out=spawnSync(chrome,['--headless','--disable-gpu','--no-first-run','--no-default-browser-check',
    '--disable-background-networking','--disable-extensions','--user-data-dir='+join(temp,'session'),
    '--dump-dom','--virtual-time-budget=10000',pathToFileURL(page).href],
    {windowsHide:true,encoding:'utf8',maxBuffer:200*1024*1024,timeout:90000})
  const payload=out.stdout?.match(/<pre>([^<]+)<\/pre>/)
  if(!payload) throw out.error || Error(out.stderr+' '+out.stdout?.slice(-350))
  const result=JSON.parse(payload[1])
  if(result.error)throw Error(result.error)
  let written=0
  for(const [name,data] of Object.entries(result.images)){
    if(process.argv.includes('--portraits') && !/^(review\/heroes|layers\/(elias|mairi|mateo|daniel|medallion|enamel))$/.test(name))continue
    if(!/^(layers|review)\/[a-z0-9-]+$/.test(name))throw Error(name)
    mkdirSync(name.split('/')[0],{recursive:true})
    writeFileSync(name+'.png',Buffer.from(data.split(',')[1],'base64'))
    written++
  }
  writeFileSync('layers/index.json',JSON.stringify(result.info,null,2)+'\n')
  console.log(written+' PNGs written. '+Object.keys(result.info).length+' transparent layers indexed.')
} finally {
  // Only the unique temporary browser session created by this invocation.
  if(temp.startsWith(join(tmpdir(),'iw-manuscript-')))rmSync(temp,{recursive:true,force:true,maxRetries:4})
}
