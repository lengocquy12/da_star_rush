"""Verify project sources, imported art and retained comparisons, optionally a Windows build."""
import argparse
import hashlib
import json
import re
import zipfile
import wave
from pathlib import Path
from urllib.parse import unquote, urlsplit
from xml.etree import ElementTree as ET

from PIL import Image
from setup_project import ASSETS, GAME, PROJECT, ROOT, validate
from lfs_check import check as check_lfs


def require(condition, message):
    if not condition:
        raise ValueError(str(message))


def read(path):
    return path.read_text(encoding='utf-8-sig')


def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def verify_links():
    count = 0
    files = [ROOT / 'README.md', *(ROOT/'docs').rglob('*.md'), *(ROOT/'design').rglob('*.md')]
    for doc in files:
        for target in re.findall(r'\]\(([^)\n]+)\)', read(doc)):
            url = urlsplit(target)
            if url.scheme or url.netloc:
                continue
            path = (doc.parent / unquote(url.path)).resolve() if url.path else doc
            require(path.is_relative_to(ROOT) and path.exists(), f'{doc} -> {target}')
            if url.fragment and path.suffix=='.md':
                contents = read(path)
                ids = re.findall(r'id="([^"]+)"',contents)
                ids += [re.sub(r'[^\w -]','',v.lower()).replace(' ','-') for v in re.findall(r'^#+ (.+)',contents,re.M)]
                require(unquote(url.fragment) in ids, f'Broken anchor {target} in {doc}')
            count += 1
    require(len(list((ROOT/'docs').glob('**/[0-9][0-9]_*.md')))==14, 'Design set')
    print('OK | local links',count)


def verify_assets():
    # Scan both directions. A .meta belonging to a deleted file is also an error.
    guids = {}
    for path in ASSETS.rglob('*'):
        if not path.is_file() or path.name.startswith('.'):
            continue
        if path.suffix != '.meta':
            require(Path(str(path)+'.meta').is_file(),f'Missing meta {path}')
            continue
        source=path.with_suffix('')
        meta = read(path)
        # Git stores the folder .meta but cannot check out an empty directory.
        if 'folderAsset: yes' in meta.splitlines():
            require(not source.exists() or source.is_dir(), f'Invalid folder meta {path}')
        else:
            require(source.is_file(), f'Orphan meta {path}')
        m=re.search(r'^guid: ([0-9a-f]{32})$',meta,re.M)
        require(m and m[1] not in guids, f'Malformed or duplicate GUID {path}')
        guids[m[1]]=source

    def guid(relative):
        return next(k for k,p in guids.items() if p==GAME/relative)

    for scene in ('MainLobby','GameplayTest'):
        body=read(GAME/f'Scenes/{scene}.unity')
        for rel in ('Scripts/LeagueUI/LeagueUI.cs','Scripts/Characters/NovaMotion.cs',
                    'Art/Characters/Nova.fbx','Animations/Nova.controller','Art/UI/Fonts/Nunito SDF.asset'):
            require(guid(rel) in body, f'{scene} -> {rel}')
        require('m_Name: Screen\n' not in body, f'Legacy overlay {scene}')
    boot=read(GAME/'Scenes/Boot.unity')
    require(guid('Scripts/Core/LeagueFlow.cs') in boot and guid('Scripts/Utilities/SmokeCapture.cs') in boot,'Boot flow')
    play=read(GAME/'Scenes/GameplayTest.unity')
    for item in ('Art/Environments/SkyPark.fbx','Art/Props/LeagueBeacon.fbx','Shaders/ParkArt/SkyPark.shader',
                 'Scripts/Gameplay/ParkRunner.cs','Scripts/ParkArt/SkyParkArt.cs'):
        require(guid(item) in play, item)
    material_files=list((GAME/'Materials').glob('*.mat'))
    shaders=list((GAME/'Shaders').rglob('*.shader'))
    require(material_files and shaders,'Missing materials or shaders')
    for p in material_files:
        require(re.search(r'm_Shader: \{fileID: (?!0[,}])', read(p)), f'Missing shader {p}')
    for p in shaders:
        require(re.search(r'Shader\s+"StarRush/',read(p)), p)
    for p in (ROOT/'design/Blockouts').glob('*.svg'):
        ET.parse(p)
    for p in [*(ROOT/'Assets').rglob('*.png'), *(GAME/'Art').rglob('*.png'), *(ROOT/'design').rglob('*.png')]:
        with Image.open(p) as im:
            if p.stem in ('Nova','Bolt','Pixie'):
                require(im.mode=='RGBA' and im.width==2*im.height,p)
            im.verify()
    print(f'OK | {len(guids)} GUIDs, {len(shaders)} game shaders, {len(material_files)} materials, textures and scene bindings')


