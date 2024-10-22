using CognyWorker.Context;
using CognyWorker.DTOs;
using CognyWorker.DTOs.RM;
using CognyWorker.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorker.Services
{
    public static class Helper
    {
        static string? query;
        static int ID = 0;
        static string hoje = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day +
                    " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
        public static void InsertLog(string CODCOLIGADA, string ORIGEM, string JSONENVIO, string JSONRETORNO, string STATUS)
        {
            try
            {
                query = "select Max(id) as id from ZMDPARAMLIDESLOG";
                DapperContext _context = new(AppSettings.GetValue());
                var connection = _context.CreateConnection();
                var result = connection.Query<LogDTO>(query);

                ID = result.FirstOrDefault().ID;
                ID += 1;

                string RECCREATEDBY = "INTEGRASOLIDES";
                string RECCREATEDON = hoje;
                string RECMODIFIEDBY = "INTEGRASOLIDES";
                string RECMODIFIEDON = hoje;

                query = "insert into ZMDPARAMLIDESLOG (" +
                    "CODCOLIGADA,ID,ORIGEM,JSONENVIO,JSONRETORNO,STATUS,RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON)" +
                    " values ('" + CODCOLIGADA + "','" + ID + "','" + ORIGEM + "','" + JSONENVIO + "','" + JSONRETORNO + "'," +
                    "'" + STATUS + "','" + RECCREATEDBY + "','" + RECCREATEDON + "','" + RECMODIFIEDBY + "','" + RECMODIFIEDON + "')";

                var execute = connection.Execute(query);

                connection.Close();

            }
            catch (Exception ex)
            {
                string quebra = "##############################################################";
                string arquivo = Path.GetFullPath("./Logs/") + "InsertLog.txt";
                if (!File.Exists(arquivo))
                    File.Create(arquivo).Dispose();
                File.AppendAllText(@arquivo, "\n" + query + "\n\n" + ex.Message.ToString() + "\n" + quebra + "\n");
            }
        }

        public static bool ConsultarUsuarioImportado(UsersRmDTO usuario,string Origem)
        {
            DapperContext _context = new(AppSettings.GetValue());
            try
            {
                
                var query = $"select * from ZMDPARAMSOLEXTERNALID " +
                    $"where " +
                    $"codcoligada = '{usuario.codcoligada}' and " +
                    $"origem = '{Origem}' and " +
                    $"indinterno = '{usuario.chapa}'";

                using (var connection = _context.CreateConnection())
                {
                    var result = connection.Query<UsersRmDTO>(query);
                    connection.Close();

                    if (result != null)
                    {
                        if (result.Count() > 0)
                        {
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                string quebra = "##############################################################";
                string arquivo = Path.GetFullPath("./Logs/") + "InsertLog.txt";
                if (!File.Exists(arquivo))
                    File.Create(arquivo).Dispose();
                File.AppendAllText(@arquivo, "\n" + query + "\n\n" + ex.Message.ToString() + "\n" + quebra + "\n");
            }

            return false;
        }
    }

    
}
