using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
   public class TdspHolidays : DataAccess.Module.Settings.TdspHolidays
    {
        //public bool Holidays_SaveHoliday(List<BusinessObject.TdspHoliday> Obj)
        //{
        //    try
        //    {
        //        string HolidayData = HolidaysXMLList(Obj);
        //        HolidaysSave(HolidayData);
        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return false;
        //    }
        //}

        //public new List<Entity.Holidays_GetAllHolidays_Result> Holidays_GetAllHolidays()
        //{
        //    try
        //    {
        //        return base.Holidays_GetAllHolidays();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}

        //public new bool DeleteHoliday(int id)
        //{
        //    try
        //    {
        //        return base.DeleteHoliday(id);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}


        public static string HolidaysXMLList(List<BusinessObject.TdspHoliday> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("HolidayName");
            dt.Columns.Add("StartDate");
            dt.Columns.Add("EndDate");
            dt.Columns.Add("Action");
            dt.Columns.Add("tdspID");
            dt.Columns.Add("IsActive");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("ModifiedBy");
            dt.Columns.Add("HolidayTypeId");


            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.Id.ToString()))
                {
                    DataRow dr = dt.NewRow();

                    dr[0] = row.Id;
                    dr[1] = row.HolidayName;
                    dr[2] = row.StartDate;
                    dr[3] = row.EndDate;
                    dr[4] = row.Action;
                    dr[5] = row.tdspID;
                    dr[6] = row.IsActive;
                    dr[7] = row.CreatedBy;
                    dr[8] = row.ModifiedBy;
                    dr[9] = row.HolidayTypeId;



                    dt.Rows.Add(dr);
                }
            }
            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }
    }
}
