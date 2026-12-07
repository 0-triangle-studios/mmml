using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EditorGrid : MonoBehaviour
{
    public Transform target;
    public float snap;


    public RectTransform canvas;
    public GameObject gridline;
    private GameObject templine;
    void Start()
    {
        //get rounded values of corners
        Vector2 canvaspos = new Vector2(Mathf.Round(canvas.sizeDelta.x / 96), Mathf.Round(canvas.sizeDelta.y / 96));
        //96 was considered the most efficient scalant (simply by pure goddamn whimsy)

        //render from negative value of canvas pos to positive value
        for (float i = 1 + (canvaspos.x * -1); i < canvaspos.x - 1; i++)
        {
            templine = gridline;
            templine.GetComponent<LineRenderer>().SetPosition(0, new Vector3(0, 0, (canvaspos.y * -1) + 1));
            templine.GetComponent<LineRenderer>().SetPosition(1, new Vector3(0, 0, canvaspos.y - 1));
            GameObject.Instantiate(templine, new Vector3(i, 0, 0), Quaternion.identity, gameObject.transform);
        }
        for (float i = 1 + (canvaspos.y * -1); i < canvaspos.y - 1; i++)
        {
            templine = gridline;
            templine.GetComponent<LineRenderer>().SetPosition(0, new Vector3((canvaspos.x * -1) + 1, 0, 0));
            templine.GetComponent<LineRenderer>().SetPosition(1, new Vector3(canvaspos.x - 1, 0, 0));
            GameObject.Instantiate(templine, new Vector3(0, 0, i), Quaternion.identity, gameObject.transform);
        }
        Destroy(gridline);
        //this section was entirely mind coded (vibe coded but using my brain instead of AI)
        //tbh the result kinda looks crap regardless, I have no idea what the actual heck I was thinking about when writing this
    }

    void Update()
    {
        Vector3 pos = new Vector3(Mathf.Round(target.position.x / snap) * snap, transform.position.y, Mathf.Round(target.position.z / snap) * snap);
        gameObject.transform.position = pos;
    }
}
