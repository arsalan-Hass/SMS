using System;
using Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public class Ercot:DataAccess.Module.Settings.Ercot
    {
        //public bool Save_Ercot(BusinessObject.Module.Settings.Ercot ErcotObj)
        //{
        //    try
        //    {

        //        string Ismetered = ErcotObj.IsMetered ? "Y" : "N"; 
        //        string IsAMSIndicator = ErcotObj.IsAMSIndicator ? "Y" : "N";
        //        string IsSwitchHold = ErcotObj.IsSwitchHold ? "Y" : "N";
        //        string querytype="CREATE";
        //        if (ErcotObj.ErcotID!=0)
        //        {
        //            querytype = "UPDATE";
        //        }

        //        base.SaveErcot(ErcotObj.ErcotID,
        //            ErcotObj.ESIID,
        //            ErcotObj.StreetAddress,
        //            ErcotObj.SuiteUnit,
        //            ErcotObj.City, 
        //            ErcotObj.StatesID,
        //            ErcotObj.Zipcode, 
        //            ErcotObj.TDSPID,
        //            ErcotObj.DUNSNumber.ToString(),
        //            ErcotObj.MeterReadCyle.ToString(), 
        //            ErcotObj.StatusID.ToString(), 
        //            ErcotObj.PremiseType,
        //            ErcotObj.PowerRegion, 
        //            ErcotObj.StationCode,
        //            ErcotObj.StationName,
        //            Ismetered,
        //            ErcotObj.OpenServiceOrders, 
        //            ErcotObj.POLRCustomerClassID,
        //            IsAMSIndicator,
        //            ErcotObj.TDSPAMSIndicatior,
        //            IsSwitchHold,
        //            0,
        //            querytype);


        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        return false;
        //        throw;
        //    }
        //}


        //public new Entity.ERCOT SearchErcotByErcotID(int ErcotID)
        //{
        //    try
        //    {
        //        return  base.SearchErcotBYErcotID(ErcotID);
        //    }
        //    catch (Exception)
        //    {

        //        return null;
        //    } 
        //}


        //public new List<Entity.ERCOT> SearchErcotByESIIDLike(string essid)
        //{
        //    return base.SearchErcotByESIIDLike(essid);
        //}
    }
}
