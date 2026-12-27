using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PortalNoticias.Data.Migrations.Noticias;

// Tabela de infraestrutura acessada por SQL; não modifica o modelo de entidades EF.
[DbContext(typeof(PortalNoticiasContext))]
[Migration("20261227000100_AdicionarFilaNotificacoes")]
public class AdicionarFilaNotificacoes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE notificacoes_publicacao (
            noticia_id bigint PRIMARY KEY REFERENCES noticias(id) ON DELETE CASCADE,
            estado varchar(16) NOT NULL CHECK (estado IN ('pendente','enviada','ignorada','falhou')),
            criado_em timestamptz NOT NULL DEFAULT now(),
            proxima_tentativa_em timestamptz NOT NULL DEFAULT now(),
            tentativas integer NOT NULL DEFAULT 0,
            enviado_em timestamptz NULL,
            ultimo_erro varchar(100) NULL
        );
        CREATE INDEX ix_notificacoes_pendentes ON notificacoes_publicacao(proxima_tentativa_em)
            WHERE estado = 'pendente';
        -- A fila é interna da API; não fica acessível aos clientes anon do Supabase.
        ALTER TABLE notificacoes_publicacao ENABLE ROW LEVEL SECURITY;
        -- A implantação não deve disparar avisos das notícias já publicadas.
        INSERT INTO notificacoes_publicacao(noticia_id, estado)
            SELECT id, 'ignorada' FROM noticias WHERE publicada;
        """);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("DROP TABLE notificacoes_publicacao;");
}
