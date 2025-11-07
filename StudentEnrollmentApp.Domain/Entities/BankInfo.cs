using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Domain.Entities
{
    public class BankInfo
    {
        public int BankId { get; set; }
        public int StudentId { get; set; }
        public string? AccountHolder { get; set; }
        public string? BankName { get; set; }
        public string? IfscCode { get; set; }
        public decimal? PreBookingFee { get; set; }

        public Student? Student { get; set; }
    }
}
