namespace StmTestingSuite.Model.StmEnum
{
    public enum SubCommandId : byte
    {
        NONE = 0,
        ERROR = 1,
        SET_AZ_CLUTCH = 2,
        MOVE_N_STEPS_HORIZONTALLY = 6,
        GO_TO_POSITION_H = 7,
        DELAY = 8,
        SET_MOVEMENT_VERTICAL = 9,
        CALIBRATE_7_IN = 10,
        CALIBRATE_10_IN = 11,
        CALIBRATE_12_IN = 12,
        CALIBRATE_HOME = 13,
        GO_TO_POSITION_V = 14,
        MOVE_N_STEPS_V = 15,
        CALIBRATE_HORIZONTAL_POLARITY = 16,
        CALIBRATE_PLATTER_HEIGHT = 17,
        CALIBRATE_HOME_HEIGHT = 18,
        CALIBRATE_VERTICAL_BOUNDS = 19,
        NORMALIZE_AZ_ENCODER = 20,
        SET_H_MOTOR_POLARITY = 21,
        SET_POLL_SPEED = 22,
        MOVE_CLUTCH_TO_HOME = 23,
        MOVE_CLUTCH_TO_LIMIT = 24,
        H_ERROR_CORRECT = 25,
        CALIBRATE_RECORD_SCAN_END_POSITION = 26,
        SCAN_RECORD = 27,
        ALIGN_RECORD_SENSOR = 28
    }
}
