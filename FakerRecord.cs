// using Bogus;
// using System;
// using System.Collections.Generic;
// using System.Linq;

// // 1. The Data Model (Strongly Typed)
// public class GeneratedRecord
// {
//     public string Name { get; set; }
//     public DateTime DOB { get; set; }
//     public string PhoneNumber { get; set; }
//     public string Email { get; set; }
//     public string Address { get; set; }
//     public string City { get; set; }
//     public string State { get; set; }
//     public string ZipCode { get; set; }
//     public decimal Amount { get; set; }
//     public string Company { get; set; }
//     public string JobTitle { get; set; }
//     public string Country { get; set; }
//     public string Url { get; set; }
//     public string Color { get; set; }
// }

// // 2. The Dynamic Configuration
// // This maps a "Field Name" (string) to a Generator function.
// // This allows you to select fields dynamically without changing the class above.
// public static class FieldRegistry
// {
//     public static readonly Dictionary<string, Func<Faker, object>> Generators = new()
//     {
//         // Names
//         { "Name", f => f.Name.FullName() },
//         { "FirstName", f => f.Name.FirstName() },
//         { "LastName", f => f.Name.LastName() },
        
//         // Dates
//         { "DOB", f => f.Date.Past(60) },
//         { "BirthDate", f => f.Date.Past(18) },
//         { "FutureDate", f => f.Date.Future() },
        
//         // Contact
//         { "PhoneNumber", f => f.Phone.PhoneNumber() },
//         { "Email", f => f.Internet.Email() },
//         { "UserName", f => f.Internet.UserName() },
        
//         // Address
//         { "Address", f => f.Address.FullAddress() },
//         { "City", f => f.Address.City() },
//         { "State", f => f.Address.State() },
//         { "ZipCode", f => f.Address.ZipCode() },
//         { "Country", f => f.Address.Country() },
//         { "Latitude", f => f.Address.Latitude() },
//         { "Longitude", f => f.Address.Longitude() },
        
//         // Finance
//         { "Amount", f => f.Finance.Amount() },
//         { "AccountNumber", f => f.Finance.Account() },
//         { "CreditCardNumber", f => f.Finance.CreditCardNumber() },
//         { "Currency", f => f.Finance.Currency() },
        
//         // Company
//         { "Company", f => f.Company.CompanyName() },
        
//         // Internet
//         { "Url", f => f.Internet.Url() },
//         { "Color", f => f.Internet.Color() },
//         { "Ip", f => f.Internet.Ip() },
//         { "DomainName", f => f.Internet.DomainName() },
        
//         // Text
//         { "Sentence", f => f.Lorem.Sentence() },
//         { "Paragraph", f => f.Lorem.Paragraph() },
//         { "Word", f => f.Lorem.Word() },
        
//         // System
//         { "FileName", f => f.System.FileName() },
//         { "FilePath", f => f.System.FilePath() },
//         { "MimeType", f => f.System.MimeType() },
        
//         // Random
//         { "Guid", f => f.Random.Guid() },
//         { "Number", f => f.Random.Number() },
//         { "Boolean", f => f.Random.Bool() }
//     };

//     // Helper to get a list of all available field names
//     public static List<string> GetAvailableFields() => Generators.Keys.OrderBy(k => k).ToList();
// }