#include "AttitudeControl.h"

extern UART_HandleTypeDef huart2;

AttitudeControl::AttitudeControl(){

}

void AttitudeControl::init(SensorHandler* _ins, PilotCommand* _pilot){
	ins = _ins;
	pilotcommand = _pilot;
    /*dh[0] = { M_PI / 2, 0,  0, 0 * DEG_TO_RAD };
    dh[1] = { 0, L1, 0, 90 * DEG_TO_RAD };
    dh[2] = { 0, L2, 0, 0 * DEG_TO_RAD };
    dh[3] = { 0, L3, 0, 0 * DEG_TO_RAD };*/
}

void AttitudeControl::update(){
	//控制器程式寫在這

	set_output_to_motors(pilotcommand->M);
}

void AttitudeControl::set_output_to_motors(int16_t* M){
	uint8_t buffer[13];
	buffer[0] = 255;
	memcpy(&buffer[1], M, 12);
	HAL_UART_Transmit(&huart2, buffer, 13, 100);
}

