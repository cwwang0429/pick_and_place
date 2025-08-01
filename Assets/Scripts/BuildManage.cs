using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildManage : MonoBehaviour
{
    public InputField ScriptName;
    public GameObject MotorElement;
    public ScriptControl ScriptControl;

    private GameObject StartElement;
    private RectTransform StartETransform;
    private bool dragFlag = false;
    private Vector2 lastPoint;

    private List<GameObject> buildElements = new List<GameObject>();
    private int dragIndex = -1;
    private RectTransform dragTransform;
    private Image dragImage;
    private GameObject tailElement;
    private RectTransform tailETransform;

    // Start is called before the first frame update
    void Start()
    {
        StartElement = gameObject.transform.GetChild(0).gameObject;
        StartETransform = StartElement.GetComponent<RectTransform>();
        tailElement = StartElement;
        tailETransform = StartETransform;
    }

    void Update()
    {
        if (!dragFlag)
        {
            if (Input.GetMouseButtonDown(0))
            {
                for(int idx = 0; idx < buildElements.Count; idx++)
                {
                    if(buildElements[idx].transform.parent.gameObject.name != "Viewport")
                    {
                        if(buildElements[idx] != tailElement)
                        {
                            continue;
                        }
                    }
                    Vector2 Pos;
                    dragTransform = buildElements[idx].GetComponent<RectTransform>();
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(dragTransform, Input.mousePosition, null, out Pos);

                    bool isInRect =
                        Pos.x >= 0 &&
                        Pos.y >= 0 &&
                        Pos.x <= dragTransform.rect.width &&
                        Pos.y <= dragTransform.rect.height;
                    
                    if (isInRect)
                    {
                        dragFlag = true;
                        lastPoint = Pos;
                        dragIndex = idx;
                        dragImage = buildElements[idx].GetComponent<Image>();
                        break;
                    }
                }
            }
        }
        else
        {
            if (Input.GetMouseButton(0))
            {
                Vector2 Pos;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(dragTransform, Input.mousePosition, null, out Pos);

                Vector3 currentPosition = dragTransform.position;
                currentPosition.x += Pos.x - lastPoint.x;
                currentPosition.y += Pos.y - lastPoint.y;
                dragTransform.position = currentPosition;

                if(buildElements[dragIndex].transform.parent.gameObject.name != "Viewport")
                {
                    tailElement = buildElements[dragIndex].transform.parent.gameObject;
                    tailETransform = tailElement.GetComponent<RectTransform>(); ;
                    buildElements[dragIndex].transform.SetParent(transform, true);

                    if (!IsOverlap(tailETransform.position, tailETransform.rect, dragTransform.position, dragTransform.rect))
                    {
                        dragImage.color = Color.blue;
                    }
                    else
                    {
                        dragImage.color = Color.red;
                    }
                }
                else
                {
                    if (!IsOverlap(tailETransform.position, tailETransform.rect, dragTransform.position, dragTransform.rect))
                    {
                        dragImage.color = Color.blue;
                    }
                    else
                    {
                        dragImage.color = Color.red;
                    }
                }
            }
            else
            {
                if (!IsOverlap(tailETransform.position, tailETransform.rect, dragTransform.position, dragTransform.rect))
                {
                    Vector3 connectPosition = dragTransform.position;
                    connectPosition.x = tailElement.transform.position.x;
                    connectPosition.y = tailElement.transform.position.y - dragTransform.rect.height + 5;
                    dragTransform.position = connectPosition;
                    buildElements[dragIndex].transform.SetParent(tailElement.transform, true);
                    tailElement = buildElements[dragIndex];
                    tailETransform = dragTransform;
                }
                else
                {
                    if(buildElements[dragIndex].transform.parent.gameObject.name != "Viewport")
                    {
                        tailElement = buildElements[dragIndex].transform.parent.gameObject;
                        tailETransform = tailElement.GetComponent<RectTransform>(); ;
                        buildElements[dragIndex].transform.SetParent(transform, true);
                    }
                }

                dragFlag = false;
                dragIndex = -1;
            }
        }
    }

    public void CreateMotorElement()
    {
        GameObject temp = Instantiate(MotorElement, this.transform.position, Quaternion.identity, this.transform);
        temp.SetActive(true);
        Image background = temp.GetComponent<Image>();
        background.color = Color.red;
        buildElements.Add(temp);
    }

    private bool IsOverlap(Vector3 ap, Rect a, Vector3 bp, Rect b)
    {
        return ap.x + a.width < bp.x || ap.x > bp.x + b.width
            || ap.y > bp.y + b.height || ap.y + a.height < bp.y;
    }

    public void SaveScript()
    {
        if (StartElement.transform.childCount == 1) return;
        if (ScriptName.text == "") return;

        ScriptControl.Script buffer = new ScriptControl.Script();
        Transform objectBuffer = StartElement.transform.GetChild(1);
        bool continueFlag = true;
        while (continueFlag)
        {
            if(objectBuffer.name == "MotorElement(Clone)")
            {
                int axis = int.Parse(objectBuffer.GetChild(0).GetChild(2).GetComponent<Text>().text);
                int distance = int.Parse(objectBuffer.GetChild(1).GetChild(2).GetComponent<Text>().text);
                buffer.add(0, axis, distance);
            }

            //StartElement.transform.GetChildName
            if (objectBuffer.childCount == 4)
            {
                objectBuffer = objectBuffer.GetChild(3);
            }
            else
            {
                continueFlag = false;
            }
        }
        buffer.name = ScriptName.text;
        buffer.test();
        ScriptControl.scriptList.Add(buffer);
        ScriptControl.refresh();
    }
}
