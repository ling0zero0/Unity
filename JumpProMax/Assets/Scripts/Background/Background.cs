using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background : MonoBehaviour
{
    [SerializeField] private Vector2 movingSpeed;//

    private Vector2 offset;
    private Material mat;

    private void Awake()
    {
        mat = GetComponent<Renderer>().material;

    }
 
    // Update is called once per frame
    void Update()
    {
        offset = movingSpeed * Time.deltaTime;
        mat.mainTextureOffset += offset;
    }
}
