using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class TdspHolidays : DataAccess.Base
    {
        //public new int Holidays_SaveHoliday(Nullable<int> holidayId, Nullable<int> tDSPId, string holidayTitle, Nullable<int> holidayTypeId, Nullable<System.DateTime> startDate, Nullable<System.DateTime> endDate, Nullable<bool> isActive,Nullable<int> createdBy,Nullable<int> modifiedBy)
        //{
        //    try
        //    {
        //        if (holidayId == 0)
        //        {
        //            base.RegisterLog(holidayTitle + " has been added", "Settings", "SaveHoliday", 3109);
        //        }
        //        else
        //        {
        //            base.RegisterLog(holidayTitle + " has been edited", "Settings", "SaveHoliday", 3109);
        //        }
        //        return base.Holidays_SaveHoliday(holidayId,tDSPId,holidayTitle,holidayTypeId,startDate,endDate,isActive,createdBy,modifiedBy);
        //    }
        //    catch (Exception ex)
        //    {
        //        return 0;
        //    }
        //}

        //public new List<Entity.Holidays_GetAllHolidays_Result> Holidays_GetAllHolidays()
        //{
        //    try
        //    {
        //        return base.Holidays_GetAllHolidays().ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}
        //public bool HolidaysSave(string HolidayList)
        //{
        //    try
        //    {
        //         base.HolidaysSave(HolidayList);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //}
        //public bool DeleteHoliday(int id)
        //{
        //    try
        //    {
        //        using (var context = new Entity.InventoryManagementEntities())
        //        {
        //            var obj = context.Holidays.Where(x => x.HolidayId == id).SingleOrDefault();
        //            obj.IsActive = false;
        //            base.RegisterLog("Holiday " + id + " set to inactive", "Settings", "Delete Holiday", 3109);
        //            context.SaveChanges();
        //            return true;
        //        }
        //        }
        //    catch (Exception ex)
        //    {


        //        throw;
        //    }
        //}
    }
}
