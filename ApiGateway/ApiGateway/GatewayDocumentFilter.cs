using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Any;
using Swashbuckle.AspNetCore.SwaggerGen;

public class GatewayDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var docName = context.DocumentName;

        if (docName == "auth")
        {
            AddRoute(swaggerDoc, "/gateway/auth/register", OperationType.Post, "Auth", "Register a new user (roleId: 1=Admin, 2=User)", false,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["userName"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("john1234"),
                            Description = "Must start with 4 letters, 4-20 characters total."
                        },
                        ["email"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("john@example.com"),
                            Description = "Valid email format required."
                        },
                        ["password"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("Pass@1234"),
                            Description = "Min 8 chars, must include uppercase, lowercase, number and special character."
                        },
                        ["confirmPassword"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("Pass@1234"),
                            Description = "Must match password."
                        },
                        ["phone"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("9876543210"),
                            Description = "10 digits, must start with 6, 7, 8 or 9."
                        },
                        ["roleId"] = new()
                        {
                            Type = "integer",
                            Example = new OpenApiInteger(2),
                            Description = "1 = Admin, 2 = User. Any other value is invalid.",
                            Enum = new List<IOpenApiAny> { new OpenApiInteger(1), new OpenApiInteger(2) }
                        }
                    },
                    Required = new HashSet<string> { "userName", "email", "password", "confirmPassword", "phone", "roleId" }
                });

            AddRoute(swaggerDoc, "/gateway/auth/login", OperationType.Post, "Auth", "Login and get JWT token", false,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["userNameOrEmail"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("john1234"),
                            Description = "Enter your username or email."
                        },
                        ["password"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("Pass@1234"),
                            Description = "Your account password."
                        }
                    },
                    Required = new HashSet<string> { "userNameOrEmail", "password" }
                });

            AddRoute(swaggerDoc, "/gateway/auth/change-password", OperationType.Post, "Auth", "Change password (requires JWT)", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["currentPassword"] = new() { Type = "string", Example = new OpenApiString("OldPass@1234"), Description = "Your current password." },
                        ["newPassword"] = new() { Type = "string", Example = new OpenApiString("NewPass@5678"), Description = "Min 8 chars, uppercase, lowercase, number, special char." },
                        ["confirmNewPassword"] = new() { Type = "string", Example = new OpenApiString("NewPass@5678"), Description = "Must match new password." }
                    },
                    Required = new HashSet<string> { "currentPassword", "newPassword", "confirmNewPassword" }
                });

            AddRoute(swaggerDoc, "/gateway/auth/forgot-password", OperationType.Post, "Auth", "Send password reset token to email", false,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["email"] = new() { Type = "string", Example = new OpenApiString("john@example.com"), Description = "Registered email address." }
                    },
                    Required = new HashSet<string> { "email" }
                });

            AddRoute(swaggerDoc, "/gateway/auth/reset-password", OperationType.Post, "Auth", "Reset password using token from email", false,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["email"] = new() { Type = "string", Example = new OpenApiString("john@example.com") },
                        ["token"] = new() { Type = "string", Example = new OpenApiString("RESET_TOKEN_FROM_EMAIL"), Description = "Token received in email." },
                        ["newPassword"] = new() { Type = "string", Example = new OpenApiString("NewPass@5678"), Description = "Min 8 chars, uppercase, lowercase, number, special char." },
                        ["confirmNewPassword"] = new() { Type = "string", Example = new OpenApiString("NewPass@5678") }
                    },
                    Required = new HashSet<string> { "email", "token", "newPassword", "confirmNewPassword" }
                });

            AddRoute(swaggerDoc, "/gateway/auth/users/admin", OperationType.Get, "Auth", "Get all registered users (Admin only)", true);
        }

        if (docName == "search")
        {
            // Airport
            AddRoute(swaggerDoc, "/gateway/airport", OperationType.Get, "Airport", "Get all airports (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/airport", OperationType.Post, "Airport", "Create airport (Admin) — AirportId is manually provided", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["airportId"] = new() { Type = "integer", Example = new OpenApiInteger(1), Description = "Unique airport ID — provided by Admin, not auto-generated." },
                        ["airportName"] = new() { Type = "string", Example = new OpenApiString("Indira Gandhi International"), Description = "3 to 150 characters." },
                        ["city"] = new() { Type = "string", Example = new OpenApiString("Delhi"), Description = "2 to 100 characters." },
                        ["country"] = new() { Type = "string", Example = new OpenApiString("India"), Description = "2 to 100 characters." }
                    },
                    Required = new HashSet<string> { "airportId", "airportName", "city", "country" }
                });
            AddRoute(swaggerDoc, "/gateway/airport/{id}", OperationType.Get, "Airport", "Get airport by ID (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/airport/{id}", OperationType.Put, "Airport", "Update airport (Admin)", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["airportId"] = new() { Type = "integer", Example = new OpenApiInteger(1) },
                        ["airportName"] = new() { Type = "string", Example = new OpenApiString("Updated Airport Name") },
                        ["city"] = new() { Type = "string", Example = new OpenApiString("Mumbai") },
                        ["country"] = new() { Type = "string", Example = new OpenApiString("India") }
                    },
                    Required = new HashSet<string> { "airportId", "airportName", "city", "country" }
                });
            AddRoute(swaggerDoc, "/gateway/airport/{id}", OperationType.Delete, "Airport", "Delete airport (Admin)", true);

            // Search
            AddRoute(swaggerDoc, "/gateway/search/all", OperationType.Get, "Search", "Get all flights (User & Admin)", true);
            AddRoute(swaggerDoc, "/gateway/search/flights", OperationType.Get, "Search", "Search flights by source, destination and date (User & Admin)", true,
                queryParams: new List<(string, string, bool)>
                {
                    ("source", "string", true),
                    ("destination", "string", true),
                    ("date", "date-time", true)
                });

            // Flight
            AddRoute(swaggerDoc, "/gateway/search/flight", OperationType.Post, "Flight", "Create flight (Admin) — source and destination must differ, date cannot be in past", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["airLine"] = new() { Type = "string", Example = new OpenApiString("IndiGo"), Description = "2 to 100 characters." },
                        ["source"] = new() { Type = "string", Example = new OpenApiString("Delhi"), Description = "Cannot be same as destination." },
                        ["destination"] = new() { Type = "string", Example = new OpenApiString("Mumbai"), Description = "Cannot be same as source." },
                        ["airportId"] = new() { Type = "integer", Example = new OpenApiInteger(1), Description = "Must be an existing AirportId." },
                        ["dateOfJourney"] = new() { Type = "string", Format = "date-time", Example = new OpenApiString("2025-12-01T10:00:00"), Description = "Cannot be a past date." },
                        ["totalSeats"] = new() { Type = "integer", Example = new OpenApiInteger(180), Description = "Total seats on the flight. Must be between 1 and 1000." }
                    },
                    Required = new HashSet<string> { "airLine", "source", "destination", "airportId", "dateOfJourney", "totalSeats" }
                });
            AddRoute(swaggerDoc, "/gateway/search/flight/{id}", OperationType.Get, "Flight", "Get flight by ID", true);
            AddRoute(swaggerDoc, "/gateway/search/flight/{id}", OperationType.Put, "Flight", "Update flight (Admin)", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["airLine"] = new() { Type = "string", Example = new OpenApiString("Air India") },
                        ["source"] = new() { Type = "string", Example = new OpenApiString("Chennai") },
                        ["destination"] = new() { Type = "string", Example = new OpenApiString("Bangalore") },
                        ["airportId"] = new() { Type = "integer", Example = new OpenApiInteger(2) },
                        ["dateOfJourney"] = new() { Type = "string", Format = "date-time", Example = new OpenApiString("2025-12-15T08:00:00") },
                        ["totalSeats"] = new() { Type = "integer", Example = new OpenApiInteger(180), Description = "Total seats on the flight. Must be between 1 and 1000." }
                    },
                    Required = new HashSet<string> { "airLine", "source", "destination", "airportId", "dateOfJourney", "totalSeats" }
                });
            AddRoute(swaggerDoc, "/gateway/search/flight/{id}", OperationType.Delete, "Flight", "Delete flight (Admin)", true);

            // Fare
            AddRoute(swaggerDoc, "/gateway/fare", OperationType.Get, "Fare", "Get all fares (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/fare", OperationType.Post, "Fare", "Create fare (Admin) — class must be Economy, Premium Economy or Business", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["class"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("Economy"),
                            Description = "Allowed values: Economy, Premium Economy, Business.",
                            Enum = new List<IOpenApiAny>
                            {
                                new OpenApiString("Economy"),
                                new OpenApiString("Premium Economy"),
                                new OpenApiString("Business")
                            }
                        },
                        ["price"] = new() { Type = "number", Format = "decimal", Example = new OpenApiDouble(4500.00), Description = "Must be greater than 0." },
                        ["flightId"] = new() { Type = "integer", Example = new OpenApiInteger(1), Description = "Must be an existing FlightId." }
                    },
                    Required = new HashSet<string> { "class", "price", "flightId" }
                });
            AddRoute(swaggerDoc, "/gateway/fare/{id}", OperationType.Get, "Fare", "Get fare by ID (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/fare/{id}", OperationType.Put, "Fare", "Update fare (Admin)", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["class"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("Business"),
                            Enum = new List<IOpenApiAny>
                            {
                                new OpenApiString("Economy"),
                                new OpenApiString("Premium Economy"),
                                new OpenApiString("Business")
                            }
                        },
                        ["price"] = new() { Type = "number", Format = "decimal", Example = new OpenApiDouble(9500.00) },
                        ["flightId"] = new() { Type = "integer", Example = new OpenApiInteger(1) }
                    },
                    Required = new HashSet<string> { "class", "price", "flightId" }
                });
            AddRoute(swaggerDoc, "/gateway/fare/{id}", OperationType.Delete, "Fare", "Delete fare (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/fare/flight/{flightId}", OperationType.Get, "Fare", "Get fares by flight ID", true);
        }

        if (docName == "booking")
        {
            AddRoute(swaggerDoc, "/gateway/booking", OperationType.Post, "Booking", "Create a booking (User) — price is fetched from Search Service automatically", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["flightId"] = new() { Type = "integer", Example = new OpenApiInteger(1), Description = "Must be an existing FlightId." },
                        ["class"] = new()
                        {
                            Type = "string",
                            Example = new OpenApiString("Economy"),
                            Description = "Allowed values: Economy, Premium Economy, Business.",
                            Enum = new List<IOpenApiAny>
                            {
                                new OpenApiString("Economy"),
                                new OpenApiString("Premium Economy"),
                                new OpenApiString("Business")
                            }
                        },
                        ["passengers"] = new()
                        {
                            Type = "array",
                            Description = "At least one passenger required.",
                            Items = new OpenApiSchema
                            {
                                Type = "object",
                                Properties = new Dictionary<string, OpenApiSchema>
                                {
                                    ["firstName"] = new() { Type = "string", Example = new OpenApiString("John"), Description = "2 to 50 characters." },
                                    ["lastName"] = new() { Type = "string", Example = new OpenApiString("Doe"), Description = "2 to 50 characters." },
                                    ["age"] = new() { Type = "integer", Example = new OpenApiInteger(30), Description = "Must be between 1 and 120." },
                                    ["gender"] = new()
                                    {
                                        Type = "string",
                                        Example = new OpenApiString("Male"),
                                        Description = "Allowed values: Male, Female, Other.",
                                        Enum = new List<IOpenApiAny>
                                        {
                                            new OpenApiString("Male"),
                                            new OpenApiString("Female"),
                                            new OpenApiString("Other")
                                        }
                                    }
                                },
                                Required = new HashSet<string> { "firstName", "lastName", "age", "gender" }
                            }
                        }
                    },
                    Required = new HashSet<string> { "flightId", "class", "passengers" }
                });

            AddRoute(swaggerDoc, "/gateway/booking/user", OperationType.Get, "Booking", "Get own bookings (User)", true);
            AddRoute(swaggerDoc, "/gateway/booking/admin", OperationType.Get, "Booking", "Get all bookings (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/booking/{id}", OperationType.Get, "Booking", "Get booking by ID", true);
        }

        if (docName == "payment")
        {
            AddRoute(swaggerDoc, "/gateway/payment/process", OperationType.Post, "Payment", "Process payment for a PENDING booking — generates PNR and confirms booking", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["bookingId"] = new() { Type = "integer", Example = new OpenApiInteger(1), Description = "Must be a valid BookingId with PENDING status." },
                        ["amount"] = new() { Type = "number", Format = "decimal", Example = new OpenApiDouble(4500.00), Description = "Must match the booking TotalAmount. Must be greater than 0." }
                    },
                    Required = new HashSet<string> { "bookingId", "amount" }
                });
            AddRoute(swaggerDoc, "/gateway/payment/user", OperationType.Get, "Payment", "Get own payment details by bookingId (User)", true,
                queryParams: new List<(string, string, bool)>
                {
                    ("bookingId", "integer", true)
                });
            AddRoute(swaggerDoc, "/gateway/payment/admin", OperationType.Get, "Payment", "Get all payments (Admin)", true);
            AddRoute(swaggerDoc, "/gateway/payment/pnr/{pnr}", OperationType.Get, "Payment", "Get payment by PNR", false);
        }

        if (docName == "checkin")
        {
            AddRoute(swaggerDoc, "/gateway/checkin", OperationType.Post, "CheckIn", "Perform check-in using PNR (User) — booking must be CONFIRMED", true,
                new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>
                    {
                        ["pNR"] = new() { Type = "string", Example = new OpenApiString("ABC123XYZ"), Description = "PNR received after successful payment. Cannot be empty." }
                    },
                    Required = new HashSet<string> { "pNR" }
                });
            AddRoute(swaggerDoc, "/gateway/checkin/user", OperationType.Get, "CheckIn", "Get own check-in details by bookingId (User)", true,
                queryParams: new List<(string, string, bool)>
                {
                    ("bookingId", "integer", true)
                });
            AddRoute(swaggerDoc, "/gateway/checkin/admin", OperationType.Get, "CheckIn", "Get all check-ins (Admin)", true);
        }
    }

    static void AddRoute(
        OpenApiDocument doc,
        string path,
        OperationType method,
        string tag,
        string summary,
        bool requiresAuth,
        OpenApiSchema? requestBody = null,
        List<(string name, string type, bool required)>? queryParams = null)
    {
        if (!doc.Paths.ContainsKey(path))
            doc.Paths[path] = new OpenApiPathItem();

        var operation = new OpenApiOperation
        {
            Tags = new List<OpenApiTag> { new OpenApiTag { Name = tag } },
            Summary = summary,
            Responses = new OpenApiResponses
            {
                ["200"] = new OpenApiResponse { Description = "Success" },
                ["400"] = new OpenApiResponse { Description = "Bad Request — validation error or invalid input" },
                ["401"] = new OpenApiResponse { Description = "Unauthorized — missing or invalid JWT token" },
                ["403"] = new OpenApiResponse { Description = "Forbidden — insufficient role permissions" },
                ["404"] = new OpenApiResponse { Description = "Not Found — resource does not exist" },
                ["409"] = new OpenApiResponse { Description = "Conflict — duplicate resource" }
            }
        };

        if (requiresAuth)
        {
            operation.Security = new List<OpenApiSecurityRequirement>
            {
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                }
            };
        }

        var parameters = new List<OpenApiParameter>();
        if (path.Contains("{id}"))
            parameters.Add(new OpenApiParameter { Name = "id", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer" }, Description = "Must be a positive integer." });
        else if (path.Contains("{flightId}"))
            parameters.Add(new OpenApiParameter { Name = "flightId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer" }, Description = "Must be a positive integer." });
        else if (path.Contains("{pnr}"))
            parameters.Add(new OpenApiParameter { Name = "pnr", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "string" }, Description = "PNR string from payment response." });

        if (queryParams != null)
        {
            foreach (var (name, type, required) in queryParams)
            {
                parameters.Add(new OpenApiParameter
                {
                    Name = name,
                    In = ParameterLocation.Query,
                    Required = required,
                    Schema = new OpenApiSchema
                    {
                        Type = type == "integer" ? "integer" : "string",
                        Format = type == "date-time" ? "date-time" : null
                    }
                });
            }
        }

        if (parameters.Any())
            operation.Parameters = parameters;

        if (requestBody != null && (method == OperationType.Post || method == OperationType.Put))
        {
            operation.RequestBody = new OpenApiRequestBody
            {
                Required = true,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/json"] = new OpenApiMediaType { Schema = requestBody }
                }
            };
        }

        doc.Paths[path].Operations[method] = operation;
    }
}
