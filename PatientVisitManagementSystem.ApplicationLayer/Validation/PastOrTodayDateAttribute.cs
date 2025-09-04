using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientVisitManagementSystem.ApplicationLayer.Validation
{
    public class PastOrTodayDateAttribute:ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateOnly date)
            {
                return date <= DateOnly.FromDateTime(DateTime.Now);
            }
            return false;
        }
    }
}
