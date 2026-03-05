using System;
using System.Collections.Generic;

namespace AIEmployeeAPI.Models;

public partial class SalaryAnomaly
{
    public int AnomalyId { get; set; }

    public int EmployeeId { get; set; }

    public int DetectedSalary { get; set; }

    public string ThresholdUsed { get; set; } = null!;

    public string Reason { get; set; } = null!;

    public DateTime? DetectedOn { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
