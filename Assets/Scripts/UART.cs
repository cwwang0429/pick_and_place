using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;
using UnityEngine.UIElements;
using System.Threading;
using System;
using UnityEngine.UI;
using Unity.Robotics.UrdfImporter.Control;
public class UART : MonoBehaviour
{
    private SerialPort sp;
    private Thread thread;
    private bool thread_first = true;
    private bool thread_error = false;
    private short[] lastAxis = new short[] { 0, 0, 0, 0, 0, 0 };
    private short[] newAxis = new short[] { 0, 0, 0, 0, 0, 0 };
    private bool connectFlag = false;

    private bool IsReset = false;
    private byte MotorSpeed = 0;

    private TCP tcp;
    public Dropdown portDrop;
    public Text LogText;
    public Text ConnectBtn;

    public Vector3 acc;
    public Vector3 gyro;
    public int[] motor_angle = new int[] { 0, 0, 0, 0};

    private const bool STM32Connect = true;

    // Start is called before the first frame update
    void Start()
    {
        tcp = GetComponentInParent<TCP>();

        string[] portNames = SerialPort.GetPortNames();
        List<string> portList = new List<string>();
        for(int idx = 0; idx < portNames.Length; idx++)
        {
            portList.Add(portNames[idx]);
        }
        portDrop.AddOptions(portList);
        portDrop.value = 0;
        if(portNames.Length > 0)
            portDrop.captionText.text = portNames[0];
        thread = new Thread(new ThreadStart(DataReceive));
    }

    void FixedUpdate()
    {
        if (!connectFlag) return;

        if (thread_error)
        {
            thread_error = false;
            sp.Close();
            connectFlag = false;
            LogText.text += "結束接收ACC\n";
            ConnectBtn.text = "手臂連線";
            return;
        }

        if (!sp.IsOpen) return;

        if (!STM32Connect)
        {
            string buffer = "";
            for (int idx = 0; idx < 6; idx++)
            {
                if (newAxis[idx] != lastAxis[idx])
                {
                    buffer += (idx + 1).ToString() + ' ' + newAxis[idx].ToString() + ' ';
                    lastAxis[idx] = newAxis[idx];
                }
            }
            if (buffer == "") return;

            //Debug.Log("發送：" + buffer);
            sp.WriteLine(buffer);
        }
        else
        {
            byte[] sendBytes = new byte[sizeof(short) * 6 + 3];
            sendBytes[0] = 255;
            if (IsReset)
            {
                sendBytes[1] = 253;
                IsReset = false;
            }
            else
            {
                sendBytes[1] = 0;
            }

            sendBytes[2] = MotorSpeed;

            Buffer.BlockCopy(BitConverter.GetBytes(newAxis[0]), 0, sendBytes, 3, sizeof(short));
            Buffer.BlockCopy(BitConverter.GetBytes(newAxis[1]), 0, sendBytes, 3 + sizeof(short), sizeof(short));
            Buffer.BlockCopy(BitConverter.GetBytes(newAxis[2]), 0, sendBytes, 3 + sizeof(short) * 2, sizeof(short));
            Buffer.BlockCopy(BitConverter.GetBytes(newAxis[3]), 0, sendBytes, 3 + sizeof(short) * 3, sizeof(short));
            Buffer.BlockCopy(BitConverter.GetBytes(newAxis[4]), 0, sendBytes, 3 + sizeof(short) * 4, sizeof(short));
            Buffer.BlockCopy(BitConverter.GetBytes(newAxis[5]), 0, sendBytes, 3 +sizeof(short) * 5, sizeof(short));

            sp.Write(sendBytes, 0, sendBytes.Length);
        }
    }

    private void OnApplicationQuit()
    {
        if (connectFlag)
        {
            sp.Close();
            thread.Abort();
        }
    }

    public void Connect()
    {
        if (!connectFlag)
        {
            try
            {
                if (portDrop.captionText.text != null)
                {
                    if (sp == null)
                        sp = new SerialPort(portDrop.captionText.text, 115200, Parity.None, 8, StopBits.One);
                    sp.Open();
                    sp.WriteLine("0 0 ");
                    connectFlag = true;
                    LogText.text += "開始接收ACC\n";
                    ConnectBtn.text = "關閉連線";

                    if (thread_first)
                    {
                        thread.Start();
                        thread_first = false;
                    }
                    
                }
            }
            catch(Exception e)
            {
                LogText.text += "UART錯誤\n";
                Debug.Log(e);
            }
        }
        else
        {
            UartClose();
        }
    }

    private void  UartClose()
    {
        sp.Close();
        connectFlag = false;
        LogText.text += "結束接收ACC\n";
        ConnectBtn.text = "手臂連線";
    }
    public void SendCommand(int axis, short angle)
    {
        //Debug.Log(axis + " " + angle);
        newAxis[axis - 1] = angle;
    }

    public void ResetAxis()
    {
        if (!connectFlag) return;
        IsReset = true;
    }

    public void SetSpeed(byte _speed)
    {
        MotorSpeed = _speed;
    }
    private void DataReceive()
    {
        while (true)
        {
            try
            {
                if (sp.IsOpen)
                {
                    /*if (sp.BytesToRead > 12)
                    {
                        /*byte[] buffer = new byte[12];
                        sp.Read(buffer, 0, 12);

                        float value1 = BitConverter.ToSingle(buffer, 0);
                        float value2 = BitConverter.ToSingle(buffer, 4);
                        float value3 = BitConverter.ToSingle(buffer, 8);

                        if (tcp.connectFlag && tcp.measurDrop.value == 0) tcp.TcpSend(value1, value2, value3);
                        Debug.Log("接收到的浮點數：" + value1 + " " + value2 + " " + value3);

                    }*/
                    string receivedData = sp.ReadLine();
                    string[] values = receivedData.Split(' ');

                    for (int i = 0; i < values.Length; i++)
                    {
                        if (values[i] == "acc")
                        {
                            // 將字符串轉換為浮點數
                            acc.x = float.Parse(values[i + 1]);
                            acc.y = float.Parse(values[i + 2]);
                            acc.z = float.Parse(values[i + 3]);
                            i += 3;

                            // 在這裡使用解析得到的浮點數
                            //Debug.Log("接收到的加速度：" + acc.x + " " + acc.y + " " + acc.z);
                        }

                        if (values[i] == "motor")
                        {
                            // 將字符串轉換為浮點數
                            motor_angle[0] = int.Parse(values[i + 1]);
                            motor_angle[1] = int.Parse(values[i + 2]) - 20;
                            motor_angle[2] = int.Parse(values[i + 3]) - 5;
                            motor_angle[3] = int.Parse(values[i + 4]) - 10;
                            i += 4;
                            // 在這裡使用解析得到的浮點數
                            //Debug.Log("接收到的馬達角度：" + motor_angle[0] + " " + motor_angle[1] + " " + motor_angle[2] + " " + motor_angle[3]);
                        }

                        if (values[i] == "gyro")
                        {
                            // 將字符串轉換為浮點數
                            gyro.x = float.Parse(values[i + 1]);
                            gyro.y = float.Parse(values[i + 2]);
                            gyro.z = float.Parse(values[i + 3]);
                            i += 3;
                            // 在這裡使用解析得到的浮點數
                            //Debug.Log("接收到的陀螺儀：" + gyro.x + " " + gyro.y + " " + gyro.z);
                        }
                    }
                }
            }
            catch(Exception e){
                Debug.LogException(e);
                thread_error = true;
            }

            Thread.Sleep(1);
        }
    }
}
