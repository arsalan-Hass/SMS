using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
   public class Section : Base
    {
        protected int UpdateSection(Entity.Section Section_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (Section_.SectionId == 0)
                    {
                        Section_.CreatedDate = DateTime.Now;
                        Section_.CreatedBy = UserId;
                        Section_.IsDeleted = false;
                        context.Sections.Add(Section_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.Sections.Where(x => x.SectionId == Section_.SectionId).FirstOrDefault();
                        obj.SectionCode = Section_.SectionCode;
                        obj.DepartmentId = Section_.DepartmentId;
                        obj.Title = Section_.Title;
                        obj.Description = Section_.Description;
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

        protected bool DeleteSection(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.Sections.Where(x => x.SectionId == Id).FirstOrDefault();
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
        public List<Entity.GetAllSections_Result> GetAllSections()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllSections_Result>();

                    List = context.GetAllSections().ToList();

                    return List.ToList();
                }
                
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Section GetSectionbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var Section = context.Sections.Where(x => x.SectionId == id).FirstOrDefault();

                    return Section;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool SectionStatusChange(List<BusinessObject.CommonID> lst, string type, int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    foreach (var item in lst)
                    {
                        int _ID = int.Parse(item.Id);
                        Entity.Section obj = context.Sections.Where(x => x.SectionId == _ID).FirstOrDefault();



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

        public new string GetSectionCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetSectionCount().FirstOrDefault();
                    var Code = "SEC-" + Count;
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
