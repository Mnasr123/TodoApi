using WebApplication2.Sevices;

namespace WebApplication2.Data
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class CheckPermission : Attribute
    {
        public CheckPermission(Permission _permission)
        {
            Permission = _permission;
        }

        public Permission Permission { get; }
    }
}
