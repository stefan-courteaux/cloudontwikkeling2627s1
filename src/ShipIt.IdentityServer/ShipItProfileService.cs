using System;
using System.Security.Claims;
using Duende.IdentityModel;
using Duende.IdentityServer.Extensions;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;
using ShipIt.IdentityServer.Models;

namespace ShipIt.IdentityServer;

public class ShipItProfileService(UserManager<ApplicationUser> users) : IProfileService
{
    public async Task GetProfileDataAsync(ProfileDataRequestContext context)
    {
        // find user, throw if not found
        var user = await users.GetUserAsync(context.Subject)
            ?? throw new Exception("Cannot map roles for (null) user!");

        // get roles and add them to claims
        var roles = await users.GetRolesAsync(user);
        var claims = roles.Select(role => new Claim("role", role));
        context.IssuedClaims.AddRange(claims);

        // get username and add to claims
        var usernameClaim = new Claim(JwtClaimTypes.Name, user.UserName ?? "Naam niet gevonden");
        context.IssuedClaims.Add(usernameClaim);
    }

    public async Task IsActiveAsync(IsActiveContext context)
    {
        var existing = await users
            .FindByIdAsync(context.Subject.GetSubjectId());
        context.IsActive = existing?.LockoutEnd is null;
    }
}
