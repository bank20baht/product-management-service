
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;

namespace Shared.Utils;

[ExcludeFromCodeCoverage]
public static class DecodeAccessTokenService
{
    public static string GetStaffStatus(this ClaimsPrincipal token)
    {
        try
        {
            return token.Claims.FirstOrDefault(x => x.Type == "staff_status")?.Value ?? string.Empty;

        }
        catch
        {

            return string.Empty;
        }
    }

    public static string GetOaUsername(this ClaimsPrincipal token)
    {
        try
        {
            return token.Claims.FirstOrDefault(x => x.Type == "oa_username")?.Value ?? string.Empty;

        }
        catch
        {

            return string.Empty;
        }
    }

    public static string GetBranchProcessing(this ClaimsPrincipal token)
    {
        try
        {
            return token.Claims.FirstOrDefault(x => x.Type == "branch_no")?.Value ?? string.Empty;

        }
        catch
        {

            return string.Empty;
        }
    }

    public static string GetTerminalId(this ClaimsPrincipal token)
    {
        try
        {
            return token.Claims.FirstOrDefault(x => x.Type == "terminal_id")?.Value ?? string.Empty;

        }
        catch
        {

            return string.Empty;
        }
    }

    public static string GetStaffName(this ClaimsPrincipal token)
    {
        try
        {
            return token.Claims.FirstOrDefault(x => x.Type == "staff_name")?.Value ?? string.Empty;

        }
        catch
        {

            return string.Empty;
        }
    }

    public static string GetStaffTellerId(this ClaimsPrincipal token)
    {
        try
        {
            return token.Claims.FirstOrDefault(x => x.Type == "teller_id")?.Value ?? string.Empty;

        }
        catch
        {

            return string.Empty;
        }
    }

}