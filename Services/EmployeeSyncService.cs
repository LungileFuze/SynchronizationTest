
using FleetManagement.Data;
using FleetManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Services
{
    public class EmployeeSyncService
    {
        private readonly HrDbContext _hrContext;
        private readonly ApplicationDbContext _applicationDbContext;

        public EmployeeSyncService(HrDbContext hrDbContext, ApplicationDbContext applicationDbContext)
        {
            _hrContext = hrDbContext;
            _applicationDbContext = applicationDbContext;
        }

        public async Task<SyncResult> SyncEmployeesAsync()
        {
            var syncStarted = DateTime.Now;
            var result = new SyncResult();

            try
            {
                // Get all students from the HR database
                var students = await _hrContext.Students.ToListAsync();

                // Create a dictionary of students using Student Id as the key
                var studentDictionary = students.ToDictionary(s => s.Id);

                // Get all employees from the Fleet database as a dictionary
                var employees = await _applicationDbContext.Employees.ToDictionaryAsync(e => e.StudentId);


                // INSERT NEW & UPDATE EXISTING
                foreach (var student in students)
                {
                    // Try to find the employee by StudentId
                    if (!employees.TryGetValue(student.Id, out var employee))
                    {
                        // Employee doesn't exist, so create one
                        var newEmployee = new Employee
                        {
                            StudentId = student.Id,
                            StudentNumber = student.StudentNumber,
                            FirstName = student.FirstName,
                            LastName = student.LastName,
                            Email = student.Email,
                            Gender = student.Gender,
                            IsActive = true,
                            LastSynced = DateTime.Now
                        };
                        // Add the new employee to the database
                        _applicationDbContext.Employees.Add(newEmployee);

                        // Increment the inserted count in the result object
                        result.Inserted++;
                    }
                    else
                    {
                        // Check whether any employee details have changed
                        bool hasChanges = employee.StudentNumber != student.StudentNumber
                            || employee.FirstName != student.FirstName
                            || employee.LastName != student.LastName
                            || employee.Email != student.Email
                            || employee.Gender != student.Gender;

                        // If any of the details have changed, update the employee's details and increment the updated count in the result object
                        if (hasChanges)
                        {
                            employee.StudentNumber = student.StudentNumber;
                            employee.FirstName = student.FirstName;
                            employee.LastName = student.LastName;
                            employee.Email = student.Email;
                            employee.Gender = student.Gender;
                            employee.LastSynced = DateTime.Now;

                            result.Updated++;
                        }

                        // Reactivate employee if they were previously inactive (re appointed or something)
                        if (!employee.IsActive)
                        {
                            employee.IsActive = true;
                            employee.LastSynced = DateTime.Now;
                        }
                    }
                }


                // INACTIVATE REMOVED EMPLOYEES
                foreach (var employee in employees.Values)
                {
                    if (!studentDictionary.ContainsKey(employee.StudentId)
                        && employee.IsActive)
                    {
                        employee.IsActive = false;
                        employee.LastSynced = DateTime.Now;

                        result.Inactivated++;
                    }
                }
                // Save the changes to the database
                await _applicationDbContext.SaveChangesAsync();

                // Log the sync operation
                var log = new SyncEmployeeLog
                {
                    SyncStarted = syncStarted,
                    SyncCompleted = DateTime.Now,

                    Inserted = result.Inserted,
                    Updated = result.Updated,
                    Inactivated = result.Inactivated,

                    IsSuccessful = true,

                    DurationMilliseconds = (long)(DateTime.Now - syncStarted).TotalMilliseconds

                };

                _applicationDbContext.SyncEmployeeLogs.Add(log);

                await _applicationDbContext.SaveChangesAsync();

                return result;
            }
            catch(Exception ex)
            {
                var log = new SyncEmployeeLog
                {
                    SyncStarted = syncStarted,
                    SyncCompleted = DateTime.Now,

                    Inserted = result.Inserted,
                    Updated = result.Updated,
                    Inactivated = result.Inactivated,

                    IsSuccessful = false,
                    ErrorMessage = ex.Message
                };

                _applicationDbContext.SyncEmployeeLogs.Add(log);

                await _applicationDbContext.SaveChangesAsync();
                throw;
            }
        }
    }
}


