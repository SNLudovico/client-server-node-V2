namespace AppU13
{
    internal static class Sessao
    {
        public static Usuario UsuarioLogado { get; set; }
        public static string Token { get; set; }

        public static void IniciarSessao(Usuario usuario)
        {
            UsuarioLogado = usuario;
            Token = usuario.Token;
        }

        public static void EncerrarSessao()
        {
            UsuarioLogado = null;
            Token = null;
        }
    }
}