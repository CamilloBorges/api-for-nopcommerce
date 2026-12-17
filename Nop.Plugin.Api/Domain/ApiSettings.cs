using Nop.Core.Configuration;

namespace Nop.Plugin.Api.Domain
{
    public class ApiSettings : ISettings
    {
        public bool EnableApi { get; set; } = true;

        public int TokenExpiryInDays { get; set; } = 0;

        // Bomgado: token de visitante (POST /token com guest=true). Desligado por padrão.
        public bool AllowGuestTokens { get; set; } = false;
    }
}
