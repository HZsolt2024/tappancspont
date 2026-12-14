using System;

namespace api.DTOs;

public class CreateDogRequestDTO
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public int Age {get; set;}
}
