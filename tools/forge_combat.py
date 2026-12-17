"""Blender 4.5 background generator. Units are metres, +Z forward in game.
Run with blender -b --factory-startup -P tools/forge_combat.py
Each model has a Grip origin and Forward/Up reference sockets for FBX axis conversion.
"""
from pathlib import Path
from math import sin, cos, tau, pi
import bpy
from mathutils import Vector
root = Path(__file__).resolve().parents[1]
source = root/'design'/'Combat'
out = root/'UnityProject/Assets/_Project/Resources/Combat'
for folder in source, out:
    folder.mkdir(exist_ok=True, parents=True)
ink, boot, blue, snow, ice = '111F48', '273F78', '1664E6', 'F8FBFF', '9CCDFD'
gold, sun, mint, glow, pink = 'FF9A1F', 'FFE654', '24F5FF', 'E7FFFF', 'FF4278'
violet, grape, coral = '9454FF','4C2AC3','FF6740'
verts, faces, rgba = [], [], []

def pt(p, color):
    x,y,z = p
    verts.append((x,-z,y))
    rgb=[v/255 for v in bytes.fromhex(color)]
    rgba.append((*rgb, .05 if color in (mint,glow,sun) else 1))
    return len(verts)-1

def shell(center, profile, color, axis=(0,0,1), n=24, wide=1, shape=1):
    if far:
        n=min(n,9)
        if len(profile)>6:profile=profile[::2]
    # Revolve a profile, with adjustable section from elliptical to rounded square.
    z=Vector(axis).normalized()
    x=Vector((0,1,0) if abs(z.y)<.9 else (0,0,1)).cross(z).normalized()
    y=z.cross(x)
    last=None
    def power(a):return (abs(a)**shape)*(1 if a>=0 else -1)
    for h,r in profile:
        c=Vector(center)+h*z
        row=[pt(c+r*(power(cos(i*tau/n))*wide*x+power(sin(i*tau/n))*y),color) for i in range(n)]
        if last is None: faces.append(row[::-1])
        else:
            for i in range(n):faces.append((last[i-1],last[i],row[i],row[i-1]))
        last=row
    faces.append(last)

def ball(p,s,col,n=16,shape=1):
    a,b,c=s
    shell(p, [(c*sin(t),b*cos(t)) for t in [pi*(i/10-.5)*.985 for i in range(11)]], col, n=n, wide=a/b, shape=shape)

def ring(p,r,d,c,axis=(0,0,1),n=20):
    shell(p,[(-d*.5,.88*r),(-d*.32,r),(d*.32,r),(d*.5,.88*r)],c,axis,n)

def badge(p,r,axis):
    a=Vector(axis).normalized()
    x=Vector((0,1,0)).cross(a).normalized()
    y=a.cross(x)
    for off,size,color in [(0,1,ink),(.003,.87,gold),(.006,.73,sun)]:
        center=Vector(p)+a*off
        idx=pt(center+a*.009,color)
        row=[pt(center+(x*sin(t*pi/5)+y*cos(t*pi/5))*r*size*(.53 if t%2 else 1),color) for t in range(10)]
        for i in range(10):faces.append((idx,row[i],row[i-1]))

def export(name):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    paint=mesh.color_attributes.new(name='Enamel',type='BYTE_COLOR',domain='POINT')
    paint.data.foreach_set("color_srgb",[v for row in rgba for v in row])
    for f in mesh.polygons:f.use_smooth=len(f.vertices)==4
    ob=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(ob)
    mat=bpy.data.materials.new('Lacquer')
    mat.use_nodes=True
    tree=mat.node_tree
    tint=tree.nodes.new('ShaderNodeVertexColor')
    tint.layer_name='Enamel'
    tree.links.new(tint.outputs['Color'],tree.nodes['Principled BSDF'].inputs['Base Color'])
    ob.data.materials.append(mat)
    for title,p in [('Forward',(0,-1,0)),('Up',(0,0,1))]:
        o=bpy.data.objects.new(title,None)
        o.location=p
        o.empty_display_size=.025
        bpy.context.collection.objects.link(o)
    bpy.ops.wm.save_as_mainfile(filepath=str(source/(name+'.blend')),compress=True,copy=True)
    bpy.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),axis_forward='-Z',axis_up='Y',
        apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',colors_type='SRGB',
        object_types={'MESH','EMPTY'},use_triangles=True,bake_anim=False,path_mode='STRIP')
    print('FORGE',name,len(verts),'vertices',sum(len(f)-2 for f in faces),'triangles')
    verts.clear();faces.clear();rgba.clear()

def grip():
    axis=(0,1,.17)
    shell((0,0,0),[(-.111,.036),(-.10,.043),(.061,.041),(.077,.055)],boot,axis,16,.74,.5)
    for y,col in [(-.095,blue),(-.08,sun),(.065,gold)]:
        ring((0,y,.17*y),.043,.014,col,axis)

