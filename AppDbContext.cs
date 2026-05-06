using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    //Cria tabela da classe de Produto chamado Produto
    public DbSet<Produto> Produtos => Set<Produto>();
}