using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class Users2GroupsRepository : GenericLinqDataRepository<ugp_users2group, ABUGPModel>
    {
        public Users2GroupsRepository() : base() { }
    }
}
