using UnityEngine;

public class ScrollQuadBackground : MonoBehaviour
{
    public float speed = 0.1f;
    private Material mat;
    private Vector2 offset;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        offset = Vector2.zero;
    }

    void Update()
    {
        offset += new Vector2(1, 1).normalized * speed * Time.deltaTime;
        mat.mainTextureOffset = offset;
    }
}
