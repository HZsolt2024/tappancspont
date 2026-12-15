using System;
using api.Models;
using api.DTOs;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace api.Mappers;

public static class DogMapper
{
    public static DogDTO ToDogDTO(this Dog dogModel)
    {
        return new DogDTO
        {
            Id = dogModel.Id,
            Name = dogModel.Name,
            Age = dogModel.Age,
            IsNeutered = dogModel.IsNeutered,
            Status = dogModel.Status,
            Description = dogModel.Description
        };
    }

    public static Dog ToCreateDogDTO(this Dog dogModel)
    {
        return new Dog
        {
            Id = dogModel.Id,
            Name = dogModel.Name,
            Age = dogModel.Age,
            IsNeutered = dogModel.IsNeutered,
            Status = dogModel.Status,
            Description = dogModel.Description
        };
    }
}
