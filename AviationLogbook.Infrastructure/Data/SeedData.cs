using AviationLogbook.Domain.Entities;
using AviationLogbook.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AviationLogbook.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(LogbookDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Countries.AnyAsync())
        {
            await SeedCountriesAsync(context);
        }

        if (!await context.Airfields.AnyAsync())
        {
            await SeedAirfieldsAsync(context);
        }

        if (!await context.Manufacturers.AnyAsync())
        {
            await SeedManufacturersAsync(context);
        }

        if (!await context.Models.AnyAsync())
        {
            await SeedModelsAsync(context);
        }

        if (!await context.Airframes.AnyAsync())
        {
            await SeedAirframesAsync(context);
        }

        if (!await context.Pilots.AnyAsync())
        {
            await SeedPilotsAsync(context);
        }

        if (!await context.Flights.AnyAsync())
        {
            await SeedFlightsAsync(context);
        }
    }

    private static async Task SeedCountriesAsync(LogbookDbContext context)
    {
        var countries = new[]
        {
            new Country { Id = Guid.NewGuid(), Name = "United States" },
            new Country { Id = Guid.NewGuid(), Name = "Canada" },
            new Country { Id = Guid.NewGuid(), Name = "United Kingdom" },
            new Country { Id = Guid.NewGuid(), Name = "Germany" },
            new Country { Id = Guid.NewGuid(), Name = "France" }
        };

        await context.Countries.AddRangeAsync(countries);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAirfieldsAsync(LogbookDbContext context)
    {
        var usa = await context.Countries.FirstAsync(c => c.Name == "United States");
        var canada = await context.Countries.FirstAsync(c => c.Name == "Canada");
        var uk = await context.Countries.FirstAsync(c => c.Name == "United Kingdom");

        var airfields = new[]
        {
            new Airfield { Id = Guid.NewGuid(), Name = "Los Angeles International Airport", IcaoCode = "KLAX", IataCode = "LAX", CountryId = usa.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "San Francisco International Airport", IcaoCode = "KSFO", IataCode = "SFO", CountryId = usa.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "John F. Kennedy International Airport", IcaoCode = "KJFK", IataCode = "JFK", CountryId = usa.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "O'Hare International Airport", IcaoCode = "KORD", IataCode = "ORD", CountryId = usa.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "Miami International Airport", IcaoCode = "KMIA", IataCode = "MIA", CountryId = usa.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "Toronto Pearson International Airport", IcaoCode = "CYYZ", IataCode = "YYZ", CountryId = canada.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "Vancouver International Airport", IcaoCode = "CYVR", IataCode = "YVR", CountryId = canada.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "London Heathrow Airport", IcaoCode = "EGLL", IataCode = "LHR", CountryId = uk.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "London Gatwick Airport", IcaoCode = "EGKK", IataCode = "LGW", CountryId = uk.Id },
            new Airfield { Id = Guid.NewGuid(), Name = "Manchester Airport", IcaoCode = "EGCC", IataCode = "MAN", CountryId = uk.Id }
        };

        await context.Airfields.AddRangeAsync(airfields);
        await context.SaveChangesAsync();
    }

    private static async Task SeedManufacturersAsync(LogbookDbContext context)
    {
        var manufacturers = new[]
        {
            new Manufacturer { Id = Guid.NewGuid(), Name = "Boeing" },
            new Manufacturer { Id = Guid.NewGuid(), Name = "Airbus" },
            new Manufacturer { Id = Guid.NewGuid(), Name = "Cessna" },
            new Manufacturer { Id = Guid.NewGuid(), Name = "Piper" },
            new Manufacturer { Id = Guid.NewGuid(), Name = "Embraer" }
        };

        await context.Manufacturers.AddRangeAsync(manufacturers);
        await context.SaveChangesAsync();
    }

    private static async Task SeedModelsAsync(LogbookDbContext context)
    {
        var boeing = await context.Manufacturers.FirstAsync(m => m.Name == "Boeing");
        var airbus = await context.Manufacturers.FirstAsync(m => m.Name == "Airbus");
        var cessna = await context.Manufacturers.FirstAsync(m => m.Name == "Cessna");

        var models = new[]
        {
            new Model { Id = Guid.NewGuid(), Name = "737-800", DisplayAs = "B737-800", ManufacturerId = boeing.Id, Notes = "Popular narrow-body aircraft" },
            new Model { Id = Guid.NewGuid(), Name = "777-300ER", DisplayAs = "B777-300ER", ManufacturerId = boeing.Id, Notes = "Wide-body long-range aircraft" },
            new Model { Id = Guid.NewGuid(), Name = "A320", DisplayAs = "A320", ManufacturerId = airbus.Id, Notes = "Single-aisle commercial aircraft" },
            new Model { Id = Guid.NewGuid(), Name = "A350-900", DisplayAs = "A350-900", ManufacturerId = airbus.Id, Notes = "Wide-body long-range aircraft" },
            new Model { Id = Guid.NewGuid(), Name = "172", DisplayAs = "C172", ManufacturerId = cessna.Id, Notes = "Popular training aircraft" }
        };

        await context.Models.AddRangeAsync(models);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAirframesAsync(LogbookDbContext context)
    {
        var b737Model = await context.Models.FirstAsync(m => m.DisplayAs == "B737-800");
        var a320Model = await context.Models.FirstAsync(m => m.DisplayAs == "A320");
        var c172Model = await context.Models.FirstAsync(m => m.DisplayAs == "C172");

        var airframes = new[]
        {
            new Airframe { Id = Guid.NewGuid(), Registration = "N123AA", ModelId = b737Model.Id, BasicWeight = "41413", Notes = "American Airlines B737-800" },
            new Airframe { Id = Guid.NewGuid(), Registration = "N456BA", ModelId = b737Model.Id, BasicWeight = "41500", Notes = "Another B737-800" },
            new Airframe { Id = Guid.NewGuid(), Registration = "D-AIBA", ModelId = a320Model.Id, BasicWeight = "37580", Notes = "Lufthansa A320" },
            new Airframe { Id = Guid.NewGuid(), Registration = "F-HEPB", ModelId = a320Model.Id, BasicWeight = "37600", Notes = "Air France A320" },
            new Airframe { Id = Guid.NewGuid(), Registration = "N12345", ModelId = c172Model.Id, BasicWeight = "1663", Notes = "Training aircraft" }
        };

        await context.Airframes.AddRangeAsync(airframes);
        await context.SaveChangesAsync();
    }

    private static async Task SeedPilotsAsync(LogbookDbContext context)
    {
        var pilots = new[]
        {
            new Pilot { Id = Guid.NewGuid(), Name = "John Smith", FirstName = "John", LastName = "Smith", EmailAddress = "john.smith@email.com" },
            new Pilot { Id = Guid.NewGuid(), Name = "Jane Doe", FirstName = "Jane", LastName = "Doe", EmailAddress = "jane.doe@email.com" },
            new Pilot { Id = Guid.NewGuid(), Name = "Mike Johnson", FirstName = "Mike", LastName = "Johnson", EmailAddress = "mike.johnson@email.com" }
        };

        await context.Pilots.AddRangeAsync(pilots);
        await context.SaveChangesAsync();
    }

    private static async Task SeedFlightsAsync(LogbookDbContext context)
    {
        var aircraft = await context.Airframes.ToListAsync();
        var airfields = await context.Airfields.ToListAsync();
        var pilots = await context.Pilots.ToListAsync();

        var random = new Random();
        var flights = new List<Flight>();

        // Create 20 sample flights
        for (int i = 1; i <= 20; i++)
        {
            var offBlocks = DateTime.Today.AddDays(-random.Next(1, 365)).AddHours(random.Next(6, 18));
            var flightDuration = random.Next(60, 480); // 1-8 hours
            var onBlocks = offBlocks.AddMinutes(flightDuration);

            var flight = new Flight
            {
                Id = Guid.NewGuid(),
                Name = $"Flight {i:000}",
                FlightNumber = $"FL{i:000}",
                Type = (FlightType)random.Next(1, 4),
                RegistrationId = aircraft[random.Next(aircraft.Count)].Id,
                FromId = airfields[random.Next(airfields.Count)].Id,
                ToId = airfields[random.Next(airfields.Count)].Id,
                OffBlocks = offBlocks,
                OnBlocks = onBlocks,
                TotalTime = flightDuration,
                TakeoffsDay = random.Next(0, 3),
                TakeoffsNight = random.Next(0, 2),
                LandingsDay = random.Next(0, 3),
                LandingsNight = random.Next(0, 2),
                PIC = random.Next(0, 2) == 1 ? flightDuration : 0,
                Copilot = random.Next(0, 2) == 1 ? flightDuration : 0,
                Night = random.Next(0, flightDuration / 3),
                IFR = random.Next(0, flightDuration / 2),
                XC = random.Next(0, 2) == 1 ? flightDuration : 0,
                PICContactId = pilots[random.Next(pilots.Count)].Id,
                Notes = $"Sample flight {i} for demonstration purposes"
            };

            flights.Add(flight);
        }

        await context.Flights.AddRangeAsync(flights);
        await context.SaveChangesAsync();
    }
}