using BE_DotNet8.Entities.Enums;
using BE_DotNet8.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BE_DotNet8.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> passwordHasher)
        {
            // 1. Seed Users
            if (!await db.Users.AnyAsync())
            {
                var admin = new User
                {
                    Email = "admin@demo.com",
                    FullName = "Demo Admin",
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow
                };
                admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

                var user = new User
                {
                    Email = "user@demo.com",
                    FullName = "Demo User",
                    Role = UserRole.User,
                    CreatedAt = DateTime.UtcNow
                };
                user.PasswordHash = passwordHasher.HashPassword(user, "User@123");

                db.Users.AddRange(admin, user);
                await db.SaveChangesAsync();
            }

            // 2. Seed Knowledge Base Articles (10 bài IT Helpdesk mẫu)
            if (!await db.KnowledgeArticles.AnyAsync())
            {
                var now = DateTime.UtcNow;
                var articles = new List<KnowledgeArticle>
            {
                new()
                {
                    Title = "Resetting Your Company Password",
                    Content = "Go to https://sso.company.local and click 'Forgot Password'. Enter your company email to receive a reset link valid for 15 minutes. If you are locked out after 5 failed attempts, wait 15 minutes or contact IT Helpdesk.",
                    Tags = "password,login,sso,account",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Setting Up Multi-Factor Authentication (MFA)",
                    Content = "All employees must enable MFA using Microsoft Authenticator or Google Authenticator. Open Account Security Settings, scan the QR code, and save your backup recovery codes in a secure password manager.",
                    Tags = "mfa,2fa,security,authenticator",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Connecting to the Corporate VPN",
                    Content = "Download WireGuard or Cisco AnyConnect from the Internal Software Portal. Select the nearest gateway (APAC-SG or EU-DE), sign in with your SSO credentials, and approve the MFA push notification.",
                    Tags = "vpn,remote,network,wifi",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Requesting GitHub Repository Access",
                    Content = "Submit an access request in the IT Portal specifying the repository name, permission level (Read/Write), and your team lead's approval. Access is normally granted within 4 business hours.",
                    Tags = "github,git,access,repository",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Software License Requests",
                    Content = "Standard tools (VS Code, Postman, Docker Desktop) are pre-approved. Paid licenses (JetBrains, Figma, Adobe Creative Cloud) require manager approval through the IT Procurement form.",
                    Tags = "license,software,tools,approval",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Guest Wi-Fi Access for Visitors",
                    Content = "Visitors can connect to the 'Company-Guest' network. A host employee must generate a 24-hour voucher code in the Reception Portal. Guest Wi-Fi does not allow access to internal servers.",
                    Tags = "wifi,guest,network,office",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Laptop Replacement & Hardware Issues",
                    Content = "Laptops are eligible for scheduled replacement every 3 years. For urgent hardware failures (battery, keyboard, screen), open a ticket with asset tag number to receive a loaner laptop.",
                    Tags = "laptop,hardware,replacement,ticket",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Expense Reimbursement Policy",
                    Content = "Submit work-related receipts within 30 days via the Finance Portal. Expenses under $100 require receipt attachment; expenses over $100 require prior manager approval. Reimbursements are paid with the next payroll cycle.",
                    Tags = "expense,reimbursement,finance,receipt",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Remote Work & Hybrid Schedule",
                    Content = "Employees may work remotely up to 2 days per week after completing onboarding. Core collaboration hours are 10:00 AM to 4:00 PM local time. Update your status in Slack when working remotely.",
                    Tags = "remote,hybrid,policy,slack",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                },
                new()
                {
                    Title = "Reporting a Phishing Email",
                    Content = "Do not click any links or download attachments. Use the 'Report Phishing' button in Outlook/Gmail to forward the email automatically to the Security team and delete it from your inbox.",
                    Tags = "phishing,security,email,spam",
                    IsActive = true, CreatedAt = now, UpdatedAt = now
                }
            };

                db.KnowledgeArticles.AddRange(articles);
                await db.SaveChangesAsync();
            }

            // 3. Seed Sample Questions (để mở Review Queue lên là có data test ngay)
            if (!await db.Questions.AnyAsync())
            {
                var admin = await db.Users.FirstAsync(u => u.Email == "admin@demo.com");
                var user = await db.Users.FirstAsync(u => u.Email == "user@demo.com");

                var vpnArticle = await db.KnowledgeArticles.FirstAsync(a => a.Title.Contains("VPN"));
                var mfaArticle = await db.KnowledgeArticles.FirstAsync(a => a.Title.Contains("MFA"));
                var gitArticle = await db.KnowledgeArticles.FirstAsync(a => a.Title.Contains("GitHub"));

                var now = DateTime.UtcNow;

                var q1 = new Question
                {
                    Title = "How do I connect to VPN when working from home?",
                    Body = "I just got my new laptop and need to access internal staging servers from home.",
                    Status = QuestionConstants.Suggested,
                    AskedById = user.Id,
                    CreatedAt = now.AddHours(-3),
                    AiSuggestions =
                    [
                        new AiSuggestion
                    {
                        SuggestedAnswer = "Download WireGuard or Cisco AnyConnect from the Internal Software Portal, pick the nearest gateway (APAC-SG or EU-DE), sign in with your SSO account, and approve the MFA notification.",
                        Confidence = 0.91m,
                        SourceArticleIdsJson = JsonSerializer.Serialize(new[] { vpnArticle.Id, mfaArticle.Id }),
                        Reasoning = "Directly answered by the VPN setup and MFA articles.",
                        ModelUsed = "seed-sample",
                        Decision = SuggestionDecisions.Pending,
                        CreatedAt = now.AddHours(-3)
                    }
                    ]
                };

                var q2 = new Question
                {
                    Title = "How can I get write access to a GitHub repo?",
                    Body = "I joined the billing team today and need write access to the billing-api repository.",
                    Status = QuestionConstants.Approved,
                    FinalAnswer = "Submit an access request in the IT Portal with the repository name, Write permission level, and your team lead's approval. Access is usually granted within 4 business hours.",
                    AskedById = user.Id,
                    ReviewedById = admin.Id,
                    CreatedAt = now.AddDays(-1),
                    ReviewedAt = now.AddHours(-20),
                    AiSuggestions =
                    [
                        new AiSuggestion
                    {
                        SuggestedAnswer = "Submit an access request in the IT Portal with the repository name, Write permission level, and your team lead's approval. Access is usually granted within 4 business hours.",
                        Confidence = 0.95m,
                        SourceArticleIdsJson = JsonSerializer.Serialize(new[] { gitArticle.Id }),
                        Reasoning = "Exact match with the GitHub Repository Access KB article.",
                        ModelUsed = "seed-sample",
                        Decision = SuggestionDecisions.Approved,
                        CreatedAt = now.AddDays(-1)
                    }
                    ]
                };

                var q3 = new Question
                {
                    Title = "Can I bring my dog to the office on Fridays?",
                    Body = "Wondering if there is a pet-friendly office policy.",
                    Status = QuestionConstants.NeedsManualReview,
                    AskedById = user.Id,
                    CreatedAt = now.AddMinutes(-45)
                };

                db.Questions.AddRange(q1, q2, q3);
                await db.SaveChangesAsync();
            }
        }
    }
}
