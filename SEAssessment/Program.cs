using System;
using System.Net.Http;

// Base URL from assessment mail
string baseUrl = "https://ca-seassessment-api-dev.happywater-190f264d.northcentralus.azurecontainerapps.io";

// Create HttpClient
HttpClient client = new HttpClient();

try
{
    Console.WriteLine("Calling health endpoint...\n");

    // Call public health endpoint
    HttpResponseMessage response =
        await client.GetAsync(baseUrl + "/api/v1/health");

    // Print status code
    Console.WriteLine($"Status Code: {response.StatusCode}\n");

    // Read response body
    string result = await response.Content.ReadAsStringAsync();

    // Print response
    Console.WriteLine("Response Body:");
    Console.WriteLine(result);

    string projectPath = Directory.GetParent(
    AppDomain.CurrentDomain.BaseDirectory)
    .Parent
    .Parent
    .Parent
    .FullName;

    string logFolder = Path.Combine(projectPath, "logs");

    Directory.CreateDirectory(logFolder);

    string logFile = Path.Combine(logFolder, "health-response.txt");

    File.WriteAllText(
        logFile,
        $"Status Code: {response.StatusCode}\n\n{result}");

    Console.WriteLine($"\nSaved to: {logFile}");
    //Console.WriteLine("\nHealth response saved to logs/health-response.txt");
}
catch (Exception ex)
{
    Console.WriteLine("Error:");
    Console.WriteLine(ex.Message);
}