def pulse():
    grip()
    shell((0,.113,0),[(-.118,.039),(-.094,.082),(-.045,.102),(.084,.1),(.155,.084),(.188,.07)],snow,n=24,wide=.84,shape=.68)
    for z,r,d,c in [(-.09,.071,.055,blue),(-.119,.054,.018,ink),(-.13,.035,.015,mint),(.159,.084,.047,blue),
                    (.195,.069,.068,boot),(.212,.077,.013,mint),(.236,.088,.035,gold),(.269,.108,.062,blue),
                    (.303,.104,.025,snow),(.323,.088,.021,ink),(.335,.077,.012,mint),(.342,.058,.01,blue),(.35,.042,.017,glow)]:
        ring((0,.113,z),r,d,c)
    for i in range(6):
        t=i*pi/3
        ball((.103*cos(t),.113+.103*sin(t),.272),(.01,.01,.024),mint,8)
    ball((0,.206,.015),(.039,.035,.104),blue)
    ball((0,.232,.015),(.02,.014,.07),mint)
    for sign in (-1,1):
        axis=(sign,0,0)
        ring((.079*sign,.114,.021),.076,.027,boot,axis)
        ring((.094*sign,.114,.021),.067,.015,blue,axis)
        badge((.103*sign,.114,.021),.061,axis)
        for j in range(3):ball((.081*sign,.117,.105+.015*j),(.009,.028,.006),mint,8)
    export('Pulse')

def bot():
    # Cloud courier with two tiny stabiliser pods and signal whiskers.
    ball((0,0,0),(.51,.433,.405),snow,24,.83)
    ball((0,-.028,.214),(.482,.316,.236),blue,24,.8)
    ball((0,-.008,.238),(.455,.29,.235),ink,24,.78)
    for sign in (-1,1):
        axis=(sign,0,0)
        for x,r,d,c in [(.45,.208,.129,boot),(.512,.195,.094,blue),(.563,.153,.033,gold),(.58,.108,.035,mint)]:
            ring((x*sign,.001,-.028),r,d,c,axis,16)
        ball((sign*.314,-.118,.419),(.051,.019,.023),pink,10)
        ring((sign*.355,.357,0),.027,.268,ink,(sign*.56,1,0),10)
        ball((sign*.426,.484,0),(.06,.06,.06),sun,10)
        ball((sign*.378,.42,0),(.068,.124,.066),blue,10)
    for y,r,d,c in [(-.38,.265,.117,blue),(-.447,.209,.062,ink),(-.489,.164,.046,mint)]:
        ring((0,y,0),r,d,c,(0,1,0),16)
    badge((0,.307,.286),.087,(0,.35,1))
    ball((0,-.078,.468),(.035,.021,.009),mint,10)
    export('PipFar' if far else 'Pip')

import sys
far='--lod' in sys.argv
if __name__!='__main__':pass
elif far:
    bot()
elif '--extra' not in sys.argv:
    pulse()
    bot()


def bubble():
    grip()
    ball((0,.122,.062),(.124,.135,.199),violet,24,.87)
    for z,r,d,c in [(-.09,.084,.074,grape),(-.13,.053,.04,mint),(.106,.141,.073,snow),
                    (.151,.137,.023,gold),(.17,.123,.03,ink),(.196,.131,.036,pink),
                    (.222,.146,.042,snow),(.249,.135,.024,violet),(.261,.108,.026,mint),(.27,.093,.014,grape)]:
        ring((0,.123,z),r,d,c)
    ball((0,.123,.273),(.082,.082,.065),mint)
    for j in range(8):
        t=j*pi/4
        ball((cos(t)*.133,.123+sin(t)*.133,.205),(.028,.028,.047),sun if j%2 else mint,12)
    for sign in (-1,1):
        ball((sign*.113,.118,.011),(.042,.094,.094),grape)
        ball((sign*.132,.118,.011),(.039,.081,.081),pink)
        badge((.173*sign,.118,.011),.072,(sign,0,0))
    ball((0,.269,-.01),(.065,.066,.064),mint)
    ball((-.03,.298,-.044),(.019,.017,.018),glow,10)
    export('Bubble')

def glove():
    for z,r,d,c in [(-.097,.087,.055,ink),(-.073,.098,.033,gold),(-.048,.085,.055,mint),
                    (-.007,.103,.065,boot),(.03,.106,.063,coral)]:
        ring((0,0,z),r,d,c)
    ball((0,.012,.048),(.123,.105,.113),gold,20,.65)
    for j in range(4):
        x=(j-1.5)*.054
        ball((x,.022,.109),(.033,.079,.065),coral,12,.54)
        ball((x,.034,.134),(.03,.071,.055),snow,12,.62)
        ball((x,.047,.181),(.024,.021,.014),sun,10)
    ball((.078,-.061,.114),(.05,.049,.069),snow)
    for s in (-1,1):
        ring((s*.108,.004,.022),.067,.035,ink,(s,0,0))
        badge((s*.128,.004,.022),.058,(s,0,0))
    ring((0,.11,.035),.066,.032,boot,(0,1,0))
    ring((0,.129,.035),.05,.025,mint,(0,1,0))
    export('Glove')

if __name__=='__main__' and not far and '--first' not in sys.argv:
    bubble()
    glove()
