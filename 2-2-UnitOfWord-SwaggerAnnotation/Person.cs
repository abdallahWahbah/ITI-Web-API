using System;
using System.Collections.Generic;

namespace _3_Lab_dto;

public partial class Person
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public string Discriminator { get; set; } = null!;

    public int? Salary { get; set; }

    public string? Grade { get; set; }
}
