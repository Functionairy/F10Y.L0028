using System;

using CliWrap;

using F10Y.T0002;


namespace F10Y.L0028
{
    [FunctionsMarker]
    public partial interface ICommandOperator
    {
        public Command With_ConsoleError(Command command)
        {
            var outputCommand = command.WithStandardErrorPipe(
                Instances.CliWrapOperator.Get_ConsolePipeTarget());

            return outputCommand;
        }

        public Command With_ConsoleOutput(Command command)
        {
            var outputCommand = command.WithStandardOutputPipe(
                Instances.CliWrapOperator.Get_ConsolePipeTarget());

            return outputCommand;
        }
    }
}
