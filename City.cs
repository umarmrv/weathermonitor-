using System.Collections.Generic;
using System;
using System.Text.Json.Serialization;

namespace monitorweather;





public record City(
    int Id,
    string Name,
    double Latitude,
    double Longitude);
    
//  record istifoda burdam 


// public class City
// {
//     public int Id { get; }
//     public string Name { get; }
//     public double Latitude { get; }
//     public double Longitude { get; }
//
//     public City(
//         int id,
//         string name,
//         double latitude,
//         double longitude)
//     {
//         Id = id;
//         Name = name;
//         Latitude = latitude;
//         Longitude = longitude;
//     }
// }
//     