"""Render unretouched orthographic proofs directly from the rigged Blender sources."""
from pathlib import Path
import bpy,sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
from nova import studio,look
root=Path(__file__).resolve().parents[1]
dest=root/'TestResults/Looks51'
dest.mkdir(exist_ok=True,parents=True)
contact=root/'evidence/Phase05'
contact.mkdir(exist_ok=True,parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
cam=studio()
sc=bpy.context.scene
sc.world=bpy.data.worlds.new('Daylight')
sc.world.color=(.08,.15,.30)
sc.render.resolution_x=560
sc.render.resolution_y=810
sc.display.render_aa='8'
sc.render.image_settings.file_format='PNG'
avatars=[]
for i,name in enumerate(['Nova','Pixie','Bolt','NYX','Lyra']):
    for j,sex in enumerate(('M','F')):
        key=name+sex
        with bpy.data.libraries.load(str(root/'design/League'/(key+'.blend'))) as (src,dst):
            dst.objects=src.objects
        mesh,=[o for o in dst.objects if o.type=='MESH']
        rig,=[o for o in dst.objects if o.type=='ARMATURE']
        assert len(rig.data.bones)==31 and len(mesh.data.materials)==6 and len(mesh.data.vertices)>5000
        assert all(abs(sum(g.weight for g in v.groups)-1)<.001 for v in mesh.data.vertices)
        print('CHECK',key,len(mesh.data.vertices),len(mesh.data.polygons),flush=True)
        for obj in [rig,mesh]:sc.collection.objects.link(obj)
        for label,ang in [('front',(0,-1,0)),('back',(0,1,0)),('side',(1,0,0))]:
            look(cam,ang,.90)
            cam.data.ortho_scale=1.93
            sc.render.filepath=str(dest/(key+'-'+label+'.png'))
            bpy.ops.render.render(write_still=True)
        mesh.hide_render=True
        avatars.append((mesh,rig,i,j))
for mesh,rig,i,j in avatars:
    mesh.hide_render=False
    rig.location.x=(i-2)*1.25
    rig.location.z=(.5-j)*1.97
    rig.rotation_euler.z=.24 if i<2 else -.24 if i>2 else 0
look(cam,(0,-1,0),.90)
cam.data.ortho_scale=6.36
sc.render.resolution_x=2560
sc.render.resolution_y=1640
sc.render.filepath=str(contact/'Lineup.png')
bpy.ops.render.render(write_still=True)
print('SHEET PASS 10 rigs, 30 views',flush=True)
