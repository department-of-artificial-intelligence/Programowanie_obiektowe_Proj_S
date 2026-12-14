using DomowyBudzet.DAL;

namespace DomowyBudzet.Service.Implementations;

public abstract class BaseService {
    protected readonly AppDbContext _appDbContext;

    public BaseService(AppDbContext appDbContext) {
        ArgumentNullException.ThrowIfNull(appDbContext, "appDbContext has to be initialized (can't be null)");

        _appDbContext = appDbContext;
    }
}
