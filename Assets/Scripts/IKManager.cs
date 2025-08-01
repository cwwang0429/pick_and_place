using System;
using System.Collections.Generic;
using Unity.Robotics.UrdfImporter.Control;
using UnityEngine;
using UnityEngine.UI;

public class IKManage : MonoBehaviour
{
    public Slider shoulderSlider;
    public Slider armSlider;
    public Slider elbowSlider;
    public Slider wristSlider;
    public Slider handSlider;
    public Slider toolSlider;

    public InputField px;
    public InputField py;
    public InputField pz;

    public Canvas canvas;
    private TCP tcp;
    private UART ur;

    private float armOffset = 90;
    private float elbowOffset = -90;
    private const float D2R = Mathf.PI / 180;
    private const float R2D = 180 / Mathf.PI;

    private List<float[]> dh; //alpha a d theta
    private List<float[]> realdh; //alpha a d theta
    private List<float[]> angleLimit;
    private const float L1 = 15.0f;
    private const float L2 = 15.0f;
    private const float L3 = 10.0f;
    private Matrix4x4 endEffectorPosition;

    private Vector3 realcurrent;
    private Vector3 current;
    private Vector3 target;
    private Vector3 velocity;
    private bool doIK = false;
    private bool reverse = false;

    public float Kp = 5.0f;
    public float Kp1 = 5.0f;
    public float Kd = 1.0f;
    public float Ki = 1.0f;
    private float prevError = 0.0f;
    private float integral = 0.0f;
    private float integralMax = 2.0f;

    private bool vFlag = true;

    /*public float vKp = 1;
    public float vKd = 0;
    public float vKi = 0;
    private float vprevError = 0.0f;
    private float vintegral = 0.0f;
    private float vintegralMax = 2.0f;*/

    public GameObject Arm;
    public GameObject toolLink;
    private Unity.Robotics.UrdfImporter.Control.Controller controller;

    // Start is called before the first frame update
    void Start()
    {
        tcp = canvas.GetComponent<TCP>();
        ur = shoulderSlider.GetComponentInParent<UART>();
        controller = Arm.GetComponent<Unity.Robotics.UrdfImporter.Control.Controller>();
        

        dh = new List<float[]>();
        dh.Add(new float[] { Mathf.PI / 2, 0, 0, 0 * D2R });
        dh.Add(new float[] { 0, L1, 0, 90 * D2R });
        dh.Add(new float[] { 0, L2, 0, 0 * D2R });
        dh.Add(new float[] { 0, L3, 0, 0 * D2R });

        realdh = new List<float[]>();
        realdh.Add(new float[] { Mathf.PI / 2, 0, 0, 0 * D2R });
        realdh.Add(new float[] { 0, L1, 0, 90 * D2R });
        realdh.Add(new float[] { 0, L2, 0, 0 * D2R });
        realdh.Add(new float[] { 0, L3, 0, 0 * D2R });

        angleLimit = new List<float[]>();
        angleLimit.Add(new float[] { 90 * D2R, (55 + armOffset) * D2R, (170 + elbowOffset) * D2R, 80 * D2R });
        angleLimit.Add(new float[] { -90 * D2R, (-55 + armOffset) * D2R, (-10 + elbowOffset) * D2R, -80 * D2R });

        FK();
        realcurrent = current;
    }

