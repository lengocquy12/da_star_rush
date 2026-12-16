"""Offline FBX round-trip checks. Optionally render pose sheets with -- --sheets."""
from pathlib import Path
import json
import sys
import bpy
from mathutils import Vector

BASE = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(BASE / "tools"))
from nova_motion import FRAMES, DIRECTIONS
from nova import SLOTS, CHECK, studio, look


def inspect():
    bpy.ops.wm.open_mainfile(filepath=str(BASE/"design/Characters/Nova.blend"), load_ui=False)
    original, = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    assert len(original.data.bones) == 31
    assert set(FRAMES) == {a.name.split('|')[-1] for a in bpy.data.actions}
    assert all(not o.data.validate() for o in bpy.context.scene.objects if o.type == 'MESH')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.fps = 60
    bpy.ops.import_scene.fbx(filepath=str(BASE/"UnityProject/Assets/_Project/Art/Characters/Nova.fbx"), colors_type="SRGB", anim_offset=0.)
    mesh, = [o for o in scene.objects if o.type=="MESH"]
    rig, = [o for o in scene.objects if o.type=="ARMATURE"]
    actions = {a.name.split("|")[-1]:a for a in bpy.data.actions}
    print("Actions:", [a.name for a in actions.values()])
    print("Channels:", [m.name for m in mesh.data.materials])
    print("Rig:",rig.name,rig.scale,list(rig.data.bones.keys()))
    assert set(actions)==set(FRAMES),set(actions)^set(FRAMES)
    assert {m.name for m in mesh.data.materials}=={"Nova"+s+"_FFFFFF" for s in SLOTS}
    assert len(mesh.data.color_attributes)==1
    assert mesh.find_armature()==rig and len(rig.data.bones)==31
    tree = {b.name:b.parent.name if b.parent else None for b in rig.data.bones}
    for side in "LR":
        for nodes in (("Shoulder","UpperArm","LowerArm","Hand"),
                      ("UpperLeg","LowerLeg","Foot","Toe")):
            for parent,child in zip(nodes,nodes[1:]):
                assert tree[child+side]==parent+side
    total = [sum(g.weight for g in v.groups) for v in mesh.data.vertices]
    assert min(total)>.9999 and max(total)<1.0001
    data = dict(points=len(total),triangles=len(mesh.data.loop_triangles),hierarchy=tree,
                materials=[m.name for m in mesh.data.materials],takes={})
    print("frame rate",scene.render.fps)
    rig.data.pose_position="REST"
    bpy.context.view_layer.update()
    print("height",mesh.dimensions.z)
    assert 1.694<mesh.dimensions.z<1.71
    rig.data.pose_position="POSE"
    # FBX stores a joint position, not the arbitrary display length of Root.
    # Blender's reader extends Root to its only child, then auto-connects Hips.
    # Restore the author's disconnected joint so Blender evaluates the
    # translation channels already imported from the file.
    if rig.data.bones["Hips"].use_connect:
        print("Restoring disconnected Hips parent link after FBX import")
        bpy.context.view_layer.objects.active=rig
        bpy.ops.object.mode_set(mode='EDIT')
        rig.data.edit_bones["Hips"].use_connect=False
        bpy.ops.object.mode_set(mode='OBJECT')
    for name,action in actions.items():
        rig.animation_data.action=action
        rig.animation_data.action_slot=action.slots[0]
        first,last=map(round,action.frame_range)
        duration=(last-first)/scene.render.fps
        assert abs(duration-FRAMES[name]/60)<.001, (name,first,last)
        samples = []
        for f in range(first,last+1):
            scene.frame_set(f)
            samples.append({b.name:(rig.matrix_world @ b.matrix).copy() for b in rig.pose.bones})
        hips = [x["Hips"].translation.z for x in samples]
        root_error=max((x["Root"].translation-samples[0]["Root"].translation).length for x in samples)
        assert root_error<.0001
        stats=dict(seconds=round(duration,5),min_hip=round(min(hips),3),max_hip=round(max(hips),3))
        if name.startswith(("Run","Walk","Idle")) and name!="RunLand" or name in ("Air","Fall","Sprint"):
            diff=max(abs(m[i][j]-samples[-1][k][i][j])
                     for k,m in samples[0].items() for i in range(3) for j in range(4))
            assert diff<.001,(name,diff)
            stats["loop_error"]=round(diff,6)
        if (name.startswith(("Run","Walk")) and name!="RunLand") or name=="Sprint":
            walking=name.startswith("Walk")
            speed=2.5 if walking else 7.5 if name=="Sprint" else 5.5
            tag=name[4:] if walking else "F" if name=="Sprint" else name[3:]
            x,y=Vector(DIRECTIONS[tag]).normalized()
            desired=Vector((x,-y,0))*speed/scene.render.fps
            errors=[]
            contact=(.23-.075*abs(x) if walking else .14 if name=="Sprint" else .15-.039*abs(x))
            for f,(m,n) in enumerate(zip(samples,samples[1:])):
                for key,shift in (("FootL",.5),("FootR",0.)):
                    a,b = m[key].translation,n[key].translation
                    if all(abs(((f+j)/(last-first)+shift)%1.-.5)<=contact for j in (0.,1.)):
                        slip = (b-a+desired)
                        errors.append(Vector((slip.x,slip.y)).length)
            stats["max_support_ankle_error_mm_per_frame"]=round(max(errors)*1000,4)
            assert max(errors)<.0001,(name,max(errors))
        print(name,stats)
        data["takes"][name]=stats
    CHECK.mkdir(exist_ok=True,parents=True)
    (CHECK/"nova-check.json").write_text(json.dumps(data,indent=2))
    return mesh,rig,actions


