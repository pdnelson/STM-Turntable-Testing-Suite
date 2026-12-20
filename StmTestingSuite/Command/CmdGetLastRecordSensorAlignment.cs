using StmTestingSuite.Command.Base;
using StmTestingSuite.Model.Command;
using StmTestingSuite.Model.Command.Group;
using StmTestingSuite.Model.StmEnum;

namespace StmTestingSuite.Command
{
    internal class CmdGetLastRecordSensorAlignment(StmConnector comm, StmLogger? logger) : BaseStmCommand(comm, logger)
    {
        public override StmExternalCommandGroupType GroupType => StmExternalCommandGroupType.GET;

        public override ExternalCommand ExternalCommandType => ExternalCommand.GET_LAST_RECORD_SENSOR_ALIGNMENT;

        public override string Name => "Last Record Sensor Alignment";

        public override ushort ResponseSize => 2050;

        public override IStmCommandResult InterpretResponseData(byte[] rawData)
        {
            ushort[]? response = null;
            string responseString = "";

            if (rawData[0] == Constants.AdvancedDataStartKey && rawData[ResponseSize - 1] == Constants.AdvancedDataEndKey)
            {
                response = new ushort[1024];

                ushort profileIndex = 0;
                ushort dataIndex = 1;

                while (response.Length > profileIndex)
                {
                    byte[] data = { rawData[dataIndex], rawData[dataIndex + 1] };
                    response[profileIndex] = BitConverter.ToUInt16(data);

                    profileIndex++;
                    dataIndex += 2;
                }

                responseString = $"{{ {string.Join(", ", response)} }}";
            }

            return new StmCommandResult<ushort[]>(response, responseString);
        }

        public async Task<ushort[]> ExecuteWithResult()
        {
            var commandResult = (StmCommandResult<ushort[]>?)Execute().Result;

            if(commandResult == null || commandResult.Result == null)
            {
                return [];
            } else
            {
                return commandResult.Result;
            }
        }
    }
}
