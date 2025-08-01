using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MotorControl : MonoBehaviour
{
    public GameObject ShoulderLink;
    public GameObject ArmLink;
    public GameObject ElbowLink;
    public GameObject WristLink;
    public GameObject HandLink;

    public Slider shoulderSlider;
    public Slider armSlider;
    public Slider elbowSlider;
    public Slider wristSlider;
    public Slider handSlider;
    public Slider toolSlider;

    private Transform Shoulder;
    private Transform Arm;
    private Transform Elbow;
    private Transform Wrist;
    private Transform Hand;

    // Start is called before the first frame update
    void Start()
    {
        Shoulder = ShoulderLink.GetComponent<Transform>();
        Arm = ArmLink.GetComponent<Transform>();
        Elbow = ElbowLink.GetComponent<Transform>();
        Wrist = WristLink.GetComponent<Transform>();
        Hand = HandLink.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        for (int idx = 1; idx <= 6; idx++)
        {
            if (idx == 4) continue;

            float value = 0;

            switch (idx)
            {
                case 1:
                    value = shoulderSlider.value;
                    break;
                case 2:
                    value = armSlider.value;
                    break;
                case 3:
                    value = elbowSlider.value;
                    /*Vector3 q = Elbow.eulerAngles;
                    if (q.x > value - 90)
                    {
                        q.x -= 0.1f;
                        Debug.Log(q);
                    }
                    else if(q.x < value - 90)
                    {
                        q.x += 0.1f;
                    }
                    Elbow.eulerAngles = q;*/
                    break;
                case 5:
                    value = wristSlider.value;
                    break;
                case 6:
                    value = handSlider.value;
                    break;
            }
        }
    }
}
