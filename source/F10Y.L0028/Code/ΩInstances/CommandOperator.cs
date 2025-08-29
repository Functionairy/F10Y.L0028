using System;


namespace F10Y.L0028
{
    public class CommandOperator : ICommandOperator
    {
        #region Infrastructure

        public static ICommandOperator Instance { get; } = new CommandOperator();


        private CommandOperator()
        {
        }

        #endregion
    }
}
