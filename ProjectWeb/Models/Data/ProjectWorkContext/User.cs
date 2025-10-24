using System;
using System.Collections.Generic;

namespace ProjectWeb.Models.Data.ProjectWorkContext;

public partial class User
{
    public int Userid { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Phonenumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Roleid { get; set; }

    public virtual ICollection<Farmer> Farmers { get; set; } = new List<Farmer>();

    public virtual ICollection<Officer> Officers { get; set; } = new List<Officer>();

    public virtual Role Role { get; set; } = null!;
}