    // Update is called once per frame
    void Update()
    {
        controller.DistanceError = GetDistance(realcurrent, target);
        if (doIK)
        {
            shoulderSlider.value = dh[0][3] * R2D;
            armSlider.value = dh[1][3] * R2D - armOffset;
            elbowSlider.value = dh[2][3] * R2D - elbowOffset;
            wristSlider.value = dh[3][3] * R2D;

            float distance_error = GetDistance(current, target);

            if (distance_error <= 1.0f)
            {
                doIK = false;
                Debug.Log("1: " + (dh[0][3] * R2D) + "    2: " + (dh[1][3] * R2D - armOffset) + "     3: " + (dh[2][3] * R2D - elbowOffset) + "     4: " + (dh[3][3] * R2D));
                Debug.Log("x: " + endEffectorPosition.m03.ToString("0.0") + "    y: " + endEffectorPosition.m13.ToString("0.0") + "    z: " + endEffectorPosition.m23.ToString("0.0"));

                UpdateDHAngle();
                FK();
                Debug.Log("1: " + (dh[0][3] * R2D) + "    2: " + (dh[1][3] * R2D - armOffset) + "     3: " + (dh[2][3] * R2D - elbowOffset) + "     4: " + (dh[3][3] * R2D));
                Debug.Log("x: " + endEffectorPosition.m03.ToString("0.0") + "    y: " + endEffectorPosition.m13.ToString("0.0") + "    z: " + endEffectorPosition.m23.ToString("0.0"));
            }
            else if (distance_error > 1.0f && distance_error < 2.0f)
            {
                IK_PID();
                //System.Threading.Thread.Sleep(100);
            }
            else
            {
                IK_PID();
                //System.Threading.Thread.Sleep(100);
            }
        }

        realdh[0][3] = controller.theta[0] * D2R;
        realdh[1][3] = (controller.theta[1] + armOffset) * D2R;
        realdh[2][3] = (controller.theta[2] + elbowOffset) * D2R;
        realdh[3][3] = controller.theta[3] * D2R;
        //Debug.Log("1: " + (dh[0][3] * R2D) + "    2: " + (dh[1][3] * R2D - armOffset) + "     3: " + (dh[2][3] * R2D - elbowOffset) + "     4: " + (dh[3][3] * R2D));
        Matrix4x4 endPosition = Matrix4x4.identity;
        for (int i = 0; i < realdh.Count; i++)
        {
            endPosition = endPosition * (TMatrix2(realdh[i]).transpose);
        }

        if (vFlag)
        {
            velocity.x = endPosition.m03 - realcurrent.x;
            velocity.y = endPosition.m13 - realcurrent.y;
            velocity.z = endPosition.m23 - realcurrent.z;

            realcurrent.x = endPosition.m03;
            realcurrent.y = endPosition.m13;
            realcurrent.z = endPosition.m23;
            vFlag = false;
        }
        else
        {
            vFlag = true;
        }
        //互補濾波器
        //ur.gyro.x .y .z
        //ur.acc.x .y .z

        //ur.motor_angle[0~3]
        
        if (tcp.connectFlag && tcp.measurDrop.value == 0) tcp.TcpSend(ur.acc.x, ur.acc.y, ur.acc.z);
        //if (tcp.connectFlag && tcp.measurDrop.value == 0) tcp.TcpSend(ur.gyro.x, ur.gyro.y, ur.gyro.z);
        //真實馬達
        else if (tcp.connectFlag && tcp.measurDrop.value == 1) tcp.TcpSend(ur.motor_angle[0], ur.motor_angle[1], ur.motor_angle[2]);
        else if (tcp.connectFlag && tcp.measurDrop.value == 2) tcp.TcpSend(ur.motor_angle[3], 90, 41);
        //real dh
        /*if (tcp.connectFlag && tcp.measurDrop.value == 1) tcp.TcpSend(controller.theta[0] + 90, controller.theta[1] + 90, controller.theta[2]);
        else if (tcp.connectFlag && tcp.measurDrop.value == 2) tcp.TcpSend(controller.theta[3] + 90, controller.theta[4] + 90, 41);*/

        else if (tcp.connectFlag && tcp.measurDrop.value == 3) tcp.TcpSend(realcurrent.x, realcurrent.y, realcurrent.z);
        //else if (tcp.connectFlag && tcp.measurDrop.value == 4) tcp.TcpSend(velocity.x, velocity.y, velocity.z);
        else if (tcp.connectFlag && tcp.measurDrop.value == 4) tcp.TcpSend(toolLink.transform.rotation.eulerAngles.x, toolLink.transform.rotation.eulerAngles.y, toolLink.transform.rotation.eulerAngles.z);
        else if (tcp.connectFlag && tcp.measurDrop.value == 5) tcp.TcpSend(realcurrent.x - target.x, realcurrent.y - target.y, realcurrent.z - target.z);

        //toolLink.transform.rotation.eulerAngles.x;
        
        ur.SetSpeed((byte)controller.speed);
    }

