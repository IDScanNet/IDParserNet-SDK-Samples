using IDScanNet.IDParserNet.Sdk;
using IDScanNet.Licensing.AppServices.Controllers;
using System;
using System.IO;

public static class InMemoryWithSerialExample
{
    public static void Run()
    {
        // TODO: Replace with a valid serial number for your license
        string serialNumber = "YOUR_SERIAL_NUMBER";

        // Step 1: Create a license controller instance using a serial number.
        // This controller manages license validation and activation.
        var controller = new InMemoryLicenseController(serialNumber);

        // Step 2: Initialize the IDParserReader with the license controller.
        // The reader will use the provided license for all parsing operations.
        IDParserReader reader = new IDParserReader(controller);

        // Step 3: Wait for the licensing service to validate and apply the license.
        // This call blocks until the license status is determined.
        LicenseResult licensingResult = reader.WaitForLicenseResult();

        // Check if the license is valid (fully licensed or in grace period).
        if (licensingResult != LicenseResult.Licensed && licensingResult != LicenseResult.Licensed_GracePeriod)
        {
            Console.WriteLine($"Licensing failed with status: {licensingResult}");
            return;
        }

        // Optional: Output the version of the ID parser for debugging or verification purposes
        Console.WriteLine($"Parser version: {reader.Version}");

        // Load the track string data from a sample file.
        // This data will be parsed to extract structured information.
        var trackStringData = File.ReadAllText(@"SampleTrackString.txt");

        // Parse the track string using the initialized reader.
        // Returns a result object containing parsed fields or null if parsing fails.
        var result = reader.Parse(trackStringData);

        // Proceed only if parsing was successful and a result object was returned
        if (result != null)
        {
            // Output the overall parsing status (e.g., success, warning, error)
            Console.WriteLine($"Parsing status: {result.Status}");

            // Check if any fields were successfully extracted during parsing
            if (result.ParsedFields != null)
            {
                // Output individual parsed fields to the console
                Console.WriteLine($"FirstName: {result.ParsedFields.FirstName}");
                Console.WriteLine($"MiddleName: {result.ParsedFields.MiddleName}");
                Console.WriteLine($"LastName: {result.ParsedFields.LastName}");
                Console.WriteLine($"Birthdate: {result.ParsedFields.Birthdate}");
                Console.WriteLine($"Address1: {result.ParsedFields.Address1}");
                Console.WriteLine($"Address2: {result.ParsedFields.Address2}");
            }
        }

        // Properly dispose of the reader to release any unmanaged resources it holds
        reader.Dispose();

        return;
    }
}