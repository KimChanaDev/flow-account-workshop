namespace FlowAccountWorkshop.Data;

public class MainContext(MasterContext masterContext)
{
    public MasterContext GetMasterContext { get; } = masterContext;
}
