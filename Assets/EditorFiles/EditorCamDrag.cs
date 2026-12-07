using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EditorCamDrag : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public Canvas canvas;

    RectTransform camAnchor;//only works if script is attached to CamAnchor

    Vector3 ecampos;

    public GameObject ecam;

    // Start is called before the first frame update
    void Start()
    {
        camAnchor = GetComponent<RectTransform>();
        camAnchor.sizeDelta = new Vector2(canvas.GetComponent<RectTransform>().sizeDelta.x*0.8f,canvas.GetComponent<RectTransform>().sizeDelta.y*0.8f);
    }
    void IDragHandler.OnDrag(PointerEventData eventData)
    {
        camAnchor.anchoredPosition += eventData.delta / canvas.scaleFactor;
        ecam.transform.position = ecampos - new Vector3(canvas.transform.position.x / 100, 0, canvas.transform.position.y / 100) + new Vector3(camAnchor.position.x / 100, 0.5f, camAnchor.position.y / 100);
    }

    void IEndDragHandler.OnEndDrag(PointerEventData eventData)
    {
        camAnchor.anchoredPosition = Vector3.zero;
        ecampos = ecam.transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
