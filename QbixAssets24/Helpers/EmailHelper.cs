using System.Text;
using System.Text.Json;

// ============================================================
// EmailHelper — Brevo Email Common Function
// ============================================================
// PURPOSE:
//   A single reusable function to send emails via Brevo (3rd party email service).
//   Call SendEmailAsync() from any controller or any place in the project
//   wherever an email notification is needed.
//
// SETUP (already done):
//   1. Brevo API key, sender email, and template ID are stored in appsettings.json
//      under the "Brevo" section — no hardcoding needed in controllers.
//   2. EmailHelper is registered in Program.cs as a scoped service.
//   3. HttpClient is registered via AddHttpClient() in Program.cs.
//
// HOW TO USE IN A CONTROLLER:
//   Step 1 — Inject EmailHelper in the controller constructor:
//
//       private readonly EmailHelper _emailHelper;
//
//       public YourController(Qbix24Context context, EmailHelper emailHelper) : base(context)
//       {
//           _emailHelper = emailHelper;
//       }
//
//   Step 2 — Call SendEmailAsync() wherever you need to send an email:
//
//       await _emailHelper.SendEmailAsync(
//           toEmail:    "recipient@example.com",   // who receives the email
//           toName:     "John",                    // recipient display name
//           entityType: "DepreciationHeader",      // module name → {{ params.entity_type }}
//           entityId:   id.ToString(),             // record ID  → {{ params.entity_id }}
//           fromStatus: "Pending",                 // old status → {{ params.from_status }}
//           toStatus:   "Approved",                // new status → {{ params.to_status }}
//           actorName:  "Vikas"                    // who acted  → {{ params.actor_name }}
//       );
//
//   Email subject renders as:
//       "Update: DepreciationHeader #1 is Approved"
//   Preview text renders as:
//       "Action by Vikas — Chipin Corp: Moved from Pending to Approved"
//
// WHEN TO CALL:
//   - After a record is created        → call after SaveChangesAsync()
//   - After a status changes on update → call only when old status != new status
//   - After a transaction commits      → call after CommitAsync()
//
// HOW TO ENABLE EMAIL FOR A SPECIFIC CONTROLLER ONLY (FLAG APPROACH):
//   By default, no controller sends email unless explicitly opted in.
//   To enable email on GetAll() for a specific controller, override
//   these 4 properties in that controller — do NOT touch CrudController
//   or any other controller:
//
//       protected override bool SendEmailOnGetAll => true;
//       protected override string GetAllEmailRecipient => "someone@example.com";
//       protected override string GetAllEmailRecipientName => "Name";
//       protected override string GetAllEntityType => "YourEntityName";
//
//   All other controllers default to SendEmailOnGetAll = false,
//   so they will never send an email from GetAll().
//
//   The same flag pattern can be extended for other actions too —
//   e.g. SendEmailOnCreate, SendEmailOnUpdate — just add the virtual
//   property in CrudController and override it where needed.
//
// TO ADD A NEW TEMPLATE IN FUTURE:
//   - Create a new template in Brevo dashboard (Email → Templates)
//   - Add its numeric ID in appsettings.json under "Brevo:TemplateId"
//   - Or add a new method here with a different templateId parameter
//     if multiple templates are needed for different scenarios.
// ============================================================

namespace QbixAssets24.Helpers;

public class EmailHelper
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _senderEmail;
    private readonly string _senderName;
    private readonly long _templateId;

    private const string BrevoApiUrl = "https://api.brevo.com/v3/smtp/email";

    public EmailHelper(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _apiKey = config["Brevo:ApiKey"]!;
        _senderEmail = config["Brevo:SenderEmail"]!;
        _senderName = config["Brevo:SenderName"]!;
        _templateId = config.GetValue<long>("Brevo:TemplateId");
    }

    public async Task SendEmailAsync(
        string toEmail,
        string toName,
        string entityType,
        string entityId,
        string fromStatus,
        string toStatus,
        string actorName)
    {
        var payload = new
        {
            sender = new { email = _senderEmail, name = _senderName },
            to = new[] { new { email = toEmail, name = toName } },
            templateId = _templateId,
            @params = new
            {
                entity_type = entityType,   // e.g. "DepreciationHeader", "AssetSale"
                entity_id = entityId,       // e.g. "1", "42"
                from_status = fromStatus,   // previous status e.g. "Pending"
                to_status = toStatus,       // new status e.g. "Approved"
                actor_name = actorName      // who performed the action e.g. "Vikas"
            }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("api-key", _apiKey);

        var response = await _httpClient.PostAsync(BrevoApiUrl, content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Brevo email failed: {response.StatusCode} — {error}");
        }
    }
}
