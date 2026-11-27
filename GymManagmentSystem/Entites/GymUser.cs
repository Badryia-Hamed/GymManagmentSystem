using GymManagmentSystem.Entites.Enums;

namespace GymManagmentSystem.Entites
{
    public class GymUser :BaseEntity<int>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; } // Represent Coulumn Type as int DataType
        public Address Address { get; set; }
    }
}
