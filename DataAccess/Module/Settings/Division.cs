using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class Division : Base
    {

        protected int UpdateDivision(Entity.Division Division_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Division_.DivisionId == 0)
                    {
                        Division_.CreatedDate = DateTime.Now;
                        Division_.CreatedBy = UserId;
                        Division_.IsDeleted = false;
                        context.Divisions.Add(Division_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.Divisions.Where(x => x.DivisionId == Division_.DivisionId).FirstOrDefault();
                        obj.DivisionCode = Division_.DivisionCode;
                        obj.UnitId = Division_.UnitId;
                        obj.Title = Division_.Title;
                        obj.Description = Division_.Description;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteDivision(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Divisions.Where(x => x.DivisionId == Id).FirstOrDefault();
                    var objdept = context.Departments.Where(x => x.DivisionId == Id).FirstOrDefault();
                    if (objdept == null)
                        objitem.IsDeleted = true;
                    else
                        return false;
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
        public List<Entity.GetAllDivision_Result> GetAllDivisions()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllDivision_Result>();

                    List = context.GetAllDivision().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllDivision_Result> GetAllDivisionsbyUnit(int id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                  
                    var List = new List<Entity.GetAllDivision_Result>();
                    List = context.GetAllDivision().Where(x=>x.UnitId == id && x.IsDeleted == false).ToList();
                   // var Get = List.Select(a => new {  Value = a.DivisionId.ToString(), Text = a.Title }).ToList();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Division GetDivisionbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var Branch = context.Divisions.Where(x => x.DivisionId == id).FirstOrDefault();

                    return Branch;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DivisionStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Division obj = context.Divisions.Where(x => x.DivisionId == _ID).FirstOrDefault();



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

        public new string GetDivisionCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetDivisionCount().FirstOrDefault();
                    var Code = "DIV-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

    }
}
