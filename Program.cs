using Fundamentos.Arrays.DTO;
using System;


Console.WriteLine("=== Inheritance demo ===");

var citySedan = new Sedan(80);
Console.WriteLine($"Sedan -> Plate: {citySedan.LicensePlate}, Speed: {citySedan.Speed}, Wheels: {citySedan.Wheels}");
citySedan.SpeedUp();
Console.WriteLine($"Sedan after SpeedUp: {citySedan.Speed}");
citySedan.Honk();

var heavyTruck = new Truck(60, 500);
Console.WriteLine($"Truck -> Plate: {heavyTruck.LicensePlate}, Speed: {heavyTruck.Speed}, Wheels: {heavyTruck.Wheels}");
heavyTruck.SpeedUp();
Console.WriteLine($"Truck after SpeedUp: {heavyTruck.Speed}");
heavyTruck.Honk();

Console.WriteLine("Done!");
