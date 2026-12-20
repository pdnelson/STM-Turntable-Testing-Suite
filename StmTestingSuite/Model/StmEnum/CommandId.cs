namespace StmTestingSuite.Model.StmEnum
{
    public enum CommandId : byte
    {
        NONE = 0,
        PAUSE = 1,
        UNPAUSE = 2,
        MOVE_N_STEPS_H = 3,
        HOME = 4,
        CALIBRATION_FIRST = 5,
        TEST_MODE = 6,
        ERROR = 7,
        TOGGLE_CLUTCH = 8,
        STEP_H_MOTOR = 9,
        GO_TO_POSITION_H = 10,
        GO_TO_POSITION_V = 11,
        MOVE_N_STEPS_V = 12,
        HOME_CLUTCH = 13,
        SET_CLUTCH = 14,
        CALIBRATION_MAINT = 15,
        SCAN_RECORD = 16,
        ALIGN_RECORD_SENSOR = 17
    }
}
