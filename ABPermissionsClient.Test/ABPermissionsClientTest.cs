using AB.ModelMini.UGP;
#if NETFRAMEWORK
using AB.ModelMini.UGP.Model.Entity;
#else
using AB.ModelMini.UGP.Model.Entity.Models;
#endif
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

namespace AB.Permissions.Test
{
    [TestFixture]
    public partial class ABPermissionsClientTest
    {
        ABModelMiniUGP _modelminiUGP;
        ABPermissionsClient permissionsclient;

        public ABPermissionsClientTest()
        {
#if !NETFRAMEWORK
            AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", Path.Combine(TestContext.CurrentContext.TestDirectory, "ABPermissionsClient.Test.dll.config"));
#endif

            _modelminiUGP = new ABModelMiniUGP();
            permissionsclient = new ABPermissionsClient(ConfigurationManager.AppSettings["permissionsConnectionString"]);

            //add users and groups
            try
            {
                _modelminiUGP.Groups.Add(new ugp_groups() { groups_name = "Test_Group1" });
            }
            catch { }
            try
            {
                _modelminiUGP.Groups.Add(new ugp_groups() { groups_name = "Test_Group2" });
            }
            catch { }
            try
            {
                _modelminiUGP.Groups.Add(new ugp_groups() { groups_name = "Test_Group3" });
            }
            catch { }
            try
            {
                _modelminiUGP.Groups.Add(new ugp_groups() { groups_name = "Test_Group4" });
            }
            catch { }

            try
            {
                _modelminiUGP.Users.Add(new ugp_users() { users_username = "Test_User1", users_displayname = "Test User1" });
            }
            catch { }
            try
            {
                _modelminiUGP.Users.Add(new ugp_users() { users_username = "Test_User2", users_displayname = "Test User2" });
            }
            catch { }
            try
            {
                _modelminiUGP.Users.Add(new ugp_users() { users_username = "Test_User3", users_displayname = "Test User3" });
            }
            catch { }

            int groups_id = -1;
            int users_id = -1;
            groups_id = _modelminiUGP.Groups.FirstOrDefault(q => q.groups_name == "Test_Group1").groups_id;
            _modelminiUGP.Groups2Groups.Remove(_modelminiUGP.Groups2Groups.List(r => r.groups_id == groups_id).ToArray());
            groups_id = _modelminiUGP.Groups.FirstOrDefault(q => q.groups_name == "Test_Group2").groups_id;
            _modelminiUGP.Groups2Groups.Remove(_modelminiUGP.Groups2Groups.List(r => r.groups_id == groups_id).ToArray());
            groups_id = _modelminiUGP.Groups.FirstOrDefault(q => q.groups_name == "Test_Group3").groups_id;
            _modelminiUGP.Groups2Groups.Remove(_modelminiUGP.Groups2Groups.List(r => r.groups_id == groups_id).ToArray());
            groups_id = _modelminiUGP.Groups.FirstOrDefault(q => q.groups_name == "Test_Group4").groups_id;
            _modelminiUGP.Groups2Groups.Remove(_modelminiUGP.Groups2Groups.List(r => r.groups_id == groups_id).ToArray());
            users_id = _modelminiUGP.Users.FirstOrDefault(q => q.users_username == "Test_User1").users_id;
            _modelminiUGP.Users2Groups.Remove(_modelminiUGP.Users2Groups.List(r => r.users_id == users_id).ToArray());
            users_id = _modelminiUGP.Users.FirstOrDefault(q => q.users_username == "Test_User2").users_id;
            _modelminiUGP.Users2Groups.Remove(_modelminiUGP.Users2Groups.List(r => r.users_id == users_id).ToArray());
            users_id = _modelminiUGP.Users.FirstOrDefault(q => q.users_username == "Test_User3").users_id;
            _modelminiUGP.Users2Groups.Remove(_modelminiUGP.Users2Groups.List(r => r.users_id == users_id).ToArray());

            try
            {
                _modelminiUGP.Groups2Groups.Add(new ugp_groups2groups()
                {
                    groups_id = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group1").groups_id,
                    groups_id_members = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id
                });
            }
            catch { }
            try
            {
                _modelminiUGP.Groups2Groups.Add(new ugp_groups2groups()
                {
                    groups_id = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id,
                    groups_id_members = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group3").groups_id
                });
            }
            catch { }

            try
            {
                _modelminiUGP.Users2Groups.Add(new ugp_users2groups()
                {
                    users_id = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User2").users_id,
                    groups_id = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id
                });
            }
            catch { }

            //remove permissions
            _modelminiUGP.Permissions.Remove(_modelminiUGP.Permissions.List(r => r.permissions_name == "Test_A1M2Perm2").ToArray());
            _modelminiUGP.Permissions.Remove(_modelminiUGP.Permissions.List(r => r.permissions_name == "Test_A1M2Perm1").ToArray());
            _modelminiUGP.Modules.Remove(_modelminiUGP.Modules.List(r => r.modules_name == "Test_A1Module2").ToArray());
            _modelminiUGP.Permissions.Remove(_modelminiUGP.Permissions.List(r => r.permissions_name == "Test_A1M1Perm3").ToArray());
            _modelminiUGP.Permissions.Remove(_modelminiUGP.Permissions.List(r => r.permissions_name == "Test_A1M1Perm2").ToArray());
            _modelminiUGP.Permissions.Remove(_modelminiUGP.Permissions.List(r => r.permissions_name == "Test_A1M1Perm1").ToArray());
            _modelminiUGP.Modules.Remove(_modelminiUGP.Modules.List(r => r.modules_name == "Test_A1Module1").ToArray());
            _modelminiUGP.Applications.Remove(_modelminiUGP.Applications.List(r => r.applications_name == "Test_App1").ToArray());

            //add permissions
            int applications_id = -1;
            int modules_id = -1;
            _modelminiUGP.Applications.Add(new ugp_applications()
            {
                applications_name = "Test_App1"
            });
            applications_id = _modelminiUGP.Applications.FirstOrDefault(r => r.applications_name == "Test_App1").applications_id;
            _modelminiUGP.Modules.Add(new ugp_modules()
            {
                applications_id = applications_id,
                modules_name = "Test_A1Module1"
            });
            modules_id = _modelminiUGP.Modules.FirstOrDefault(r => r.applications_id == applications_id && r.modules_name == "Test_A1Module1").modules_id;
            _modelminiUGP.Permissions.Add(new ugp_permissions()
            {
                modules_id = modules_id,
                permissions_name = "Test_A1M1Perm1"
            });
            _modelminiUGP.Permissions.Add(new ugp_permissions()
            {
                modules_id = modules_id,
                permissions_name = "Test_A1M1Perm2"
            });
            _modelminiUGP.Permissions.Add(new ugp_permissions()
            {
                modules_id = modules_id,
                permissions_name = "Test_A1M1Perm3"
            });
            _modelminiUGP.Modules.Add(new ugp_modules()
            {
                applications_id = applications_id,
                modules_name = "Test_A1Module2"
            });
            modules_id = _modelminiUGP.Modules.FirstOrDefault(r => r.applications_id == applications_id && r.modules_name == "Test_A1Module2").modules_id;
            _modelminiUGP.Permissions.Add(new ugp_permissions()
            {
                modules_id = modules_id,
                permissions_name = "Test_A1M2Perm1"
            });
            _modelminiUGP.Permissions.Add(new ugp_permissions()
            {
                modules_id = modules_id,
                permissions_name = "Test_A1M2Perm2"
            });
        }

