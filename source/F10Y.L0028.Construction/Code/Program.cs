using System;
using System.Threading.Tasks;


namespace F10Y.L0028.Construction
{
    class Program
    {
        static async Task Main()
        {
            await Program.Demonstrations_CliWrap();
        }

        static async Task Demonstrations_CliWrap()
        {
            await CliWrapDemonstrations.Instance
                .Command01()
                ;
        }
    }
}