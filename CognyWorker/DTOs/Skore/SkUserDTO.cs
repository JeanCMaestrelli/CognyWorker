using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorker.DTOs.Skore
{
    public class SkUserDTO
    {
        public string? email { get; set; }
        public string? name { get; set; }
        public string? password { get; set; }
        public string? role { get; set; }
        public string? language { get; set; }
        public string? username { get; set; }
        public int[]? team_ids { get; set; }
        public int[]? leader_ids { get; set; }
        public Metadata? metadata { get; set; }
    }
    public class Metadata
    {
        public string? tribo { get; set; }
        public string? chapter { get; set; }
    }
}
