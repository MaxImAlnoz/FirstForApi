namespace FirstForApi.ApiRequests.Model
{
    public class User
    {
        public int id_User { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int Role_Id { get; set; }
        public Role Role { get; set; }
    }

    public class Login
    {
        public string Email {  set; get; }
        public string Password { set; get; }
    }

    public class StatusResponse
    {
        public bool status { get; set; }
    }

    public class Authorize
    {
        public bool status { set; get; }
        public User user { get; set; }
    }

    public class UserListResponse
    {
        public bool status { set; get; }
        public List<User> user { get; set; }
    }

    public class AddNewUserRequest
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Password { get; set; }
        public int Role_id { get; set; }
    }

    public class UpdateUserRequest
    {
        public int id_User { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Password { get; set; }
        public int Role_id { get; set; }
    }




}
