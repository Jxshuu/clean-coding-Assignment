namespace Assignment.Domain
{
    public sealed class NullEmployee : Employee
    {
        public static readonly NullEmployee Instance = new NullEmployee();

        private NullEmployee() : base("Unknown") { }
    }
}
