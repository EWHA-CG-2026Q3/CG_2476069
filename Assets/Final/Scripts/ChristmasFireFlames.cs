using UnityEngine;

/// <summary>Small layered, animated mesh flames for the existing fireplace opening.</summary>
public sealed class ChristmasFireFlames : MonoBehaviour
{
    [Range(2,8)] public int flameCount = 5;
    [Min(.25f)] public float flameHeight = .95f;
    [Min(.05f)] public float flameWidth = .22f;
    public Color outerColor = new Color(1f,.12f,.015f,1f);
    public Color innerColor = new Color(1f,.72f,.12f,1f);
    Transform[] flames;
    Vector3[] bases;
    float[] phases;
    Material outer,inner;
    void OnEnable(){if(Application.isPlaying)Build();}
    void OnValidate(){if(Application.isPlaying&&isActiveAndEnabled)Build();}
    void Build()
    {
        if(flames!=null)foreach(var f in flames)if(f!=null){if(Application.isPlaying)Destroy(f.gameObject);else DestroyImmediate(f.gameObject);}
        int count=Mathf.Clamp(flameCount,2,8);flames=new Transform[count*2];bases=new Vector3[flames.Length];phases=new float[flames.Length];
        outer=Make("Fire_Orange_Emissive",outerColor);inner=Make("Fire_Golden_Emissive",innerColor);
        for(int i=0;i<count;i++)for(int layer=0;layer<2;layer++)
        {
            int k=i*2+layer;float x=(i-(count-1)*.5f)*flameWidth*.65f;float w=flameWidth*(layer==0?1f:.53f);float h=flameHeight*(layer==0?1f:.72f);
            var go=new GameObject("Flame_Layer_"+k);go.transform.SetParent(transform,false);go.transform.localPosition=new Vector3(x,0,layer==0?0:-.025f);go.transform.localScale=new Vector3(w,h,w*.5f);
            var mf=go.AddComponent<MeshFilter>();mf.sharedMesh=MakeFlameMesh();var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=layer==0?outer:inner;flames[k]=go.transform;bases[k]=go.transform.localPosition;phases[k]=Random.value*6.28f;
        }
    }
    Material Make(string name,Color c){var s=Shader.Find("Universal Render Pipeline/Unlit");if(s==null)s=Shader.Find("Unlit/Color");var m=new Material(s){name=name};if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",c);if(m.HasProperty("_Color"))m.SetColor("_Color",c);if(m.HasProperty("_EmissionColor")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*2.4f);}return m;}
    Mesh MakeFlameMesh()
    {
        const int sides=9,rings=6;var v=new Vector3[(rings+1)*sides];var uv=new Vector2[v.Length];var tri=new int[rings*sides*6];
        for(int y=0;y<=rings;y++){float t=(float)y/rings;float radius=Mathf.Sin(Mathf.PI*t)*(.78f-.28f*t)+.025f*(1-t);for(int j=0;j<sides;j++){float a=j*Mathf.PI*2/sides;int ix=y*sides+j;v[ix]=new Vector3(Mathf.Cos(a)*radius,t,Mathf.Sin(a)*radius);uv[ix]=new Vector2((float)j/sides,t);}}
        int q=0;for(int y=0;y<rings;y++)for(int j=0;j<sides;j++){int a=y*sides+j,b=y*sides+(j+1)%sides,c=(y+1)*sides+(j+1)%sides,d=(y+1)*sides+j;tri[q++]=a;tri[q++]=d;tri[q++]=b;tri[q++]=b;tri[q++]=d;tri[q++]=c;}
        var mesh=new Mesh{name="Licking_Fire_Flame_Mesh"};mesh.vertices=v;mesh.uv=uv;mesh.triangles=tri;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }
    void Update(){if(flames==null)return;float time=Application.isPlaying?Time.time:Time.realtimeSinceStartup;for(int i=0;i<flames.Length;i++){var f=flames[i];if(f==null)continue;float t=time*7f+phases[i];f.localPosition=bases[i]+new Vector3(Mathf.Sin(t)*.035f,Mathf.Sin(t*1.3f)*.035f,0);f.localScale=new Vector3(f.localScale.x*(1+Mathf.Sin(t*1.7f)*.09f),f.localScale.y*(1+Mathf.Sin(t*1.1f)*.11f),f.localScale.z);}}
    void OnDisable(){if(flames!=null)foreach(var f in flames)if(f!=null){if(Application.isPlaying)Destroy(f.gameObject);else DestroyImmediate(f.gameObject);}flames=null;}
}
