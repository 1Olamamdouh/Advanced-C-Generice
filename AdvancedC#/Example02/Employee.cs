using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_.Example02
{
    internal struct Employee
    {

        //struct هي نوع قيمة (Value type)
        //struct هي نوع ثابت (Fixed type)
        //struct هي نوع غير قابل للتوريث (Non-inheritable type)
        //CONSTRUCTOR 
        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }


        //Properties
        //الـProperties بتستخدم لتخزين البيانات في الـstruct
        //الـProperties بتستخدم لتحديد الخصائص اللي هتكون موجودة في الـstruct
        //الـProperties بتستخدم لتحديد الخصائص اللي هتكون موجودة في الـstruct
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }


        public override string ToString()
        {
            return $"Employee [Id={Id}, Name={Name}, Salary={Salary}]";

        }


        public static bool operator ==(Employee left, Employee right)
        {
            return (left.Id == right.Id) &&
                (left.Name == right.Name) &&
                (left.Salary == right.Salary);
        }


        public static bool operator !=(Employee left, Employee right)
        {
            return (left.Id != right.Id) &&
                   (left.Name != right.Name) &&
                   (left.Salary != right.Salary);
        }



    }
}