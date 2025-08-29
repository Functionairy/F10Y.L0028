using System;


namespace F10Y.L0028.Construction
{
    public class CliWrapDemonstrations : ICliWrapDemonstrations
    {
        #region Infrastructure

        public static ICliWrapDemonstrations Instance { get; } = new CliWrapDemonstrations();


        private CliWrapDemonstrations()
        {
        }

        #endregion
    }
}
