using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Domain.Entities
{
    public class Address
    {
        public int AddressId { get; set; }
        public int StudentId { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }

        public Student? Student { get; set; }
    }
}
