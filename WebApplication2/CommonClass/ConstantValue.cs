using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication2.CommonClass
{
    public static class ConstantValue
    {



        public const string tbl_AppInfo = "AppInfo";

        /// this all table hold form, panel, field, fieldtype details
        public const string tbl_Form = "EvoDico_Form";
        public const string tbl_Panel = "EvoDico_Panel";
        public const string tbl_Field = "EvoDico_Field";
        public const string tbl_DataViewFieldFlags = "DataViewFieldFlags";
        public const string tbl_FieldType = "EvoDico_FieldType";

        ///  Hold user detail and login credentials
        public const string tbl_User = "EVOL_User";

        /// Manage Selection
        public const string tbl_DataViewQuery = "DataViewQuery";
        public const string tbl_DataViewQueryGroup = "DataViewQueryGroup";

        /// Manage Customize Action 
        public const string tbl_DataViewAction = "DataViewAction";
        public const string tbl_DataViewActionType = "DataViewActionType"; /// this table is hold enum value for ActionType
        public const string tbl_DataViewActionParameter = "DataViewActionParameter";
        public const string tbl_DataViewActionParameterType = "DataViewActionParameterType"; /// this table is hold enum value for Action Parameter Type
        public const string tbl_DataViewActionParameterLOVType = "DataViewActionParameterLOVType"; /// this table is hold enum value for Action Parameter LOVType

        public const string tbl_Datasource = "DataSource";

        public const string tbl_NavMenu = "NavMenu";
        public const string tbl_NavMenuItem = "NavMenuItem";


        public const string tbl_Role = "Role";
        public const string tbl_UserRoles = "UserRoles";
        public const string tbl_PermissionSegment = "PermissionSegment";
        public const string tbl_RolePermissions = "RolePermissions";
        public const string tbl_PermissionFlags = "PermissionFlags";


        //// hold Session key Name
        public const string SessionName_userid = "usr_userid";
        public const string SessionFormId = "SessionFormId";
        public const string SessionRoleid = "usr_roleid";
        public const string SessionAppId = "usr_appid";


        public const string tbl_UploadSetting = "UploadSettings";
        public const string tbl_GeneralSetting = "GeneralSettings";
        public const string tbl_EmailSetting = "EmailSettings";
        public const string tbl_SecuritySetting = "SecuritySettings";
        public const string tbl_AuthProvider = "AuthProvider";


    }
}
