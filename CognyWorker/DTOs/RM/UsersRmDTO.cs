using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorker.DTOs.RM
{
    public class UsersRmDTO
    {
        public string? codcoligada { get; set; }
        public string? chapa { get; set; }
        public string? name { get; set; }
        public bool active { get; set; }
        public string? email { get; set; }
        public string? tag { get; set; }
        public string? supervisor_email { get; set; }
        public string? supervisor_cpf { get; set; }
        public string? area { get; set; }
        public string? location { get; set; }
        public string? level { get; set; }
        public string? rg { get; set; }
        public string? cpf { get; set; }
        public string? country { get; set; }
        public string? education { get; set; }
        public string? department { get; set; }
        public string? job_title { get; set; }
        public string? nickname { get; set; }
        public string? sex { get; set; }
        public string? gender { get; set; }
        public bool remove_supervisor { get; set; }
        public string? termination_reason { get; set; }
        public string? termination_cause { get; set; }
        public DateTime birth_date { get; set; }
        public DateTime? termination_date { get; set; }
        public DateTime admission_date { get; set; }
        public DateTime last_career_move_date { get; set; }

    }
}
