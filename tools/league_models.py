"""Blender 4.5. Author the ten rigged league skins, keeping Nova source untouched."""
import math, sys, bpy
from pathlib import Path
repo=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(repo/'tools'))
from nova import (V,X,Y,Z,RGB,LIMBS,make_rig,bind_mesh,portrait,hairstyle,phones,torso,
                  arm,leg,sneaker,backpack,loft,ball,sweep,star,tube,panel,studio,look,
                  points,faces,colors,skin,smooth,materials)
out=repo/'UnityProject/Assets/_Project/Resources/League'
src=repo/'design/League'
for directory in out,src: directory.mkdir(parents=True,exist_ok=True)
stock=RGB.copy()
palettes={
'Nova':{},
'Pixie':dict(hair='E62D86',shadow='991354',shine='FFA5D5',teal='FFE689',jacket='9437CB',skin='FFC097',scarf='592270',fold='441260',light='E994FF',blue='CD4CF8',azure='EB4DDB',ocean='21665A',neon='41FFCA',eye='9731C0',sky='FF93F7',pearl='CDFFF6'),
'Bolt':dict(hair='40242C',shadow='251822',shine='90524A',skin='A75532',ear='763221',nose='BE6740',cheek='BC4F30',scarf='FFC11E',fold='BE6817',jacket='404050',suit='2C2639',pearl='FFB912',silver='E17D0D',azure='FC9412',blue='FFB319',ocean='69330C',neon='75EAE6',eye='A0471D',sky='FFC137',glove='3A3542'),
'NYX':dict(hair='E8DFEE',shadow='827796',shine='FFFFFE',teal='FF263E',skin='FFD1B5',scarf='E31837',fold='880E2C',light='F5354A',jacket='28263E',shade='48405B',suit='151327',pearl='38364D',silver='565368',azure='9D163F',blue='CD1730',ocean='242239',neon='FF3841',eye='D70025',sky='FF6368',glove='20182C',piping='FF3058',gold='F74349'),
'Lyra':dict(hair='E4FAFF',shadow='53BEB8',shine='FFFFFF',teal='22E7D4',skin='FFD4AA',jacket='128D8A',scarf='FCF1CC',fold='1C9A94',light='FBC253',blue='01AC99',azure='10A693',ocean='06655D',neon='9CFFF4',eye='047D75',sky='2DFAD8',piping='FFD447',suit='18323D')}
def curl(x,y,z,r,b='Head'):
    ball((x,y,z),(r,r*.91,r),'hair',b,10,6)
    ball((x-6,y-r*.74,z+r*.47),(r*.56,r*.18,r*.20),'shine',b,8,4)

def cut(name,girl):
    kind='Head'
    if name=='Bolt':
        ball((0,13,1480),(190,177,147),'shadow',kind,24,14)
        for j in range(3):
            for i in range(14):
                a=(i+j*.42)*math.pi/7
                curl((156-31*j)*math.sin(a),(153-28*j)*math.cos(a),1538+j*48+math.cos(a*3)*13,48+5*j)
        if girl:
            for s in (1,-1):
                ball((s*159,10,1620),(77,73,69),'gold',kind)
                for i in range(9):
                    a=i*2.4
                    curl(s*(190+math.cos(a)*52),25+math.sin(a)*55,1686+math.sin(a*3)*36,51,'Hair')
        return
    if not girl and name!='NYX':
        hairstyle()
    else:
        ball((0,28,1482),(202,197,175),'hair',kind,26,16)
        for i in (-1,1):
            for j in range(4):
                z=1230 if name in ('NYX','Lyra') and girl else 1338
                sweep([(i*91,45,1592,59),(i*(148+8*j),106-j*54,1510,61),
                       (i*(168+9*j),117-j*62,1391,49),(i*(179+9*j),108-j*59,z+49,35),
                       (i*(213-14*j),86-j*60,z+27*j,1)],'hair',kind,-Y,10,3)
        for j in range(5):
            x=-115+j*51
            sweep([(x*.41,-57,1612,50,47),(x,-145,1555,56,34),
                   (x-24,-176+abs(x)*.21,1491,31,22),(x-67,-181+abs(x)*.23,1426+(j%3)*17,1,1)],
                  'hair','Fringe',-Y,10,3)
        sweep([(92,-105,1583,9),(74,-182,1535,14),(28,-194,1473,2)],'teal','Fringe',-Y,8,3)
    if girl and name in ('Pixie','Nova'):
        for s in ((1,-1) if name=='Pixie' else (1,)):
            ball((s*140,83,1600),(67,77,71),'gold','Hair')
            sweep([(s*131,73,1585,47),(s*219,135,1680,92),(s*321,147,1634,91),
                   (s*347,139,1501,71),(s*399,91,1446,34),(s*426,52,1481,1)],'hair','Hair',-Y,14,4)
            sweep([(s*171,80,1642,9),(s*229,58,1697,29),(s*315,58,1651,8),(s*343,73,1575,1)],'shine','Hair',-Y,9,3)
            star((s*159,-4,1611),52,'Hair')
    if name=='NYX':
        # An open, angular cowl, separated from the face aperture.
        ball((0,110,1464),(258,201,246),'suit','Head',20,11)
        for s in (1,-1):
            path=[(0,-89,1713,38),(s*124,-73,1662,66),(s*218,-53,1533,78),
                  (s*243,-42,1449,76),(s*192,3,1291,92),(s*137,92,1231,63)]
            sweep(path,'suit','Head',Y,10,3,.76)
            sweep([(x,y-57,z-30,w*.16) for x,y,z,w in path],'fold','Head',Y,8,3)
        star((0,-141,1683),28,kind,mat='scarf')
    if name in ('Pixie','Lyra'):
        star((156,-138,1507),45,kind)
    if girl:
        for s in (1,-1):ball((s*177,-56,1315),(12,12,26),'gold','Head')

