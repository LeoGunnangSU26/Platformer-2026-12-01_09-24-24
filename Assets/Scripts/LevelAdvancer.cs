using UnityEngine;

public class LevelAdvancer : MonoBehaviour
{
    Collider2D pcollider;
    void Start()
    {
        pcollider=gameObject.GetComponent<Collider2D>();
    } 
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(pcollider.IsTouchingLayers(LayerMask.GetMask("Player")))
        {
            FindAnyObjectByType<LevelManagement>().AdvanceScene();
            //Destroy(gameObject);
        }
    }
}
