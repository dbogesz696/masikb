using System;

namespace GameStore.Entities;

public class Massages
{
public int Id { get; set; }
public required string MessageType { get; set; }
public int Price { get; set; }
}
