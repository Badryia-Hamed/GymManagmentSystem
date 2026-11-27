using GymManagmentSystem.Entites.Enums;
using System.Net;
using System.Reflection;

namespace GymManagmentSystem.Entites
{
    //Table
    public class Member : GymUser
    {
        // CreatedAt --> joinDate
        public string? Photo { get; set; }

        public ICollection<Membership> Plans { get; set; }
    }
}
