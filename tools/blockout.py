"""Blender 4.5 --background --factory-startup --python-exit-code 1 --python tools/blockout.py"""
import bpy, math, json
from pathlib import Path
from mathutils import Vector

root=Path(__file__).resolve().parents[1]
out=root/'local'/'exports'/'Blockouts'
out.mkdir(parents=True,exist_ok=True)
bpy.context.preferences.filepaths.save_version=0
palette={'ink':'17284a','floor':'e8f4ff','white':'ffffff','sun':'ffd447','sea':'318bff','mint':'45d99a','sky':'54dfff','berry':'ff5266','orange':'ff9048','pink':'ff619b','purple':'8454cb','wood':'975437','steel':'697aba'}
def clear():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    global mats,plan
    plan=[]
    mats={}
    for k,v in palette.items():
        m=bpy.data.materials.new(k)
        c=[int(v[i:i+2],16)/255 for i in (0,2,4)]
        m.diffuse_color=(*(pow(x,2.2) for x in c),1)
        mats[k]=m

def finish(n,col,b=.12):
    o=bpy.context.object
    o.name=n
    o.data.materials.append(mats[col])
    if b:
        mod=o.modifiers.new('Rounded edges','BEVEL')
        mod.width=b
        mod.segments=2
        mod.harden_normals=True
    return o

def box(n,x,y,z,w,d,h,c,b=.12,angle=0):
    bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y,z))
    o=bpy.context.object
    o.dimensions=(w,d,h)
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    o.rotation_euler.z=angle
    plan.append((n,x,y,z,w,d,h,c,angle,'box'))
    return finish(n,c,b)

def disk(n,x,y,z,r,h,c,sides=32):
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=r,depth=h,location=(x,y,z))
    plan.append((n,x,y,z,r*2,r*2,h,c,0,'round'))
    return finish(n,c,min(h*.2,.1))

def rod(n,a,b,r,c):
    a,b=Vector(a),Vector(b)
    bpy.ops.mesh.primitive_cylinder_add(vertices=12,radius=r,depth=(b-a).length,location=(a+b)/2)
    bpy.context.object.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
    return finish(n,c,0)

def star(x,y,z,r=2.8):
    vs=[(x+math.sin(i*math.pi/5)*r*(.48 if i%2 else 1),y+depth,z+math.cos(i*math.pi/5)*r*(.48 if i%2 else 1)) for depth in (-.32,.32) for i in range(10)]
    faces=[tuple(reversed(range(10))),tuple(range(10,20))]+[(i,(i+1)%10,(i+1)%10+10,i+10) for i in range(10)]
    m=bpy.data.meshes.new('Star');m.from_pydata(vs,[],faces);m.update()
    ob=bpy.data.objects.new('Star',m);bpy.context.collection.objects.link(ob);ob.data.materials.append(mats['sun'])
    bpy.ops.object.select_all(action='DESELECT')
    ob.select_set(True);bpy.context.view_layer.objects.active=ob
    bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.mesh.normals_make_consistent(inside=False);bpy.ops.object.mode_set(mode='OBJECT')
    be=ob.modifiers.new('Soft bevel','BEVEL');be.width=.10;be.segments=3

def export(name,width,view=(.58,-1,1),focus=(0,0,2)):
    path=out/name
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.export_scene.fbx(filepath=str(path)+'.fbx',use_selection=True,object_types={'MESH'},apply_unit_scale=True,bake_anim=False,axis_forward='-Z',axis_up='Y',use_mesh_modifiers=True)
    sc=bpy.context.scene
    sc.world=bpy.data.worlds.new('Air')
    sc.world.color=(.095,.17,.31)
    bpy.ops.object.camera_add(location=Vector(view)*width+Vector(focus))
    cam=bpy.context.object;cam.rotation_euler=(-Vector(view)).to_track_quat('-Z','Y').to_euler()
    sc.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=width;cam.data.clip_end=600
    sc.render.engine='BLENDER_WORKBENCH'
    sh=sc.display.shading;sh.light='STUDIO';sh.color_type='MATERIAL';sh.background_type='WORLD'
    sh.show_cavity=True;sh.cavity_type='BOTH';sh.show_shadows=True;sh.show_specular_highlight=True
    sc.display.render_aa='8';sc.view_settings.view_transform='Standard'
    sc.render.resolution_x=1400;sc.render.resolution_y=950;sc.render.resolution_percentage=100
    sc.render.filepath=str(path)+'.png'
    bpy.ops.wm.save_as_mainfile(filepath=str(path)+'.blend',compress=True)
    bpy.ops.render.render(write_still=True)
    print('STAR_RUSH_EXPORT',name,len(sc.objects)-1)

