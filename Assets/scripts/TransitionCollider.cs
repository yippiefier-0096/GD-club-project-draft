using DG.Tweening;
using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TransitionCollider : MonoBehaviour
{
    public Grid original_layer;
    public Grid destination_layer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {

        print("transitioning");
        if (collision.gameObject.tag == "Transition")
        {
            
            destination_layer.gameObject.SetActive(true);
            var _map = destination_layer.gameObject;
            foreach (Tilemap i in _map.GetComponentsInChildren<Tilemap>())
            {
                i.color= new Color(1f,1f,1f,0);
                DOTween.To(() => i.color , x => i.color = x , Color.white , 0.3f);
            }
            original_layer.gameObject.SetActive(false);
        }
    }
}
