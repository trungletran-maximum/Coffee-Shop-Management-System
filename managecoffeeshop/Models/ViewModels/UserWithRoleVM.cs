namespace managecoffeeshop.Models.ViewModels
{
    public class UserWithRoleVM
    {
        public AppUserModel User { get; set; }
        public IList<string> Roles { get; set; }
    }

}
