
/*
  simpleMovements.ino

 The simpleMovements sketch shows how to move each servo motor of the Braccio

 Created on 18 Nov 2015
 by Andrea Martino

 This example is in the public domain.
 */

#include "Braccio.h"
#include <Servo.h>
#include <Adafruit_MPU6050.h>
#include <Adafruit_Sensor.h>

Adafruit_MPU6050 imu;

Servo base;
Servo shoulder;
Servo elbow;
Servo wrist_rot;
Servo wrist_ver;
Servo gripper;

int M[6] = {90, 100, 0, 0, 90, 73};

sensors_event_t acc, gyro, temp;
bool imu_init = false;
unsigned long lastTime;
unsigned long lastTime_50;
bool StartMoveFlag = false;
int hz_ms = 20;

void setup() {
  //Initialization functions and set up the initial position for Braccio
  //All the servo motors will be positioned in the "safety" position:
  //Base (M1):90 degrees
  //Shoulder (M2): 45 degrees
  //Elbow (M3): 180 degrees
  //Wrist vertical (M4): 180 degrees
  //Wrist rotation (M5): 90 degrees
  //gripper (M6): 10 degrees
  Serial.begin(115200);
  Braccio.begin(90, 100, 0, 0, 90 , 73);

  if (!imu.begin()) {
    //Serial.println("Failed to find MPU6050 chip");
  }else{
    imu.setAccelerometerRange(MPU6050_RANGE_2_G);
    imu.setGyroRange(MPU6050_RANGE_250_DEG);
    imu_init = true;
  }
  
}

void loop() {
   /*
   Step Delay: a milliseconds delay between the movement of each servo.  Allowed values from 10 to 30 msec.
   M1=base degrees. Allowed values from 0 to 180 degrees
   M2=shoulder degrees. Allowed values from 35 to 145 degrees
   M3=elbow degrees. Allowed values from 5 to 175 degrees
   M4=wrist vertical degrees. Allowed values from 10 to 170 degrees
   M5=wrist rotation degrees. Allowed values from 10 to 170 degrees
   M6=gripper degrees. Allowed values from 10 to 73 degrees. 10: the tongue is open, 73: the gripper is closed.
  */
  
  if(Serial.available() > 15){
    byte check;
    byte IsReset;
    byte speed;
    Serial.readBytes(&check, 1);
    //Serial.println(String(check));
    if(check == 255){
      Serial.readBytes(&IsReset, 1);
      Serial.readBytes(&speed, 1);
      hz_ms = 1140 / speed;
      //hz_ms = 2000 / speed;
      byte buffer[12];
      Serial.readBytes(buffer, 12);
      M[0] = (int)buffer[1] << 8 | buffer[0];
      M[1] = (int)buffer[3] << 8 | buffer[2];
      M[2] = (int)buffer[5] << 8 | buffer[4];
      M[3] = (int)buffer[7] << 8 | buffer[6];
      M[4] = (int)buffer[9] << 8 | buffer[8];
      M[5] = (int)buffer[11] << 8 | buffer[10];

      /*int getIndex = Serial.readStringUntil(' ').toInt();
      //Serial.println("axis:" + String(getIndex));
      int getDistance = Serial.readStringUntil(' ').toInt();
      //Serial.println("d:" + String(getDistance));
      if(getIndex > 7 || getIndex < 1) {
        // 7 = reset
        //Serial.println("無效軸:" + String(getIndex));
        return;
      }*/
      if(IsReset == 253){
        M[0] = 90;
        M[1] = 60;
        M[2] = 0;
        M[3] = 0;
        M[4] = 90;
        M[5] = 73;
      }

      Serial.println("axis:" + String(M[0]) + "," + String(M[1]) + "," + String(M[2]) + "," + String(M[3]) + "," + String(M[4]) + "," + String(M[5]));
      Braccio.ServoMovement(M[0], M[1], M[2], M[3], M[4], M[5]); 
    }
  }
  
  //+++計算SPEED
  //SPEED1 ~ SPEED6
  //SPEED1 = CalculateSpeed(TARGET1 - CURRENT1, possitionError);
  //SPEED2 = CalculateSpeed(TARGET2 - CURRENT2, possitionError);
  //---計算SPEED

  unsigned long nowTime = millis();
  if(nowTime - lastTime >= hz_ms){ //控制Hz數
    Braccio.update(1);
    lastTime = nowTime;
  }

  unsigned long nowTime_50 = millis();
  if(true){
  //if(nowTime_50 - lastTime_50 >= 20){
    String buffer = "";
    if(imu_init){
      imu.getEvent(&acc, &gyro, &temp);
        /* Print out the values */
      /*byte data[sizeof(float) * 3];
      memcpy(&data[0], &acc.acceleration.x, 4);
      memcpy(&data[4], &acc.acceleration.y, 4);
      memcpy(&data[8], &acc.acceleration.z, 4);
      Serial.write(data, sizeof(data));*/
      buffer += "acc ";
      buffer += acc.acceleration.x;
      buffer +=" ";
      buffer += acc.acceleration.y;
      buffer +=" ";
      buffer += acc.acceleration.z;
      buffer +=" ";

      buffer += "gyro ";
      buffer += gyro.gyro.x;
      buffer +=" ";
      buffer += gyro.gyro.y;
      buffer +=" ";
      buffer += gyro.gyro.z;
      buffer +=" ";
    }

    /*buffer +="motor ";
    buffer +=Braccio.step_base;
    buffer +=" ";
    buffer +=Braccio.step_shoulder;
    buffer +=" ";
    buffer +=Braccio.step_elbow;
    buffer +=" ";
    buffer +=Braccio.step_wrist_ver;
    buffer +=" ";*/
    Serial.println(buffer);

    lastTime_50 = nowTime_50;
  }
}

float CalculateSpeed(int error, float position_error){
  //計算SPEED
}

void StartMove(){
  StartMoveFlag = true;
}
