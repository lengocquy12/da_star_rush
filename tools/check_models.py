"""Run inside Blender with --background --factory-startup --python-exit-code 1 --python tools/check_models.py."""
import bpy,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'design/Blockouts'
print("Blender",bpy.app.version_string,"background",bpy.app.background)
assert bpy.app.background
pairs={}
for name in ('LeagueBeacon','SkyPark','ToyCity','CandyFactory','NeonHarbor','CloudAcademy'):
    bpy.ops.wm.open_mainfile(filepath=str(out/(name+'.blend')),load_ui=False)
    n=sum(o.type=='MESH' for o in bpy.context.scene.objects)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    destinations={'LeagueBeacon':'Props', 'SkyPark':'Environments'}
    fbx_dir=(root/'UnityProject/Assets/_Project/Art'/destinations[name] if name in destinations else out)
    bpy.ops.import_scene.fbx(filepath=str(fbx_dir/(name+'.fbx')))
    fb=sum(o.type=='MESH' for o in bpy.context.scene.objects)
    assert fb==n and fb>0,(name,n,fb)
    pairs[name]=dict(blend=n,fbx=fb)
    print('ROUNDTRIP',name,n,fb)
results=root/'TestResults/Blender'
results.mkdir(parents=True,exist_ok=True)
(results/'Blockouts.json').write_text(json.dumps(dict(version=bpy.app.version_string,background=bpy.app.background,models=pairs),indent=2),encoding='utf8')