        [Test]
        public void GetApplicationsId1()
        {
            Assert.That(permissionsclient.GetApplicationsId().Count, Is.GreaterThan(0));
        }

        [Test]
        public void GetModulesId1()
        {
            int applicationId = (int)permissionsclient.GetApplicationId("Test_App1");
            Assert.That(permissionsclient.GetModulesId(applicationId).Count, Is.EqualTo(2));
        }

        [Test]
        public void GetPermissionsId1()
        {
            int applicationId = (int)permissionsclient.GetApplicationId("Test_App1");
            int moduleId = (int)permissionsclient.GetModuleId(applicationId, "Test_A1Module1");
            Assert.That(permissionsclient.GetPermissionsId(moduleId).Count, Is.EqualTo(3));
        }

        [Test]
        public void GetApplicationId1()
        {
            Assert.That(permissionsclient.GetApplicationId("Test_App1"), Is.Not.EqualTo(null));
        }

        [Test]
        public void GetModuleId1()
        {
            int applicationId = (int)permissionsclient.GetApplicationId("Test_App1");
            Assert.That(permissionsclient.GetModuleId(applicationId, "Test_A1Module1"), Is.Not.EqualTo(null));
        }

        [Test]
        public void GetPermissionId1()
        {
            int applicationId = (int)permissionsclient.GetApplicationId("Test_App1");
            int moduleId = (int)permissionsclient.GetModuleId(applicationId, "Test_A1Module1");
            Assert.That(permissionsclient.GetPermissionId(moduleId, "Test_A1M1Perm1"), Is.Not.EqualTo(null));
        }

