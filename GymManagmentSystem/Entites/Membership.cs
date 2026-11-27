namespace GymManagmentSystem.Entites
{
    public class Membership : BaseEntity<int>
    {
        // Inherit Id Instead Of Make it Composite
        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int PlanId { get; set; }
        public Plan Plan { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status => StartDate > DateTime.Now ? "UpComming"
                              : StartDate < DateTime.Now ? "Active"
                              : "Expired";
    }
}
