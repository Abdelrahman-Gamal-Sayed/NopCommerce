# CRM Integration Plugin (`Nop.Plugin.Misc.CrmIntegration`)

A nopCommerce 4.90 plugin that integrates the storefront with **Microsoft Dataverse (Dynamics 365 CRM)** during customer registration and exposes a **secured read-only REST API** for the nopCommerce Customer entity.

The integration is fully additive: it does **not** modify any core nopCommerce files (no changes to `CustomerController` or `RegisterValidator`). nopCommerce's out-of-the-box registration flow is preserved.

---

## 1. Feature overview

### 1.1 What the plugin does

| Capability | Description |
|------------|-------------|
| Duplicate check on registration | When a visitor submits the registration form, the plugin queries Dataverse for an existing **Contact** with the same email. If one exists, registration is blocked with a validation error. |
| Contact creation on registration | When a brand-new customer successfully registers, a Dataverse **Contact** is created with First Name, Last Name, and Email. |
| Customer REST API | Read-only endpoints that return registered nopCommerce customers as JSON, secured with an API key header. |
| Admin configuration | A configuration page in the nopCommerce admin to enter CRM credentials + API key and run a connection test. |

### 1.2 Why this design (no core changes)

nopCommerce resolves a **single** `IValidator<RegisterModel>` from DI. Adding a second `BaseNopValidator<RegisterModel>` would *replace* the core [`RegisterValidator.cs`](../src/Presentation/Nop.Web/Validators/Customer/RegisterValidator.cs) and silently drop the built-in registration rules.

To stay additive, the plugin uses two seams that nopCommerce explicitly provides for extensions:

1. An **`IAsyncActionFilter`** (`CrmRegistrationActionFilter`) registered globally through `MvcOptions`. It runs only for the `Customer/Register` POST, reads the bound `RegisterModel`, and adds a `ModelState` error if the contact already exists. The core controller then re-renders the form with that error exactly as it does for its own validation.
2. An **`IConsumer<CustomerRegisteredEvent>`** (`CrmRegistrationEventConsumer`) that fires after a successful registration, when the customer already has First/Last/Email populated, to create the Dataverse contact.

This keeps the core registration pipeline untouched and means the plugin can be installed/uninstalled cleanly.

### 1.3 End-to-end flow

```mermaid
sequenceDiagram
    participant User
    participant RegisterForm
    participant CrmActionFilter
    participant CustomerController
    participant CrmEventConsumer
    participant Dataverse
    participant CustomerApi

    User->>RegisterForm: POST register
    RegisterForm->>CrmActionFilter: OnActionExecutionAsync
    CrmActionFilter->>Dataverse: Query contact by emailaddress1
    alt Contact exists
        Dataverse-->>CrmActionFilter: Found
        CrmActionFilter-->>User: ModelState error (form re-rendered)
    else Contact not found
        CrmActionFilter-->>CustomerController: Continue
        CustomerController->>CustomerController: RegisterCustomerAsync + update profile
        CustomerController->>CrmEventConsumer: CustomerRegisteredEvent
        CrmEventConsumer->>Dataverse: Create contact (firstname, lastname, emailaddress1)
    end

    CustomerApi->>CustomerApi: Validate X-Api-Key
    CustomerApi->>CustomerApi: ICustomerService.GetAllCustomersAsync
```

---

## 2. Architecture and components

All files live under [`src/Plugins/Nop.Plugin.Misc.CrmIntegration/`](../src/Plugins/Nop.Plugin.Misc.CrmIntegration/).

| File | Responsibility |
|------|----------------|
| `Nop.Plugin.Misc.CrmIntegration.csproj` | `net9.0` plugin project. References `Microsoft.PowerPlatform.Dataverse.Client` v1.2.10, `Nop.Web`, and `Nop.Web.Framework`. `CopyLocalLockFileAssemblies=true` so NuGet dependencies are copied into the plugin output. |
| `plugin.json` | Plugin descriptor. SystemName `Misc.CrmIntegration`, group `Misc`. |
| `CrmIntegrationPlugin.cs` | `BasePlugin, IMiscPlugin`. Install/uninstall, locale resources, configuration page URL. |
| `CrmIntegrationSettings.cs` | `ISettings` with `EnvironmentUrl`, `TenantId`, `ClientId`, `ClientSecret`, `ApiKey`. Persisted in the nopCommerce settings table (DB), never in source. |
| `CrmIntegrationDefaults.cs` | Constants (system name, API key header, route names) and `BuildConnectionString(...)` helper. |
| `Services/ICrmContactService.cs` / `Services/CrmContactService.cs` | Dataverse access via `ServiceClient`: `IsConfigured`, `ContactExistsByEmailAsync`, `CreateContactAsync`, `TestConnectionAsync`. |
| `Filters/CrmRegistrationActionFilter.cs` | Global action filter; duplicate-contact check on `Customer/Register` POST. |
| `Filters/ApiKeyAuthorizationFilter.cs` | Validates the `X-Api-Key` header for the REST API; returns 401 when missing/invalid. |
| `Infrastructure/CrmRegistrationEventConsumer.cs` | `IConsumer<CustomerRegisteredEvent>`; creates the Dataverse contact after registration; logs failures without breaking registration. |
| `Infrastructure/PluginNopStartup.cs` | DI registration (`ICrmContactService`, filters) and global filter wiring via `MvcOptions`. |
| `Infrastructure/RouteProvider.cs` | Maps the admin configure route and the two API routes. |
| `Controllers/CrmIntegrationAdminController.cs` | Admin Save + Test connection actions. |
| `Controllers/CustomerApiController.cs` | Read-only REST API for customers. |
| `Models/ConfigurationModel.cs` | Admin form model. |
| `Models/CustomerApiModel.cs` | Customer DTO returned by the API. |
| `Views/Configure.cshtml` + `Views/_ViewImports.cshtml` | Admin configuration UI. |

