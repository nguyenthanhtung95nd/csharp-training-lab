/*
 * ============================================================================
 * Exercise 040 - Process Web Request
 *
 * Description
 * ----------------------------------------------------------------------------
 * Call a web request that may throw HttpRequestException and return a
 * user-friendly message depending on the HTTP status code.
 *
 * Rules
 * ----------------------------------------------------------------------------
 * - Throw ArgumentException if url is null or empty.
 * - Call SimulateRequest() inside a try-catch.
 * - If no exception occurs, return the response.
 * - If HttpRequestException.StatusCode is:
 *      404 -> "404: The requested resource was not found."
 *      500 -> "500: An internal server error occurred."
 *      Other -> "An unexpected HTTP error occurred."
 *
 * Examples
 * ----------------------------------------------------------------------------
 *
 * "https://example.com"
 * => "Success"
 *
 * "notfound"
 * => "404: The requested resource was not found."
 *
 * "servererror"
 * => "500: An internal server error occurred."
 * ============================================================================
 */

using System;
using System.Net;
using System.Net.Http;

public static class ProcessWebRequest
{
    public static string Process(string url)
    {
        if (string.IsNullOrEmpty(url))
            throw new ArgumentException(
                "URL cannot be null or empty.",
                nameof(url));

        // TODO:
        // Call SimulateRequest() inside try-catch.
        throw new NotImplementedException();
    }

    private static string SimulateRequest(string url)
    {
        if (url.Contains("notfound"))
        {
            throw new HttpRequestException(
                "Resource not found.",
                null,
                HttpStatusCode.NotFound);
        }

        if (url.Contains("servererror"))
        {
            throw new HttpRequestException(
                "Server error.",
                null,
                HttpStatusCode.InternalServerError);
        }

        if (url.Contains("forbidden"))
        {
            throw new HttpRequestException(
                "Forbidden.",
                null,
                HttpStatusCode.Forbidden);
        }

        return "Success";
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Exercise 040");
    }
}