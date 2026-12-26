# Recuperar o acesso administrativo

Execute em um terminal local interativo, na raiz do repositório:

```powershell
dotnet run --project backend/PortalNoticias/PortalNoticias/PortalNoticias.csproj --launch-profile https -- --redefinir-senha-admin
```

O perfil de desenvolvimento carrega os User Secrets do projeto. A configuração
`ConnectionStrings:PortalNoticias` deve apontar para o mesmo banco usado pelo
Render. Confira localmente em **Gerenciar Segredos do Usuário** no Visual Studio;
não copie credenciais para o chat ou para arquivos versionados.

O comando mostra host, porta e banco, solicita o e-mail e verifica se o usuário
existe, está ativo e pertence ao perfil Admin. Confira o destino e digite
`REDEFINIR`. Informe a nova senha duas vezes; os caracteres não aparecem.
Use pelo menos 12 caracteres com maiúscula, minúscula, número e símbolo.
Escape cancela durante a digitação da senha.

A operação usa o token de recuperação do próprio Identity, preserva o usuário,
limpa o bloqueio e as tentativas incorretas e grava tudo em uma transação.
O token e a senha não são exibidos nem gravados em arquivos pelo comando.
A API e o inicializador de administrador não são iniciados neste modo.
Não é necessário publicar essa alteração para executar a recuperação local.

Após a mensagem de sucesso, teste o login no site publicado.
Tokens JWT emitidos anteriormente continuam válidos até sua expiração:
o backend atual não verifica o SecurityStamp a cada requisição.
