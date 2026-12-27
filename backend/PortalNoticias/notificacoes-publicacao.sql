START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261227000100_AdicionarFilaNotificacoes') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261227000100_AdicionarFilaNotificacoes') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261227000100_AdicionarFilaNotificacoes', '10.0.16');
    END IF;
END $EF$;
COMMIT;

