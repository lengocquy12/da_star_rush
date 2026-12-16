"""Bake Nova's cyclic foot trajectories, pose keys and overlapping accessory motion.

A gait's support segment is linear in metres, so playback multiplied by the
ratio of live to authored speed keeps the foot stationary in world space.
The controller supplies all root translation and the actual yaw when turning.
"""
from math import pi, sin, cos, sqrt, radians
from mathutils import Vector as V, Quaternion as Q
import bpy

X, Y, Z = V((1,0,0)), V((0,1,0)), V((0,0,1))
TAU = 2*pi
SIDES = ((1,"L"),(-1,"R"))
DIRECTIONS = {"F": (0,1), "B": (0,-1), "L": (1,0), "R": (-1,0),
              "FL": (1,1), "FR": (-1,1), "BL": (1,-1), "BR": (-1,-1)}
FRAMES = {
    "Idle":240, "IdleAlt":240,
    **{"Walk"+suffix:36 for suffix in ("F","B","L","R")},
    **{"Run"+suffix:24 for suffix in DIRECTIONS}, "Sprint":20,
    "Start":12, "Stop":14, "TurnL":19, "TurnR":19, "Turn180":27,
    "Anticipation":6, "Takeoff":7, "Air":36, "Fall":36, "Land":15,
    "RunLand":12, "Dodge":24, "Hit":18, "Knockout":48, "Respawn":42
}


def smooth(a,b,x):
    t = max(0.,min(1.,(x-a)/(b-a)))
    return t*t*(3-2*t)


def rotation(pitch=0, lean=0, yaw=0):
    return Q(Z, radians(yaw)) @ Q(Y, radians(lean)) @ Q(X, radians(pitch))


def pulse(t,center,width):
    return smooth(width, 0, abs(t-center))


def foot(x, y, lift=0, pitch=0, yaw=0, toe=0):
    # Heel and forefoot clearance for our asymmetric sneaker sole.
    a = radians(pitch)
    height = 140*cos(a) + max(199*sin(a), -110*sin(a))
    return [V((x,y,height+lift))*.001, pitch,yaw,toe]


def trajectory(t, s, dx, fwd, stride, contact, effort):
    p = (t + (.5 if s>0 else 0.)) % 1. - .5
    travel = -p * stride
    lift = toe = 0.
    lateral = abs(dx)
    toe_off, heel = (11.+effort*7)*fwd, -(7.+effort*4)*fwd
    pitch = (toe_off*smooth(.29,1.,p/contact) if p>=0 else
             heel*smooth(.4,1.,-p/contact))
    if abs(p)>contact:
        # Match velocity on toe-off and heel strike, then recover under the hip.
        u = (p%1.-contact)/(1.-2.*contact)
        h = u*u*(3.-2.*u)
        travel = stride*((2*h-1)*contact+(1.-2.*contact)*(h-u)*(.60-.27*lateral))
        kick = sin(pi*u)**2
        lift = (75.+effort*148.) * (.42*kick+.58*sin(pi*u)) * (1.+.10*cos(pi*u))*(1.-.43*lateral)
        pitch = (toe_off*(1-h)+heel*h +
                 (14.+effort*36.)*kick*(1.+.52*cos(pi*u))*(1.-.68*lateral))
        toe = -min(13.,max(0.,pitch*.31))
    x = s*(130.+15.*lateral) + dx*travel*1000
    y = -fwd * travel*1000 - s*dx*44
    return foot(x,y,lift,pitch,s*5+dx*(21.+s*dx*9.),toe)


