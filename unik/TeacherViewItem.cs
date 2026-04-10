using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unik
{
    public class TeacherViewItem
    {
        public int Id { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public string Category { get; set; }
        public int? Salary { get; set; }
        public string Street { get; set; }
        public string House { get; set; }
        public string Apt { get; set; }
    }
}
