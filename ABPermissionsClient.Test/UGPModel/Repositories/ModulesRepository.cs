using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class ModulesRepository : GenericLinqDataRepository<ugp_module, ABUGPModel>
    {
        public ModulesRepository() : base() { }
    }
}
