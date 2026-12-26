namespace PortalNoticias.Models;

public sealed class NoticiaResumo
{
    public long Id { get; set; }
    public string Slug { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Resumo { get; set; } = "";
    public string? Categoria { get; set; }
    public string? ImagemUrl { get; set; }
    public string? ImagemAlt { get; set; }
    public string? Autor { get; set; }
    public DateTimeOffset PublicadoEm { get; set; }
    public bool TemImagem => Uri.TryCreate(ImagemUrl, UriKind.Absolute, out var uri)
        && (uri.Scheme == "https" || uri.Scheme == "http");
    public string CategoriaExibicao => string.IsNullOrWhiteSpace(Categoria) ? "Notícias" : Categoria;
    public string DataPublicacao => PublicadoEm.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}
