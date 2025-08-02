#include "RoboticArm.h"
//#include "../lib/AttitudeControl/AttitudeControl.h"

#define SCHED_TASK(func, _interval_ticks, _max_time_micros, _prio) SCHED_TASK_CLASS(HexRoboticArm, &RoboticArm, func, _interval_ticks, _max_time_micros, _prio)
#define FAST_TASK(func) FAST_TASK_CLASS(HexRoboticArm, &RoboticArm, func)

const Scheduler::Task HexRoboticArm::scheduler_tasks[] = {
    FAST_TASK_CLASS(SensorHandler, &RoboticArm.ins, update),
	FAST_TASK_CLASS(PilotCommand, &RoboticArm.pilotcommand, read_rc_input),
    FAST_TASK(run_rate_controller),
};

void HexRoboticArm::get_scheduler_tasks(const Scheduler::Task *&tasks,
                                 uint8_t &task_count,
                                 uint32_t &log_bit)
{
    tasks = &scheduler_tasks[0];
    task_count = ARRAY_SIZE(scheduler_tasks);
    log_bit = MASK_LOG_PM;
}

void HexRoboticArm::setup(){
    // initialise the main loop scheduler
    const Scheduler::Task *tasks;
    uint8_t task_count;
    uint32_t log_bit;
    get_scheduler_tasks(tasks, task_count, log_bit);
    scheduler.init(tasks, task_count, log_bit);
    pilotcommand.init();
    control.init(&ins, &pilotcommand);
    ins.init();
}

void HexRoboticArm::loop(){
	scheduler.loop();
}

void HexRoboticArm::run_rate_controller()
{
    control.update();
}

// rc_loops - reads user input from transmitter/receiver
void HexRoboticArm::hz_check()
{
	printf("%ld\n", HAL_GetTick());
}
