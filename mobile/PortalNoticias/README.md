# Aplicativo Portal de Notícias

Abra `PortalNoticias.slnx` no Visual Studio e selecione **Windows Machine**
para testar a primeira tela. O aplicativo acessa a API publicada no Render:
não é necessário iniciar o backend local nem informar credenciais.

## Organização

- `Models/NoticiaResumo.cs`: contrato da listagem pública.
- `Services/INoticiasService.cs` e `NoticiasService.cs`: consulta HTTP.
- `ViewModels/NoticiasViewModel.cs`: lista observável, comando e estados da tela.
- `Views/NoticiasPage.xaml`: apresentação das notícias.
- `MauiProgram.cs`: registro das dependências, endereço da API e timeout de 90 segundos.

A tela carrega ao abrir. Use **Atualizar**, ou puxe a lista no celular,
para consultar novamente. Sem publicações, é exibida uma mensagem de lista vazia.
Falhas de conexão, timeout ou JSON exibem uma mensagem e **Tentar novamente**.
Uma falha de atualização preserva as notícias anteriores. Imagens indisponíveis
possuem um fundo com o nome do portal. As datas usam o fuso local do dispositivo.

Toque em um card para abrir o conteúdo completo. A tela consulta a notícia pelo
slug, trata notícias removidas e falhas de conexão e permite tentar novamente.
Use a seta da barra superior ou o botão Voltar do Android para retornar à lista.

O splash usa uma cópia do retrato de ProjetoMAUI, com fundo externo #101112,
sem depender da pasta daquele projeto. O retrato mantém suas cores originais.
Para verificar o splash nativo no Android, encerre o aplicativo e abra novamente
pelo ícone. Ele aparece durante a inicialização, sem atraso artificial.

Após trocar o nome do arquivo de splash, o cache incremental do Android pode
referenciar imagens antigas. Se aparecer `drawable/splash_portrait not found`,
pare a depuração e use **Recompilar** no Visual Studio, com o Android selecionado.
Uma compilação comum pode preservar esse cache. A compilação com `-r android-arm`
usa outra pasta intermediária e não limpa a compilação sem RID feita pelo Visual Studio.

Na pasta que contém `PortalNoticias.csproj`, a recompilação equivalente é:

```powershell
dotnet build PortalNoticias.csproj -f net10.0-android -t:Rebuild
```

## Verificação manual

1. Abra no Windows e confira títulos e resumos com o site.
2. Clique em Atualizar e confira se a lista não duplica itens.
3. Desconecte a rede e atualize: confira a mensagem e a preservação da lista.
4. Reconecte e use Tentar novamente.
5. Teste também no Android, incluindo o gesto de puxar para atualizar.

Compilação pelo terminal na raiz do repositório:

```powershell
dotnet build mobile/PortalNoticias/PortalNoticias/PortalNoticias.csproj -f net10.0-windows10.0.19041.0
```
