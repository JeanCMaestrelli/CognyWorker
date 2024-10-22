using CognyWorker.DTOs.RM;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CognyWorker.Context;
using CognyWorker.DTOs;
using CognyWorker.Models;

namespace CognyWorker.Repository.RM
{
    public static class RMRepository
    {
        public static ResponseDtoWithData<UsersRmDTO> GetUsersRm()
        {
            var query = Query();
            DapperContext _context = new(AppSettings.GetValue());
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var result = connection.Query<UsersRmDTO>(query);

                    connection.Close();

                    return new ResponseDtoWithData<UsersRmDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<UsersRmDTO>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
        private static string Query()
        {
            var query = @"SELECT top 1 PFUNC.codcoligada,
PFUNC.chapa as chapa, 
PFUNC.NOME as name,
case when pfunc.CODSITUACAO = 'D' then 'false'
else 'true' end as active,
lower(isnull(PFCOMPL.EMAILCORP,PPESSOA.EMAIL)) AS email,
PFUNCAO.NOME as tag,
gestor.EMAILCORP as supervisor_email,
GESTOR.CPF	as	supervisor_cpf,
PSECAO.DESCRICAO as area,
null  as location,
null  as level,
ppessoa.CARTIDENTIDADE as rg,
ppessoa.CPF as cpf,
ppessoa.PAIS as country,
ppessoa.GRAUINSTRUCAO as education,
psecao.DESCRICAO as department,
PFUNCAO.NOME as job_title,
ppessoa.APELIDO as nickname,
case when ppessoa.SEXO = 'M' then 'male'
when ppessoa.SEXO = 'F' then 'female'
end as sex,
null as gender,
'false' as 	remove_supervisor,
null as termination_reason,
null as termination_cause,
ppessoa.DTNASCIMENTO as birth_date,
pfunc.DATADEMISSAO  as termination_date,
pfunc.DATAADMISSAO as admission_date,
SYSDATETIME() as last_career_move_date
FROM PFUNC
INNER JOIN PPESSOA
ON PPESSOA.CODIGO = PFUNC.CODPESSOA
LEFT JOIN PSECAO
ON PSECAO.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PSECAO.CODIGO = PFUNC.CODSECAO
INNER JOIN PFCOMPL
ON PFCOMPL.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFCOMPL.CHAPA = PFUNC.CHAPA
LEFT JOIN PFUNCAO
ON PFUNCAO.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFUNCAO.CODIGO = PFUNC.CODFUNCAO
LEFT JOIN PCODESTCIVIL
ON PCODESTCIVIL.CODINTERNO = PPESSOA.ESTADOCIVIL
LEFT JOIN PCODSEXO
ON PCODSEXO.CODINTERNO = PPESSOA.SEXO
LEFT JOIN PCODNACAO
ON PCODNACAO.CODINTERNO = PPESSOA.NACIONALIDADE
LEFT JOIN PCODINSTRUCAO
ON PCODINSTRUCAO.CODINTERNO = PPESSOA.GRAUINSTRUCAO
OUTER APPLY (SELECT MAX(NOME) NOME
FROM PFDEPEND
WHERE PFDEPEND.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFDEPEND.CHAPA = PFUNC.CHAPA
AND PFDEPEND.GRAUPARENTESCO = '6') PAI
OUTER APPLY (SELECT MAX(NOME) NOME
FROM PFDEPEND
WHERE PFDEPEND.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFDEPEND.CHAPA = PFUNC.CHAPA
AND PFDEPEND.GRAUPARENTESCO = '7') MAE
OUTER APPLY (SELECT SUM(VALOR) AS VALOR
FROM (SELECT SUM(PFFINANC.VALOR) AS VALOR
FROM PFFINANC
INNER JOIN PEVENTO
ON PEVENTO.CODCOLIGADA = PFFINANC.CODCOLIGADA
AND PEVENTO.CODIGO = PFFINANC.CODEVENTO
WHERE PFFINANC.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFFINANC.CHAPA = PFUNC.CHAPA
AND PEVENTO.CODIGOCALCULO = 150
AND PEVENTO.PROVDESCBASE = 'D'
UNION ALL
SELECT SUM(PFFINANC.VALOR) VALOR
FROM PFFINANCCOMPL PFFINANC
INNER JOIN PEVENTO
ON PEVENTO.CODCOLIGADA = PFFINANC.CODCOLIGADA
AND PEVENTO.CODIGO = PFFINANC.CODEVENTO
WHERE PFFINANC.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFFINANC.CHAPA = PFUNC.CHAPA
AND PEVENTO.CODIGOCALCULO = 150
AND PEVENTO.PROVDESCBASE = 'D') X) RESCISAO
OUTER APPLY (SELECT GBANCO.NOME
FROM GBANCO
WHERE GBANCO.NUMBANCO = PFUNC.CODBANCOPAGTO) BANCO

left join (select 'F'+REPLICATE('0', 2 -LEN(convert(varchar ,PFUNC.CODCOLIGADA) ))+RTrim(convert(varchar ,PFUNC.CODCOLIGADA))+convert(varchar ,PFUNC.CHAPA) as id, pfunc.nome,pfcompl.EMAILCORP, ppessoa.CPF from PFUNC
inner join ppessoa on ppessoa.CODIGO = pfunc.CODPESSOA
INNER JOIN PFCOMPL
ON PFCOMPL.CODCOLIGADA = PFUNC.CODCOLIGADA
AND PFCOMPL.CHAPA = PFUNC.CHAPA
union all
select ID,ZMDPRESTADORES.NOMEPESSOA,ZMDPRESTADORES.EMAILCORP,replace(replace(ZMDPRESTADORES.CPF,'.',''),'-','') as cpf from ZMDPRESTADORES) as gestor on gestor.id = PFCOMPL.GESTOR";
            
            return query;
        }
    }
}