def poses(model,rig,actions,name,view,clips):
    sc=bpy.context.scene
    camera=studio()
    look(camera,view,.83)
    side=camera.rotation_euler.to_quaternion() @ Vector((1,0,0))
    sc.display.shading.show_backface_culling=True
    sc.display.render_aa='5'
    sc.render.resolution_x=2240
    sc.render.resolution_y=490*len(clips)
    width=1.46
    count=len(clips[0][1])
    camera.data.ortho_scale=width*count
    frozen=[]
    for row,(key,frames) in enumerate(clips):
        rig.animation_data.action=actions[key]
        rig.animation_data.action_slot=actions[key].slots[0]
        start,end=map(round,actions[key].frame_range)
        for idx,phase in enumerate(frames):
            sc.frame_set(round(start+(end-start)*phase))
            graph=bpy.context.evaluated_depsgraph_get()
            baked=bpy.data.meshes.new_from_object(model.evaluated_get(graph))
            obj=bpy.data.objects.new("Frame",baked)
            sc.collection.objects.link(obj)
            obj.matrix_world=model.matrix_world
            obj.location += side*(idx-(count-1)*.5)*width
            obj.location.z += ((len(clips)-1)*.5-row)*1.92
            frozen.append(obj)
    model.hide_render=True
    sc.render.filepath=str(CHECK/(name+".png"))
    bpy.ops.render.render(write_still=True)
    for obj in frozen:
        data=obj.data
        bpy.data.objects.remove(obj,do_unlink=True)
        bpy.data.meshes.remove(data)
    model.hide_render=False


mesh,rig,actions=inspect()
if "--sheets" in sys.argv:
    phases=[i/6 for i in range(6)]
    poses(mesh,rig,actions,"side",(1.,-.3,.02),[(k,phases) for k in ["WalkF","RunF","Sprint"]])
    poses(mesh,rig,actions,"rear",(.07,1.,.095),[(k,phases) for k in ["RunF","RunL","RunBL"]])
    poses(mesh,rig,actions,"poses",(.67,-1.,.06),[
        ("Idle",[0,.21,.33,.44,.61,.81]),("Dodge",phases),("Knockout",[0,.25,.48,.65,.8,1])])
