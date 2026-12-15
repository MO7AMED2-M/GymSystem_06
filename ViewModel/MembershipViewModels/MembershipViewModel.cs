namespace GymSystem_01.ViewModel.MembershipViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string PlanName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public int RemainingDays => (int) ((Math.Ceiling((EndDate - DateTime.Now).TotalDays)));
    }
}
