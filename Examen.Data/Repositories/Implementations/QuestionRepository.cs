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
    public class QuestionRepository : IQuestionRepository
    {
        private readonly string _connectionString;
        public QuestionRepository(string pConnectionString)
        {
            _connectionString = pConnectionString;
        }

        private const string SqlGetAll = @"
            SELECT competency_id AS CompetencyId,
                   question_text AS QuestionText,
                   generated_at  AS GeneratedAt,
                   model_used    AS ModelUsed
            FROM tDSVCOMPpregunta;";

        private const string SqlUpsert = @"
                MERGE tDSVCOMPpregunta AS target
                USING
                (SELECT @pCompetencyId AS competency_id) AS source
                ON target.competency_id = source.competency_id

                WHEN MATCHED THEN
                    UPDATE SET
                        question_text = @pQuestionText,
                        generated_at = SYSDATETIME(),
                        model_used = @pModelUsed

                WHEN NOT MATCHED THEN
                    INSERT(
                        competency_id,
                        question_text,
                        generated_at,
                        model_used)
                    VALUES(
                        @pCompetencyId,
                        @pQuestionText,
                        SYSDATETIME(),
                        @pModelUsed);";

        private const string SqlUpdateQuestionText = @"
            UPDATE tDSVCOMPpregunta
            SET question_text = @pQuestionText
            WHERE competency_id = @pCompetencyId;";

        public async Task<IEnumerable<QuestionModel>> GetAllAsync(CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<QuestionModel>(
                new CommandDefinition(SqlGetAll, cancellationToken: pCancellationToken));
        }

        public async Task<int> UpdateQuestionTextAsync(int pCompetencyId, string pQuestionText, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(new CommandDefinition(SqlUpdateQuestionText,
                new { pCompetencyId, pQuestionText },
                cancellationToken: pCancellationToken));
        }

        public async Task UpsertAsync(QuestionModel pQuestion, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);

            await connection.ExecuteAsync( new CommandDefinition(SqlUpsert, new
            {
                pCompetencyId = pQuestion.CompetencyId,
                pQuestionText = pQuestion.QuestionText,
                pModelUsed = pQuestion.ModelUsed
            }, cancellationToken: pCancellationToken));
        }
    }
}
