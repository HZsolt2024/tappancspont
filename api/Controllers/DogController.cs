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
        .Select(p => p.ToDogDTO());
        return Ok(dogs);
    }






}


 