using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Authentication
{
    public interface IJwtTokenService
    {
        Task<LoginResponse> GenerateTokenAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
