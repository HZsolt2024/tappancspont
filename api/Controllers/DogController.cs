using System;
using System.Net.Http.Headers;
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

    [HttpGet("{Id:int}")]
    public IActionResult GetById([FromRoute] int Id)
    {
        var dog = _context.dogs.Find(Id);
        if (dog == null)
        {
            return NotFound();
        }

        return Ok(dog.ToDogDTO());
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
    [HttpGet("/name/{Name}")]
    public IActionResult GetByName([FromRoute] string Name)
    {
        var normalizedName = Name.Trim().ToLower();

        var dog = _context.dogs.Where(d => d.Name.ToLower() == normalizedName).ToList()
        .Select(d => d.ToDogDTO());
        return Ok(dog);
    }

    //Add a new dog
    [HttpPost]
    public IActionResult Create([FromBody] CreateDogRequestDTO dogDTO)
    {
        var dogModel = dogDTO.ToDogFromCreateDTO();
        _context.dogs.Add(dogModel);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = dogModel.Id }, dogModel.ToDogDTO());
    }

    [HttpPut]
    [Route("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] UpdateDogRequestDto updateDto)
    {
        var dogModel = _context.dogs.FirstOrDefault(x => x.Id == id);
        if (dogModel == null)
        {
            return NotFound();
        }

        dogModel.Name = updateDto.Name;
        dogModel.Age = updateDto.Age;
        dogModel.Description = updateDto.Description;
        dogModel.Status = updateDto.Status;
        dogModel.IsNeutered = updateDto.IsNeutered;

        _context.SaveChanges();

        return Ok(dogModel.ToDogDTO());
    }
}


