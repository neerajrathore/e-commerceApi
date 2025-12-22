

using System;

namespace eCommerce.Core.Dto
{
    public record AuthenticationResponse(
        Guid UserId,
        string? Email,
        string? Token,
        string? PersonName,
        string? Gender,
        bool Success
        );
}
