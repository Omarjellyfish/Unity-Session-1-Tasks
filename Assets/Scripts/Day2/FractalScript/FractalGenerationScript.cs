using UnityEngine;
using UnityEngine.TextCore.Text;

public class FractalGenerationScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField]
    int FractalSize;

    [SerializeField]
    int CubeSize=1;

    /*[SerializeField]
    float ScaleFactor = 0.5f;*/

    [SerializeField]
    Vector3 StartPos= Vector3.zero;

    [SerializeField]
    Material material;
    private static Vector3[] FacesDir = {Vector3.right,Vector3.down,Vector3.left,Vector3.up,Vector3.forward,Vector3.back };
    int oldFractalSize;
    void Start()
    {
        oldFractalSize = FractalSize;

        if (FractalSize > 4)
        {
            Debug.Log("size is too large,minimizing to 4");
            FractalSize = 4;            
        }
        if (FractalSize < 0)
        {
            FractalSize = 0;
        }
        if (FractalSize > 0) {
            //generate
            GenerateFractal(StartPos, CubeSize, FractalSize);
        } 
    }

    // Update is called once per frame
    void Update()
    {
        if (FractalSize !=oldFractalSize)
        {
            if (FractalSize > 4)
            {
                Debug.Log("size is too large,minimizing to 4");
                FractalSize = 4;
            }
            if (FractalSize < 0)
            {
                FractalSize = 0;
            }
            Clear();
            GenerateFractal(StartPos, CubeSize, FractalSize);
        }
        oldFractalSize = FractalSize;

    }
    void GenerateFractal(Vector3 pos,float size ,int fracSize)
    {
        GameObject Cube= GameObject.CreatePrimitive(PrimitiveType.Cube);
        if (material != null)
            Cube.GetComponent<Renderer>().material = material;

        Cube.transform.parent = transform;
        Cube.transform.localScale = Vector3.one * size;
        Cube.transform.localPosition = pos;
        if (fracSize == 0) return;
        float childSize = size * 0.5f;
        
        foreach(Vector3 face in FacesDir)
        {
            Vector3 childPos = pos + face * (childSize/2f+size/2f);
            GenerateFractal(childPos, childSize, fracSize-1);
        }
    }
    void Clear()
    {        
    for (int i = transform.childCount - 1; i >= 0; i--) Destroy(transform.GetChild(i).gameObject);
        
    }
}
