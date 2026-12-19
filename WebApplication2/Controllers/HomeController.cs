using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication2.Models;
using DataAccess;
using System.Linq;
using System.Threading.Tasks;
using CommonFunctions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Diagnostics;

namespace WebApplication2.Controllers
{
    public class HomeController : BaseController
    {

        public IActionResult Index(int id, int? did, int? clo)
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();

                /*////// get all form
                try
                {
                    ret.lst_Form_SideBar = new List<FormCantrolViewModel>();

                    string fc_qry_str_SideBar = "select * from " + CommonClass.ConstantValue.tbl_Form + "  ";
                    DataSet ds_fc_SideBar = SQLServerDBConn.RunSelectQuery(fc_qry_str_SideBar, new List<string> { }, new List<object> { });

                    FileExport.ExcelExport(ds_fc_SideBar.Tables[0], @"D:\Lokesh_Proj\DotNet_Core_App\test.xlsx");
                }
                catch (Exception ex)
                { }
                */

                try
                {

                    int formid = id;
                    ret.FormId = formid;

                    string datasourceid = GetDataSourceId(formid);
                    var rees = GetConnectionString(datasourceid);

                    /// get all role and segmentid for login user 
                    List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                    ///get form by id form id
                    List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                    string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                    DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                    lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                    if (lst_fc != null && lst_fc.Count > 0)
                    {

                        foreach (var f_item in lst_fc)
                        {
                        
                            if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, true, true, false, false) && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 2, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, false, false, true, true) && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 2, false, false, true, true)))
                            {
                                ////get panel by form id
                                f_item.lst_FormPanel = new List<FormPanelViewModel>();
                                string fpc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Panel + " where FormID = {0} order by pPos ";
                                DataSet ds_fpc = SQLServerDBConn.RunSelectQuery(fpc_qry_str, new List<string> { "@FormID" }, new List<object> { f_item.ID });
                                f_item.lst_FormPanel = GenericFunctions.ConvertDataTable<FormPanelViewModel>(ds_fpc.Tables[0]);

                                if (f_item.lst_FormPanel != null && f_item.lst_FormPanel.Count > 0)
                                {
                                    foreach (var fp_item in f_item.lst_FormPanel)
                                    {

                                        //in case PermissionSegmentID not assign the panel... set parent PermissionSegmentID
                                        if (fp_item.PermissionSegmentID==null || fp_item.PermissionSegmentID == 0)
                                        {
                                            fp_item.PermissionSegmentID = f_item.PermissionSegmentID;
                                        }

                                        if ((Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 1, true, true, false, false) && Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 2, true, true, false, false)) || (fp_item.UserID != null && fp_item.UserID == login_User_ID && Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 1, false, false, true, true) && Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 2, false, false, true, true)))
                                        {
                                            fp_item.PanelClass = GetBootstrapColClass(fp_item.Width, "lg");

                                            fp_item.lst_FormField = new List<FormFieldViewModel>();

                                            ////get field by panel id
                                            string ff_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_Field + "] where PanelID={0} order by fpos ";
                                            DataSet ds_ffc = SQLServerDBConn.RunSelectQuery(ff_qry_str, new List<string> { "@PanelID" }, new List<object> { fp_item.ID });
                                            fp_item.lst_FormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ffc.Tables[0]);

                                            if (fp_item.lst_FormField != null && fp_item.lst_FormField.Count > 0)
                                            {
                                                foreach (var ff_item in fp_item.lst_FormField)
                                                {
                                                    ff_item.lst_Flags = new List<int>();
                                                    if (ff_item.Flags != null)
                                                    {
                                                        ff_item.lst_Flags = GenericFunctions.getBinaryFlag((int)ff_item.Flags);
                                                    }

                                                    ff_item.widthClass = GetBootstrapColClass(ff_item.width.ToString(), "lg");

                                                    ////get fild type by field id
                                                    ff_item.obj_FormFieldType = new FormFieldTypeViewModel();
                                                    string fft_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_FieldType + "] where id={0} ";
                                                    DataSet ds_fftc = SQLServerDBConn.RunSelectQuery(fft_qry_str, new List<string> { "@id" }, new List<object> { ff_item.TypeID });

                                                    List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                                                    lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_fftc.Tables[0]);
                                                    if (lst_FormFieldType != null && lst_FormFieldType.Count == 1)
                                                    {
                                                        ff_item.obj_FormFieldType = lst_FormFieldType[0];

                                                        if (ff_item.lst_Flags.Contains(1))
                                                        {
                                                            ff_item.cssclassreq = "required";
                                                        }
                                                        else
                                                        {
                                                            ff_item.cssclassreq = "";
                                                        }
                                                        ///check drop down value
                                                        if (ff_item.obj_FormFieldType.xmlname == "lov" && !string.IsNullOrEmpty(ff_item.dbtablelov))
                                                        {
                                                            try
                                                            {
                                                                ff_item.sli_lst = new List<SelectListItem>();

                                                                List<SelectListItem> temp_sli_lst = new List<SelectListItem>();
                                                                //// check list of value and bind in sli_lst to fill dropdown
                                                                string lov_qry_str = "select * from [" + ff_item.dbtablelov + "] ";
                                                                DataSet ds_lov = SQLServerDBConn.RunSelectQuery(lov_qry_str, new List<string> { }, new List<object> { });
                                                                if (ds_lov != null && ds_lov.Tables != null && ds_lov.Tables.Count == 1 && ds_lov.Tables[0].Rows.Count > 0)
                                                                {
                                                                    for (int dd = 0; dd < ds_lov.Tables[0].Rows.Count; dd++)
                                                                    {
                                                                        if (ff_item.lovvaluefield == "")
                                                                        {
                                                                            ff_item.lovvaluefield = "ID";
                                                                        }
                                                                        if (ff_item.dbcolumnreadlov == "")
                                                                        {
                                                                            ff_item.dbcolumnreadlov = "Name";
                                                                        }


                                                                        temp_sli_lst.Add(new SelectListItem() { Value = ds_lov.Tables[0].Rows[dd][ff_item.lovvaluefield].ToString().Trim(), Text = ds_lov.Tables[0].Rows[dd][ff_item.dbcolumnreadlov].ToString().Trim() });
                                                                    }
                                                                }

                                                                ff_item.sli_lst = temp_sli_lst;
                                                            }
                                                            catch (Exception ex)
                                                            { }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                if (did > 0 && !string.IsNullOrEmpty(f_item.dbtable)) ////fill data in form all fild on did bas
                                {
                                    try
                                    {
                                        if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 4, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 4, false, false, true, true)))
                                        {
                                            ChangeConnection(rees);
                                            ///get form all field data
                                            string qry_get_Data = " select * from " + f_item.dbtable + " where " + f_item.dbcolumnpk + "={0} ";
                                            DataSet ds_get_data = SQLServerDBConn.RunSelectQuery(qry_get_Data, new List<string> { "@id" }, new List<object> { did });
                                            if (ds_get_data != null && ds_get_data.Tables.Count > 0 && ds_get_data.Tables[0] != null && ds_get_data.Tables[0].Rows.Count == 1)
                                            {
                                                if (f_item.lst_FormPanel != null && f_item.lst_FormPanel.Count > 0)
                                                {
                                                    foreach (var dp_item in f_item.lst_FormPanel)
                                                    {
                                                        if (dp_item.lst_FormField != null && dp_item.lst_FormField.Count > 0)
                                                        {
                                                            foreach (var dff_item in dp_item.lst_FormField)
                                                            {
                                                                try
                                                                {
                                                                    if (dff_item.obj_FormFieldType != null && dff_item.obj_FormFieldType.xmlname != null && dff_item.obj_FormFieldType.xmlname == "boolean")
                                                                    {
                                                                        dff_item.boolvalue = DataSetUtil.RowBoolValue(ds_get_data, dff_item.dbcolumn, 0);
                                                                    }
                                                                    else
                                                                    {
                                                                        ////dff_item.defaultvalue = ds_get_data.Tables[0].Rows[0][dff_item.dbcolumn].ToString().Trim();
                                                                        dff_item.defaultvalue = DataSetUtil.RowStringValue(ds_get_data, dff_item.dbcolumn, 0);
                                                                    }
                                                                }
                                                                catch (Exception ex)
                                                                { }
                                                            }
                                                        }
                                                    }
                                                }
                                                if (clo == null || clo == 0)
                                                {
                                                    f_item.data_row_id = did;
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex) { }
                                }
                            }
                        }
                    }
                    else
                    {
                        TempData["message"] = "Wel Come";
                    }

                    ret.lst_FormCantrol = lst_fc;
                }
                catch (Exception ex)
                { }
                return View(ret);

            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(AppViewModel model, string btncmd)
        {

            if(Check_Login())
            {

                AppViewModel ret = new AppViewModel();
                int form_id = 0; string Data_id = "";
                try
                {
                    string datasourceid = GetDataSourceId(Convert.ToInt32(model.FormId));
                    var rees = GetConnectionString(datasourceid);

                    /// get all role and segmentid for login user 
                    List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                    ///this model check how many form are there
                    if(btncmd == "Submit" && model != null && model.lst_FormCantrol != null && model.lst_FormCantrol.Count > 0)
                    {
                        if (isValid(model, (int)model.FormId))
                        {
                            List<FormFieldViewModel> lst_temp_field = new List<FormFieldViewModel>();
                            DataSet ds_temp_field = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Field + "] where FormID = @FormID ", new List<string>() { "@FormID" }, new List<object>() { model.FormId });
                            if (ds_temp_field != null && ds_temp_field.Tables != null && ds_temp_field.Tables.Count > 0)
                            {
                                lst_temp_field = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_temp_field.Tables[0]);
                            }

                            foreach(var f_item in model.lst_FormCantrol)////and check one by one form
                            {
                                string tbl_name = "";
                                List<string> lst_tbl_column = new List<string>();
                                List<object> lst_tbl_value = new List<object>();
                                if (!string.IsNullOrEmpty(f_item.dbtable))
                                {
                                    tbl_name = f_item.dbtable;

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
                                                    var obj_formfield = (from ff in lst_temp_field
                                                                         where ff.ID == ff_item.ID
                                                                         select ff).FirstOrDefault();

                                                    ff_item.lst_Flags = new List<int>();
                                                    if (obj_formfield.Flags != null)
                                                    {
                                                        ff_item.lst_Flags = GenericFunctions.getBinaryFlag((int)obj_formfield.Flags);
                                                    }
                                                    if (!ff_item.lst_Flags.Contains(2))
                                                    {
                                                        if (ff_item.obj_FormFieldType != null && ff_item.obj_FormFieldType.xmlname != null && ff_item.obj_FormFieldType.xmlname == "boolean")
                                                        {
                                                            lst_tbl_column.Add(ff_item.dbcolumn);
                                                            lst_tbl_value.Add(ff_item.boolvalue);
                                                        }
                                                        else if (ff_item.File != null)
                                                        {

                                                            string temp_filename = DateTime.Now.Ticks + "_" + ff_item.File.FileName.Replace("  ", " ").Replace(" ", "_").Replace("-", "_").Replace("+", "_");

                                                            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\UploadedFiles\\" + tbl_name);

                                                            if (!Directory.Exists(path))
                                                            {
                                                                Directory.CreateDirectory(path);
                                                            }

                                                            path = Path.Combine(path, temp_filename);

                                                            using (var stream = new FileStream(path, FileMode.Create))
                                                            {
                                                                ff_item.File.CopyTo(stream);
                                                            }
                                                            lst_tbl_column.Add(ff_item.dbcolumn);
                                                            lst_tbl_value.Add(temp_filename);
                                                        }
                                                        else
                                                        {
                                                            lst_tbl_column.Add(ff_item.dbcolumn);
                                                            if (!string.IsNullOrEmpty(ff_item.defaultvalue))
                                                            {
                                                                lst_tbl_value.Add(ff_item.defaultvalue);
                                                            }
                                                            else
                                                            {
                                                                lst_tbl_value.Add("");
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                if(!string.IsNullOrEmpty(tbl_name) && lst_tbl_column.Count > 0 && lst_tbl_value.Count > 0)
                                {
                                    try
                                    {
                                        List<string> lst_tbl_key = new List<string>();
                                        ChangeConnection(rees);
                                        if (f_item.data_row_id > 0)
                                        {
                                            if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 8, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 8, false, false, true, true)))
                                            {
                                                lst_tbl_key = MargeStringInFrontOfAllDataInStringList("@", lst_tbl_column);
                                                long insert_ID = 0;

                                                string temp_col_key = "";
                                                for (int t = 0; t < lst_tbl_column.Count; t++)
                                                {
                                                    temp_col_key += "," + lst_tbl_column[t] + " = @" + lst_tbl_column[t].Trim();
                                                }

                                                string qurey_Str = " update " + tbl_name + " set " + temp_col_key.Trim().Trim(',') + " where " + f_item.dbcolumnpk + "=" + f_item.data_row_id + " ";
                                                SQLServerDBConn.RunUpdateQuery(qurey_Str, lst_tbl_key, lst_tbl_value);

                                                TempData["message"] = "Update Successfully";
                                            }
                                            else
                                            {
                                                TempData["alert"] = "access denied";
                                            }
                                        }
                                        else
                                        {
                                            if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 2, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 2, false, false, true, true)))
                                            {
                                                lst_tbl_key = MargeStringInFrontOfAllDataInStringList("@", lst_tbl_column);
                                                long insert_ID = 0;

                                                string qurey_Str = "insert into " + tbl_name + " ( " + string.Join(',', lst_tbl_column) + " ) VALUES( " + string.Join(',', lst_tbl_key) + " ) ";
                                                insert_ID = SQLServerDBConn.RunInsertQuery(qurey_Str, lst_tbl_key, lst_tbl_value, true);
                                                if (insert_ID > 0)
                                                {
                                                    TempData["message"] = "Create Successfully";
                                                }
                                            }
                                            else
                                            {
                                                TempData["alert"] = "access denied";
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    { TempData["error"] = ex.Message; }
                                }
                            }
                        }
                        else
                        {
                            return Redirect("~/Home/Index?id=" + model.FormId);
                        }
                    }
                    else
                    {
                        if (model != null && model.lst_FormCantrol != null && model.lst_FormCantrol.Count > 0)
                        {
                            form_id = (int)model.lst_FormCantrol[0].ID;
                        }
                        return Redirect("~/Home/Index?id=" + model.FormId);
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return Redirect("~/Home/Index?id=" + model.FormId);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult DataView(int id, int? sid)
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();
                try
                {
                    ret.lst_sli = new List<SelectListItem>() { new SelectListItem { Value = "Excel", Text = "Excel" }, new SelectListItem() { Value = "SQL", Text = "SQL" }, new SelectListItem { Value = "Json", Text = "Json" }, new SelectListItem { Value = "CSV", Text = "CSV" }, new SelectListItem { Value = "XML", Text = "XML" } };

                    int formid = id;
                    if (formid > 0)
                    {
                        ret.FormId = formid;
                        ret.Defult_form_id = formid;

                        ret.lst_dt_view = new List<DataTable>();

                        ret.lst_Form_SideBar = new List<FormCantrolViewModel>();

                        List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                        List<DataViewActionViewModel> lst_DataViewAction = new List<DataViewActionViewModel>();


                        /// get all role and segmentid for login user 
                        List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                        string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                        DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                        lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                        if (lst_fc != null && lst_fc.Count > 0)
                        {
                            ret.lst_DataViewAction = new List<DataViewActionViewModel>();
                            foreach (var f_item in lst_fc)
                            {
                                if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, false, false, true, true)))
                                {
                                    f_item.lst_FormField = new List<FormFieldViewModel>();

                                    ///get user created column
                                    List<FormFieldViewModel> lst_ff = new List<FormFieldViewModel>();
                                    List<FormFieldViewModel> lst_ff_temp = new List<FormFieldViewModel>();

                                    // string ColumnName = "id";
                                    string ColumnName = GetPrimarykey(formid);
                                    ret.AppPrimaryKey = GetPrimarykey(formid);
                                    DataSet ds_ff = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Field + " where FormID={0} ", new List<string> { "@FormID" }, new List<object> { formid });
                                    if (ds_ff != null & ds_ff.Tables.Count == 1)
                                    {
                                        lst_ff = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ff.Tables[0]);
                                        if (lst_ff != null && lst_ff.Count > 0)
                                        {
                                            for (int tn = 0; tn < lst_ff.Count; tn++)
                                            {
                                                lst_ff[tn].lst_Flags = new List<int>();

                                                if (lst_ff[tn].Flags != null)
                                                { lst_ff[tn].lst_Flags = GenericFunctions.getBinaryFlag(Convert.ToInt32(lst_ff[tn].Flags)); }

                                                if (lst_ff[tn].lst_Flags.Contains(8)) ////check in flage - Show in Items List
                                                {
                                                    if (ColumnName == "")
                                                    {
                                                        ColumnName = lst_ff[tn].dbcolumn;
                                                    }
                                                    else
                                                    {
                                                        ColumnName += "," + lst_ff[tn].dbcolumn;
                                                    }
                                                    lst_ff_temp.Add(lst_ff[tn]);
                                                }
                                            }
                                        }
                                    }
                                    lst_ff = lst_ff_temp;
                                    if (string.IsNullOrEmpty(ColumnName))
                                    {
                                        ColumnName = "*";
                                    }

                                    if (!string.IsNullOrEmpty(f_item.dbtable))
                                    {
                                        ret.DEfult_ColumnName = ColumnName;
                                        ret.Defult_TableName = f_item.dbtable;


                                        var con = GetConnectionString(f_item.DataSourceId.ToString());
                                        ChangeConnection(con);

                                        string data_qry_str = "select  " + ColumnName.Trim().Trim(',') + "  from " + f_item.dbtable + "  ";
                                        DataSet ds_data = SQLServerDBConn.RunSelectQuery(data_qry_str);
                                        if (ds_data != null && ds_data.Tables != null && ds_data.Tables.Count > 0)
                                        {
                                            ret.lst_dt_view.Add(ds_data.Tables[0]);
                                        }
                                        ChangeConnection("");
                                    }


                                    ///fill model for hidden column detail
                                    if (lst_ff != null && lst_ff.Count > 0)
                                    {
                                        foreach (var ff_item in lst_ff)
                                        {

                                            ////get fild type by field id
                                            ff_item.obj_FormFieldType = new FormFieldTypeViewModel();
                                            string fft_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_FieldType + "] where id={0} ";
                                            DataSet ds_fftc = SQLServerDBConn.RunSelectQuery(fft_qry_str, new List<string> { "@id" }, new List<object> { ff_item.TypeID });

                                            List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                                            lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_fftc.Tables[0]);

                                            if (lst_FormFieldType != null && lst_FormFieldType.Count > 0)
                                            {
                                                ff_item.obj_FormFieldType = lst_FormFieldType.FirstOrDefault();
                                            }
                                        }
                                        f_item.lst_FormField = lst_ff;
                                    }

                                    if (sid != null && sid > 0)
                                    {
                                        f_item.obj_DataViewQuery = new DataViewQueryViewModel();
                                        DataSet ds_DataViewQuery = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQuery + " where QueryID={0}", new List<string>() { "@ViewID" }, new List<object>() { sid });
                                        if (ds_DataViewQuery != null && ds_DataViewQuery.Tables != null && ds_DataViewQuery.Tables.Count > 0)
                                        {

                                            List<DataViewQueryViewModel> lst_DataViewQuery = GenericFunctions.ConvertDataTable<DataViewQueryViewModel>(ds_DataViewQuery.Tables[0]);

                                            if (lst_DataViewQuery != null && lst_DataViewQuery.Count == 1)
                                            {
                                                f_item.obj_DataViewQuery = lst_DataViewQuery.FirstOrDefault();
                                            }

                                        }

                                    }


                                    /// get from data view actions
                                    if (f_item != null && f_item.ID > 0)
                                    {
                                        DataSet ds_DataViewAction = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ViewID={0} order by ActionOrder", new List<string>() { "@ViewID" }, new List<object>() { f_item.ID });

                                        if (ds_DataViewAction != null && ds_DataViewAction.Tables != null && ds_DataViewAction.Tables.Count > 0)
                                        {
                                            lst_DataViewAction = GenericFunctions.ConvertDataTable<DataViewActionViewModel>(ds_DataViewAction.Tables[0]);

                                            if (lst_DataViewAction != null && lst_DataViewAction.Count > 0)
                                            {
                                                foreach (var dva_item in lst_DataViewAction)
                                                {
                                                    if ((Check_RolePermissions(lst_role, dva_item.PermissionSegmentID != null ? (int)dva_item.PermissionSegmentID : 0, 1, true, true, false, false) && Check_RolePermissions(lst_role, dva_item.PermissionSegmentID != null ? (int)dva_item.PermissionSegmentID : 0, 32, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, dva_item.PermissionSegmentID != null ? (int)dva_item.PermissionSegmentID : 0, 1, false, false, true, true) && Check_RolePermissions(lst_role, dva_item.PermissionSegmentID != null ? (int)dva_item.PermissionSegmentID : 0, 32, false, false, true, true)))
                                                    {
                                                        ret.lst_DataViewAction.Add(dva_item);
                                                    }
                                                }
                                            }
                                        }

                                        List<DataViewActionParameterViewModel> lst_DataViewActionParameter = new List<DataViewActionParameterViewModel>();
                                        DataSet ds_DataViewActionParameter = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " where ViewID={0} order by ParamOrder", new List<string>() { "@ViewID" }, new List<object>() { f_item.ID });
                                        if (ds_DataViewActionParameter != null && ds_DataViewActionParameter.Tables != null && ds_DataViewActionParameter.Tables.Count > 0)
                                        {
                                            lst_DataViewActionParameter = GenericFunctions.ConvertDataTable<DataViewActionParameterViewModel>(ds_DataViewActionParameter.Tables[0]);
                                        }

                                        if (ret.lst_DataViewAction != null && ret.lst_DataViewAction.Count > 0 && lst_DataViewActionParameter != null && lst_DataViewActionParameter.Count > 0)
                                        {
                                            foreach (var dva_item in ret.lst_DataViewAction)
                                            {
                                                dva_item.lst_DataViewActionParameter = new List<DataViewActionParameterViewModel>();
                                                dva_item.lst_DataViewActionParameter = (from dvap in lst_DataViewActionParameter
                                                                                        where dvap.ActionID == dva_item.ActionID
                                                                                        select dvap).ToList();

                                            }
                                        }
                                    }
                                }
                            }

                            ret.lst_Form_SideBar = lst_fc;

                        }

                        // code for Email Setting........
                        ret.lst_Email = new List<EmailSettingsViewModel>();
                        DataSet ds_EmailSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_EmailSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { 2 });
                        if (ds_EmailSetting != null && ds_EmailSetting.Tables != null && ds_EmailSetting.Tables.Count > 0)
                        {
                            ret.lst_Email = GenericFunctions.ConvertDataTable<EmailSettingsViewModel>(ds_EmailSetting.Tables[0]);
                        }

                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }
        [HttpPost]
        public async Task<IActionResult> DataView(AppViewModel model, string btncmd) /// jqurey server side paggination
        {
            if (Check_Login())
            {

                /// get all role and segmentid for login user 
                List<RolePermissionsViewModel> lst_role = getRolePermissions(0);


                if (model != null && model.Defult_form_id != null && btncmd != null)
                {
                    AppViewModel ret = new AppViewModel();

                    ret.lst_FormCantrol = new List<FormCantrolViewModel>();
                    if (model != null && model.lst_FormCantrol != null && model.lst_FormCantrol.Count > 0)
                    {
                        ret.lst_FormCantrol = model.lst_FormCantrol;
                    }

                    if (btncmd == "Search")
                    {
                        try
                        {
                            ret.lst_sli = new List<SelectListItem>() { new SelectListItem { Value = "Excel", Text = "Excel" }, new SelectListItem() { Value = "SQL", Text = "SQL" }, new SelectListItem { Value = "Json", Text = "Json" }, new SelectListItem { Value = "CSV", Text = "CSV" }, new SelectListItem { Value = "XML", Text = "XML" } };

                            int formid = (int)model.Defult_form_id;
                            if (formid > 0)
                            {
                                ret.FormId = formid;
                                ret.Defult_form_id = formid;

                                ret.lst_dt_view = new List<DataTable>();

                                List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                                string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                                DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                                lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                                ret.lst_DataViewAction = new List<DataViewActionViewModel>();

                                if (lst_fc != null && lst_fc.Count > 0)
                                {
                                    foreach (var f_item in lst_fc)
                                    {
                                        if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, false, false, true, true)))
                                        {
                                            ///get user created column
                                            List<FormFieldViewModel> lst_ff = new List<FormFieldViewModel>();
                                            List<FormFieldViewModel> lst_ff_temp = new List<FormFieldViewModel>();

                                            // string ColumnName = "id";
                                            string ColumnName = GetPrimarykey(formid);
                                            ret.AppPrimaryKey = ColumnName;
                                            DataSet ds_ff = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Field + " where FormID={0} ", new List<string> { "@FormID" }, new List<object> { formid });
                                            if (ds_ff != null & ds_ff.Tables.Count == 1)
                                            {
                                                lst_ff = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ff.Tables[0]);
                                                if (lst_ff != null && lst_ff.Count > 0)
                                                {
                                                    for (int tn = 0; tn < lst_ff.Count; tn++)
                                                    {
                                                        lst_ff[tn].lst_Flags = new List<int>();

                                                        if (lst_ff[tn].Flags != null)
                                                        { lst_ff[tn].lst_Flags = GenericFunctions.getBinaryFlag(Convert.ToInt32(lst_ff[tn].Flags)); }

                                                        if (lst_ff[tn].lst_Flags.Contains(8)) ////check in flage - Show in Items List
                                                        {
                                                            if (ColumnName == "")
                                                            {
                                                                ColumnName = lst_ff[tn].dbcolumn;
                                                            }
                                                            else
                                                            {
                                                                ColumnName += "," + lst_ff[tn].dbcolumn;
                                                            }
                                                            lst_ff_temp.Add(lst_ff[tn]);
                                                        }
                                                    }
                                                }
                                            }
                                            lst_ff = lst_ff_temp;

                                            if (string.IsNullOrEmpty(ColumnName))
                                            {
                                                ColumnName = "*";
                                            }

                                            if (!string.IsNullOrEmpty(f_item.dbtable))
                                            {
                                                ret.DEfult_ColumnName = ColumnName;
                                                var con = GetConnectionString(f_item.DataSourceId.ToString());
                                                ChangeConnection(con);
                                                string data_qry_str = "select  " + ColumnName.Trim().Trim(',') + "  from " + f_item.dbtable + "  ";
                                                DataSet ds_data = SQLServerDBConn.RunSelectQuery(data_qry_str);
                                                if (ds_data != null && ds_data.Tables != null && ds_data.Tables.Count > 0)
                                                {
                                                    ret.lst_dt_view.Add(ds_data.Tables[0]);
                                                }
                                                ChangeConnection("");
                                            }


                                            ///fill model for hidden column detail
                                            if (lst_ff != null && lst_ff.Count > 0)
                                            {
                                                foreach (var ff_item in lst_ff)
                                                {

                                                    ////get fild type by field id
                                                    ff_item.obj_FormFieldType = new FormFieldTypeViewModel();
                                                    string fft_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_FieldType + "] where id={0} ";
                                                    DataSet ds_fftc = SQLServerDBConn.RunSelectQuery(fft_qry_str, new List<string> { "@id" }, new List<object> { ff_item.TypeID });

                                                    List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                                                    lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_fftc.Tables[0]);

                                                    if (lst_FormFieldType != null && lst_FormFieldType.Count > 0)
                                                    {
                                                        ff_item.obj_FormFieldType = lst_FormFieldType.FirstOrDefault();
                                                    }
                                                }
                                                f_item.lst_FormField = lst_ff;
                                            }

                                            List<DataViewActionViewModel> lst_DataViewAction = new List<DataViewActionViewModel>();
                                            /// get from data view actions
                                            if (f_item != null && f_item.ID > 0)
                                            {
                                                DataSet ds_DataViewAction = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ViewID={0} order by ActionOrder", new List<string>() { "@ViewID" }, new List<object>() { f_item.ID });
                                                if (ds_DataViewAction != null && ds_DataViewAction.Tables != null && ds_DataViewAction.Tables.Count > 0)
                                                {
                                                    lst_DataViewAction = GenericFunctions.ConvertDataTable<DataViewActionViewModel>(ds_DataViewAction.Tables[0]);

                                                    if (lst_DataViewAction != null && lst_DataViewAction.Count > 0)
                                                    {
                                                        foreach (var dva_item in lst_DataViewAction)
                                                        {
                                                            if (Check_RolePermissions(lst_role, dva_item.PermissionSegmentID != null ? (int)dva_item.PermissionSegmentID : 0, 1, true, true, false, false) && Check_RolePermissions(lst_role, dva_item.PermissionSegmentID != null ? (int)dva_item.PermissionSegmentID : 0, 32, true, true, false, false))
                                                            {
                                                                ret.lst_DataViewAction.Add(dva_item);
                                                            }
                                                        }
                                                    }
                                                }

                                                List<DataViewActionParameterViewModel> lst_DataViewActionParameter = new List<DataViewActionParameterViewModel>();
                                                DataSet ds_DataViewActionParameter = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " where ViewID={0} order by ParamOrder ", new List<string>() { "@ViewID" }, new List<object>() { f_item.ID });
                                                if (ds_DataViewActionParameter != null && ds_DataViewActionParameter.Tables != null && ds_DataViewActionParameter.Tables.Count > 0)
                                                {
                                                    lst_DataViewActionParameter = GenericFunctions.ConvertDataTable<DataViewActionParameterViewModel>(ds_DataViewActionParameter.Tables[0]);
                                                }

                                                if (ret.lst_DataViewAction != null && ret.lst_DataViewAction.Count > 0 && lst_DataViewActionParameter != null && lst_DataViewActionParameter.Count > 0)
                                                {
                                                    foreach (var dva_item in ret.lst_DataViewAction)
                                                    {
                                                        dva_item.lst_DataViewActionParameter = new List<DataViewActionParameterViewModel>();
                                                        dva_item.lst_DataViewActionParameter = (from dvap in lst_DataViewActionParameter
                                                                                                where dvap.ActionID == dva_item.ActionID
                                                                                                select dvap).ToList();
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                                ret.lst_Form_SideBar = lst_fc;
                            }
                        }
                        catch (Exception ex)
                        { TempData["error"] = ex.Message; }
                        return View(ret);
                    }
                    else if (btncmd == "Export")
                    {
                        try
                        {
                            int formid = (int)model.Defult_form_id;
                            if (formid > 0)
                            {
                                ret.Defult_form_id = formid;

                                ret.lst_dt_view = new List<DataTable>();

                                List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                                string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                                DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                                lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                                if (lst_fc != null && lst_fc.Count > 0)
                                {
                                    foreach (var f_item in lst_fc)
                                    {
                                        ///get user created column
                                        List<FormFieldViewModel> lst_ff = new List<FormFieldViewModel>();
                                        //string ColumnName = "id";
                                        string ColumnName = GetPrimarykey(formid);
                                        DataSet ds_ff = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Field + " where FormID={0} ", new List<string> { "@FormID" }, new List<object> { formid });
                                        if (ds_ff != null & ds_ff.Tables.Count == 1)
                                        {
                                            lst_ff = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ff.Tables[0]);
                                            if (lst_ff != null && lst_ff.Count > 0)
                                            {
                                                for (int tn = 0; tn < lst_ff.Count; tn++)
                                                {
                                                    if (ColumnName == "")
                                                    {
                                                        ColumnName = lst_ff[tn].dbcolumn;
                                                    }
                                                    else
                                                    {
                                                        ColumnName += "," + lst_ff[tn].dbcolumn;
                                                    }
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(ColumnName))
                                        {
                                            ColumnName = "*";
                                        }

                                        if (!string.IsNullOrEmpty(f_item.dbtable))
                                        {
                                            ret.DEfult_ColumnName = ColumnName;
                                            var con = GetConnectionString(f_item.DataSourceId.ToString());
                                            ChangeConnection(con);

                                            string data_qry_str = "select  " + ColumnName.Trim().Trim(',') + "  from " + f_item.dbtable + " order by " + f_item.dbcolumnpk + " ";
                                            DataSet ds_data = SQLServerDBConn.RunSelectQuery(data_qry_str);
                                            ChangeConnection("");
                                            if (ds_data != null && ds_data.Tables != null && ds_data.Tables.Count > 0)
                                            {
                                                ret.lst_dt_view.Add(ds_data.Tables[0]);

                                                if (model.Select_Export_Type == "Excel")
                                                {
                                                    string Ex_FileName = DateTime.Now.Ticks + ".xlsx";

                                                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\UploadedFiles", Ex_FileName);
                                                    path = FileExport.ExcelExport(ds_data.Tables[0], path);

                                                    TempData["filedownload"] = "/UploadedFiles/" + Ex_FileName;
                                                }
                                                else if (model.Select_Export_Type == "SQL")
                                                {
                                                    string Ex_FileName = DateTime.Now.Ticks + ".txt";

                                                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\UploadedFiles", Ex_FileName);

                                                    path = SQLServerDBConn.GetDataBaseBakup(path, f_item.dbtable);

                                                    TempData["filedownload"] = "/UploadedFiles/" + Ex_FileName;
                                                }
                                                else if (model.Select_Export_Type == "Json")
                                                {
                                                    string Ex_FileName = DateTime.Now.Ticks + ".json";
                                                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\UploadedFiles", Ex_FileName);
                                                    string str = DataTableToJSONWithJSONNet(ds_data.Tables[0]);
                                                    path = FileExport.JsonExport(str, path);
                                                    TempData["filedownload"] = "/UploadedFiles/" + Ex_FileName;

                                                }
                                                else if (model.Select_Export_Type == "CSV")
                                                {
                                                    string Ex_FileName = DateTime.Now.Ticks + ".csv";
                                                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\UploadedFiles", Ex_FileName);

                                                    path = FileExport.CSVExport(ds_data.Tables[0], path);
                                                    string str = DataTableToJSONWithJSONNet(ds_data.Tables[0]);
                                                    TempData["filedownload"] = "/UploadedFiles/" + Ex_FileName;
                                                }
                                                else if (model.Select_Export_Type == "XML")
                                                {
                                                    string Ex_FileName = DateTime.Now.Ticks + ".xml";
                                                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\UploadedFiles", Ex_FileName);

                                                    path = FileExport.XMLExport(ds_data.Tables[0], path);
                                                    string str = DataTableToJSONWithJSONNet(ds_data.Tables[0]);
                                                    TempData["filedownload"] = "/UploadedFiles/" + Ex_FileName;
                                                }


                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        { TempData["error"] = ex.Message; }
                        return RedirectToAction("DataView", new { id = model.FormId });
                    }
                    return RedirectToAction("DataView", new { id = model.FormId });
                }
                else
                {
                    List<dynamic> ret = new List<dynamic>();
                    try
                    {
                        var draw = HttpContext.Request.Form["draw"].FirstOrDefault();

                        // Skip number of Rows count  
                        var start = Request.Form["start"].FirstOrDefault();

                        // Paging Length 10,20  
                        var length = Request.Form["length"].FirstOrDefault();

                        // Sort Column Name  
                        var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();

                        // Sort Column Direction (asc, desc)  
                        var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();

                        // Search Value from (Search box)  
                        var searchValue = Request.Form["search[value]"].FirstOrDefault();

                        //Paging Size (10, 20, 50,100)  
                        int pageSize = length != null ? Convert.ToInt32(length) : 0;

                        int skip = start != null ? Convert.ToInt32(start) : 0;

                        int recordsTotal = 0;

                        var Searchpr = Request.Form["Searchpr"].FirstOrDefault();

                        int formid = 0;
                        int colcount = 0;


                        List<string> lstKey = new List<string>();
                        List<object> lstValue = new List<object>();
                        string dataviewqry = "";
                        try
                        {
                            List<Dictionary<string, string>> dict = JsonStringToDictionary(Searchpr.ToString());

                            if (dict != null && dict.Count > 0)
                            {
                                if (dict[0]["keyname"] != null && dict[0]["searchval"] != null)
                                {
                                    formid = Convert.ToInt32(dict[0]["keyname"]);
                                    colcount = Convert.ToInt32(dict[0]["searchval"]);
                                    dataviewqry = dict[0]["dataviewqry"].ToString().Trim();
                                }
                                if (dict.Count > 1)
                                {
                                    for (int cs = 0; cs < dict.Count; cs++)
                                    {
                                        if (cs > 0 && dict[cs]["keyname"] != null && dict[cs]["searchval"] != null && dict[cs]["keyname"].Trim() != "" && dict[cs]["searchval"].Trim() != "")
                                        {
                                            lstKey.Add(dict[cs]["keyname"].Trim());
                                            lstValue.Add("%" + dict[cs]["searchval"].Trim() + "%");
                                        }
                                    }

                                }
                            }
                        }
                        catch (Exception ex) { }

                        if (formid > 0)
                        {


                            try
                            {
                                for (int p = 0; p < colcount; p++)
                                {
                                    string dkey = Request.Form["columns[" + p + "][name]"].FirstOrDefault();
                                    string dvalue = Request.Form["columns[" + p + "][search][value]"].FirstOrDefault();
                                    if (!string.IsNullOrEmpty(dvalue))
                                    {
                                        lstKey.Add(dkey.Trim());
                                        lstValue.Add("%" + dvalue.Trim() + "%");
                                    }
                                }
                            }
                            catch (Exception ex) { TempData["error"] = ex.Message; }


                            List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                            string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                            DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                            lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                            if (lst_fc != null && lst_fc.Count > 0)
                            {
                                foreach (var f_item in lst_fc)
                                {
                                    if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, true, true, false, false) || Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 4, true, true, false, false)) || ((f_item.UserID != null && f_item.UserID == login_User_ID) && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, false, false, true, true) || Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 4, false, false, true, true)))
                                    {

                                        ///get user created column
                                        List<FormFieldViewModel> lst_ff = new List<FormFieldViewModel>();
                                        //string ColumnName = "id";
                                        string ColumnName = GetPrimarykey(formid);
                                        DataSet ds_ff = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Field + " where FormID={0} ", new List<string> { "@FormID" }, new List<object> { formid });
                                        if (ds_ff != null & ds_ff.Tables.Count == 1)
                                        {
                                            lst_ff = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ff.Tables[0]);
                                            if (lst_ff != null && lst_ff.Count > 0)
                                            {
                                                for (int tn = 0; tn < lst_ff.Count; tn++)
                                                {
                                                    if (ColumnName == "")
                                                    {
                                                        ColumnName = lst_ff[tn].dbcolumn;
                                                    }
                                                    else
                                                    {
                                                        ColumnName += "," + lst_ff[tn].dbcolumn;
                                                    }
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(ColumnName))
                                        {
                                            ColumnName = "*";
                                        }

                                        if (!string.IsNullOrEmpty(f_item.dbtable))
                                        {
                                            try
                                            {
                                                var con = GetConnectionString(f_item.DataSourceId.ToString());
                                                ChangeConnection(con);
                                                string data_qry_str = "select  " + ColumnName.Trim().Trim(',') + "  from " + f_item.dbtable + "  ";
                                                data_qry_str += " where 1=1 ";

                                                if (dataviewqry.Trim() != "")
                                                {
                                                    //dataviewqry
                                                    data_qry_str += " and " + dataviewqry;
                                                }

                                                List<string> lstTempKey = new List<string>();

                                                if (lstKey != null && lstValue != null && lstKey.Count > 0 && lstValue.Count > 0)
                                                {
                                                    lstTempKey = MargeStringInFrontOfAllDataInStringList("@", lstKey);
                                                    if (lstTempKey != null && lstTempKey.Count > 0)
                                                    {
                                                        for (int lt = 0; lt < lstTempKey.Count; lt++)
                                                        {
                                                            data_qry_str += " and " + lstKey[lt] + " like " + lstTempKey[lt];
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    lstTempKey = new List<string>();
                                                    lstKey = new List<string>();
                                                    lstValue = new List<object>();
                                                }

                                                if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection))
                                                {
                                                    data_qry_str += " order by " + sortColumn + " " + sortColumnDirection;
                                                }
                                                DataSet ds_data = SQLServerDBConn.RunSelectQuery(data_qry_str, lstTempKey, lstValue);
                                                ChangeConnection("");
                                                DataTable temp_dt = new DataTable();

                                                if (ds_data != null && ds_data.Tables != null && ds_data.Tables.Count > 0)
                                                {
                                                    temp_dt = ds_data.Tables[0];
                                                    if (!string.IsNullOrEmpty(searchValue))
                                                    {
                                                        temp_dt = GenericFunctions.search_in_all_columns(temp_dt, searchValue);
                                                    }
                                                    ret = GenericFunctions.ConvertDataTableToDynamicList(temp_dt);
                                                }
                                            }
                                            catch (Exception ex) { TempData["error"] = ex.Message; }
                                        }
                                    }
                                }
                            }
                        }


                        //total number of rows counts   
                        recordsTotal = ret.Count;

                        //Paging   
                        var data = ret.Skip(skip).Take(pageSize).ToList();
                        //Returning Json Data  
                        return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });

                    }
                    catch (Exception ex)
                    { TempData["error"] = ex.Message; }
                    return View(ret);
                }
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult CustomSearch(int? id)
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();
                try
                {
                    if (id > 0)
                    {
                        int formid = (int)id;
                        ret.FormId = formid;
                        ret.Defult_form_id = formid;
                        ret.lst_FormCantrol = new List<FormCantrolViewModel>();

                        ///get form by id form id
                        List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                        /// get all role and segmentid for login user 
                        List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                        string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                        DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                        lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                        if (lst_fc != null && lst_fc.Count > 0)
                        {

                            foreach (var f_item in lst_fc)
                            {
                                if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, true, true, false, false)) || (f_item.UserID != null && f_item.UserID == login_User_ID && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, false, false, true, true)))
                                {
                                    ////get field by panel id
                                    string ff_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_Field + "] where Formid={0} order by fpos ";
                                    DataSet ds_ffc = SQLServerDBConn.RunSelectQuery(ff_qry_str, new List<string> { "@Formid" }, new List<object> { f_item.ID });
                                    f_item.lst_FormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ffc.Tables[0]);

                                    if (f_item.lst_FormField != null && f_item.lst_FormField.Count > 0)
                                    {
                                        foreach (var ff_item in f_item.lst_FormField)
                                        {
                                            ff_item.lst_Flags = new List<int>();
                                            if (ff_item.Flags != null)
                                            {
                                                ff_item.lst_Flags = GenericFunctions.getBinaryFlag((int)ff_item.Flags);
                                            }

                                            ff_item.widthClass = "col-lg-4";////   GetBootstrapColClass(ff_item.width.ToString(), "lg");

                                            ////get fild type by field id
                                            ff_item.obj_FormFieldType = new FormFieldTypeViewModel();
                                            string fft_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_FieldType + "] where id={0} ";
                                            DataSet ds_fftc = SQLServerDBConn.RunSelectQuery(fft_qry_str, new List<string> { "@id" }, new List<object> { ff_item.TypeID });

                                            List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                                            lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_fftc.Tables[0]);
                                            if (lst_FormFieldType != null && lst_FormFieldType.Count == 1)
                                            {
                                                ff_item.obj_FormFieldType = lst_FormFieldType[0];

                                                ff_item.cssclassreq = "";
                                                ///check drop down value
                                                if (ff_item.obj_FormFieldType.xmlname == "lov" && !string.IsNullOrEmpty(ff_item.dbtablelov))
                                                {
                                                    try
                                                    {
                                                        ff_item.sli_lst = new List<SelectListItem>();

                                                        List<SelectListItem> temp_sli_lst = new List<SelectListItem>();
                                                        //// check list of value and bind in sli_lst to fill dropdown
                                                        string lov_qry_str = "select * from [" + ff_item.dbtablelov + "] ";
                                                        DataSet ds_lov = SQLServerDBConn.RunSelectQuery(lov_qry_str, new List<string> { }, new List<object> { });
                                                        if (ds_lov != null && ds_lov.Tables != null && ds_lov.Tables.Count == 1 && ds_lov.Tables[0].Rows.Count > 0)
                                                        {
                                                            for (int dd = 0; dd < ds_lov.Tables[0].Rows.Count; dd++)
                                                            {
                                                                temp_sli_lst.Add(new SelectListItem() { Value = ds_lov.Tables[0].Rows[dd]["id"].ToString().Trim(), Text = ds_lov.Tables[0].Rows[dd]["name"].ToString().Trim() });
                                                            }
                                                        }

                                                        ff_item.sli_lst = temp_sli_lst;
                                                    }
                                                    catch (Exception ex)
                                                    { }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        ret.lst_FormCantrol = lst_fc;
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult CustomSelections(int? id)
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();
                ret.lst_FormCantrol = new List<FormCantrolViewModel>();
                List<DataViewQueryGroupViewModel> lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();
                try
                {
                    if (id > 0)
                    {

                        /// get all role and segmentid for login user 
                        List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                        ///get form by id form id
                        string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                        DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { id });
                        ret.lst_FormCantrol = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                        if (ret.lst_FormCantrol != null && ret.lst_FormCantrol.Count > 0)
                        {

                            lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();
                            if ((Check_RolePermissions(lst_role, ret.lst_FormCantrol[0].PermissionSegmentID != null ? (int)ret.lst_FormCantrol[0].PermissionSegmentID : 0, 1, true, true, false, false)) || (ret.lst_FormCantrol[0].UserID != null && ret.lst_FormCantrol[0].UserID == login_User_ID && Check_RolePermissions(lst_role, ret.lst_FormCantrol[0].PermissionSegmentID != null ? (int)ret.lst_FormCantrol[0].PermissionSegmentID : 0, 1, false, false, true, true)))
                            {

                                DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where ViewID={0} order by GroupOrder", new List<string>() { "@ViewID" }, new List<object>() { id });
                                if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                                {
                                    lst_DataViewQueryGroup = GenericFunctions.ConvertDataTable<DataViewQueryGroupViewModel>(ds_DataViewQueryGroup.Tables[0]);

                                    ret.FormId = id;
                                    ret.Defult_form_id = id;
                                }

                                DataSet ds_DataViewQuery = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQuery + " where ViewID={0} order by QueryOrder", new List<string>() { "@ViewID" }, new List<object>() { id });
                                if (ds_DataViewQuery != null && ds_DataViewQuery.Tables != null && ds_DataViewQuery.Tables.Count > 0)
                                {
                                    List<DataViewQueryListViewModel> lst_DataViewQuery = GenericFunctions.ConvertDataTable<DataViewQueryListViewModel>(ds_DataViewQuery.Tables[0]);
                                    if (lst_DataViewQueryGroup != null && lst_DataViewQueryGroup.Count > 0 && lst_DataViewQuery != null && lst_DataViewQuery.Count > 0)
                                    {
                                        foreach (var qg_item in lst_DataViewQueryGroup)
                                        {
                                            qg_item.lst_DataViewQuery = new List<DataViewQueryListViewModel>();
                                            qg_item.lst_DataViewQuery = (from q in lst_DataViewQuery
                                                                         where q.QueryGroupID == qg_item.QueryGroupID && q.ViewID == qg_item.ViewID
                                                                         select q).ToList();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                ret.FormId = id;
                                ret.Defult_form_id = id;
                            }
                            ret.lst_FormCantrol[0].lst_DataViewQueryGroup = lst_DataViewQueryGroup;
                        }
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult Allform()
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();
                try
                {
                    ret.lst_Form_SideBar = new List<FormCantrolViewModel>();

                    List<RolePermissionsViewModel> lst_RolePermissions = getRolePermissions(0);
                    if(lst_RolePermissions != null && lst_RolePermissions.Count > 0)
                    {
                        string fc_qry_str_SideBar = "select * from " + CommonClass.ConstantValue.tbl_Form + " where PermissionSegmentID in (" + string.Join(",", (from r in lst_RolePermissions select r.SegmentID).ToArray()) + ")";
                        DataSet ds_fc_SideBar = SQLServerDBConn.RunSelectQuery(fc_qry_str_SideBar, new List<string> { }, new List<object> { });
                        ret.lst_FormCantrol = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc_SideBar.Tables[0]);
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }

                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }

        public IActionResult View(int id, int? did)
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();
                try
                {

                    int formid = id;
                    ret.FormId = formid;
                    ret.AppID = did;
                    string datasourceid = GetDataSourceId(formid);
                    var rees = GetConnectionString(datasourceid);
                    ///get form by id form id
                    List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                    /// get all role and segmentid for login user 
                    List<RolePermissionsViewModel> lst_role = getRolePermissions(0);

                    string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                    DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                    lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                    if (lst_fc != null && lst_fc.Count > 0)
                    {
                        foreach (var f_item in lst_fc)
                        {
                            if ((Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, true, true, false, false) || Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 4, true, true, false, false)) || ((f_item.UserID != null && f_item.UserID == login_User_ID) && Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 1, false, false, true, true) || Check_RolePermissions(lst_role, f_item.PermissionSegmentID != null ? (int)f_item.PermissionSegmentID : 0, 4, false, false, true, true)))
                            {
                                ////get panel by form id
                                f_item.lst_FormPanel = new List<FormPanelViewModel>();
                                string fpc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Panel + " where FormID = {0} order by pPos ";
                                DataSet ds_fpc = SQLServerDBConn.RunSelectQuery(fpc_qry_str, new List<string> { "@FormID" }, new List<object> { f_item.ID });
                                f_item.lst_FormPanel = GenericFunctions.ConvertDataTable<FormPanelViewModel>(ds_fpc.Tables[0]);

                                if (f_item.lst_FormPanel != null && f_item.lst_FormPanel.Count > 0)
                                {
                                    foreach (var fp_item in f_item.lst_FormPanel)
                                    {
                                        //in case PermissionSegmentID not assign the panel... set parent PermissionSegmentID
                                        if (fp_item.PermissionSegmentID == null || fp_item.PermissionSegmentID == 0)
                                        {
                                            fp_item.PermissionSegmentID = f_item.PermissionSegmentID;
                                        }


                                        if ((Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 1, true, true, false, false) || Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 4, true, true, false, false)) || ((f_item.UserID != null && f_item.UserID == login_User_ID) && Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 1, false, false, true, true) || Check_RolePermissions(lst_role, fp_item.PermissionSegmentID != null ? (int)fp_item.PermissionSegmentID : 0, 4, false, false, true, true)))
                                        {
                                            fp_item.PanelClass = GetBootstrapColClass(fp_item.Width, "lg");

                                            fp_item.lst_FormField = new List<FormFieldViewModel>();

                                            ////get field by panel id
                                            string ff_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_Field + "] where PanelID={0} order by fpos ";
                                            DataSet ds_ffc = SQLServerDBConn.RunSelectQuery(ff_qry_str, new List<string> { "@PanelID" }, new List<object> { fp_item.ID });
                                            fp_item.lst_FormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_ffc.Tables[0]);

                                            if (fp_item.lst_FormField != null && fp_item.lst_FormField.Count > 0)
                                            {
                                                foreach (var ff_item in fp_item.lst_FormField)
                                                {
                                                    ff_item.lst_Flags = new List<int>();
                                                    if (ff_item.Flags != null)
                                                    {
                                                        ff_item.lst_Flags = GenericFunctions.getBinaryFlag((int)ff_item.Flags);
                                                    }

                                                    ff_item.widthClass = GetBootstrapColClass(ff_item.width.ToString(), "lg");

                                                    ////get fild type by field id
                                                    ff_item.obj_FormFieldType = new FormFieldTypeViewModel();
                                                    string fft_qry_str = "select * from [" + CommonClass.ConstantValue.tbl_FieldType + "] where id={0} ";
                                                    DataSet ds_fftc = SQLServerDBConn.RunSelectQuery(fft_qry_str, new List<string> { "@id" }, new List<object> { ff_item.TypeID });

                                                    List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                                                    lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_fftc.Tables[0]);
                                                    if (lst_FormFieldType != null && lst_FormFieldType.Count == 1)
                                                    {
                                                        ff_item.obj_FormFieldType = lst_FormFieldType[0];

                                                        if (ff_item.lst_Flags.Contains(1))
                                                        {
                                                            ff_item.cssclassreq = "required";
                                                        }
                                                        else
                                                        {
                                                            ff_item.cssclassreq = "";
                                                        }
                                                        ///check drop down value
                                                        if (ff_item.obj_FormFieldType.xmlname == "lov" && !string.IsNullOrEmpty(ff_item.dbtablelov))
                                                        {
                                                            try
                                                            {
                                                                ff_item.sli_lst = new List<SelectListItem>();

                                                                List<SelectListItem> temp_sli_lst = new List<SelectListItem>();
                                                                //// check list of value and bind in sli_lst to fill dropdown
                                                                string lov_qry_str = "select * from [" + ff_item.dbtablelov + "] ";
                                                                DataSet ds_lov = SQLServerDBConn.RunSelectQuery(lov_qry_str, new List<string> { }, new List<object> { });
                                                                if (ds_lov != null && ds_lov.Tables != null && ds_lov.Tables.Count == 1 && ds_lov.Tables[0].Rows.Count > 0)
                                                                {
                                                                    for (int dd = 0; dd < ds_lov.Tables[0].Rows.Count; dd++)
                                                                    {
                                                                        temp_sli_lst.Add(new SelectListItem() {
                                                                            Value = ds_lov.Tables[0].Rows[dd][ff_item.lovvaluefield].ToString().Trim(), Text = ds_lov.Tables[0].Rows[dd][ff_item.dbcolumnreadlov].ToString().Trim()

                                                                        });
                                                                    }
                                                                }

                                                                ff_item.sli_lst = temp_sli_lst;
                                                            }
                                                            catch (Exception ex)
                                                            { }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                if (did > 0 && !string.IsNullOrEmpty(f_item.dbtable)) ////fill data in form all fild on did bas
                                {
                                    try
                                    {

                                        ChangeConnection(rees);
                                        ///get form all field data
                                        string qry_get_Data = " select * from " + f_item.dbtable + " where " + f_item.dbcolumnpk + "={0} ";
                                        DataSet ds_get_data = SQLServerDBConn.RunSelectQuery(qry_get_Data, new List<string> { "@id" }, new List<object> { did });
                                        if (ds_get_data != null && ds_get_data.Tables.Count > 0 && ds_get_data.Tables[0] != null && ds_get_data.Tables[0].Rows.Count == 1)
                                        {
                                            if (f_item.lst_FormPanel != null && f_item.lst_FormPanel.Count > 0)
                                            {
                                                foreach (var dp_item in f_item.lst_FormPanel)
                                                {
                                                    if (dp_item.lst_FormField != null && dp_item.lst_FormField.Count > 0)
                                                    {
                                                        foreach (var dff_item in dp_item.lst_FormField)
                                                        {
                                                            try
                                                            {
                                                                if (dff_item.obj_FormFieldType != null && dff_item.obj_FormFieldType.xmlname != null && dff_item.obj_FormFieldType.xmlname == "boolean")
                                                                {
                                                                    dff_item.boolvalue = DataSetUtil.RowBoolValue(ds_get_data, dff_item.dbcolumn, 0);
                                                                }
                                                                else
                                                                {
                                                                    ////dff_item.defaultvalue = ds_get_data.Tables[0].Rows[0][dff_item.dbcolumn].ToString().Trim();
                                                                    dff_item.defaultvalue = DataSetUtil.RowStringValue(ds_get_data, dff_item.dbcolumn, 0);
                                                                }
                                                            }
                                                            catch (Exception ex)
                                                            { }
                                                        }
                                                    }
                                                }
                                            }
                                            //comment section....start
                                            if (!String.IsNullOrEmpty(f_item.dbtablecomments))
                                            {
                                                string strCmnt = "select * from " + f_item.dbtablecomments + " where  DataID={0} and ParentID={1}";
                                                DataSet ds_strCmnt = SQLServerDBConn.RunSelectQuery(strCmnt, new List<string> { "@id", "@ParentID" }, new List<object> { did, 0 });
                                                ret.lst_Cmnt = new List<FormCommentViewModel>();

                                                if (ds_strCmnt.Tables[0] != null)
                                                {
                                                    ret.lst_Cmnt = GenericFunctions.ConvertDataTable<FormCommentViewModel>(ds_strCmnt.Tables[0]);
                                                }

                                                string strSubCmnt = "select * from " + f_item.dbtablecomments + " where  DataID={0} and ParentID!={1} ";
                                                DataSet ds_strSubCmnt = SQLServerDBConn.RunSelectQuery(strSubCmnt, new List<string> { "@id", "@ParentID" }, new List<object> { did, 0 });
                                                ret.lst_SubCmnt = new List<FormCommentViewModel>();
                                                if (ds_strSubCmnt.Tables[0] != null)
                                                {
                                                    ret.lst_SubCmnt = GenericFunctions.ConvertDataTable<FormCommentViewModel>(ds_strSubCmnt.Tables[0]);
                                                }


                                            }

                                        }
                                    }
                                    catch (Exception ex) { }
                                }
                            }
                        }
                    }
                    else
                    {
                        TempData["message"] = "Wel Come";
                    }

                    ret.lst_FormCantrol = lst_fc;
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }

        public JsonResult CommentSave(int Dataid, int Did, int UserID, string CommentMassage, int? ReplyTo)
        {

            string tblcmnt = "";
            long commentId = 0;
            FormCommentViewModel cmnt_model = new FormCommentViewModel();
            if (Check_Login())
            {
                try
                {
                    int usrid = login_User_ID;
                    UserID = usrid;
                    if (usrid != null && usrid > 0 && usrid == Convert.ToInt32(UserID))
                    {
                        if (Dataid > 0)
                        {
                            DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from  " + CommonClass.ConstantValue.tbl_Form + "  where ID={0} ", new List<string>() { "@ID" }, new List<object>() { Dataid });
                            if (ds_form != null && ds_form.Tables != null && ds_form.Tables.Count == 1 && ds_form.Tables[0] != null && ds_form.Tables[0].Rows != null && ds_form.Tables[0].Rows.Count == 1)
                            {
                                FormCantrolViewModel obj_formcontrol = GenericFunctions.ConvertDataRow<FormCantrolViewModel>(ds_form.Tables[0].Rows[0]);

                                if (obj_formcontrol.ID != null)
                                    tblcmnt = obj_formcontrol.dbtablecomments;
                            }
                            if (ReplyTo != null && ReplyTo > 0)
                            {
                                if (tblcmnt != "")
                                {
                                    commentId = SQLServerDBConn.RunInsertQuery("insert into " + tblcmnt + " ( Comments, DataID, ParentID, UserID) values (@Comments, @DataID, @ParentID, @UserID) ", new List<string>() { "@Comments", "@DataID", "@ParentID", "@UserID" }, new List<object>() { CommentMassage, Did, ReplyTo, usrid }, true);
                                }
                            }
                            else
                            {
                                if (tblcmnt != "")
                                {
                                    commentId = SQLServerDBConn.RunInsertQuery("insert into " + tblcmnt + " ( Comments, DataID, ParentID, UserID) values (@Comments, @DataID, @ParentID, @UserID) ", new List<string>() { "@Comments", "@DataID", "@ParentID", "@UserID" }, new List<object>() { CommentMassage, Did, 0, usrid }, true);
                                }
                            }

                        }
                        else
                        {
                            RedirectToAction("Index", "User");
                            return Json(null);
                        }
                    }

                    if (commentId != 0 && !String.IsNullOrEmpty(tblcmnt))
                    {
                        DataSet ds_cmmnt = SQLServerDBConn.RunSelectQuery("select A.*, B.FirstName As Username from  " + tblcmnt + " As A inner join EVOL_User As B on A.UserID=B.UserID  where A.ID={0} ", new List<string>() { "@ID" }, new List<object>() { commentId });

                        if (ds_cmmnt != null && ds_cmmnt.Tables != null && ds_cmmnt.Tables.Count > 0 && ds_cmmnt.Tables[0] != null && ds_cmmnt.Tables[0].Rows.Count > 0)
                        {
                            cmnt_model = GenericFunctions.ConvertDataRow<FormCommentViewModel>(ds_cmmnt.Tables[0].Rows[0]);
                        }
                    }
                    cmnt_model.FormID = Dataid;
                    //cmnt_model.Username = "Evol";
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
            }
            return Json(cmnt_model);
        }

        public JsonResult CommentLoad(int FormId, int DataId)
        {
            string tblcmnt = "";
            //long commentId = 0;

            List<FormCommentViewModel> cmnt_model = new List<FormCommentViewModel>();
            if (Check_Login())
            {
                try
                {
                    int usrid = login_User_ID;

                    if (FormId > 0)
                    {
                        DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from  " + CommonClass.ConstantValue.tbl_Form + " as A  where ID={0} ", new List<string>() { "@ID" }, new List<object>() { FormId });
                        if (ds_form != null && ds_form.Tables != null && ds_form.Tables.Count == 1 && ds_form.Tables[0] != null && ds_form.Tables[0].Rows != null && ds_form.Tables[0].Rows.Count == 1)
                        {
                            FormCantrolViewModel obj_formcontrol = GenericFunctions.ConvertDataRow<FormCantrolViewModel>(ds_form.Tables[0].Rows[0]);

                            if (obj_formcontrol.ID != null)
                                tblcmnt = obj_formcontrol.dbtablecomments;
                        }
                    }

                    if (DataId != 0 && !string.IsNullOrEmpty(tblcmnt))
                    {
                        DataSet ds_cmmnt = SQLServerDBConn.RunSelectQuery("select A.*, B.FirstName As Username from  " + tblcmnt + " As A inner join EVOL_User As B on A.UserID=B.UserID where DataID={0} ", new List<string>() { "@ID" }, new List<object>() { DataId });

                        if (ds_cmmnt != null && ds_cmmnt.Tables != null && ds_cmmnt.Tables.Count > 0 && ds_cmmnt.Tables[0] != null && ds_cmmnt.Tables[0].Rows.Count > 0)
                        {
                            cmnt_model = GenericFunctions.ConvertDataTable<FormCommentViewModel>(ds_cmmnt.Tables[0]);
                        }
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
            }
            return Json(cmnt_model);
        }

        [HttpPost]
        public JsonResult DeleteRow(int formid, int dataid)
        {
            if (Check_Login())
            {
                Boolean ret = false;
                try
                {
                    if (formid > 0 && dataid > 0)
                    {
                        List<FormCantrolViewModel> lst_fc = new List<FormCantrolViewModel>();

                        /// get all role and segmentid for login user 
                        List<RolePermissionsViewModel> lst_role = getRolePermissions(0);


                        string fc_qry_str = "select * from " + CommonClass.ConstantValue.tbl_Form + " where id = {0} ";
                        DataSet ds_fc = SQLServerDBConn.RunSelectQuery(fc_qry_str, new List<string> { "@id" }, new List<object> { formid });
                        lst_fc = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_fc.Tables[0]);

                        if (lst_fc != null && lst_fc.Count == 1)
                        {
                            string con = GetConnectionString(lst_fc[0].DataSourceId.ToString());
                            ChangeConnection(con);
                            if (lst_fc[0].dbtable != null && lst_fc[0].dbtable.Trim() != "")
                            {
                                if ((Check_RolePermissions(lst_role, lst_fc[0].PermissionSegmentID != null ? (int)lst_fc[0].PermissionSegmentID : 0, 16, true, true, false, false)) || (lst_fc[0].UserID != null && lst_fc[0].UserID == login_User_ID && Check_RolePermissions(lst_role, lst_fc[0].PermissionSegmentID != null ? (int)lst_fc[0].PermissionSegmentID : 0, 16, false, false, true, true)))
                                {
                                    string dltstr = "delete from " + lst_fc[0].dbtable + " where " + lst_fc[0].dbcolumnpk + "={0} ";

                                    SQLServerDBConn.RunDeleteQuery(dltstr, new List<string>() { "@id" }, new List<object>() { dataid });

                                    ret = true;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; ret = false; }
                return new JsonResult(ret);
            }
            else
            {
                return new JsonResult("");
            }
        }

        [HttpGet]
        public JsonResult getActionParameter(int ActionId)
        {
            if (Check_Login())
            {
                List<DataViewActionParameterViewModel> lst_actionpara = new List<DataViewActionParameterViewModel>();
                int paramcount = -1;
                try
                {
                    DataSet ds_actionpara = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " where ActionID={0} order by ParamOrder ", new List<string>() { "@ActionID" }, new List<object>() { ActionId });
                    if (ds_actionpara != null && ds_actionpara.Tables != null && ds_actionpara.Tables.Count > 0)
                    {
                        lst_actionpara = GenericFunctions.ConvertDataTable<DataViewActionParameterViewModel>(ds_actionpara.Tables[0]);
                        paramcount = lst_actionpara.Count;
                    }
                }
                catch (Exception ex)
                { return Json(ex.Message); }
                return Json(new { paramcount = paramcount, lstactionpara = lst_actionpara });
            }
            return Json("access denied");
        }

        [HttpPost]
        public JsonResult ExicuteDBSQLProcedure(int actionid, string keyvalue)
        {
            if (Check_Login())
            {
                DataSet ds = new DataSet();
                try
                {
                    if (actionid > 0)
                    {
                        DataSet ds_temp = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + "  where ActionID={0} ", new List<string>() { "@ActionID" }, new List<object>() { actionid });
                        if (ds_temp != null && ds_temp.Tables != null && ds_temp.Tables.Count > 0 && ds_temp.Tables[0].Rows != null && ds_temp.Tables[0].Rows.Count > 0)
                        {
                            DataViewActionViewModel obj_action = new DataViewActionViewModel();
                            obj_action = GenericFunctions.ConvertDataRow<DataViewActionViewModel>(ds_temp.Tables[0].Rows[0]);

                            if (keyvalue != null && keyvalue.Trim() != "")
                            {
                                List<Dictionary<string, string>> jsonobj = JsonStringToDictionary(keyvalue);

                                List<string> keys = new List<string>();
                                List<object> values = new List<object>();
                                if (jsonobj != null && jsonobj.Count > 0)
                                {
                                    for (int k = 0; k < jsonobj.Count; k++)
                                    {
                                        if (jsonobj[k]["key"] != null && jsonobj[k]["value"] != null)
                                        {
                                            keys.Add(jsonobj[k]["key"]);
                                            values.Add(jsonobj[k]["value"]);
                                        }
                                    }
                                }


                                ds = SQLServerDBConn.RunStoreProcedure(obj_action.ActionExpression, keys, values);
                            }
                            else
                            {
                                ds = SQLServerDBConn.RunStoreProcedure(obj_action.ActionExpression, new List<string>() { }, new List<object>() { });
                            }
                        }
                        else
                        { return Json("invalid command"); }
                    }
                }
                catch (Exception ex)
                { return Json(ex.Message); }
                return Json(ds);
            }
            return Json("access denied");
        }

        [HttpPost]
        public JsonResult ExicuteDBSQLCommand(int actionid, string keyvalue)
        {
            if (Check_Login())
            {
                DataSet ds = new DataSet();
                try
                {
                    DataSet ds_temp = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + "  where ActionID={0} ", new List<string>() { "@ActionID" }, new List<object>() { actionid });
                    if (ds_temp != null && ds_temp.Tables != null && ds_temp.Tables.Count > 0 && ds_temp.Tables[0].Rows != null && ds_temp.Tables[0].Rows.Count > 0)
                    {
                        DataViewActionViewModel obj_action = new DataViewActionViewModel();
                        obj_action = GenericFunctions.ConvertDataRow<DataViewActionViewModel>(ds_temp.Tables[0].Rows[0]);

                        if (keyvalue != null && keyvalue.Trim() != "")
                        {
                            List<Dictionary<string, string>> jsonobj = JsonStringToDictionary(keyvalue);

                            List<string> keys = new List<string>();
                            List<object> values = new List<object>();
                            if (jsonobj != null && jsonobj.Count > 0)
                            {
                                for (int k = 0; k < jsonobj.Count; k++)
                                {
                                    if (jsonobj[k]["key"] != null && jsonobj[k]["value"] != null)
                                    {
                                        keys.Add(jsonobj[k]["key"]);
                                        values.Add(jsonobj[k]["value"]);
                                    }
                                }
                            }

                            ds = SQLServerDBConn.RunSelectQuery(obj_action.ActionExpression, keys.ToList(), values.ToList());
                        }
                        else
                        {
                            ds = SQLServerDBConn.RunSelectQuery(obj_action.ActionExpression, new List<string>() { }, new List<object>() { });
                        }
                    }
                    else
                    { return Json("invalid command"); }
                }
                catch (Exception ex)
                { return Json(ex.Message); }
                return Json(ds);
            }
            return Json("access denied");
        }

        [HttpPost]
        public JsonResult getHttpLinkWthParam(int actionid, string keyvalue)
        {
            if (Check_Login())
            {
                string returnlink = "";
                try
                {
                    if (actionid > 0)
                    {

                        List<string> keys = new List<string>();
                        List<object> values = new List<object>();
                        if (keyvalue != null && keyvalue.Trim() != "")
                        {
                            List<Dictionary<string, string>> jsonobj = JsonStringToDictionary(keyvalue);
                            if (jsonobj != null && jsonobj.Count > 0)
                            {
                                for (int k = 0; k < jsonobj.Count; k++)
                                {
                                    if (jsonobj[k]["key"] != null && jsonobj[k]["value"] != null)
                                    {
                                        keys.Add(jsonobj[k]["key"]);
                                        values.Add(jsonobj[k]["value"]);
                                    }
                                }
                            }
                        }

                        DataViewActionViewModel obj_dataview = new DataViewActionViewModel();
                        DataSet ds_dataview = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ActionID={0} ", new List<string>() { "@ActionID" }, new List<object>() { actionid });
                        if (ds_dataview != null && ds_dataview.Tables != null && ds_dataview.Tables.Count > 0 && ds_dataview.Tables[0].Rows != null && ds_dataview.Tables[0].Rows.Count > 0)
                        {
                            obj_dataview = GenericFunctions.ConvertDataRow<DataViewActionViewModel>(ds_dataview.Tables[0].Rows[0]);
                        }
                        if (obj_dataview.ActionExpression != null)
                        {
                            returnlink = obj_dataview.ActionExpression;
                            if (keys != null && keys.Count > 0 && values != null && values.Count > 0)
                            {
                                for (int i = 0; i < keys.Count; i++)
                                {
                                    returnlink = returnlink.Replace(keys[i].Trim(), values[i].ToString().Trim());
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                { return Json(ex.Message); }
                return Json(returnlink);
            }
            return Json("access denied");
        }


        public JsonResult sendMail(string From, string Password, string To, string Subject, string Message, string HOST, int PORT, bool ENABLESSL)
        {
            string str = "Email Send Succsess";
            try
            {
                //Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(From, Password);

                ////Smtp Mail server of Gmail is "smpt.gmail.com" and it uses port no. 587
                //For different server like yahoo this details changes and you can
                //get it from respective server. 
                //  host: smtp.gmail.com  ,  port: 587   for gmail
                System.Net.Mail.SmtpClient mailClient = new System.Net.Mail.SmtpClient(HOST, PORT);

                System.Net.Mail.MailMessage MyMailMessage = new System.Net.Mail.MailMessage(From, To, Subject, Message);
                MyMailMessage.IsBodyHtml = false;

                //if (!string.IsNullOrEmpty(attachmentFilename) && File.Exists(attachmentFilename))
                //{
                //    System.Net.Mail.Attachment attachment;
                //    attachment = new System.Net.Mail.Attachment(attachmentFilename);
                //    MyMailMessage.Attachments.Add(attachment);
                //}

                //if (!string.IsNullOrEmpty(bccMail))
                //{
                //    foreach (var bccitem in bccMail.Split(','))
                //    {
                //        if (!string.IsNullOrEmpty(bccitem))
                //        {
                //            MyMailMessage.Bcc.Add(bccitem);
                //        }
                //    }
                //}
                //if (!string.IsNullOrEmpty(ccMail))
                //{
                //    foreach (var ccitem in ccMail.Split(','))
                //    {
                //        if (!string.IsNullOrEmpty(ccitem))
                //        {
                //            MyMailMessage.CC.Add(ccMail);
                //        }
                //    }
                //}

                //Enable SSL
                mailClient.EnableSsl = ENABLESSL;  ///// defult true
                mailClient.UseDefaultCredentials = false;
                mailClient.Credentials = mailAuthentication;
                mailClient.Send(MyMailMessage);

            }
            catch (Exception ex)
            {

                return Json(ex.Message);
            }

            return Json(str);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider)
        {
            provider = "Google";
            //Issue a challenge to external login middleware to trigger sign in process
            return new ChallengeResult(provider);
        }

        //Action to issue a challange to google login
        public IActionResult LogInGoogle(string provider)
        {
            provider = "Google";
            //Issue a challenge to external login middleware to trigger sign in process
            //return new ChallengeResult(provider);

            var authenticationProperties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("externallogincallback")
            };

            return Challenge(authenticationProperties, "Google");
        }

        //Action to issue a challange to facebook login
        public IActionResult LogInFacebook(string provider)
        {
            provider = "Facebook";
            //Issue a challenge to external login middleware to trigger sign in process
            //return new ChallengeResult(provider);

            var authenticationProperties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("externallogincallback")
            };

            return Challenge(authenticationProperties, "Facebook");
            //return new ChallengeResult(provider);
        }

        //Action to issue a challange to google login
        public IActionResult LogInLinkdIn(string provider)
        {
            provider = "LinkedIn";
            //Issue a challenge to external login middleware to trigger sign in process
            //return new ChallengeResult(provider);

            var authenticationProperties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("externallogincallback")
            };

            return Challenge(authenticationProperties, "LinkedIn");
            //return new ChallengeResult(provider);            
        }

        //Action to issue a challange to google login
        public IActionResult LogInTwitter(string provider)
        {
            provider = "Twitter";
            //Issue a challenge to external login middleware to trigger sign in process
            //return new ChallengeResult(provider);

            var authenticationProperties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("externallogincallback")
            };

            return Challenge(authenticationProperties, "Twitter");
            //return new ChallengeResult(provider);
        }

        //Action to issue a challange to google login
        public IActionResult LogInMicrosoft(string provider)
        {
            provider = "Microsoft";
            //Issue a challenge to external login middleware to trigger sign in process
            //return new ChallengeResult(provider);

            var authenticationProperties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("externallogincallback")
            };

            return Challenge(authenticationProperties, "Microsoft");
            //return new ChallengeResult(provider);            
        }

        //Callback action to retrive signin user details
        //public IActionResult externallogincallback(string redirectURL=null, string provider = null)
        //{
        //    //Here we can retrieve the claims
        //    // read external identity from the temporary cookie
        //    //var authenticateResult = HttpContext.GetOwinContext().Authentication.AuthenticateAsync("ExternalCookie");
        //    var result = HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        //    if (result.Result?.Succeeded != true)
        //    {
        //        throw new Exception("External authentication error");
        //    }
        //    // retrieve claims of the external user
        //    var externalUser = result.Result.Principal;
        //    if (externalUser == null)
        //    {
        //        throw new Exception("External authentication error");
        //    }

        //        // retrieve claims of the external user
        //       var claims = externalUser.Claims.ToList();
        //      // try to determine the unique id of the external user - the most common claim type for that are the sub claim and the NameIdentifier
        //     // depending on the external provider, some other claim type might be used
        //    //var userIdClaim = claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Subject);
        //    var userIdClaim = claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);


        //    // customize the function...update database get socialmedia info login.....
        //    var userIdNameIdentifier = "";
        //    var userIdClaimEmail = "";
        //    var userIdClaimName = "";
        //    var userIdClaimGivenName = "";
        //    var userIdClaimSurName = "";
        //    if(claims.Count > 0)
        //    {
        //        foreach (var itm in claims)
        //        {
        //            if (itm.Type == ClaimTypes.NameIdentifier)
        //            {
        //                userIdNameIdentifier = itm.Value;
        //            }
        //            else if (itm.Type == ClaimTypes.Name)
        //            {
        //                userIdClaimName = itm.Value;
        //            }
        //            else if (itm.Type == ClaimTypes.GivenName)
        //            {
        //                userIdClaimGivenName = itm.Value;
        //            }
        //            else if (itm.Type == ClaimTypes.Surname)
        //            {
        //                userIdClaimSurName = itm.Value;
        //            }
        //            else
        //            {
        //                userIdClaimEmail = itm.Value;

        //            }
        //        }

        //    }
        //    if(userIdClaim == null)
        //    {
        //      throw new Exception("Unknown userid");
        //    }
        //    //update database get socialmedia info login.....
        //    else
        //    {
        //     if(!String.IsNullOrEmpty(userIdClaimEmail))
        //          {
        //            UserListViewModel ret = new UserListViewModel();
        //            try
        //            {
        //                string qrystr = "select * from " + CommonClass.ConstantValue.tbl_User + " where email={0}  ";
        //                DataSet ds_user = SQLServerDBConn.RunSelectQuery(qrystr, new List<string>() { "@Login" }, new List<object>() { userIdClaimEmail });
        //                if(ds_user != null && ds_user.Tables != null && ds_user.Tables.Count > 0)
        //                {
        //                    ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_user.Tables[0]);
        //                    if (ret.lst_user != null && ret.lst_user.Count == 1)
        //                    {
        //                        if (ret.lst_user[0].ID != null && ret.lst_user[0].ID > 0 )
        //                        {
        //                            if (ret.lst_user[0].IsEnable == true)
        //                            {
        //                                if (ret.lst_user[0].IsActive == true)
        //                                {
        //                                    HttpContext.Session.SetInt32(CommonClass.ConstantValue.SessionName_userid, (int)ret.lst_user[0].ID);


        //                                    //update get social media info.....
        //                                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_User + " set Firstname=@Firstname, Lastname=@Lastname,email=@email where UserID=@UserID", new List<string>() { "@Firstname", "@Lastname", "@email", "@UserID"}, new List<object>() { userIdClaimName , userIdClaimSurName, userIdClaimEmail, ret.lst_user[0].ID });

        //                                    TempData["message"] = "Record saved successfully";
        //                                    return RedirectToAction("Index", "Home");
        //                                }
        //                                else
        //                                {
        //                                    ModelState.AddModelError("", "Account not activated.");
        //                                }
        //                            }
        //                            else
        //                            {
        //                                ModelState.AddModelError("", "This username is disable.");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            ModelState.AddModelError("", "Invalid username or password.");
        //                        }
        //                    }
        //                }
        //                ret = new UserListViewModel();
        //                ret.lst_user = new List<UserViewModel>();
        //            }
        //            catch (Exception ex)
        //            { TempData["error"] = ex.Message; }

        //        }

        //    }

        //    var externalUserId = userIdClaim.Value;
        //    var externalProvider = userIdClaim.Issuer;

        //    // use externalProvider and externalUserId to find your user, or provision a new user

        //    return RedirectToAction("Index", "User");
        //}


        public IActionResult externallogincallback()
        {
            //Here we can retrieve the claims
            // read external identity from the temporary cookie
            //var authenticateResult = HttpContext.GetOwinContext().Authentication.AuthenticateAsync("ExternalCookie");
            var result = HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (result.Result?.Succeeded != true)
            {
                throw new Exception("External authentication error");
            }
            // retrieve claims of the external user
            var externalUser = result.Result.Principal;
            if (externalUser == null)
            {
                throw new Exception("External authentication error");
            }

            // retrieve claims of the external user
            var claims = externalUser.Claims.ToList();
            // try to determine the unique id of the external user - the most common claim type for that are the sub claim and the NameIdentifier
            // depending on the external provider, some other claim type might be used
            //var userIdClaim = claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Subject);
            var userIdClaim = "";


            // customize the function...update database get socialmedia info login.....
            var userIdNameIdentifier = "";
            var userIdClaimEmail = "testccnt301@gmail.com";
            var userIdClaimName = "";
            var userIdClaimGivenName = "";
            var userIdClaimSurName = "";
            //if (claims.Count > 0)
            //{
            //    foreach (var itm in claims)
            //    {
            //        if (itm.Type == ClaimTypes.NameIdentifier)
            //        {
            //            userIdNameIdentifier = itm.Value;
            //        }
            //        else if (itm.Type == ClaimTypes.Name)
            //        {
            //            userIdClaimName = itm.Value;
            //        }
            //        else if (itm.Type == ClaimTypes.GivenName)
            //        {
            //            userIdClaimGivenName = itm.Value;
            //        }
            //        else if (itm.Type == ClaimTypes.Surname)
            //        {
            //            userIdClaimSurName = itm.Value;
            //        }
            //        else
            //        {
            //            userIdClaimEmail = itm.Value;

            //        }
            //    }

            //}
            if (userIdClaim == null)
            {
                throw new Exception("Unknown userid");
            }
            //update database get socialmedia info login.....
            else
            {
                if (!String.IsNullOrEmpty(userIdClaimEmail))
                {
                    UserListViewModel ret = new UserListViewModel();
                    try
                    {
                        string qrystr = "select * from " + CommonClass.ConstantValue.tbl_User + " where email={0}  ";
                        DataSet ds_user = SQLServerDBConn.RunSelectQuery(qrystr, new List<string>() { "@Login" }, new List<object>() { userIdClaimEmail });
                        if (ds_user != null && ds_user.Tables != null && ds_user.Tables.Count > 0)
                        {
                            ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_user.Tables[0]);
                            if (ret.lst_user != null && ret.lst_user.Count == 1)
                            {
                                if (ret.lst_user[0].ID != null && ret.lst_user[0].ID > 0)
                                {
                                    if (ret.lst_user[0].IsEnable == true)
                                    {
                                        if (ret.lst_user[0].IsActive == true)
                                        {
                                            HttpContext.Session.SetInt32(CommonClass.ConstantValue.SessionName_userid, (int)ret.lst_user[0].ID);


                                            //update get social media info.....
                                            SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_User + " set Firstname=@Firstname, Lastname=@Lastname,email=@email where UserID=@UserID", new List<string>() { "@Firstname", "@Lastname", "@email", "@UserID" }, new List<object>() { userIdClaimName, userIdClaimSurName, userIdClaimEmail, ret.lst_user[0].ID });

                                            TempData["message"] = "Record saved successfully";
                                            return RedirectToAction("Index", "Home");
                                        }
                                        else
                                        {
                                            ModelState.AddModelError("", "Account not activated.");
                                            TempData["alert"] = "Account not activated.";
                                        }
                                    }
                                    else
                                    {
                                        ModelState.AddModelError("", "This username is disable.");
                                        TempData["alert"] = "This username is disable.";
                                    }
                                }
                                else
                                {
                                    ModelState.AddModelError("", "Invalid username or password.");
                                    TempData["alert"] = "Invalid username or password.";
                                }
                            }
                        }
                        ret = new UserListViewModel();
                        ret.lst_user = new List<UserViewModel>();
                    }
                    catch (Exception ex)
                    { TempData["error"] = ex.Message; }

                }

            }

            //var externalUserId = userIdClaim.Value;
            //var externalProvider = userIdClaim.Issuer;

            // use externalProvider and externalUserId to find your user, or provision a new user

            return RedirectToAction("Index", "User");
        }



    }
}
