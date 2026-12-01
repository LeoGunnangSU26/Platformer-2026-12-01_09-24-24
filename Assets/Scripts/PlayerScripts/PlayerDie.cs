using UnityEngine;

public class PlayerDie : MonoBehaviour
{
    Collider2D pcollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pcollider=gameObject.GetComponent<Collider2D>();   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(pcollider.IsTouchingLayers(LayerMask.GetMask("Enemy")) ||pcollider.IsTouchingLayers(LayerMask.GetMask("LevelHazard")))
        {
            FindAnyObjectByType<LevelManagement>().RestartScene();
            //Destroy(gameObject);
        }
    }
}
