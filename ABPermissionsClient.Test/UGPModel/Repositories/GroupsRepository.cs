using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class GroupsRepository : GenericLinqDataRepository<ugp_group, ABUGPModel>
    {
        public GroupsRepository() : base() { }
    }
}
