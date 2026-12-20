using StmTestingSuite.Command.Base;
using StmTestingSuite.Model.Command;
using StmTestingSuite.Model.Command.Group;
using StmTestingSuite.Model.StmEnum;

namespace StmTestingSuite.Command
{
    public class CmdGetAlignmentResult(StmConnector comm, StmLogger? logger) : BaseStmCommand(comm, logger)
    {
        public override StmExternalCommandGroupType GroupType => StmExternalCommandGroupType.GET;
        public override ExternalCommand ExternalCommandType => ExternalCommand.GET_ALIGNMENT_RESULT;
        public override string Name => "Alignment Result";
        public override ushort ResponseSize => 6;
        public override IStmCommandResult InterpretResponseData(byte[] rawData)
        {
            Response response = new Response(rawData);

            return new StmCommandResult<Response?>(response, response.ToString());
        }

        public async Task<Response?> ExecuteWithResult()
        {
            return ((StmCommandResult<Response?>?)Execute().Result)?.Result;
        }

        public struct Response
        {
            public Response(byte[] rawData)
            {
                byte[] startBytes = { rawData[0], rawData[1] };
                MaxAlignmentIntensityStart = BitConverter.ToUInt16(startBytes);

                byte[] endBytes = { rawData[2], rawData[3] };
                MaxAlignmentIntensityEnd = BitConverter.ToUInt16(endBytes);

                byte[] upperLimitBytes = { rawData[4], rawData[5] };
                VerticalUpperLimit = BitConverter.ToUInt16(upperLimitBytes);
            }
            public ushort MaxAlignmentIntensityStart { get; }
            public ushort MaxAlignmentIntensityEnd { get; }
            public ushort VerticalUpperLimit { get; }

            public readonly override string ToString()
            {
                return $"({MaxAlignmentIntensityStart}, {MaxAlignmentIntensityEnd}, {VerticalUpperLimit})";
            }
        }
    }
}
