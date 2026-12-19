using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using CommonFunctions;
using System.Data;
using DataAccess;
using Newtonsoft.Json;


namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChartApiController : ControllerBase
    {

        protected SQLServerAccess _SQLServerdbconn = null;
        public SQLServerAccess SQLServerDBConn
        {
            get
            {
                return _SQLServerdbconn;
            }
        }
        public ChartApiController()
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
        // GET: api/ChartApi
        [HttpGet]
        public IEnumerable<ChartViewModel> Get()
        {
            List<ChartViewModel> lstobj = new List<ChartViewModel>();

            lstobj.Add(new ChartViewModel
            {
                DimensionOne = "Technology",
                Quantity = "120"
            });
         
            return lstobj;
        }

        // GET: api/ChartApi/5
        [HttpGet("{id}", Name = "Get")]
        public string Get(int id)
        {

          return "value";
        }

        // POST: api/ChartApi
        [HttpPost]
        public IEnumerable<ChartViewModel> Post(ChartInfoViewModel obj)
        {
            var lstModel = new List<ChartViewModel>();

            var msgshow = "";
            if (obj.Query != "")
            {
                try
                {
                    DataSet ds_user = SQLServerDBConn.RunSelectQuery(obj.Query, new List<string>() { }, new List<object>() { });
                    if (ds_user.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < ds_user.Tables[0].Rows.Count; i++)
                        {
                            lstModel.Add(new ChartViewModel
                            {
                                DimensionOne = ds_user.Tables[0].Rows[i][obj.Lable.ToString()].ToString(),
                                Quantity = ds_user.Tables[0].Rows[i][obj.Data.ToString()].ToString(),
                            });

                        }
                        msgshow = "succsess";
                    }
                    else
                    {
                        msgshow = "no record found";
                    }
                }
                catch(Exception ex)
                {
                    msgshow = ex.Message;
                }
                lstModel.Add(new ChartViewModel
                {
                    DimensionOne = msgshow,
                    Quantity = "0",
                });
                return  lstModel;
            }
            else
            {
                //if(obj.FormID != null)
                //{
                //    DataSet ds_form = SQLServerDBConn.RunSelectQuery("select * from  " + CommonClass.ConstantValue.tbl_Form + "  where ID={0} ", new List<string>() { "@ID" }, new List<object>() { obj.FormID });
                //    if (ds_form != null && ds_form.Tables != null && ds_form.Tables.Count == 1 && ds_form.Tables[0] != null && ds_form.Tables[0].Rows != null && ds_form.Tables[0].Rows.Count == 1)
                //    {
                // var tablename = ds_form.Tables[0].Rows[0]["dbtable"].ToString();

                try {
                    if (obj.TableName != "")
                    {
                        string strquery = "select count(*) from information_schema.tables where table_name = @table_name";

                        DataSet dstableexist = SQLServerDBConn.RunSelectQuery(strquery, new List<string>() { "@table_name" }, new List<object>() { obj.TableName });

                        var checktbl = Convert.ToInt32(dstableexist.Tables[0].Rows[0][0]);

                        if (checktbl != 0)
                        {

                            string strqueryexist = "SELECT * FROM   INFORMATION_SCHEMA.COLUMNS WHERE  TABLE_NAME = @TABLE_NAME AND(COLUMN_NAME =@COLUMN_NAME  or  COLUMN_NAME = @COLUMN_NAME1)";

                            DataSet dsColumnexist = SQLServerDBConn.RunSelectQuery(strqueryexist, new List<string>() { "@TABLE_NAME", "@COLUMN_NAME", "@COLUMN_NAME1" }, new List<object>() { obj.TableName, obj.Lable, obj.Data });

                            if (dsColumnexist.Tables[0].Rows.Count > 1)
                            {

                                DataSet ds_data = SQLServerDBConn.RunSelectQuery("select * from " + obj.TableName + " ", new List<string>() { }, new List<object>() { });
                                if (ds_data.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < ds_data.Tables[0].Rows.Count; i++)
                                    {
                                        lstModel.Add(new ChartViewModel
                                        {
                                            DimensionOne = ds_data.Tables[0].Rows[i][obj.Lable.ToString()].ToString(),
                                            Quantity = ds_data.Tables[0].Rows[i][obj.Data.ToString()].ToString(),
                                        });

                                    }
                                    msgshow = "succsess";
                                }

                            }
                            else if (dsColumnexist.Tables[0].Rows.Count > 0)
                            {
                                var sdsds = dsColumnexist.Tables[0].Rows[0][3];
                                msgshow = sdsds + " only  this column present in table";

                            }
                            else
                            {
                                msgshow = "Both column is not present this table";
                            }


                        }
                        else
                        {
                            msgshow = "this table is not present in database";
                        }
                    }
                    else
                    {

                    }
                }
                catch(Exception ex)
                {
                    msgshow = ex.Message;
                }
                        

                lstModel.Add(new ChartViewModel
                {
                    DimensionOne = msgshow,
                    Quantity = "0",
                });

                //}

                //}
                return lstModel;
            }

        }

        // PUT: api/ChartApi/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE: api/ApiWithActions/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