def verify_effects():
    resources=GAME/'Resources'
    mixer=read(resources/'StarRush.mixer')
    for name in ('Master','Music','Environment','Character','Skills','UI'):
        require(f'm_Name: {name}\n' in mixer and f'name: {name}Level\n' in mixer,
                f'Mixer route or exposed level missing: {name}')
    code=read(GAME/'Scripts/Audio/GameAudioManager.cs')
    cues=set(re.search(r'enum Cue\s*\{([^}]+)\}',code)[1].replace(',',' ').split())
    require(len(cues)>=24 and cues=={f.stem for f in (resources/'Arcade').glob('*.wav')},'Cue library')
    for cue in cues:
        with wave.open(str(resources/'Arcade'/(cue+'.wav')), 'rb') as wav:
            require(wav.getnframes()>wav.getframerate()*.05 and wav.getsampwidth()==2, cue)
            require(any(wav.readframes(min(wav.getnframes(),48000))),f'Silent audio {cue}')
    for effect in ('Echo','Arcade','StarBarrier'):
        body=read(resources/f'Effects/{effect}.shader')
        require('UniversalPipeline' in body and 'ZWrite Off' in body and f'StarRush/{effect}' in body,effect)
    print(f'OK | {len(cues)} PCM cues, six mixer routes and URP effects')


def verify_combat():
    ctrl=read(GAME/'Animations/Nova.controller')
    mask=read(GAME/'Animations/Equipment.mask')
    require('m_Name: Equipment' in ctrl and 'UpperArmL' in mask,'Equipment overlay')
    for name in ('Carry','Walk','Run','Sprint','Strafe','Leap','Land','Focus','Fire','Charge','Draw','Stow','Cast'):
        require(ctrl.count("m_Name: "+name+"\n")>=2, f"Missing clip or state {name}")
    for model in ('Pulse','Bubble','Glove','Pip','PipFar'):
        source=ROOT/'design/Combat'/(model+'.blend')
        data=GAME/'Resources/Combat'/(model+'.fbx')
        require(source.stat().st_size>1000 and data.stat().st_size>10000,model)
        with data.open('rb') as f:
            require(f.read(18).startswith(b'Kaydara FBX Binary'),data)
    require('UniversalPipeline' in read(GAME/'Resources/Effects/Enamel.shader'),'Toon shader')
    print("OK | combat: 5 Blender/FBX pairs, 13 upper-body clips and mask")


def verify_league_assets():
    avatars=[hero+look for hero in ('Nova','Pixie','Bolt','NYX','Lyra') for look in 'MF']
    meshes=set()
    for name in avatars+['Starbow','Night','Sidearm','Halo']:
        source=ROOT/'design/League'/(name+'.blend')
        folder=GAME/'Resources'/('League' if name in avatars else 'Combat')
        model=folder/(name+'.fbx')
        require(source.stat().st_size>1000 and model.stat().st_size>10000,name)
        with model.open('rb') as f:
            require(f.read(18).startswith(b'Kaydara FBX Binary'),model)
        meshes.add(digest(model))
        if name in avatars:
            with Image.open(folder/(name+'.png')) as portrait:
                require(portrait.width==portrait.height and portrait.width>=96,name)
                portrait.verify()
    require(len(meshes)==14,'Duplicate league export')
    print('OK | 10 class rigs and portraits, 4 equipment exports and Blender sources')