### 2.1 Dataverse connectivity

`CrmContactService` builds a client-secret connection string and opens a `ServiceClient` per operation (disposed via `using`):

```text
AuthType=ClientSecret;Url=https://<org>.crm4.dynamics.com;ClientId=<client-id>;ClientSecret=<secret>;TenantId=<tenant-id>
```

- `ContactExistsByEmailAsync` runs a `QueryExpression` on the `contact` table filtering `emailaddress1` equal to the submitted email (top 1).
- `CreateContactAsync` creates a `contact` entity with `firstname`, `lastname`, `emailaddress1`.
- `TestConnectionAsync` returns the `ServiceClient.IsReady` state (plus `LastError` on failure) for the admin Test connection button.

---

## 3. Build and run

Prerequisites: .NET 9 SDK, SQL Server, and a configured nopCommerce instance.

```bash
# from the repository root
dotnet build src/NopCommerce.sln -c Release
```

Run the storefront:

```bash
dotnet run --project src/Presentation/Nop.Web --configuration Release
```

On first run, complete the nopCommerce installation wizard (SQL Server connection + admin user). The plugin is compiled into `src/Presentation/Nop.Web/Plugins/Misc.CrmIntegration`.

> If a `dotnet build` reports a file-lock / `UnauthorizedAccessException` on a plugin `obj` folder, stop any running `dotnet` processes (or delete that plugin's `obj` directory) and rebuild.

---

## 4. Enable and configure the plugin

1. Sign in to the admin area.
2. Go to **Configuration -> Local plugins**, find **CRM Integration**, and click **Install**.
3. Click **Configure** and fill in:

| Field | Description |
|-------|-------------|
| Environment URL | Dataverse environment URL, e.g. `https://<org>.crm4.dynamics.com` |
| Tenant ID | Azure AD tenant (directory) ID |
| Client ID | Application (client) ID of the app registration |
| Client Secret | Client secret value of the app registration |
| API Key | Any strong secret string; required in the `X-Api-Key` header for the REST API |

4. Click **Save**, then **Test connection** to verify Dataverse connectivity.

> Secrets are stored in the nopCommerce settings table (database) via `ISettingService`. Do not commit them to source control. Share the client secret with reviewers privately.

---

## 5. Reproducing the CRM environment

To recreate the Dynamics 365 / Dataverse side from scratch:

1. **Create a Dynamics 365 trial** with **Customer Engagement** apps (Sales or Customer Service) so the **Contact** entity is available. Note the **environment URL** (e.g. `https://<org>.crm4.dynamics.com`).
2. **Register an application** in Microsoft Entra ID (Azure AD):
   - Record the **Application (client) ID** and **Directory (tenant) ID**.
   - Create a **client secret** and record its value.
   - Under **API permissions**, add **Dynamics CRM -> `user_impersonation`** (delegated) and grant consent.
3. **Create an Application user** in Power Platform so the app registration can call Dataverse:
   - In the Power Platform admin center, open the environment -> **Settings -> Users + permissions -> Application users -> New app user**.
   - Add the app registration (by Client ID) and assign a **security role** (e.g. System Administrator for a dev/trial environment).
   - This step requires your account to have sufficient privileges (System Administrator or Environment Admin). Without an Application user, Dataverse calls return 401/403 even though the plugin is configured correctly.
4. Optionally create a test **Contact** (e.g. `testemail@gmail.com`) to exercise the duplicate-check path.

---

## 6. REST API usage

Both endpoints require the `X-Api-Key` header to match the configured API key; otherwise they return `401 Unauthorized`.

### List registered customers (paged)

```http
GET /api/customers?page=0&pageSize=20
X-Api-Key: <your-api-key>
```

### Get a single customer by id

```http
GET /api/customers/{id}
X-Api-Key: <your-api-key>
```

Example response item (`CustomerApiModel`):

```json
{
  "id": 3,
  "email": "jane@example.com",
  "firstName": "Jane",
  "lastName": "Doe",
  "active": true,
  "createdOnUtc": "2026-06-08T12:00:00Z"
}
```

`GET /api/customers/{id}` returns `404 Not Found` for an unknown or deleted customer.

---

## 7. Manual test scenarios

| # | Action | Expected result |
|---|--------|-----------------|
| 1 | Install + enable the plugin in **Local plugins** | Plugin shows as installed |
| 2 | Configure CRM settings + API key, click **Test connection** | Success notification |
| 3 | Register using an email that already exists as a CRM Contact | Registration blocked with "A contact with this email address already exists in CRM." |
| 4 | Register using a new email | nopCommerce customer created **and** a new Dataverse Contact created |
| 5 | `GET /api/customers` with a valid `X-Api-Key` | `200 OK` with a JSON list of registered customers |
| 6 | `GET /api/customers` without / with a wrong `X-Api-Key` | `401 Unauthorized` |

---

## 8. Notes and limitations

- The duplicate check and contact creation are skipped when the plugin is not installed or not fully configured, so the storefront keeps working without CRM credentials.
- Contact creation failures are logged (nopCommerce log) and do not break the customer's registration.
- The REST API is intentionally read-only for the Customer table.
- End-to-end CRM calls require the Application user (section 5, step 3) to be in place in the target environment.
