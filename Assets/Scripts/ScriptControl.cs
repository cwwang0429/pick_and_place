using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static ScriptControl;

public class ScriptControl : MonoBehaviour
{
    public Slider shoulderSlider;
    public Slider armSlider;
    public Slider elbowSlider;
    public Slider wristSlider;
    public Slider handSlider;
    public Slider toolSlider;

    public Dropdown scriptDrop;

    public class Command
    {
        public Command(int _type, int _axis, int _distance)
        {
            type = _type;
            axis = _axis;
            distance = _distance;
        }
        public int type;
        public int axis;
        public int distance;
    }
    public class Script
    {
        public string name;
        private List<Command> commandList = new List<Command>();
        private int runIndex = -1;
        public Command run()
        {
            runIndex++;

            if (runIndex >= commandList.Count)
            {
                runIndex = -1;
                return null;
            }


            return commandList[runIndex];
        }

        public void add(int type, int axis, int distanc)
        {
            commandList.Add(new Command(type, axis, distanc));
        }

        public void test()
        {
            Debug.Log(commandList.Count);
        }
    }

    public List<Script> scriptList = new List<Script>();
    private int runIndex = -1;
    // Start is called before the first frame update
    void FixedUpdate()
    {
        if (runIndex == -1) return;

        Command command = scriptList[runIndex].run();

        if (command == null)
        {
            runIndex = -1;
            return;
        }

        if (command.type == 0)
        {
            switch (command.axis)
            {
                case 1:
                    shoulderSlider.value = command.distance;
                    break;
                case 2:
                    armSlider.value = command.distance;
                    break;
                case 3:
                    elbowSlider.value = command.distance;
                    break;
                case 4:
                    wristSlider.value = command.distance;
                    break;
                case 5:
                    handSlider.value = command.distance;
                    break;
                case 6:
                    toolSlider.value = command.distance;
                    break;
            }
        }
    }

    public void refresh()
    {
        scriptDrop.ClearOptions();

        List<string> scriptName = new List<string>();
        for (int idx = 0; idx < scriptList.Count; idx++)
        {
            scriptName.Add(scriptList[idx].name);
        }
        scriptDrop.AddOptions(scriptName);
        scriptDrop.value = 0;
        if (scriptName.Count > 0)
            scriptDrop.captionText.text = scriptName[0];
    }

    public void run()
    {
        runIndex = scriptDrop.value;
    }
}
