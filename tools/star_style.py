"""Star Rush 0.5. Geometry dimensions in millimetres, same bind pose as Nova."""
import math
from nova import LIMBS,X,Y,Z,V,ball,sweep,panel,star,tube,joint,points,skin

def detailing(name, girl):
    for s,side in LIMBS:
        hand='Hand'+side
        cuff=joint('LowerArm'+side,hand,lambda p:(852-p.z)/68)
        # Three raised grip lugs, angular wrist trim and articulated clasp.
        if name!='Bolt':
            for i in range(3):
                panel((s*351,-43+i*24,748+i*3),18,31,10,6,'silver' if i==1 else 'trim',hand,s*X)
            sweep([(s*301,-21,833,54,55),(s*305,-23,818,59,56),(s*305,-24,809,57,55)],'gold',cuff,Y,14)
            star((s*361,-24,822),19,hand,s*X,mat='ice')
        # Split, tapered temple-locks with a nested highlight.
        if name not in ('Bolt','NYX'):
            x=167 if name!='Lyra' else 184
            z=1266 if girl else 1350
            sweep([(s*x,-35,1544,29,35),(s*(x+8),-95,1441,27,26),
                   (s*(x-4),-104,z+36,17,12),(s*(x+6),-116,z,1,1)],'hair','Fringe',-Y,9,3)
        if name=='Nova':
            # Chevron scarf tails sit to either side of the backpack.
            strap=joint('Chest','Spine',lambda p:(1130-p.z)/230)
            sweep([(s*118,82,1216,35,21),(s*169,143,1177,40,15),
                   (s*199,181,1082,29,13),(s*201,239,1020,23,9),(s*232,245,971,1,1)],'scarf',strap,Y,10,3)
            tube([(s*148,142,1197),(s*185,178,1133),(s*197,210,1064),(s*215,252,1014)],5,'polish',strap,X,7,3)
            if girl:
                sweep([(s*29,91,1618,30),(s*63,231,1700,49),(s*134,269,1592,40),
                       (s*154,227,1448,1)],'shadow','Hair',-Y,10,4)
            star((s*207,-92,1096),33,'UpperArm'+side,-Y,mat='gold')
        if name=='Pixie':
            if not girl:
                for j in range(3):
                    sweep([(s*108,51+j*32,1565,33),(s*170,94+j*35,1585-34*j,45),
                           (s*(242-j*19),114+j*22,1526-47*j,1)],'hair','Hair',-Y,10,3)
            b='Foot'+side
            # Skate fins and anodised hub caps.
            for i in range(2):
                sweep([(s*178,3,96+i*26,11),(s*181,86,89+i*37,24),
                       (s*174,154-i*17,135+i*34,1)],'neon' if i else 'ocean',b,X,8,3)
            for j in range(4):
                ball((s*200,38-56*j,35),(6,10,10),'gold',b,8,4)
            panel((s*109,133,1089),46,168,29,16,'trim','Chest',Y)
            star((s*105,155,1068),27,'Chest',Y,mat='neon')
        if name=='Bolt':
            b='UpperArm'+side
            for i in range(3):
                panel((s*254,112-i*4,1119-25*i),98-i*9,16,18,7,'trim',b,Y)
            for i in range(2):
                sweep([(s*330,-38,827+i*46,108,111),(s*336,-39,842+i*46,136,135),
                       (s*327,-34,856+i*46,130,127)],'brass' if i else 'polish',hand,Y,14)
            for j in range(3):
                panel((s*395,83,777-j*38),74,28,27,9,'ocean',hand,Y)
                panel((s*395,99,777-j*38),55,12,6,4,'neon',hand,Y)
            if not girl:
                tube([(s*186,-24,1486),(s*196,21,1499),(s*181,81,1510)],6,'polish','Head',Z,6,3)
        if name=='NYX':
            # Recessed visor piping, ruby fastener and asymmetrical silver fringe.
            tube([(0,-125,1718),(s*120,-142,1661),(s*212,-132,1544),
                  (s*234,-138,1370),(s*202,-121,1254)],9,'scarf','Head',Y,8,4)
            star((s*218,-154,1354),29,'Head',-Y,mat='silver')
            for j in range(3 if girl else 1):
                sweep([(s*137,-109,1520,32),(s*157,-108-j*13,1430,26),
                       (s*(132+j*13),-138,1250+32*j if girl else 1393,1)],'hair','Fringe',-Y,10,3)
            tube([(s*61,304,1515),(s*120,293,1461),(s*161,258,1431)],6,'scarf','Head',X,7,3)
            star((0,312,1476),44,'Head',Y,mat='teal') if s>0 else None
        if name=='Lyra':
            for j in range(3):
                sweep([(s*88,88,1160,25),(s*(118+j*22),130,1082,39,15),
                    (s*(161+j*35),185,1099+j*66,20,11),(s*(182+j*42),195,1114+j*75,1,1)],
                    'polish' if j==0 else 'pearl','Chest',Y,9,3)
            for j in range(2):
                tube([(s*(69+j*24),-102,977),(s*(111+j*30),-113,902),
                      (s*(140+j*32),-54,793),(s*(187+j*25),61,692)],5,'gold','Spine',Y,7,3)
            if not girl:
                sweep([(s*95,-35,1623,41),(s*141,101,1671,56),(s*179,230,1593,4)],'hair','Hair',Y,10,4)
    if name=='Lyra':
        for j in range(3):
            angle=j*math.tau/3
            ball((math.sin(angle)*78,167,1040+math.cos(angle)*78),(25,24,25),'neon','Chest')
        path=[(math.sin(i*math.pi/12)*78,166,1040+math.cos(i*math.pi/12)*78) for i in range(25)]
        tube(path,8,'gold','Chest',Y,7,2)
    # Blend the coat hems at the pelvis, separately from rigid accessory anchors.
    for i,(p,bone) in enumerate(zip(points,skin)):
        if bone=='Spine' and p.z<.96 and p.y>.095:
            w=max(.05,min(.84,(.96-p.z)*2.8))
            skin[i]={'Spine':1-w,'Hips':w}
