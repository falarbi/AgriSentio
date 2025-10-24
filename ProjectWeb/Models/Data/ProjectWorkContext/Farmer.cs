using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class Farmer
{
    public int Farmerid { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string Region { get; set; } = null!;

    public int Userid { get; set; }

    public virtual ICollection<Crop> Crops { get; set; } = new List<Crop>();

    public virtual ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual User User { get; set; } = null!;
}
