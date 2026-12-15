using System;

namespace api.Models;

public class Dog
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public bool IsNeutered {get; set;}
    public string Status {get; set;} = string.Empty;
    public string Description { get; set; } = string.Empty;
}
