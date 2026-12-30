using UnityEngine;
using static MuseumPlan;

public sealed partial class MuseumCampus
{
    // Reserve enough space between fragments for an unambiguous pick even on a sloping view.
    // Keep the aisles near the doors, cabinets, and base of each plinth clear.
    Vector3[] ScatterSites(Vector3 center,int side){
        var a=new Vector3[26];int k=0;
        float Jitter()=>(float)(layout.NextDouble()-.5)*.69f;
        for(int x=0;x<6;x++)for(int z=0;z<4;z++){
            float u=-9.37f+x*1.99f;
            a[k++]=center+new Vector3(side*(u+Jitter()),0,(z-1.5f)*1.69f+Jitter());
        }
        a[k++]=center+new Vector3(side*7.48f,0,-1.18f);
        a[k]=center+new Vector3(side*7.48f,0,1.18f);
        for(int i=a.Length-1;i>0;i--){
            int j=layout.Next(i+1);
            (a[i],a[j])=(a[j],a[i]);
        }
        return a;
    }
    void AddCut(Transform pin,Transform shell,Mesh source,int id,int slot,float scale,Vector3[] homes){
        var fragments=FractureCut.Split(source,homes.Length,id*104729+slot);
        Object.Destroy(source);
        meshes.AddRange(fragments);
        Collection.Add(new PuzzleCase(pin,shell,id,slot,pin.name,guides,fragments,surface,scale,homes,layout));
    }
    // Finished models that replace a generated display. Their pieces are already separate.
    static string Artwork(int id,int slot)=>id==2&&slot==5?"MoonTide":null;
    void AddArtwork(Transform pin,Transform shell,string model,int id,int slot,Vector3[] homes){
        var template=Resources.Load<GameObject>("Puzzles/"+model);
        if(!template||template.transform.childCount!=homes.Length)
            throw new System.InvalidOperationException("Import finished relics using the Museum menu first.");
        var fragments=new Mesh[homes.Length];
        for(int i=0;i<fragments.Length;i++)
            fragments[i]=Object.Instantiate(template.transform.GetChild(i).GetComponent<MeshFilter>().sharedMesh);
        meshes.AddRange(fragments);
        var display=new PuzzleCase(pin,shell,id,slot,pin.name,guides,fragments,surface,1,homes,layout);
        for(int i=0;i<fragments.Length;i++)
            display.Parts[i].GetComponent<MeshRenderer>().sharedMaterials=
                template.transform.GetChild(i).GetComponent<MeshRenderer>().sharedMaterials;
        Collection.Add(display);
    }
    // Convert the two legacy glazed exhibits from their submesh materials to the same colour format.
    public void Flank(Transform obj,Transform shell,int slot){
        var filter=obj.GetComponentInChildren<MeshFilter>();
        var source=filter.sharedMesh;
        var materials=filter.GetComponent<Renderer>().sharedMaterials;
        var vertices=source.vertices;
        for(int j=0;j<source.subMeshCount;j++){
            Color32 c=materials[j].color;
            int rgb=c.r<<16|c.g<<8|c.b;
            var tris=source.GetTriangles(j);
            Vector3 V(int n)=>filter.transform.TransformPoint(vertices[tris[n]])-obj.position;
            for(int n=0;n<tris.Length;n+=3)artifact.Tri(V(n),V(n+1),V(n+2),rgb);
        }
        var pin=new GameObject(shell.name).transform;
        pin.SetParent(root,false);pin.position=obj.position;
        obj.gameObject.SetActive(false);Object.Destroy(obj.gameObject);
        Vector3[] homes=slot==0?new Vector3[]{new(-2.22f,0,-4.46f),new(1.94f,0,.93f),new(-1.55f,0,1.34f)}
            :new Vector3[]{new(1.37f,0,-4.67f),new(-2.11f,0,-2.39f),new(3.74f,0,2.35f)};
        AddCut(pin,shell,artifact.FinishMesh(shell.name,true),1,slot,1,homes);
    }
}
