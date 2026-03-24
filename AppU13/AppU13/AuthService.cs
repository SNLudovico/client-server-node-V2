using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace AppU13
{
    internal class AuthService
    {
        private string apiUrl = "http://172.16.78.68:3000/login";

        public async Task<Usuario> Autenticar(string login, string senha)
        {
            using (HttpClient client = new HttpClient())
            {
                // Enviando "login" para coincidir com o AuthController.js
                var dados = new { login = login, senha = senha };
                var conteudo = new StringContent(JsonSerializer.Serialize(dados), Encoding.UTF8, "application/json");

                try
                {
                    var resposta = await client.PostAsync(apiUrl, conteudo);
                    if (resposta.IsSuccessStatusCode)
                    {
                        var json = await resposta.Content.ReadAsStringAsync();
                        return JsonSerializer.Deserialize<Usuario>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                }
                catch { /* Tratar erro de conexão */ }
                return null;
            }
        }
    }
}