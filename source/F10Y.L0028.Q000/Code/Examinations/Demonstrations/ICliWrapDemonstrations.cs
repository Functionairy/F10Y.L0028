using System;
using System.Threading;
using System.Threading.Tasks;

using CliWrap;

using F10Y.T0006;
using F10Y.T0014.T001;


namespace F10Y.L0028.Q000
{
    [DemonstrationsMarker]
    public partial interface ICliWrapDemonstrations :
        IScriptTextOutputInfrastructure_Definition
    {
        public async Task Command01()
        {
            var cancellationTokenSource = new CancellationTokenSource();

            var cancellationToken = cancellationTokenSource.Token;

            var gettingResult = Cli.Wrap("where")
                .WithStandardErrorPipe(PipeTarget.ToDelegate(Console.WriteLine))
                .WithStandardOutputPipe(PipeTarget.ToDelegate(Console.WriteLine))
                .WithArguments("dotnet")
                .ExecuteAsync(cancellationToken);

            Console.WriteLine($"{gettingResult.ProcessId}: ProcessId");

            var result = await gettingResult;

            var lines_ForOutput = Instances.CliWrapOperator.Format_Result(result);

            await this.Write_Lines_AndOpen(lines_ForOutput);
        }
    }
}
