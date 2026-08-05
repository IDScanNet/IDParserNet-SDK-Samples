using IDScanNet.IDParserNet.Sdk;
using IDScanNet.Licensing.AppServices.Controllers;
using System;
using System.IO;
using System.Threading.Tasks;

internal class Program
{
    static async Task Main(string[] args)
    {
        // Step 1: Initialize the persistent license controller.
        // This controller stores and manages the license state across application runs,
        // ensuring license persistence even after program restart.
        var controller = new PersistentLicenseController();

        // NOTE: In case you are already have a license added to local storage you don't need to run commented code below.
        // 
        // The code below you need run only once to add license by : serial number (1) or license file (2)

        // 1. Adding license by serial number
        // await controller.AddAsync("YOUR_SERIAL_NUMBER");

        // 2. Adding license by license file
        //byte[] licenseFile = File.ReadAllBytes(@"license.json");
        //await controller.AddAsync(licenseFile);

        // Step 2: Create an IDParserReader instance and associate it with the license controller.
        // The reader will use the license managed by the controller for all parsing operations.
        IDParserReader reader = new IDParserReader(controller);

        // Step 3: Wait for the licensing service to validate and apply the license.
        // This method blocks execution until the license status is determined by the system.
        LicenseResult licensingResult = reader.WaitForLicenseResult();

        // Step 4: Validate the licensing status.
        // Proceed only if the license is active (fully licensed) or in the grace period.
        // Exit the application immediately if licensing fails to prevent unauthorized use.
        if (licensingResult != LicenseResult.Licensed && licensingResult != LicenseResult.Licensed_GracePeriod)
        {
            Console.WriteLine($"Licensing failed with status: {licensingResult}");
            return;
        }

        // Optional: Output the parser version to the console for debugging or verification purposes.
        // Helps confirm which version of the parsing engine is currently in use.
        Console.WriteLine($"Parser version: {reader.Version}");

        // Step 5: Load the track string data from a sample file.
        // The file contains raw data that needs to be parsed into structured information.
        var trackStringData = File.ReadAllText(@"SampleTrackString.txt");

        // Step 6: Parse the loaded track string using the IDParserReader.
        // Returns a ParseResult object containing extracted fields or null if parsing fails.
        var result = reader.Parse(trackStringData);

        // Step 7: Process the parsing result if it's not null (i.e., parsing was attempted and completed).
        if (result != null)
        {
            // Output the overall parsing status (e.g., Success, Warning, Error) to the console.
            Console.WriteLine($"Parsing status: {result.Status}");

            // Step 8: Check if any fields were successfully extracted during the parsing process.
            // If parsed fields exist, output each field's value to the console.
            if (result.ParsedFields != null)
            {
                // Display individual parsed personal data fields
                Console.WriteLine($"FirstName: {result.ParsedFields.FirstName}");
                Console.WriteLine($"MiddleName: {result.ParsedFields.MiddleName}");
                Console.WriteLine($"LastName: {result.ParsedFields.LastName}");
                Console.WriteLine($"Birthdate: {result.ParsedFields.Birthdate}");
                Console.WriteLine($"Address1: {result.ParsedFields.Address1}");
                Console.WriteLine($"Address2: {result.ParsedFields.Address2}");
            }
        }

        // Step 9: Properly dispose of the reader instance to release any unmanaged resources.
        // Ensures clean resource cleanup and prevents potential memory leaks.
        reader.Dispose();

        return;
    }

}