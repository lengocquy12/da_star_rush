"""Apply the initial Windows profiles once to Unity 6.3's blank URP template."""
import re,json,shutil
from pathlib import Path
root=Path(__file__).resolve().parents[1]
project=root/'UnityProject'
assert not (project/'Temp/UnityLockfile').exists()
settings=project/'ProjectSettings'
game=project/'Assets/_Project'
q=settings/'QualitySettings.asset'
src=q.read_text(encoding='utf8')
assert '    name: Mobile' in src and '    name: PC' in src
base=project/'Assets/Settings/Mobile_RPAsset.asset'
pc=project/'Assets/Settings/PC_RPAsset.asset'
assert base.is_file() and pc.is_file()
for folder in ('Art/Characters Art/Environments Art/Props Art/Equipment Art/VFX Art/UI Animations Audio Materials Prefabs Scenes Scripts/Core Scripts/Gameplay Scripts/Characters Scripts/Camera Scripts/Combat Scripts/Networking Scripts/UI Scripts/Services Scripts/Data Scripts/Utilities ScriptableObjects Shaders Settings Tests Editor').split():
    (game/folder).mkdir(parents=True,exist_ok=True)
for part in ('UI/Logo','UI/MainLobby','UI/KeyVisual','Characters/Nova','Characters/Pixie','Characters/Bolt'):
    shutil.copy2(root/('Assets/_Project/Art/'+part+'.png'),game/('Art/'+part+'.png'))
for name,k in (('SkyPark','Environments'),('LeagueBeacon','Props')):
    shutil.copy2(root/'design/Blockouts'/(name+'.fbx'),game/'Art'/k/(name+'.fbx'))
manifest=project/'Packages/manifest.json'
pkg=json.loads(manifest.read_text(encoding='utf8'))
pkg['dependencies']['com.unity.cinemachine']='3.1.8'
manifest.write_text(json.dumps(pkg,indent=2)+'\n',encoding='utf8')
def prop(t,k,v):
    return re.sub('(?m)^( +'+k+': ).*$',lambda x:x[1]+str(v),t)
def profile(source,name,scale,shadow,msaa,hdr):
    s=source.read_text(encoding='utf8')
    for k,v in {'Name':'Rush'+name,'RenderScale':scale,'SupportsHDR':hdr,'MSAA':msaa,'RequireDepthTexture':0,'RequireOpaqueTexture':0,'ShadowDistance':shadow,'MainLightShadowsSupported':int(shadow>0),'MainLightShadowmapResolution':1024 if shadow<32 else 2048,'AdditionalLightShadowsSupported':0,'AdditionalLightsPerObjectLimit':2 if shadow else 0,'SoftShadowsSupported':hdr,'ShadowCascadeCount':1 if not hdr else 2}.items():s=prop(s,'m_'+k,v)
    asset=game/'Settings'/('Rush'+name+'.asset')
    asset.write_text(s,encoding='utf8')
    guid={'Low':'f4169963ade14491a30950cf516e89d6','Medium':'fe438ee5753f4da9861fe67eb3e336c9','High':'657b0b76b96a4957a2eb6716f4588ff7'}[name]
    Path(str(asset)+'.meta').write_text(re.sub('(?m)^guid: .*$', 'guid: '+guid,Path(str(source)+'.meta').read_text(encoding='utf8')),encoding='utf8')
    return guid
pre,rest=src.split('  m_QualitySettings:\n')
blocks,post=rest.split('  m_TextureMipmapLimitGroupNames:')
low,high=re.findall('(?ms)^  - serializedVersion: .*?(?=^  - serializedVersion: |\\Z)',blocks)
result=prop(pre,'m_CurrentQuality',0)+'  m_QualitySettings:\n'
for name,source,scale,shadow,aa,hdr in [('Low',base,.75,0,1,0),('Medium',base,.9,24,2,0),('High',pc,1,45,4,1)]:
    guid=profile(source,name,scale,shadow,aa,hdr)
    prof=low if name=='Low' else high
    prof=prof.split('    excludedTargetPlatforms:')[0]+'    excludedTargetPlatforms: []\n'
    prof=re.sub('guid: [a-z0-9]{32}','guid: '+guid,prof)
    prof=prop(prop(prop(prof,'name',name),'shadows',2 if shadow else 0),'shadowDistance',shadow)
    result+=prop(prof,'vSyncCount',0)
q.write_text(result+'  m_TextureMipmapLimitGroupNames:'+prop(post,'Standalone',0),encoding='utf8')
s=settings/'ProjectSettings.asset'
src=s.read_text(encoding='utf8')
for k,v in [('productName','Star Rush Online'),('defaultScreenWidth',1280),('defaultScreenHeight',720),('fullScreenMode',3),('runInBackground',0),('activeInputHandler',1)]:
    src=prop(src,k,v)
s.write_text(src,encoding='utf8')
print('Profiles provisioned for Windows')
