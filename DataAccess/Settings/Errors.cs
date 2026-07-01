using System;

namespace DataAccess.Settings
{
    public class Errors : Base
    {
        public object GetValue(dynamic thisobj, dynamic exobj, string CallerName, string Code = null, string OtherDetail = null)
        {

            using (var context = new Entity.InventoryManagementEntities())
            {
                var obj = new Entity.ErrorLog();
                System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(exobj, true);
                obj.ErrorTypeId = 1;
                obj.UserId = 3109;
                //    obj.UserId = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["User_ID"].ToString());
                obj.Source = thisobj + trace.GetFrame(0).GetMethod().ReflectedType.FullName;
                obj.Method = CallerName;
                obj.Messages = ((Exception)exobj).InnerException.InnerException.Message.ToString();
                obj.ErrorDate = DateTime.Now;
                context.ErrorLogs.Add(obj);
                context.SaveChanges();
                return null;
            }
        }
    }
}