def locomotion(name, t, a):
    walking = name.startswith("Walk")
    sprint = name == "Sprint"
    direction = "F" if sprint else name[4:] if walking else name[3:]
    dx, fwd = V(DIRECTIONS[direction]).normalized()
    lateral = abs(dx)
    effort = .0 if walking else 1.22 if sprint else .88
    speed = 2.5 if walking else 7.5 if sprint else 5.5
    stride = speed*FRAMES[name]/60.
    contact = (.23-.075*lateral if walking else .14 if sprint else .15-.039*lateral)
    angle = TAU*t
    swing = sin(angle-.13)
    bounce = (1.-cos(angle*2.-.21))*.5
    twist = fwd if abs(fwd)>.01 else .53
    a.update(
        y=-4*fwd*effort, x=(22.-effort*10.)*cos(angle),
        h=(779.+15*cos(2*angle) if walking else 740.+bounce*(46.+effort*7)-9.*lateral),
        hip_pitch=4+4*effort, hip_lean=2.6*cos(angle), hip_yaw=13*dx+(8+6*effort)*swing*twist,
        pitch=4+fwd*(3+9*effort), lean=dx*(7+6*effort)-3*cos(angle),
        yaw=dx*9-(6+7*effort)*swing*twist, head_pitch=fwd*effort*5-1.1*cos(2*angle-.55),
        head_lean=dx*effort*4, head_yaw=dx*8+2*twist*swing, shrug=bounce*2+1.,
        upper=3+13*effort, swing=-(22+25*effort)*swing*twist,
        bend=9+56*effort, flare=effort*2,
        wind=effort*.76+.26, ripple=sin(2*angle-.66), sway=sin(angle+.6),
        kick=cos(2*angle-.72))
    feet = [trajectory(t,s,dx,fwd,stride,contact,effort) for s,_ in SIDES]
    if lateral:
        # A lateral gallop moves the recovering foot out of the supporting
        # boot's way. The constraint transfers between sides in flight.
        left, right = feet[0][0],feet[1][0]
        clearance=.252*(1.-smooth(.16,.38,abs(left.y-right.y)))
        separation = max(0.,clearance-left.x+right.x)
        share = smooth(contact,.5-contact,min(t,1.-t))
        left.x += share*separation
        right.x -= (1.-share)*separation
    return feet


def ready(w=144.,split=16.):
    return [foot(s*w,-s*split,0,0,s*9.) for s,_ in SIDES]


