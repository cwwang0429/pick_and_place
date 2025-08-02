/*
 Braccio.cpp - board library Version 2.0
 Written by Andrea Martino and Angelo Ferrante

 This library is free software; you can redistribute it and/or
 modify it under the terms of the GNU Lesser General Public
 License as published by the Free Software Foundation; either
 version 2.1 of the License, or (at your option) any later version.

 This library is distributed in the hope that it will be useful,
 but WITHOUT ANY WARRANTY; without even the implied warranty of
 MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU
 Lesser General Public License for more details.

 You should have received a copy of the GNU Lesser General Public
 License along with this library; if not, write to the Free Software
 Foundation, Inc., 51 Franklin St, Fifth Floor, Boston, MA  02110-1301  USA
 */

#include "Braccio.h"

   /*
   Step Delay: a milliseconds delay between the movement of each servo.  Allowed values from 10 to 30 msec.
   M1=base degrees. Allowed values from 0 to 180 degrees
   M2=shoulder degrees. Allowed values from 15 to 165 degrees
   M3=elbow degrees. Allowed values from 0 to 180 degrees
   M4=wrist vertical degrees. Allowed values from 0 to 180 degrees
   M5=wrist rotation degrees. Allowed values from 0 to 180 degrees
   M6=gripper degrees. Allowed values from 10 to 73 degrees. 10: the tongue is open, 73: the gripper is closed.
  */

#define M1_Offset 0
#define M2_Offset 20
#define M3_Offset 5
#define M4_Offset 10
#define M5_Offset 10
#define M6_Offset 0

#define M1_MAX 180 - M1_Offset
#define M2_MAX 165 - M2_Offset
#define M3_MAX 180 - M3_Offset
#define M4_MAX 180 - M4_Offset
#define M5_MAX 180 - M5_Offset
#define M6_MAX 73 - M6_Offset

#define M1_MIN 0 + M1_Offset
#define M2_MIN 15 + M2_Offset
#define M3_MIN 0 + M3_Offset
#define M4_MIN 0 + M4_Offset
#define M5_MIN 0 + M5_Offset
#define M6_MIN 10 + M6_Offset

extern Servo base;
extern Servo shoulder;
extern Servo elbow;
extern Servo wrist_ver;
extern Servo wrist_rot;
extern Servo gripper;

_Braccio Braccio;

//Initialize Braccio object
_Braccio::_Braccio() {
  step_base = 0;
  step_shoulder = 0;
  step_elbow = 0;
  step_wrist_ver = 0;
  step_wrist_rot = 0;
  step_gripper = 0;

  M1 = 0;
  M2 = 0;
  M3 = 0;
  M4 = 0;
  M5 = 0;
  M6 = 0;

  lastTime = 0;
}

/**
 * Braccio initialization and set initial position
 * By modifying this function you can set up the initial position of all the
 * servo motors of Braccio
 * @param soft_start_level: default value is 0 (SOFT_START_DEFAULT)
 * You should set begin(SOFT_START_DISABLED) if you are using the Arm Robot shield V1.6
 * SOFT_START_DISABLED disable the Braccio movements
 */
unsigned int _Braccio::begin(int vBase, int vShoulder, int vElbow,int vWrist_ver, int vWrist_rot, int vgripper, int soft_start_level) {
	//Calling Braccio.begin(SOFT_START_DISABLED) the Softstart is disabled and you can use the pin 12
	//if(soft_start_level!=SOFT_START_DISABLED){
	//	pinMode(SOFT_START_CONTROL_PIN,OUTPUT);
	//	digitalWrite(SOFT_START_CONTROL_PIN,LOW);
	//}

	// initialization of servo motor pins
	base.attach(11);
	shoulder.attach(10);
	elbow.attach(9);
  wrist_ver.attach(6);
	wrist_rot.attach(5);
	gripper.attach(3);

	if (vBase < M1_MIN) vBase=M1_MIN;
	if (vBase > M1_MAX) vBase=M1_MAX;
	if (vShoulder < M2_MIN) vShoulder=M2_MIN;
	if (vShoulder > M2_MAX) vShoulder=M2_MAX;
	if (vElbow < M3_MIN) vElbow=M3_MIN;
	if (vElbow > M3_MAX) vElbow=M3_MAX;
	if (vWrist_ver < M4_MIN) vWrist_ver=M4_MIN;
	if (vWrist_ver > M4_MAX) vWrist_ver=M4_MAX;
	if (vWrist_rot > M5_MAX) vWrist_rot=M5_MAX;
	if (vWrist_rot < M5_MIN) vWrist_rot=M5_MIN;
  if (vgripper < M6_MIN) vgripper = M6_MIN;
	if (vgripper > M6_MAX) vgripper = M6_MAX;

  step_base = vBase + M1_Offset;
  step_shoulder = vShoulder + M2_Offset;
  step_elbow = vElbow + M3_Offset;
  step_wrist_ver = vWrist_ver + M4_Offset;
  step_wrist_rot = vWrist_rot + M5_Offset;
  step_gripper = vgripper + M6_Offset;

  M1 = step_base;
  M2 = step_shoulder;
  M3 = step_elbow;
  M4 = step_wrist_ver;
  M5 = step_wrist_rot;
  M6 = step_gripper;

	// Set up the initial degree for each step motor
	base.write(step_base);
	shoulder.write(step_shoulder);
	elbow.write(step_elbow);
	wrist_ver.write(step_wrist_ver);
	wrist_rot.write(step_wrist_rot);
	gripper.write(step_gripper);

	if(soft_start_level!=SOFT_START_DISABLED)
   		_softStart(soft_start_level);
	return 1;
}

