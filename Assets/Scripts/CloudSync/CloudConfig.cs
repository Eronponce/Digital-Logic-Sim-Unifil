namespace DLS.CloudSync
{
	/// <summary>
	/// Endpoints do servidor do laboratório (login Supabase Auth + API server-pg).
	/// Desde a v2.3.2 o endereço é fixo: https://api.eron.lol (domínio próprio + túnel
	/// Cloudflare). O proxy do servidor manda /auth/v1 para o login e /api para os dados.
	///
	/// Só muda em runtime se o servidor não responder e o config.json de reserva
	/// (repo Eronponce/logisim-config) apontar para outro endereço; ver MirrorConfigProvider.
	/// </summary>
	public static class CloudConfig
	{
		// Login (GoTrue / Supabase Auth), em /auth/v1
		public const string SupabaseUrl = "https://api.eron.lol";
		public const string SupabaseAnonKey =
			"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJyb2xlIjoiYW5vbiIsImlzcyI6InN1cGFiYXNlIiwiaWF0IjoxNzgzNzg2MjI2LCJleHAiOjIwOTkxNDYyMjZ9._BDdcMGcIAI4WmTyT1J88SSyjUn2wOcB5IUagNWsU9c";

		// API de dados (server-pg), em /api
		public const string ApiBaseUrl = "https://api.eron.lol";

		// valores efetivos (só mudam pelo endereço de reserva, ver MirrorConfigProvider)
		public static string EffectiveSupabaseUrl { get; set; } = SupabaseUrl;
		public static string EffectiveSupabaseAnonKey { get; set; } = SupabaseAnonKey;
		public static string EffectiveApiBaseUrl { get; set; } = ApiBaseUrl;
	}
}
