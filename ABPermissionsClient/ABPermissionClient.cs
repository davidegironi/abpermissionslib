#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace AB.Permissions
{
    public class ABPermissionsClient
    {
        /// <summary>
        /// private SqlConnection used by the instance
        /// </summary>
        private SqlConnection _sqlConnection = new SqlConnection();

        /// <summary>
        /// private userId initializated by constructor
        /// </summary>
        private readonly int _userId = -1;

        /// <summary>
        /// private applicationId initializated by constructor
        /// </summary>
        private readonly int _applicationId = -1;

        /// <summary>
        /// Get userId for the current PermissionsClient
        /// </summary>
        public int UserId
        {
            get
            {
                return _userId;
            }
        }

        /// <summary>
        /// Get applicationId for the current PermissionsClient
        /// </summary>
        public int ApplicationId
        {
            get
            {
                return _applicationId;
            }
        }

        /// <summary>
        /// Class to collect all permissions
        /// </summary>
        public PermissionsSchema PermissionsCollector { get; private set; }

        /// <summary>
        /// Permission Schema
        /// </summary>
        public class PermissionsSchema
        {
            /// <summary>
            /// PermissionsSchema collection
            /// </summary>
            private List<Permission> permissions = new List<Permission>();

            /// <summary>
            /// Define a Permission by Application, Module and Permission names
            /// </summary>
            public class Permission
            {
                public string ApplicationName { get; private set; }
                public string ModuleName { get; private set; }
                public string PermissionName { get; private set; }
                public string PermissionDescription { get; private set; }

                public Permission(string applicationName, string moduleName, string permissionName, string permissionDescription)
                {
                    ApplicationName = applicationName;
                    ModuleName = moduleName;
                    PermissionName = permissionName;
                    PermissionDescription = permissionDescription;
                }

                public Permission(string applicationName, string moduleName, string permissionName)
                    : this(applicationName, moduleName, permissionName, null)
                { }
            }

            /// <summary>
            /// Add a Permission to PermissionsSchema
            /// </summary>
            /// <param name="permission"></param>
            public void Add(Permission permission)
            {
                if (permissions.Where(r => r.ApplicationName == permission.ApplicationName && r.ModuleName == permission.ModuleName && r.PermissionName == permission.PermissionName).Count() <= 0)
                    permissions.Add(permission);
            }

            /// <summary>
            /// Get the PermissionsSchema with all Permission listed
            /// </summary>
            /// <returns></returns>
            public IList<Permission> Get()
            {
                return permissions.ToList();
            }
        }


        /// <summary>
        /// Build a PermissionsClient
        /// </summary>
        public ABPermissionsClient()
        {
            PermissionsCollector = new PermissionsSchema();
        }
        public ABPermissionsClient(SqlConnection sqlConnection)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection = sqlConnection;
        }
        public ABPermissionsClient(SqlConnection sqlConnection, int userId)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection = sqlConnection;
            _userId = userId;
        }
        public ABPermissionsClient(SqlConnection sqlConnection, int userId, int applicationId)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection = sqlConnection;
            _userId = userId;
            _applicationId = applicationId;
        }
        public ABPermissionsClient(string sqlConnectionString)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
        }
        public ABPermissionsClient(string sqlConnectionString, int userId)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
            _userId = userId;
        }
        public ABPermissionsClient(string sqlConnectionString, int userId, int applicationId)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
            _userId = userId;
            _applicationId = applicationId;
        }
        public ABPermissionsClient(string sqlConnectionString, int userId, string application)
        {
            PermissionsCollector = new PermissionsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
            _userId = userId;
            try
            {
                _applicationId = (int)GetApplicationId(_sqlConnection, application);
            }
            catch { }
        }

        /// <summary>
        /// Check if Permission is valid for the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public static bool CheckPermission(SqlConnection sqlConnection, int userId, int permissionId)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //check deny by all
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT permissionsmembers_id
FROM ugp_permissionsmembers
WHERE
permissions_id = @permissions_id AND
permissionsmembers_allowdeny = 0 AND
users_id IS NULL AND
groups_id IS NULL";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = false;

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                //check deny by single user
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT permissionsmembers_id
FROM ugp_permissionsmembers
WHERE
permissions_id = @permissions_id AND
permissionsmembers_allowdeny = 0 AND
users_id = @users_id AND
groups_id IS NULL";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = false;

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                //check deny by user member of groups
                List<int> groups_idDenyListp = new List<int>();
                List<int> groups_idDenyList = new List<int>();
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT groups_id
FROM ugp_permissionsmembers
WHERE
permissions_id = @permissions_id AND
permissionsmembers_allowdeny = 0 AND
users_id IS NULL AND
groups_id IS NOT NULL";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();

                while (sql_rd1.Read())
                {
                    int groups_id = sql_rd1.GetInt32(0);
                    if (!groups_idDenyListp.Contains(groups_id))
                        groups_idDenyListp.Add(groups_id);
                }
                sql_rd1.Close();

                foreach (int groups_id in groups_idDenyListp)
                {
                    List<int> groups_idMembersL = new List<int>();
                    GetGroupsIdsMembersOf(sqlConnection, groups_id, ref groups_idMembersL, true);

                    if (!groups_idDenyList.Contains(groups_id))
                        groups_idDenyList.Add(groups_id);

                    foreach (int g in groups_idMembersL)
                    {
                        if (!groups_idDenyList.Contains(g))
                            groups_idDenyList.Add(g);
                    }
                }
                foreach (int groups_id in groups_idDenyList)
                {
                    if (IsUserInGroup(sqlConnection, userId, groups_id, false))
                    {
                        ret = false;

                        sql_rd1.Close();

                        sql_rd1.Dispose();
                        sql_cm1.Dispose();

                        return ret;
                    }
                }

                //check allow by all
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT permissionsmembers_id
FROM ugp_permissionsmembers
WHERE
permissions_id = @permissions_id AND
permissionsmembers_allowdeny = 1 AND
users_id IS NULL AND
groups_id IS NULL";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = true;

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                //check allow by single user
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT permissionsmembers_id
FROM ugp_permissionsmembers
WHERE
permissions_id = @permissions_id AND
permissionsmembers_allowdeny = 1 AND
users_id = @users_id AND
groups_id IS NULL";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = true;

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                //check allow by user member of groups
                List<int> groups_idAllowListp = new List<int>();
                List<int> groups_idAllowList = new List<int>();
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT groups_id
FROM ugp_permissionsmembers
WHERE
permissions_id = @permissions_id AND
permissionsmembers_allowdeny = 1 AND
users_id IS NULL AND
groups_id IS NOT NULL";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int groups_id = sql_rd1.GetInt32(0);
                    if (!groups_idAllowListp.Contains(groups_id))
                        groups_idAllowListp.Add(groups_id);
                }
                sql_rd1.Close();

                foreach (int groups_id in groups_idAllowListp)
                {
                    List<int> groups_idMembersL = new List<int>();
                    GetGroupsIdsMembersOf(sqlConnection, groups_id, ref groups_idMembersL, true);

                    if (!groups_idAllowList.Contains(groups_id))
                        groups_idAllowList.Add(groups_id);

                    foreach (int g in groups_idMembersL)
                    {
                        if (!groups_idAllowList.Contains(g))
                            groups_idAllowList.Add(g);
                    }
                }
                foreach (int groups_id in groups_idAllowList)
                {
                    if (IsUserInGroup(sqlConnection, userId, groups_id, false))
                    {
                        ret = true;

                        sql_rd1.Close();

                        sql_rd1.Dispose();
                        sql_cm1.Dispose();

                        return ret;
                    }
                }

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public bool CheckPermission(int userId, int permissionId)
        {
            return CheckPermission(this._sqlConnection, userId, permissionId);
        }
        public bool CheckPermission(int permissionId)
        {
            return CheckPermission(this._sqlConnection, this._userId, permissionId);
        }


        /// <summary>
        /// Check if Permission is valid for the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="moduleId"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public static bool CheckPermission(SqlConnection sqlConnection, int userId, int moduleId, string permission)
        {
            bool ret = false;

            Nullable<int> permissionId = GetPermissionId(sqlConnection, moduleId, permission);
            if (permissionId != null)
                ret = CheckPermission(sqlConnection, userId, (int)permissionId);

            return ret;
        }
        public bool CheckPermission(int userId, int moduleId, string permission)
        {
            return CheckPermission(this._sqlConnection, userId, moduleId, permission);
        }


        /// <summary>
        /// Check if Permission is valid for the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="applicationId"></param>
        /// <param name="module"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public static bool CheckPermission(SqlConnection sqlConnection, int userId, int applicationId, string module, string permission)
        {
            bool ret = false;

            Nullable<int> moduleId = GetModuleId(sqlConnection, applicationId, module);
            if (moduleId != null)
            {
                Nullable<int> permissionId = GetPermissionId(sqlConnection, (int)moduleId, permission);
                if (permissionId != null)
                {
                    ret = CheckPermission(sqlConnection, userId, (int)permissionId);
                }
            }

            return ret;
        }
        public bool CheckPermission(int userId, int applicationId, string module, string permission)
        {
            return CheckPermission(this._sqlConnection, userId, applicationId, module, permission);
        }
        public bool CheckPermission(int applicationId, string module, string permission)
        {
            return CheckPermission(this._sqlConnection, this._userId, applicationId, module, permission);
        }
        public bool CheckPermission(string module, string permission)
        {
            return CheckPermission(this._sqlConnection, this._userId, this._applicationId, module, permission);
        }


        /// <summary>
        /// Check if Permission is valid for the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public static bool CheckPermission(SqlConnection sqlConnection, int userId, string application, string module, string permission)
        {
            bool ret = false;

            Nullable<int> applicationId = GetApplicationId(sqlConnection, application);
            if (applicationId != null)
            {
                Nullable<int> moduleId = GetModuleId(sqlConnection, (int)applicationId, module);
                if (moduleId != null)
                {
                    Nullable<int> permissionId = GetPermissionId(sqlConnection, (int)moduleId, permission);
                    if (permissionId != null)
                    {
                        ret = CheckPermission(sqlConnection, userId, (int)permissionId);
                    }
                }
            }

            return ret;
        }
        public bool CheckPermission(int userId, string application, string module, string permission)
        {
            return CheckPermission(this._sqlConnection, userId, application, module, permission);
        }
        public bool CheckPermission(string application, string module, string permission)
        {
            return CheckPermission(this._sqlConnection, this._userId, application, module, permission);
        }


        /// <summary>
        /// Get all Permissions for the User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static IList<string> GetUserPermissions(SqlConnection sqlConnection, int userId, int moduleId)
        {
            List<string> ret = new List<string>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //check for all permissions
                List<int> permissionsIdList = GetPermissionsId(sqlConnection, moduleId).ToList();

                //check for single permission
                foreach (int permissionId in permissionsIdList)
                {
                    if (CheckPermission(sqlConnection, userId, permissionId))
                    {
                        string permissionName = GetPermissionName(sqlConnection, permissionId);

                        if (!ret.Contains(permissionName))
                            ret.Add(permissionName);
                    }
                }
            }
            catch { }

            return ret;
        }
        public IList<string> GetUserPermissions(int userId, int moduleId)
        {
            return GetUserPermissions(this._sqlConnection, userId, moduleId);
        }
        public IList<string> GetUserPermissions(int moduleId)
        {
            return GetUserPermissions(this._sqlConnection, this._userId, moduleId);
        }


        /// <summary>
        /// Get all Permissions for the User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="applicationId"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static IList<string> GetUserPermissions(SqlConnection sqlConnection, int userId, int applicationId, string module)
        {
            List<string> ret = new List<string>();

            Nullable<int> moduleId = GetModuleId(sqlConnection, applicationId, module);
            if (moduleId != null)
            {
                ret = GetUserPermissions(sqlConnection, userId, (int)moduleId).ToList();
            }

            return ret;
        }
        public IList<string> GetUserPermissions(int userId, int applicationId, string module)
        {
            return GetUserPermissions(this._sqlConnection, userId, applicationId, module);
        }
        public IList<string> GetUserPermissions(int applicationId, string module)
        {
            return GetUserPermissions(this._sqlConnection, this._userId, applicationId, module);
        }
        public IList<string> GetUserPermissions(string module)
        {
            return GetUserPermissions(this._sqlConnection, this._userId, this._applicationId, module);
        }


        /// <summary>
        /// Get all Permissions for the User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static IList<string> GetUserPermissions(SqlConnection sqlConnection, int userId, string application, string module)
        {
            List<string> ret = new List<string>();

            Nullable<int> applicationId = GetApplicationId(sqlConnection, application);
            if (applicationId != null)
            {
                Nullable<int> moduleId = GetModuleId(sqlConnection, (int)applicationId, module);
                if (moduleId != null)
                {
                    ret = GetUserPermissions(sqlConnection, userId, (int)moduleId).ToList();
                }
            }

            return ret;
        }
        public IList<string> GetUserPermissions(int userId, string application, string module)
        {
            return GetUserPermissions(this._sqlConnection, userId, application, module);
        }
        public IList<string> GetUserPermissions(string application, string module)
        {
            return GetUserPermissions(this._sqlConnection, this._userId, application, module);
        }


        /// <summary>
        /// Get an Application name by id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public static string GetApplicationName(SqlConnection sqlConnection, int applicationId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get application name
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT applications_name FROM ugp_applications WHERE applications_id = @applications_id";
                sql_cm1.Parameters.Add("@applications_id", SqlDbType.Int).Value = applicationId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetApplicationName(int applicationId)
        {
            return GetApplicationName(this._sqlConnection, applicationId);
        }


        /// <summary>
        /// Get a Module name by id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static string GetModuleName(SqlConnection sqlConnection, int moduleId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get module name
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT modules_name FROM ugp_modules WHERE modules_id = @modules_id";
                sql_cm1.Parameters.Add("@modules_id", SqlDbType.Int).Value = moduleId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetModuleName(int moduleId)
        {
            return GetModuleName(this._sqlConnection, moduleId);
        }


        /// <summary>
        /// Get a Permission name by Id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="permissionId"></param>
        /// <returns></returns>
        public static string GetPermissionName(SqlConnection sqlConnection, int permissionId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get permission name
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT permissions_name FROM ugp_permissions WHERE permissions_id = @permissions_id";
                sql_cm1.Parameters.Add("@permissions_id", SqlDbType.Int).Value = permissionId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetPermissionName(int permissionId)
        {
            return GetPermissionName(this._sqlConnection, permissionId);
        }


        /// <summary>
        /// Get an Application id by name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="application"></param>
        /// <param name="applicationIdNull"></param>
        /// <returns></returns>
        public static Nullable<int> GetApplicationId(SqlConnection sqlConnection, string application)
        {
            Nullable<int> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get application id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT applications_id FROM ugp_applications WHERE applications_name = @applications_name";
                sql_cm1.Parameters.Add("@applications_name", SqlDbType.VarChar, 128).Value = application;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetInt32(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<int> GetApplicationId(string application)
        {
            return GetApplicationId(this._sqlConnection, application);
        }


        /// <summary>
        /// Get a Module id by name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="applicationId"></param>
        /// <param name="module"></param>
        /// <param name="moduleIdNull"></param>
        /// <returns></returns>
        public static Nullable<int> GetModuleId(SqlConnection sqlConnection, int applicationId, string module)
        {
            Nullable<int> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get module id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT modules_id FROM ugp_modules WHERE applications_id = @applications_id AND modules_name = @modules_name";
                sql_cm1.Parameters.Add("@applications_id", SqlDbType.Int).Value = applicationId;
                sql_cm1.Parameters.Add("@modules_name", SqlDbType.VarChar, 128).Value = module;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetInt32(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<int> GetModuleId(int applicationId, string module)
        {
            return GetModuleId(this._sqlConnection, applicationId, module);
        }


        /// <summary>
        /// Get a Permission id by name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="moduleId"></param>
        /// <param name="permission"></param>
        /// <param name="permissionIdNull"></param>
        /// <returns></returns>
        public static Nullable<int> GetPermissionId(SqlConnection sqlConnection, int moduleId, string permission)
        {
            Nullable<int> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get permission id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT ugp_permissions.permissions_id
FROM ugp_modules INNER JOIN
ugp_permissions ON ugp_modules.modules_id = ugp_permissions.modules_id
WHERE
(ugp_permissions.permissions_name = @permissions_name) AND
(ugp_modules.modules_id = @modules_id)";
                sql_cm1.Parameters.Add("@modules_id", SqlDbType.Int).Value = moduleId;
                sql_cm1.Parameters.Add("@permissions_name", SqlDbType.VarChar, 128).Value = permission;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetInt32(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<int> GetPermissionId(int moduleId, string permission)
        {
            return GetPermissionId(this._sqlConnection, moduleId, permission);
        }


        /// <summary>
        /// Get all Applications
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        public static IList<int> GetApplicationsId(SqlConnection sqlConnection)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get applications_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT applications_id, applications_name FROM ugp_applications ORDER BY applications_name";
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int applications_id = sql_rd1.GetInt32(0);
                    if (!ret.Contains(applications_id))
                        ret.Add(applications_id);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetApplicationsId()
        {
            return GetApplicationsId(this._sqlConnection);
        }


        /// <summary>
        /// Get all Modules for the selected Application
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public static IList<int> GetModulesId(SqlConnection sqlConnection, int applicationId)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get applications_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT modules_id, modules_name FROM ugp_modules WHERE applications_id = @applications_id ORDER BY modules_name";
                sql_cm1.Parameters.Add("@applications_id", SqlDbType.Int).Value = applicationId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int modules_id = sql_rd1.GetInt32(0);
                    if (!ret.Contains(modules_id))
                        ret.Add(modules_id);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetModulesId(int applicationId)
        {
            return GetModulesId(this._sqlConnection, applicationId);
        }


        /// <summary>
        /// Get all groups id of a user
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static IList<int> GetUserGroupsId(SqlConnection sqlConnection, int userId)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //add current groups
                List<int> groupsId = new List<int>();

                //check for user in group
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT groups_id FROM ugp_users2groups WHERE users_id = @users_id";
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int groups_id = sql_rd1.GetInt32(0);
                    if (!groupsId.Contains(groups_id))
                        groupsId.Add(groups_id);
                }

                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();

                //add members groups
                List<int> groupsIdt = new List<int>();
                foreach (int groupIdsub in groupsId)
                {
                    GetGroupsIdsMembersOf(sqlConnection, groupIdsub, ref groupsIdt, true);
                }
                foreach (int groupIdsub in groupsIdt)
                {
                    if (!groupsId.Contains(groupIdsub))
                        groupsId.Add(groupIdsub);
                }

                ret = groupsId;
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetUserGroupsId(int userId)
        {
            return GetUserGroupsId(this._sqlConnection, userId);
        }


        /// <summary>
        /// Get all groups of a user
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="recursiveCheckGroups"></param>
        /// <returns></returns>
        public static IList<string> GetUserGroups(SqlConnection sqlConnection, int userId)
        {
            List<string> ret = new List<string>();

            //get groups id
            List<int> groupIds = GetUserGroupsId(sqlConnection, userId).ToList();
            if (groupIds.Count == 0)
                return ret;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                foreach (int groupId in groupIds)
                {
                    SqlCommand sql_cm1 = null;
                    SqlDataReader sql_rd1 = null;

                    //get permission name
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"SELECT groups_name FROM ugp_groups WHERE groups_id = @groups_id";
                    sql_cm1.Parameters.Add("@groups_id", SqlDbType.Int).Value = groupId;
                    sql_rd1 = sql_cm1.ExecuteReader();
                    if (sql_rd1.Read())
                    {
                        string groups_name = sql_rd1.GetString(0);
                        if (!ret.Contains(groups_name))
                            ret.Add(groups_name);
                    }
                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();
                }

            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<string> GetUserGroups(int userId)
        {
            return GetUserGroups(this._sqlConnection, userId);
        }


        /// <summary>
        /// Get all Permissions for a Module
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static IList<int> GetPermissionsId(SqlConnection sqlConnection, int moduleId)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT permissions_id, permissions_name FROM ugp_permissions WHERE modules_id = @modules_id ORDER BY permissions_name";
                sql_cm1.Parameters.Add("@modules_id", SqlDbType.Int).Value = moduleId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int permissions_id = sql_rd1.GetInt32(0);
                    if (!ret.Contains(permissions_id))
                        ret.Add(permissions_id);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetPermissionsId(int moduleId)
        {
            return GetPermissionsId(this._sqlConnection, moduleId);
        }


        /// <summary>
        /// Get all groups of which the select Group is memberOf
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="groupId"></param>
        /// <param name="groupsId"></param>
        /// <param name="recursiveCheckGroups"></param>
        private static void GetGroupsIdsMembersOf(SqlConnection sqlConnection, int groupId, ref List<int> groupsId, bool recursiveCheckGroups)
        {
            if (!OpenSQLConnection(sqlConnection))
                return;

            try
            {
                //add members groups by recursion calls
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                List<int> groups_id_memberofL = new List<int>();
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT groups_id FROM ugp_groups2groups WHERE groups_id_members = @groups_id";
                sql_cm1.Parameters.Add("@groups_id", SqlDbType.Int).Value = groupId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int groups_id = sql_rd1.GetInt32(0);
                    if (!groupsId.Contains(groups_id))
                    {
                        groupsId.Add(groups_id);
                        groups_id_memberofL.Add(groups_id);
                    }
                }
                sql_rd1.Close();
                foreach (int groups_id_memberof in groups_id_memberofL)
                {
                    GetGroupsIdsMembersOf(sqlConnection, groups_id_memberof, ref groupsId, recursiveCheckGroups);
                }

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }
        }
        private void GetGroupsIdsMembersOf(int groupId, ref List<int> groupsId, bool recursiveCheckGroups)
        {
            GetGroupsIdsMembersOf(this._sqlConnection, groupId, ref groupsId, recursiveCheckGroups);
        }

        /// <summary>
        /// Get all Groups members of the select Group
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="groupId"></param>
        /// <param name="groupsId"></param>
        /// <param name="recursiveCheckGroups"></param>
        private static void GetGroupsIdsMembers(SqlConnection sqlConnection, int groupId, ref List<int> groupsId, bool recursiveCheckGroups)
        {
            if (!OpenSQLConnection(sqlConnection))
                return;

            try
            {
                //add members groups by recursion calls
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                List<int> groups_id_memberofL = new List<int>();
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT groups_id_members FROM ugp_groups2groups WHERE groups_id = @groups_id";
                sql_cm1.Parameters.Add("@groups_id", SqlDbType.Int).Value = groupId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int groups_id = sql_rd1.GetInt32(0);
                    if (!groupsId.Contains(groups_id))
                    {
                        groupsId.Add(groups_id);
                        groups_id_memberofL.Add(groups_id);
                    }
                }
                sql_rd1.Close();
                foreach (int groups_id_memberof in groups_id_memberofL)
                {
                    GetGroupsIdsMembers(sqlConnection, groups_id_memberof, ref groupsId, recursiveCheckGroups);
                }

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }
        }
        private void GetGroupsIdsMembers(int groupId, ref List<int> groupsId, bool recursiveCheckGroups)
        {
            GetGroupsIdsMembers(this._sqlConnection, groupId, ref groupsId, recursiveCheckGroups);
        }

        /// <summary>
        /// Check if a User is member of a Group
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="groupId"></param>
        /// <param name="recursiveCheckGroups"></param>
        /// <returns></returns>
        private static bool IsUserInGroup(SqlConnection sqlConnection, int userId, int groupId, bool recursiveCheckGroups)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //add current groups
                List<int> groupsId = new List<int>();
                groupsId.Add(groupId);

                //add members groups
                if (recursiveCheckGroups)
                {
                    GetGroupsIdsMembers(sqlConnection, groupId, ref groupsId, recursiveCheckGroups);
                }

                //check for user in group
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                foreach (int groupIdsub in groupsId)
                {
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"SELECT users_id FROM ugp_users2groups WHERE users_id = @users_id AND groups_id = @groups_id";
                    sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                    sql_cm1.Parameters.Add("@groups_id", SqlDbType.Int).Value = groupIdsub;
                    sql_rd1 = sql_cm1.ExecuteReader();
                    if (sql_rd1.Read())
                    {
                        ret = true;

                        sql_rd1.Close();

                        sql_rd1.Dispose();
                        sql_cm1.Dispose();

                        break;
                    }
                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();
                }
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        private bool IsUserInGroup(int userId, int groupId, bool recursiveCheckGroups)
        {
            return IsUserInGroup(this._sqlConnection, userId, groupId, recursiveCheckGroups);
        }

        /// <summary>
        /// Open an SqlConnection
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        private static bool OpenSQLConnection(SqlConnection sqlConnection)
        {
            bool ret = false;

            try
            {
                if (sqlConnection != null)
                {
                    if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                        sqlConnection.Open();

                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        return true;
                    }
                }
            }
            catch { }

            return ret;
        }
    }
}