def layout(name,w,d,tag,legend):
    scale=1000/w
    a=['<svg xmlns="http://www.w3.org/2000/svg" width="1440" height="980" viewBox="0 0 1440 980"><rect width="1440" height="980" rx="36" fill="#102041"/>',
       f'<text x="62" y="89" fill="#fff" font-family="Arial" font-size="50" font-weight="900" font-style="italic">{tag.upper()}</text><text x="1376" y="84" text-anchor="end" fill="#54dfff" font-family="Arial" font-size="24">STAR RUSH   /   {w} × {d} m   /   01</text>']
    for n,x,y,z,dx,dy,h,c,rot,t in plan:
        if n.startswith('Decor'):continue
        X,Y=564+scale*x,520-scale*y
        dx*=scale;dy*=scale
        style=f'fill="#{palette[c]}" stroke="#17284a" stroke-width="2"'
        if t=='round':a.append(f'<circle cx="{X}" cy="{Y}" r="{dx/2}" {style}/>')
        else:a.append(f'<rect x="{X-dx/2}" y="{Y-dy/2}" width="{dx}" height="{dy}" transform="rotate({-math.degrees(rot)} {X} {Y})" rx="4" {style}/>')
    for s,col in [(-1,'sea'),(1,'berry')]:
        x=564+s*(w/2-6)*scale
        for i in (-1,0,1):
            yy=520-i*(d/2-8)*scale
            a.append(f'<path d="M{x} 520 L{x} {520-i*108} L{x-s*150} {yy} H{564+s*80}" stroke="#{palette[col]}" stroke-width="6" stroke-dasharray="14 8" fill="none"/>')
            a.append(f'<path d="M{564+s*62} {yy} l{s*23} -12 v24Z" fill="#{palette[col]}"/>')
    for j,(c,t) in enumerate([('sea','A · Hồi sinh'),('berry','B · Hồi sinh'),('sky','Đệm nhảy'),('ink','Vật cản'),('sun','Mốc nhận biết')]+legend):
        y=242+j*67
        a.append(f'<rect x="1118" y="{y-22}" width="25" height="25" rx="5" stroke="#fff" fill="#{palette[c]}"/><text x="1158" y="{y}" font-family="Arial" font-size="22" fill="#fff">{t}</text>')
    a.append(f'<path d="M64 907h{scale*10}" stroke="white" stroke-width="6"/><text x="{80+scale*10}" y="914" font-family="Arial" font-size="22" fill="white">10 m</text><text x="1375" y="914" text-anchor="end" font-family="Arial" font-size="22" fill="#c2ddfe">Nét đứt biểu diễn hướng di chuyển dự kiến</text></svg>')
    (out/(name+'.svg')).write_text(''.join(a),encoding='utf-8')

