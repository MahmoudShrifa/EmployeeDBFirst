using System;
using System.Collections.Generic;

namespace EmployeeDBFurst.Models;

public partial class City
{
    public int CityId { get; set; }

    public string? CityNameArabic { get; set; }

    public string CityNameEnglish { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
