using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class PermissionsRepository : GenericLinqDataRepository<ugp_permission, ABUGPModel>
    {
        public PermissionsRepository() : base() { }
    }
}
