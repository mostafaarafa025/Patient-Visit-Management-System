using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.Common
{
    public class Result
    {
        public bool Success { get; init; }
        public string Message { get; init; }
        public static Result Ok(string message = "") => new Result { Success = true, Message = message };
        public static Result Fail(string message) => new Result { Success = false, Message = message };
    }
}
