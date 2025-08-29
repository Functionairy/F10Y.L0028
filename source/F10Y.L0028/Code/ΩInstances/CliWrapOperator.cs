using System;


namespace F10Y.L0028
{
    public class CliWrapOperator : ICliWrapOperator
    {
        #region Infrastructure

        public static ICliWrapOperator Instance { get; } = new CliWrapOperator();


        private CliWrapOperator()
        {
        }

        #endregion
    }
}
