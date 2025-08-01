using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Robotics.UrdfImporter;

public class JointControl : MonoBehaviour
{
    Unity.Robotics.UrdfImporter.Control.Controller controller;

    public Unity.Robotics.UrdfImporter.Control.RotationDirection direction;
    public Unity.Robotics.UrdfImporter.Control.ControlType controltype;
    public float speed;
    public float torque;
    public float acceleration;
    public ArticulationBody joint;


    // 比例係數
    public float Kp;
    // 積分係數
    public float Ki;
    // 微分係數
    public float Kd;
    // 上一個誤差
    private float previousError;
    // 積分項
    private float integral;
    private float integralMax;

    private float speedMax;

    //private Vector3 current;
    //private Vector3 target;

    private float GetDistance(Vector3 _point1, Vector3 _point2)
    {
        return Vector3.Distance(_point1, _point2);
    }


    void Start()
    {
        direction = 0;
        controller = (Unity.Robotics.UrdfImporter.Control.Controller)this.GetComponentInParent(typeof(Unity.Robotics.UrdfImporter.Control.Controller));
        joint = this.GetComponent<ArticulationBody>();
        controller.UpdateControlType(this);
        speed = controller.speed;
        torque = controller.torque;
        acceleration = controller.acceleration;

        Kp = 1.0f;
        Ki = 0.0f;
        Kd = 0.0f;
        previousError = 0.0f;
        integral = 0.0f;
        integralMax = 2.0f;
        speedMax = 50.0f;
    }

    void FixedUpdate()
    {

        //speed = controller.speed;
        torque = controller.torque;
        acceleration = controller.acceleration;


        if (joint.jointType != ArticulationJointType.FixedJoint)
        {
            if (controltype == Unity.Robotics.UrdfImporter.Control.ControlType.PositionControl)
            {
                ArticulationDrive currentDrive = joint.xDrive;

                float newTargetDelta = (int)direction * Time.fixedDeltaTime * speed;

                if (joint.jointType == ArticulationJointType.RevoluteJoint)
                {
                    if (joint.twistLock == ArticulationDofLock.LimitedMotion)
                    {
                        if (newTargetDelta + currentDrive.target > currentDrive.upperLimit)
                        {
                            currentDrive.target = currentDrive.upperLimit;
                        }
                        else if (newTargetDelta + currentDrive.target < currentDrive.lowerLimit)
                        {
                            currentDrive.target = currentDrive.lowerLimit;
                        }
                        else
                        {
                            currentDrive.target += newTargetDelta;
                        }
                    }
                    else
                    {
                        currentDrive.target += newTargetDelta;

                    }
                }

                else if (joint.jointType == ArticulationJointType.PrismaticJoint)
                {
                    if (joint.linearLockX == ArticulationDofLock.LimitedMotion)
                    {
                        if (newTargetDelta + currentDrive.target > currentDrive.upperLimit)
                        {
                            currentDrive.target = currentDrive.upperLimit;
                        }
                        else if (newTargetDelta + currentDrive.target < currentDrive.lowerLimit)
                        {
                            currentDrive.target = currentDrive.lowerLimit;
                        }
                        else
                        {
                            currentDrive.target += newTargetDelta;
                        }
                    }
                    else
                    {
                        currentDrive.target += newTargetDelta;

                    }
                }

                joint.xDrive = currentDrive;

            }
        }
    }

    public void CalculateSpeed(float error, float positionError)
    {
        
        if (controller.t < 1.0f) 
        {
            speed = 10.0f;
        }else if(controller.t > 1.0f && controller.t < 2.0f)
        {
            speed = 10.0f;
        }else
        {
            speed = 10.0f;
        }

        if(positionError > 2.0f && positionError < 5.0f)
        {
            speed = 10.0f;
        }
        else if(positionError < 2.0f)
        {
            // 計算積分項
            /*integral += error;
            if (integral > integralMax) integral = integralMax;
            else if (integral < -integralMax) integral = -integralMax;

            // 計算微分項
            float derivative = error - previousError;

            // 更新上一個誤差
            previousError = error;

            // 計算 PID 控制器的輸出
            speed = Kp * error + Ki * integral + Kd * derivative;
            if (speed > speedMax) speed = speedMax;
            else if (speed < -speedMax) speed = -speedMax;*/
            speed = 10.0f;
        }


    }
}
