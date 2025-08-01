using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.UI;

public class TCP : MonoBehaviour
{
    // Start is called before the first frame update

    private NetworkStream stream;
    private TcpClient tcpClient;
    private bool tcp_error = false;
    public bool connectFlag = false;
    public Text LogText;
    public Text ConnectBtn;
    public Dropdown measurDrop;
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (tcp_error)
        {
            TcpClose();
            tcp_error = false;
        }
    }

    private void OnApplicationQuit()
    {
        if (connectFlag)
        {
            LogText.text += "Matlab連線錯誤\n";
            tcpClient.Close();
        }
    }

    public void TcpConnectClick()
    {
        if (!connectFlag)
            TcpConnect("127.0.0.1", 4000);
        else
            TcpClose();
    }

    private void TcpConnect(string ip, int port)
    {
        try
        {
            tcpClient = new TcpClient(ip, port);
            stream = tcpClient.GetStream();
            if (stream.CanWrite)
            {
                connectFlag = true;
                LogText.text += "開始繪製波型\n";
                ConnectBtn.text = "關閉";
            }
            else
            {
                LogText.text += "Matlab連線錯誤123\n";
            }
        }catch(Exception e)
        {
            LogText.text += "Matlab連線錯誤\n";
        }
    }

    private void TcpClose()
    {
        stream.Close();
        tcpClient.Close();
        connectFlag = false;
        LogText.text += "結束繪製波型\n";
        ConnectBtn.text = "示波器";
    }

    public void TcpSend(float value1 = 0.0f, float value2 = 0.1f, float value3 = 1.0f)
    {
        if (!connectFlag) return;

        try
        {
            // 將三個 float 值轉換為 byte array
            byte[] sendBytes = new byte[sizeof(float) * 3];
            Buffer.BlockCopy(BitConverter.GetBytes(value1), 0, sendBytes, 0, sizeof(float));
            Buffer.BlockCopy(BitConverter.GetBytes(value2), 0, sendBytes, sizeof(float), sizeof(float));
            Buffer.BlockCopy(BitConverter.GetBytes(value3), 0, sendBytes, sizeof(float) * 2, sizeof(float));

            // 寫入 byte array 到流中
            stream.Write(sendBytes, 0, sendBytes.Length);
        }catch(Exception e)
        {
            tcp_error = true;
        }
    }
}