clear()
disk('Base',0,0,.07,.62,.14,'ink')
disk('Halo',0,0,.16,.57,.06,'sky')
disk('Top',0,0,.22,.48,.06,'white')
rod('Stem',(0,0,.24),(0,0,.68),.075,'sea')
star(0,0,1,.52)
export('LeagueBeacon',3.2,(.45,-1,.38),(0,0,.76))
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(out/'LeagueBeacon.fbx'))
assert len([o for o in bpy.context.scene.objects if o.type=='MESH'])==5
print('STAR_RUSH_FBX_ROUND_TRIP 5 meshes')
maps=[('SkyPark','Sky Park',96,64,'sea'),('ToyCity','Toy City',84,60,'mint'),('CandyFactory','Candy Factory',100,64,'pink'),('NeonHarbor','Neon Harbor',108,68,'purple'),('CloudAcademy','Cloud Academy',92,62,'mint')]
for name,tag,w,d,accent in maps:
    clear();W=w/2;D=d/2
    box('Island',0,0,-2,w,d,3,accent,.65)
    box('Track',0,0,-.28,w-.4,d-.4,.56,'floor',.25)
    for s,team in [(-1,'sea'),(1,'berry')]:
        x=s*(W-6)
        box('Spawn',x,0,.03,10,22,.06,team)
        for t in (-1,1):
            box('Gate',s*(W-11),t*7,1.7,2,5,3.4,team)
            box('Deflector',s*(W-16),t*4,1.6,2,8,3.2,'ink')
            box('Cover',s*(W-22),t*12,1.15,5,4,2.3,'ink')
            disk('JumpPad',s*(W-20),t*17,.11,1.8,.22,'sky')
            box('Bumper',s*10,t*7,.68,6,1.5,1.36,'ink',angle=s*t*.28)
        box('DecorFinish',s*(W-11),0,4,2,19,1.25,team)
    legend=[]
    if name=='SkyPark':
        disk('Plaza',0,0,.06,10,.12,'white')
        disk('Fountain',0,0,.85,3.3,1.7,'sun')
        star(0,0,4)
        box('HighBridge',0,22,3.55,38,10,.9,'orange')
        for s in [-1,1]:
            ob=box('Ramp',25*s,22,1.82,12.65,10,.4,'orange')
            ob.rotation_euler.y=s*math.atan(4/12)
            box('Pillar',s*15,22,1.65,3,8,3.3,'ink')
            box('Underpass',s*10,-23,3.4,14,10,.7,'steel')
            for t in [-1,1]:box('Post',s*10,-23+t*4,1.6,2,2,3.2,'ink')
            box('Kiosk',s*20,-18,1.8,6,6,3.6,'ink')
            box('HighBumper',s*8,22,4.7,2,5,1.4,'ink')
            for t in [-1,1]:
                disk('DecorTree',s*34,t*26,2,2.7,4,'mint')
                disk('DecorTree',s*34,t*26,4,2,1.5,'mint')
        for i in range(16):
            def point(a):return (-20+13*math.cos(a),31,16+13*math.sin(a))
            p=point(i*math.pi/8)
            rod('Wheel',p,point((i+1)*math.pi/8),.45,'white')
            rod('Spoke',(-20,31,16),p,.15,'white')
            if i%2==0:box('DecorCab',*p,3,2.4,2.5,['sun','sea','pink','mint'][i//2%4])
        star(-20,30.5,16,3.5)
        for s in [-1,1]:rod('Strut',(-20,31,16),(-20+s*6,31,0),.6,'sea')
        for i in range(32):
            def slide(j):return (25+6*math.cos(j*.29),27+4*math.sin(j*.29),16-j*.45)
            rod('Slide',slide(i),slide(i+1),1.1,'orange')
        legend=[('orange','Cầu cao +4 m'),('steel','Mái hầm +3 m')]
    elif name=='ToyCity':
        disk('Drum',0,0,.8,5,1.6,'sun')
        for s in [-1,1]:
            box('Race',0,22*s,.05,46,6,.1,'orange')
            for i in range(4):
                x,y=s*(4+i*5),s*(13 if i%2 else -13)
                box('Brick',x,y,2.2,5,5,4.4,'mint')
                for j in [-1,1]:disk('DecorStud',x+j,y,4.7,.8,.6,'mint')
        legend=[('orange','Đường đua'),('mint','Khối ghép')]
    elif name=='CandyFactory':
        box('Cocoa',0,0,.04,9,62,.08,'wood')
        for y in [-22,0,22]:box('Wafer',0,y,.14,15,9,.25,'sun')
        for s in [-1,1]:
            box('Belt',18*s,0,.06,6,45,.12,'pink')
            for t in [-1,1]:
                disk('Mixer',10*s,14*t,3.5,4,7,'mint')
                disk('DecorLid',10*s,14*t,7.4,4.3,.8,'pink')
        legend=[('pink','Băng chuyền'),('wood','Sông ca cao')]
    elif name=='NeonHarbor':
        box('Dock',0,0,.06,18,60,.12,'purple')
        box('Ship',0,-24,1,28,7,2,'sun')
        for s in [-1,1]:
            for i in range(5):
                box('Cargo',s*(10+6*(i%3)),s*(13+i%2*8) if i<3 else -s*(13+(i-3)*8),2,5,6,4,'orange' if i%2 else 'purple')
            box('Crane',s*28,-s*24,7,2,3,14,'sun')
            box('Boom',s*22,-s*24,14,15,2,2,'sun')
        legend=[('purple','Cầu tàu'),('orange','Container')]
    else:
        box('Court',0,0,.04,21,13,.08,'orange')
        for s in [-1,1]:
            box('Garden',0,24*s,.1,44,6,.2,'mint')
            box('Lab',s*14,15,3.5,10,9,7,'steel')
            box('Library',s*14,-15,3.5,10,9,7,'steel')
            box('Glass',14*s,0,5,4,22,.6,'sun')
        legend=[('orange','Sân bóng'),('mint','Vườn'),('steel','Khối học')]
    layout(name,w,d,tag,legend)
    (out/(name+'.json')).write_text(json.dumps(plan,indent=1),encoding='utf-8')
    if name=='SkyPark':
        export(name,146,focus=(0,0,8))
    else:
        export(name,128 if w<=96 else 142)
