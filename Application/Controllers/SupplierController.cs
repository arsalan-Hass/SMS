using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class SupplierController : BaseController
    {
        // GET: Supplier
        public ActionResult Supplierlist()
        {
            return View();
        }
        [HttpGet]
        public ActionResult AddEdit(int? id)
        {

            if (id == null)
            {
                ViewBag.Heading = RHome.AddSupplier;
                Entity.Supplier s = new Entity.Supplier();
                s.ID = 0;
                return View(s);
            }
            else
            {
                ViewBag.Heading = RHome.EditSupplier;
                BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
                var Supplier = blSupplier.GetSupplierbyId(id);
                ViewBag.Page = "Edit";
                return View(Supplier);
            }
           
        }

        [HttpPost]
        public JsonResult SaveAddEdit(BusinessObject.Module.Supplier.Supplier objsupplier)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();

            var result = blSupplier.UpdateSupplier(objsupplier, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.SupplierAddMsg;
            }
            else
            {
                Msg = RHome.SupplierUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult DeleteSupplier(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();

            var result = blSupplier.DeleteSupplier(Id);
            

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllSuppliers()
        {
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            var check = blSupplier.GetAllSupplier();
            foreach (var item in check)
            {
                item.CreatedDate = item.CreatedDate.Value.Date;
            }
            if (Session["Lang"].ToString() == "ur-PK")
            {
                foreach (var User in check)
                {
                    if (User.Status.ToLower().ToString() == "active")
                    {
                        User.Status = RHome.Active;
                    }
                    else
                    {
                        User.Status = RHome.InActive;
                    }
                }
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult SupplierStatus(string lst, string type)
        {
            List<BusinessObject.CommonID> myDeserializedObjList = (List<BusinessObject.CommonID>)Newtonsoft.Json.JsonConvert.DeserializeObject(lst, typeof(List<BusinessObject.CommonID>));

            try
            {
                #region User Status Records
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();

                var response = blSupplier.SupplierStatusChange(myDeserializedObjList, type, CurrentUser.UserID);

                #endregion

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        
        [HttpGet]
        public JsonResult GetSupplierCount()
        {
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            var Count = blSupplier.GetSupplierCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

    }
}