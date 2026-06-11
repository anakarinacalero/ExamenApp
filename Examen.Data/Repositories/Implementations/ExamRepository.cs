using Dapper;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Examen.Models.Responses;
using Examene.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Examen.Data.Repositories.Implementations
{
    public class ExamRepository : IExamRepository
    {
        private readonly string _connectionString;

        private const string SqlGetRandomQuestions = @"
        SELECT TOP (@pCantidad)
            p.competency_id    AS CompetencyId,
            p.question_text    AS QuestionText,
            m.skill            AS Skill,
            m.competency_level AS CompetencyLevel
        FROM tDSVCOMPpregunta p
        INNER JOIN tDSVCOMPmatrizCompetencias m ON m.competency_id = p.competency_id
        ORDER BY NEWID();";

        private const string SqlGetCount = @"
        SELECT COUNT(1)
        FROM tDSVCOMPpregunta;";

        private const string SqlCreateSession = @"
        INSERT INTO tDSVEXAMsesionE (user_id)
        OUTPUT INSERTED.sesion_id
        VALUES (@pUserId);";

        private const string SqlSaveSessionQuestion = @"
        INSERT INTO tDSVEXAMsesionPreguntaD (sesion_id, competency_id)
        VALUES (@pSessionId, @pCompetencyId);";

        private const string SqlGetSession = @"
        SELECT sesion_id    AS SessionId,
               user_id      AS UserId,
               started_at   AS StartedAt,
               completed_at AS CompletedAt
        FROM tDSVEXAMsesionE
        WHERE sesion_id = @pSessionId;";

        private const string SqlGetAnsweredCompetencyIds = @"
        SELECT competency_id
        FROM tDSVEXAMrespuestaD
        WHERE sesion_id = @pSessionId;";

        private const string SqlGetLatestPendingSessionId = @"
        SELECT TOP 1 sesion_id
        FROM tDSVEXAMsesionE
        WHERE user_id = @pUserId AND completed_at IS NULL
        ORDER BY started_at DESC;";

        private const string SqlGetSessionQuestions = @"
        SELECT sp.competency_id    AS CompetencyId,
               p.question_text     AS QuestionText,
               m.skill             AS Skill,
               m.competency_level  AS CompetencyLevel
        FROM tDSVEXAMsesionPreguntaD sp
        INNER JOIN tDSVCOMPpregunta p ON p.competency_id = sp.competency_id
        INNER JOIN tDSVCOMPmatrizCompetencias m ON m.competency_id = p.competency_id
        WHERE sp.sesion_id = @pSessionId;";

        private const string SqlGetSessionCompetencyIds = @"
        SELECT competency_id
        FROM tDSVEXAMsesionPreguntaD
        WHERE sesion_id = @pSessionId;";

        public ExamRepository(string pConnectionString)
        {
            _connectionString = pConnectionString;
        }

        public async Task<int> GetNumberOfQuestions(CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(SqlGetCount, cancellationToken: pCancellationToken));
        }

        public async Task<IEnumerable<QuestionForExamResult>> GetRandomQuestionsAsync(int pCantidad, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<QuestionForExamResult>(
                new CommandDefinition(SqlGetRandomQuestions, new { pCantidad }, cancellationToken: pCancellationToken));
        }

        public async Task<int> CreateSessionAsync(int pUserId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(SqlCreateSession, new { pUserId }, cancellationToken: pCancellationToken));
        }

        public async Task SaveSessionQuestionsAsync(int pSessionId, IEnumerable<int> pCompetencyIds, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(pCancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(pCancellationToken);

            try
            {
                foreach (var competencyId in pCompetencyIds)
                {
                    await connection.ExecuteAsync(
                        new CommandDefinition(SqlSaveSessionQuestion,
                            new { pSessionId, pCompetencyId = competencyId },
                            transaction: transaction,
                            cancellationToken: pCancellationToken));
                }

                await transaction.CommitAsync(pCancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(pCancellationToken);
                throw;
            }
        }

        public async Task<ExamSessionModel?> GetSessionAsync(int pSessionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<ExamSessionModel>(
                new CommandDefinition(SqlGetSession, new { pSessionId }, cancellationToken: pCancellationToken));
        }

        public async Task<IEnumerable<int>> GetSessionCompetencyIdsAsync(int pSessionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<int>(
                new CommandDefinition(SqlGetSessionCompetencyIds, new { pSessionId }, cancellationToken: pCancellationToken));
        }

        public async Task<IEnumerable<int>> GetAnsweredCompetencyIdsAsync(int pSessionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<int>(
                new CommandDefinition(SqlGetAnsweredCompetencyIds, new { pSessionId }, cancellationToken: pCancellationToken));
        }

        public async Task<int?> GetLatestPendingSessionIdAsync(int pUserId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<int?>(
                new CommandDefinition(SqlGetLatestPendingSessionId, new { pUserId }, cancellationToken: pCancellationToken));
        }

        public async Task<IEnumerable<QuestionForExamResult>> GetSessionQuestionsAsync(int pSessionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<QuestionForExamResult>(
                new CommandDefinition(SqlGetSessionQuestions, new { pSessionId }, cancellationToken: pCancellationToken));
        }
    }
}
