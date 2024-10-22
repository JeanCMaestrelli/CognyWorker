using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorker.DTOs.Skore
{
    public class SkUserUpdateDTO
    {
        public string? email { get; set; }
        public string? name { get; set; }
        public string? role { get; set; }
        public string? password { get; set; }
        public string? username { get; set; }
        public int[]? team_ids { get; set; }
        public bool active { get; set; }
        public string[]? leaders { get; set; }
    }

}
