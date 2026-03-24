using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppU13
{
    internal class UsuarioService
    {
        private string apiUrl = "http://localhost:3000"; // Ajustado para localhost

        public async Task<List<Usuario>> ListarTodos()
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);
                try
                {
                    var resposta = await client.GetAsync($"{apiUrl}/usuarios");
                    if (resposta.IsSuccessStatusCode)
                    {
                        var json = await resposta.Content.ReadAsStringAsync();
                        return JsonSerializer.Deserialize<List<Usuario>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                }
                catch { }
                return new List<Usuario>();
            }
        }

        // NOVO MÉTODO PARA CADASTRAR
        public async Task<bool> Cadastrar(string login, string senha, string perfil)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);

                var dados = new { login, senha, perfil };
                var json = JsonSerializer.Serialize(dados);
                var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

                var resposta = await client.PostAsync($"{apiUrl}/cadastro-usuarios", conteudo);
                return resposta.IsSuccessStatusCode;
            }
        }
        // NOVO MÉTODO PARA Atualizar usuario
        public async Task<bool> Atualizar(int id, string login, string senha, string perfil)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);

                var dados = new { login, senha, perfil };
                var json = JsonSerializer.Serialize(dados);
                var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

                // Note que passamos o ID na URL, conforme configurado no seu Server.js
                var resposta = await client.PutAsync($"http://localhost:3000/usuarios/{id}", conteudo);
                return resposta.IsSuccessStatusCode;
            }
        }

        public async Task<bool> Excluir(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token); //

                var resposta = await client.DeleteAsync($"http://localhost:3000/usuarios/{id}");
                return resposta.IsSuccessStatusCode;
            }
        }
    }
}