/*
Software implementation of the PWM for the SOFT_START_CONTROL_PIN,HIGH
@param high_time: the time in the logic level high
@param low_time: the time in the logic level low
*/
void _Braccio::_softwarePWM(int high_time, int low_time){
	digitalWrite(SOFT_START_CONTROL_PIN,HIGH);
	delayMicroseconds(high_time);
	digitalWrite(SOFT_START_CONTROL_PIN,LOW);
	delayMicroseconds(low_time); 
}

/*
* This function, used only with the Braccio Shield V4 and greater,
* turns ON the Braccio softly to save it from breaking.
* The SOFT_START_CONTROL_PIN is used as a software PWM
* @param soft_start_level: the minimum value is -70, default value is 0 (SOFT_START_DEFAULT)
*/
void _Braccio::_softStart(int soft_start_level){      
	long int tmp=millis();
	while(millis()-tmp < LOW_LIMIT_TIMEOUT)
		_softwarePWM(80+soft_start_level, 450 - soft_start_level);   //the sum should be 530 usec	

	while(millis()-tmp < HIGH_LIMIT_TIMEOUT)
		_softwarePWM(75 + soft_start_level, 430 - soft_start_level); //the sum should be 505 usec

	digitalWrite(SOFT_START_CONTROL_PIN,HIGH);
}

/**
 * This functions allows you to control all the servo motors
 * 
 * @param stepDelay The delay between each servo movement
 * @param vBase next base servo motor degree
 * @param vShoulder next shoulder servo motor degree
 * @param vElbow next elbow servo motor degree
 * @param vWrist_ver next wrist rotation servo motor degree
 * @param vWrist_rot next wrist vertical servo motor degree
 * @param vgripper next gripper servo motor degree
 */
int _Braccio::ServoMovement(int vBase, int vShoulder, int vElbow,int vWrist_ver, int vWrist_rot, int vgripper) {

	// Check values, to avoid dangerous positions for the Braccio
	if (vBase < M1_MIN) vBase=M1_MIN;
	if (vBase > M1_MAX) vBase=M1_MAX;
	if (vShoulder < M2_MIN) vShoulder=M2_MIN;
	if (vShoulder > M2_MAX) vShoulder=M2_MAX;
	if (vElbow < M3_MIN) vElbow=M3_MIN;
	if (vElbow > M3_MAX) vElbow=M3_MAX;
	if (vWrist_ver < M4_MIN) vWrist_ver=M4_MIN;
	if (vWrist_ver > M4_MAX) vWrist_ver=M4_MAX;
	if (vWrist_rot > M5_MAX) vWrist_rot=M5_MAX;
	if (vWrist_rot < M5_MIN) vWrist_rot=M5_MIN;
  if (vgripper < M6_MIN) vgripper = M6_MIN;
	if (vgripper > M6_MAX) vgripper = M6_MAX;

  M1 = vBase + M1_Offset;
  M2 = vShoulder + M2_Offset;
  M3 = vElbow + M3_Offset;
  M4 = vWrist_ver + M4_Offset;
  M5 = vWrist_rot + M5_Offset;
  M6 = vgripper + M6_Offset;
}

void _Braccio::update(int step){
  //For each servo motor if next degree is not the same as the previous then do the movement
  unsigned long nowTime = millis();
  if(nowTime - lastTime >= 20){
    if (M1 != step_base) 
    {			
      //One step ahead
      if (M1 > step_base) {
        step_base+=step;
      }
      //One step beyond
      if (M1 < step_base) {
        step_base-=step;
      }
      base.write(step_base);
    }

    if (M2 != step_shoulder)  
    {
      //One step ahead
      if (M2 > step_shoulder) {
        step_shoulder+=step;
      }
      //One step beyond
      if (M2 < step_shoulder) {
        step_shoulder-=step;
      }
      shoulder.write(step_shoulder);
    }

    if (M3 != step_elbow)  
    {
      //One step ahead
      if (M3 > step_elbow) {
        step_elbow+=step;
      }
      //One step beyond
      if (M3 < step_elbow) {
        step_elbow-=step;
      }
      elbow.write(step_elbow);
    }
    
    if (M4 != step_wrist_ver)
    {
      //One step ahead
      if (M4 > step_wrist_ver) {
        step_wrist_ver+=step;
      }
      //One step beyond
      if (M4 < step_wrist_ver) {
        step_wrist_ver-=step;
      }
      wrist_ver.write(step_wrist_ver);
    }

    if (M5 != step_wrist_rot) 
    {
      //One step ahead
      if (M5 > step_wrist_rot) {
        step_wrist_rot+=step;				
      }
      //One step beyond
      if (M5 < step_wrist_rot) {
        step_wrist_rot-=step;
      }
      wrist_rot.write(step_wrist_rot);
    }

    if (M6 != step_gripper)
    {
      if (M6 > step_gripper) {
        step_gripper+=step;
      }
      //One step beyond
      if (M6 < step_gripper) {
        step_gripper-=step;
      }
      gripper.write(step_gripper);
    }
    lastTime = nowTime;
    //Serial.println(String(nowTime));
  }
  //delay between each movement
  //delay(stepDelay);
}
