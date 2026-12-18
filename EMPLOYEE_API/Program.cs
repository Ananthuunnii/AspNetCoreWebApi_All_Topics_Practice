using EMPLOYEE_API.Extensions;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;
using System.Security;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.DIExtention();

var app = builder.Build();


app.UseHttpsRedirection();
//app.UseCustomeMiddleware();

app.Use((HttpContext context, RequestDelegate next) =>
{
    // we are fetching the username from the request header
    var username = context.Request.Headers["Username"];

    // Check authentication status before we set the user (false by default = anonymous)
    var isAuthBefore = context.User.Identity.IsAuthenticated;
    if (username == "LOKY")
    {

        // we are creating our own claims
        // claims means = user information -
        // Claims = facts about the user (name, email, country, roles, etc.)
        //Any later code can read them, such as controllers, [Authorize], and policies.
        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.HomePhone,"9148365745"),
            new Claim(ClaimTypes.Email,"madan@gmail.com"),
            new Claim(ClaimTypes.Country,"India")
        };
        // the identity is like bundle of information in "claims" and
        // it's like a stamp ""customeAuthentication"" - authentication type, a label saying how the user was authenticated. it real effect is that IsAuthenticated becomes true.
        //This creates an identity, which is a bundle of information about the user  and authentication type,

        // Identity = the claims + the authentication type.
        // Giving an authentication type makes IsAuthenticated = true.
        var identity = new ClaimsIdentity(claims,"customeAuthentication");

        // handover the identity to the request
        //It represents the user, who can hold one or more identities.
        //Permission checks happen later, in UseAuthorization()

        // ClaimsPrincipal = the user. Assigning it to context.User
        // tells the rest of the pipeline who is making this request.
        context.User = new ClaimsPrincipal(identity);
    }

    // check the authentication after the authentication process
    // true if username was Loky
    var isAuthAfter = context.User.Identity.IsAuthenticated; 

    return next(context);
});

app.MapControllers();
    

app.Run();
