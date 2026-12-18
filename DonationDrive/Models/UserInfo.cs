using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class UserInfo
    {
        public string EmailId { get; set; }
        public int? RoleId { get; set; }
        public string Name { get; set; }
        public int? DeptId { get; set; }
        public string DomainID { get; set; }
        public string Designation { get; set; }
        public string EmpCode { get; set; }
        public string PanNumber { get; set; }
    }
}