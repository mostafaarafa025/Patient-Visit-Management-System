using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientVisitManagementSystem.ApplicationLayer.Validation;
using PatientVisitManagementSystem.DomainLayer.Entites.Constants;

namespace PatientVisitManagementSystem.ApplicationLayer.DTOs.Patient
{
    public class PatientCreateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        [PastOrTodayDate(ErrorMessage = "Date of birth cannot be in the future.")]
        public DateOnly DateOfBirth { get; set; }

        [StringLength(50)]
        public string? InsuranceNo { get; set; }
    }
}