    private void UpdateDHAngle()
    {
        dh[0][3] = shoulderSlider.value * D2R;
        dh[1][3] = (armSlider.value + armOffset) * D2R;
        dh[2][3] = (elbowSlider.value + elbowOffset) * D2R;
        dh[3][3] = wristSlider.value * D2R;
    }

    private void InitDHAngle()
    {
        dh[0][3] = 0;
        dh[1][3] = 90 * D2R;
        dh[2][3] = 0;
        dh[3][3] = 0;
    }

    private Matrix4x4 TMatrix2(float[] DHparameters)
    {
        return new Matrix4x4(new Vector4(Mathf.Cos(DHparameters[3]), -Mathf.Cos(DHparameters[0]) * Mathf.Sin(DHparameters[3]), Mathf.Sin(DHparameters[3]) * Mathf.Sin(DHparameters[0]), DHparameters[1] * Mathf.Cos(DHparameters[3])),
                            new Vector4(Mathf.Sin(DHparameters[3]), Mathf.Cos(DHparameters[3]) * Mathf.Cos(DHparameters[0]), -Mathf.Cos(DHparameters[3]) * Mathf.Sin(DHparameters[0]), DHparameters[1] * Mathf.Sin(DHparameters[3])),
                            new Vector4(0, Mathf.Sin(DHparameters[0]), Mathf.Cos(DHparameters[0]), DHparameters[2]),
                            new Vector4(0, 0, 0, 1));
    }

    private Matrix4x4 FK()
    {
        endEffectorPosition = Matrix4x4.identity;
        for (int i = 0; i < dh.Count; i++)
        {
            endEffectorPosition = endEffectorPosition * (TMatrix2(dh[i]).transpose);
        }

        current.x = endEffectorPosition.m03;
        current.y = endEffectorPosition.m13;
        current.z = endEffectorPosition.m23;

        return endEffectorPosition;

    }

    /*private void IK()
    {
        for(int idx = 1; idx < dh.Count; idx++)
        {
            float slope = CalculateSlope(idx);

            dh[idx][3] += -slope * D2R;

            if(dh[idx][3] > angleLimit[0][idx])
            {
                dh[idx][3] = angleLimit[1][idx];
            }
            if (dh[idx][3] < angleLimit[1][idx])
            {
                dh[idx][3] = angleLimit[0][idx];
            }
            FK();
        }
    }

    private float CalculateSlope(int _joint)
    {
        Matrix4x4 positionBuffer = endEffectorPosition;
        Vector3 currentBuffer = current;

        float deltaTheta = 1.0f;

        float distance1 = GetDistance(current, target);

        dh[_joint][3] += deltaTheta * D2R;

        FK();

        float distance2 = GetDistance(current, target);

        dh[_joint][3] -= deltaTheta * D2R;

        //FK();
        endEffectorPosition = positionBuffer;
        current = currentBuffer;

        float slope = (distance2 - distance1) / deltaTheta;

        slope = slope * (Kp * distance1 + Kd * (distance1 - prevError) + Ki * integral);

        prevError = distance1;

        integral += distance1;

        if (integral > integralMax) integral = integralMax;
        else if (integral < -integralMax) integral = -integralMax;

        return slope;
    }*/

