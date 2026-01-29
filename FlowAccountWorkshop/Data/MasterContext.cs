using Microsoft.EntityFrameworkCore;

namespace FlowAccountWorkshop.Data;

public class MasterContext(DbContextOptions<MasterContext> options) : ProjectContext<MasterContext>(options)
{
}
