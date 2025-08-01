using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIControl : MonoBehaviour
{
    public Canvas ScriptMode;
    public Canvas SliderMode;
    public Canvas Building;
    public Canvas Setting;

    public GameObject IK;
    public GameObject Arm;

    // Start is called before the first frame update
    void Start()
    {
        Building.enabled = false;
        ScriptMode.enabled = false;
        Setting.enabled = false;
    }

    public void BuildingPage()
    {
        Building.enabled = !Building.enabled;
    }

    public void SelectMode()
    {
        ScriptMode.enabled = !ScriptMode.enabled;
        SliderMode.enabled = !SliderMode.enabled;
    }

    public void SettingPage()
    {
        Setting.enabled = !Setting.enabled;

        if (Setting.enabled)
        {
            InputField[] inputFields;

            inputFields = Setting.GetComponentsInChildren<InputField>();

            IKManage _IKManage = IK.GetComponent<IKManage>();

            inputFields[0].text = _IKManage.Kp.ToString();
            inputFields[1].text = _IKManage.Ki.ToString();
            inputFields[2].text = _IKManage.Kd.ToString();

            JointControl jointControl;

            jointControl = Arm.GetComponentInChildren<JointControl>();

            inputFields[3].text = jointControl.Kp.ToString();
            inputFields[4].text = jointControl.Ki.ToString();
            inputFields[5].text = jointControl.Kd.ToString();
        }
    }

    public void SettingSave()
    {
        InputField[] inputFields;

        inputFields = Setting.GetComponentsInChildren<InputField>();

        IKManage _IKManage = IK.GetComponent<IKManage>();

        _IKManage.Kp = float.Parse(inputFields[0].text);
        _IKManage.Ki = float.Parse(inputFields[1].text);
        _IKManage.Kd = float.Parse(inputFields[2].text);

        JointControl[] jointControls;

        jointControls = Arm.GetComponentsInChildren<JointControl>();

        float MKp = float.Parse(inputFields[3].text);
        float MKi = float.Parse(inputFields[4].text);
        float MKd = float.Parse(inputFields[5].text);

        foreach (JointControl jointControl in jointControls)
        {
            jointControl.Kp = MKp;
            jointControl.Ki = MKi;
            jointControl.Kd = MKd;
        }

        Setting.enabled = !Setting.enabled;
    }
}
