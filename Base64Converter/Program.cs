// Create a random Guid
using System;

Guid original = Guid.NewGuid();
Console.WriteLine($"Original GUID: {original}");

byte[] bytes = original.ToByteArray();
string base64 = Convert.ToBase64String(bytes);

// Replace +/ with -_ and trim '=' padding
base64 = base64.Replace('+', '-')
             .Replace('/', '_')
             .TrimEnd('=');

Console.WriteLine($"Base64Url string: {base64}");

// Try parsing back
if (Base64Converter.TryParseBase64UrlGuid(base64.AsSpan(), out Guid parsed))
{
    Console.WriteLine($"Parsed GUID:   {parsed}");
    Console.WriteLine($"Match: {parsed == original}");
}
else
{
    Console.WriteLine("Failed to parse Base64Url string into GUID.");
}
