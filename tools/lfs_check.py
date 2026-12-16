from pathlib import Path
import hashlib,subprocess
def run(*args,data=None):
    return subprocess.run(['git',*args],input=data,stdout=subprocess.PIPE,check=True).stdout
for path in ['design/Blockouts/LeagueBeacon.fbx','design/Blockouts/SkyPark.blend','Assets/_Project/Art/Characters/Nova.png']:
    data=Path(path).read_bytes()
    assert b'filter: lfs' in run('check-attr','filter','--',path)
    pointer=run('lfs','clean','--',path,data=data)
    assert hashlib.sha256(data).hexdigest().encode() in pointer
    restored=run('lfs','smudge','--',path,data=pointer)
    assert data==restored
    print('OK',path,len(data),len(pointer),'bytes',hashlib.sha256(data).hexdigest())
for path in ['asset.PSD','asset.FBX','asset.BLEND','asset.wav','asset.psd']:
    assert b'filter: lfs' in run('check-attr','filter','--',path)
print('LFS round trip: 3/3. Attribute checks: 5/5.')
