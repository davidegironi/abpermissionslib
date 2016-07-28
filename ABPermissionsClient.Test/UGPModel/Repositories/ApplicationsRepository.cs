using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class ApplicationsRepository : GenericLinqDataRepository<ugp_application, ABUGPModel>
    {
        public ApplicationsRepository() : base() { }
    }
}
