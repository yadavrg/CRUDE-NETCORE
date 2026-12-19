using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using CommonFunctions;

namespace WebApplication2.Controllers
{
    public class AdminPanelController : BaseController
    {

        public IActionResult Index()
        {
            if (Check_Login())
            {
                return View();
            }
            else
            { return RedirectToAction("Index", "User"); }
        }


        public IActionResult FormCreation(int? id)
        {
            fillDataSource();
            fillDataSourceTable();
            fillPermission();
            if (Check_Login())
            {
                FormCreationViewModel ret = new FormCreationViewModel();
                if (id > 0)
                {
                    ret.ID = id;
                    DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from  " + CommonClass.ConstantValue.tbl_Form + "  where ID={0} ", new List<string>() { "@ID" }, new List<object>() { id });
                    if (ds_form != null && ds_form.Tables != null && ds_form.Tables.Count == 1 && ds_form.Tables[0] != null && ds_form.Tables[0].Rows != null && ds_form.Tables[0].Rows.Count == 1)
                    {
                        FormCantrolViewModel obj_formcontrol = GenericFunctions.ConvertDataRow<FormCantrolViewModel>(ds_form.Tables[0].Rows[0]);
                        if (obj_formcontrol.ID != null)
                            ret.ID = obj_formcontrol.ID;
                        if (obj_formcontrol.DataSourceId != null)
                            ret.DataSource = obj_formcontrol.DataSourceId.ToString();
                        if (obj_formcontrol.dbtable != null)
                            ret.TableName = obj_formcontrol.dbtable;
                        if (obj_formcontrol.Title != null)
                            ret.AppTitle = obj_formcontrol.Title;
                        if (obj_formcontrol.entity != null)
                            ret.ObjectName = obj_formcontrol.entity;
                        if (obj_formcontrol.entities != null)
                            ret.NamePlural = obj_formcontrol.entities;
                        if (obj_formcontrol.Description != null)
                            ret.Description = obj_formcontrol.Description;
                        if (obj_formcontrol.PermissionSegmentID != null)
                            ret.PermissionSegmentID = obj_formcontrol.PermissionSegmentID;
                        if (obj_formcontrol.CommentsID != null)
                            ret.CommentID = Convert.ToInt32(obj_formcontrol.CommentsID);
                        if (obj_formcontrol.dbtablecomments != null)
                            ret.dbtablecomments = obj_formcontrol.dbtablecomments;
                    }
                }
                ret.lst_SLI_PermissionSegmentID = new List<SelectListItem>();



                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FormCreation(FormCreationViewModel model)
        {

            if (Check_Login())
            {
                fillDataSource();
                fillDataSourceTable();
                fillPermission();

                if (ModelState.IsValid)
                {
                    try
                    {

                        List<string> lst_tbl_column = new List<string>();
                        List<object> lst_tbl_value = new List<object>();
                        List<string> lst_tbl_key = new List<string>();

                        lst_tbl_key.Add("UserID");
                        lst_tbl_key.Add("Title");
                        lst_tbl_key.Add("entity");
                        lst_tbl_key.Add("entities");
                        lst_tbl_key.Add("dbtable");
                        lst_tbl_key.Add("Description");
                        lst_tbl_key.Add("CreationDate");
                        lst_tbl_key.Add("DataSourceId");
                        lst_tbl_key.Add("dbtablecomments");
                        lst_tbl_key.Add("PermissionSegmentID");
                        lst_tbl_key.Add("CommentsID");

                        // lsttable
                        lst_tbl_value.Add("1");
                        lst_tbl_value.Add(model.AppTitle);
                        lst_tbl_value.Add(model.ObjectName);
                        lst_tbl_value.Add(model.NamePlural);


                        if (String.IsNullOrEmpty(model.TableName))
                        {
                            model.TableName = "0";
                        }

                        if (model.TableName != "0")
                        {
                            // string str = datatablecreation(model.AppTitle);
                            lst_tbl_value.Add(model.TableName);
                        }
                        else
                        {
                            string str = datatablecreation(model.AppTitle);
                            lst_tbl_value.Add(str);
                        }

                        lst_tbl_value.Add(model.Description);
                        lst_tbl_value.Add(DateTime.Now.ToString());

                        if (String.IsNullOrEmpty(model.DataSource))
                        {
                            model.DataSource = "0";
                        }
                        lst_tbl_value.Add(model.DataSource);
                        //comment section entries.....

                        string strcmnt = "";
                        if (String.IsNullOrEmpty(model.dbtablecomments))
                        {
                            strcmnt = datatablecreation(model.AppTitle);
                            strcmnt = strcmnt + "_Comment";
                        }
                        else
                        {
                            strcmnt = model.dbtablecomments;

                        }
                        
                        
                        lst_tbl_value.Add(strcmnt);
                        //lst_tbl_value.Add("admin");
                        //lst_tbl_value.Add(DateTime.Now.ToString());
                        //lst_tbl_value.Add("admin");
                        lst_tbl_value.Add(model.CommentID);

                        lst_tbl_value.Add(model.PermissionSegmentID != null ? model.PermissionSegmentID : 0);
                        model.PermissionSegmentID = model.PermissionSegmentID != null ? model.PermissionSegmentID : 0;
                        if (model.ID > 0)
                        {
                            string qurey_Str = "update " + CommonClass.ConstantValue.tbl_Form + " set UserID=@UserID, Title=@Title, entity=@entity, entities=@entities, Description=@Description, CreationDate=@CreationDate, PermissionSegmentID=@PermissionSegmentID,CommentsID=@CommentsID,dbtablecomments=@dbtablecomments where ID=@ID ";
                            SQLServerDBConn.RunUpdateQuery(qurey_Str, new List<string>() { "@UserID", "@Title", "@entity", "@entities", "@Description", "@CreationDate", "@PermissionSegmentID", "@CommentsID", "@dbtablecomments", "@ID" }, new List<object>() { "1", model.AppTitle, model.ObjectName, model.NamePlural, model.Description, DateTime.Now, model.PermissionSegmentID,model.CommentID, strcmnt, model.ID });

                            return RedirectToAction("FormDataDefination", "AdminPanel", new { id = model.ID });
                        }
                        else
                        {
                            lst_tbl_column = MargeStringInFrontOfAllDataInStringList("@", lst_tbl_key);
                            string qurey_Str = "insert into " + CommonClass.ConstantValue.tbl_Form + "(UserID,Title,entity,entities,dbtable,Description,CreationDate,DataSourceId,dbtablecomments,CommentsID,PermissionSegmentID) VALUES( " + string.Join(',', lst_tbl_column) + " ) ";
                            var insert_ID = SQLServerDBConn.RunInsertQuery(qurey_Str, lst_tbl_column, lst_tbl_value, true);
                            //return Redirect("~/AdminPanel/FormDataDefination?FormID=" + insert_ID);

                            if (model.TableName != "0")
                            {
                                var con = GetConnectionString(model.DataSource);
                                ChangeConnection(con);
                                string str = "select COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = @TABLE_NAME";
                                List<string> lst_tbl_k = new List<string>();
                                List<object> lst_tbl_v = new List<object>();
                                lst_tbl_k.Add("@TABLE_NAME");
                                lst_tbl_v.Add(model.TableName);
                                DataSet ds = SQLServerDBConn.RunSelectQuery(str, lst_tbl_k, lst_tbl_v);

                                string strprimary = "SELECT  X.NAME AS INDEXNAME,COL_NAME(IC.OBJECT_ID, IC.COLUMN_ID) AS COLUMNNAME FROM SYS.INDEXES X INNER JOIN SYS.INDEX_COLUMNS IC ON X.OBJECT_ID = IC.OBJECT_ID AND X.INDEX_ID = IC.INDEX_ID WHERE X.IS_PRIMARY_KEY = 1 AND OBJECT_NAME(IC.OBJECT_ID)= @TABLE_NAME";

                                DataSet dsgetprimary = SQLServerDBConn.RunSelectQuery(strprimary, lst_tbl_k, lst_tbl_v);
                                // changeconnctionstring
                                ChangeConnection("");
                                if (dsgetprimary.Tables[0].Rows.Count > 0)
                                {
                                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_Form + " set  dbcolumnpk=@dbcolumnpk where ID=@ID ", new List<string>() { "@dbcolumnpk", "@ID" }, new List<object>() { dsgetprimary.Tables[0].Rows[0]["COLUMNNAME"], insert_ID });
                                }

                                if (ds.Tables[0].Rows.Count > 0)
                                {


                                    DataTable getfieldtype = fillReturnFieldsType();
                                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                                    {
                                        int datatypeid = 0;
                                        string sss = ds.Tables[0].Rows[i]["DATA_TYPE"].ToString();
                                        if (ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "nvarchar" || ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "nchar" || ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "varchar")
                                        {
                                            ds.Tables[0].Rows[i]["DATA_TYPE"] = "Text";
                                        }
                                        else if (ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "bit")
                                        {
                                            ds.Tables[0].Rows[i]["DATA_TYPE"] = "Boolean";
                                        }
                                        else if (ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "int")
                                        {
                                            ds.Tables[0].Rows[i]["DATA_TYPE"] = "Integer";
                                        }
                                        else if (ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "datetime" || ds.Tables[0].Rows[i]["DATA_TYPE"].ToString() == "date")
                                        {
                                            ds.Tables[0].Rows[i]["DATA_TYPE"] = "Date";
                                        }
                                        foreach (DataRow res in getfieldtype.Rows)
                                        {
                                            string aaa = res["name"].ToString();
                                            string ssss = ds.Tables[0].Rows[i]["DATA_TYPE"].ToString();
                                            if (aaa.ToUpper().Trim() == ssss.ToUpper().Trim())
                                            {
                                                datatypeid = Convert.ToInt32(res["ID"]);
                                                break;
                                            }

                                        }

                                        string getlable = ds.Tables[0].Rows[i]["COLUMN_NAME"].ToString();
                                        //getlable = "this_is_good";

                                        string myString = "";


                                        if (getlable.Contains("_"))
                                        {
                                            myString = getlable.Replace("_", " ");
                                        }
                                        else
                                        {

                                            myString = string.Concat(getlable.Select(x => Char.IsUpper(x) ? " " + x : x.ToString())).TrimStart(' ');
                                        }


                                        if (getlable != dsgetprimary.Tables[0].Rows[0]["COLUMNNAME"].ToString())
                                        {


                                            int panelid = datatablePanelcreation(Convert.ToInt32(insert_ID));
                                            SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_Field + "(FormID,UserID,Label,TypeID,PanelID,dbcolumn,Flags) values(@FormID, @UserID,@Label,@TypeID,@PanelID,@dbcolumn, @Flags ) ", new List<string>() { "@FormID", "@UserID", "@Label", "@TypeID", "@PanelID", "@dbcolumn", "@Flags" }, new List<object>() { insert_ID, 1, myString, datatypeid, panelid, ds.Tables[0].Rows[i]["COLUMN_NAME"].ToString(), 4 });
                                        }
                                    }

                                }

                                return RedirectToAction("FormDataDefination", "AdminPanel", new { id = insert_ID });
                            }
                            else
                            {
                                return RedirectToAction("FormDataDefination", "AdminPanel", new { id = insert_ID });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["alert"] = ex.Message;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }



        public IActionResult FormDataDefination(int? id)
        {
            if (Check_Login())
            {
                if (id > 0)
                {
                    FormFieldListViewModel ret = new FormFieldListViewModel();
                    ret.FormID = id;
                    ret.lst_type = new List<SelectListItem>();


                    List<FormFieldViewModel> lst_FormField = new List<FormFieldViewModel>();
                    DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Field + "  where FormID=@FormID", new List<string>() { "@FormID" }, new List<object>() { id });
                    lst_FormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(tbl_Formdata.Tables[0]);
                    ret.lstFormField = lst_FormField;

                    List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                    DataSet ds_Formfieldtype = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_FieldType + " order by name", new List<string> { }, new List<object> { });
                    if (ds_Formfieldtype != null && ds_Formfieldtype.Tables != null && ds_Formfieldtype.Tables.Count > 0)
                    {
                        lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_Formfieldtype.Tables[0]);
                        List<SelectListItem> lst_type = new List<SelectListItem>();
                        foreach (var item in lst_FormFieldType)
                        {
                            lst_type.Add(new SelectListItem() { Value = item.ID.ToString(), Text = item.name });
                        }
                        ret.lst_type = lst_type;
                    }
                    return View(ret);
                }
                else
                {
                    return Redirect("~/AdminPanel/FormCreation");
                }
            }
            else
            { return RedirectToAction("Index", "User"); }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FormDataDefination(FormFieldListViewModel model)
        {

            if (Check_Login())
            {
                int formid = Convert.ToInt32(model.FormID);
                if (model != null && model.FormID != null && model.FormID > 0 && model.lstFormField != null && model.lstFormField.Count() > 0)
                {
                    try
                    {
                        foreach (var ff_item in model.lstFormField)
                        {

                            List<string> lst_tbl_column = new List<string>();
                            List<object> lst_tbl_value = new List<object>();

                            if (ff_item.Istrash == false)
                            {
                                if (ff_item.ID > 0)///update
                                {

                                    string query = "update " + CommonClass.ConstantValue.tbl_Field + " set FormID=@FormID,UserID=@UserID,TypeID=@TypeID";
                                    lst_tbl_column.Add("@FormID");
                                    lst_tbl_value.Add(ff_item.FormID);

                                    lst_tbl_column.Add("@UserID");
                                    lst_tbl_value.Add(1);
                                    lst_tbl_column.Add("@TypeID");
                                    lst_tbl_value.Add(ff_item.TypeID);


                                    if (ff_item.dbtablelov != null)
                                    {
                                        query = query + ",dbtablelov=@dbtablelov";
                                        lst_tbl_column.Add("@dbtablelov");
                                        lst_tbl_value.Add(ff_item.dbtablelov);

                                    }
                                    else
                                    {
                                        query = query + ",dbtablelov=@dbtablelov";
                                        lst_tbl_column.Add("@dbtablelov");
                                        lst_tbl_value.Add("");
                                    }
                                    if (ff_item.lovvaluefield != null)
                                    {
                                        query = query + ",lovvaluefield=@lovvaluefield";
                                        lst_tbl_column.Add("@lovvaluefield");
                                        lst_tbl_value.Add(ff_item.lovvaluefield);

                                    }
                                    else
                                    {
                                        query = query + ",lovvaluefield=@lovvaluefield";
                                        lst_tbl_column.Add("@lovvaluefield");
                                        lst_tbl_value.Add("");
                                    }


                                    if (ff_item.dbcolumnreadlov != null)
                                    {
                                        query = query + ",dbcolumnreadlov=@dbcolumnreadlov";
                                        lst_tbl_column.Add("@dbcolumnreadlov");
                                        lst_tbl_value.Add(ff_item.dbcolumnreadlov);

                                    }
                                    else
                                    {
                                        query = query + ",dbcolumnreadlov=@dbcolumnreadlov";
                                        lst_tbl_column.Add("@dbcolumnreadlov");
                                        lst_tbl_value.Add("");
                                    }

                                    if (ff_item.dbwherelov != null)
                                    {
                                        query = query + ",dbwherelov=@dbwherelov";
                                        lst_tbl_column.Add("@dbwherelov");
                                        lst_tbl_value.Add(ff_item.dbwherelov);

                                    }
                                    else
                                    {
                                        query = query + ",dbwherelov=@dbwherelov";
                                        lst_tbl_column.Add("@dbwherelov");
                                        lst_tbl_value.Add("");
                                    }
                                    if (ff_item.lovgroupfield != null)
                                    {
                                        query = query + ",lovgroupfield=@lovgroupfield";
                                        lst_tbl_column.Add("@lovgroupfield");
                                        lst_tbl_value.Add(ff_item.lovgroupfield);

                                    }
                                    else
                                    {
                                        query = query + ",lovgroupfield=@lovgroupfield";
                                        lst_tbl_column.Add("@lovgroupfield");
                                        lst_tbl_value.Add("");
                                    }
                                    if (ff_item.dborderlov != null)
                                    {
                                        query = query + ",dborderlov=@dborderlov";
                                        lst_tbl_column.Add("@dborderlov");
                                        lst_tbl_value.Add(ff_item.dborderlov);

                                    }
                                    if (ff_item.defaultvalue != null)
                                    {
                                        query = query + ",defaultvalue=@defaultvalue";
                                        lst_tbl_column.Add("@defaultvalue");
                                        lst_tbl_value.Add(ff_item.defaultvalue);

                                    }
                                    if (ff_item.help != null)
                                    {
                                        query = query + ",help=@help";
                                        lst_tbl_column.Add("@help");
                                        lst_tbl_value.Add(ff_item.help);
                                    }
                                    if (ff_item.Label != null)
                                    {
                                        query = query + ",Label=@Label";
                                        lst_tbl_column.Add("@Label");
                                        lst_tbl_value.Add(ff_item.Label);
                                    }
                                    if (ff_item.dbcolumn != null)
                                    {
                                        query = query + ",dbcolumn=@dbcolumn";
                                        lst_tbl_column.Add("@dbcolumn");
                                        lst_tbl_value.Add(ff_item.dbcolumn);
                                    }

                                    if (ff_item.dbcolumnread != null)
                                    {
                                        query = query + ",dbcolumnread=@dbcolumnread";
                                        lst_tbl_column.Add("@dbcolumnread");
                                        lst_tbl_value.Add(ff_item.dbcolumnread);
                                    }
                                    if (ff_item.min != null)
                                    {
                                        query = query + ",min=@min";
                                        lst_tbl_column.Add("@min");
                                        lst_tbl_value.Add(ff_item.min);

                                    }
                                    if (ff_item.max != null)
                                    {
                                        query = query + ",max=@max";
                                        lst_tbl_column.Add("@max");
                                        lst_tbl_value.Add(ff_item.max);
                                    }

                                    if (ff_item.maxlength != null)
                                    {
                                        query = query + ",maxlength=@maxlength";
                                        lst_tbl_column.Add("@maxlength");
                                        lst_tbl_value.Add(ff_item.maxlength);

                                    }
                                    if (ff_item.height != null)
                                    {
                                        query = query + ",height=@height";
                                        lst_tbl_column.Add("@height");
                                        lst_tbl_value.Add(ff_item.height);
                                    }
                                    if (ff_item.width != null)
                                    {
                                        query = query + ",width=@width";
                                        lst_tbl_column.Add("@width");
                                        lst_tbl_value.Add(ff_item.width);
                                    }

                                    if (ff_item.options != null)
                                    {
                                        query = query + ",options=@options";
                                        lst_tbl_column.Add("@options");
                                        lst_tbl_value.Add(ff_item.options);
                                    }


                                    if (ff_item.Flags == null)
                                    {
                                        query = query + ",Flags=@Flags";
                                        lst_tbl_column.Add("@Flags");
                                        lst_tbl_value.Add(0);
                                    }
                                    else
                                    {
                                        query = query + ",Flags=@Flags";
                                        lst_tbl_column.Add("@Flags");
                                        lst_tbl_value.Add(ff_item.Flags);
                                    }


                                    query = query + " where Id=@Id";
                                    lst_tbl_column.Add("@Id");
                                    lst_tbl_value.Add(ff_item.ID);

                                    //SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_Field + "  set FormID = {0}, UserID = {1}, Label = {2}, TypeID = {3}, dbcolumn ={4},dbcolumnread={5},min={6}, max={7},maxlength={8},dbtablelov={9},lovvaluefield={10}, dbcolumnreadlov={11},dbwherelov={12},lovgroupfield={13},dborderlov={14},defaultvalue={15},height={16},width={17},help={18},flags={19} where ID={20}", new List<string>() { "@FormID","@UserID","@Label","@TypeID","@dbcolumn","@dbcolumnread","@min","@max","@maxlength","@dbtablelov","@lovvaluefield","@dbcolumnreadlov","@dbwherelov","@lovgroupfield","@dborderlov","@defaultvalue","@height","@width","@help", "@flags","@ID"
                                    // }, new List<object>() { ff_item.FormID,1,ff_item.Label,ff_item.TypeID,ff_item.dbcolumn,ff_item.dbcolumnread,ff_item.min,ff_item.max,ff_item.maxlength,ff_item.dbtablelov,ff_item.lovvaluefield,ff_item.dbcolumnreadlov,ff_item.dbwherelov,ff_item.lovgroupfield,ff_item.dborderlov,ff_item.defaultvalue,ff_item.height,ff_item.width,ff_item.help, ff_item.Flags, ff_item.ID});

                                    SQLServerDBConn.RunUpdateQuery(query, lst_tbl_column, lst_tbl_value);

                                }
                                else  ////insert
                                {
                                    string strkey = "";
                                    string strVal = "";

                                    if (!String.IsNullOrEmpty(ff_item.Label))
                                    {



                                        string query = "insert into " + CommonClass.ConstantValue.tbl_Field + "";


                                        strkey = "FormID";
                                        strVal = "@FormID";

                                        lst_tbl_column.Add("@FormID");
                                        lst_tbl_value.Add(model.FormID);
                                        strkey = strkey + ",UserID";
                                        strVal = strVal + ",@UserID";

                                        lst_tbl_column.Add("@UserID");
                                        lst_tbl_value.Add(1);


                                        strkey = strkey + ",TypeID";
                                        strVal = strVal + ",@TypeID";
                                        lst_tbl_column.Add("@TypeID");
                                        lst_tbl_value.Add(ff_item.TypeID);



                                        strkey = strkey + ",PanelID";
                                        strVal = strVal + ",@PanelID";
                                        lst_tbl_column.Add("@PanelID");


                                        int panelid = datatablePanelcreation(Convert.ToInt32(model.FormID));
                                        lst_tbl_value.Add(panelid);


                                        if (ff_item.dbtablelov != null)
                                        {
                                            strkey = strkey + ",dbtablelov";
                                            strVal = strVal + ",@dbtablelov";

                                            lst_tbl_column.Add("@dbtablelov");
                                            lst_tbl_value.Add(ff_item.dbtablelov);

                                        }
                                        if (ff_item.lovvaluefield != null)
                                        {
                                            strkey = strkey + ",lovvaluefield";
                                            strVal = strVal + ",@lovvaluefield";

                                            lst_tbl_column.Add("@lovvaluefield");
                                            lst_tbl_value.Add(ff_item.lovvaluefield);

                                        }
                                        if (ff_item.dbcolumnreadlov != null)
                                        {
                                            strkey = strkey + ",dbcolumnreadlov";
                                            strVal = strVal + ",@dbcolumnreadlov";

                                            lst_tbl_column.Add("@dbcolumnreadlov");
                                            lst_tbl_value.Add(ff_item.dbcolumnreadlov);

                                        }
                                        if (ff_item.dbwherelov != null)
                                        {
                                            strkey = strkey + ",dbwherelov";
                                            strVal = strVal + ",@dbwherelov";
                                            lst_tbl_column.Add("@dbwherelov");
                                            lst_tbl_value.Add(ff_item.dbwherelov);

                                        }
                                        if (ff_item.lovgroupfield != null)
                                        {
                                            strkey = strkey + ",lovgroupfield";
                                            strVal = strVal + ",@lovgroupfield";
                                            lst_tbl_column.Add("@lovgroupfield");
                                            lst_tbl_value.Add(ff_item.lovgroupfield);

                                        }
                                        if (ff_item.dborderlov != null)
                                        {
                                            strkey = strkey + ",dborderlov";
                                            strVal = strVal + ",@dborderlov";

                                            lst_tbl_column.Add("@dborderlov");
                                            lst_tbl_value.Add(ff_item.dborderlov);

                                        }
                                        if (ff_item.defaultvalue != null)
                                        {
                                            strkey = strkey + ",defaultvalue";
                                            strVal = strVal + ",@defaultvalue";

                                            lst_tbl_column.Add("@defaultvalue");
                                            lst_tbl_value.Add(ff_item.defaultvalue);

                                        }
                                        if (ff_item.help != null)
                                        {
                                            strkey = strkey + ",help";
                                            strVal = strVal + ",@help";

                                            lst_tbl_column.Add("@help");
                                            lst_tbl_value.Add(ff_item.help);
                                        }
                                        if (ff_item.Label != null)
                                        {

                                            strkey = strkey + ",Label";
                                            strVal = strVal + ",@Label";

                                            lst_tbl_column.Add("@Label");
                                            lst_tbl_value.Add(ff_item.Label);
                                        }
                                        if (ff_item.dbcolumn != null)
                                        {
                                            strkey = strkey + ",dbcolumn";
                                            strVal = strVal + ",@dbcolumn";

                                            ff_item.dbcolumn = ff_item.dbcolumn.ToString().Replace(" ", "_");
                                            ff_item.dbcolumn = ff_item.dbcolumn.ToString().Replace(" ", "_");
                                            lst_tbl_column.Add("@dbcolumn");
                                            lst_tbl_value.Add(ff_item.dbcolumn);
                                        }
                                        else
                                        {
                                            if (!String.IsNullOrEmpty(ff_item.Label))
                                                ff_item.dbcolumn = ff_item.Label.ToString().Replace(" ", "_");
                                        }
                                        if (ff_item.dbcolumnread != null)
                                        {
                                            strkey = strkey + ",dbcolumnread";
                                            strVal = strVal + ",@dbcolumnread";

                                            lst_tbl_column.Add("@dbcolumnread");
                                            lst_tbl_value.Add(ff_item.dbcolumnread);
                                        }
                                        if (ff_item.min != null)
                                        {
                                            strkey = strkey + ",min";
                                            strVal = strVal + ",@min";

                                            query = query + ",min=@min";
                                            lst_tbl_column.Add("@min");
                                            lst_tbl_value.Add(ff_item.min);

                                        }
                                        if (ff_item.max != null)
                                        {
                                            strkey = strkey + ",max";
                                            strVal = strVal + ",@max";

                                            lst_tbl_column.Add("@max");
                                            lst_tbl_value.Add(ff_item.max);
                                        }

                                        if (ff_item.maxlength != null)
                                        {
                                            strkey = strkey + ",maxlength";
                                            strVal = strVal + ",@maxlength";

                                            lst_tbl_column.Add("@maxlength");
                                            lst_tbl_value.Add(ff_item.maxlength);

                                        }
                                        if (ff_item.height != null)
                                        {
                                            strkey = strkey + ",height";
                                            strVal = strVal + ",@height";


                                            lst_tbl_column.Add("@height");
                                            lst_tbl_value.Add(ff_item.height);
                                        }
                                        if (ff_item.width != null)
                                        {
                                            strkey = strkey + ",width";
                                            strVal = strVal + ",@width";

                                            lst_tbl_column.Add("@width");
                                            lst_tbl_value.Add(ff_item.width);
                                        }

                                        if (ff_item.options != null)
                                        {
                                            strkey = strkey + ",options";
                                            strVal = strVal + ",@options";
                                            lst_tbl_column.Add("@options");
                                            lst_tbl_value.Add(ff_item.options);
                                        }

                                        if (ff_item.Flags == null)
                                        {
                                            strkey = strkey + ",Flags";
                                            strVal = strVal + ",@Flags";

                                            lst_tbl_column.Add("@Flags");
                                            lst_tbl_value.Add(4);
                                        }
                                        else
                                        {
                                            strkey = strkey + ",Flags";
                                            strVal = strVal + ",@Flags";

                                            lst_tbl_column.Add("@Flags");
                                            lst_tbl_value.Add(ff_item.Flags);
                                        }


                                        strkey = strkey + ",CreationDate";
                                        strVal = strVal + ",@CreationDate";
                                        lst_tbl_column.Add("@CreationDate");
                                        lst_tbl_value.Add(DateTime.Now);


                                        query = query + "(" + strkey + ")" + "values(" + strVal + ")";
                                        SQLServerDBConn.RunInsertQuery(query, lst_tbl_column, lst_tbl_value);
                                    }

                                    //SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_Field + " (FormID, UserID,Label, TypeID, dbcolumn, dbcolumnread, min, max, maxlength, dbtablelov, lovvaluefield, dbcolumnreadlov, dbwherelov, lovgroupfield, dborderlov, defaultvalue, height, width, help, ID) values (@FormID,@UserID,@Label, @TypeID, @dbcolumn, @dbcolumnread, @min, @max, @maxlength, @dbtablelov, @lovvaluefield, @dbcolumnreadlov, @dbwherelov, @lovgroupfield, @dborderlov, @defaultvalue, @height, @width, @help)", new List<string>() { "@FormID","@UserID","@Label","@TypeID","@dbcolumn","@dbcolumnread","@min","@max","@maxlength","@dbtablelov","@lovvaluefield","@dbcolumnreadlov","@dbwherelov","@lovgroupfield","@dborderlov","@defaultvalue","@height","@width","@help"}, new List<object>(){ff_item.FormID,ff_item.UserID,ff_item.Label,ff_item.TypeID,ff_item.dbcolumn,ff_item.dbcolumnread,ff_item.min,ff_item.max,ff_item.maxlength,ff_item.dbtablelov,ff_item.lovvaluefield,ff_item.dbcolumnreadlov,ff_item.dbwherelov,ff_item.lovgroupfield,ff_item.dborderlov,ff_item.defaultvalue,ff_item.height,ff_item.width,ff_item.help});
                                }
                            }
                            else if (ff_item.ID > 0)  ////delete
                            {
                                SQLServerDBConn.RunDeleteQuery("Delete from " + CommonClass.ConstantValue.tbl_Field + " where id={0} ", new List<string>() { "@id" }, new List<object>() { ff_item.ID });

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["alert"] = ex.Message;
                    }


                    model.lstFormField = (from p in model.lstFormField
                                          where p.Istrash == false
                                          select p).ToList();
                    string str = "";
                    IList<FormFieldViewModel> checklist1 = model.lstFormField;
                    IList<FormFieldViewModel> lstfield = getfieldsbyformid(formid);

                    //try
                    //{
                    //    if (checklist1 != null)
                    //    {
                    //        List<string> lst_tbl_column_del = new List<string>();
                    //        List<object> lst_tbl_value_del = new List<object>();
                    //        foreach (FormFieldViewModel obj1 in checklist1)
                    //        {
                    //            List<string> lst_tbl_column = new List<string>();
                    //            List<object> lst_tbl_value = new List<object>();
                    //            List<string> lst_tbl_key = new List<string>();
                    //            var check = new FormFieldViewModel();

                    //            lst_tbl_key.Add("FormID");
                    //            lst_tbl_key.Add("UserID");
                    //            lst_tbl_key.Add("Label");
                    //            lst_tbl_key.Add("TypeID");
                    //            lst_tbl_key.Add("PanelID");
                    //            lst_tbl_key.Add("dbcolumn");
                    //            lst_tbl_key.Add("Flags");

                    //            obj1.FormID = model.FormID;
                    //            lst_tbl_value.Add(obj1.FormID);
                    //            lst_tbl_value.Add("1");
                    //            lst_tbl_value.Add(obj1.Label);
                    //            lst_tbl_value.Add(obj1.TypeID);
                    //            if (String.IsNullOrEmpty(obj1.dbcolumn))
                    //            {
                    //                if (!String.IsNullOrEmpty(obj1.Label))
                    //                    obj1.dbcolumn = obj1.Label.ToString().Replace(" ", "_");
                    //            }


                    //            int FormID = Convert.ToInt32(obj1.FormID);
                    //            obj1.PanelID = datatablePanelcreation(FormID);
                    //            lst_tbl_value.Add(obj1.PanelID);
                    //            lst_tbl_value.Add(obj1.dbcolumn);
                    //            lst_tbl_value.Add(obj1.Flags);
                    //            lst_tbl_column = MargeStringInFrontOfAllDataInStringList("@", lst_tbl_key);
                    //            string qurey_Str = "";
                    //            if(obj1.ID != null)
                    //            {
                    //                check = (from k in lstfield
                    //                         where k.ID == obj1.ID
                    //                         select k).FirstOrDefault();
                    //                if (check != null)
                    //                {
                    //                    lst_tbl_column.Add("@Id");
                    //                    lst_tbl_value.Add(obj1.ID);
                    //                    if (!String.IsNullOrEmpty(obj1.Label))
                    //                    {
                    //                        qurey_Str = "update " + CommonClass.ConstantValue.tbl_Field + " set  FormID=@FormID,UserID=@UserID,Label=@Label,TypeID=@TypeID,PanelID=@PanelID,dbcolumn=@dbcolumn, Flags=@Flags where Id=@Id";
                    //                        SQLServerDBConn.RunUpdateQuery(qurey_Str, lst_tbl_column, lst_tbl_value);

                    //                        if (str == "")
                    //                        {
                    //                            str = obj1.ID.ToString();
                    //                        }
                    //                        else
                    //                        {
                    //                            str = str + "," + obj1.ID.ToString();
                    //                        }
                    //                    }
                    //                }
                    //                else
                    //                {
                    //                    if (!String.IsNullOrEmpty(obj1.Label))
                    //                    {
                    //                        qurey_Str = "insert into " + CommonClass.ConstantValue.tbl_Field + "(FormID,UserID,Label,TypeID,PanelID,dbcolumn,Flags) VALUES( " + string.Join(',', lst_tbl_column) + " ) ";
                    //                        var insert_ID = SQLServerDBConn.RunInsertQuery(qurey_Str, lst_tbl_column, lst_tbl_value, true);

                    //                        if (str == "")
                    //                        {
                    //                            str = insert_ID.ToString();
                    //                        }
                    //                        else
                    //                        {
                    //                            str = str + "," + insert_ID.ToString();

                    //                        }
                    //                    }
                    //                }
                    //            }
                    //            else
                    //            {
                    //                if (!String.IsNullOrEmpty(obj1.Label))
                    //                {

                    //                    qurey_Str = "insert into " + CommonClass.ConstantValue.tbl_Field + "(FormID,UserID,Label,TypeID,PanelID,dbcolumn,Flags) VALUES( " + string.Join(',', lst_tbl_column) + " ) ";
                    //                    var insert_ID = SQLServerDBConn.RunInsertQuery(qurey_Str, lst_tbl_column, lst_tbl_value, true);
                    //                    if (str == "")
                    //                    {
                    //                        str = insert_ID.ToString();
                    //                    }
                    //                    else
                    //                    {
                    //                        str = str + "," + insert_ID.ToString();

                    //                    }
                    //                }
                    //            }

                    //        }

                    //        if (str != "")
                    //        {

                    //            string getdelete = "delete from " + CommonClass.ConstantValue.tbl_Field + " where FormID='" + formid + "' and ID not in(" + str + ")";
                    //            // string getdelete = "delete from " + CommonClass.ConstantValue.tbl_Field + " where FormID=@formid and ID not in(@str)";
                    //            lst_tbl_column_del.Add("@formid");
                    //            lst_tbl_column_del.Add("@str");
                    //            lst_tbl_value_del.Add(formid);
                    //            lst_tbl_value_del.Add(str);
                    //            SQLServerDBConn.RunDeleteQuery(getdelete, new List<string> { }, new List<object> { });
                    //            //SQLServerDBConn.RunDeleteQuery(getdelete, lst_tbl_column_del, lst_tbl_value_del);
                    //        }

                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    TempData["alert"] = ex.Message;
                    //    return RedirectToAction("FormDataDefination", "AdminPanel", new { id = formid });
                    //}
                }
                //  return View();
                return RedirectToAction("CreatePanel", "AdminPanel", new { id = formid });
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult FormDataDefinationDetail(int? id)
        {

            if (Check_Login())
            {
                if (id != null)
                {
                    FormFieldListViewModel res = new FormFieldListViewModel();
                    res.FormID = id;
                    List<FormFieldViewModel> lst = getfieldsbyformid(Convert.ToInt32(id));

                    foreach (var k in lst)
                    {
                        int kk = Convert.ToInt32(k.TypeID);
                        string strtypename = getnamebyTypeID(kk);
                        k.Fieldtypename = strtypename;

                    }

                    if (lst.Count > 0)
                    {
                        res.lstFormField = lst;

                        return View(res);

                    }

                }

                return RedirectToAction("FormDataDefination", "AdminPanel", new { id = id });

            }
            else
            { return RedirectToAction("Index", "User"); }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FormDataDefinationDetail(FormFieldListViewModel model)
        {
            if (Check_Login())
            {
                int formid = Convert.ToInt32(model.FormID);
                if (model.lstFormField != null && model.lstFormField.Count() > 0)
                {
                    IList<FormFieldViewModel> checklist1 = model.lstFormField;
                    try
                    {

                        foreach (FormFieldViewModel obj1 in checklist1)
                        {
                            List<string> lst_tbl_column = new List<string>();
                            List<object> lst_tbl_value = new List<object>();
                            string strtypeid = (obj1.Fieldtypename);
                            int fieldid = Convert.ToInt32(obj1.ID);

                            lst_tbl_column.Add("@fieldid");
                            lst_tbl_value.Add(fieldid);

                            lst_tbl_column.Add("@required");
                            lst_tbl_value.Add(obj1.required);
                            string query = "";

                            if (strtypeid.ToLower().Trim() == "boolean")
                            {
                                //  query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                query = "update EvoDico_field set format=@format, required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            else if (strtypeid.ToLower().Trim() == "date")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format.ToString()))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);

                            }
                            else if (strtypeid.ToLower().Trim() == "email")
                            {
                                query = "update EvoDico_field set required=@required where ID=@fieldid";
                                //lst_tbl_column.Add("@format");
                                //lst_tbl_value.Add(obj1.format);

                            }
                            else if (strtypeid.ToLower().Trim() == "list of values")
                            {
                                query = "update EvoDico_field set options=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.options))
                                {
                                    obj1.options = "";
                                }
                                lst_tbl_value.Add(obj1.options);

                            }
                            else if (strtypeid.ToLower().Trim() == "text")
                            {
                                query = "update EvoDico_field set maxlength=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.maxlength.ToString()))
                                {
                                    obj1.maxlength = 100;
                                }
                                lst_tbl_value.Add(obj1.maxlength);
                            }
                            else if (strtypeid.ToLower().Trim() == "text multiline")
                            {
                                query = "update EvoDico_field set maxlength=@format,height=@height,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.maxlength.ToString()))
                                {
                                    obj1.maxlength = 100;
                                }
                                if (String.IsNullOrEmpty(obj1.height.ToString()))
                                {
                                    obj1.height = 1;
                                }
                                lst_tbl_value.Add(obj1.maxlength);
                                lst_tbl_column.Add("@height");
                                lst_tbl_value.Add(obj1.height);
                            }
                            else if (strtypeid.ToLower().Trim() == "url")
                            {
                                query = "update EvoDico_field set required=@required where ID=@fieldid";
                            }
                            else if (strtypeid.ToLower().Trim() == "html")
                            {
                                query = "update EvoDico_field set maxlength=@format,height=@height,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.maxlength.ToString()))
                                {
                                    obj1.maxlength = 100;
                                }
                                lst_tbl_value.Add(obj1.maxlength);
                                lst_tbl_column.Add("@height");
                                if (String.IsNullOrEmpty(obj1.height.ToString()))
                                {
                                    obj1.height = 1;
                                }

                                lst_tbl_value.Add(obj1.height);
                            }
                            else if (strtypeid.ToLower().Trim() == "decimal")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);

                            }
                            else if (strtypeid.ToLower().Trim() == "integer")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            else if (strtypeid.ToLower().Trim() == "image")
                            {
                                query = "update EvoDico_field set required=@required where ID=@fieldid";

                            }
                            else if (strtypeid.ToLower().Trim() == "document")
                            {
                                query = "update EvoDico_field set required=@required where ID=@fieldid";


                            }
                            else if (strtypeid.ToLower().Trim() == "date-time")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            else if (strtypeid.ToLower().Trim() == "time")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            else if (strtypeid.ToLower().Trim() == "bigint")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            else if (strtypeid.ToLower().Trim() == "smallint")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            else if (strtypeid.ToLower().Trim() == "money")
                            {
                                query = "update EvoDico_field set format=@format,required=@required where ID=@fieldid";
                                lst_tbl_column.Add("@format");
                                if (String.IsNullOrEmpty(obj1.format))
                                {
                                    obj1.format = "";
                                }
                                lst_tbl_value.Add(obj1.format);
                            }
                            SQLServerDBConn.RunUpdateQuery(query, lst_tbl_column, lst_tbl_value);
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["alert"] = ex.Message;
                        return RedirectToAction("FormDataDefinationDetail", "AdminPanel", new { id = model.FormID });
                    }

                }
                return RedirectToAction("CreatePanel", "AdminPanel", new { id = model.FormID });
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult CreatePanel(int? id)
        {
            if (Check_Login())
            {
                FormPanelListViewModel pnl = new FormPanelListViewModel();
                fillPermission();
                if (id > 0)
                {
                    pnl.lst_FormPanel = new List<FormPanelListViewModel>();
                    pnl.PanelCount = 0;
                    ///fill all panel detail basis on form id
                    string pnl_str = "select * from " + CommonClass.ConstantValue.tbl_Panel + " where formid={0} ";
                    DataSet ds_pnl = SQLServerDBConn.RunSelectQuery(pnl_str, new List<string>() { "@formid" }, new List<object>() { id });
                    if (ds_pnl != null && ds_pnl.Tables != null && ds_pnl.Tables.Count > 0)
                    {
                        pnl.lst_FormPanel = GenericFunctions.ConvertDataTable<FormPanelListViewModel>(ds_pnl.Tables[0]);

                        pnl.PanelCount = pnl.lst_FormPanel.Count - 1;
                    }

                    pnl.FormID = id;
                }
                return View(pnl);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePanel(FormPanelListViewModel model, string btncmd)
        { 
            if (Check_Login())
            {
                FormPanelListViewModel pnl = new FormPanelListViewModel();
                fillPermission();
                if (model.FormID > 0)
                {
                    if (model.lst_FormPanel != null && model.lst_FormPanel.Count > 0)
                    {
                        try
                        {
                            foreach (var item in model.lst_FormPanel)
                            {
                                // if checkbox unchecked then include that row else ignore..
                                if (item.chkSelect == false)
                                {
                                    ///if current panel update


                                    item.PermissionSegmentID = item.PermissionSegmentID != null ? item.PermissionSegmentID : 0;

                                    if (item.ID > 0)
                                    {
                                        SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_Panel + " set FormID={0}, UserID={1}, TypeID={2}, ModeID={3}, TabID={4}, Label={5}, Width={6}, CreationDate=@CreationDate, PermissionSegmentID=@PermissionSegmentID where ID=@ID", new List<string>() { "@FormID", "@UserID", "@TypeID", "@ModeID", "@TabID", "@Label", "@Width", "@CreationDate", "@PermissionSegmentID", "@ID" }, new List<object>() { item.FormID, login_User_ID, item.TypeID, item.ModeID, item.TabID, item.Label, item.Width, DateTime.Now, item.PermissionSegmentID, item.ID });
                                    }
                                    else  ////create new panel
                                    {
                                        SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_Panel + " ( FormID, UserID, TypeID, ModeID, TabID, Label, Width, CreationDate, PermissionSegmentID ) values (@FormID, @UserID, @TypeID, @ModeID, @TabID, @Label, @Width, @CreationDate, @PermissionSegmentID ) ", new List<string>() { "@FormID", "@UserID", "@TypeID", "@ModeID", "@TabID", "@Label", "@Width", "@CreationDate", "@PermissionSegmentID" }, new List<object>() { model.FormID, login_User_ID, 1, 1, 0, item.Label, item.Width, DateTime.Now, item.PermissionSegmentID });
                                    }
                                }
                                else if (item.ID > 0)  ////delete existing panel
                                {
                                    SQLServerDBConn.RunDeleteQuery("Delete from " + CommonClass.ConstantValue.tbl_Panel + " where id={0} ", new List<string>() { "@id" }, new List<object>() { item.ID });
                                }
                            }
                        }
                        catch (Exception ex) { TempData["alert"] = ex.Message; }
                    }
                }
                // return View(pnl);
                return RedirectToAction("FillPanel", "AdminPanel", new { id = model.FormID });
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }



        public IActionResult FillPanel(int? id)
        {

            if (Check_Login())
            {
                FormFieldListViewModel ret = new FormFieldListViewModel();
                if (id > 0)
                {
                    ret.lstFormField = new List<FormFieldViewModel>();
                    ret.lstFormPanel = new List<FormPanelViewModel>();
                    ret.sli_lst = new List<SelectListItem>();
                    ret.FormID = id;
                    try
                    {
                        ///get from field
                        DataSet ds_field = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Field + "] where formid=@formid ", new List<string>() { "@formid" }, new List<object>() { id });
                        ret.lstFormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_field.Tables[0]);

                        ///get form panel
                        DataSet ds_panel = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Panel + "] where formid=@formid ", new List<string>() { "@formid" }, new List<object>() { id });
                        ret.lstFormPanel = GenericFunctions.ConvertDataTable<FormPanelViewModel>(ds_panel.Tables[0]);


                        List<SelectListItem> temp_sli_lst = new List<SelectListItem>();
                        foreach (var item in ret.lstFormPanel)
                        {
                            temp_sli_lst.Add(new SelectListItem() { Value = item.ID.ToString(), Text = item.Label.ToString().Trim() });
                        }
                        ret.sli_lst = temp_sli_lst;
                    }
                    catch (Exception ex) { TempData["alert"] = ex.Message; }
                }
                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FillPanel(FormFieldListViewModel model, string btncmd)
        {

            if (Check_Login())
            {
                FormFieldListViewModel ret = new FormFieldListViewModel();
                if (model.ID > 0)
                {
                    if (model.lstFormField != null && model.lstFormField.Count > 0)
                    {
                        try
                        {
                            foreach (var item in model.lstFormField)
                            {
                                SQLServerDBConn.RunUpdateQuery("update [" + CommonClass.ConstantValue.tbl_Field + "] set PanelID=@PanelID, width=@width where ID=@ID and FormID=@FormID ", new List<string>() { "@PanelID", "@width", "@ID", "@FormID" }, new List<object>() { item.PanelID, item.width, item.ID, item.FormID });
                            }
                        }
                        catch (Exception ex)
                        {
                            TempData["alert"] = ex.Message;
                            return View(model);
                        }
                    }
                }
                return RedirectToAction("LaunchApp", "AdminPanel", new { id = model.FormID });
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }



        public IActionResult LaunchApp(int? id)
        {

            if (Check_Login())
            {

                AppViewModel ret = new AppViewModel();
                try
                {
                    if (id > 0)
                    {
                        /////get from detail
                        DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Form + "] where id = @id ", new List<string>() { "@id" }, new List<object>() { id });
                        List<FormCantrolViewModel> lstFormCantrol = new List<FormCantrolViewModel>();
                        lstFormCantrol = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_form.Tables[0]);
                        if (lstFormCantrol != null && lstFormCantrol.Count > 0 && string.IsNullOrEmpty(lstFormCantrol[0].dbcolumnpk))
                        {
                            ret.FormId = id;
                        }
                        else
                        {
                            ret.FormId = 0;
                            ret.FormId = id;
                        }
                    }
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
        public IActionResult LaunchApp(AppViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                AppViewModel ret = new AppViewModel();
                try
                {
                    string SuccessForm = "";
                    string SuccessForm1 = "";
                    if (model.FormId > 0)
                    {
                        if (btncmd == "Run")
                        {
                            /////get from detail
                            DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Form + "] where id = @id ", new List<string>() { "@id" }, new List<object>() { model.FormId });
                            List<FormCantrolViewModel> lstFormCantrol = new List<FormCantrolViewModel>();
                            lstFormCantrol = GenericFunctions.ConvertDataTable<FormCantrolViewModel>(ds_form.Tables[0]);

                            //if (lstFormCantrol != null && lstFormCantrol.Count > 0 && string.IsNullOrEmpty(lstFormCantrol[0].dbcolumnpk))
                            if (lstFormCantrol != null && lstFormCantrol.Count > 0)
                            {
                                foreach (var f_item in lstFormCantrol)
                                {
                                    //based on dbcolumnpk value create table if value is null else update... 
                                    if (String.IsNullOrEmpty(f_item.dbcolumnpk))
                                    {
                                        ///get field detail
                                        DataSet ds_field = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Field + "] where FormID = @FormID ", new List<string>() { "@FormID" }, new List<object>() { f_item.ID });

                                        List<FormFieldViewModel> lstFormField = new List<FormFieldViewModel>();
                                        lstFormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_field.Tables[0]);

                                        ///get field type detail
                                        DataSet ds_FieldType = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_FieldType + "]  ");
                                        List<FormFieldTypeViewModel> lstFormFieldType = new List<FormFieldTypeViewModel>();
                                        lstFormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_FieldType.Tables[0]);


                                        string create_String = @"CREATE TABLE [" + f_item.dbtable + "] ( [ID] [int] IDENTITY(1,1) NOT NULL  PRIMARY KEY, [UserID] [int] NULL  DEFAULT ((1)), [Publish] [int] NULL DEFAULT ((1)), [CommentCount] [smallint] NULL  DEFAULT ((0)), [CreationDate] [datetime] null DEFAULT (Getdate())  ";


                                        if (lstFormField != null && lstFormField.Count > 0)
                                        {
                                            foreach (var ff_item in lstFormField)
                                            {
                                                var fType = (from ft in lstFormFieldType
                                                             where ft.ID == ff_item.TypeID
                                                             select ft).FirstOrDefault();

                                                if (fType.sqlname == "nvarchar" && ff_item.maxlength > 4000)
                                                {
                                                    create_String += ", [" + ff_item.dbcolumn + "]  " + fType.sqlname + "(MAX)  null  ";
                                                }
                                                else if (fType.sqlname == "nvarchar")
                                                {
                                                    create_String += ", [" + ff_item.dbcolumn + "]  " + fType.sqlname + "(" + ff_item.maxlength + ")  null  ";
                                                }
                                                else
                                                {
                                                    create_String += ", [" + ff_item.dbcolumn + "]  [" + fType.sqlname + "]  null  ";
                                                }
                                            }
                                        }
                                        create_String += "  ) ";

                                        SQLServerDBConn.RunCreateTable(create_String);

                                        if (!String.IsNullOrEmpty(f_item.dbtablecomments))
                                        {
                                            string create_cmmnt = @"CREATE TABLE [" + f_item.dbtablecomments + "] ( [ID] [int] IDENTITY(1,1) NOT NULL  PRIMARY KEY, [Comments] nvarchar(MAX) NULL,[DataID] [int] NULL,[ParentID] [int] NULL, [UserID] [int] NULL, [CreationDate] [datetime] null DEFAULT (Getdate()), [IsTrash] [bit] NULL)";
                                            SQLServerDBConn.RunCreateTable(create_cmmnt);

                                        }


                                        SQLServerDBConn.RunUpdateQuery("Update [" + CommonClass.ConstantValue.tbl_Form + "] set dbcolumnpk = @dbcolumnpk where id = @id ", new List<string>() { "@dbcolumnpk", "@id" }, new List<object>() { "ID", f_item.ID });

                                        if (lstFormField != null && lstFormField.Count > 0)
                                        {
                                            foreach (var t_ff_item in lstFormField)
                                            {
                                                var fType = (from ft in lstFormFieldType
                                                             where ft.ID == t_ff_item.TypeID
                                                             select ft).FirstOrDefault();

                                                if (fType.xmlname == "lov")
                                                {
                                                    t_ff_item.dbcolumn = t_ff_item.Label.Trim().ToUpper().Replace(" ", "_") + "Text";

                                                    t_ff_item.dbtablelov = f_item.dbtable + t_ff_item.Label.Trim().ToUpper().Replace(" ", "_");

                                                    SQLServerDBConn.RunCreateTable("create TABLE [" + t_ff_item.dbtablelov + "] ( [ID] [int] IDENTITY(1,1) NOT NULL  PRIMARY KEY, [Name] nvarchar(255) NULL )");

                                                    if (!string.IsNullOrEmpty(t_ff_item.options))
                                                    {
                                                        foreach (var lov_item in t_ff_item.options.Split(','))
                                                        {
                                                            SQLServerDBConn.RunInsertQuery("insert into [" + t_ff_item.dbtablelov + "] (Name) VALUES(@Name) ", new List<string>() { "@Name" }, new List<object>() { lov_item.ToString() });
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    t_ff_item.dbtablelov = "";
                                                }

                                                SQLServerDBConn.RunUpdateQuery("Update [" + CommonClass.ConstantValue.tbl_Field + "] set dbcolumnread = @dbcolumnread, dbtablelov = @dbtablelov where id=@id ", new List<string>() { "@dbcolumnread", "@dbtablelov", "@id" }, new List<object>() { t_ff_item.dbcolumn.Trim().ToUpper(), t_ff_item.dbtablelov, t_ff_item.ID });
                                            }
                                        }
                                        SuccessForm += f_item.Title + ",";
                                    }
                                    else
                                    {
                                        ///get field detail
                                        DataSet ds_field = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_Field + "] where FormID = @FormID ", new List<string>() { "@FormID" }, new List<object>() { f_item.ID });
                                        List<FormFieldViewModel> lstFormField = new List<FormFieldViewModel>();
                                        lstFormField = GenericFunctions.ConvertDataTable<FormFieldViewModel>(ds_field.Tables[0]);

                                        ///get field type detail
                                        DataSet ds_FieldType = SQLServerDBConn.RunSelectQuery("select * from [" + CommonClass.ConstantValue.tbl_FieldType + "]  ");
                                        List<FormFieldTypeViewModel> lstFormFieldType = new List<FormFieldTypeViewModel>();
                                        lstFormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_FieldType.Tables[0]);



                                        if (!String.IsNullOrEmpty(f_item.dbtablecomments))
                                        {


                                            string strquery = "select count(*) from information_schema.tables where table_name = @table_name";

                                            DataSet dstableexist = SQLServerDBConn.RunSelectQuery(strquery, new List<string>() { "@table_name" }, new List<object>() { f_item.dbtablecomments });

                                            var checktbl = Convert.ToInt32(dstableexist.Tables[0].Rows[0][0]);

                                            if (checktbl == 0)
                                            {
                                                string create_cmmnt = @"CREATE TABLE [" + f_item.dbtablecomments + "] ( [ID] [int] IDENTITY(1,1) NOT NULL  PRIMARY KEY, [Comments] nvarchar(MAX) NULL,[DataID] [int] NULL,[ParentID] [int] NULL, [UserID] [int] NULL, [CreationDate] [datetime] null DEFAULT (Getdate()), [IsTrash] [bit] NULL)";
                                                SQLServerDBConn.RunCreateTable(create_cmmnt);
                                            }

                                        }

                                        foreach (var ff_item in lstFormField)
                                        {
                                            var fType = (from ft in lstFormFieldType
                                                         where ft.ID == ff_item.TypeID
                                                         select ft).FirstOrDefault();
                                            string str = "";

                                            var con = GetConnectionString(f_item.DataSourceId.ToString());
                                            ChangeConnection(con);

                                            if (fType.sqlname == "nvarchar" && ff_item.maxlength > 4000)
                                            {
                                                str = "IF NOT EXISTS(SELECT * FROM  syscolumns WHERE   id = OBJECT_ID('" + f_item.dbtable + "')AND name = '" + ff_item.dbcolumn + "') ALTER TABLE[" + f_item.dbtable + "] ADD [" + ff_item.dbcolumn + "] " + fType.sqlname + "(MAX)  null";
                                            }
                                            else if (fType.sqlname == "nvarchar")
                                            {
                                                // this query is check column not exist the add the column

                                                str = "IF NOT EXISTS(SELECT * FROM  syscolumns WHERE   id = OBJECT_ID('" + f_item.dbtable + "')AND name = '" + ff_item.dbcolumn + "') ALTER TABLE[" + f_item.dbtable + "] ADD [" + ff_item.dbcolumn + "] " + fType.sqlname + "(" + ff_item.maxlength + ")  null";
                                            }
                                            else
                                            {
                                                // create_String += ", [" + ff_item.dbcolumn + "]  [" + fType.sqlname + "]  null  ";
                                                str = "IF NOT EXISTS(SELECT * FROM syscolumns WHERE   id = OBJECT_ID('[" + f_item.dbtable + "]')AND name = '" + ff_item.dbcolumn + "') ALTER TABLE[" + f_item.dbtable + "] ADD [" + ff_item.dbcolumn + "] " + fType.sqlname + "  null";
                                            }
                                            SQLServerDBConn.RunCreateTable(str);
                                        }

                                        DataSet ds_allcolumn = SQLServerDBConn.RunSelectQuery("SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '" + f_item.dbtable + "'");

                                        for (int i = 5; i < ds_allcolumn.Tables[0].Rows.Count; i++)
                                        {
                                            string strval = ds_allcolumn.Tables[0].Rows[i][0].ToString();
                                            var res = (from k in lstFormField
                                                       where k.dbcolumn == strval
                                                       select k).FirstOrDefault();
                                            if (res == null)
                                            {
                                                SQLServerDBConn.RunCreateTable("ALTER table " + f_item.dbtable + " DROP COLUMN " + strval + " ");
                                            }


                                        }

                                        if (lstFormField != null && lstFormField.Count > 0)
                                        {
                                            foreach (var t_ff_item in lstFormField)
                                            {
                                                var fType = (from ft in lstFormFieldType
                                                             where ft.ID == t_ff_item.TypeID
                                                             select ft).FirstOrDefault();

                                                if (fType.xmlname == "lov")
                                                {
                                                    t_ff_item.dbcolumn = t_ff_item.Label.Trim().ToUpper().Replace(" ", "_") + "Text";

                                                    if (String.IsNullOrEmpty(t_ff_item.dbtablelov))
                                                    {
                                                        t_ff_item.dbtablelov = f_item.dbtable + t_ff_item.Label.Trim().ToUpper().Replace(" ", "_");
                                                    }


                                                    string strquery = "select count(*) from information_schema.tables where table_name = @table_name";

                                                    DataSet dstableexistance = SQLServerDBConn.RunSelectQuery(strquery, new List<string>() { "@table_name" }, new List<object>() { t_ff_item.dbtablelov });

                                                    var res = Convert.ToInt32(dstableexistance.Tables[0].Rows[0][0]);

                                                    if (res == 0)
                                                    {
                                                        SQLServerDBConn.RunCreateTable("create TABLE [" + t_ff_item.dbtablelov + "] ( [ID] [int] IDENTITY(1,1) NOT NULL  PRIMARY KEY, [Name] nvarchar(255) NULL )");

                                                        if (!string.IsNullOrEmpty(t_ff_item.options))
                                                        {
                                                            foreach (var lov_item in t_ff_item.options.Split(','))
                                                            {
                                                                SQLServerDBConn.RunInsertQuery("insert into [" + t_ff_item.dbtablelov + "] (Name) VALUES(@Name)", new List<string>() { "@Name" }, new List<object>() { lov_item.ToString() });
                                                            }
                                                        }

                                                    }
                                                    else if (res == 1)
                                                    {
                                                        if (!string.IsNullOrEmpty(t_ff_item.options))
                                                        {
                                                            foreach (var lov_item in t_ff_item.options.Split(','))
                                                            {


                                                                string strcheckquery = "select * from [" + t_ff_item.dbtablelov + "] where  Name=@Name";
                                                                DataSet dsgetavail = SQLServerDBConn.RunSelectQuery(strcheckquery, new List<string>() { "@Name" }, new List<object>() { lov_item.ToString() });

                                                                if (dsgetavail.Tables[0].Rows.Count > 0)
                                                                { }
                                                                else
                                                                {
                                                                    SQLServerDBConn.RunInsertQuery("insert into [" + t_ff_item.dbtablelov + "] (Name) VALUES(@Name)", new List<string>() { "@Name" }, new List<object>() { lov_item.ToString() });
                                                                }


                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    t_ff_item.dbtablelov = "";
                                                }

                                                ChangeConnection("");

                                                SQLServerDBConn.RunUpdateQuery("Update [" + CommonClass.ConstantValue.tbl_Field + "] set dbcolumnread = @dbcolumnread, dbtablelov = @dbtablelov where id=@id ", new List<string>() { "@dbcolumnread", "@dbtablelov", "@id" }, new List<object>() { t_ff_item.dbcolumn.Trim().ToUpper(), t_ff_item.dbtablelov, t_ff_item.ID });
                                            }
                                        }

                                        ChangeConnection("");

                                        SuccessForm1 += f_item.Title + ",";
                                    }

                                }
                            }
                        }
                        else if (btncmd == "customize")
                        {
                            return RedirectToAction("FormDataDefination", "AdminPanel", new { id = model.FormId });
                        }
                    }

                    if (!string.IsNullOrEmpty(SuccessForm))
                    {
                        SuccessForm += "This data view created successfully ";
                        TempData["message"] = SuccessForm;
                        ret.FormId = model.FormId;
                    }


                    if (!string.IsNullOrEmpty(SuccessForm1))
                    {
                        SuccessForm += "This data view update successfully. ";
                        TempData["message"] = SuccessForm;
                        ret.FormId = model.FormId;
                    }
                }
                catch (Exception ex)
                { TempData["alert"] = ex.Message; ret.FormId = model.FormId; }
                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }

        public IActionResult ManagePanelGroup(int? id)
        {
            if (Check_Login())
            {
                PanelGroupListViewModel ret = new PanelGroupListViewModel();
                try
                {
                    ret.lst_PanelGroup = new List<PanelGroupViewModel>();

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
        [ValidateAntiForgeryToken]
        public IActionResult ManagePanelGroup(PanelGroupListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                PanelGroupListViewModel ret = new PanelGroupListViewModel();
                try
                {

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

        public IActionResult ManageDataViewQueryGroup(int? id, int? did)
        {
            if (Check_Login())
            {
                DataViewQueryGroupListViewModel ret = new DataViewQueryGroupListViewModel();
                ret.ViewID = id;
                try
                {
                    ret.lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();
                    if (id > 0)
                    {
                        DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where ViewID={0} ", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                        {
                            ret.lst_DataViewQueryGroup = GenericFunctions.ConvertDataTable<DataViewQueryGroupViewModel>(ds_DataViewQueryGroup.Tables[0]);

                        }

                        if (did > 0 && ret.lst_DataViewQueryGroup != null && ret.lst_DataViewQueryGroup.Count > 0)
                        {
                            var obj_dataviewquerygroup = (from q in ret.lst_DataViewQueryGroup
                                                          where q.QueryGroupID == did
                                                          select q).FirstOrDefault();
                            if (obj_dataviewquerygroup != null)
                            {
                                ret.QueryGroupID = obj_dataviewquerygroup.QueryGroupID;
                                ret.ViewID = obj_dataviewquerygroup.ViewID;
                                ret.Label = obj_dataviewquerygroup.Label;
                                ret.Glyph = obj_dataviewquerygroup.Glyph;
                                ret.Description = obj_dataviewquerygroup.Description;
                                ret.GroupOrder = obj_dataviewquerygroup.GroupOrder;
                            }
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
        [ValidateAntiForgeryToken]
        public IActionResult ManageDataViewQueryGroup(DataViewQueryGroupListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                DataViewQueryGroupListViewModel ret = new DataViewQueryGroupListViewModel();
                try
                {
                    ret.lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();

                    if (btncmd == "Submit")
                    {
                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.QueryGroupID > 0)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " set Label=@Label, Glyph=@Glyph, Description=@Description, GroupOrder=@GroupOrder where QueryGroupID=@QueryGroupID ", new List<string>() { "@Label", "@Glyph", "@Description", "@GroupOrder", "@QueryGroupID" }, new List<object>() { model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.Description != null ? model.Description : "", model.GroupOrder != null ? model.GroupOrder : 0, model.QueryGroupID });

                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " (ViewID, Label, Glyph, Description, GroupOrder) values(@ViewID, @Label, @Glyph, @Description, @GroupOrder) ", new List<string>() { "@ViewID", "@Label", "@Glyph", "@Description", "@GroupOrder" }, new List<object>() { model.ViewID, model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.Description != null ? model.Description : "", model.GroupOrder != null ? model.GroupOrder : 0 });

                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {
                            return View(model);
                        }
                    }
                    return RedirectToAction("ManageDataViewQueryGroup", new { id = model.ViewID });

                    /*
                    if (model != null && model.lst_DataViewQueryGroup != null && model.lst_DataViewQueryGroup.Count > 0 && model.ViewID > 0)
                    {
                        foreach (var item in model.lst_DataViewQueryGroup)
                        {
                            if (item.chk_select == false)
                            {
                                ///if current record update
                                if (item.QueryGroupID > 0)
                                {
                                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " set Label=@Label, Glyph=@Glyph, Description=@Description, GroupOrder=@GroupOrder where QueryGroupID=@QueryGroupID ", new List<string>() { "@Label", "@Glyph", "@Description", "@GroupOrder", "@QueryGroupID" }, new List<object>() { item.Label, item.Glyph, item.Description, item.GroupOrder, item.QueryGroupID });
                                }
                                else  ////create new record
                                {
                                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " (ViewID, Label, Glyph, Description, GroupOrder) values(@ViewID, @Label, @Glyph, @Description, @GroupOrder) ", new List<string>() { "@ViewID", "@Label", "@Glyph", "@Description", "@GroupOrder" }, new List<object>() { model.ViewID, item.Label, item.Glyph, item.Description, item.GroupOrder });
                                }
                            }
                            else if (item.QueryGroupID > 0)  ////delete existing record
                            {
                                SQLServerDBConn.RunDeleteQuery("Delete from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where QueryGroupID={0} ", new List<string>() { "@QueryGroupID" }, new List<object>() { item.QueryGroupID });
                            }
                        }
                        TempData["message"] = "Record saved successfully";
                        return RedirectToAction("ManageDataViewQuery", new { id = model.ViewID });
                    }
                    */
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

        public IActionResult ManageDataViewQuery(int? id, int? did)
        {
            if (Check_Login())
            {
                DataViewQueryListViewModel ret = new DataViewQueryListViewModel();
                ret.lst_sli = new List<SelectListItem>();
                ret.ViewID = id;
                try
                {
                    ret.lst_DataViewQuery = new List<DataViewQueryViewModel>();

                    if (id > 0)
                    {
                        DataSet ds_DataViewQuery = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQuery + " where ViewID={0}", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewQuery != null && ds_DataViewQuery.Tables != null && ds_DataViewQuery.Tables.Count > 0)
                        {
                            ret.lst_DataViewQuery = GenericFunctions.ConvertDataTable<DataViewQueryViewModel>(ds_DataViewQuery.Tables[0]);
                        }

                        List<DataViewQueryGroupViewModel> lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();
                        DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where ViewID={0}", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                        {
                            lst_DataViewQueryGroup = GenericFunctions.ConvertDataTable<DataViewQueryGroupViewModel>(ds_DataViewQueryGroup.Tables[0]);
                        }
                        if (lst_DataViewQueryGroup != null && lst_DataViewQueryGroup.Count > 0)
                        {
                            List<SelectListItem> lst_sli = new List<SelectListItem>();
                            foreach (var dvqg_item in lst_DataViewQueryGroup)
                            {
                                lst_sli.Add(new SelectListItem() { Value = dvqg_item.QueryGroupID.ToString(), Text = dvqg_item.Label });
                            }
                            ret.lst_sli = lst_sli;
                        }

                        if (did > 0 && ret.lst_DataViewQuery != null && ret.lst_DataViewQuery.Count > 0)
                        {
                            var obj_DataViewQuery = (from q in ret.lst_DataViewQuery
                                                     where q.QueryID == did
                                                     select q).FirstOrDefault();
                            if (obj_DataViewQuery != null)
                            {
                                ret.QueryID = obj_DataViewQuery.QueryID;
                                ret.QueryGroupID = obj_DataViewQuery.QueryGroupID;
                                ret.ViewID = obj_DataViewQuery.ViewID;
                                ret.Label = obj_DataViewQuery.Label;
                                ret.Glyph = obj_DataViewQuery.Glyph;
                                ret.QueryOrder = obj_DataViewQuery.QueryOrder;
                                ret.QueryIdentifier = obj_DataViewQuery.QueryIdentifier;
                                ret.DBWhere = obj_DataViewQuery.DBWhere;
                            }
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
        [ValidateAntiForgeryToken]
        public IActionResult ManageDataViewQuery(DataViewQueryListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                DataViewQueryListViewModel ret = new DataViewQueryListViewModel();
                try
                {
                    ret.lst_DataViewQuery = new List<DataViewQueryViewModel>();

                    if (btncmd == "Submit")
                    {
                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.QueryID > 0)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewQuery + " set QueryGroupID=@QueryGroupID, Label=@Label, Glyph=@Glyph, QueryOrder=@QueryOrder, QueryIdentifier=@QueryIdentifier, DBWhere=@DBWhere where QueryID=@QueryID ", new List<string>() { "@QueryGroupID", "@Label", "@Glyph", "@QueryOrder", "@QueryIdentifier", "@DBWhere", "@QueryID" }, new List<object>() { model.QueryGroupID, model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.QueryOrder != null ? model.QueryOrder : 0, model.QueryIdentifier != null ? model.QueryIdentifier : "", model.DBWhere, model.QueryID });

                                TempData["message"] = "Record saved successfully";
                            }
                            else  ////create new record
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewQuery + " (QueryGroupID, ViewID, Label, Glyph, QueryOrder, QueryIdentifier, DBWhere) values(@QueryGroupID, @ViewID, @Label, @Glyph, @QueryOrder, @QueryIdentifier, @DBWhere) ", new List<string>() { "@QueryGroupID", "@ViewID", "@Label", "@Glyph", "@QueryOrder", "@QueryIdentifier", "@DBWhere" }, new List<object>() { model.QueryGroupID, model.ViewID, model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.QueryOrder != null ? model.QueryOrder : 0, model.QueryIdentifier != null ? model.QueryIdentifier : "", model.DBWhere });

                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {
                            model.lst_sli = new List<SelectListItem>();
                            List<DataViewQueryGroupViewModel> lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();
                            DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where ViewID={0}", new List<string>() { "@ViewID" }, new List<object>() { model.ViewID });
                            if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                            {
                                lst_DataViewQueryGroup = GenericFunctions.ConvertDataTable<DataViewQueryGroupViewModel>(ds_DataViewQueryGroup.Tables[0]);
                            }
                            if (lst_DataViewQueryGroup != null && lst_DataViewQueryGroup.Count > 0)
                            {
                                List<SelectListItem> lst_sli = new List<SelectListItem>();
                                foreach (var dvqg_item in lst_DataViewQueryGroup)
                                {
                                    lst_sli.Add(new SelectListItem() { Value = dvqg_item.QueryGroupID.ToString(), Text = dvqg_item.Label });
                                }
                                model.lst_sli = lst_sli;
                            }
                            return View(model);
                        }
                    }
                    return RedirectToAction("ManageDataViewQuery", new { id = model.ViewID });


                    /*
                    if (ModelState.IsValid)
                    {
                        if (model != null && model.lst_DataViewQuery != null && model.lst_DataViewQuery.Count > 0 && model.ViewID > 0)
                        {
                            foreach (var item in model.lst_DataViewQuery)
                            {
                                if (item.chk_select == false)
                                {
                                    ///if current record update
                                    if (item.QueryID > 0)
                                    {
                                        SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewQuery + " set QueryGroupID=@QueryGroupID, Label=@Label, Glyph=@Glyph, QueryOrder=@QueryOrder, QueryIdentifier=@QueryIdentifier, DBWhere=@DBWhere where QueryID=@QueryID ", new List<string>() { "@QueryGroupID", "@Label", "@Glyph", "@QueryOrder", "@QueryIdentifier", "@DBWhere", "@QueryID" }, new List<object>() { item.QueryGroupID, item.Label, item.Glyph, item.QueryOrder, item.QueryIdentifier, item.DBWhere, item.QueryID });
                                    }
                                    else  ////create new record
                                    {
                                        SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewQuery + " (QueryGroupID, ViewID, Label, Glyph, QueryOrder, QueryIdentifier, DBWhere) values(@QueryGroupID, @ViewID, @Label, @Glyph, @QueryOrder, @QueryIdentifier, @DBWhere) ", new List<string>() { "@QueryGroupID", "@ViewID", "@Label", "@Glyph", "@QueryOrder", "@QueryIdentifier", "@DBWhere" }, new List<object>() { item.QueryGroupID, model.ViewID, item.Label, item.Glyph, item.QueryOrder, item.QueryIdentifier, item.DBWhere });
                                    }
                                }
                                else if (item.QueryID > 0)  ////delete existing record
                                {
                                    SQLServerDBConn.RunDeleteQuery("Delete from " + CommonClass.ConstantValue.tbl_DataViewQuery + " where QueryID={0} ", new List<string>() { "@QueryID" }, new List<object>() { item.QueryID });
                                }
                            }
                            TempData["message"] = "Record saved successfully";
                            return RedirectToAction("CustomSelections", "Home", new { id = model.ViewID });
                        }
                    }
                    */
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
        public IActionResult ManageQueryGroup(int? id)
        {
            if (Check_Login())
            {
                DataViewQueryListViewModel ret = new DataViewQueryListViewModel();
                ret.ViewID = id;
                try
                {
                    ret.lst_DataViewQuery = new List<DataViewQueryViewModel>();
                    ret.lst_sli = new List<SelectListItem>();
                    if (id > 0)
                    {
                        DataSet ds_DataViewQuery = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQuery + " where ViewID={0}", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewQuery != null && ds_DataViewQuery.Tables != null && ds_DataViewQuery.Tables.Count > 0)
                        {
                            ret.lst_DataViewQuery = GenericFunctions.ConvertDataTable<DataViewQueryViewModel>(ds_DataViewQuery.Tables[0]);
                        }

                        DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where ViewID={0} ", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                        {
                            List<DataViewQueryGroupViewModel> lst_DataViewQueryGroup = GenericFunctions.ConvertDataTable<DataViewQueryGroupViewModel>(ds_DataViewQueryGroup.Tables[0]);
                            if (lst_DataViewQueryGroup != null && lst_DataViewQueryGroup.Count > 0)
                            {
                                foreach (var item in lst_DataViewQueryGroup)
                                {
                                    ret.lst_sli.Add(new SelectListItem() { Value = item.QueryGroupID.ToString(), Text = item.Label });
                                }
                            }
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
        [ValidateAntiForgeryToken]
        public IActionResult ManageQueryGroup(DataViewQueryListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                DataViewQueryListViewModel ret = new DataViewQueryListViewModel();
                try
                {
                    if (model != null && model.lst_DataViewQuery != null && model.lst_DataViewQuery.Count > 0 && model.ViewID > 0)
                    {
                        foreach (var item in model.lst_DataViewQuery)
                        {
                            SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewQuery + "  set QueryGroupID=@QueryGroupID where QueryID=@QueryID and ViewID=@ViewID ", new List<string>() { "@QueryGroupID", "@QueryID", "@ViewID" }, new List<object>() { item.QueryGroupID, item.QueryID, model.ViewID });
                        }
                        TempData["message"] = "Record saved successfully";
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

        public IActionResult ManageDataViewAction(int? id, int? did)
        {
            if (Check_Login())
            {
                DataViewActionListViewModel ret = new DataViewActionListViewModel();
                try
                {
                    if (id > 0)
                    {
                        ret.ViewID = id;
                        ret.lst_DataViewAction = new List<DataViewActionViewModel>();
                        ret.lst_sli_DataViewActionType = new List<SelectListItem>();

                        DataSet ds_DataViewAction = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ViewID={0} ", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewAction != null && ds_DataViewAction.Tables != null && ds_DataViewAction.Tables.Count > 0)
                        {
                            ret.lst_DataViewAction = GenericFunctions.ConvertDataTable<DataViewActionViewModel>(ds_DataViewAction.Tables[0]);
                        }

                        List<EnumViewModel> lst_Enum = new List<EnumViewModel>();
                        lst_Enum = getEnumList(CommonClass.ConstantValue.tbl_DataViewActionType);
                        if (lst_Enum != null && lst_Enum.Count > 0)
                        {
                            List<SelectListItem> lst_sli_DataViewActionType = new List<SelectListItem>();
                            foreach (var enum_item in lst_Enum)
                            {
                                lst_sli_DataViewActionType.Add(new SelectListItem() { Value = enum_item.keyId.ToString(), Text = enum_item.Name });
                            }
                            ret.lst_sli_DataViewActionType = lst_sli_DataViewActionType;
                        }

                        /// get action on action id=did
                        if (did > 0 && ret.lst_DataViewAction != null && ret.lst_DataViewAction.Count > 0)
                        {
                            var getAction = (from a in ret.lst_DataViewAction
                                             where a.ActionID == did
                                             select a).FirstOrDefault();
                            if (getAction != null)
                            {
                                ret.ActionID = getAction.ActionID;
                                ret.ViewID = getAction.ViewID;
                                ret.PermissionSegmentID = getAction.PermissionSegmentID;
                                ret.IsPerRow = getAction.IsPerRow;
                                ret.ParentActionID = getAction.ParentActionID;
                                ret.ActionType = getAction.ActionType;
                                ret.Label = getAction.Label;
                                ret.Glyph = getAction.Glyph;
                                ret.Tooltip = getAction.Tooltip;
                                ret.Description = getAction.Description;
                                ret.CSSButton = getAction.CSSButton;
                                ret.ActionOrder = getAction.ActionOrder;
                                ret.Flags = getAction.Flags;
                                ret.ActionExpression = getAction.ActionExpression;
                                ret.CSSBtn = getAction.CSSBtn;
                            }
                        }
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            { return RedirectToAction("Index", "User"); }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ManageDataViewAction(DataViewActionListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                DataViewActionListViewModel ret = new DataViewActionListViewModel();
                try
                {

                    if (btncmd == "Submit")
                    {
                        if (ModelState.IsValid)
                        {
                            if (model.ActionID > 0)   /// update action
                            {
                                ///  int pageSize = length != null ? Convert.ToInt32(length) : 0;
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewAction + " set IsPerRow=@IsPerRow, ActionType=@ActionType, Label=@Label,Glyph=@Glyph, Tooltip=@Tooltip, Description=@Description,CSSButton=@CSSButton, ActionOrder=@ActionOrder, Flags=@Flags,ActionExpression=@ActionExpression where ActionID=@ActionID and ViewID=@ViewID ", new List<string>() { "@IsPerRow", "@ActionType", "@Label", "@Glyph", "@Tooltip", "@Description", "@CSSButton", "@ActionOrder", "@Flags", "@ActionExpression", "@ActionID", "@ViewID" }, new List<object>() { model.IsPerRow, model.ActionType != null ? model.ActionType : 0, model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.Tooltip != null ? model.Tooltip : "", model.Description != null ? model.Description : "", model.CSSButton != null ? model.CSSButton : "", model.ActionOrder != null ? model.ActionOrder : 0, model.Flags != null ? model.Flags : 0, model.ActionExpression != null ? model.ActionExpression : "", model.ActionID, model.ViewID });

                                TempData["message"] = "Record saved successfully";
                            }
                            else  /// create action
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewAction + "(ViewID, IsPerRow, ActionType, Label, Glyph, Tooltip, Description, CSSButton, ActionOrder, Flags, ActionExpression ) values(@ViewID, @IsPerRow, @ActionType,@Label,@Glyph,@Tooltip,@Description,@CSSButton,@ActionOrder, @Flags,@ActionExpression) ", new List<string>() { "@ViewID", "@IsPerRow", "@ActionType", "@Label", "@Glyph", "@Tooltip", "@Description", "@CSSButton", "@ActionOrder", "@Flags", "@ActionExpression" }, new List<object>() { model.ViewID, model.IsPerRow, model.ActionType != null ? model.ActionType : 0, model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.Tooltip != null ? model.Tooltip : "", model.Description != null ? model.Description : "", model.CSSButton != null ? model.CSSButton : "", model.ActionOrder != null ? model.ActionOrder : 0, model.Flags != null ? model.Flags : 0, model.ActionExpression != null ? model.ActionExpression : "" });

                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {
                            List<EnumViewModel> lst_Enum = new List<EnumViewModel>();
                            lst_Enum = getEnumList(CommonClass.ConstantValue.tbl_DataViewActionType);
                            if (lst_Enum != null && lst_Enum.Count > 0)
                            {
                                List<SelectListItem> lst_sli_DataViewActionType = new List<SelectListItem>();
                                foreach (var enum_item in lst_Enum)
                                {
                                    lst_sli_DataViewActionType.Add(new SelectListItem() { Value = enum_item.keyId.ToString(), Text = enum_item.Name });
                                }
                                model.lst_sli_DataViewActionType = lst_sli_DataViewActionType;
                                ret.lst_sli_DataViewActionType = lst_sli_DataViewActionType;

                            }
                            return View(model);
                        }
                    }
                    return RedirectToAction("ManageDataViewAction", new { id = model.ViewID });



                    /*
                    if (model != null && model.lst_DataViewAction != null && model.lst_DataViewAction.Count > 0 && model.ViewID > 0)
                    {
                        foreach (var item in model.lst_DataViewAction)
                        {
                            if (item.chk_Select == false)
                            {
                                ///if current record update
                                if (item.ActionID > 0)
                                {
                                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewAction + " set  ViewID=@ViewID, IsPerRow=@IsPerRow, ParentActionID=@ParentActionID, ActionType=@ActionType, Label=@Label,Glyph=@Glyph, Tooltip=@Tooltip, Description=@Description,CSSButton=@CSSButton, ActionOrder=@ActionOrder, Flags=@Flags,ActionExpression=@ActionExpression where ActionID=@ActionID ", new List<string>() { "@ViewID", "@IsPerRow", "@ParentActionID", "@ActionType", "@Label", "@Glyph", "@Tooltip", "@Description", "@CSSButton", "@ActionOrder", "@Flags", "@ActionExpression", "@ActionID" }, new List<object>() { model.ViewID, item.IsPerRow, item.ParentActionID, item.ActionType, item.Label, item.Glyph, item.Tooltip, item.Description, item.CSSButton, item.ActionOrder, item.Flags, item.ActionExpression, item.ActionID });
                                }
                                else if (!String.IsNullOrEmpty(item.Label))  ////create new record
                                {
                                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewAction + "(ViewID,IsPerRow,ParentActionID,ActionType,Label,Glyph,Tooltip,Description,CSSButton,ActionOrder,Flags,ActionExpression) values(@ViewID, @IsPerRow,@ParentActionID,@ActionType,@Label,@Glyph,@Tooltip,@Description,@CSSButton,@ActionOrder, @Flags,@ActionExpression) ", new List<string>() { "@ViewID", "@IsPerRow", "@ParentActionID", "@ActionType", "@Label", "@Glyph", "@Tooltip", "@Description", "@CSSButton", "@ActionOrder", "@Flags", "@ActionExpression" }, new List<object>() { model.ViewID, item.IsPerRow, item.ParentActionID, item.ActionType, item.Label, item.Glyph, item.Tooltip, item.Description, item.CSSButton, item.ActionOrder, item.Flags, item.ActionExpression });
                                }
                            }
                            else if (item.ActionID > 0)  ////delete existing record
                            {

                                SQLServerDBConn.RunDeleteQuery("Delete from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ActionID={0} ", new List<string>() { "@ActionID" }, new List<object>() { item.ActionID });
                            }
                        }
                        TempData["message"] = "Record saved successfully";
                        return RedirectToAction("ManageDataViewActionParameter", new { id = model.ViewID });
                    }
                    */
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            { return RedirectToAction("Index", "User"); }
        }



        public IActionResult ManageDataViewActionParameter(int? id, int? did)
        {
            if (Check_Login())
            {
                DataViewActionParameterListViewModel ret = new DataViewActionParameterListViewModel();
                try
                {
                    if (id > 0)
                    {
                        ret.ViewID = id;
                        ret.lst_sli_ActionID = new List<SelectListItem>();
                        ret.lst_sli_DataViewActionParamType = new List<SelectListItem>();
                        ret.lst_sli_DataViewActionParamLOVType = new List<SelectListItem>();
                        ret.lst_DataViewActionParameter = new List<DataViewActionParameterViewModel>();

                        DataSet ds_DataViewActionParameter = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " where ViewID={0} ", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewActionParameter != null && ds_DataViewActionParameter.Tables != null && ds_DataViewActionParameter.Tables.Count > 0)
                        {
                            ret.lst_DataViewActionParameter = GenericFunctions.ConvertDataTable<DataViewActionParameterViewModel>(ds_DataViewActionParameter.Tables[0]);
                        }

                        List<EnumViewModel> lst_enumtype = new List<EnumViewModel>();
                        lst_enumtype = getEnumList(CommonClass.ConstantValue.tbl_DataViewActionParameterType);
                        if (lst_enumtype != null && lst_enumtype.Count > 0)
                        {
                            List<SelectListItem> lst_sli_DataViewActionParamType = new List<SelectListItem>();
                            foreach (var enumtype_item in lst_enumtype)
                            {
                                lst_sli_DataViewActionParamType.Add(new SelectListItem() { Value = enumtype_item.keyId.ToString(), Text = enumtype_item.Name });
                            }
                            ret.lst_sli_DataViewActionParamType = lst_sli_DataViewActionParamType;
                        }

                        List<EnumViewModel> lst_enumLovType = new List<EnumViewModel>();
                        lst_enumLovType = getEnumList(CommonClass.ConstantValue.tbl_DataViewActionParameterLOVType);
                        if (lst_enumLovType != null && lst_enumLovType.Count > 0)
                        {
                            List<SelectListItem> lst_sli_DataViewActionParamLOVType = new List<SelectListItem>();
                            foreach (var enumlov_item in lst_enumLovType)
                            {
                                lst_sli_DataViewActionParamLOVType.Add(new SelectListItem() { Value = enumlov_item.keyId.ToString(), Text = enumlov_item.Name });
                            }
                            ret.lst_sli_DataViewActionParamLOVType = lst_sli_DataViewActionParamLOVType;
                        }

                        List<DataViewActionListViewModel> lst_DataViewAction = new List<DataViewActionListViewModel>();
                        DataSet ds_DataViewAction = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ViewID=@ViewID", new List<string>() { "@ViewID" }, new List<object>() { id });
                        if (ds_DataViewAction != null && ds_DataViewAction.Tables != null && ds_DataViewAction.Tables.Count > 0)
                        {
                            lst_DataViewAction = GenericFunctions.ConvertDataTable<DataViewActionListViewModel>(ds_DataViewAction.Tables[0]);
                        }
                        if (lst_DataViewAction != null && lst_DataViewAction.Count > 0)
                        {
                            List<SelectListItem> lst_sli_ActionID = new List<SelectListItem>();
                            foreach (var action_item in lst_DataViewAction)
                            {
                                lst_sli_ActionID.Add(new SelectListItem() { Value = action_item.ActionID.ToString(), Text = action_item.Label });
                            }
                            ret.lst_sli_ActionID = lst_sli_ActionID;
                        }

                        if (did > 0 && ret.lst_DataViewActionParameter != null && ret.lst_DataViewActionParameter.Count > 0)
                        {
                            var getActionparam = (from p in ret.lst_DataViewActionParameter
                                                  where p.ActionParameterID == did
                                                  select p).FirstOrDefault();

                            if (getActionparam != null)
                            {

                                ret.ActionParameterID = getActionparam.ActionParameterID;
                                ret.ActionID = getActionparam.ActionID;
                                ret.ViewID = getActionparam.ViewID;
                                ret.ParamName = getActionparam.ParamName;
                                ret.Label = getActionparam.Label;
                                ret.Glyph = getActionparam.Glyph;
                                ret.Help = getActionparam.Help;
                                ret.Tooltip = getActionparam.Tooltip;
                                ret.Placeholder = getActionparam.Placeholder;
                                ret.ParamOrder = getActionparam.ParamOrder;
                                ret.ParamType = getActionparam.ParamType;
                                ret.DefaultValue = getActionparam.DefaultValue;
                                ret.Format = getActionparam.Format;
                                ret.MaxLength = getActionparam.MaxLength;
                                ret.Height = getActionparam.Height;
                                ret.Width = getActionparam.Width;
                                ret.Flags = getActionparam.Flags;
                                ret.CSSLabel = getActionparam.CSSLabel;
                                ret.LOVViewId = getActionparam.LOVViewId;
                                ret.LOVType = getActionparam.LOVType;
                                ret.LOVIsMultiple = getActionparam.LOVIsMultiple;

                            }
                        }
                    }
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            { return RedirectToAction("Index", "User"); }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ManageDataViewActionParameter(DataViewActionParameterListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                DataViewActionParameterListViewModel ret = new DataViewActionParameterListViewModel();
                try
                {

                    if (btncmd == "Submit")
                    {
                        if (ModelState.IsValid)
                        {
                            if (model.ActionParameterID > 0) /// update action parameter 
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " set ActionID=@ActionID, ParamName=@ParamName, Label=@Label, Glyph=@Glyph, Help=@Help, Tooltip=@Tooltip, Placeholder=@Placeholder, ParamOrder=@ParamOrder, ParamType=@ParamType, DefaultValue=@DefaultValue, Format=@Format, MaxLength=@MaxLength, Height=@Height, Width=@Width, Flags=@Flags, CSSLabel=@CSSLabel, LOVViewId=@LOVViewId, LOVType=@LOVType, LOVIsMultiple=@LOVIsMultiple  where ActionParameterID=@ActionParameterID and ViewID=@ViewID", new List<string>() { "@ActionID", "@ParamName", "@Label", "@Glyph", "@Help", "@Tooltip", "@Placeholder", "@ParamOrder", "@ParamType", "@DefaultValue", "@Format", "@MaxLength", "@Height", "@Width", "@Flags", "@CSSLabel", "@LOVViewId", "@LOVType", "@LOVIsMultiple", "@ActionParameterID", "@ViewID" }, new List<object>() { model.ActionID, model.ParamName != null ? model.ParamName : "", model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.Help != null ? model.Help : "", model.Tooltip != null ? model.Tooltip : "", model.Placeholder != null ? model.Placeholder : "", model.ParamOrder != null ? model.ParamOrder : 0, model.ParamType != null ? model.ParamType : 0, model.DefaultValue != null ? model.DefaultValue : "", model.Format != null ? model.Format : "", model.MaxLength != null ? model.MaxLength : 0, model.Height != null ? model.Height : 0, model.Width != null ? model.Width : 0, model.Flags != null ? model.Flags : 0, model.CSSLabel != null ? model.CSSLabel : "", model.LOVViewId != null ? model.LOVViewId : 0, model.LOVType != null ? model.LOVType : 0, model.LOVIsMultiple, model.ActionParameterID, model.ViewID });

                                TempData["message"] = "Record saved successfully";
                            }
                            else
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " (ActionID, ViewID, ParamName, Label, Glyph, Help, Tooltip, Placeholder, ParamOrder, ParamType, DefaultValue, Format, MaxLength, Height, Width, Flags, CSSLabel, LOVViewId, LOVType, LOVIsMultiple) values(@ActionID ,@ViewID, @ParamName, @Label, @Glyph, @Help, @Tooltip, @Placeholder, @ParamOrder, @ParamType, @DefaultValue, @Format, @MaxLength, @Height, @Width, @Flags, @CSSLabel, @LOVViewId, @LOVType, @LOVIsMultiple) ", new List<string>() { "@ActionID", "@ViewID", "@ParamName", "@Label", "@Glyph", "@Help", "@Tooltip", "@Placeholder", "@ParamOrder", "@ParamType", "@DefaultValue", "@Format", "@MaxLength", "@Height", "@Width", "@Flags", "@CSSLabel", "@LOVViewId", "@LOVType", "@LOVIsMultiple" }, new List<object>() { model.ActionID, model.ViewID, model.ParamName != null ? model.ParamName : "", model.Label != null ? model.Label : "", model.Glyph != null ? model.Glyph : "", model.Help != null ? model.Help : "", model.Tooltip != null ? model.Tooltip : "", model.Placeholder != null ? model.Placeholder : "", model.ParamOrder != null ? model.ParamOrder : 0, model.ParamType != null ? model.ParamType : 0, model.DefaultValue != null ? model.DefaultValue : "", model.Format != null ? model.Format : "", model.MaxLength != null ? model.MaxLength : 0, model.Height != null ? model.Height : 0, model.Width != null ? model.Width : 0, model.Flags != null ? model.Flags : 0, model.CSSLabel != null ? model.CSSLabel : "", model.LOVViewId != null ? model.LOVViewId : 0, model.LOVType != null ? model.LOVType : 0, model.LOVIsMultiple });

                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {

                            List<EnumViewModel> lst_enumtype = new List<EnumViewModel>();
                            lst_enumtype = getEnumList(CommonClass.ConstantValue.tbl_DataViewActionParameterType);
                            model.lst_sli_DataViewActionParamType = new List<SelectListItem>();
                            if (lst_enumtype != null && lst_enumtype.Count > 0)
                            {
                                List<SelectListItem> lst_sli_DataViewActionParamType = new List<SelectListItem>();
                                foreach (var enumtype_item in lst_enumtype)
                                {
                                    lst_sli_DataViewActionParamType.Add(new SelectListItem() { Value = enumtype_item.keyId.ToString(), Text = enumtype_item.Name });
                                }
                                model.lst_sli_DataViewActionParamType = lst_sli_DataViewActionParamType;
                            }

                            List<EnumViewModel> lst_enumLovType = new List<EnumViewModel>();
                            lst_enumLovType = getEnumList(CommonClass.ConstantValue.tbl_DataViewActionParameterLOVType);
                            model.lst_sli_DataViewActionParamLOVType = new List<SelectListItem>();
                            if (lst_enumLovType != null && lst_enumLovType.Count > 0)
                            {
                                List<SelectListItem> lst_sli_DataViewActionParamLOVType = new List<SelectListItem>();
                                foreach (var enumlov_item in lst_enumLovType)
                                {
                                    lst_sli_DataViewActionParamLOVType.Add(new SelectListItem() { Value = enumlov_item.keyId.ToString(), Text = enumlov_item.Name });
                                }
                                model.lst_sli_DataViewActionParamLOVType = lst_sli_DataViewActionParamLOVType;
                            }

                            List<DataViewActionListViewModel> lst_DataViewAction = new List<DataViewActionListViewModel>();
                            DataSet ds_DataViewAction = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction + " where ViewID=@ViewID", new List<string>() { "@ViewID" }, new List<object>() { model.ViewID });
                            model.lst_sli_ActionID = new List<SelectListItem>();
                            if (ds_DataViewAction != null && ds_DataViewAction.Tables != null && ds_DataViewAction.Tables.Count > 0)
                            {
                                lst_DataViewAction = GenericFunctions.ConvertDataTable<DataViewActionListViewModel>(ds_DataViewAction.Tables[0]);
                            }
                            if (lst_DataViewAction != null && lst_DataViewAction.Count > 0)
                            {
                                List<SelectListItem> lst_sli_ActionID = new List<SelectListItem>();
                                foreach (var action_item in lst_DataViewAction)
                                {
                                    lst_sli_ActionID.Add(new SelectListItem() { Value = action_item.ActionID.ToString(), Text = action_item.Label });
                                }
                                model.lst_sli_ActionID = lst_sli_ActionID;
                            }
                            return View(model);
                        }
                    }
                    return RedirectToAction("ManageDataViewActionParameter", new { id = model.ViewID });


                    /*
                    if (model != null && model.lst_DataViewActionParameter != null && model.lst_DataViewActionParameter.Count > 0 && model.ViewID > 0)
                    {
                        foreach (var item in model.lst_DataViewActionParameter)
                        {
                            if (item.chk_Select == false)
                            {
                                ///if current record update
                                if (item.ActionParameterID > 0)
                                {
                                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " set ParamName=@ParamName, Label=@Label, Glyph=@Glyph, Help=@Help, Tooltip=@Tooltip, Placeholder=@Placeholder, ParamOrder=@ParamOrder, ParamType=@ParamType, DefaultValue=@DefaultValue, Format=@Format, MaxLength=@MaxLength, Height=@Height, Width=@Width, Flags=@Flags, CSSLabel=@CSSLabel, LOVViewId=@LOVViewId, LOVType=@LOVType, LOVIsMultiple=@LOVIsMultiple  where ActionParameterID=@ActionParameterID and ViewID=@ViewID", new List<string>() { "@ParamName", "@Label", "@Glyph", "@Help", "@Tooltip", "@Placeholder", "@ParamOrder", "@ParamType", "@DefaultValue", "@Format", "@MaxLength", "@Height", "@Width", "@Flags", "@CSSLabel", "@LOVViewId", "@LOVType", "@LOVIsMultiple", "@ActionParameterID", "@ViewID" }, new List<object>() { item.ParamName, item.Label, item.Glyph, item.Help, item.Tooltip, item.Placeholder, item.ParamOrder, item.ParamType, item.DefaultValue, item.Format, item.MaxLength, item.Height, item.Width, item.Flags, item.CSSLabel, item.LOVViewId, item.LOVType, item.LOVIsMultiple, item.ActionParameterID, model.ViewID });
                                }
                                else if (!string.IsNullOrEmpty(item.Label)) ////create new record
                                {
                                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " (ActionID, ViewID, ParamName, Label, Glyph, Help, Tooltip, Placeholder, ParamOrder, ParamType, DefaultValue, Format, MaxLength, Height, Width, Flags, CSSLabel, LOVViewId, LOVType, LOVIsMultiple) values(@ActionID ,@ViewID, @ParamName, @Label, @Glyph, @Help, @Tooltip, @Placeholder, @ParamOrder, @ParamType, @DefaultValue, @Format, @MaxLength, @Height, @Width, @Flags, @CSSLabel, @LOVViewId, @LOVType, @LOVIsMultiple) ", new List<string>() { "@ActionID", "@ViewID", "@ParamName", "@Label", "@Glyph", "@Help", "@Tooltip", "@Placeholder", "@ParamOrder", "@ParamType", "@DefaultValue", "@Format", "@MaxLength", "@Height", "@Width", "@Flags", "@CSSLabel", "@LOVViewId", "@LOVType", "@LOVIsMultiple" }, new List<object>() { item.ActionID, model.ViewID, item.ParamName, item.Label, item.Glyph, item.Help, item.Tooltip, item.Placeholder, item.ParamOrder, item.ParamType, item.DefaultValue, item.Format, item.MaxLength, item.Height, item.Width, item.Flags, item.CSSLabel, item.LOVViewId, item.LOVType, item.LOVIsMultiple });
                                }
                            }
                            else if (item.ActionParameterID > 0)  ////delete existing record
                            {
                                SQLServerDBConn.RunDeleteQuery("delete from " + CommonClass.ConstantValue.tbl_DataViewActionParameter + " where ActionParameterID={0} ", new List<string>() { "@ActionParameterID" }, new List<object>() { item.ActionParameterID });
                            }
                        }
                        TempData["message"] = "Record saved successfully";
                    }
                    */
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
                return View(ret);
            }
            else
            { return RedirectToAction("Index", "User"); }
        }



        public IActionResult MenuCreation(int? id)
        {
            fillPermission();
            NavMenuListViewModel ret = new NavMenuListViewModel();
            if (Check_Login())
            {
                ret.MenuId = id;
                try
                {
                    ret.lstMenu = new List<NavMenuViewModel>();
                    DataSet ds_MenuCreation = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_NavMenu + "", new List<string>() { }, new List<object>() { });
                    if (ds_MenuCreation != null && ds_MenuCreation.Tables != null && ds_MenuCreation.Tables.Count > 0)
                    {
                        ret.lstMenu = GenericFunctions.ConvertDataTable<NavMenuViewModel>(ds_MenuCreation.Tables[0]);
                    }
                    if (id > 0 && ret.lstMenu != null && ret.lstMenu.Count > 0)
                    {
                        var obj_DataViewQuery = (from q in ret.lstMenu
                                                 where q.MenuId == id
                                                 select q).FirstOrDefault();
                        if (obj_DataViewQuery != null)
                        {
                            ret.MenuId = obj_DataViewQuery.MenuId;
                            ret.MenuName = obj_DataViewQuery.MenuName;
                            ret.MenuOrder = obj_DataViewQuery.MenuOrder;
                            ret.Title = obj_DataViewQuery.Title;
                            ret.Glyph = obj_DataViewQuery.Glyph;
                            ret.MenuLocation = obj_DataViewQuery.MenuLocation;
                            ret.CreateDate = obj_DataViewQuery.CreateDate;
                            ret.IsTrash = obj_DataViewQuery.IsTrash;
                            ret.PermissionSegmentId = obj_DataViewQuery.PermissionSegmentId;
                        }
                    }


                }
                catch
                {


                }
            }

            return View(ret);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MenuCreation(NavMenuListViewModel model, string btncmd)
        {
            fillPermission();
            if (Check_Login())
            {
                NavMenuListViewModel ret = new NavMenuListViewModel();
                try
                {
                    ret.lstMenu = new List<NavMenuViewModel>();

                    if (btncmd == "Submit")
                    {
                        if (ModelState.IsValid)
                        {

                            ///if current record update
                            if (model.MenuId > 0)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_NavMenu + " set MenuName=@MenuName,  Title=@Title, Glyph=@Glyph, MenuLocation=@MenuLocation,MenuOrder=@MenuOrder,PermissionSegmentId=@PermissionSegmentId where MenuId=@MenuId ", new List<string>() { "@MenuName", "@Title", "@Glyph", "@MenuLocation", "@MenuOrder", "@PermissionSegmentId", "@MenuId" }, new List<object>() { model.MenuName, model.Title != null ? model.Title : "", model.Glyph != null ? model.Glyph : "", model.MenuLocation, model.MenuOrder != null ? model.MenuOrder : 0, model.PermissionSegmentId, model.MenuId });
                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_NavMenu + " (MenuName, Title,Glyph, MenuLocation, MenuOrder,PermissionSegmentId) values(@MenuName, @Title,@Glyph, @MenuLocation, @MenuOrder,@PermissionSegmentId) ", new List<string>() { "@MenuName", "@Title", "@Glyph", "@MenuLocation", "@MenuOrder", "@PermissionSegmentId" }, new List<object>() { model.MenuName, model.Title != null ? model.Title : "", model.Glyph != null ? model.Glyph : "", model.MenuLocation, model.MenuOrder != null ? model.MenuOrder : 0, model.PermissionSegmentId });
                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {
                            return View(model);
                        }
                    }
                    return RedirectToAction("MenuCreation", new { id = model.MenuId });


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



        public IActionResult MenuItemCreation(int? id)
        {
            NavMenuItemListViewModel ret = new NavMenuItemListViewModel();
            if (Check_Login())
            {
                ret.lst_sli = new List<SelectListItem>();
                List<NavMenuViewModel> lst_menu = new List<NavMenuViewModel>();
                DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_NavMenu + "", new List<string>() { }, new List<object>() { });
                if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                {
                    lst_menu = GenericFunctions.ConvertDataTable<NavMenuViewModel>(ds_DataViewQueryGroup.Tables[0]);
                }
                if (lst_menu != null && lst_menu.Count > 0)
                {
                    List<SelectListItem> lst_sli = new List<SelectListItem>();
                    foreach (var dvqg_item in lst_menu)
                    {
                        lst_sli.Add(new SelectListItem() { Value = dvqg_item.MenuId.ToString(), Text = dvqg_item.Title });
                    }
                    ret.lst_sli = lst_sli;
                }

                ret.lstMenuitem = new List<NavMenuItemViewModel>();
                DataSet ds_MenuCreation = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_NavMenuItem + "", new List<string>() { }, new List<object>() { });
                if (ds_MenuCreation != null && ds_MenuCreation.Tables != null && ds_MenuCreation.Tables.Count > 0)
                {
                    ret.lstMenuitem = GenericFunctions.ConvertDataTable<NavMenuItemViewModel>(ds_MenuCreation.Tables[0]);
                }
                if (id > 0 && ret.lstMenuitem != null && ret.lstMenuitem.Count > 0)
                {
                    var obj_DataViewQuery = (from q in ret.lstMenuitem
                                             where q.NavID == id
                                             select q).FirstOrDefault();
                    if (obj_DataViewQuery != null)
                    {
                        ret.NavID = obj_DataViewQuery.NavID;
                        ret.MenuID = obj_DataViewQuery.MenuID;
                        ret.Glyph = obj_DataViewQuery.Glyph;
                        ret.Label = obj_DataViewQuery.Label;
                        ret.NavOrder = obj_DataViewQuery.NavOrder;
                        ret.Tooltip = obj_DataViewQuery.Tooltip;
                        ret.NavUri = obj_DataViewQuery.NavUri;
                        ret.ViewID = obj_DataViewQuery.ViewID;
                        ret.PageID = obj_DataViewQuery.PageID;
                        ret.OpenUriInIFRAME = obj_DataViewQuery.OpenUriInIFRAME;
                        ret.CreateDate = obj_DataViewQuery.CreateDate;
                        ret.IsTrash = obj_DataViewQuery.IsTrash;
                    }
                }


                if (ret.lstMenuitem != null && ret.lstMenuitem.Count > 0)
                {
                    foreach (var res in ret.lstMenuitem)
                    {
                        if (lst_menu != null && lst_menu.Count > 0)
                        {
                            var resss = (from k in lst_menu
                                         where k.MenuId == res.MenuID
                                         select k.Title).FirstOrDefault();
                            res.MenuName = resss.ToString();
                        }


                    }
                }

            }
            return View(ret);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MenuItemCreation(NavMenuItemListViewModel model, string btncmd)
        {

            if (Check_Login())
            {
                model.lst_sli = new List<SelectListItem>();
                List<NavMenuViewModel> lst_menu = new List<NavMenuViewModel>();
                DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_NavMenu + "", new List<string>() { }, new List<object>() { });
                if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                {
                    lst_menu = GenericFunctions.ConvertDataTable<NavMenuViewModel>(ds_DataViewQueryGroup.Tables[0]);
                }
                if (lst_menu != null && lst_menu.Count > 0)
                {
                    List<SelectListItem> lst_sli = new List<SelectListItem>();
                    foreach (var dvqg_item in lst_menu)
                    {
                        lst_sli.Add(new SelectListItem() { Value = dvqg_item.MenuId.ToString(), Text = dvqg_item.Title });
                    }
                    model.lst_sli = lst_sli;
                }
                try
                {

                    if (btncmd == "Submit")
                    {
                        if (ModelState.IsValid)
                        {

                            ///if current record update
                            if (model.NavID > 0)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_NavMenuItem + " set MenuID=@MenuID, Label=@Label,NavOrder=@NavOrder, Tooltip=@Tooltip, NavUri=@NavUri, ViewID=@ViewID, PageID=@PageID,OpenUriInIFRAME=@OpenUriInIFRAME,Glyph=@Glyph where NavID=@NavID ", new List<string>() { "@MenuID", "@Label", "@NavOrder", "@Tooltip", "@NavUri", "@ViewID", "@PageID", "@OpenUriInIFRAME", "@Glyph", "@NavID" }, new List<object>() { model.MenuID, model.Label, model.NavOrder != null ? model.NavOrder : 0, model.Tooltip != null ? model.Tooltip : "", model.NavUri != null ? model.NavUri : "", model.ViewID != null ? model.ViewID : 0, model.PageID != null ? model.PageID : 0, model.OpenUriInIFRAME, model.Glyph != null ? model.Glyph : "", model.NavID });

                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_NavMenuItem + " (MenuID,Label,NavOrder,Tooltip,NavUri,ViewID,PageID,OpenUriInIFRAME,Glyph) values(@MenuID,@Label,@NavOrder,@Tooltip,@NavUri,@ViewID,@PageID,@OpenUriInIFRAME,@Glyph) ", new List<string>() { "@MenuID", "@Label", "@NavOrder", "@Tooltip", "@NavUri", "@ViewID", "@PageID", "@OpenUriInIFRAME", "@Glyph" }, new List<object>() { model.MenuID, model.Label, model.NavOrder != null ? model.NavOrder : 0, model.Tooltip != null ? model.Tooltip : "", model.NavUri != null ? model.NavUri : "", model.ViewID != null ? model.ViewID : 0, model.PageID != null ? model.PageID : 0, model.OpenUriInIFRAME, model.Glyph != null ? model.Glyph : "" });

                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {
                            return View(model);
                        }
                    }
                    return RedirectToAction("MenuItemCreation", new { id = model.NavID });


                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }

            }
            else
            {
                return RedirectToAction("Index", "User");
            }

            return View(model);
        }



        public IActionResult getConfiguration(ConfigurationViewModel model)
        {
            return RedirectToAction("Configuration", new { id = model.ConfigurationId, AppId = model.AppId });

        }
        public IActionResult Configuration(int? id, int? AppId)
        {
            fillApdata();
            ConfigurationViewModel ret = new ConfigurationViewModel();
            ret.ConfigurationId = id;
            ret.AppId = AppId;
            if (id == 1)
            {
                if (AppId > 0)
                {

                    DataSet ds_GeneralSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_GeneralSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { AppId });
                    if (ds_GeneralSetting != null && ds_GeneralSetting.Tables != null && ds_GeneralSetting.Tables.Count > 0 && ds_GeneralSetting.Tables[0].Rows.Count > 0)
                    {
                        ret = GenericFunctions.ConvertDataRow<ConfigurationViewModel>(ds_GeneralSetting.Tables[0].Rows[0]);
                    }
                }

                if (TempData["genralsettings"] != null)
                {
                    TempData["genralsettings"] = null;
                    ret.SiteTitle = TempData["SiteTitle"].ToString();
                    ret.MetaTitle = TempData["MetaTitle"].ToString();
                    ret.MetaDescription = TempData["MetaDescription"].ToString();
                    ret.MetaTags = TempData["MetaTags"].ToString();
                    ret.MetaAuthor = TempData["MetaAuthor"].ToString();
                    ret.HomepageHTML = TempData["HomepageHTML"].ToString();
                    ret.FooterHTML = TempData["FooterHTML"].ToString();
                    ret.AnalyticsCode = TempData["AnalyticsCode"].ToString();
                    ret.AnalyticsCode = TempData["AnalyticsCode"].ToString();
                    ret.LogoImage = TempData["LogoImage"].ToString();
                    ret.FavIcon = TempData["FavIcon"].ToString();
                }
            }
            else if (id == 2)
            {
                if (AppId > 0)
                {
                    DataSet ds_SecuritySetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_SecuritySetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { AppId });
                    if (ds_SecuritySetting != null && ds_SecuritySetting.Tables != null && ds_SecuritySetting.Tables.Count > 0 && ds_SecuritySetting.Tables[0].Rows.Count > 0)
                    {
                        ret = GenericFunctions.ConvertDataRow<ConfigurationViewModel>(ds_SecuritySetting.Tables[0].Rows[0]);
                    }
                }
                if (TempData["SecuritySettings"] != null)
                {

                    TempData["SecuritySettings"] = null;
                    ret.PublicRegistrationEnable = Convert.ToBoolean(TempData["PublicRegistrationEnable"]);
                    ret.DefaultRole = Convert.ToInt32(TempData["DefaultRole"]);
                    ret.EmailConfirmation = Convert.ToBoolean(TempData["EmailConfirmation"]);
                    ret.RecaptchaSiteKey = TempData["RecaptchaSiteKey"].ToString();
                    ret.RecaptchaSecretKey = TempData["RecaptchaSecretKey"].ToString(); ;
                    ret.RecaptchaEnabled = Convert.ToBoolean(TempData["RecaptchaEnabled"]);
                    ret.GoogleMapsAPI = TempData["GoogleMapsAPI"].ToString();
                }
            }
            else if (id == 3)
            {
                if (AppId > 0)
                {

                    DataSet ds_EmailSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_EmailSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { AppId });
                    if (ds_EmailSetting != null && ds_EmailSetting.Tables != null && ds_EmailSetting.Tables.Count > 0 && ds_EmailSetting.Tables[0].Rows.Count > 0)
                    {
                        ret = GenericFunctions.ConvertDataRow<ConfigurationViewModel>(ds_EmailSetting.Tables[0].Rows[0]);
                    }
                }
                if (TempData["EmailSettings"] != null)
                {

                    TempData["EmailSettings"] = null;
                    ret.MailSendingComponent = TempData["MailSendingComponent"].ToString();
                    ret.EmailAddress = TempData["EmailAddress"].ToString();
                    ret.SMTPServer = TempData["SMTPServer"].ToString();
                    ret.SMTPUsername = TempData["SMTPUsername"].ToString();
                    ret.SMTPPassword = TempData["SMTPPassword"].ToString();
                    ret.SMTPPort = TempData["SMTPPort"].ToString();
                    ret.SMTPEncryption = TempData["SMTPEncryption"].ToString();

                }
            }
            else if (id == 4)
            {
                if (AppId > 0)
                {

                    DataSet ds_UploadSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_UploadSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { AppId });
                    if (ds_UploadSetting != null && ds_UploadSetting.Tables != null && ds_UploadSetting.Tables.Count > 0 && ds_UploadSetting.Tables[0].Rows.Count > 0)
                    {
                        ret = GenericFunctions.ConvertDataRow<ConfigurationViewModel>(ds_UploadSetting.Tables[0].Rows[0]);
                    }
                }

                if (TempData["UploadSettings"] != null)
                {
                    TempData["UploadSettings"] = null;
                    ret.UploadComponent = TempData["UploadComponent"].ToString();
                    ret.UploadDirectoryPath = TempData["UploadDirectoryPath"].ToString();
                    ret.MaxImageSize = TempData["MaxImageSize"].ToString();
                    ret.MaxFileSize = TempData["MaxFileSize"].ToString();
                    ret.ImagesExtension = TempData["ImagesExtension"].ToString();
                    ret.FilesExtension = TempData["FilesExtension"].ToString();
                    ret.FileExtensionBlacklist = TempData["FileExtensionBlacklist"].ToString();


                }



            }
            ret.ConfigurationId = id;
            return View(ret);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GeneralSettings(GeneralSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {

                DataSet ds_GeneralSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_GeneralSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { model.AppId });
                if (ds_GeneralSetting != null && ds_GeneralSetting.Tables != null && ds_GeneralSetting.Tables.Count > 0 && ds_GeneralSetting.Tables[0].Rows.Count > 0)
                {


                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_GeneralSetting + " set SiteTitle=@SiteTitle,MetaTitle=@MetaTitle,MetaDescription=@MetaDescription,MetaTags=@MetaTags,MetaAuthor=@MetaAuthor,HomepageHTML=@HomepageHTML,FooterHTML=@FooterHTML,AnalyticsCode=@AnalyticsCode,LogoImage = @LogoImage, FavIcon = @FavIcon, AppId = @AppId where GenralId = @GenralId ", new List<string>() { "@SiteTitle", "@MetaTitle", "@MetaDescription", "@MetaTags", "@MetaAuthor", "@HomepageHTML", "@FooterHTML", "@AnalyticsCode", "@LogoImage", "@FavIcon", "@AppId", "@GenralId" }, new List<object>() { model.SiteTitle != null ? model.SiteTitle : "", model.MetaTitle != null ? model.MetaTitle : "", model.MetaDescription != null ? model.MetaDescription : "", model.MetaTags != null ? model.MetaTags : "", model.MetaAuthor != null ? model.MetaAuthor : "", model.HomepageHTML != null ? model.HomepageHTML : "", model.FooterHTML != null ? model.FooterHTML : "", model.AnalyticsCode != null ? model.AnalyticsCode : "", model.LogoImage != null ? model.LogoImage : "", model.FavIcon != null ? model.FavIcon : "", model.AppId, model.GenralId });


                    TempData["message"] = "Record saved successfully";
                }
                else
                {

                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_GeneralSetting + "(SiteTitle,MetaTitle,MetaDescription,MetaTags,MetaAuthor,HomepageHTML,FooterHTML,AnalyticsCode,LogoImage,FavIcon,AppId) values(@SiteTitle,@MetaTitle,@MetaDescription,@MetaTags,@MetaAuthor,@HomepageHTML,@FooterHTML,@AnalyticsCode,@LogoImage,@FavIcon,@AppId) ", new List<string>() { "@SiteTitle", "@MetaTitle", "@MetaDescription", "@MetaTags", "@MetaAuthor", "@HomepageHTML", "@FooterHTML", "@AnalyticsCode", "@LogoImage", "@FavIcon", "@AppId" }, new List<object>() { model.SiteTitle != null ? model.SiteTitle : "", model.MetaTitle != null ? model.MetaTitle : "", model.MetaDescription != null ? model.MetaDescription : "", model.MetaTags != null ? model.MetaTags : "", model.MetaAuthor != null ? model.MetaAuthor : "", model.HomepageHTML != null ? model.HomepageHTML : "", model.FooterHTML != null ? model.FooterHTML : "", model.AnalyticsCode != null ? model.AnalyticsCode : "", model.LogoImage != null ? model.LogoImage : "", model.FavIcon != null ? model.FavIcon : "", model.AppId });

                    TempData["message"] = "Record saved successfully";

                }

            }
            else
            {
                string messages = string.Join("; ", ModelState.Values
                                                              .SelectMany(x => x.Errors)
                                                              .Select(x => x.ErrorMessage));
                string[] str2 = messages.Split(';');
                string str1 = str2[0].ToString();
                TempData["alert"] = str1;




                TempData["genralsettings"] = "genralsettings";
                TempData["SiteTitle"] = model.SiteTitle != null ? model.SiteTitle : "";
                TempData["MetaTitle"] = model.MetaTitle != null ? model.MetaTitle : "";
                TempData["MetaDescription"] = model.MetaDescription != null ? model.MetaDescription : "";
                TempData["MetaTags"] = model.MetaTags != null ? model.MetaTags : "";
                TempData["MetaAuthor"] = model.MetaAuthor != null ? model.MetaAuthor : "";
                TempData["HomepageHTML"] = model.HomepageHTML != null ? model.HomepageHTML : "";
                TempData["FooterHTML"] = model.FooterHTML != null ? model.FooterHTML : ""; ;
                TempData["AnalyticsCode"] = model.AnalyticsCode != null ? model.AnalyticsCode : ""; ;
                TempData["LogoImage"] = model.LogoImage != null ? model.LogoImage : ""; ;
                TempData["FavIcon"] = model.FavIcon != null ? model.FavIcon : ""; ;




            }

            return RedirectToAction("Configuration", "AdminPanel", new { id = 1, Appid = model.AppId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SecuritySettings(SecuritySettingsViewModel model)
        {
            if (ModelState.IsValid)
            {

                DataSet ds_SecuritySetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_SecuritySetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { model.AppId });
                if (ds_SecuritySetting != null && ds_SecuritySetting.Tables != null && ds_SecuritySetting.Tables.Count > 0 && ds_SecuritySetting.Tables[0].Rows.Count > 0)
                {

                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_SecuritySetting + " set PublicRegistrationEnable=@PublicRegistrationEnable,DefaultRole=@DefaultRole,EmailConfirmation=@EmailConfirmation,RecaptchaSiteKey=@RecaptchaSiteKey,RecaptchaSecretKey=@RecaptchaSecretKey,RecaptchaEnabled=@RecaptchaEnabled,GoogleMapsAPI =@GoogleMapsAPI,AppId =@AppId where SecurityId = @SecurityId", new List<string>() { "@PublicRegistrationEnable","@DefaultRole","@EmailConfirmation","@RecaptchaSiteKey","@RecaptchaSecretKey","@RecaptchaEnabled",
                      "@GoogleMapsAPI","@AppId","@SecurityId"}, new List<object>() { model.PublicRegistrationEnable, model.DefaultRole != null ? model.DefaultRole : 0, model.EmailConfirmation, model.RecaptchaSiteKey != null ? model.RecaptchaSiteKey : "", model.RecaptchaSecretKey != null ? model.RecaptchaSecretKey : "", model.RecaptchaEnabled, model.GoogleMapsAPI != null ? model.GoogleMapsAPI : "", model.AppId, model.SecurityId });
                    TempData["message"] = "Record saved successfully";
                }
                else
                {

                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_SecuritySetting + " (PublicRegistrationEnable,DefaultRole,EmailConfirmation,RecaptchaSiteKey,RecaptchaSecretKey,RecaptchaEnabled,GoogleMapsAPI,AppId ) values(@PublicRegistrationEnable, @DefaultRole, @EmailConfirmation, @RecaptchaSiteKey, @RecaptchaSecretKey, @RecaptchaEnabled,@GoogleMapsAPI,@AppId)", new List<string>() { "@PublicRegistrationEnable","@DefaultRole","@EmailConfirmation","@RecaptchaSiteKey","@RecaptchaSecretKey","@RecaptchaEnabled",
                      "@GoogleMapsAPI","@AppId"}, new List<object>() { model.PublicRegistrationEnable, model.DefaultRole != null ? model.DefaultRole : 0, model.EmailConfirmation, model.RecaptchaSiteKey != null ? model.RecaptchaSiteKey : "", model.RecaptchaSecretKey != null ? model.RecaptchaSecretKey : "", model.RecaptchaEnabled, model.GoogleMapsAPI != null ? model.GoogleMapsAPI : "", model.AppId });

                    TempData["message"] = "Record saved successfully";

                }

            }
            else
            {
                string messages = string.Join("; ", ModelState.Values
                                                             .SelectMany(x => x.Errors)
                                                             .Select(x => x.ErrorMessage));
                string[] str2 = messages.Split(';');
                string str1 = str2[0].ToString();
                TempData["alert"] = str1;


                TempData["SecuritySettings"] = "SecuritySettings";
                TempData["PublicRegistrationEnable"] = model.PublicRegistrationEnable;
                TempData["DefaultRole"] = model.DefaultRole != null ? model.DefaultRole : 0;
                TempData["EmailConfirmation"] = model.EmailConfirmation;
                TempData["RecaptchaSiteKey"] = model.RecaptchaSiteKey != null ? model.RecaptchaSiteKey : "";
                TempData["RecaptchaSecretKey"] = model.RecaptchaSecretKey != null ? model.RecaptchaSecretKey : "";
                TempData["RecaptchaEnabled"] = model.RecaptchaEnabled;
                TempData["GoogleMapsAPI"] = model.GoogleMapsAPI != null ? model.GoogleMapsAPI : "";
            }
            return RedirectToAction("Configuration", "AdminPanel", new { id = 2, Appid = model.AppId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EmailSettings(EmailSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {

                DataSet ds_EmailSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_EmailSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { model.AppId });
                if (ds_EmailSetting != null && ds_EmailSetting.Tables != null && ds_EmailSetting.Tables.Count > 0 && ds_EmailSetting.Tables[0].Rows.Count > 0)
                {


                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_EmailSetting + " set MailSendingComponent=@MailSendingComponent,EmailAddress=@EmailAddress,EmailName=@EmailName,SMTPServer=@SMTPServer,SMTPUsername=@SMTPUsername,SMTPPassword=@SMTPPassword,SMTPPort=@SMTPPort,SMTPEncryption=@SMTPEncryption,AppId=@AppId where EmailId = @EmailId ", new List<string>() { "@MailSendingComponent", "@EmailAddress", "@EmailName", "@SMTPServer", "@SMTPUsername", "@SMTPPassword", "@SMTPPort", "@SMTPEncryption", "@AppId", "@EmailId" }, new List<object>() { model.MailSendingComponent != null ? model.MailSendingComponent : "", model.EmailAddress != null ? model.EmailAddress : "", model.EmailName != null ? model.EmailName : "", model.SMTPServer != null ? model.SMTPServer : "", model.SMTPUsername != null ? model.SMTPUsername : "", model.SMTPPassword != null ? model.SMTPPassword : "", model.SMTPPort != null ? model.SMTPPort : "", model.SMTPEncryption != null ? model.SMTPEncryption : "", model.AppId, model.EmailId });


                    TempData["message"] = "Record saved successfully";
                }
                else
                {

                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_EmailSetting + " (MailSendingComponent,EmailAddress,EmailName,SMTPServer,SMTPUsername,SMTPPassword,SMTPPort,SMTPEncryption,AppId) values(@MailSendingComponent,@EmailAddress,@EmailName,@SMTPServer,@SMTPUsername,@SMTPPassword,@SMTPPort,@SMTPEncryption,@AppId) ", new List<string>() { "@MailSendingComponent", "@EmailAddress", "@EmailName", "@SMTPServer", "@SMTPUsername", "@SMTPPassword", "@SMTPPort", "@SMTPEncryption", "@AppId" }, new List<object>() { model.MailSendingComponent != null ? model.MailSendingComponent : "", model.EmailAddress != null ? model.EmailAddress : "", model.EmailName != null ? model.EmailName : "", model.SMTPServer != null ? model.SMTPServer : "", model.SMTPUsername != null ? model.SMTPUsername : "", model.SMTPPassword != null ? model.SMTPPassword : "", model.SMTPPort != null ? model.SMTPPort : "", model.SMTPEncryption != null ? model.SMTPEncryption : "", model.AppId });

                    TempData["message"] = "Record saved successfully";

                }

            }
            else
            {

                string messages = string.Join("; ", ModelState.Values
                                                              .SelectMany(x => x.Errors)
                                                              .Select(x => x.ErrorMessage));
                string[] str2 = messages.Split(';');
                string str1 = str2[0].ToString();
                TempData["alert"] = str1;

                TempData["EmailSettings"] = "EmailSettings";
                TempData["MailSendingComponent"] = model.MailSendingComponent != null ? model.MailSendingComponent : "";
                TempData["EmailAddress"] = model.EmailAddress != null ? model.EmailAddress : "";
                TempData["SMTPServer"] = model.SMTPServer != null ? model.SMTPServer : "";
                TempData["SMTPUsername"] = model.SMTPUsername != null ? model.SMTPUsername : "";
                TempData["SMTPPassword"] = model.SMTPPassword != null ? model.SMTPPassword : "";
                TempData["SMTPPort"] = model.SMTPPort != null ? model.SMTPPort : "";
                TempData["SMTPEncryption"] = model.SMTPEncryption != null ? model.SMTPEncryption : "";


            }
            return RedirectToAction("Configuration", "AdminPanel", new { id = 3, Appid = model.AppId });


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UploadSettings(UploadSettingsViewModel model)
        {
            if (ModelState.IsValid)
            {
                DataSet ds_UploadSetting = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_UploadSetting + " where AppId=@AppId", new List<string>() { "@AppId" }, new List<object>() { model.AppId });
                if (ds_UploadSetting != null && ds_UploadSetting.Tables != null && ds_UploadSetting.Tables.Count > 0 && ds_UploadSetting.Tables[0].Rows.Count > 0)
                {
                    SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_UploadSetting + " set UploadComponent=@UploadComponent,UploadDirectoryPath=@UploadDirectoryPath,MaxImageSize=@MaxImageSize,MaxFileSize=@MaxFileSize,ImagesExtension = @ImagesExtension, FilesExtension = @FilesExtension, FileExtensionBlacklist = @FileExtensionBlacklist, AppId = @AppId where UploadId=@UploadId", new List<string>() { "@UploadComponent","@UploadDirectoryPath","@MaxImageSize","@MaxFileSize",
                      "@ImagesExtension","@FilesExtension","@FileExtensionBlacklist","@AppId", "@UploadId" }, new List<object>() { model.UploadComponent != null ? model.UploadComponent : "", model.UploadDirectoryPath != null ? model.UploadDirectoryPath : "", model.MaxImageSize != null ? model.MaxImageSize : "", model.MaxFileSize != null ? model.MaxFileSize : "", model.ImagesExtension != null ? model.ImagesExtension : "", model.FilesExtension != null ? model.FilesExtension : "", model.FileExtensionBlacklist != null ? model.FileExtensionBlacklist : "", model.AppId, model.UploadId });
                    TempData["message"] = "Record saved successfully";
                }
                else
                {
                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_UploadSetting + " (UploadComponent,UploadDirectoryPath,MaxImageSize,MaxFileSize, ImagesExtension, FilesExtension, FileExtensionBlacklist, AppId) values(@UploadComponent,@UploadDirectoryPath,@MaxImageSize,@MaxFileSize, @ImagesExtension, @FilesExtension, @FileExtensionBlacklist, @AppId) ", new List<string>() { "@UploadComponent","@UploadDirectoryPath","@MaxImageSize","@MaxFileSize",
                      "@ImagesExtension","@FilesExtension","@FileExtensionBlacklist","@AppId" }, new List<object>() { model.UploadComponent != null ? model.UploadComponent : "", model.UploadDirectoryPath != null ? model.UploadDirectoryPath : "", model.MaxImageSize != null ? model.MaxImageSize : "", model.MaxFileSize != null ? model.MaxFileSize : "", model.ImagesExtension != null ? model.ImagesExtension : "", model.FilesExtension != null ? model.FilesExtension : "", model.FileExtensionBlacklist != null ? model.FileExtensionBlacklist : "", model.AppId });

                    TempData["message"] = "Record saved successfully";

                }

            }
            else
            {
                string messages = string.Join("; ", ModelState.Values
                                                              .SelectMany(x => x.Errors)
                                                              .Select(x => x.ErrorMessage));
                string[] str2 = messages.Split(';');
                string str1 = str2[0].ToString();
                TempData["alert"] = str1;

                TempData["UploadSettings"] = "UploadSettings";
                TempData["UploadComponent"] = model.UploadComponent != null ? model.UploadComponent : "";
                TempData["UploadDirectoryPath"] = model.UploadDirectoryPath != null ? model.UploadDirectoryPath : "";
                TempData["MaxImageSize"] = model.MaxImageSize != null ? model.MaxImageSize : "";
                TempData["MaxFileSize"] = model.MaxFileSize != null ? model.MaxFileSize : "";
                TempData["ImagesExtension"] = model.ImagesExtension != null ? model.ImagesExtension : "";
                TempData["FilesExtension"] = model.FilesExtension != null ? model.FilesExtension : "";
                TempData["FileExtensionBlacklist"] = model.FileExtensionBlacklist != null ? model.FileExtensionBlacklist : "";



            }
            return RedirectToAction("Configuration", "AdminPanel", new { id = 4, Appid = model.AppId });

        }



        public IActionResult ManageUserRole(int? id)
        {
            if (Check_Login())
            {
                UserListViewModel ret = new UserListViewModel();
                ret.lst_role = new List<RoleViewModel>();
                ret.lst_user = new List<UserViewModel>();
                ret.lst_all_user = new List<UserViewModel>();
                ret.lst_UserRole = new List<UserRoleViewModel>();

                try
                {
                    DataSet ds_Role = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Role);
                    if (ds_Role != null && ds_Role.Tables != null && ds_Role.Tables.Count > 0)
                    {
                        ret.lst_role = GenericFunctions.ConvertDataTable<RoleViewModel>(ds_Role.Tables[0]);
                    }


                    DataSet ds_UserRole = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_UserRoles);
                    if (ds_UserRole != null && ds_UserRole.Tables != null && ds_UserRole.Tables.Count > 0)
                    {
                        ret.lst_UserRole = GenericFunctions.ConvertDataTable<UserRoleViewModel>(ds_UserRole.Tables[0]);
                    }


                    if (id > 0)
                    {
                        DataSet ds_User = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User + " where ID=@ID ", new List<string>() { "@ID" }, new List<object>() { id });
                        if (ds_User != null && ds_User.Tables != null && ds_User.Tables.Count > 0)
                        {
                            ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_User.Tables[0]);

                            if (ret.lst_user != null && ret.lst_user.Count > 0)
                            {
                                foreach (var user_item in ret.lst_user)
                                {
                                    user_item.chk_Select = true;
                                }
                            }
                        }

                        if (ret.lst_role != null && ret.lst_role.Count > 0 && ret.lst_UserRole != null && ret.lst_UserRole.Count > 0)
                        {
                            foreach (var role_item in ret.lst_role)
                            {
                                var obj_user_role = (from ur in ret.lst_UserRole
                                                     where ur.UserID == id && ur.RoleID == role_item.RoleID
                                                     select ur).FirstOrDefault();
                                if (obj_user_role != null)
                                {
                                    role_item.chk_Select = true;
                                }
                            }
                        }

                        DataSet ds_all_User = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User);
                        if (ds_all_User != null && ds_all_User.Tables != null && ds_all_User.Tables.Count > 0)
                        {
                            ret.lst_all_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_all_User.Tables[0]);
                        }
                    }
                    else
                    {
                        DataSet ds_User = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User);
                        if (ds_User != null && ds_User.Tables != null && ds_User.Tables.Count > 0)
                        {
                            ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_User.Tables[0]);
                            ret.lst_all_user = ret.lst_user;
                        }
                    }

                }
                catch (Exception ex) { TempData["error"] = ex.Message; }

                return View(ret);
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ManageUserRole(UserListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                UserListViewModel ret = new UserListViewModel();
                try
                {
                    if (btncmd == "Submit" && model.lst_user != null && model.lst_user.Count > 0 && model.lst_role != null && model.lst_role.Count > 0)
                    {
                        /// get checked user only
                        model.lst_user = (from u in model.lst_user
                                          where u.chk_Select == true
                                          select u).ToList();

                        /// get checked role only
                        model.lst_role = (from r in model.lst_role
                                          where r.chk_Select == true
                                          select r).ToList();

                        if (model.lst_user != null && model.lst_user.Count > 0 && model.lst_role != null && model.lst_role.Count > 0)
                        {
                            foreach (var user_item in model.lst_user)
                            {
                                //// delete existiong record
                                SQLServerDBConn.RunDeleteQuery("delete from " + CommonClass.ConstantValue.tbl_UserRoles + " where UserID={0}", new List<string>() { "@UserID" }, new List<object>() { user_item.ID });

                                foreach (var role_item in model.lst_role)
                                {
                                    /// insert record
                                    SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_UserRoles + " (UserID,RoleID) values(@UserID, @RoleID) ", new List<string>() { "@UserID", "@RoleID" }, new List<object>() { user_item.ID, role_item.RoleID });

                                    TempData["message"] = "Successfully Save";
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { TempData["error"] = ex.Message; }
                return RedirectToAction("ManageUserRole", new { id = 0 });
            }
            else
            {
                return RedirectToAction("Index", "User");
            }
        }


        public IActionResult Appinfo(int? Id)
        {
            ApplicationListViewModel ret = new ApplicationListViewModel();
            if (Check_Login())
            {
                ret.AppID = Id;
                try
                {
                    ret.lstApp = new List<ApplicationViewModel>();
                    DataSet ds_AppCreation = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_AppInfo + "", new List<string>() { }, new List<object>() { });

                    if (ds_AppCreation != null && ds_AppCreation.Tables != null && ds_AppCreation.Tables.Count > 0)
                    {
                        ret.lstApp = GenericFunctions.ConvertDataTable<ApplicationViewModel>(ds_AppCreation.Tables[0]);
                    }

                    if (Id > 0 && ret.lstApp != null && ret.lstApp.Count > 0)
                    {
                        var obj_DataViewQuery = (from q in ret.lstApp
                                                 where q.AppID == Id
                                                 select q).FirstOrDefault();
                        if (obj_DataViewQuery != null)
                        {
                            ret.AppID = obj_DataViewQuery.AppID;
                            ret.AppTitle = obj_DataViewQuery.AppTitle;
                            ret.NamePlural = obj_DataViewQuery.NamePlural;
                            ret.ObjectName = obj_DataViewQuery.ObjectName;
                            ret.Description = obj_DataViewQuery.Description;
                            ret.CreatedDate = obj_DataViewQuery.CreatedDate;
                            ret.IsDeleted = obj_DataViewQuery.IsDeleted;
                        }
                    }
                }

                catch
                {


                }
                return View(ret);
            }

            else
            {
                return RedirectToAction("index", "User");

            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Appinfo(ApplicationListViewModel model, string btncmd)
        {
            if (Check_Login())
            {
                ApplicationListViewModel ret = new ApplicationListViewModel();

                try
                {
                    ret.lstApp = new List<ApplicationViewModel>();
                    if (btncmd == "Submit")
                    {

                        ret.lstApp = new List<ApplicationViewModel>();
                        DataSet ds_AppCreation = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_AppInfo + "", new List<string>() { }, new List<object>() { });

                        if (ds_AppCreation != null && ds_AppCreation.Tables != null && ds_AppCreation.Tables.Count > 0)
                        {
                            ret.lstApp = GenericFunctions.ConvertDataTable<ApplicationViewModel>(ds_AppCreation.Tables[0]);
                        }


                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.AppID > 0)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_AppInfo + "  set  AppTitle=@AppTitle, ObjectName=@ObjectName, NamePlural=@NamePlural ,Description=@Description,UpdatedDate=@UpdatedDate where AppID=@AppID ", new List<string>() { "@AppTitle", "@ObjectName", "@NamePlural", "@Description", "@UpdatedDate", "@AppID" }, new List<object>() { model.AppTitle, model.ObjectName != null ? model.ObjectName : "", model.NamePlural != null ? model.NamePlural : "", model.Description != null ? model.Description : "", DateTime.Now, model.AppID });
                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_AppInfo + " (AppTitle, ObjectName, NamePlural, Description,CreatedDate) values(@AppTitle, @ObjectName, @NamePlural, @Description,@CreatedDate) ", new List<string>() { "@AppTitle", "@ObjectName", "@NamePlural", "@Description", "@CreatedDate" }, new List<object>() { model.AppTitle, model.ObjectName != null ? model.ObjectName : "", model.NamePlural != null ? model.NamePlural : "", model.Description != null ? model.Description : "", DateTime.Now });
                                TempData["message"] = "Record saved successfully";
                            }

                        }
                        else
                        {
                            string messages = string.Join(";", ModelState.Values
                                                                .SelectMany(x => x.Errors)
                                                                .Select(x => x.ErrorMessage));
                            string[] str2 = messages.Split(';');
                            string str1 = str2[0].ToString();

                            TempData["alert"] = str1;

                            return View(ret);

                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["alert"] = ex.Message;
                }

            }
            return RedirectToAction("Appinfo", "AdminPanel");
        }
        // all role related form................
        public IActionResult Role(int? Id)
        {

            RoleListViewModel ret = new RoleListViewModel();
            if (Check_Login())
            {
                ret.RoleID = Id;
                try
                {
                    ret.lst_Role = new List<RoleViewModel>();
                    DataSet ds_Role = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Role + "", new List<string>() { }, new List<object>() { });

                    if (ds_Role != null && ds_Role.Tables != null && ds_Role.Tables.Count > 0)
                    {
                        ret.lst_Role = GenericFunctions.ConvertDataTable<RoleViewModel>(ds_Role.Tables[0]);
                    }

                    if (Id > 0 && ret.lst_Role != null && ret.lst_Role.Count > 0)
                    {
                        var obj_DataViewQuery = (from q in ret.lst_Role
                                                 where q.RoleID == Id
                                                 select q).FirstOrDefault();
                        if (obj_DataViewQuery != null)
                        {
                            ret.RoleID = obj_DataViewQuery.RoleID;
                            ret.Title = obj_DataViewQuery.Title;
                            ret.Description = obj_DataViewQuery.Description;
                            ret.Glyph = obj_DataViewQuery.Glyph;
                            ret.Enabled = obj_DataViewQuery.Enabled;
                            //ret.CreatedDate = obj_DataViewQuery.CreatedDate;
                            //ret.IsDeleted = obj_DataViewQuery.IsDeleted;
                        }
                    }
                }

                catch
                {


                }
                return View(ret);
            }

            else
            {
                return RedirectToAction("index", "User");

            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Role(RoleListViewModel model, string btncmd)
        {
            RoleListViewModel ret = new RoleListViewModel();
            if (Check_Login())
            {
                try
                {
                    ret.lst_Role = new List<RoleViewModel>();
                    ret.RoleID = model.RoleID;
                    if (btncmd == "Submit")
                    {

                        ret.lst_Role = new List<RoleViewModel>();

                        DataSet ds_Role = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Role + "", new List<string>() { }, new List<object>() { });

                        if (ds_Role != null && ds_Role.Tables != null && ds_Role.Tables.Count > 0)
                        {
                            ret.lst_Role = GenericFunctions.ConvertDataTable<RoleViewModel>(ds_Role.Tables[0]);
                        }
                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.RoleID > 0)
                            {

                                DataSet ds_RoleCheck = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Role + " where Title=@Title and RoleID!=@RoleID", new List<string>() { "@Title", "@RoleID" }, new List<object>() { model.Title, model.RoleID });


                                if (ds_RoleCheck != null && ds_RoleCheck.Tables != null && ds_RoleCheck.Tables.Count > 0 && ds_RoleCheck.Tables[0].Rows.Count > 0)
                                {
                                    TempData["message"] = "This role title already exist";
                                    return View(ret);
                                }





                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_Role + "  set  Title=@Title, Glyph=@Glyph, Description=@Description,Enabled=@Enabled where RoleID=@RoleID ", new List<string>() { "@Title", "@Glyph", "@Description", "@Enabled", "@RoleID" }, new List<object>() { model.Title, model.Glyph != null ? model.Glyph : "", model.Description != null ? model.Description : "", model.Enabled, model.RoleID });
                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                DataSet ds_RoleCheck = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Role + " where Title=@Title", new List<string>() { "@Title" }, new List<object>() { model.Title });


                                if (ds_RoleCheck != null && ds_RoleCheck.Tables != null && ds_RoleCheck.Tables.Count > 0 && ds_RoleCheck.Tables[0].Rows.Count > 0)
                                {
                                    TempData["message"] = "This role title already exist";
                                    return View(ret);
                                }




                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_Role + " (Title, Glyph, Description,Enabled) values(@Title, @Glyph, @Description,@Enabled) ", new List<string>() { "@Title", "@Glyph", "@Description", "@Enabled" }, new List<object>() { model.Title, model.Glyph != null ? model.Glyph : "", model.Description != null ? model.Description : "", model.Enabled });
                                TempData["message"] = "Record saved successfully";
                            }

                        }
                        else
                        {
                            string messages = string.Join(";", ModelState.Values
                                                                .SelectMany(x => x.Errors)
                                                                .Select(x => x.ErrorMessage));
                            string[] str2 = messages.Split(';');
                            string str1 = str2[0].ToString();

                            TempData["alert"] = str1;

                            return View(ret);

                        }
                    }
                }
                catch (Exception ex)
                {

                    TempData["alert"] = ex.Message;
                    ret.RoleID = model.RoleID;
                    return View(ret);
                }

            }

            return RedirectToAction("Role", "AdminPanel");
        }
        public IActionResult PermissionSegment(int? Id)
        {
            PermissionSegmentListViewModel ret = new PermissionSegmentListViewModel();
            if (Check_Login())
            {
                ret.PermissionSegmentID = Id;
                try
                {
                    ret.lst_PermissionSegment = new List<PermissionSegmentViewModel>();
                    DataSet ds_Permission = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionSegment + "", new List<string>() { }, new List<object>() { });

                    if (ds_Permission != null && ds_Permission.Tables != null && ds_Permission.Tables.Count > 0)
                    {
                        ret.lst_PermissionSegment = GenericFunctions.ConvertDataTable<PermissionSegmentViewModel>(ds_Permission.Tables[0]);
                    }

                    if (Id > 0 && ret.lst_PermissionSegment != null && ret.lst_PermissionSegment.Count > 0)
                    {
                        var obj_DataViewQuery = (from q in ret.lst_PermissionSegment
                                                 where q.PermissionSegmentID == Id
                                                 select q).FirstOrDefault();
                        if (obj_DataViewQuery != null)
                        {
                            ret.PermissionSegmentID = obj_DataViewQuery.PermissionSegmentID;
                            ret.Title = obj_DataViewQuery.Title;
                            ret.Description = obj_DataViewQuery.Description;
                            ret.Enabled = obj_DataViewQuery.Enabled;
                            //ret.CreatedDate = obj_DataViewQuery.CreatedDate;
                            //ret.IsDeleted = obj_DataViewQuery.IsDeleted;
                        }
                    }
                }

                catch
                {


                }
                return View(ret);
            }

            else
            {
                return RedirectToAction("index", "User");

            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PermissionSegment(PermissionSegmentListViewModel model, string btncmd)
        {
            PermissionSegmentListViewModel ret = new PermissionSegmentListViewModel();
            if (Check_Login())
            {
                try
                {
                    ret.lst_PermissionSegment = new List<PermissionSegmentViewModel>();
                    if (btncmd == "Submit")
                    {

                        ret.lst_PermissionSegment = new List<PermissionSegmentViewModel>();
                        DataSet ds_Permission = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionSegment + "", new List<string>() { }, new List<object>() { });

                        if (ds_Permission != null && ds_Permission.Tables != null && ds_Permission.Tables.Count > 0)
                        {
                            ret.lst_PermissionSegment = GenericFunctions.ConvertDataTable<PermissionSegmentViewModel>(ds_Permission.Tables[0]);
                        }
                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.PermissionSegmentID > 0)
                            {

                                DataSet ds_PermissionCheck = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionSegment + " where Title=@Title and PermissionSegmentID!=@PermissionSegmentID", new List<string>() { "@Title", "@PermissionSegmentID" }, new List<object>() { model.Title, model.PermissionSegmentID });


                                if (ds_PermissionCheck != null && ds_PermissionCheck.Tables != null && ds_PermissionCheck.Tables.Count > 0 && ds_PermissionCheck.Tables[0].Rows.Count > 0)
                                {
                                    TempData["alert"] = "This Permission title already exist";
                                    return View(ret);
                                }





                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_PermissionSegment + " set  Title=@Title,Description=@Description,Enabled=@Enabled where PermissionSegmentID=@PermissionSegmentID ", new List<string>() { "@Title", "@Description", "@Enabled", "@PermissionSegmentID" }, new List<object>() { model.Title, model.Description != null ? model.Description : "", model.Enabled, model.PermissionSegmentID });
                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {

                                DataSet ds_PermissionCheck = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionSegment + " where Title=@Title ", new List<string>() { "@Title" }, new List<object>() { model.Title });


                                if (ds_PermissionCheck != null && ds_PermissionCheck.Tables != null && ds_PermissionCheck.Tables.Count > 0 && ds_PermissionCheck.Tables[0].Rows.Count > 0)
                                {
                                    TempData["alert"] = "This Permission title already exist";
                                    return View(ret);
                                }



                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_PermissionSegment + " (Title, Description,Enabled) values(@Title,  @Description,@Enabled) ", new List<string>() { "@Title", "@Description", "@Enabled" }, new List<object>() { model.Title, model.Description != null ? model.Description : "", model.Enabled });
                                TempData["message"] = "Record saved successfully";
                            }

                        }
                        else
                        {
                            string messages = string.Join(";", ModelState.Values
                                                                .SelectMany(x => x.Errors)
                                                                .Select(x => x.ErrorMessage));
                            string[] str2 = messages.Split(';');
                            string str1 = str2[0].ToString();
                            TempData["alert"] = str1;
                            ret.PermissionSegmentID = model.PermissionSegmentID;
                            return View(ret);

                        }
                    }
                }
                catch (Exception ex)
                {

                    TempData["alert"] = ex.Message;
                    return View(ret);
                }

            }

            return RedirectToAction("PermissionSegment", "AdminPanel");

        }



