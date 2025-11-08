using WebApplication1.Entity;

namespace WebApplication1.Infastructure;

public interface IUserService
{
    public string AddUser(User user);
        public List<User> GetUsers();

    public string DeleteUser(int id);
        public string UpdateUser(int id,string phone_number,string email);

}