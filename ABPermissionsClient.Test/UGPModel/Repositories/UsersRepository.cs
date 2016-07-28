using AB.LinqData.Model;
using AB.Permissions.Test.UGPModel.Entity;

namespace AB.Permissions.Test.UGPModel
{
    public class UsersRepository : GenericLinqDataRepository<ugp_user, ABUGPModel>
    {
        public UsersRepository() : base() { }
    }
}