def verify_models():
    for name in ('LeagueBeacon','SkyPark','CandyFactory','ToyCity','CloudAcademy','NeonHarbor','Nova'):
        sources=ROOT/'design'/('Characters' if name=='Nova' else 'Blockouts')
        require((sources/(name+'.blend')).stat().st_size>1000,name)
        dest={'Nova':'Characters','SkyPark':'Environments','LeagueBeacon':'Props'}.get(name)
        fbx=(GAME/'Art'/dest if dest else sources)/(name+'.fbx')
        with fbx.open('rb') as f:
            require(f.read(18).startswith(b'Kaydara FBX Binary'),fbx)
    for report in (ROOT/'evidence/blender.json', ROOT/'TestResults/Blender/Blockouts.json'):
        if report.exists():
            models=json.loads(read(report))['models']
            require(len(models)==6 and all(m['fbx']==m['blend']>0 for m in models.values()),report)
    reference=json.loads(read(ROOT/'evidence/Phase02/Nova.json'))
    require(len(reference['hierarchy'])==31 and len(reference['materials'])==6 and len(reference['takes'])==30,'Rig baseline')
    names=re.findall(r'^ +takeName: [^|\n]+\|(\w+)$', read(GAME/'Art/Characters/Nova.fbx.meta'),re.M)
    require(len(names)==30 and set(names)==set(reference['takes']),'Take names')
    report=ROOT/'TestResults/Blender/Nova/nova-check.json'
    if report.exists():
        latest=json.loads(read(report))
        require(latest['hierarchy']==reference['hierarchy'] and set(latest['takes'])==set(names),report)
    ctrl=read(GAME/'Animations/Nova.controller')
    for value in ('m_Name: Locomotion','m_BlendParameter: MoveX','m_BlendParameterY: MoveY','m_Name: Upper','m_Name: Hit'):
        require(value in ctrl,value)
    require((GAME/'Animations/Upper.mask').is_file(),'Avatar mask')
    print('OK | 7 Blender sources, 7 FBX, rig hierarchy, 30 takes, animator and mask')


def verify_baselines():
    qa=ROOT/'evidence/Phase02'
    for width,height in ((1280,720),(1366,768),(1920,1080),(2560,1440)):
        for shot in ('Lobby','Spawn'):
            with Image.open(qa/f'{shot}-{height}.png') as im:
                require(im.size==(width,height),shot)
                im.verify()
    for name in ('MSAA2','MSAA4','FXAA','SMAA','Low75','BeforeLobby','BeforeSpawn','Wall','Ramp90','Ramp174','ShoulderL'):
        with Image.open(qa/(name+'.png')) as im:
            require(im.size==(1280,720),name)
            im.verify()
    for video in ('Before','Nova-SkyPark'):
        require((qa/(video+'.mp4')).stat().st_size>1000000,video)
    for log,token in [('Build.txt','errors=0'),('MSBuild.txt','0 Error(s)'),('Controls.txt','STAR_RUSH_INPUT PASS'),
                      ('../controls.txt','STAR_RUSH_INPUT PASS'),('../unity-player.txt','STAR_RUSH Jump')]:
        require(token in read(qa/log),log)
    motion=read(qa/'Motion.txt')
    require(motion.count('PROBE dt=')==24 and 'landed=True' in motion and 'orbit yaw=90' in motion,'Motion')
    samples=re.findall(r'n=(\d+) renders=(\d+)',read(qa/'Performance.txt'))
    require(len(samples)>=16 and all(int(n)>0 and n==r for n,r in samples),'Rendered frame counts')
    old=ROOT/'Builds/Windows/StarRush_Polish_v0.2.zip'
    if old.exists():
        require(digest(old) in read(qa/'Package.txt'),'Windows v0.2 archive changed')
    first=ROOT/'local/StarRush-Win64-Phase01.zip'
    if first.exists():
        require(digest(first)=='728ea23f7b4af57f58c778a76fc4c3d12756a55d2cb2b94f8099ae91a893ae98','Phase 01 archive changed')
        if (PROJECT/'Builds/Windows/StarRush.exe').exists():
            check_zip(first,PROJECT/'Builds/Windows')
    print('OK | retained Windows comparisons, four resolutions and benchmarks')


def check_zip(archive,folder):
    files={p.relative_to(folder).as_posix():p for p in folder.rglob('*') if p.is_file() and 'DoNotShip' not in str(p)}
    with zipfile.ZipFile(archive) as z:
        require({n for n in z.namelist() if not n.endswith('/')}==set(files),archive)
        for name,path in files.items():
            require(z.read(name)==path.read_bytes(),name)


def verify_player(folder):
    for filename in ('StarRush.exe','UnityPlayer.dll','StarRush_Data/globalgamemanagers','StarRush_Data/Managed/Assembly-CSharp.dll'):
        require((folder/filename).stat().st_size>0,filename)
    with (folder/'StarRush.exe').open('rb') as f:
        require(f.read(2)==b'MZ','Invalid Windows player')
    archive=folder.parent/(folder.name+'.zip')
    if archive.exists():
        check_zip(archive,folder)
    print('OK | Win64 player',folder.name)


if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--build',type=Path,help='Verify a specific local player directory and its ZIP if present')
    args=parser.parse_args()
    validate()
    verify_links()
    verify_assets()
    verify_effects()
    verify_models()
    verify_league_assets()
    verify_combat()
    verify_baselines()
    check_lfs()
    if args.build:
        verify_player(args.build)