def accents(name,s,side):
    foot='Foot'+side
    if name=='Pixie':
        for i in range(4):
            w=(s*174,38-i*56,35)
            ball(w,(21,31,31),'ocean',foot)
            ball((w[0]+s*16,w[1],35),(9,23,23),'neon',foot)
        panel((s*187,-47,78),236,23,19,8,'neon',foot,s*X)
        for i in range(3):
            sweep([(s*58,161,1023,7),(s*(76+24*i),164,1285,7)],'gold','Chest')
            sweep([(s*(76+24*i),164,1270,12),(s*(93+24*i),164,1343,1)],'neon','Chest')
    if name=='Bolt':
        b='UpperArm'+side
        ball((s*213,4,1103),(117,125,98),'gold',b,14,9)
        panel((s*291,-19,1101),147,54,34,14,'trim',b,s*X)
        star((s*234,-121,1102),44,b,mat='polish')
        b='Hand'+side
        ball((s*315,-45,756),(134,131,149),'trim',b,16,10)
        for j in range(4):
            ball((s*354,21-j*48,720),(111,34,97),'gold',b)
        ball((s*282,-156,786),(67,58,85),'gold',b)
        ball((s*310,-26,839),(138,133,37),'neon',b)
        star((s*461,-44,759),46,b,s*X)
    if name in ('Lyra','NYX'):
        mat='jacket' if name=='Lyra' else 'scarf'
        path=[(s*98,102,979,62,21),(s*164,129,821,77,19),(s*215,176,639,80,16),
              (s*270,201,496,66,13),(s*293,260,376,3,2)]
        if name=='NYX':path=[(s*60,85,1210,41,10),(s*98,185,1081,63,12),(s*166,262,976,41,11),(s*238,289,813,54,12),(s*311,399,704,1,1)]
        sweep(path,mat,'Spine',Y,10,3)
        sweep([(x+s*w*.87,y+6,z,6) for x,y,z,w,d in path],'gold','Spine',Y,7,3)
        star((s*220,201,637),37,'Spine',Y) if name=='Lyra' else None
        if name=='Lyra':star((s*135,-111,1080),31,'Chest')

def build(name,girl):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version=0
    for arr in points,faces,colors,skin,smooth,materials:arr.clear()
    RGB.update(stock)
    for k,v in palettes[name].items():RGB[k]=V([int(v[i:i+2],16)/255 for i in (0,2,4)])
    if name=='Lyra' and girl: RGB['hair']=V((.69,.96,.92))
    rig=make_rig()
    portrait()
    cut(name,girl)
    if name=='Nova':phones()
    torso()
    if name=='Nova':backpack()
    else:star((0,125,1092),69,'Chest',Y)
    loft([(751,51,66),(767,96,81),(781,143,94),(826,149,100),(866,136,99),(882,124,86)],'suit','Hips',24)
    for s,side in LIMBS:
        arm(s,side)
        old=RGB['skin']
        if name!='Nova':RGB['skin']=RGB['suit']
        leg(s,side)
        RGB['skin']=old
        sneaker(s,side)
        accents(name,s,side)
    from star_style import detailing
    detailing(name,girl)
    bind_mesh(rig)
    cam=studio()
    look(cam,(.22,-1,.09),1.436)
    cam.data.ortho_scale=.723
    sc=bpy.context.scene
    sc.render.resolution_x=sc.render.resolution_y=256
    key=name+('F' if girl else 'M')
    sc.render.filepath=str(out/(key+'.png'))
    bpy.ops.wm.save_as_mainfile(filepath=str(src/(key+'.blend')),compress=True,copy=True)
    bpy.ops.export_scene.fbx(filepath=str(out/(key+'.fbx')),use_selection=True,object_types={'MESH','ARMATURE'},
        axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',add_leaf_bones=False,
        colors_type='SRGB',use_mesh_modifiers=True,use_triangles=True,bake_anim=False,path_mode='STRIP')
    assert len(rig.data.bones)==31 and len(points)>5000
    print('LEAGUE',key,len(points),len(faces),flush=True)
    bpy.ops.render.render(write_still=True)
for hero in palettes:
    for female in (False,True):build(hero,female)
