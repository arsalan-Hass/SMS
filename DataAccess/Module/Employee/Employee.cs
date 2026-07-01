using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Employee
{
    public class Employee : DataAccess.Base
    {
        protected int UpdateEmployees(BusinessObject.Module.Settings.Employee Employee_, int UserId, out int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var IsExist = context.Employees.Where(x => x.NIC == Employee_.NIC).FirstOrDefault();
                    var checkEmail = context.Employees.Where(x => x.Email == Employee_.Email).ToList();

                    if (Employee_.EmployeeId == 0)
                    {
                        //if (IsExist != null)
                        //{
                        //    Id = 0;
                        //    return 3; // for NIC Exist
                        ////}
                        var Employee = new Entity.Employee
                        {
                            EmployeeCode = Employee_.EmployeeCode,
                            FirstName = Employee_.FirstName,
                            LastName = Employee_.LastName,
                            Address = Employee_.Address,
                            CreatedBy = UserId,
                            CreatedDate = DateTime.Now,
                            DepartmentId = Employee_.DepartmentId,
                            DivisionId = Employee_.DivisionId,
                            Email = Employee_.Email,
                            IsDeleted = false,
                            UnitId = Employee_.UnitId,
                            Phone = Employee_.Phone,
                            NIC = Employee_.NIC,
                            Mobile = Employee_.Mobile,
                        };
                        context.Employees.Add(Employee);
                        context.SaveChanges();
                        
                        Id = Employee.EmployeeId;

                       var JobTitles =  Employee_.JobTitles.Select(c => new Entity.EmployeeJob
                        {
                            EmployeeID = Employee.EmployeeId,
                            JobTitleId = c,
                            CreatedDate = DateTime.Now,
                        });

                        context.EmployeeJobs.AddRange(JobTitles);
                        context.SaveChanges();
                        return 1; // For Add Employee

                    }
                    else
                    {
                        var obj = context.Employees.Where(x => x.EmployeeId == Employee_.EmployeeId).FirstOrDefault();
                        obj.EmployeeCode = Employee_.EmployeeCode;
                        obj.FirstName = Employee_.FirstName;
                        obj.LastName = Employee_.LastName;
                        if (obj.NIC == Employee_.NIC)
                        {
                            obj.NIC = obj.NIC;
                        }
                        else
                        {
                            obj.NIC = Employee_.NIC;
                        }                        
                        obj.Phone = Employee_.Phone;
                        obj.Mobile = Employee_.Mobile;
                        obj.Address = Employee_.Address;
                        obj.Email = Employee_.Email;
                        obj.UnitId = Employee_.UnitId;
                        obj.DivisionId = Employee_.DivisionId;
                        obj.DepartmentId = Employee_.DepartmentId;
                        //obj.JobTitleId = Employee_.JobTitleId;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        var OldjobTitles = context.EmployeeJobs.Where(c => c.EmployeeID == Employee_.EmployeeId);
                        context.EmployeeJobs.RemoveRange(OldjobTitles);
                        var JobTitles = Employee_.JobTitles.Select(c => new Entity.EmployeeJob
                        {
                            EmployeeID = Employee_.EmployeeId,
                            JobTitleId = c,
                            CreatedDate = DateTime.Now,
                        });

                        context.EmployeeJobs.AddRange(JobTitles);
                        context.SaveChanges();
                        Id = 0;
                        return 2; // For Employee Update
                    }

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteEmployee(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Employees.Where(x => x.EmployeeId == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
                    context.SaveChanges();
                    return true;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public List<Entity.GetAllEmployees_Result> GetAllEmployees()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllEmployees_Result>();
                    List = context.GetAllEmployees().ToList();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Employee GetEmployeebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.Employees.Where(x => x.EmployeeId == id).Include(c => c.EmployeeJobs).FirstOrDefault();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.GetAllDivision_Result> GetDivision(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllDivision_Result>();

                    List = context.GetAllDivision().Where(x => x.UnitId == Id && x.IsDeleted == false).ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.Department> GetDept(int Id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.Department>();

                    List = context.Departments.Where(x => x.DivisionId == Id && x.IsDeleted == false).ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        public List<Entity.Employee> GetEmployeeList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.Employee>();

                    List = context.Employees.Where(x => x.IsDeleted == false).ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.Employee> GetEmployeeListbyDepart(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.Employee>();

                    List = context.Employees.Where(x => x.IsDeleted == false && x.DepartmentId == id).ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.Employee> GetEmployeeListwithoutDepart(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.Employee>();

                    List = context.Employees.Where(x => x.IsDeleted == false).ToList();

                    return List.ToList();
                }

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }



        protected bool EmployeeStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Employee obj = context.Employees.Where(x => x.EmployeeId == _ID).FirstOrDefault();



                        if (type == "Delete")
                        {
                            obj.IsDeleted = true;
                        }
                        context.SaveChanges();
                    }

                    return true;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


    }

}