        public IActionResult RolePermission(int? Id)
        {
            fillRole();
            fillPermission();
            fillPermissionFlags();
            RolePermissionsListViewModel ret = new RolePermissionsListViewModel();
            if (Check_Login())
            {
                ret.PermissionID = Id;
                try
                {
                    ret.lst_RolePermissions = new List<RolePermissionsViewModel>();
                    DataSet ds_Permission = SQLServerDBConn.RunSelectQuery("select C.*,D.Title As SegmentName from (select A.*,B.Title As RoleName from " + CommonClass.ConstantValue.tbl_RolePermissions + " as A inner join " + CommonClass.ConstantValue.tbl_Role + " As B on A.RoleID=B.RoleID)C inner join " + CommonClass.ConstantValue.tbl_PermissionSegment + " as D on c.SegmentID=D.PermissionSegmentID", new List<string>() { }, new List<object>() { });

                    if (ds_Permission != null && ds_Permission.Tables != null && ds_Permission.Tables.Count > 0)
                    {
                        ret.lst_RolePermissions = GenericFunctions.ConvertDataTable<RolePermissionsViewModel>(ds_Permission.Tables[0]);
                    }

                    if (Id > 0 && ret.lst_RolePermissions != null && ret.lst_RolePermissions.Count > 0)
                    {
                        var obj_DataViewQuery = (from q in ret.lst_RolePermissions
                                                 where q.PermissionID == Id
                                                 select q).FirstOrDefault();
                        if (obj_DataViewQuery != null)
                        {
                            ret.PermissionID = obj_DataViewQuery.PermissionID;
                            ret.RoleID = obj_DataViewQuery.RoleID;
                            ret.SegmentID = obj_DataViewQuery.SegmentID;
                            ret.PrivateDenySet = obj_DataViewQuery.PrivateDenySet;
                            ret.PrivateGrantSet = obj_DataViewQuery.PrivateGrantSet;
                            ret.PublicDenySet = obj_DataViewQuery.PublicDenySet;
                            ret.PublicGrantSet = obj_DataViewQuery.PublicGrantSet;
                        }
                    }
                }

                catch (Exception ex)
                {


                }
                return View(ret);
            }

            else
            {
                return RedirectToAction("index", "User");

            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RolePermission(RolePermissionsListViewModel model, string btncmd)
        {
            RolePermissionsListViewModel ret = new RolePermissionsListViewModel();
            fillRole();
            fillPermission();
            fillPermissionFlags();
            if (Check_Login())
            {
                try
                {
                    ret.lst_RolePermissions = new List<RolePermissionsViewModel>();
                    if (btncmd == "Submit")
                    {
                        ret.lst_RolePermissions = new List<RolePermissionsViewModel>();
                        DataSet ds_Permission = SQLServerDBConn.RunSelectQuery("select C.*,D.Title As SegmentName from (select A.*,B.Title As RoleName from " + CommonClass.ConstantValue.tbl_RolePermissions + " as A inner join " + CommonClass.ConstantValue.tbl_Role + " As B on A.RoleID=B.RoleID)C inner join " + CommonClass.ConstantValue.tbl_PermissionSegment + " as D on c.SegmentID=D.PermissionSegmentID", new List<string>() { }, new List<object>() { });

                        if (ds_Permission != null && ds_Permission.Tables != null && ds_Permission.Tables.Count > 0)
                        {
                            ret.lst_RolePermissions = GenericFunctions.ConvertDataTable<RolePermissionsViewModel>(ds_Permission.Tables[0]);
                        }
                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.PermissionID > 0)
                            {
                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_RolePermissions + " set  RoleID=@RoleID,SegmentID=@SegmentID,PublicGrantSet=@PublicGrantSet,PublicDenySet=@PublicDenySet,PrivateGrantSet=@PrivateGrantSet,PrivateDenySet=@PrivateDenySet where PermissionID=@PermissionID ", new List<string>() { "@RoleID", "@SegmentID", "@PublicGrantSet", "@PublicDenySet", "@PrivateGrantSet", "@PrivateDenySet", "@PermissionID" }, new List<object>() { model.RoleID, model.SegmentID != null ? model.SegmentID : 0, model.PublicGrantSet, model.PublicDenySet, model.PrivateGrantSet, model.PrivateDenySet, model.PermissionID });
                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_RolePermissions + "(RoleID,SegmentID,PublicGrantSet,PublicDenySet,PrivateGrantSet,PrivateDenySet) values(@RoleID,@SegmentID,@PublicGrantSet,@PublicDenySet,@PrivateGrantSet,@PrivateDenySet) ", new List<string>() { "@RoleID", "@SegmentID", "@PublicGrantSet", "@PublicDenySet", "@PrivateGrantSet", "@PrivateDenySet" }, new List<object>() { model.RoleID, model.SegmentID != null ? model.SegmentID : 0, model.PublicGrantSet, model.PublicDenySet, model.PrivateGrantSet, model.PrivateDenySet });

                                TempData["message"] = "Record saved successfully";
                            }

                        }
                        else
                        {
                            string messages = string.Join(";", ModelState.Values
                                                                .SelectMany(x => x.Errors)
                                                                .Select(x => x.ErrorMessage));
                            string[] str2 = messages.Split(';');
                            string str1 = str2[0].ToString();
                            TempData["alert"] = str1;

                            return View(ret);

                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["alert"] = ex.Message;
                    return View(ret);
                }
            }
            return RedirectToAction("RolePermission", "AdminPanel");

        }


