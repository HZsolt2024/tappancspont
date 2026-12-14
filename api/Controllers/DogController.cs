using System;
using api.Data;
using api.DTOs;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;


[Route("api/dogs")]
[ApiController]
public class DogController : ControllerBase
{
    private readonly ApplicationDBContext _context;


    public DogController(ApplicationDBContext context)
    {
        _context = context;
    }



    //Get every dog from the database
    [HttpGet]
    public IActionResult GetAll()
    {
        var dogs = _context.dogs.ToList()
        .Select(d => d.ToDogDTO());
        return Ok(dogs);
    }


    //Get a dog by name
    [HttpGet("{Name}")]
    public IActionResult GetByName([FromRoute] string Name)
    {
        var normalizedName = Name.Trim().ToLower();

        var dog = _context.dogs.Where(d => d.Name.ToLower() == normalizedName).ToList()
        .Select(d => d.ToDogDTO());
        return Ok(dog);
    }

}


