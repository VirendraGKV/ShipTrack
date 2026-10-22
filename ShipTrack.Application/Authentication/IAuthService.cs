using System;
using System.Collections.Generic;
using System.Text;

namespace ShipTrack.Application.Authentication
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default);
    }
}
