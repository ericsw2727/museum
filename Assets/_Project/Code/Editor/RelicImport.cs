using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// Connects the FBX pieces from Tools/AssetExamples/GamePieces.py to game materials.
public static class RelicImport
{
    const string Source="Assets/_Project/Art/Models/Relics/";
    const string Output="Assets/Resources/Puzzles/";
    static readonly Dictionary<string,Lazy<Material>> finishes=new();

    [MenuItem("Museum/Import finished relics")]
    public static void Run(){
        AssetDatabase.Refresh();
        Directory.CreateDirectory(Source+"Materials");
        var bronze=Texture("BronzeNormal",true);
        var wave=Texture("WaveNormal",true);
        var glaze=Texture("Glaze",false);
        // Each display turns towards the aisle, so its reflected studio turns with it.
        foreach(var (name,facing,detail,hammer) in new[]{("Starfall",1f,.75f,.25f),("MoonTide",-1f,.76f,.58f)}){
            finishes.Clear();
            Finish(name,"Antique",0xdda643,.80f,.63f,facing,detail,bronze,hammer,patina:.10f);
            Finish(name,"Bronze",0x91613c,.72f,.62f,facing,detail,bronze,hammer,patina:.35f);
            Finish(name,"Verdigris",0x367369,.38f,.46f,facing,detail,bronze,.62f);
            Finish(name,"Porcelain",0xe7efe8,.015f,.80f,facing,detail,wave,.53f);
            Finish(name,"Glaze",0xffffff,.07f,.80f,facing,detail,art:glaze);
            Finish(name,"Gold",0xffc263,.77f,.77f,facing,detail);
            Finish(name,"Brass",0xc77928,.76f,.72f,facing,detail);
            Finish(name,"Jade",0x4ec198,.045f,.83f,facing,detail,jade:1);
            Finish(name,"Celadon",0x5fc3af,.03f,.77f,facing,detail);
            Finish(name,"Aqua",0x1cb4bc,.13f,.78f,facing,detail);
            Finish(name,"Enamel",0x113448,.12f,.79f,facing,detail);
            Finish(name,"Ink",0x03162a,.05f,.85f,facing,detail);
            Finish(name,"Pearl",0xffefd1,.09f,.68f,facing,detail);
            Finish(name,"Wood",0x352125,.08f,.50f,facing,detail);
            Finish(name,"Velvet",0x142b35,.025f,.12f,facing,detail);
            Finish(name,"Light",0xfffff4,.02f,.82f,facing,detail,glow:1.5f);
            Prefab(name);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("RELIC_IMPORT_OK");
    }

    static Texture2D Texture(string name,bool normal){
        string path=Source+name+".png";
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
        importer.sRGBTexture=!normal;
        importer.wrapMode=TextureWrapMode.Repeat;
        importer.maxTextureSize=2048;
        importer.anisoLevel=8;
        importer.textureCompression=TextureImporterCompression.CompressedHQ;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static void Finish(string model,string name,int rgb,float metal,float gloss,float facing,float detail,
                       Texture2D relief=null,float strength=0,Texture2D art=null,float patina=0,float jade=0,float glow=0){
        string path=Source+"Materials/"+model+"_"+name+".mat";
        finishes[name]=new Lazy<Material>(()=>{
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Artwork.shader"));AssetDatabase.CreateAsset(m,path);}
            m.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            m.mainTexture=art;
            m.SetTexture("_BumpMap",relief);m.SetFloat("_BumpScale",relief?strength:0);
            m.SetFloat("_Metallic",metal);m.SetFloat("_Roughness",Mathf.Lerp(.31f,.045f,gloss));
            m.SetFloat("_Patina",patina);m.SetFloat("_Jade",jade);m.SetFloat("_Glow",glow);
            m.SetFloat("_Detail",detail);m.SetFloat("_Facing",facing);
            EditorUtility.SetDirty(m);
            return m;
        });
    }

    static void Prefab(string name){
        string path=Source+name+".fbx";
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        importer.bakeAxisConversion=true;
        importer.isReadable=true;
        importer.importTangents=ModelImporterTangents.CalculateMikk;
        importer.importCameras=importer.importLights=importer.importAnimation=false;
        importer.animationType=ModelImporterAnimationType.None;
        importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
        importer.SaveAndReimport();
        var root=new GameObject(name);
        try{
            int triangles=0;
            var bounds=new Bounds();
            var sources=AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MeshFilter>()
                .OrderBy(f=>f.name,StringComparer.Ordinal).ToArray();
            foreach(var source in sources){
                var from=source.transform;
                if(Quaternion.Angle(from.rotation,Quaternion.identity)>.01f || (from.lossyScale-Vector3.one).magnitude>.001f)
                    throw new InvalidDataException($"{name}/{source.name} is not baked: {from.rotation.eulerAngles}, {from.lossyScale}");
                var part=new GameObject(source.name);
                part.transform.SetParent(root.transform,false);
                part.transform.localPosition=from.position;
                part.AddComponent<MeshFilter>().sharedMesh=source.sharedMesh;
                var slots=source.GetComponent<MeshRenderer>().sharedMaterials;
                for(int i=0;i<slots.Length;i++){
                    string key=slots[i].name.Split('.')[0];
                    if(!finishes.TryGetValue(key,out var finish))throw new InvalidDataException("Unknown finish "+key);
                    slots[i]=finish.Value;
                }
                part.AddComponent<MeshRenderer>().sharedMaterials=slots;
                triangles+=source.sharedMesh.triangles.Length/3;
                var b=source.sharedMesh.bounds;b.center+=from.position;
                if(part.transform.GetSiblingIndex()==0)bounds=b;else bounds.Encapsulate(b);
                Debug.Log($"RELIC_PIECE {name}/{source.name} at {from.position} bounds {b}");
            }
            PrefabUtility.SaveAsPrefabAsset(root,Output+name+".prefab",out bool saved);
            if(!saved)throw new InvalidOperationException("Cannot save "+name);
            Debug.Log($"RELIC_PREFAB {name} {sources.Length} pieces, {triangles} triangles, {bounds}");
        }finally{Object.DestroyImmediate(root);}
    }
}
