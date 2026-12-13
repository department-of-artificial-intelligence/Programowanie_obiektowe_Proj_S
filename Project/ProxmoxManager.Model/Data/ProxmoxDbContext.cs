using Microsoft.EntityFrameworkCore;
using ProxmoxManager.Model.Models.Domain;

namespace ProxmoxManager.Model.Data;

public class ProxmoxDbContext : DbContext
{
    public ProxmoxDbContext(DbContextOptions<ProxmoxDbContext> options) : base(options) { }
    
    public DbSet<VirtualInstance> Instances => Set<VirtualInstance>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VirtualInstance>(entity =>
        {
            entity.HasKey(i => i.VmId);
            
            entity.HasDiscriminator<string>("InstanceType")
                .HasValue<VirtualMachine>("VirtualMachine")
                .HasValue<LxcContainer>("LxcContainer");
        });
    }
}