using CognyWorker.Context;
using CognyWorker.DTOs;
using CognyWorker.DTOs.Culture;
using CognyWorker.DTOs.RM;
using CognyWorker.Models;
using CognyWorker.Services;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorker.Repository.Culture
{
    public  class CultureRepository
    {
        DapperContext _context = new(AppSettings.GetValue());
        public async void Postar(UsersRmDTO user)
        {
            UserImporterDTO userImporterDTO = new UserImporterDTO();

            UserImporter userImporter = new UserImporter();

            userImporter.send_invite_mails = true;

            userImporter.data = Mapper(user).ToArray();

            userImporterDTO.user_importer = userImporter;

            var secret = AppSettings.GetValue(AppSettings.QultureSecret);

            HttpClient client = new HttpClient();

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string url = AppSettings.GetValue(AppSettings.BaseUrl)+ "/api_integration/user_importers";

            string token = "Token token=" + secret;

            client.DefaultRequestHeaders.Add("Authorization", token);

            var jsonEnvio = JsonConvert.SerializeObject(userImporterDTO);

            var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

            contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            //##############################################
            HttpResponseMessage resp = await client.PostAsync(url, contentString);
            //##############################################

            if (resp.IsSuccessStatusCode)
            {
                var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                if (jsonRetorno != null && jsonRetorno != "")
                {
                    try
                    {
                        var retQulture = JsonConvert.DeserializeObject<ResponseUserImporterDTO>(jsonRetorno);
                        var query = "insert into ZMDPARAMSOLEXTERNALID " +
                            "(CODCOLIGADA,ORIGEM,IDEXTERNO,INDINTERNO," +
                            "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON," +
                            "ULTIMAATUDALIZACAO,IMPORTADO) " +
                            "values" +
                            $"('{user.codcoligada}','QULTURE','{retQulture.user_importer.id}','{user.chapa}'," +
                            $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}'," +
                            $"'{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','true')";

                        using (var connection = _context.CreateConnection())
                        {
                            var result = connection.Execute(query);

                            connection.Close();
                        }

                        Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, jsonRetorno, "A");

                    }
                    catch (Exception ex)
                    {
                        Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, jsonRetorno + "\n Exception: "+ ex.Message, "E");
                    }
                }
                else
                {
                    Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, $"{jsonRetorno}", "E");
                }
            }
            else
            {
                Helper.InsertLog($"{user.codcoligada}", "QULTURE", jsonEnvio, resp.Content.ReadAsStringAsync().Result, "E");
            }
        }

        private List<DadosUsuario> Mapper(UsersRmDTO usersRm)
        {
            var DadosUsr = new List<DadosUsuario>();

            string[]? tags = { usersRm.tag == null ? "" : usersRm.tag };
            var dados = new DadosUsuario()
            {
                name = usersRm.name,
                active = usersRm.active,
                email = usersRm.email,
                tags = tags,
                supervisor_email = usersRm.supervisor_email,
                supervisor_cpf = usersRm.supervisor_cpf,
                area = usersRm.area,
                location = usersRm.location,
                level = usersRm.level,
                rg = usersRm.rg,
                cpf = usersRm.cpf,
                country = usersRm.country,
                education = usersRm.education,
                department = usersRm.education,
                job_title = usersRm.job_title,
                nickname = usersRm.nickname,
                sex = usersRm.sex,
                gender = usersRm.gender,
                remove_supervisor = usersRm.remove_supervisor,
                termination_reason = usersRm.termination_reason,
                termination_cause = usersRm.termination_cause,
                birth_date = usersRm.birth_date.ToString("yyyy-MM-dd"),
                termination_date = usersRm.termination_date,
                admission_date = usersRm.admission_date.ToString("yyyy-MM-dd"),
                last_career_move_date = usersRm.last_career_move_date.ToString("yyyy-MM-dd"),
            };

            DadosUsr.Add(dados);

            return DadosUsr;
        }

    }
}
