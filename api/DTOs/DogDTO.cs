using System;

namespace api.DTOs;


//DTO for GET
public class DogDTO
{
    public int Id {get; set;} //PK
    public string Name {get; set;} = string.Empty;
    public int Age {get; set;}
    public string Description {get; set;} = string.Empty;
    public string Status {get; set;} = string.Empty;
    public bool IsNeutered {get; set;}

}
