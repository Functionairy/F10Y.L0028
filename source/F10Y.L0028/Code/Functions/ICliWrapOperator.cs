using System;
using System.Collections.Generic;

using CliWrap;

using F10Y.T0002;


namespace F10Y.L0028
{
    [FunctionsMarker]
    public partial interface ICliWrapOperator
    {
        public PipeTarget Get_ConsolePipeTarget()
        {
            var pipeTarget = PipeTarget.ToDelegate(Console.WriteLine);
            return pipeTarget;
        }

        public IEnumerable<string> Format_Result(CommandResult result)
        {
            var lines = Instances.EnumerableOperator.From($"{result.ExitCode}, {result.RunTime} ({result.StartTime} to {result.ExitTime})");
            return lines;
        }
    }
}
