namespace Data.Models.Entities
{
    public class EmployeeBalanceFromJson
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Job_Title { get; set; }
        public string Company { get; set; }
        public DateTime Hire_Date { get; set; }
        public decimal Balance { get; set; }
        public string Comment { get; set; }
    }
}
