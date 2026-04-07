using Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace EmployeeManagement.Data
{
    public class HRDbContext : DbContext
    {
        public HRDbContext(DbContextOptions<HRDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>()
            .HasIndex(e => e.Name)
            .IsUnique();

            modelBuilder.Entity<Titles>()
            .HasIndex(e => e.title)
            .IsUnique();

            //Uniq DepName
            modelBuilder.Entity<Departments>()
            .HasIndex(e => e.DepName)
            .IsUnique();

            //Uniq job. A multi column index of job, job description, and titleid
            modelBuilder.Entity<Job>()
            .HasIndex(e => new { e.job, e.Description, e.titleid })
            .IsUnique();

            //Uniq Employee
            modelBuilder.Entity<Employee>()
            .HasIndex(e =>  e.FullName)
            .IsUnique();

            //Uniq profile. A multi column index of EmployeeId, Cellphone, and Email
            modelBuilder.Entity<Profile>()
            .HasIndex(e => new { e.EmployeeId, e.Cellphone, e.Email})
            .IsUnique();

            //uniq position. A multi column index of jobid, departmentid, reportstoposition, description
            modelBuilder.Entity<Position>()
            .HasIndex(e => new { e.jobid, e.DepartmentId, e.ReportsToPossion, e.Description })
            .IsUnique();

            //Uniq user
            modelBuilder.Entity<Users>()
                .HasIndex(e => e.email)
                .IsUnique();

            //uniq sync balance
            modelBuilder.Entity<EmployeeBalanceFromJson>()
            .HasIndex(e => new { e.Phone, e.Balance })
            .IsUnique();


            modelBuilder.Entity<StartingLeaveBalance>().HasData(new StartingLeaveBalance
            {
                Id = 1,
                EmployeeId = 1,
                Balance = 30
            });
            modelBuilder.Entity<StartingLeaveBalance>().HasData(new StartingLeaveBalance
            {
                Id = 2,
                EmployeeId = 2,
                Balance = 20
            });

            modelBuilder.Entity<Leave>().HasData(new Leave
            {
                Id = 1,
                EmployeeId = 1,
                LeaveType = LeaveTypeClass.Annual,
                Days = 10.5m,
                Comment = "Debit",
                CreatedBy = 0,
                StartDate = System.DateTime.Parse("2023-02-01"),
                EndDate = System.DateTime.Parse("2023-02-28"),
                Status = "Generated",
            });

            modelBuilder.Entity<Leave>().HasData(new Leave
            {
                Id = 3,
                EmployeeId = 1,
                LeaveType = LeaveTypeClass.Annual,
                Days = -2m,
                Comment = "Hawl gaara",
                CreatedBy = 0,
                StartDate = DateTime.Now,
                Status = "Generated",
            });

            modelBuilder.Entity<Leave>().HasData(new Leave
            {
                Id = 4,
                EmployeeId = 1,
                LeaveType = LeaveTypeClass.Annual,
                Days = 3,
                Comment = "Personal leave",
                CreatedBy = 1,
                StartDate = System.DateTime.Parse("2023-03-11"),
                EndDate = System.DateTime.Parse("2023-03-14"),
                Status = "Pending",
            });

            modelBuilder.Entity<Leave>().HasData(new Leave
            {
                Id = 5,
                EmployeeId = 2,
                LeaveType = LeaveTypeClass.Annual,
                Days = 3,
                Comment = "Safar",
                CreatedBy = 1,
                StartDate = System.DateTime.Parse("2023-03-11"),
                EndDate = System.DateTime.Parse("2023-03-14"),
                Status = "Pending",
            });



            modelBuilder.Entity<Calendars>().HasData(new Calendars
            {
                Id = 2,
                CalendarName = "Ethiopia",
                Description = "Christian Calendar",
                BackgroundColor = "#fff"
            });

            modelBuilder.Entity<Position>().HasData(new Position
            {
                Id=1,
                jobid = 1,
                DepartmentId = 1,
                Description = "React Developer",
                ActivationDate = DateTime.Now,
                Retirement = "No",
                IsInternship = false,
                ReportsToPossion = "2",
                isFilled = false,
            });
            modelBuilder.Entity<Position>().HasData(new Position
            {
                Id=2,
                jobid = 1,
                DepartmentId = 1,
                Description = "React Developer",
                ActivationDate = DateTime.Now,
                Retirement = "No",
                IsInternship = false,
                ReportsToPossion = "2",
                isFilled = false,
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 1,
                name = "National ID Card"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 2,
                name = "Passport"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 3,
                name = "Photo"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 4,
                name = "CV"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 5,
                name = "Bachelor Degree"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 6,
                name = "Professional Certificate"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 7,
                name = "Masters Degree"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 8,
                name = "High School Diploma"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 9,
                name = "Contract"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 10,
                name = "Damaanad"
            });
            modelBuilder.Entity<FileType>().HasData(new FileType
            {
                id = 11,
                name = "Employee Application Form"
            });

            modelBuilder.Entity<Company>().HasData(new Company
            {
                Id = 1,
                Name = "DG"
            });
            modelBuilder.Entity<Company>().HasData(new Company
            {
                Id = 2,
                Name = "DMT SL"
            });
            modelBuilder.Entity<Company>().HasData(new Company
            {
                Id = 3,
                Name = "Somtel SL"
            });
            modelBuilder.Entity<Company>().HasData(new Company
            {
                Id = 4,
                Name = "DHQ"
            });
        }



        public DbSet<Titles> titles { get; set; }

        public DbSet<Departments> departments { get; set; }

        public DbSet<Job> jobs { get; set; }

        public DbSet<Position> position { get; set; }   

        public DbSet<Buildings> buildings { get; set; }

        public DbSet<Employee> employees { get; set; }

        public DbSet<Profile> profiles { get; set; }

        public DbSet<EmployeePosition> employeesPosition { get; set; }


        public DbSet<Users> users { get; set; }

        public DbSet<Leave> leaves { get; set; }

        public DbSet<StartingLeaveBalance> startingLeaveBalances { get; set; }

        public DbSet<Calendars> calendars { get; set; } 
        public DbSet<Documents> documents{ get; set; } 
        public DbSet<FileType> fileType { get; set; }

        public DbSet<Listing> listings { get; set; }

        public DbSet<Company> companies { get; set; }

        public DbSet<OTPInfo> OTPinfo { get; set; }
        public DbSet<UserSession> userSessions { get; set; }
        public DbSet<Blocked> blocked { get; set; }

        public DbSet<EmployeeBalanceFromJson> employeeBalanceFromJsons { get; set; }

    }
}
