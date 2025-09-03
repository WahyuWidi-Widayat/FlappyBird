using UnityEngine;

public class PipeController : MonoBehaviour
{
    public float pipespeed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * pipespeed * Time.deltaTime);
    }
}