def pose(name,t):
    a = dict(h=828.,x=0.,y=0.,hip_pitch=0.,hip_lean=0.,hip_yaw=0.,pitch=2.,
             lean=0.,yaw=0.,head_pitch=0.,head_lean=0.,head_yaw=0.,shrug=0.,
             upper=0.,swing=0.,bend=0.,flare=0.,wind=.17,ripple=0.,sway=0.,
             kick=0.,blink=0.)
    feet = ready()
    u, arc = TAU*t, sin(pi*t)
    if name.startswith("Idle"):
        breath = sin(u*2.-.2)
        glance, tilt, raise_arm = 0.,0.,0.
        if name=="IdleAlt":
            glance = 25*pulse(t,.32,.25)-19*pulse(t,.68,.27)
            tilt = 6*pulse(t,.28,.21)-3*pulse(t,.61,.14)
            raise_arm = pulse(t,.66,.27)
        a.update(h=824+5*breath, x=9*sin(u)+tilt, y=3*sin(2*u), hip_lean=sin(u),
                 pitch=2.5-1.3*breath, lean=-sin(u)*1.65, yaw=glance*.28+2*sin(u),
                 head_pitch=-1.4*cos(2*u)+tilt, head_lean=tilt+1.7*sin(u),
                 head_yaw=glance+3*cos(u), shrug=1.5*breath,
                 upper=2-13*raise_arm, bend=4+breath+17*raise_arm,
                 swing=3*sin(u)+24*raise_arm, flare=1.6*sin(2*u)+6*raise_arm,
                 ripple=sin(3*u), sway=sin(2*u), kick=breath*.36,
                 blink=max(pulse(t,.213,.025),pulse(t,.817,.021)))
    elif name in ("RunLand", "Land"):
        running = name=="RunLand"
        drop = (1.-smooth(.3,1.,t))*(.49+.51*smooth(.0,.28,t))
        a.update(h=823-drop*164, y=46*drop, hip_pitch=9*drop,
                 pitch=4+(32 if running else 23)*drop, lean=6*drop,
                 head_pitch=14*drop, upper=34*drop, bend=9*drop, flare=13*drop,
                 swing=28*drop if running else 5*drop, shrug=-6*drop, kick=arc,
                 wind=.55, ripple=-cos(u), blink=pulse(t,.22,.18))
        feet=ready(147,127 if running else 49)
    elif name in ("Anticipation","Takeoff"):
        launching=name=="Takeoff"
        load = smooth(0,1,t) if not launching else 1.-smooth(.0,.89,t)
        thrust = smooth(.08,1,t) if launching else .0
        a.update(h=824-148*load+54*thrust,y=57*load,
                 hip_pitch=10*load,pitch=2+23*load+6*thrust,
                 head_pitch=9*load-13*thrust, shrug=-5*load+8*thrust,
                 upper=39*load-31*thrust, bend=6*load+25*thrust,
                 swing=8*load+31*thrust, flare=8*load+6*thrust,wind=.4,
                 ripple=load, kick=thrust-load)
        feet=[foot(s*144, -s*(16+thrust*80),thrust*(59+s*31),23*thrust,s*9)
              for s,_ in SIDES]
    elif name in ("Air","Fall"):
        falling = name=="Fall"
        a.update(h=790+7*sin(u), hip_pitch=7.,hip_yaw=11.,
                 pitch=12. if not falling else 6., yaw=-9., lean=-5.,
                 head_pitch=7. if falling else -4., head_lean=-3., shrug=7+2*cos(u),
                 upper=-7+4*sin(u),swing=31 if falling else 44,bend=17 if falling else 34,
                 flare=34 if falling else 18, wind=.79,ripple=sin(u),sway=cos(u),kick=-sin(u))
        feet=[foot(140,-165+17*cos(u),65 if falling else 174,5+4*cos(u),9),
              foot(-158,139+18*sin(u),43 if falling else 102,23+4*sin(u),-12,-5)]
    elif name in ("Start","Stop"):
        push = name=="Start"
        dive = smooth(0,1,t) if push else 1.-smooth(0,1,t)
        a.update(h=826-73*dive-50*arc, y=21*arc, hip_pitch=8*dive,
                 pitch=3+(14 if push else -9)*dive+8*arc, yaw=9*arc,
                 head_pitch=3*arc, upper=16*dive, bend=41*dive,
                 swing=-31*arc, flare=4*arc, wind=.17+.71*dive,ripple=arc,kick=-arc)
        feet=[foot(146,-(18+130*arc),0,-8*arc if not push else 0,6),
              foot(-146,23+118*arc,86*dive,23*dive,-6)]
    elif name.startswith("Turn"):
        sign=-1 if name=="TurnR" else 1
        size=1.4 if name=="Turn180" else 1.
        a.update(h=826-size*42*arc, x=sign*31*sin(u),
                 hip_yaw=-sign*19*size*sin(u)*arc, pitch=4+7*arc,
                 yaw=sign*19*sin(u)*arc, lean=7*sign*arc, head_yaw=sign*25*size*arc,
                 upper=6*arc, swing=sign*25*size*arc, flare=11*arc,bend=18*arc,
                 wind=.4,ripple=sin(u), kick=arc)
        feet=[foot(s*151, -s*18+sign*s*75*arc, max(0.,sign*s*sin(u))*92,
                   5*arc,s*9+sign*23*arc) for s,_ in SIDES]
    elif name=="Hit":
        snap = pulse(t,.22,.26)+.21*pulse(t,.56,.31)
        a.update(h=822-58*arc, y=26*snap, pitch=-17*snap+8*arc,
                 hip_pitch=4*arc,yaw=-20*snap, lean=8*snap,head_pitch=-24*snap+9*arc,
                 head_yaw=-17*snap,upper=-15*snap, bend=27*snap, swing=22*snap,
                 flare=15*snap, kick=-snap, blink=smooth(.48,.21,t))
    elif name=="Dodge":
        tuck = smooth(0,.24,t) * (1.-smooth(.65,1.,t))
        a.update(h=804-225*tuck,y=56*tuck,x=-45*tuck,
                 hip_pitch=16*tuck,hip_yaw=19*tuck,pitch=42*tuck,
                 lean=19*tuck,yaw=29*tuck,head_pitch=16*tuck,head_yaw=14*tuck,
                 upper=29*tuck,swing=39*tuck,bend=14*tuck,flare=10*tuck,
                 wind=tuck,ripple=sin(u),sway=tuck,kick=cos(u))
        feet=[foot(137,-15-257*tuck,0,-7*tuck,9+19*tuck),
              foot(-161,28+300*tuck,22*tuck,21*tuck,-9)]
    elif name=="Knockout":
        down=smooth(.08,.78,t)
        back=smooth(.17,.83,t)
        jolt=pulse(t,.83,.16)
        a.update(h=822-584*down+39*jolt, y=183*down,hip_pitch=-48*down,
                 pitch=-89*back+9*jolt,head_pitch=-72*back+14*jolt,
                 head_yaw=15*down,upper=29*arc,bend=32*arc,
                 flare=46*down+14*arc,kick=sin(u),wind=.27,blink=smooth(0,.33,t))
        feet=[foot(s*(144+40*down),-s*16-472*down,84*arc, -62*back,s*11)
              for s,_ in SIDES]
    elif name=="Respawn":
        crouch=1.-smooth(.12,.53,t)
        hop=pulse(t,.54,.25)
        a.update(h=825-248*crouch+107*hop, y=81*crouch, hip_pitch=9*crouch,
                 pitch=3+28*crouch-7*hop,head_pitch=16*crouch-9*hop,
                 upper=21*crouch-24*hop,bend=16*arc,flare=35*arc,
                 shrug=6*hop,kick=sin(u),wind=.48,blink=crouch)
        feet=[foot(s*145,-s*(16+49*hop),hop*96,14*hop,s*9) for s,_ in SIDES]
    else:
        feet=locomotion(name,t,a)
    return a,feet


