using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CommonFunctions;
using DataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class BaseController : Controller
    {
        protected SQLServerAccess _SQLServerdbconn = null;
        public SQLServerAccess SQLServerDBConn
        {
            get
            {
                return _SQLServerdbconn;
            }
        }

        public static int login_User_ID;
        public static string login_User_Roleid;
        public BaseController()
        {
            try
            {
                _SQLServerdbconn = new SQLServerAccess();
                _SQLServerdbconn.DBServer = Startup.DefaultConnectionDBServer;  ///  "NILESH\\SQLSERVER2014";
                _SQLServerdbconn.DBPort = Startup.DefaultConnectionDBPort;  ///  "1433";
                _SQLServerdbconn.DBName = Startup.DefaultConnectionDBName;  ///  "Evolutilityv41";
                _SQLServerdbconn.DBID = Startup.DefaultConnectionDBID;  ///  "sa";
                _SQLServerdbconn.DBPwd = Startup.DefaultConnectionDBPwd;  ///  "Password@123";
                _SQLServerdbconn.Connect();

            }
            catch (Exception ex) { }
        }

        public List<string> MargeStringInFrontOfAllDataInStringList(string concetstring, List<string> lststring)
        {
            List<string> ret = new List<string>();
            try
            {
                foreach (var item in lststring)
                {
                    ret.Add(concetstring + item);
                }
            }
            catch (Exception ex)
            { }
            return ret;
        }
        public List<string> MargeStringInBackOfAllDataInStringList(List<string> lststring, string concetstring)
        {
            List<string> ret = new List<string>();
            try
            {
                foreach (var item in lststring)
                {
                    ret.Add(item + concetstring);
                }
            }
            catch (Exception ex)
            { }
            return ret;
        }

        /// <summary>
        /// pass width in perserd and calfor like lg, md, xs
        /// </summary>
        public string GetBootstrapColClass(string width, string colFor)
        {
            string ret = "col-" + colFor + "-12";
            try
            {
                decimal int_width = Convert.ToDecimal(width);
                long round_fig = Convert.ToInt64((int_width * 12) / 100);

                ret = "col-" + colFor + "-" + round_fig;
            }
            catch (Exception ex)
            { }
            return ret;
        }

        public Boolean isValid(AppViewModel model, int form_id)
        {
            Boolean ret = false;
            try
            {
                ///get this form id all field
                List<FormFieldViewModel> lst_temp_field = new List<FormFieldViewModel>();
                DataSet ds_temp_field = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Field + "] where FormID = @FormID ", new List<string>() { "@FormID" }, new List<object>() { form_id });
                lst_temp_field = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_temp_field.Tables[0]);

                if (lst_temp_field != null && lst_temp_field.Count > 0 && model != null && model.lst_FormCantrol != null && model.lst_FormCantrol.Count > 0)
                {
                    foreach (var f_item in model.lst_FormCantrol)////and check one by one form
                    {
                        ////check current form panel 
                        if (f_item.lst_FormPanel != null && f_item.lst_FormPanel.Count > 0)
                        {
                            foreach (var P_item in f_item.lst_FormPanel)
                            {
                                ///check current panel filed data
                                if (P_item.lst_FormField != null && P_item.lst_FormField.Count > 0)
                                {
                                    foreach (var ff_item in P_item.lst_FormField)
                                    {
                                        if (ff_item.ID != null && ff_item.ID > 0)
                                        {
                                            var obj_temp_field = (from ftf in lst_temp_field
                                                                  where ftf.ID == ff_item.ID
                                                                  select ftf).FirstOrDefault();

                                            ff_item.lst_Flags = new List<int>();
                                            if (obj_temp_field.Flags != null)
                                            {
                                                ff_item.lst_Flags = GenericFunctions.getBinaryFlag((int)obj_temp_field.Flags);
                                            }

                                            if (ff_item.lst_Flags.Contains(1))
                                            {
                                                if (ff_item.obj_FormFieldType != null && ff_item.obj_FormFieldType.xmlname != null && (ff_item.obj_FormFieldType.xmlname.ToLower() == "document" || ff_item.obj_FormFieldType.xmlname.ToLower() == "image"))
                                                {
                                                    if (ff_item.File == null)
                                                    {
                                                        TempData["alert"] = ff_item.Label + " is required ";
                                                        ret = false;
                                                        return ret;
                                                    }
                                                    else
                                                    {
                                                        ret = true;
                                                    }
                                                }
                                                else if (ff_item.obj_FormFieldType != null && ff_item.obj_FormFieldType.xmlname != null && ff_item.obj_FormFieldType.xmlname.ToLower() == "boolean")
                                                {
                                                    if (ff_item.boolvalue)
                                                    {
                                                        TempData["alert"] = ff_item.Label + " is required ";
                                                        ret = false;
                                                        return ret;
                                                    }
                                                    else
                                                    { ret = true; }
                                                }
                                                else
                                                {
                                                    if (string.IsNullOrEmpty(ff_item.defaultvalue))
                                                    {
                                                        TempData["alert"] = ff_item.Label + " is required ";
                                                        ret = false;
                                                        return ret;
                                                    }
                                                    else
                                                    { ret = true; }
                                                }
                                            }
                                            else
                                            {
                                                ret = true;
                                            }
                                        }
                                        else
                                        {
                                            TempData["alert"] = "Wrong data present !!! ";
                                            ret = false;
                                            return ret;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            { TempData["error"] = ex.Message; ret = false; }
            return ret;
        }

        public List<Dictionary<string, string>> JsonStringToDictionary(string jsonStr)
        {
            var djson = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(jsonStr);

            return djson;
        }

        public string DataTableToJSONWithJSONNet(object table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }

        public Boolean Check_Login()
        {
            Boolean ret = false;
            try
            {
                login_User_ID = HttpContext.Session.GetInt32(CommonClass.ConstantValue.SessionName_userid) != null ? Convert.ToInt32(HttpContext.Session.GetInt32(CommonClass.ConstantValue.SessionName_userid)) : 0;

                // login_User_Roleid = HttpContext.Session.GetString(CommonClass.ConstantValue.SessionRoleid) != null ? HttpContext.Session.GetString(CommonClass.ConstantValue.SessionRoleid) : "";

                if (login_User_ID > 0)  //   && !string.IsNullOrEmpty(login_User_Roleid))
                {
                    ret = true;
                }
            }
            catch (Exception ex)
            { ret = false; }
            return ret;
        }
        public List<RolePermissionsViewModel> getRolePermissions(int SegmentID)
        {
            List<RolePermissionsViewModel> lst_RolePermissions = new List<RolePermissionsViewModel>();
            try
            {
                if (Check_Login())
                {
                    DataSet ds_segmentpermition = new DataSet();
                    if (SegmentID > 0)
                    {
                        ds_segmentpermition = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_RolePermissions + " where RoleID in (select RoleID from " + CommonClass.ConstantValue.tbl_UserRoles + " where UserID={0} ) and SegmentID={1}", new List<string>() { "@UserID", "@SegmentID" }, new List<object>() { login_User_ID, SegmentID });
                    }
                    else
                    {
                        ds_segmentpermition = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_RolePermissions + " where RoleID in (select RoleID from " + CommonClass.ConstantValue.tbl_UserRoles + " where UserID={0} )", new List<string>() { "@UserID" }, new List<object>() { login_User_ID });
                    }
                    if (ds_segmentpermition != null && ds_segmentpermition.Tables != null && ds_segmentpermition.Tables.Count > 0)
                    {
                        lst_RolePermissions = GenericFunctions.ConvertDataTable<RolePermissionsViewModel>(ds_segmentpermition.Tables[0]);
                        foreach (var rp_item in lst_RolePermissions)
                        {
                            rp_item.lst_PrivateDenySet = new List<int>();
                            rp_item.lst_PrivateGrantSet = new List<int>();
                            rp_item.lst_PublicDenySet = new List<int>();
                            rp_item.lst_PublicGrantSet = new List<int>();


                            if (rp_item.PrivateDenySet != null)
                            {
                                rp_item.lst_PrivateDenySet = GenericFunctions.getBinaryFlag((int)rp_item.PrivateDenySet);
                            }
                            if (rp_item.PrivateGrantSet != null)
                            {
                                rp_item.lst_PrivateGrantSet = GenericFunctions.getBinaryFlag((int)rp_item.PrivateGrantSet);
                            }
                            if (rp_item.PublicDenySet != null)
                            {
                                rp_item.lst_PublicDenySet = GenericFunctions.getBinaryFlag((int)rp_item.PublicDenySet);
                            }
                            if (rp_item.PublicGrantSet != null)
                            {
                                rp_item.lst_PublicGrantSet = GenericFunctions.getBinaryFlag((int)rp_item.PublicGrantSet);
                            }


                        }
                    }
                }
            }
            catch (Exception ex) { TempData["error"] = ex.Message; }
            return lst_RolePermissions;
        }
        public Boolean Check_RolePermissions(List<RolePermissionsViewModel> roleModel, int SegmentID, int forPermission, Boolean PublicGrantSet, Boolean PublicDenySet, Boolean PrivateGrantSet, Boolean PrivateDenySet)
        {
            Boolean ret = false;
            try
            {
                if (Check_Login())
                {
                    if (roleModel != null && roleModel.Count > 0 && SegmentID > 0)
                    {
                        List<RolePermissionsViewModel> lst_roleModel = new List<RolePermissionsViewModel>();
                        lst_roleModel = (from r in roleModel
                                         where r.SegmentID == SegmentID
                                         select r).ToList();
                        if (lst_roleModel != null && lst_roleModel.Count > 0)
                        {
                            foreach (var r_item in lst_roleModel)
                            {
                                if (PublicGrantSet == true && r_item.lst_PublicGrantSet != null && r_item.lst_PublicGrantSet.Contains(forPermission))
                                {
                                    ret = true; break;
                                }
                                else if (PublicDenySet == true && r_item.lst_PublicDenySet != null && r_item.lst_PublicDenySet.Contains(forPermission))
                                {
                                    ret = true; break;
                                }
                                else if (PrivateGrantSet == true && r_item.lst_PrivateGrantSet != null && r_item.lst_PrivateGrantSet.Contains(forPermission))
                                {
                                    ret = true; break;
                                }
                                else if (PrivateDenySet == true && r_item.lst_PrivateDenySet != null && r_item.lst_PrivateDenySet.Contains(forPermission))
                                {
                                    ret = true; break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            { TempData["error"] = ex.Message; }
            return ret;
        }

        public List<EnumViewModel> getEnumList(string EnumName)
        {
            List<EnumViewModel> lst_Enum = new List<EnumViewModel>();
            try
            {
                DataSet ds_DataViewActionType = SQLServerDBConn.RunSelectQuery("select * from " + EnumName);
                if (ds_DataViewActionType != null && ds_DataViewActionType.Tables != null && ds_DataViewActionType.Tables.Count > 0)
                {
                    lst_Enum = GenericFunctions.ConvertDataTable<EnumViewModel>(ds_DataViewActionType.Tables[0]);
                }
            }
            catch (Exception ex)
            { TempData["error"] = ex.Message; throw; }
            return lst_Enum;
        }
        public string GetConnectionString(string str)
        {
            string ret = "";
            try
            {
                if (!string.IsNullOrEmpty(str))
                {
                    ChangeConnection("");
                    DataSourceViewModel obj = new DataSourceViewModel();
                    DataSet ds_DataSource = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Datasource + " where DataSourceId={0} ", new List<string>() { "@DataSourceId" }, new List<object>() { Convert.ToInt32(str) });
                    if (ds_DataSource != null && ds_DataSource.Tables != null && ds_DataSource.Tables.Count == 1 && ds_DataSource.Tables[0].Rows != null && ds_DataSource.Tables[0].Rows.Count == 1)
                    {
                        obj = GenericFunctions.ConvertDataRow<DataSourceViewModel>(ds_DataSource.Tables[0].Rows[0]);
                        ret = obj.ConnStringName;
                    }
                }
            }
            catch (Exception ex)
            { TempData["error"] = ex.Message; }
            return ret;
        }
        public string GetDataSourceId(int id)
        {
            string datasourceid = "0";
            DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Form + "] where id = @id ", new List<string>() { "@id" }, new List<object>() { id });
            if (ds_form.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds_form.Tables[0].Rows[0]["DataSourceId"].ToString()))
                {
                    datasourceid = ds_form.Tables[0].Rows[0]["DataSourceId"].ToString();
                }

            }
            return datasourceid;
        }
        public void ChangeConnection(string str)
        {
            SQLServerDBConn.DBStr = str;
            SQLServerDBConn.Disconnect();
            SQLServerDBConn.Connect();

        }
        public string GetPrimarykey(int id)
        {
            string datasourceid = "";
            DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Form + "] where id = @id ", new List<string>() { "@id" }, new List<object>() { id });
            if (ds_form.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds_form.Tables[0].Rows[0]["dbcolumnpk"].ToString()))
                {
                    datasourceid = ds_form.Tables[0].Rows[0]["dbcolumnpk"].ToString();
                }

            }
            return datasourceid;


        }
        public JsonResult GetNavMenuAndNavMenuItem()
        {
            List<NavMenuViewModel> lst_NavMenu = new List<NavMenuViewModel>();
            List<NavMenuItemViewModel> lst_NavMenuItem = new List<NavMenuItemViewModel>();
            if (Check_Login())
            {
                try
                {
                    List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                    List<string> lst_paramsagmentid = new List<string>();
                    if (lst_role != null && lst_role.Count > 0)
                    {
                        foreach (var item in lst_role)
                        {
                            if (item.SegmentID != null && (item.lst_PublicGrantSet.Contains(1) || item.lst_PrivateGrantSet.Contains(1)))
                            {
                                lst_paramsagmentid.Add("" + item.SegmentID + "");
                            }
                        }
                    }
                    if (lst_paramsagmentid != null && lst_paramsagmentid.Count > 0)
                    {
                        DataSet ds_navmenu = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_NavMenu + " where PermissionSegmentId in (" + string.Join(",", lst_paramsagmentid) + ") order by MenuOrder ");
                        if (ds_navmenu != null && ds_navmenu.Tables != null && ds_navmenu.Tables.Count > 0 && ds_navmenu.Tables[0].Rows.Count > 0)
                        {
                            lst_NavMenu = GenericFunctions.ConvertDataTable<NavMenuViewModel>(ds_navmenu.Tables[0]);


                            DataSet ds_navmenuitem = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_NavMenuItem + " where MenuID in (" + String.Join(",", (from nm in lst_NavMenu select nm.MenuId).ToArray()) + ") order by NavOrder ");
                            if (ds_navmenuitem != null && ds_navmenuitem.Tables != null && ds_navmenuitem.Tables.Count > 0)
                            {
                                lst_NavMenuItem = GenericFunctions.ConvertDataTable<NavMenuItemViewModel>(ds_navmenuitem.Tables[0]);
                            }
                        }
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
            }
            return Json(new { lstNavMenu = lst_NavMenu, lstNavMenuItem = lst_NavMenuItem });
        }
        public void fillPermission()
        {
            List<PermissionSegmentViewModel> lstcal = new List<PermissionSegmentViewModel>();
            DataSet ds = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionSegment + "", new List<string>() { }, new List<object>() { });
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstcal = GenericFunctions.ConvertDataTable<PermissionSegmentViewModel>(ds.Tables[0]);
                ViewBag.Permission = lstcal;
            }
        }
        public void fillRole()
        {
            List<RoleViewModel> lstcal = new List<RoleViewModel>();
            DataSet ds = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Role + "", new List<string>() { }, new List<object>() { });
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstcal = GenericFunctions.ConvertDataTable<RoleViewModel>(ds.Tables[0]);
                ViewBag.Role = lstcal;
            }
        }
        public void fillPermissionFlags()
        {
            List<PermissionFlagViewModel> lstcal = new List<PermissionFlagViewModel>();
            DataSet ds = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionFlags + "", new List<string>() { }, new List<object>() { });
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstcal = GenericFunctions.ConvertDataTable<PermissionFlagViewModel>(ds.Tables[0]);

                // var res = (from k in lstcal select k).ToList();
                ViewBag.PermissionFlags = lstcal;
            }

        }

    }
}