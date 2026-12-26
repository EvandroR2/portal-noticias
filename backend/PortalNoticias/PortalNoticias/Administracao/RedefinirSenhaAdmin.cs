using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PortalNoticias.Data;
using PortalNoticias.Models;

namespace PortalNoticias.Administracao;

public static class RedefinirSenhaAdmin
{
    public static async Task<int> ExecutarAsync(
        IServiceProvider services, IConfiguration configuration)
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.Error.WriteLine("Execute em um terminal interativo, sem redirecionamento.");
            return 1;
        }

        try
        {
            var conexao = new NpgsqlConnectionStringBuilder(
                configuration.GetConnectionString("PortalNoticias"));
            Console.WriteLine($"Destino: {conexao.Host}:{conexao.Port} / banco {conexao.Database}");
            Console.Write("E-mail do administrador: ");
            var email = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(email))
                return Falhar("E-mail obrigatório. Nenhuma alteração realizada.");

            using var scope = services.CreateScope();
            var usuarios = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();
            var banco = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
            var usuario = await usuarios.FindByEmailAsync(email);
            if (usuario is null || !usuario.Ativo || !await usuarios.IsInRoleAsync(usuario, "Admin"))
                return Falhar("Não foi encontrado um administrador ativo com esse e-mail.");

            Console.WriteLine($"Administrador: {usuario.Email}");
            Console.Write("Confira o destino e digite REDEFINIR para continuar: ");
            if (Console.ReadLine() != "REDEFINIR")
                return Falhar("Operação cancelada. Nenhuma alteração realizada.");

            Console.WriteLine("Use pelo menos 12 caracteres, com maiúscula, minúscula, número e símbolo.");
            var senha = LerSenha("Nova senha: ");
            var confirmacao = LerSenha("Confirme a nova senha: ");
            if (string.IsNullOrEmpty(senha) || senha != confirmacao)
                return Falhar("As senhas estão vazias ou não coincidem. Nenhuma alteração realizada.");

            await using var transacao = await banco.Database.BeginTransactionAsync();
            var token = await usuarios.GeneratePasswordResetTokenAsync(usuario);
            var resultado = await usuarios.ResetPasswordAsync(usuario, token, senha);
            if (!resultado.Succeeded)
                return Falhar("Senha não alterada. Verifique as regras. Códigos: " +
                    string.Join(", ", resultado.Errors.Select(erro => erro.Code)));

            var desbloqueio = await usuarios.SetLockoutEndDateAsync(usuario, null);
            var tentativas = await usuarios.ResetAccessFailedCountAsync(usuario);
            if (!desbloqueio.Succeeded || !tentativas.Succeeded)
                return Falhar("Não foi possível limpar o bloqueio. As alterações foram desfeitas.");

            await transacao.CommitAsync();
            Console.WriteLine("Senha redefinida e bloqueio removido. Agora teste o login no site.");
            return 0;
        }
        catch (OperationCanceledException)
        {
            return Falhar("Operação cancelada.");
        }
        catch (Exception)
        {
            return Falhar("Não foi possível concluir. Confira a conexão, a disponibilidade do banco e a configuração local. Nenhum detalhe sensível foi exibido.");
        }
    }

    private static string LerSenha(string mensagem)
    {
        Console.Write(mensagem);
        var senha = new StringBuilder();
        while (true)
        {
            var tecla = Console.ReadKey(intercept: true);
            if (tecla.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return senha.ToString();
            }
            if (tecla.Key == ConsoleKey.Escape)
            {
                Console.WriteLine();
                throw new OperationCanceledException();
            }
            if (tecla.Key == ConsoleKey.Backspace)
            {
                if (senha.Length > 0) senha.Length--;
            }
            else if (!char.IsControl(tecla.KeyChar) && senha.Length < 1024)
                senha.Append(tecla.KeyChar);
        }
    }

    private static int Falhar(string mensagem)
    {
        Console.Error.WriteLine(mensagem);
        return 1;
    }
}
