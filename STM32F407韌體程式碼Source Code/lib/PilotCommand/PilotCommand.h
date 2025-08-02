#pragma once
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <math.h>
#include "../Math/Math.h"
#include "stm32f4xx_hal.h"


class PilotCommand{
public:
	PilotCommand();

	void init();

	void read_rc_input();

	uint8_t RxBuf[26];
	uint8_t busy_flag;
	uint8_t data[26];

	int16_t M[6];

private:

};
