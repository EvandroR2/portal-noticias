# Notificação automática de publicação

## Comportamento

- Rascunho não gera evento. Ao cadastrar já publicado ou publicar um rascunho,
  a API grava a notícia e o evento na mesma transação PostgreSQL.
- Uma linha única por notícia impede novos eventos ao editar, despublicar ou republicar.
- O slug permanece estável nas edições, para preservar links enviados.
- A migração marca as notícias atualmente publicadas como ignoradas, sem disparar
  uma campanha do histórico. Rascunhos antigos geram evento ao serem publicados.
- `Firebase:Enabled=false` registra as novas publicações como ignoradas.
  Habilitar posteriormente não envia retroativamente essas publicações.
- Com o envio habilitado, um worker consulta a fila a cada 30 segundos enquanto
  a API estiver ativa. Uma instância Render suspensa processará a fila ao acordar.
- Falhas de FCM ficam pendentes, com espera crescente até uma hora, por até
  dez tentativas. Após isso, ficam em estado `falhou` para revisão administrativa.
- O envio usa o tópico público `noticias`. As credenciais ficam apenas no servidor.
- O payload contém `slug` e `noticiaId`. Android usa o slug para abrir o detalhe
  e a identidade da notícia para separar/reutilizar os avisos da mesma publicação.

O processamento é **pelo menos uma vez**, não entrega exatamente uma vez:
se o FCM aceitar o envio e o processo parar antes do commit, pode ocorrer reenvio.
A tag por notícia substitui um aviso ainda presente na bandeja, mas não garante
eliminação de toda duplicação. A aceitação pelo FCM não comprova entrega no aparelho.

## Preparar antes de publicar a nova API

Na pasta `backend/PortalNoticias/PortalNoticias`:

```powershell
dotnet build --configuration Release
dotnet ef migrations script 20261113014339_AjustarRelacionamentoCriador 20261227000100_AdicionarFilaNotificacoes --context PortalNoticiasContext
```

Revise o script e confira a conexão local nos User Secrets. Aplique a migração
ao banco correto **antes de publicar a nova API**:

```powershell
dotnet ef database update --context PortalNoticiasContext
```

O agente não aplica automaticamente essa migração nem altera dados de produção.
A tabela `notificacoes_publicacao` é infraestrutura acessada por SQL; por isso,
a migração não adiciona entidade ao snapshot do EF. Possui RLS sem políticas
para clientes do Supabase; o acesso ocorre pela conexão administrativa da API.

## Credencial do servidor e Render

1. No Firebase, abra **Configurações do projeto > Contas de serviço**.
2. Gere uma chave da conta de serviço do projeto `portal-noticias-354f9`.
   Esse JSON contém uma chave privada: mantenha-o fora do repositório e do
   aplicativo, e não envie seu conteúdo pelo chat. Não é o google-services.json.
3. No serviço da API no Render, adicione um **Secret File** chamado
   `firebase-service-account.json`, com o conteúdo do JSON de serviço.
4. Configure as variáveis do backend:

```text
Firebase__ProjectId=portal-noticias-354f9
Firebase__CredentialsPath=/etc/secrets/firebase-service-account.json
Firebase__Enabled=true
```

5. Confirme a migração antes do deploy. Com as variáveis e a credencial salvas,
   publique a API. Não há novo endpoint público para disparar mensagens.

Para testar o backend localmente, use User Secrets com os nomes separados por
dois-pontos (`Firebase:CredentialsPath`, `Firebase:ProjectId`, `Firebase:Enabled`).
Habilite o worker em somente um ambiente de teste controlado; a conexão local
pode apontar ao mesmo banco da API publicada.

## Atualizar o Android e validar

1. Recompile e instale a versão atualizada do MAUI no aparelho.
2. Abra **Notificações > Ativar notificações** novamente. A nova versão inscreve
   a instalação no tópico `noticias`; o token de teste anterior, sozinho, não faz isso.
3. Crie um rascunho: não deve chegar aviso.
4. Publique-o: confira um evento e a notificação, inclusive com app em segundo plano.
5. Toque: deve abrir o detalhe; Voltar retorna à lista.
6. Edite o título e salve: não deve surgir outro evento, nem mudar o slug.
7. Despublique e republique: a linha já existente impede novo evento.
8. Teste dois avisos diferentes: cada um deve abrir sua própria notícia.
9. Teste com aplicativo aberto e também após encerrá-lo normalmente.
10. Se a notícia for excluída/despublicada após o envio, o detalhe mostra indisponibilidade.

Se ocorrer falha de conexão com FCM, a publicação permanece salva.
Consulte os logs do Render e esta consulta somente de leitura:

```sql
SELECT noticia_id, estado, tentativas, criado_em, proxima_tentativa_em,
       enviado_em, ultimo_erro
FROM notificacoes_publicacao
ORDER BY criado_em DESC;
```

Os logs registram ID da notícia e código/tipo de falha, nunca chave privada ou token.

## Verificações locais sem Firebase

Na raiz do repositório:

```powershell
dotnet run --project tests/PortalNoticias.Notifications.Checks
```

Verifica o destino recebido antes da UI carregar, consumo único, rejeição de rotas
arbitrárias, recuperação após erro, serialização de toques e preservação do toque
mais recente. O envio real, as migrações e o teste no Render exigem configuração.
