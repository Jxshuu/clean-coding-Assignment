using System;

namespace Assignment.Domain
{
    public sealed class NullItem : Item
    {
        public static readonly NullItem Instance = new NullItem();

        private NullItem() : base(-1, "Unknown", 0, DateTime.MinValue) { }
    }
}
