using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class Feedback
{
    public int Feedbackid { get; set; }

    public string Comment { get; set; } = null!;

    public DateTime Date { get; set; }

    public int Farmerid { get; set; }

    public int Officerid { get; set; }

    public virtual Farmer Farmer { get; set; } = null!;

    public virtual Officer Officer { get; set; } = null!;
}
