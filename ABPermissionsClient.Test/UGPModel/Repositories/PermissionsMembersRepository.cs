using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class PermissionsMembersRepository : GenericLinqDataRepository<ugp_permissionsmember, ABUGPModel>
    {
        public PermissionsMembersRepository() : base() { }
    }
}
