using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.UseCases
{
    public class OperationResult
    {
        public bool Success { get; }
        public string Error { get; }

        private OperationResult(bool success, string error)
        {
            Success = success;
            Error = error;
        }

        public static OperationResult Ok() => new OperationResult(true, null);
        public static OperationResult Fail(string error) => new OperationResult(false, error);
    }
}
