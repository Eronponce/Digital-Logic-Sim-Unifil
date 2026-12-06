using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

namespace DLS.CloudSync
{
	/// <summary>
	/// Endereço do servidor. Desde a v2.3.2 ele é fixo (CloudConfig: https://api.eron.lol) e o
	/// app NÃO consulta mais o GitHub ao abrir. O config.json do repo Eronponce/logisim-config
	/// virou só reserva: depois de uma falha de conexão o app lê esse arquivo uma vez e, se ele
	/// apontar para outro endereço, usa esse endereço até fechar. Assim o servidor pode mudar de
	/// endereço numa emergência sem versão nova, e o uso normal não depende do GitHub (que limita
	/// consultas sem login a 60 por hora por rede, o que estoura numa sala de aula).
	/// </summary>
	public static class MirrorConfigProvider
	{
		const string ConfigApiUrl = "https://api.github.com/repos/Eronponce/logisim-config/contents/config.json";

		static bool checkFallback;
		static Task<string> inFlight;

		/// <summary>URL base da API.</summary>
		public static async Task<string> GetBaseUrlAsync()
		{
			await EnsureDiscoveredAsync();
			return CloudConfig.EffectiveApiBaseUrl.TrimEnd('/');
		}

		/// <summary>
		/// Devolve o endereço em uso. No caso normal não usa a rede; só depois de
		/// InvalidateCache() (falha de conexão) consulta o config.json de reserva no GitHub,
		/// uma vez, deduplicando chamadas concorrentes.
		/// </summary>
		public static Task<string> EnsureDiscoveredAsync()
		{
			if (!checkFallback)
			{
				return Task.FromResult(CloudConfig.EffectiveApiBaseUrl.TrimEnd('/'));
			}
			if (inFlight == null || inFlight.IsCompleted)
			{
				inFlight = CheckFallbackAsync();
			}
			return inFlight;
		}

		/// <summary>O servidor não respondeu: a próxima EnsureDiscoveredAsync consulta a reserva.</summary>
		public static void InvalidateCache()
		{
			checkFallback = true;
		}

		/// <summary>
		/// Roda `action`; se falhar por falha de conexão (UnityHttp lança "Falha de conexão: ..."
		/// quando a requisição nem chega a receber resposta), consulta o endereço de reserva e
		/// tenta mais uma vez. Uma tentativa extra só; se não resolver, o erro propaga.
		/// </summary>
		public static async Task<T> WithRediscoveryAsync<T>(Func<Task<T>> action)
		{
			try
			{
				return await action();
			}
			catch (Exception ex) when (ex.Message.StartsWith("Falha de conexão"))
			{
				InvalidateCache();
				await EnsureDiscoveredAsync();
				return await action();
			}
		}

		static async Task<string> CheckFallbackAsync()
		{
			try
			{
				var headers = new Dictionary<string, string>
				{
					{ "Accept", "application/vnd.github.raw+json" },
					{ "User-Agent", "dls-app" },
				};
				UnityHttpResponse resp = await UnityHttp.GetAsync(ConfigApiUrl, headers);
				string json = resp.IsSuccess ? resp.Body : string.Empty;
				Match m = Regex.Match(json, "\"apiBaseUrl\"\\s*:\\s*\"([^\"]+)\"");
				if (m.Success)
				{
					string url = m.Groups[1].Value.TrimEnd('/');
					if (url != CloudConfig.EffectiveApiBaseUrl.TrimEnd('/'))
					{
						Debug.Log($"[MirrorConfig] servidor sem resposta; usando o endereço de reserva: {url}");
					}
					Apply(url);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[MirrorConfig] reserva indisponível, mantendo {CloudConfig.EffectiveApiBaseUrl}: {ex.Message}");
			}
			finally
			{
				checkFallback = false;
			}
			return CloudConfig.EffectiveApiBaseUrl.TrimEnd('/');
		}

		static void Apply(string url)
		{
			CloudConfig.EffectiveApiBaseUrl = url;
			CloudConfig.EffectiveSupabaseUrl = url;
		}
	}
}
