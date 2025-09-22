using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace WebBanMeoOnline.Models.EF
{
    [Table("tb_SystemSetting")]
    public class SystemSetting
    {

        [Key]
        [StringLength(50)]
        public string SettingKey { get; set; }  // Khóa chính

        [StringLength(4000)]
        public string SettingValue { get; set; }

        [StringLength(50)]
        public string SettingDescription { get; set; }
    }
}