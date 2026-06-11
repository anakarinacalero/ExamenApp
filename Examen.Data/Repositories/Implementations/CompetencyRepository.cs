using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Examen.Data.Repositories.Implementations
{
    public class CompetencyRepository: ICompetencyRepository
    {
        private readonly string _connectionString;

        public CompetencyRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        private const string SqlGetAll = @"
        SELECT
            c.competency_id    AS CompetencyId,
            c.job_position     AS JobPosition,
            c.category         AS Category,
            c.subcategory      AS Subcategory,
            c.skill            AS Skill,
            c.competency_level AS CompetencyLevel,
            c.skill_comment    AS SkillComment,
            q.question_text    AS QuestionText,
            q.generated_at     AS GeneratedAt
        FROM tDSVCOMPmatrizCompetencias c
        LEFT JOIN tDSVCOMPpregunta q ON q.competency_id = c.competency_id;";

        private const string SqlGetByIds = @"
        SELECT
            competency_id AS CompetencyId,
            job_position AS JobPosition,
            category AS Category,
            subcategory AS Subcategory,
            skill AS Skill,
            competency_level AS CompetencyLevel,
            skill_comment AS SkillComment
        FROM tDSVCOMPmatrizCompetencias
        WHERE competency_id IN @pCompetencyIds;";

        public async Task<IEnumerable<CompetencyModel>> GetAllCompetenciesAsync(CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<CompetencyModel>(new CommandDefinition(
                SqlGetAll, cancellationToken: pCancellationToken));
        }

        public async Task<IEnumerable<CompetencyModel>> GetCompetenciesByIds(IEnumerable<int> pCompetencyIds, CancellationToken pCancellationToken)
        {
           using var connection = new SqlConnection(_connectionString);
           return await connection.QueryAsync<CompetencyModel>(new CommandDefinition(
               SqlGetByIds, new { pCompetencyIds }, cancellationToken: pCancellationToken));
        }
    }
}
