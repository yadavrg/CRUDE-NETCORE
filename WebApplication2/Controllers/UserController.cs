using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using CommonFunctions;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace WebApplication2.Controllers
{
    public class UserController : BaseController
    {
        public IActionResult Index(int? id, UserListViewModel model)
        {
            UserListViewModel ret = new UserListViewModel();

            ret.lst_Social = new List<AuthProviderViewModel>();
           
                try
                {
                    string qrystr = "select * from " + CommonClass.ConstantValue.tbl_AuthProvider + "";
                    DataSet ds_AuthProvider = SQLServerDBConn.RunSelectQuery(qrystr, new List<string>() {  }, new List<object>() { });


                ret.lst_Social = GenericFunctions.ConvertDataTable<AuthProviderViewModel>(ds_AuthProvider.Tables[0]);
            }
                catch { }
           
              return View(ret);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(UserListViewModel model, string btncmd)
        {
            UserListViewModel ret = new UserListViewModel();
            ret.lst_user = new List<UserViewModel>();
            if(btncmd != null && btncmd == "Login" && model != null && model.Login != null && model.Password != null && model.Login.Trim() != "" && model.Password.Trim() != "")
            {
                try
                {
                    string qrystr = "select * from " + CommonClass.ConstantValue.tbl_User + " where Login={0}  ";
                    DataSet ds_user = SQLServerDBConn.RunSelectQuery(qrystr, new List<string>() { "@Login" }, new List<object>() { model.Login.Trim() });

                    if (ds_user != null && ds_user.Tables != null && ds_user.Tables.Count > 0)
                    {
                        ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_user.Tables[0]);
                        if (ret.lst_user != null && ret.lst_user.Count == 1)
                        {
                            if (ret.lst_user[0].ID != null && ret.lst_user[0].ID > 0 && ret.lst_user[0].Password != null && ret.lst_user[0].Password.Trim() == model.Password.Trim())
                            {
                                if (ret.lst_user[0].IsEnable == true)
                                {
                                    if (ret.lst_user[0].IsActive == true)
                                    {
                                        HttpContext.Session.SetInt32(CommonClass.ConstantValue.SessionName_userid, (int)ret.lst_user[0].ID);
                                        return RedirectToAction("Index", "Home");
                                    }
                                    else
                                    {
                                        ModelState.AddModelError("", "Account not activated.");
                                    }
                                }
                                else
                                {
                                    ModelState.AddModelError("", "This username is disable.");
                                }
                            }
                            else
                            {
                                ModelState.AddModelError("", "Invalid username or password.");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("", "This username is not available");
                        }
                    }
                    ret = new UserListViewModel();
                    ret.lst_user = new List<UserViewModel>();
                }
                catch (Exception ex)
                {
                    TempData["error"] = ex;

                    ModelState.AddModelError("", ex.Message);
                }
            }
            else if (btncmd != null && btncmd == "Register Now")
            {
                return RedirectToAction("Registration", "User");
            }

            return View(ret);
        }

        public IActionResult Registration(int? id)
        {
            UserListViewModel ret = new UserListViewModel();
            return View(ret);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registration(UserListViewModel model, string btncmd)
        {
            UserListViewModel ret = new UserListViewModel();
            ret.lst_user = new List<UserViewModel>();
            if (btncmd != null && btncmd == "Create Account" && model != null && model.Login != null && model.Password != null && model.Login.Trim() != "" && model.Password.Trim() != "")
            {
                try
                {
                    string qrystr = "select * from " + CommonClass.ConstantValue.tbl_User + " where Login={0}  ";
                    DataSet ds_user = SQLServerDBConn.RunSelectQuery(qrystr, new List<string>() { "@Login" }, new List<object>() { model.Login.Trim() });

                    if (ds_user != null && ds_user.Tables != null && ds_user.Tables.Count > 0 && ds_user.Tables[0].Rows.Count > 0)
                    {
                        ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_user.Tables[0]);
                        if (ret.lst_user != null && ret.lst_user.Count == 1)
                        {
                            if (ret.lst_user[0].ID != null && ret.lst_user[0].ID > 0 && ret.lst_user[0].IsEnable == true)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_User + "  set  Password=@Password,IsActive=@IsActive where ID=@ID", new List<string>() { "@Password", "@IsActive", "@ID" }, new List<object>() { model.Password, true, ret.lst_user[0].ID });

                                TempData["message"] = " Account activated successfully";

                            }
                            else
                            {
                                ModelState.AddModelError("", "This username is not enable.");
                            }
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "This username is not Available.");
                    }

                    ret = new UserListViewModel();
                    ret.lst_user = new List<UserViewModel>();
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
            }
            else if (btncmd != null && btncmd == "Login")
            {
                return RedirectToAction("Index", "User");
            }
            return View(ret);
        }

        public IActionResult LogOut(int? id)
        {
            try
            {
                HttpContext.Session.Clear();
            }
            catch (Exception ex) { TempData["error"] = ex.Message; }
            return RedirectToAction("Index");
        }


        public IActionResult Testing(int? id)
        {
            try
            {
            }
            catch (Exception ex) { TempData["error"] = ex.Message; }
            return RedirectToAction("Index");
        }

    }
}