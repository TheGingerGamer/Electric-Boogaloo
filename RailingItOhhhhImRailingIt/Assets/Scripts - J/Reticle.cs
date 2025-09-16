using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reticle : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] RectTransform reticle;

    // Update is called once per frame
    void Update()
    {
        //Vector3 screenPosition = Camera.main.WorldToViewportPoint(target.position);
        Vector3 mouse = Input.mousePosition;
        float screen = Screen.width;
        Vector3 targetPosition = Camera.main.WorldToScreenPoint(target.position);
        if(mouse.x >= 0 && mouse.x <= screen)
        {
            reticle.position = targetPosition;
        }
    
    }
}
