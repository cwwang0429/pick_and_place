#include "../SensorHandler/SensorHandler.h"
#include <cstring>

extern UART_HandleTypeDef huart3;

SensorHandler::SensorHandler(){
	build_in_test = false;
}

void SensorHandler::init(){
	if(imu.Init()) {
		printf("build_in_test error\n");
		return;
	}

	build_in_test = true;
}

void SensorHandler::update(){
	if(!build_in_test) return;
	imuUpdate();
}


void SensorHandler::imuUpdate(){

	imu.Read_Accel();
	imu.Read_Gyro();
	imu.Kalman_filter();

	roll = imu.DataStruct.Gx;
	pitch = imu.DataStruct.Gy;
	yaw = -imu.DataStruct.Gz;

	theta = imu.DataStruct.KalmanAngleY;
	phi = imu.DataStruct.KalmanAngleX;

	//printf("x:%f, y:%f, z:%f\n\n", imu.DataStruct.Ax, imu.DataStruct.Ay, imu.DataStruct.Az);

	float out[3] = {(float)imu.DataStruct.Ax, (float)imu.DataStruct.Ay, (float)imu.DataStruct.Az};
	HAL_UART_Transmit(&huart3, (uint8_t*)out, 3 * sizeof(float), 100);
}

