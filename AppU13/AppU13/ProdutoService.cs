using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppU13
{
    internal class ProdutoService
    {
        private string apiUrl = "http://localhost:3000/produtos";

        public async Task<List<Produto>> ListarTodos()
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);
                try
                {
                    var resposta = await client.GetAsync(apiUrl);
                    if (resposta.IsSuccessStatusCode)
                    {
                        var json = await resposta.Content.ReadAsStringAsync();
                        return JsonSerializer.Deserialize<List<Produto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                }
                catch { }
                return new List<Produto>();
            }
        }

        public async Task<bool> Cadastrar(string descricao, string quantidade, string preco)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);
                var dados = new { descricao, quantidade, preco };
                var json = JsonSerializer.Serialize(dados);
                var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

                var resposta = await client.PostAsync(apiUrl, conteudo);
                return resposta.IsSuccessStatusCode;
            }
        }

        public async Task<bool> Atualizar(int id, string descricao, string quantidade, string preco)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);
                var dados = new { descricao, quantidade, preco };
                var json = JsonSerializer.Serialize(dados);
                var conteudo = new StringContent(json, Encoding.UTF8, "application/json");

                var resposta = await client.PutAsync($"{apiUrl}/{id}", conteudo);
                return resposta.IsSuccessStatusCode;
            }
        }

        public async Task<bool> Excluir(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-access-token", Sessao.Token);
                var resposta = await client.DeleteAsync($"{apiUrl}/{id}");
                return resposta.IsSuccessStatusCode;
            }
        }
    }
}