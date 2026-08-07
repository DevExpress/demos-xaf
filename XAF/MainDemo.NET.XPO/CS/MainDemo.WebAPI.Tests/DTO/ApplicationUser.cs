namespace MainDemo.WebAPI.Tests.Dto {
    public class ApplicationUser {
        public Guid Oid { get; set; }
        public string UserName { get; set; }
        public bool? ChangePasswordOnFirstLogon { get; set; }
        public bool? IsActive { get; set; }
        public object Photo { get; set; }
        public List<ApplicationUserLoginInfo> LoginInfo { get; set; }
    }
}
