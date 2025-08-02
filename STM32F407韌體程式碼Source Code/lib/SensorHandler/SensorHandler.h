#pragma once
//#include "MPU6050/mpu6050.h"
#include "ICM20948/ICM20948.h"
#include "../Math/Math.h"
#include "stdio.h"

class SensorHandler{
public:
	SensorHandler();

	void init();

	//static SensorHandler* get_singleton();

	// update gyro and accel values from accumulated samples
	void update();

	float get_roll() { return roll; }
	float get_pitch() { return pitch; }
	float get_yaw() { return yaw; }
	float get_phi() { return phi; }
	float get_theta() { return theta; }

	ICM20948 imu;

private:
	void imuUpdate();
	void HITLUpdate();

	float roll, pitch, yaw;
	float phi, theta;

	bool build_in_test;
};
