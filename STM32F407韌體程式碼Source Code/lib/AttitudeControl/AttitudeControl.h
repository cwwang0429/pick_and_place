#pragma once
#include "PID.h"
#include "../SensorHandler/SensorHandler.h"
#include "../PilotCommand/PilotCommand.h"
#include "../Math/Math.h"

class AttitudeControl{
public:
	AttitudeControl();

	void init(SensorHandler* _ins, PilotCommand* _pilot);
	void update();
	void set_output_to_motors(int16_t* M);

	PID pid_roll_rate{0.4, 0.02, 0, 2.0};
	PID pid_pitch_rate{0.4, 0.02, 0, 2.0};
	PID pid_yaw_rate{1, 0.02, 0, 2.0};

	PID p_roll_angle{3.2, 0, 0, 1.0};
	PID p_pitch_angle{3.6, 0, 0, 1.0};

	float rate_max[3] = {1.2, 1.2, 1.2};

	float dh[4][4];

private:
	SensorHandler* ins;
	PilotCommand* pilotcommand;
};
