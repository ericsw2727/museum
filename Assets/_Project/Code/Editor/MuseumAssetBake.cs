using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// One-time authoring step. Existing artwork is deliberately preserved so that
// changes to materials, meshes and prefabs in the Unity Inspector survive rebuilds.
public static class MuseumAssetBake
{
    const string Base="Assets/Resources/";
    const string Folder=Base+"Collection/";

    public static void BakeAndBuild(){
        Bake();
        MuseumBuild.BuildWindows();
    }

    [MenuItem("Museum/Create missing gallery assets")]
    public static void Bake(){
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play first.");
        Directory.CreateDirectory(Folder+"Meshes");
        Directory.CreateDirectory(Folder+"Materials");
        Directory.CreateDirectory(Base+"Stamps");
        Directory.CreateDirectory(Base+"Foley");
        AssetDatabase.Refresh();
        var root=new GameObject("Baking");
        try{
            BakePuzzles(root.transform);
            for(int i=0;i<4;i++)
                Save("Exhibit"+i,GalleryTreasures.Exhibit(root.transform,Vector3.zero,i));
            for(int i=0;i<3;i++)
                Save("Celadon"+i,GalleryTreasures.Piece(root.transform,i,Vector3.zero).transform);
            var eyes=new GameObject("Authoring camera").AddComponent<Camera>();
            eyes.transform.SetParent(root.transform);
            eyes.transform.position=Vector3.back*3;
            var crew=new BoxCrew(root.transform,eyes,Vector3.zero);
            Save("Foreman",crew.Helper);
            var grip=eyes.transform.GetChild(0);
            string[] tools={"LeftGlove","RightGlove","Broom","Cloth"};
            for(int i=0;i<tools.Length;i++)
                Save(tools[i],grip.GetChild(i));
            var icons=new MuseumIcons();
            foreach(string name in new[]{"broom","cloth","box","coin","star","sparkle","check","jar"}){
                var icon=icons.Get(name);
                string path=Base+"Stamps/"+name+".png";
                if(!File.Exists(path))File.WriteAllBytes(path,icon.EncodeToPNG());
                Object.DestroyImmediate(icon);
            }
            foreach(var pair in GalleryAudio.ForBaking())Wave(pair.Key,pair.Value);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("GALLERY_ASSETS_READY");
        }
        finally{Object.DestroyImmediate(root);}
    }

    // Each editable child retains its exact socket offset in the complete model.
    static void BakePuzzles(Transform parent){
        const string path=Base+"Puzzles/";
        Directory.CreateDirectory(path+"Meshes");
        Directory.CreateDirectory(path+"Materials");
        AssetDatabase.Refresh();
        for(int id=0;id<PuzzleCase.Models.Length;id++){
            string key=PuzzleCase.Models[id];
            string prefab=path+key+".prefab";
            if(File.Exists(prefab))continue;
            var assembled=new GameObject(key).transform;
            assembled.SetParent(parent,false);
            var parts=id==2?GoldenCrown.Create(assembled):FracturedVessels.Create(id,assembled);
            for(int i=0;i<parts.Length;i++){
                var f=parts[i].GetComponent<MeshFilter>();
                f.sharedMesh=Persist(f.sharedMesh,path+"Meshes/"+key+"_"+i+".asset");
                var renderer=parts[i].GetComponent<MeshRenderer>();
                var list=renderer.sharedMaterials;
                for(int j=0;j<list.Length;j++)
                    list[j]=Persist(list[j],path+"Materials/"+list[j].name+".mat");
                renderer.sharedMaterials=list;
            }
            PrefabUtility.SaveAsPrefabAsset(assembled.gameObject,prefab,out bool ok);
            if(!ok)throw new InvalidOperationException("Cannot save "+prefab);
        }
    }

    static void Save(string name,Transform root){
        string file=Folder+name+".prefab";
        if(File.Exists(file))return;
        root.name=name;root.gameObject.SetActive(true);
        root.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
        root.localScale=Vector3.one;
        int index=0;
        foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
            string meshFile=Folder+"Meshes/"+name+"_"+index+++".asset";
            f.sharedMesh=Persist(f.sharedMesh,meshFile);
            var r=f.GetComponent<MeshRenderer>();
            var materials=r.sharedMaterials;
            for(int i=0;i<materials.Length;i++){
                var m=materials[i];
                string key=(m.mainTexture?m.mainTexture.name+"_":"")+ColorUtility.ToHtmlStringRGB(m.color)+"_"+
                    Mathf.RoundToInt(m.GetFloat("_Glossiness")*100);
                materials[i]=Persist(m,Folder+"Materials/"+key+".mat");
            }
            r.sharedMaterials=materials;
        }
        if(root.TryGetComponent<MeshCollider>(out var col))
            col.sharedMesh=Persist(col.sharedMesh,Folder+"Meshes/"+name+"_Collision.asset");
        PrefabUtility.SaveAsPrefabAsset(root.gameObject,file,out bool success);
        if(!success)throw new InvalidOperationException("Failed to save "+name);
    }

    static T Persist<T>(T obj,string path) where T:Object{
        if(AssetDatabase.Contains(obj))return obj;
        var saved=AssetDatabase.LoadAssetAtPath<T>(path);
        if(saved)return saved;
        obj.name=Path.GetFileNameWithoutExtension(path);
        AssetDatabase.CreateAsset(obj,path);
        return obj;
    }

    static void Wave(string name, AudioClip clip){
        string file=Base+"Foley/"+name+".wav";
        if(File.Exists(file))return;
        var pcm=new float[clip.samples*clip.channels];
        if(!clip.GetData(pcm,0))throw new InvalidDataException(name);
        using var output=new BinaryWriter(File.Open(file,FileMode.CreateNew));
        void Tag(string s)=>output.Write(Encoding.ASCII.GetBytes(s));
        Tag("RIFF");output.Write(36+pcm.Length*2);Tag("WAVE");Tag("fmt ");
        output.Write(16);output.Write((short)1);output.Write((short)clip.channels);
        output.Write(clip.frequency);output.Write(clip.frequency*clip.channels*2);
        output.Write((short)(clip.channels*2));output.Write((short)16);
        Tag("data");output.Write(pcm.Length*2);
        foreach(var v in pcm)output.Write((short)(32767*Mathf.Clamp(v,-1,1)));
    }
}
