using Supabase;

namespace ClinicaAPI.Services;

public class SupabaseService
{
    private readonly Supabase.Client _client;

    public SupabaseService(IConfiguration configuration)
    {
        var url = configuration["Supabase:Url"] ?? throw new ArgumentNullException("Supabase URL not configured");
        var key = configuration["Supabase:Key"] ?? throw new ArgumentNullException("Supabase Key not configured");

        var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            AutoConnectRealtime = true,
        };

        _client = new Supabase.Client(url, key, options);
        _client.InitializeAsync().Wait();
    }

    public Supabase.Client Client => _client;
}