        public IActionResult UserCreation(int? Id)
        {
            UserListViewModel ret = new UserListViewModel();
            if (Check_Login())
            {
                ret.ID = Id;
                try
                {
                    ret.lst_user = new List<UserViewModel>();
                    DataSet ds_Role = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User + "", new List<string>() { }, new List<object>() { });

                    if (ds_Role != null && ds_Role.Tables != null && ds_Role.Tables.Count > 0)
                    {
                        ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_Role.Tables[0]);
                    }

                    if (Id > 0 && ret.lst_user != null && ret.lst_user.Count > 0)
                    {
                        var obj_DataViewQuery = (from q in ret.lst_user
                                                 where q.ID == Id
                                                 select q).FirstOrDefault();
                        if (obj_DataViewQuery != null)
                        {
                            ret.ID = obj_DataViewQuery.ID;
                            ret.email = obj_DataViewQuery.email;
                            ret.Login = obj_DataViewQuery.Login;
                            ret.Password = obj_DataViewQuery.Password;
                            ret.IsEnable = obj_DataViewQuery.IsEnable;
                            ret.creationdate = obj_DataViewQuery.creationdate;
                            //ret.IsDeleted = obj_DataViewQuery.IsDeleted;
                        }
                    }
                }


                catch (Exception ex)
                {


                }
                return View(ret);
            }
            else
            {
                return RedirectToAction("index", "User");

            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserCreation(UserListViewModel model, string btncmd)
        {

            UserListViewModel ret = new UserListViewModel();
            if (Check_Login())
            {
                try
                {
                    ret.lst_user = new List<UserViewModel>();
                    ret.ID = model.ID;
                    if (btncmd == "Submit")
                    {

                        ret.lst_user = new List<UserViewModel>();

                        DataSet ds_Role = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User + "", new List<string>() { }, new List<object>() { });

                        if (ds_Role != null && ds_Role.Tables != null && ds_Role.Tables.Count > 0)
                        {
                            ret.lst_user = GenericFunctions.ConvertDataTable<UserViewModel>(ds_Role.Tables[0]);
                        }
                        if (ModelState.IsValid)
                        {
                            ///if current record update
                            if (model.ID > 0)
                            {

                                DataSet ds_RoleCheck = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User + " where email=@email and ID!=@ID", new List<string>() { "@email", "@ID" }, new List<object>() { model.email, model.ID });

                                if (ds_RoleCheck != null && ds_RoleCheck.Tables != null && ds_RoleCheck.Tables.Count > 0 && ds_RoleCheck.Tables[0].Rows.Count > 0)
                                {
                                    TempData["message"] = "This Email already exist";
                                    return View(ret);
                                }


                                SQLServerDBConn.RunUpdateQuery("update " + CommonClass.ConstantValue.tbl_User + "  set  Login=@Login, Password=@Password, email=@email,IsEnable=@IsEnable where ID=@ID ", new List<string>() { "@Login", "@Password", "@email", "@IsEnable", "@ID" }, new List<object>() { model.email != null ? model.email : "", model.Password != null ? model.Password : "", model.email != null ? model.email : "", model.IsEnable, model.ID });
                                TempData["message"] = "Record saved successfully";

                            }
                            else  ////create new record
                            {
                                DataSet ds_RoleCheck = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_User + " where email=@email", new List<string>() { "@email" }, new List<object>() { model.email });

                                if (ds_RoleCheck != null && ds_RoleCheck.Tables != null && ds_RoleCheck.Tables.Count > 0 && ds_RoleCheck.Tables[0].Rows.Count > 0)
                                {
                                    TempData["message"] = "This Email already exist";
                                    return View(ret);
                                }


                                SQLServerDBConn.RunInsertQuery("insert into " + CommonClass.ConstantValue.tbl_User + " (Login, Password, email, IsEnable) values(@Login, @Password, @email, @IsEnable)", new List<string>() { "@Login", "@Password", "@email", "@IsEnable" }, new List<object>() { model.email != null ? model.email : "", model.Password != null ? model.Password : "", model.email != null ? model.email : "", model.IsEnable });
                                TempData["message"] = "Record saved successfully";
                            }
                        }
                        else
                        {
                            string messages = string.Join(";", ModelState.Values
                                                                .SelectMany(x => x.Errors)
                                                                .Select(x => x.ErrorMessage));
                            string[] str2 = messages.Split(';');
                            string str1 = str2[0].ToString();

                            TempData["alert"] = str1;

                            return View(ret);

                        }
                    }
                }
                catch (Exception ex)
                {

                    TempData["alert"] = ex.Message;
                    return View(ret);
                }

            }

            return RedirectToAction("UserCreation", "AdminPanel");



        }


        public void fillApdata()
        {
            List<AppViewModel> lstcal = new List<AppViewModel>();
            DataSet ds = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_AppInfo + "", new List<string>() { }, new List<object>() { });
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstcal = GenericFunctions.ConvertDataTable<AppViewModel>(ds.Tables[0]);

                // var res = (from k in lstcal select k).ToList();
                ViewBag.AppData = lstcal;
            }

        }

        [HttpGet]
        public JsonResult getEnumJson(string EnumName)
        {
            if (Check_Login())
            {
                List<EnumViewModel> lst_Enum = new List<EnumViewModel>();
                try
                {
                    lst_Enum = getEnumList(EnumName);

                    return Json(lst_Enum);
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
            }
            return Json("");
        }
        [HttpGet]
        public JsonResult getDataViewQueryGroup(int ViewID)
        {
            if (Check_Login())
            {
                List<DataViewQueryGroupViewModel> lst_DataViewQueryGroup = new List<DataViewQueryGroupViewModel>();
                try
                {
                    DataSet ds_DataViewQueryGroup = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewQueryGroup + " where ViewID={0}", new List<string>() { "@ViewID" }, new List<object>() { ViewID });
                    if (ds_DataViewQueryGroup != null && ds_DataViewQueryGroup.Tables != null && ds_DataViewQueryGroup.Tables.Count > 0)
                    {
                        lst_DataViewQueryGroup = GenericFunctions.ConvertDataTable<DataViewQueryGroupViewModel>(ds_DataViewQueryGroup.Tables[0]);
                    }
                }
                catch (Exception ex) { TempData["error"] = ex.Message; }
                return Json(lst_DataViewQueryGroup);
            }
            return Json("");
        }
        [HttpGet]
        public JsonResult getDataViewActionByViewID(int ViewID)
        {
            if (Check_Login())
            {
                try
                {
                    List<DataViewActionViewModel> lst_DataViewAction = new List<DataViewActionViewModel>();
                    DataSet ds_DataViewActionParameter = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_DataViewAction);
                    if (ds_DataViewActionParameter != null && ds_DataViewActionParameter.Tables != null && ds_DataViewActionParameter.Tables.Count > 0)
                    {
                        lst_DataViewAction = GenericFunctions.ConvertDataTable<DataViewActionViewModel>(ds_DataViewActionParameter.Tables[0]);
                    }
                    return Json(lst_DataViewAction);
                }
                catch (Exception ex)
                { TempData["error"] = ex.Message; }
            }
            return Json("");
        }
        [HttpGet]
        public JsonResult getPermissionSegment()
        {
            List<PermissionSegmentViewModel> lst_PermissionSegment = new List<PermissionSegmentViewModel>();
            if (Check_Login())
            {
                DataSet ds_PermissionSegment = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_PermissionSegment + "", new List<string>() { }, new List<object>() { });
                if (ds_PermissionSegment != null && ds_PermissionSegment.Tables != null && ds_PermissionSegment.Tables.Count > 0)
                {
                    lst_PermissionSegment = GenericFunctions.ConvertDataTable<PermissionSegmentViewModel>(ds_PermissionSegment.Tables[0]);
                }
            }
            return Json(lst_PermissionSegment);
        }

        public IActionResult chart()
        {
            
          Random rnd = new Random();
            var lstModel = new List<ChartViewModel>();
            lstModel.Add(new ChartViewModel
            {
                DimensionOne = "Technology",
                Quantity = rnd.Next(100).ToString()
            });
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Sales",
            //    Quantity = rnd.Next(100)
            //});

            for (int i = 1; i <= 14; i++)
            {
                lstModel.Add(new ChartViewModel
                {
                    DimensionOne = "Mart"+i,
                    Quantity = (i * 10).ToString()
                });
            }

            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Human Resource",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Research and Development",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Acconting",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Support",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Logistics1",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Logistics2",
            //    Quantity = rnd.Next(100)
            //});

            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Logistics3",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Logistics4",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Logistics5",
            //    Quantity = rnd.Next(100)
            //});
            //lstModel.Add(new ChartViewModel
            //{
            //    DimensionOne = "Logistics6",
            //    Quantity = rnd.Next(100)
            //});











            return View(lstModel);
        }


        public string getnamebyTypeID(int typeid)
        {

            if (Check_Login())
            {
                string str = "Text";
                string strquery = "select * from " + CommonClass.ConstantValue.tbl_FieldType + " where ID='" + typeid + "'";
                int id = 0;
                DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery(strquery, new List<string> { }, new List<object> { });

                if (tbl_Formdata.Tables[0].Rows.Count > 0)
                {
                    str = tbl_Formdata.Tables[0].Rows[0]["name"].ToString();
                }

                return str;
            }
            else
            {
                return "";
            }
        }

        public string datatablecreation(string str)
        {

            if (Check_Login())
            {
                string strquery = "select * from " + CommonClass.ConstantValue.tbl_Form + " order by id desc";
                int id = 0;
                DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery(strquery, new List<string> { }, new List<object> { });

                if (tbl_Formdata.Tables[0].Rows.Count > 0)
                {
                    id = Convert.ToInt32(tbl_Formdata.Tables[0].Rows[0][0]);
                    id = id + 1;
                }

                str = str.Replace(" ", "_");

                str = str.ToUpper() + id.ToString();
                return str;
            }
            else
            {
                return "";
            }

        }

        public int datatablePanelcreation(int formid)
        {
            if (Check_Login())
            {
                List<string> lst_tbl_column = new List<string>();
                List<object> lst_tbl_value = new List<object>();
                string strquery = "select * from " + CommonClass.ConstantValue.tbl_Form + "  where ID=@FormID";
                lst_tbl_column.Add("@FormID");
                lst_tbl_value.Add(formid);

                string Panel = "";
                int id = 0;
                DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery(strquery, lst_tbl_column, lst_tbl_value);

                if (tbl_Formdata.Tables[0].Rows.Count > 0)
                {
                    Panel = tbl_Formdata.Tables[0].Rows[0]["Title"].ToString();

                }

                string getPanelinfo = "select* from " + CommonClass.ConstantValue.tbl_Panel + "  where FormID = @FormID";

                DataSet tbl_Panelinfo = SQLServerDBConn.RunSelectQuery(getPanelinfo, lst_tbl_column, lst_tbl_value);

                if (tbl_Panelinfo.Tables[0].Rows.Count > 0)
                {
                    id = Convert.ToInt32(tbl_Panelinfo.Tables[0].Rows[0]["ID"]);

                }
                else
                {
                    List<string> lst_tbl_column_info = new List<string>();
                    List<object> lst_tbl_value_info = new List<object>();


                    string qurey_Str = "insert into " + CommonClass.ConstantValue.tbl_Panel + "(FormID,UserID,TypeID,ModeID,TabID,Label,CreationDate) VALUES(@FormID,@UserID,@TypeID,@ModeID,@TabID,@Label,@CreationDate)";


                    lst_tbl_column_info.Add("@FormID");
                    lst_tbl_column_info.Add("@UserID");
                    lst_tbl_column_info.Add("@ModeID");
                    lst_tbl_column_info.Add("@TypeID");
                    lst_tbl_column_info.Add("@TabID");
                    lst_tbl_column_info.Add("@Label");
                    lst_tbl_column_info.Add("@CreationDate");
                    //value type.....
                    lst_tbl_value_info.Add(formid);
                    lst_tbl_value_info.Add("1");
                    lst_tbl_value_info.Add("1");
                    lst_tbl_value_info.Add("1");
                    lst_tbl_value_info.Add("1");
                    lst_tbl_value_info.Add(Panel);
                    lst_tbl_value_info.Add(DateTime.Now);

                    var insert_ID = SQLServerDBConn.RunInsertQuery(qurey_Str, lst_tbl_column_info, lst_tbl_value_info, true);
                    id = Convert.ToInt32(insert_ID);

                }

                return id;
            }
            else
            {
                return 0;
            }
        }

        public JsonResult fillFieldsType()
        {
            if (Check_Login())
            {
                List<FormFieldTypeViewModel> lst_FormFieldType = new List<FormFieldTypeViewModel>();
                string strquery = "select * from " + CommonClass.ConstantValue.tbl_FieldType + " order by name";
                int id = 0;
                DataSet ds_FormFieldType = SQLServerDBConn.RunSelectQuery(strquery, new List<string> { }, new List<object> { });
                if (ds_FormFieldType != null && ds_FormFieldType.Tables != null && ds_FormFieldType.Tables.Count > 0)
                {
                    lst_FormFieldType = GenericFunctions.ConvertDataTable<FormFieldTypeViewModel>(ds_FormFieldType.Tables[0]);
                }
                return Json(lst_FormFieldType);
            }
            else
            {
                return Json("");
            }
        }

        [HttpPost]
        public JsonResult fillfields(string FormID)
        {
            if (Check_Login())
            {
                List<FormFieldViewModel> lstcal = new List<FormFieldViewModel>();
                List<string> lst_tbl_column = new List<string>();
                List<object> lst_tbl_value = new List<object>();

                string strquery = "select * from " + CommonClass.ConstantValue.tbl_Field + "  where FormID=@FormID";
                lst_tbl_column.Add("@FormID");
                lst_tbl_value.Add(FormID);
                DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery(strquery, lst_tbl_column, lst_tbl_value);
                lstcal = GenericFunctions.ConvertDataTable<FormFieldViewModel>(tbl_Formdata.Tables[0]);
                return Json(DataTableToJSONWithJSONNet(lstcal));
            }
            else
            {
                return Json("");
            }
        }

        public List<FormFieldViewModel> getfieldsbyformid(int FormID)
        {
            List<FormFieldViewModel> lstcal = new List<FormFieldViewModel>();
            List<string> lst_tbl_column = new List<string>();
            List<object> lst_tbl_value = new List<object>();

            string strquery = "select * from " + CommonClass.ConstantValue.tbl_Field + "  where FormID=@FormID";
            lst_tbl_column.Add("@FormID");
            lst_tbl_value.Add(FormID);
            DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery(strquery, lst_tbl_column, lst_tbl_value);

            lstcal = GenericFunctions.ConvertDataTable<FormFieldViewModel>(tbl_Formdata.Tables[0]);

            return lstcal;
        }

        [HttpPost]
        public JsonResult filldatabase(string str)
        {
            if (Check_Login())
            {
                List<string> lst_tbl_column = new List<string>();
                List<object> lst_tbl_value = new List<object>();
                List<GetTableViewModel> lstcal = new List<GetTableViewModel>();

                // string strquery = "select * from " + CommonClass.ConstantValue.tbl_Datasource + "  where DataSourceId=@str";
                //  lst_tbl_column.Add("@str");
                //  lst_tbl_value.Add(str);
                //  DataSet tbl_datasource = SQLServerDBConn.RunSelectQuery(strquery, lst_tbl_column, lst_tbl_value);
                // if (tbl_datasource.Tables[0].Rows.Count > 0)
                // {
                //var connectionstring = tbl_datasource.Tables[0].Rows[0]["ConnStringName"].ToString();
                //SQLServerDBConn.DBStr = GetConnectionString(str);
                //SQLServerDBConn.Disconnect();
                //SQLServerDBConn.Connect();
                ChangeConnection(GetConnectionString(str));

                string strq = "select * from information_schema.tables where Table_type = 'BASE TABLE'";
                DataSet tbl_data = SQLServerDBConn.RunSelectQuery(strq, new List<string>(), new List<object>());
                lstcal = GenericFunctions.ConvertDataTable<GetTableViewModel>(tbl_data.Tables[0]);
                return Json(DataTableToJSONWithJSONNet(lstcal));

                //  }
                //  else
                // {
                //  return Json("");
                // }


            }
            else
            {
                return Json("");
            }
        }


        public void fillDataSource()
        {
            List<DataSourceViewModel> lstcal = new List<DataSourceViewModel>();
            DataSet ds = SQLServerDBConn.RunSelectQuery("select * from " + CommonClass.ConstantValue.tbl_Datasource + "", new List<string>() { }, new List<object>() { });
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstcal = GenericFunctions.ConvertDataTable<DataSourceViewModel>(ds.Tables[0]);

                // var res = (from k in lstcal select k).ToList();
                ViewBag.DataSource = lstcal;
            }

        }


        public void fillDataSourceTable()
        {
            List<GetTableViewModel> lstcal = new List<GetTableViewModel>();
            string strq = "select * from information_schema.tables where Table_type = 'BASE TABLE'";
            DataSet tbl_data = SQLServerDBConn.RunSelectQuery(strq, new List<string>(), new List<object>());
            lstcal = GenericFunctions.ConvertDataTable<GetTableViewModel>(tbl_data.Tables[0]);
            if (tbl_data.Tables[0].Rows.Count > 0)
            {
                lstcal = GenericFunctions.ConvertDataTable<GetTableViewModel>(tbl_data.Tables[0]);

                // var res = (from k in lstcal select k).ToList();
                ViewBag.DataSourceTable = lstcal;
            }

        }


        public DataTable fillReturnFieldsType()
        {

            string strquery = "select * from " + CommonClass.ConstantValue.tbl_FieldType + " order by name";
            int id = 0;
            DataSet tbl_Formdata = SQLServerDBConn.RunSelectQuery(strquery, new List<string> { }, new List<object> { });
            return tbl_Formdata.Tables[0];

        }

      


    }
}