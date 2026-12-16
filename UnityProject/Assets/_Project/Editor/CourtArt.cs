using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using StarRush;
using Object = UnityEngine.Object;

public static class CourtArt
{
    const string Prefix="Assets/_Project/";
    static Material Mat(string name,string type)
    {
        string path=Prefix+"Materials/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) {
            var shader=Shader.Find(type);
            if(!shader)throw new Exception(type);
            m=new Material(shader);
            AssetDatabase.CreateAsset(m,path);
        }
        EditorUtility.SetDirty(m);
        return m;
    }
    static Material Paint(string hex)
    {
        var mat=Mat("Sport_"+hex,"Universal Render Pipeline/Simple Lit");
        ColorUtility.TryParseHtmlString("#"+hex,out var c);
        mat.SetColor("_BaseColor",c);mat.SetFloat("_Smoothness",.08f);mat.enableInstancing=true;
        return mat;
    }
    static Transform Trim(Transform root,PrimitiveType type,string name,Vector3 p,Vector3 size,Material m)
    {
        var go=GameObject.CreatePrimitive(type);go.name=name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial=m;
        go.transform.SetParent(root,false);go.transform.localPosition=p;go.transform.localScale=size;
        return go.transform;
    }
    public static void Apply()
    {
        var scene=EditorSceneManager.OpenScene(Prefix+"Scenes/GameplayTest.unity");
        if(GameObject.Find("Park trim")) throw new Exception("Trim already present");
        var group=new GameObject("Park trim").transform;
        var sky=Mat("Daylight","StarRush/Horizon");
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(Prefix+"Art/Environments/Horizon.png");
        if(!texture)throw new Exception("Sky texture missing");
        sky.SetTexture("_Sky",texture);RenderSettings.skybox=sky;
        Camera.main.clearFlags=CameraClearFlags.Skybox;
        RenderSettings.ambientLight=new Color(.55f,.64f,.78f);
        Object.FindFirstObjectByType<Light>().intensity=.9f;
        var floor=Mat("League floor","StarRush/Court");
        var shadow=Mat("Ground","StarRush/Contact");
        var white=Paint("EDF7FF");var gold=Paint("FFBA22");var cyan=Paint("36CFFF");var azure=Paint("1978F4");
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
            var b=r.bounds;
            var k=r.name.Split('.')[0];
            if(k=="Track"||k=="Plaza")r.sharedMaterial=floor;
            if(k=="Star" && b.center.y>2 && b.center.y<8)r.transform.RotateAround(b.center,Vector3.up,75);
            if(k=="Fountain"){
                foreach(int j in new[]{0,1,2})Trim(group,PrimitiveType.Cylinder,"Plinth",new Vector3(0,.42f+j*.44f,0),new Vector3(6.7f,.16f,6.7f),j==1?azure:white);
            }
            if(k=="Bumper"||k=="Cover"||k=="Deflector"||k=="HighBumper"||k=="Gate"){
                var pivot=new GameObject("Edge").transform;
                pivot.SetParent(group);pivot.position=b.center;
                if(k=="Bumper")pivot.right=r.transform.TransformDirection(Vector3.right);
                float w=k=="Bumper"?6:b.size.x;float d=k=="Bumper"?1.5f:b.size.z;
                Trim(pivot,PrimitiveType.Cube,"White cap",Vector3.up*(b.extents.y-.11f),new Vector3(w+.035f,.2f,d+.035f),white);
                Trim(pivot,PrimitiveType.Cube,"Team stripe",Vector3.up*(.21f-b.extents.y),new Vector3(w+.04f,.13f,d+.04f),cyan);
                for(int j=-1;j<=1;j+=2)Trim(pivot,PrimitiveType.Cube,"Gold edge",new Vector3(j*(w*.5f-.25f),0,0),new Vector3(.16f,b.size.y+.015f,d+.045f),gold);
            }
            if(k=="Underpass"||k=="HighBridge")r.sharedMaterial=azure;
        }
        foreach (int side in new[]{-1,1}) {
            for(int j=-1;j<=1;j+=2) {
                var p=new Vector3(side*31,0,j*14);
                Trim(group,PrimitiveType.Cylinder,"Tower",p+Vector3.up*4,new Vector3(.48f,4,.48f),white);
                Trim(group,PrimitiveType.Sphere,"Ball",p+Vector3.up*8,Vector3.one*.9f,gold);
                Trim(group,PrimitiveType.Cube,"Banner",p+new Vector3(0,6,j*1.35f),new Vector3(.1f,3.2f,2.7f),azure);
                for(int n=0;n<3;n++){
                    var pos=new Vector3(side*(21+n*7),0,j*28);
                    Trim(group,PrimitiveType.Cylinder,"Planter",pos+Vector3.up*.6f,new Vector3(3, .6f,3),white);
                    Trim(group,PrimitiveType.Cylinder,"Trunk",pos+Vector3.up*2,new Vector3(.6f,1.2f,.6f),gold);
                    Trim(group,PrimitiveType.Sphere,"Crown",pos+Vector3.up*4,new Vector3(4.3f,5f,4.3f),Paint("53CD83"));
                }
            }
        }
        foreach(var actor in Object.FindObjectsByType<Standee>(FindObjectsSortMode.None)){
            Trim(group,PrimitiveType.Quad,"Contact",actor.transform.position+Vector3.down*.82f,new Vector3(1.5f,1,1),shadow).rotation=Quaternion.Euler(90,0,0);
        }
        var drop=Trim(group,PrimitiveType.Quad,"Ground shadow",Vector3.zero,new Vector3(1.6f,1.3f,1),shadow);
        drop.gameObject.AddComponent<ContactShadow>().feet=Object.FindFirstObjectByType<ParkRunner>().transform;
        foreach(var text in Object.FindObjectsByType<Text>(FindObjectsSortMode.None)){
            if(text.text.StartsWith("WASD"))text.text="WASD   Di chuyển     SHIFT   Chạy     CTRL   Né     SPACE   Nhảy     V   Đổi vai     ESC   Sảnh";
            if(text.text.StartsWith("SKY PARK"))text.text="SKY PARK    /    SÂN TẬP";
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Finish();
    }
    public static void Finish()
    {
        var scene=EditorSceneManager.OpenScene(Prefix+"Scenes/GameplayTest.unity");
        var trims=GameObject.Find("Park trim").transform;
        var bright=Mat("LeagueGold","Universal Render Pipeline/Unlit");
        bright.SetColor("_BaseColor",new Color(1,.78f,.14f));
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
            string k=r.name.Split('.')[0];
            if(k=="Star" || k=="Gold edge" || k=="DecorCab" || k=="Ball")r.sharedMaterial=bright;
            if(k!="Bumper")continue;
            foreach(Transform child in trims) {
                if(child.name!="Edge" || (child.position-r.bounds.center).sqrMagnitude>.04f)continue;
                child.right=r.transform.TransformDirection(Vector3.right);
                Debug.Log("STAR_RUSH Bumper "+r.bounds.center+" edge "+child.right);
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        RushSetup.Windows();
    }
}
