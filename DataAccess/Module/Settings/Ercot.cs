using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class Ercot : Base
    {
        //protected bool SaveErcot(Nullable<long> ERCOTID, string eSIID, string address1, string address2, string cITY, string state, string zip, Nullable<int> tDSP, string dNSNUMBER, string meterReadCycles, string status, string premiseType, string powerRegion, string stationCode, string stationName, string metered, string openServerOrder, string pOLRCustomerCLass, string settlmentAMSIndicator, string tDSPIndicator, string switchHoldIndicator, Nullable<int> createdBY, string typeQ)
        //{
        //    try
        //    {
        //        base.Save_ERCOT(ERCOTID, eSIID, address1, address2, cITY, state, zip, tDSP, dNSNUMBER, meterReadCycles, status, premiseType, powerRegion, stationCode, stationName, metered, openServerOrder, pOLRCustomerCLass, settlmentAMSIndicator, tDSPIndicator, switchHoldIndicator, createdBY, typeQ);

        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);

        //        return false;
        //        throw;

        //    }
        //}
        //protected Entity.ERCOT SearchErcotBYErcotID(int ERCOTID)
        //{
        //    using (var db = new Entity.InventoryManagementEntities())
        //    {
        //        var ercot = db.ERCOTs.Where(u => u.ID == ERCOTID).FirstOrDefault();
        //        return ercot;
        //    }
        //}

        //protected List<Entity.ERCOT> SearchErcotByESIIDLike(string essid)
        //{
        //    using (var db = new Entity.InventoryManagementEntities())
        //    {
        //        var ercot = (from c in db.ERCOTs
        //                     where c.ESIID.StartsWith(essid)
        //                     select c).ToList() ;
               
        //        return ercot;
        //    }
        //}
        

    }
}
            
