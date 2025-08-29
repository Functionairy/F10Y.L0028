using System;


namespace F10Y.L0028
{
    public static class Instances
    {
        public static ICliWrapOperator CliWrapOperator => L0028.CliWrapOperator.Instance;
        public static ICommandOperator CommandOperator => L0028.CommandOperator.Instance;
        public static L0000.IEnumerableOperator EnumerableOperator => L0000.EnumerableOperator.Instance;
    }
}