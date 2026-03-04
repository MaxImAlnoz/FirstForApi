using FirstForApi.ApiRequests.Model;

namespace FirstForApi.ApiRequests.Services
{
    public class UserService
    {

        public User CurrenrUser { get; set; }
        public bool IsAdmin => CurrenrUser?.Role_Id == 1;
        public void LOGOUT()
        {
            CurrenrUser = null;
        }
    }
}