    private void IK()
    {
        for (int idx = 1; idx < dh.Count; idx++)
        {
            float s = CalculateSlidingSurface(idx); // 計算滑動面

            // 滑模控制律，滑模控制的控制輸出可分為兩部分
            float controlInput = ContinuousControl(s) + DiscontinuousControl(s);

            //Debug.Log("controlInput: " + controlInput);
            dh[idx][3] += -controlInput * D2R; // 使用控制輸出來更新角度

            // 限制角度範圍
            if (dh[idx][3] > angleLimit[0][idx])
            {
                dh[idx][3] = angleLimit[1][idx];
            }
            if (dh[idx][3] < angleLimit[1][idx])
            {
                dh[idx][3] = angleLimit[0][idx];
            }
            FK(); // 更新正向運動學
        }
    }

    private float CalculateSlidingSurface(int _joint)
    {
        Matrix4x4 positionBuffer = endEffectorPosition;
        Vector3 currentBuffer = current;

        float deltaTheta = 1.0f;

        float distance1 = GetDistance(current, target);

        dh[_joint][3] += deltaTheta * D2R;
        FK();

        float distance2 = GetDistance(current, target);

        dh[_joint][3] -= deltaTheta * D2R;

        // 恢復位置和狀態
        endEffectorPosition = positionBuffer;
        current = currentBuffer;

        // 計算滑動面 s = error + λ * error_dot
        float error = distance1;
        float errorDot = (distance2 - distance1) / deltaTheta;
        float lambda = 1.0f; // 可以根據需要調整
        float slidingSurface = error + lambda * errorDot;

        return slidingSurface;
    }

    // 連續控制項 (通常是類似於比例控制的項)
    private float ContinuousControl(float s)
    {
        float Kp = 1.0f; // 連續控制增益，根據需要調整
        return Kp * s;
    }

    // 不連續控制項 (滑模控制的切換項)
    private float DiscontinuousControl(float s)
    {
        float Kswitch = 1.0f; // 切換控制增益
        return Kswitch * Mathf.Sign(s); // 使用符號函數來切換控制
    }

    private void IK_PID()
    {
        for (int idx = 1; idx < dh.Count; idx++)
        {
            float slope1 = CalculateSlope1(idx);

            dh[idx][3] += -slope1 * D2R;

            if (dh[idx][3] > angleLimit[0][idx])
            {
                dh[idx][3] = angleLimit[1][idx];
            }
            if (dh[idx][3] < angleLimit[1][idx])
            {
                dh[idx][3] = angleLimit[0][idx];
            }
            FK();
        }
    }

    private float CalculateSlope1(int _joint)
    {
        Matrix4x4 positionBuffer = endEffectorPosition;
        Vector3 currentBuffer = current;

        float deltaTheta = 1.0f;

        float distance1 = GetDistance(current, target);

        dh[_joint][3] += deltaTheta * D2R;

        FK();

        float distance2 = GetDistance(current, target);

        dh[_joint][3] -= deltaTheta * D2R;

        //FK();
        endEffectorPosition = positionBuffer;
        current = currentBuffer;

        float slope1 = (distance2 - distance1) / deltaTheta;

        slope1 = slope1 * (Kp1 * distance1 + Kd * (distance1 - prevError) + Ki * integral);

        prevError = distance1;

        integral += distance1;

        if (integral > integralMax) integral = integralMax;
        else if (integral < -integralMax) integral = -integralMax;

        return slope1;
    }

    private float GetDistance(Vector3 _point1, Vector3 _point2)
    {
        return Vector3.Distance(_point1, _point2);
    }

    public void runIK()
    {
        target.x = float.Parse(px.text);
        target.y = float.Parse(py.text);
        target.z = float.Parse(pz.text);
        double angle = Math.Atan2(target.y, target.x);

        controller.DistanceError = GetDistance(realcurrent, target);

        if (target.x * current.x > 0)
        {
            UpdateDHAngle();
        }
        else
        {
            reverse = !reverse;
            InitDHAngle();
        }

        FK();

        if (angle > angleLimit[0][0])
        {
            dh[0][3] = (float)(angle - Math.PI);
        }
        else if (angle < angleLimit[1][0])
        {
            dh[0][3] = (float)(angle + Math.PI);
        }
        else
        {
            dh[0][3] = (float)angle;
        }

        doIK = true;
    }
}
