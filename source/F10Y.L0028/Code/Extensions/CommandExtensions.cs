using System;

using CliWrap;


namespace F10Y.L0028.Extensions
{
    public static class CommandExtensions
    {
        public static Command With_ConsoleError(this Command command)
            => Instances.CommandOperator.With_ConsoleError(command);

        public static Command With_ConsoleOutput(this Command command)
            => Instances.CommandOperator.With_ConsoleOutput(command);
    }
}
