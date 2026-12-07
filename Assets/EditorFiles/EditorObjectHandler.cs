using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EditorObjectHandler : MonoBehaviour
{
    //Object = [Game, Obstacles, Decorates]
    //Edit = [World, Transform, Properties, Selection]
    public Camera myCamera;

    private Vector4 initmat;

    public bool selected;
    // Start is called before the first frame update
    void Start()
    {
        initmat=gameObject.GetComponent<MeshRenderer>().material.color;
    }

    // Update is called once per frame
    void Update()
    {
        //Get the mouse click position
        if (Input.GetMouseButtonDown(0) && Physics.Raycast(myCamera.ScreenPointToRay(Input.mousePosition), out RaycastHit hit))
        {
            if(hit.collider.gameObject == gameObject)
            {
                //Debug.Log(hit.transform.name); //for debugging
                if(selected)
                {
                    selected=false;
                }
                else
                {
                    selected=true;
                }
            }//these lines handle selection
        }
        if(selected)//these lines handle selection indication from external sources
        {
            gameObject.GetComponent<MeshRenderer>().material.color = initmat/4 + new Vector4(0,0.25f,0,0);
        }
        else
        {
            gameObject.GetComponent<MeshRenderer>().material.color = initmat;
        }
    }
}
