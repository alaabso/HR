using Data.Models.Dto;
using Data.Models.Entities;

namespace EmployeeManagement.Dtoconverstion
{
    public static class Dtoconverstion
    {

        public static IEnumerable<JobDto> ConvertToDto(this IEnumerable<Job> jobs, IEnumerable<Titles> titles)
        {
            return (from job in jobs

                    join title in titles on job.titleid equals title.id

                    select new JobDto
                    {
                        Id = job.Id,
                        job = job.job,
                        Description = job.Description,
                        titleid = job.titleid,
                        title = title.title,
                        FTE = job.FTE,
                        Maximumposition = job.Maximumposition,
                    }

                     ).ToList();

        }


        public static IEnumerable<PositionsDto> ConvertToDto(this IEnumerable<Position> positions, IEnumerable<Departments> departments, IEnumerable<Job> jobs)
        {
            return (from position in positions

                    join department in departments on position.DepartmentId equals department.Id
                    join job in jobs on position.jobid equals job.Id


                    select new PositionsDto
                    {
                        Id = position.Id,
                        jobid = position.jobid,
                        job = job.job,
                        DepartmentId = position.DepartmentId,
                        Department = department.DepName,
                        ActivationDate = position.ActivationDate,
                        Retirement = position.Retirement,
                        IsInternship = position.IsInternship,
                        ReportsToPossion = position.ReportsToPossion,
                        Description = position.Description,
                    }

                    ).ToList();
        }

        public static IEnumerable<ProfileDto> ConvertToDto( this IEnumerable<Employee> employees, IEnumerable<Profile> profiles)
        {
            return (from employee in employees

                    join profile in profiles on employee.EmployeeId equals profile.EmployeeId

                    select new ProfileDto
                    {
                        Id = profile.Id,
                        EmployeeId = profile.EmployeeId,
                        fullname = employee.FullName,
                        HireDate = employee.HireDate,
                        IsManager = employee.IsManager,
                        DOB = employee.DOB,
                        possitionID = employee.PossitionId,
                        Cellphone = profile.Cellphone,
                        Line = profile.Line,
                        Email = profile.Email,
                        Calendar = profile.Calendar,
                        Nationality = profile.Nationality,
                        IspersonwithDisability = profile.IspersonwithDisability,
                        MarialStatus = profile.MarialStatus,
                        PayrollCurrenty = profile.PayrollCurrenty,
                        Overtimeapplicable = profile.Overtimeapplicable,
                        Gender = profile.Gender,
                        Salary = profile.Salary,
                        IdCardNumber = profile.IdCardNumber,
                        PassportNumber = profile.PassportNumber,
                    }

                    ).ToList();
        }

        public static ProfileDto ConvertToDto(this Employee employee, Profile profile)
        {
            return new ProfileDto
            {
                Id = profile.Id,
                EmployeeId = profile.EmployeeId,
                fullname = employee.FullName,
                HireDate = employee.HireDate,
                DOB= employee.DOB,
                IsManager = employee.IsManager,
                possitionID = employee.PossitionId,
                Cellphone = profile.Cellphone,
                Line = profile.Line,
                Email = profile.Email,
                Calendar = profile.Calendar,
                Nationality = profile.Nationality,
                IspersonwithDisability = profile.IspersonwithDisability,
                MarialStatus = profile.MarialStatus,
                PayrollCurrenty = profile.PayrollCurrenty,
                Overtimeapplicable = profile.Overtimeapplicable,
                Gender = profile.Gender,
                Salary = profile.Salary,
                IdCardNumber= profile.IdCardNumber,
                PassportNumber= profile.PassportNumber,
            };

        }

        public static IEnumerable<LeavesDto> ConvertToDto(this IEnumerable<Leave> leaves, IEnumerable<Employee> employees)
        {
            return (from leave in leaves

                    join employee in employees on leave.EmployeeId equals employee.EmployeeId

                    select new LeavesDto
                    {
                        Id = leave.Id,
                        EmployeeId = leave.EmployeeId,
                        FullName = employee.FullName,
                        LeaveType = leave.LeaveType,
                        Days = leave.Days,
                        Comment = leave.Comment,
                        StartDate = leave.StartDate,
                        EndDate = leave.EndDate,
                        Status = leave.Status,
                        CreatedDate = leave.CreatedDate,
                        ModifiedBy  = leave.ModifiedBy,
                        ModifiedDate = leave.ModifiedDate
                    }

                    ).ToList();
        }

        public static IEnumerable<LeaveSummaryDto> ConvertToDto(this IEnumerable<Employee> employees, IEnumerable<Position> positions, IEnumerable<StartingLeaveBalance> startingLeaveBalances, IEnumerable<Leave> leaves)
        {
            return (from employee in employees
                    join startingLeaveBalance in startingLeaveBalances
                    on employee.EmployeeId equals startingLeaveBalance.EmployeeId
                    select new LeaveSummaryDto
                    {
                        EmployeeId = employee.EmployeeId,
                        FullName = employee.FullName,
                        Days = startingLeaveBalance.Balance
                    }
                    ).ToList();
        }


    }
    }
