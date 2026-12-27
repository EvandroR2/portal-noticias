# Notificações Android — primeiro teste com Firebase

## Configurar o projeto

1. Em https://console.firebase.google.com/, crie o projeto Portal Notícias.
2. Cadastre um aplicativo Android com o pacote **com.companyname.portalnoticias**.
   Este é o ApplicationId atual: use exatamente esse nome, sem alterar o ID
   do aplicativo durante esta configuração. O Google Analytics não é necessário
   para o envio de teste por token.
3. Baixe `google-services.json` e salve em
   `PortalNoticias/Platforms/Android/google-services.json`, relativo a esta pasta.
   A entrada GoogleServicesJson no csproj já cuida da integração com MAUI:
   as instruções de Gradle do console não se aplicam a este projeto .NET.
4. Não coloque uma chave privada de conta de serviço no aplicativo.
   O arquivo de configuração Android é diferente das credenciais de servidor.
   A configuração local está ignorada no Git.
5. Pare a depuração. Na pasta do arquivo PortalNoticias.csproj, execute:

```powershell
dotnet build PortalNoticias.csproj -f net10.0-android -r android-arm -t:Rebuild
```

Quando o JSON está presente, o projeto habilita o binding Xamarin.Firebase.Messaging
126.0.2 e exige Android 7.0/API 24 ou superior, devido às dependências AndroidX.
As extensões LiveData, Process, Fragment.Ktx e Collection.Ktx ficam alinhadas
às versões de seus pacotes base. A restauração baixará os novos pacotes.
Windows e os demais alvos continuam sem essa integração Android.
Sem o JSON, a integração fica desabilitada e a tela mostra esse estado.

## Testar no aparelho

1. Execute no celular pelo Visual Studio.
2. Abra **Notificações** na barra superior (pode aparecer no menu de opções).
3. Toque em **Ativar notificações** e conceda a permissão do Android.
4. Na compilação Debug, use **Copiar token de teste**. Esse token identifica
   a instalação atual; não publique e não adicione ao código. Ele não é escrito
   nos logs. Consulte novamente se reinstalar o aplicativo ou se o token mudar.
5. No console Firebase, abra Messaging e prepare uma notificação de teste
   com título e mensagem. Use **Enviar mensagem de teste**, informe somente
   o token desse aparelho e envie o teste. Não publique uma campanha geral.
6. Teste com o aplicativo em segundo plano e depois em primeiro plano.
   O SDK mostra as mensagens de notificação em segundo plano; o serviço
   Android do projeto cria o aviso quando a mensagem chega em primeiro plano.
7. Toque na notificação e confira a abertura do portal.

A versão atual também inscreve o aparelho no tópico público `noticias` quando
você toca em Ativar notificações. Quem já tinha feito o teste de token na versão
anterior precisa tocar nesse botão novamente após atualizar o aplicativo.
Nas próximas inicializações, o aplicativo tenta restaurar a inscrição previamente
aceita, sem mostrar uma nova solicitação de permissão.

O toque em uma mensagem que contém o dado personalizado `slug` abre o detalhe
correspondente. Mensagens de teste sem esse dado abrem somente o aplicativo.
O processamento aguarda a interface carregar e suporta aplicativo já aberto.

O envio automático exige configurar e publicar o backend, seguindo
`../../backend/PortalNoticias/NOTIFICACOES.md` a partir desta pasta.

Se negar a permissão, o portal continua permitindo ler notícias. Você pode
habilitar notificações nas configurações do Android e tentar novamente.
O canal Android se chama **Notícias do portal** e pode ser silenciado pelo usuário.
O dispositivo precisa de internet e de Google Play Services compatível.

## Validação pendente

A integração efetiva exige um google-services.json real, restauração dos pacotes,
compilação Android com Firebase habilitado e envio de teste pelo console.
Uma compilação sem esse arquivo valida apenas o aplicativo sem Firebase.
