using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EditorUI : MonoBehaviour
{
    /*ATTENTION
    The following script is NOT to be accessed from Canvas, as Canvas handles input management ONLY
    Kind regards, (NOTE TO SELF LOL)
    */
    //this part handles canvas inputs
    void Update()
    {
        //handle input or something
    }
    //this part handles selection of objects
    public void DeSelect(bool invert)
    {
        foreach(GameObject temp in GameObject.FindGameObjectsWithTag("EditorObject"))
        {
            
            if(temp.GetComponent<EditorObjectHandler>().selected == false && invert == true)
            {
                temp.GetComponent<EditorObjectHandler>().selected = true;
            }
            else if (temp.GetComponent<EditorObjectHandler>().selected == true)
            {
                temp.GetComponent<EditorObjectHandler>().selected = false;
            }
        }
    }
    //public void SelectObjectBy()
    
    //this part handles the management of editor tabs
    public int tabindex;
    public List<GameObject> menutabs;

    public void SetNextTab(int indexptr)
    {
        foreach (GameObject temp in menutabs)
        {
            temp.SetActive(false);
        }
        menutabs[indexptr].SetActive(true);
    }//i split this into two functions cus for some stupid fricking reason Unity cannot handle multi-value params. Seriously wth bruh
    public void GotoNextTab(int indexadd)
    {
        foreach (GameObject temp in menutabs)
        {
            temp.SetActive(false);
        }
        tabindex += indexadd;
        while(tabindex > menutabs.Count)
        {
            tabindex -= menutabs.Count;
        }
        menutabs[tabindex].SetActive(true);
    }

    //this part and following parts handle EditorObject instantiation, positions, sizes, and rotations
    public void CreateObject(GameObject[] objects)
    {
        Debug.Log("a");
    }
    public void MoveObjects(string direction)
    {
        Vector3 temppos = Vector3.zero;//if x, change x by (+-)1
        if(direction.Substring(0, 1) == "x")
        {
            temppos = new Vector3(1,0,0);
        }
        else if (direction.Substring(0, 1) == "y")
        {
            temppos = new Vector3(0,1,0);
        }
        else if(direction.Substring(0, 1) == "z")
        {
            temppos = new Vector3(0,0,1);
        }
        else
        {
            throw new System.ArgumentException("Invalid direction '" + direction + "' has been entered, please use the direction format of (xyz)(+-)(divisor)");
        }
        temppos *= int.Parse(direction.Substring(1,1)+"1");
        foreach(GameObject temp in GameObject.FindGameObjectsWithTag("EditorObject"))
        {
            if(temp.GetComponent<EditorObjectHandler>().selected == true)
            {
                temp.transform.position += temppos;
                //for the main move triggers, the format will be (xyz)(+-)
            }
        }
    }
}
