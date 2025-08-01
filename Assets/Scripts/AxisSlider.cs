using System;
using UnityEngine;
using UnityEngine.UI;

public class AxisSlider : MonoBehaviour
{ 
    private Slider slider;
    private Text textTemp;
    private UART ur;

    public float offset;
    public int axis;

    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponentInParent<Slider>();
        textTemp = GetComponent<Text>();
        ur = slider.GetComponentInParent<UART>();

        OnValueChange(slider.value);
        slider.onValueChanged.AddListener(OnValueChange);
    }

    void OnValueChange(float val)
    {
        float value = slider.value + offset;
        textTemp.text = value.ToString();

        ur.SendCommand(axis, (short)value);
    }
}
