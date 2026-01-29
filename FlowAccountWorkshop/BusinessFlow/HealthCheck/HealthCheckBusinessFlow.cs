using FlowAccountWorkshop.Models.Entities;
using FlowAccountWorkshop.Repositories;

namespace FlowAccountWorkshop.BusinessFlow.HealthCheck;

public class HealthCheckBusinessFlow(IBaseRepository baseRepository)
{
    public HealthCheckEntity? CheckHealth()
    {
        return baseRepository.GetByMasterContext<HealthCheckEntity>().FirstOrDefault();
    }
}
