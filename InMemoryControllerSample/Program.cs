using System;
using System.IO;
using IDScanNet.IDParserNet.Sdk;
using IDScanNet.Licensing.AppServices.Controllers;

internal class Program
{
    static void Main(string[] args)
    {
        // Example with licensing by serial number
        InMemoryWithSerialExample.Run();

        // Example with licensing by License file
        InMemoryWithLicenseFileExample.Run();

    }
}
