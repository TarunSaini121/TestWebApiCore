namespace Entity.Model;
using System.ComponentModel.DataAnnotations;

public class Country
{
    public int id { get; set; }
    public string name { get; set; }

    [StringLength(50)]
    public string Continent { get; set; } = "Asia";

    public bool IsAsia { get; set; } = true;
}
