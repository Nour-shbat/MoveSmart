// See https://aka.ms/new-console-template for more information
using CoreDomain;

Console.WriteLine("Hello, Wellcome to Move Smart application");

// show all trips
MoveSmartSystem moveSmartSystem = new MoveSmartSystem();
foreach (var trip in moveSmartSystem.Trips)
{
    Console.WriteLine($"Trip ID: {trip.TripId}, From: {trip.Origin} To: {trip.Destination}, Start: {trip.StartTime}, End: {trip.EndTime}");
}


