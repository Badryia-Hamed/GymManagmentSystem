using GymManagmentSystem.Entites.Enums;

namespace GymManagmentSystem.Entites
{
    // Table
    public class Trainer : GymUser
    {
       
        //CreatedAt -- > HireDate
        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
