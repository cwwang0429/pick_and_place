#include "PilotCommand.h"

extern UART_HandleTypeDef huart3;

PilotCommand::PilotCommand()
{

}

void PilotCommand::init()
{
	busy_flag = HAL_UART_Receive_IT(&huart3, RxBuf, sizeof(RxBuf));
	M[0] = 90;
	M[1] = 100;
	M[2] = 0;
	M[3] = 0;
	M[4] = 90;
	M[5] = 73;

}
void PilotCommand::read_rc_input()
{
	uint8_t buffer[26];
	memcpy(buffer, data, sizeof(data));
	uint8_t idx = 0;
	while(buffer[idx] != 255) {
		idx++;
		if(idx > 13) return;
	}
	if(idx != 0) memcpy(&buffer[0], &buffer[idx + 1], sizeof(uint8_t) * 12);

	uint16_t combinedData = ((uint16_t)buffer[1] << 8) | buffer[0];
	memcpy(&M[0], &combinedData, sizeof(float));

	combinedData = ((uint16_t)buffer[3] << 8) | buffer[2];
	memcpy(&M[1], &combinedData, sizeof(uint16_t));

	combinedData = ((uint16_t)buffer[5] << 8) | buffer[4];
	memcpy(&M[2], &combinedData, sizeof(uint16_t));

	combinedData = ((uint16_t)buffer[7] << 8) | buffer[6];
	memcpy(&M[3], &combinedData, sizeof(uint16_t));

	combinedData = ((uint16_t)buffer[9] << 8) | buffer[8];
	memcpy(&M[4], &combinedData, sizeof(uint16_t));

	combinedData = ((uint16_t)buffer[11] << 8) | buffer[10];
	memcpy(&M[5], &combinedData, sizeof(uint16_t));

	printf("1:%d, 2:%d, 3:%d, 4:%d, 5:%d, 6:%d\n", M[0], M[1], M[2], M[3], M[4], M[5]);
}