//using FleetManagement.Data;
//using FleetManagement.Models;
//using Microsoft.EntityFrameworkCore;

//namespace FleetManagement.Services
//{
//    public class EmployeeSyncService
//    {
//        private readonly HrDbContext _hrContext;
//        private readonly ApplicationDbContext _applicationDbContext;
//        public EmployeeSyncService(HrDbContext hrDbContext, ApplicationDbContext applicationDbContext)
//        {
//            _hrContext = hrDbContext;
//            _applicationDbContext = applicationDbContext;
//        }

//        public async Task<SyncResult> SyncEmployeesAsync()
//        {
//            var result = new SyncResult();
//            var students = await _hrContext.Students.ToListAsync();
//            var employees = await _applicationDbContext.Employees.ToListAsync();

//            //Using ToDictionaryAsync to get the employees as a dictionary with the student id as the key and the employee as the value.
//            //This will make it easier to check if an employee exists in the employees table.
//            //var employees = await _applicationDbContext.Employees.ToDictionaryAsync(e => e.StudentId);


//            //Looping through the students and checking if they exist in the employees table. If they don't exist, we add them.
//            //If they do exist, we check if any of their details have changed and update them accordingly.
//            foreach (var student in students) 
//            {
//                //search for the employee with the same student id as the student we are currently looping through
//                var employee = employees.FirstOrDefault(e => e.StudentId == student.Id);

//                //If the employee doesn't exist, we create a new employee and add it to the employees table
//                if (employee == null)
//                {
//                    //Create a new employee and add it to the employees table
//                    var newEmployee = new Employee
//                    {
//                        StudentId = student.Id,
//                        StudentNumber = student.StudentNumber,
//                        FirstName = student.FirstName,
//                        LastName = student.LastName,
//                        Email = student.Email,
//                        Gender = student.Gender,
//                        IsActive = true,
//                        LastSynced = DateTime.Now
//                    };

//                    //Add the new employee to the employees table
//                    _applicationDbContext.Employees.Add(newEmployee);

//                    //Increment the inserted count in the result object
//                    result.Inserted++;
//                }
//                else
//                {
//                    //If the employee does exist, we check if any of their details have changed and update them accordingly
//                    bool hasChanges = employee.StudentNumber != student.StudentNumber ||
//                                      employee.FirstName != student.FirstName ||
//                                      employee.LastName != student.LastName ||
//                                      employee.Email != student.Email ||
//                                      employee.Gender != student.Gender;

//                    //If any of the details have changed, we update the employee's details and increment the updated count in the result object
//                    if (hasChanges)
//                    {
//                        employee.StudentNumber = student.StudentNumber;
//                        employee.FirstName = student.FirstName;
//                        employee.LastName = student.LastName;
//                        employee.Email = student.Email;
//                        employee.Gender = student.Gender;

//                        employee.LastSynced = DateTime.Now;

//                        result.Updated++;
//                    }
//                }

//            }
//            //Looping through the employees and checking if they exist in the students table. If they don't exist, we inactivate them.
//            foreach (var employee in employees)
//            {
//                //search for the student with the same student id as the employee we are currently looping through
//                var student = students.FirstOrDefault(s => s.Id == employee.StudentId);

//                //If the student doesn't exist, we inactivate the employee and increment the inactivated count in the result object
//                if (student == null && employee.IsActive)
//                {
//                    employee.IsActive = false;

//                    employee.LastSynced = DateTime.Now;

//                    result.Inactivated++;
//                }
//            }
//            //Save the changes to the database
//            await _applicationDbContext.SaveChangesAsync();
//            //Return the result object
//            return result;
//        }



//    }
//}
