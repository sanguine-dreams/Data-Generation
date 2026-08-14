using Bogus;
using OfficeOpenXml;
using System.Collections.Generic;

// Data generator logic
public static class FieldRegistry
{
    // This list is the "Source of Truth"
    public static List<FieldGroup> GetAvailableGroups()
    {
        return new List<FieldGroup>
        {
            new FieldGroup
            {
                Category = "Names",
                Type = "Names",
                Fields = new List<string> { "Full Name", "First Name", "Last Name", "Prefix", "Suffix" }
            },
            new FieldGroup
            {
                Category = "Dates",
                Type = "Dates",
                Fields = new List<string> { "Date of Birth", "Future Date", "Recent Date" }
            },
            new FieldGroup
            {
                Category = "Contact",
                Type = "Contact",
                Fields = new List<string> { "Email", "Phone Number", "Username", "Password" }
            },
            new FieldGroup
            {
                Category = "Addresses",
                Type = "Addresses",
                Fields = new List<string> { "Full Address", "City", "State", "Zip Code", "Country" }
            },
            new FieldGroup
            {
                Category = "Finance",
                Type = "Finance",
                Fields = new List<string> { "Amount", "Account Number", "Credit Card Number", "Currency" }
            },
            new FieldGroup
            {
                Category = "Companies",
                Type = "Companies",
                Fields = new List<string> { "Company Name", "Job Title", "Department" }
            },
            new FieldGroup
            {
                Category = "Internet",
                Type = "Internet",
                Fields = new List<string> { "URL", "IP Address", "Color", "Domain Name" }
            }
        };
    }

    // Helper method for the actual generation endpoint
    public static List<Dictionary<string, object>> GenerateData(List<FieldSelection> selectedFields, int count)
    {
        var faker = new Faker();
        var results = new List<Dictionary<string, object>>();

        for (int i = 0; i < count; i++)
        {
            var record = new Dictionary<string, object>();
            foreach (var field in selectedFields)
            {
                var key = string.IsNullOrWhiteSpace(field.ColumnName) ? field.Field : field.ColumnName;
                record[key] = field.Type switch
                {
                    "Names" => faker.Name.FullName(),
                    "Dates" => faker.Date.Past(60),
                    "Contact" => faker.Internet.Email(),
                    "Addresses" => faker.Address.FullAddress(),
                    "Finance" => faker.Finance.Amount(),
                    "Companies" => faker.Company.CompanyName(),
                    "Internet" => faker.Internet.Url(),
                    _ => faker.Lorem.Word()
                };
            }
            results.Add(record);
        }
        return results;
    }

    public static byte[] GenerateExcelFile(List<FieldSelection> selectedFields, int count)
    {
        var faker = new Faker();
        var results = new List<Dictionary<string, object>>();

        // 1. Generate Data
        for (int i = 0; i < count; i++)
        {
            var record = new Dictionary<string, object>();
            foreach (var field in selectedFields)
            {
                var key = string.IsNullOrWhiteSpace(field.ColumnName) ? field.Field : field.ColumnName;
                record[key] = field.Type switch
                {
                    "Names" => faker.Name.FullName(),
                    "Dates" => faker.Date.Past(60),
                    "Contact" => faker.Internet.Email(),
                    "Addresses" => faker.Address.FullAddress(),
                    "Finance" => faker.Finance.Amount(),
                    "Companies" => faker.Company.CompanyName(),
                    "Internet" => faker.Internet.Url(),
                    _ => faker.Lorem.Word()
                };
            }
            results.Add(record);
        }

        // 2. Create Excel Package
        ExcelPackage.License.SetNonCommercialPersonal("Sanguine");

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Generated Data");

        // 3. Add Headers
        if (results.Count > 0)
        {
            var headers = results[0].Keys.ToArray();
            for (int col = 0; col < headers.Length; col++)
            {
                worksheet.Cells[1, col + 1].Value = headers[col];
            }

            // 4. Add Data
            for (int row = 0; row < results.Count; row++)
            {
                var record = results[row];
                for (int col = 0; col < headers.Length; col++)
                {
                    var value = record[headers[col]];
                    int excelRow = row + 2;
                    int excelCol = col + 1;

                    // Handle Date formatting
                    if (value is DateTime dt)
                    {
                        worksheet.Cells[excelRow, excelCol].Value = dt;
                        worksheet.Column(excelCol).Style.Numberformat.Format = "yyyy-MM-dd";
                    }
                    // Handle Decimal formatting
                    else if (value is decimal d)
                    {
                        worksheet.Cells[excelRow, excelCol].Value = d;
                        worksheet.Column(excelCol).Style.Numberformat.Format = "#,##0.00";
                    }
                    else
                    {
                        worksheet.Cells[excelRow, excelCol].Value = value?.ToString();
                    }
                }
            }

            // 5. Auto-Fit Columns
            worksheet.Cells[1, 1, results.Count + 1, headers.Length].AutoFitColumns();

            // 6. Style Headers
            var headerRange = worksheet.Cells[1, 1, 1, headers.Length];
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
        }

        // 7. Save to Byte Array
        using var ms = new MemoryStream();
        package.SaveAs(ms);
        return ms.ToArray(); // Return the raw bytes
    }
}