class Baker:
    """Solve pelvis and knees in world space, then key bone-local deltas."""
    def __init__(self, rig):
        self.rig = rig
        self.rest = {b.name:b.matrix_local.to_quaternion() for b in rig.data.bones}
        self.head = {b.name:b.head_local.copy() for b in rig.data.bones}
        self.bones = rig.pose.bones
        self.parent = {b.name:b.parent.name for b in rig.data.bones if b.parent}
        self.delta = {}
        for bone in self.bones:
            bone.rotation_mode='QUATERNION'

    def set(self, key, wanted):
        self.delta[key] = wanted
        parent = self.delta[self.parent[key]] if key in self.parent else Q()
        rest = self.rest[key]
        local = rest.inverted() @ parent.inverted() @ wanted @ rest
        pb = self.bones[key]
        if local.dot(pb.rotation_quaternion)<0:
            local.negate()
        pb.rotation_quaternion = local

    def leg(self, root, side, sign, target):
        upper,lower,boot = "UpperLeg"+side,"LowerLeg"+side,"Foot"+side
        start = root + self.delta["Hips"] @ (self.head[upper]-self.head["Hips"])
        footpos, pitch, yaw, toe = target
        d = (footpos - start)
        upper_ref=self.head[lower]-self.head[upper]
        lower_ref=self.head[boot]-self.head[lower]
        span=min(upper_ref.length+lower_ref.length-.00004,d.length)
        axis=d.normalized()
        bend = rotation(yaw=yaw*.65) @ V((.075*sign,-1,0))
        transverse=(bend-axis*bend.dot(axis)).normalized()
        along=(span**2+upper_ref.length_squared-lower_ref.length_squared)/(2*span)
        offset=sqrt(max(.0,upper_ref.length_squared-along**2))
        knee=axis*along+transverse*offset
        twist=rotation(yaw=yaw*.55)
        self.set(upper,(twist@upper_ref).rotation_difference(knee)@twist)
        self.set(lower,(twist@lower_ref).rotation_difference(axis*span-knee)@twist)
        self.set(boot,rotation(pitch,0,yaw))
        self.set("Toe"+side,rotation(pitch+toe,0,yaw))

    def solve(self, name, t):
        a,feet=pose(name,t)
        self.set("Root",Q())
        pelvis=rotation(a["hip_pitch"],a["hip_lean"],a["hip_yaw"])
        self.set("Hips",pelvis)
        root=V((a["x"],a["y"],a["h"]))*.001
        # Never extend the supporting leg past the reach of its two bones.
        for (_,side), target in zip(SIDES, feet):
            if target[0].z > .225:
                continue
            thigh="UpperLeg"+side
            total=self.bones[thigh].bone.length+self.bones["LowerLeg"+side].bone.length
            p=pelvis @ (self.head[thigh]-self.head["Hips"])
            delta=target[0]-root-p
            limit=sqrt(max(.0,(total-.001)**2-delta.x**2-delta.y**2))
            root.z=min(root.z,target[0].z-p.z+limit)
        self.bones["Hips"].location=self.rest["Hips"].inverted()@(root-self.head["Hips"])
        body=rotation(a["pitch"],a["lean"],a["yaw"])
        gaze=rotation(a["head_pitch"],a["head_lean"],a["head_yaw"])
        self.set("Spine",pelvis.slerp(body,.61))
        self.set("Chest",body)
        self.set("Neck",body.slerp(gaze,.57))
        self.set("Head",gaze)
        k,aero,v,w=a["kick"],a["wind"],a["ripple"],a["sway"]
        self.set("Backpack", body@rotation(2.2*k,1.6*w))
        self.set("Hair",gaze@rotation(-4*aero+4*k,2*w,-2*v))
        self.set("Fringe",gaze@rotation(2.4*k+1.4*v,2*w,1.2*v))
        self.set("Scarf",body@rotation(5*aero,-3*v,14*aero+4*w))
        self.set("ScarfTip",body@rotation(9*aero+6*k,-8*v,22*aero+6*w))
        for (s,side), target in zip(SIDES, feet):
            self.set("Wing"+side,self.delta["Backpack"]@rotation(0,-s*(3*k+1.6*v),s*2*w))
            self.set("Eyelid"+side,gaze)
            lid=self.bones["Eyelid"+side]
            lid.scale=(1.,1.-.956*a["blink"],1.)
            lid.location=self.rest[lid.name].inverted() @ V((0,-.004,-.006))*a["blink"]
            shoulder=body@rotation(0,-s*a["shrug"],a["swing"]*.09)
            self.set("Shoulder"+side,shoulder)
            swing=a["upper"]+s*a["swing"]
            angle=a["flare"]
            self.set("UpperArm"+side,body@rotation(swing)@rotation(0,s*(4-angle)))
            flex=swing-a["bend"]
            self.set("LowerArm"+side,body@rotation(flex)@rotation(0,s*(7-angle)))
            self.set("Hand"+side,body@rotation(flex*.86)@rotation(0,-s*angle))
            self.leg(root,side,s,target)

    def bake(self,name,count):
        act=bpy.data.actions.new(name)
        act.use_fake_user=True
        self.rig.animation_data.action=act
        for frame in range(count+1):
            self.solve(name,frame/count)
            for b in self.bones:
                b.keyframe_insert("rotation_quaternion",frame=frame+1,group=b.name)
                if b.name.startswith("Eyelid"):
                    b.keyframe_insert("scale",frame=frame+1,group=b.name)
                if b.name=="Hips" or b.name.startswith("Eyelid"):
                    b.keyframe_insert("location",frame=frame+1,group=b.name)
        for curve in act.fcurves:
            for key in curve.keyframe_points:
                key.interpolation='LINEAR'
        self.rig.animation_data.action=None


def animate(rig):
    rig.animation_data_create()
    baker=Baker(rig)
    for name, count in FRAMES.items():
        baker.bake(name,count)
    rig.animation_data.action=bpy.data.actions["Idle"]
    bpy.context.scene.frame_set(1)
    print("Nova takes",len(FRAMES),"bones",len(rig.data.bones))
