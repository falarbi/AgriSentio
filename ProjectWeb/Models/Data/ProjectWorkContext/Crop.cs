using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class Crop
{
    public int Cropid { get; set; }

    public string Cropname { get; set; } = null!;

    public int Farmerid { get; set; }

    public virtual Farmer Farmer { get; set; } = null!;
}