        [Test]
        public void GetApplicationName1()
        {
            Assert.That(permissionsclient.GetApplicationName((int)permissionsclient.GetApplicationId("Test_App1")), Is.EqualTo("Test_App1"));
        }

        [Test]
        public void GetModuleName1()
        {
            int applicationId = (int)permissionsclient.GetApplicationId("Test_App1");
            Assert.That(permissionsclient.GetModuleName((int)permissionsclient.GetModuleId(applicationId, "Test_A1Module1")), Is.EqualTo("Test_A1Module1"));
        }

        [Test]
        public void GetPermissionName1()
        {
            int applicationId = (int)permissionsclient.GetApplicationId("Test_App1");
            int moduleId = (int)permissionsclient.GetModuleId(applicationId, "Test_A1Module1");
            Assert.That(permissionsclient.GetPermissionName((int)permissionsclient.GetPermissionId(moduleId, "Test_A1M1Perm1")), Is.EqualTo("Test_A1M1Perm1"));
        }

        [Test]
        public void CheckPermission1()
        {
            int permissions_id = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm1").permissions_id;
            int users_id1 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User1").users_id;

            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id).ToArray());

            ugp_permissionsmembers permissionsmembers1 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = users_id1,
                groups_id = null,
                permissionsmembers_allowdeny = 1
            };
            ugp_permissionsmembers permissionsmembers2 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = null,
                groups_id = null,
                permissionsmembers_allowdeny = 0
            };

            _modelminiUGP.PermissionsMembers.Add(permissionsmembers1);
            Assert.That(permissionsclient.CheckPermission(users_id1, permissions_id), Is.EqualTo(true));

            _modelminiUGP.PermissionsMembers.Add(permissionsmembers2);
            Assert.That(permissionsclient.CheckPermission(users_id1, permissions_id), Is.EqualTo(false));

            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers2);
        }

        [Test]
        public void CheckPermission2()
        {
            int permissions_id = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm1").permissions_id;
            int users_id1 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User1").users_id;
            int users_id2 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User2").users_id;
            int groups_id1 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group1").groups_id;
            int groups_id2 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id;
            int groups_id3 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group3").groups_id;
            int groups_id4 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group4").groups_id;

            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id).ToArray());

            ugp_permissionsmembers permissionsmembers1 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = users_id1,
                groups_id = null,
                permissionsmembers_allowdeny = 1
            };
            ugp_permissionsmembers permissionsmembers2 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = null,
                groups_id = groups_id1,
                permissionsmembers_allowdeny = 1
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers2);
            Assert.That(permissionsclient.CheckPermission(users_id2, permissions_id), Is.EqualTo(false));

            ugp_permissionsmembers permissionsmembers3 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = null,
                groups_id = groups_id4,
                permissionsmembers_allowdeny = 1
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers3);
            Assert.That(permissionsclient.CheckPermission(users_id2, permissions_id), Is.EqualTo(false));

            ugp_permissionsmembers permissionsmembers4 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = null,
                groups_id = groups_id3,
                permissionsmembers_allowdeny = 1
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers4);
            Assert.That(permissionsclient.CheckPermission(users_id2, permissions_id), Is.EqualTo(true));

            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers2);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers3);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers4);
        }

        [Test]
        public void CheckPermission3()
        {
            int permissions_id = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm1").permissions_id;
            int users_id1 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User1").users_id;
            int users_id2 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User2").users_id;
            int groups_id2 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id;
            int groups_id3 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group3").groups_id;
            int groups_id4 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group4").groups_id;

            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id).ToArray());

            ugp_permissionsmembers permissionsmembers1 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = users_id2,
                groups_id = null,
                permissionsmembers_allowdeny = 1
            };
            ugp_permissionsmembers permissionsmembers2 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = null,
                groups_id = groups_id4,
                permissionsmembers_allowdeny = 1
            };
            ugp_permissionsmembers permissionsmembers3 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id,
                users_id = null,
                groups_id = groups_id2,
                permissionsmembers_allowdeny = 0
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers2);
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers3);
            Assert.That(permissionsclient.CheckPermission(users_id1, permissions_id), Is.EqualTo(false));

            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers2);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers3);
        }

        [Test]
        public void GetUserPermissions1()
        {
            int modules_id1 = _modelminiUGP.Modules.FirstOrDefault(r => r.modules_name == "Test_A1Module1").modules_id;
            int modules_id2 = _modelminiUGP.Modules.FirstOrDefault(r => r.modules_name == "Test_A1Module2").modules_id;
            int permissions_id1 = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm1").permissions_id;
            int permissions_id2 = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm2").permissions_id;
            int users_id1 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User1").users_id;
            int users_id2 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User2").users_id;
            int groups_id2 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id;
            int groups_id3 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group3").groups_id;

            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id1).ToArray());
            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id2).ToArray());

            ugp_permissionsmembers permissionsmembers1 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id1,
                users_id = users_id1,
                groups_id = null,
                permissionsmembers_allowdeny = 1
            };
            ugp_permissionsmembers permissionsmembers2 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id1,
                users_id = null,
                groups_id = null,
                permissionsmembers_allowdeny = 0
            };
            ugp_permissionsmembers permissionsmembers3 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id2,
                users_id = null,
                groups_id = groups_id2,
                permissionsmembers_allowdeny = 1
            };

            _modelminiUGP.PermissionsMembers.Add(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers2);
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers3);

            Assert.That(permissionsclient.GetUserPermissions(users_id1, modules_id1).Contains("Test_A1M1Perm1"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserPermissions(users_id1, modules_id2).Contains("Test_A1M1Perm2"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserPermissions(users_id2, modules_id1).Contains("Test_A1M1Perm2"), Is.EqualTo(true));
            Assert.That(permissionsclient.GetUserPermissions(users_id2, modules_id2).Contains("Test_A1M1Perm2"), Is.EqualTo(false));

            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers2);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers3);
        }

        [Test]
        public void GetUserPermissions2()
        {
            int modules_id1 = _modelminiUGP.Modules.FirstOrDefault(r => r.modules_name == "Test_A1Module1").modules_id;
            int permissions_id1 = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm1").permissions_id;
            int permissions_id2 = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm2").permissions_id;
            int permissions_id3 = _modelminiUGP.Permissions.FirstOrDefault(r => r.permissions_name == "Test_A1M1Perm3").permissions_id;
            int users_id2 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User2").users_id;
            int groups_id1 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group1").groups_id;
            int groups_id3 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group3").groups_id;
            int groups_id2 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id;

            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id1).ToArray());
            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id2).ToArray());
            _modelminiUGP.PermissionsMembers.Remove(_modelminiUGP.PermissionsMembers.List(r => r.permissions_id == permissions_id3).ToArray());

            ugp_permissionsmembers permissionsmembers1 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id1,
                users_id = null,
                groups_id = groups_id2,
                permissionsmembers_allowdeny = 1
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers1);
            ugp_permissionsmembers permissionsmembers2 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id2,
                users_id = null,
                groups_id = groups_id1,
                permissionsmembers_allowdeny = 1
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers2);
            ugp_permissionsmembers permissionsmembers3 = new ugp_permissionsmembers()
            {
                permissions_id = permissions_id3,
                users_id = null,
                groups_id = groups_id3,
                permissionsmembers_allowdeny = 1
            };
            _modelminiUGP.PermissionsMembers.Add(permissionsmembers3);

            Assert.That(permissionsclient.GetUserPermissions(users_id2, modules_id1).Contains("Test_A1M1Perm1"), Is.EqualTo(true));
            Assert.That(permissionsclient.GetUserPermissions(users_id2, modules_id1).Contains("Test_A1M1Perm2"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserPermissions(users_id2, modules_id1).Contains("Test_A1M1Perm3"), Is.EqualTo(true));

            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers1);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers2);
            _modelminiUGP.PermissionsMembers.Remove(permissionsmembers3);
        }

        [Test]
        public void GetUserGroups1()
        {
            int users_id1 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User1").users_id;
            int users_id2 = _modelminiUGP.Users.FirstOrDefault(r => r.users_username == "Test_User2").users_id;
            int groups_id1 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group1").groups_id;
            int groups_id2 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group2").groups_id;
            int groups_id3 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group3").groups_id;
            int groups_id4 = _modelminiUGP.Groups.FirstOrDefault(r => r.groups_name == "Test_Group4").groups_id;

            Assert.That(permissionsclient.GetUserGroupsId(users_id1).Contains(groups_id1), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroupsId(users_id1).Contains(groups_id2), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroupsId(users_id1).Contains(groups_id3), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroupsId(users_id1).Contains(groups_id4), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroupsId(users_id2).Contains(groups_id1), Is.EqualTo(true));
            Assert.That(permissionsclient.GetUserGroupsId(users_id2).Contains(groups_id2), Is.EqualTo(true));
            Assert.That(permissionsclient.GetUserGroupsId(users_id2).Contains(groups_id3), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroupsId(users_id2).Contains(groups_id4), Is.EqualTo(false));

            Assert.That(permissionsclient.GetUserGroups(users_id1).Contains("Test_Group1"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroups(users_id1).Contains("Test_Group2"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroups(users_id1).Contains("Test_Group3"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroups(users_id1).Contains("Test_Group4"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroups(users_id2).Contains("Test_Group1"), Is.EqualTo(true));
            Assert.That(permissionsclient.GetUserGroups(users_id2).Contains("Test_Group2"), Is.EqualTo(true));
            Assert.That(permissionsclient.GetUserGroups(users_id2).Contains("Test_Group3"), Is.EqualTo(false));
            Assert.That(permissionsclient.GetUserGroups(users_id2).Contains("Test_Group4"), Is.EqualTo(false));
        }

        [Test]
        public void PermissionsSchemaTest()
        {
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission1"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission1"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission2"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module1", "Permission3"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module2", "Permission1"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App1", "Module2", "Permission2"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App2", "Module1", "Permission1"));
            permissionsclient.PermissionsCollector.Add(new ABPermissionsClient.PermissionsSchema.Permission("App2", "Module1", "Permission2"));

            List<ABPermissionsClient.PermissionsSchema.Permission> permissions = permissionsclient.PermissionsCollector.Get().ToList();

            Assert.That(permissions.Count, Is.EqualTo(7));

            Console.WriteLine();
            foreach (var groupApplication in permissions.GroupBy(p => p.ApplicationName))
            {
                string applicationName = groupApplication.Key;
                Console.WriteLine(applicationName);
                foreach (var groupModule in groupApplication.GroupBy(p => p.ModuleName))
                {
                    string moduleName = groupModule.Key;
                    Console.WriteLine("  " + moduleName);
                    foreach (var permission in groupModule)
                    {
                        string permissionName = permission.PermissionName;
                        Console.WriteLine("  " + "  " + permissionName);
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
