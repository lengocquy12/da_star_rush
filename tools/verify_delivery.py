"""Static release gates. Run from repository after Unity, Blender and Chrome tests."""
import hashlib, json, re, subprocess, zipfile
from pathlib import Path
from xml.etree import ElementTree as ET
from PIL import Image

base=Path(__file__).resolve().parents[1]
images=list((base/'Assets/_Project/Art').rglob('*.png'))
assert len(images)==31
for f in images:
    with Image.open(f) as im: im.verify()
for f in ['Nova','Bolt','Pixie']:
    with Image.open(base/f'Assets/_Project/Art/Characters/{f}.png') as im:
        assert im.mode=='RGBA' and im.width==2*im.height
for doc in [*base.glob('docs/**/*.md'),base/'README.md']:
    for target in re.findall(r'\]\(([^)]+)\)',doc.read_text(encoding='utf-8')):
        if '://' in target:continue
        assert (doc.parent/target.split('#')[0]).exists(),(doc,target)
numbered=list((base/'docs').glob('**/[0-9][0-9]_*.md'))
assert sorted(int(f.name[:2]) for f in numbered)==list(range(1,15))
for svg in [*base.glob('design/Blockouts/*.svg'),*base.glob('prototype/*.svg')]:ET.parse(svg)
def data(path):return json.loads((base/path).read_text(encoding='utf-8-sig'))
items=json.loads((base/'design/catalog.js').read_text(encoding='utf-8-sig').split('=',1)[1].strip().rstrip(';'))
assert len(items)==len(set(i[2] for i in items))==57
for _,_,f,_ in items:assert (base/f).exists(),f
web=data('evidence/web.json')
assert web['gallery']==len(items) and web['screens']==13 and not web['issues'] and len(web['resolutions'])==6
models=data('evidence/blender.json')['models']
assert len(models)==6 and all(m['fbx']==m['blend'] for m in models.values())
body=(base/'prototype/data.js').read_text(encoding='utf8')
assert json.loads(body.split('const gear=')[1].strip().rstrip(';'))==data('design/gear.json')
assert json.loads(body.split('const symbols=')[1].split(';\nconst gear')[0]) in (base/'prototype/icons.svg').read_text(encoding='utf8')
for name in ['UnityLobby','UnityPark','hud','lobby','Contact']:
    with Image.open(base/f'evidence/{name}.png') as im:
        assert im.getextrema()[0][1]-im.getextrema()[0][0]>100
for name in ['SkyPark','LeagueBeacon']:
    source=base/'design/Blockouts'/(name+'.fbx')
    target=next((base/'UnityProject/Assets/_Project/Art').rglob(name+'.fbx'))
    assert source.read_bytes()==target.read_bytes()
project=base/'UnityProject'
build=(project/'ProjectSettings/EditorBuildSettings.asset').read_text(encoding='utf8')
assert re.findall(r'path: Assets/_Project/Scenes/(\w+)\.unity',build)==['Boot','MainLobby','GameplayTest']
for f in (project/'Assets/_Project').rglob('*'):
    if f.is_file() and f.suffix!='.meta':assert Path(str(f)+'.meta').is_file(),f
for check in ('unity-build','unity-player','lfs','msbuild','editor','controls'):
    assert (base/f'evidence/{check}.txt').stat().st_size>20
assert '0 errors' in (base/'evidence/unity-build.txt').read_text()
assert '0 Error(s)' in (base/'evidence/msbuild.txt').read_text()
assert 'STAR_RUSH Jump' in (base/'evidence/unity-player.txt').read_text()
controls=(base/'evidence/controls.txt').read_text(encoding='utf-8')
assert all(k in controls for k in ('Enter -> GameplayTest','V side=','Right mouse distance=',
    'Camera stayed in front of wall','Ctrl+W dodge=','Space jump=','Esc -> MainLobby',
    'STAR_RUSH_INPUT PASS','Exit code 0'))
assert 'STAR_RUSH_INPUT FAIL' not in controls
assert all(('Scenes/'+scene+'.unity') in (base/'evidence/editor.txt').read_text(encoding='utf8')
           for scene in ('Boot','MainLobby','GameplayTest'))
assert 'LFS round trip: 3/3' in (base/'evidence/lfs.txt').read_text()
zip_path=base/'local/StarRush-Win64-Phase01.zip'
if zip_path.exists():
    with zipfile.ZipFile(zip_path) as z:
        assert z.testzip() is None
        names=[n for n in z.namelist() if not n.endswith('/')]
        folder=project/'Builds/Windows'
        expected={f.relative_to(folder).as_posix() for f in folder.rglob('*')
                  if f.is_file() and 'DoNotShip' not in str(f)}
        assert 'StarRush.exe' in names and set(names)==expected and len(names)==len(expected)
        for name in names:assert z.read(name)==(project/'Builds/Windows'/name).read_bytes(),name
for path in ['prototype/court.js','prototype/game.js','prototype/data.js','design/gallery.js','design/catalog.js']:
    subprocess.run(['node','--check',str(base/path)],check=True)
print('OK | 14 design documents and relative links | 31 PNG concepts | 57 unique gallery assets')
print('OK | 6 Blender/FBX pairs | 2 Unity imports | 3 scenes | Unity metadata | scripts and data')
print('OK | Editor scene flow | Play Mode input, shoulder camera, wall collision and movement logs')
print('OK | Chrome 13 screens x 6 viewports | nonblank screenshots | MSBuild and LFS logs')
if zip_path.exists():print('OK | Win64 archive matches',len(names),'files | SHA256',hashlib.sha256(zip_path.read_bytes()).hexdigest())
