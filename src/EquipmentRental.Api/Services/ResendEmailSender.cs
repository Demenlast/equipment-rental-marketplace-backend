
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EquipmentRental.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace EquipmentRental.Api.Services;

public class ResendEmailSender : IEmailSender<ApplicationUser>
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ResendEmailSender> _logger;

    public ResendEmailSender(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<ResendEmailSender> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public Task SendConfirmationLinkAsync(
        ApplicationUser user,
        string email,
        string confirmationLink)
    {
        return SendEmailAsync(
            email,
            "Confirm your email - Equipment Rental",
            $"""
            <h2>Welcome to Equipment Rental Marketplace!</h2>
            <p>Thank you for creating an account.</p>
            <p>Please confirm your email address:</p>
            <p>
                <a href="{confirmationLink}"
                   style="background:#2563eb;color:white;
                          padding:12px 24px;border-radius:8px;
                          text-decoration:none;">
                    Confirm email
                </a>
            </p>
            <p>If you did not create an account,
               you can ignore this email.</p>
            """);
    }

    public Task SendPasswordResetLinkAsync(
        ApplicationUser user,
        string email,
        string resetLink)
    {
        return SendEmailAsync(
            email,
            "Reset your password - Equipment Rental",
            $"""
            <h2>Password recovery</h2>
            <p>Click the link below to reset your password:</p>
            <p><a href="{resetLink}">Reset password</a></p>
            <p>If you did not request a password reset,
               you can ignore this email.</p>
            """);
    }

    public Task SendPasswordResetCodeAsync(
        ApplicationUser user,
        string email,
        string resetCode)
    {
        return SendEmailAsync(
            email,
            "Password reset code - Equipment Rental",
            $"""
            <h2>Password recovery</h2>
            <p>Use the following code to reset your password:</p>
            <p style="background:#f1f5f9;padding:16px;
                      font-family:monospace;overflow-wrap:anywhere;">
                {WebUtility.HtmlEncode(resetCode)}
            </p>
            <p>Do not share this code with anyone.</p>
            """);
    }

    private async Task SendEmailAsync(
        string email,
        string subject,
        string html)
    {
        var apiKey = _configuration["Resend:ApiKey"]?.Trim();
        var fromEmail = _configuration["Resend:FromEmail"]?.Trim();

        if (string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException(
                "Email service configuration is missing.");
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.resend.com/emails");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        request.Content = JsonContent.Create(new
        {
            from = $"Equipment Rental <{fromEmail}>",
            to = new[] { email },
            subject,
            html
        });

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(
                "Email delivery failed. Resend status: {StatusCode}",
                response.StatusCode);

            throw new InvalidOperationException(
                "Failed to send email.");
        }

        _logger.LogInformation(
            "Email successfully accepted by Resend.");
    }
}
