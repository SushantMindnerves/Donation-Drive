using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DonationDrive.Models
{
    public class ClsResponse
    {
        public bool IsSuccess { get; set; }
        public string Msg { get; set; }
        public bool IsWarn { get; set; }
        public bool IsInfo { get; set; }
    }
}