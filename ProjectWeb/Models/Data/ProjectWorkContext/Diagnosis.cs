using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class Diagnosis
{
    public int Diagnosisid { get; set; }

    public string Diagnosisnote { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int Farmerid { get; set; }

    public int Officerid { get; set; }

    public int Diseaseid { get; set; }

    public virtual Disease Disease { get; set; } = null!;

    public virtual Farmer Farmer { get; set; } = null!;

    public virtual Officer Officer { get; set; } = null!;
}
