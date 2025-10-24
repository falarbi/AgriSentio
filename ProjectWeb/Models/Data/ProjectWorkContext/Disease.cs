using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class Disease
{
    public int Diseaseid { get; set; }

    public string Diseasename { get; set; } = null!;

    public string Symptoms { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Prevention { get; set; } = null!;

    public virtual ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
}
