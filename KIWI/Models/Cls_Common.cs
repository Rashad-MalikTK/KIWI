using KIWI.Models.IpModels;
using System.Text.Json;

namespace KIWI.Models
{
    public class Cls_Common 
    {
        public bool HasPermission(ISession session, string functionName)
        {
            if (string.IsNullOrWhiteSpace(functionName))
                return false;

            string? json = session.GetString("Permissions");
            if (string.IsNullOrEmpty(json))
                return false;

            var permissions = JsonSerializer.Deserialize<List<Ip_UserPermission>>(json);

            return permissions != null && permissions.Any(p =>
                p.Checked &&
                string.Equals(p.FunctionName?.Trim(), functionName.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
