#pragma once
#include <stdio.h>

#include "../RoboticArm/defines.h"
#include "../lib/Common/Common.h"
#include "../lib/Scheduler/Scheduler.h"
#include "../lib/SensorHandler/SensorHandler.h"
#include "../lib/PilotCommand/PilotCommand.h"
#include "../lib/AttitudeControl/AttitudeControl.h"

class HexRoboticArm {
public:
	HexRoboticArm() {

	}

	void setup();
	void loop();

	SensorHandler ins;
	PilotCommand pilotcommand;

private:
	static const Scheduler::Task scheduler_tasks[];

    void get_scheduler_tasks(const Scheduler::Task *&tasks,
                             uint8_t &task_count,
                             uint32_t &log_bit);

	void run_rate_controller();
	void hz_check();

	Scheduler scheduler;
	AttitudeControl control;
};

extern HexRoboticArm RoboticArm;
extern UART_HandleTypeDef huart3;
