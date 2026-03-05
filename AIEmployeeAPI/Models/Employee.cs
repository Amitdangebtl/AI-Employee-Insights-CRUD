using System;
using System.Collections.Generic;

namespace AIEmployeeAPI.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Salary { get; set; }

    public string Department { get; set; } = null!;

    public virtual ICollection<SalaryAnomaly> SalaryAnomalies { get; set; } = new List<SalaryAnomaly>();
}
