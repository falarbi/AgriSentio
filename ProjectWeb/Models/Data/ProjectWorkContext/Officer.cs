using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class Officer
{
    public int Officerid { get; set; }

    public string Region { get; set; } = null!;

    public string Department { get; set; } = null!;

    public int Userid { get; set; }

    public virtual ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual User User { get; set; } = null!;
}
