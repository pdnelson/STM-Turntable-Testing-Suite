using StmTestingSuite.Command.Base;
using StmTestingSuite.Model.Command.Group;
using StmTestingSuite.Model.StmEnum;

namespace StmTestingSuite.Command
{
    internal class CmdSetToggleSensorSensitivity(StmConnector comm, StmLogger? logger) : BaseStmCommand(comm, logger)
    {
        public override StmExternalCommandGroupType GroupType => StmExternalCommandGroupType.SET;
        public override ExternalCommand ExternalCommandType => ExternalCommand.SET_TOGGLE_SENSOR_SENSITIVITY;
        public override string Name => "Toggle Sensor Sensitivity";
    }
}
