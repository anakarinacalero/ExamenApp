using Dapper;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Examen.Models.Responses;
using Microsoft.Data.SqlClient;

namespace Examen.Data.Repositories.Implementations
{
    public class ResultRepository: IResultRepository 
    {
        private readonly string _connectionString;
        private const string SqlSave = @"
        INSERT INTO tDSVEXAMresultadoSesion
            (sesion_id, user_id, total_score, global_level, passed, total_duration_seconds, skill_comment)
        VALUES
            (@pSesionId, @pUserId, @pTotalScore, @pGlobalLevel, @pPassed, @pTotalDurationSeconds, @pSkillComment);";

        private const string SqlSaveAnswer = @"
        INSERT INTO tDSVEXAMrespuestaD
            (sesion_id, competency_id, answer_text, score, expertise_level, comments)
        VALUES
            (@pSessionId, @pCompetencyId, @pAnswerText, @pScore, @pLevel, @pComments);";

        private const string SqlGetBySesion = @"
        SELECT resultado_id           AS ResultadoId,
               sesion_id              AS SesionId,
               user_id                AS UserId,
               total_score            AS TotalScore,
               global_level           AS GlobalLevel,
               passed                 AS Passed,
               total_duration_seconds AS TotalDurationSeconds,
               skill_comment          AS SkillComment
        FROM tDSVEXAMresultadoSesion
        WHERE sesion_id = @pSesionId;";

        private const string SqlGetWeightedAverage = @"
        SELECT CAST(SUM(r.score * m.weight) / SUM(m.weight) AS DECIMAL(4,2))
        FROM tDSVEXAMrespuestaD r
        INNER JOIN tDSVCOMPmatrizCompetencias m ON m.competency_id = r.competency_id
        WHERE r.sesion_id = @pSesionId;";

        private const string SqlCompleteSession = @"
        UPDATE tDSVEXAMsesionE
        SET completed_at = SYSDATETIME()
        WHERE sesion_id = @pSessionId;";

        private const string SqlGetQuestion = @"
        SELECT
            p.competency_id    AS CompetencyId,
            p.question_text    AS QuestionText,
            m.skill            AS Skill,
            m.competency_level AS CompetencyLevel
        FROM tDSVCOMPpregunta p
        INNER JOIN tDSVCOMPmatrizCompetencias m ON m.competency_id = p.competency_id
        WHERE p.competency_id = @pCompetencyId;";

        private const string SqlGetByUser = @"
        SELECT sesion_id              AS SesionId,
               user_id                AS UserId,
               total_score            AS TotalScore,
               global_level           AS GlobalLevel,
               passed                 AS Passed,
               total_duration_seconds AS TotalDurationSeconds,
               skill_comment          AS SkillComment
        FROM tDSVEXAMresultadoSesion
        WHERE user_id = @pUserId
        ORDER BY sesion_id DESC;";

        private const string SqlGetAllUserExamSummaries = @"
        SELECT
            usr.user_id                   AS UserId,
            usr.first_name                AS FirstName,
            usr.last_name                 AS LastName,
            sesion.sesion_id              AS SesionId,
            sesion.started_at             AS StartedAt,
            sesion.completed_at           AS CompletedAt,
            result.total_score            AS TotalScore,
            result.global_level           AS GlobalLevel,
            result.passed                 AS Passed,
            result.total_duration_seconds AS TotalDurationSeconds
        FROM tDSVUSRusuarioE AS usr
        LEFT JOIN tDSVEXAMsesionE AS sesion ON sesion.user_id = usr.user_id
        LEFT JOIN tDSVEXAMresultadoSesion AS result ON result.sesion_id = sesion.sesion_id
        ORDER BY usr.last_name, usr.first_name, sesion.started_at DESC;";

        public ResultRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<SesionResultadoModel?> GetBySesionAsync(int pSesionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<SesionResultadoModel>(
                new CommandDefinition(SqlGetBySesion, new { pSesionId }, cancellationToken: pCancellationToken));
        }
        public async Task<decimal> GetWeightedAverageAsync(int pSesionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<decimal>(
                new CommandDefinition(SqlGetWeightedAverage, new { pSesionId }, cancellationToken: pCancellationToken));
        }


        public async Task CompleteSessionAsync(int pSessionId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                new CommandDefinition(SqlCompleteSession, new { pSessionId }, cancellationToken: pCancellationToken));

        }


        public async Task<QuestionForExamResult?> GetQuestionAsync(int pCompetencyId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<QuestionForExamResult>(
                new CommandDefinition(SqlGetQuestion, new { pCompetencyId }, cancellationToken: pCancellationToken));

        }



        public async Task SaveAnswersBatchAsync(IEnumerable<ScoredAnswerRecord> pAnswers, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(pCancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(pCancellationToken);

            try
            {
                foreach (var answer in pAnswers)
                {
                    await connection.ExecuteAsync(
                        new CommandDefinition(
                            SqlSaveAnswer,
                            new
                            {
                                pSessionId = answer.SessionId,
                                pCompetencyId = answer.CompetencyId,
                                pAnswerText = answer.AnswerText,
                                pScore = answer.Score,
                                pLevel = answer.ExpertiseLevel,
                                pComments = answer.Comments
                            },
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

        public async Task<IEnumerable<UserExamSummaryResult>> GetAllUserExamSummariesAsync(CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<UserExamSummaryResult>(
                new CommandDefinition(SqlGetAllUserExamSummaries, cancellationToken: pCancellationToken));
        }

        public async Task<IEnumerable<SesionResultadoModel>> GetByUserAsync(int pUserId, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<SesionResultadoModel>(
                new CommandDefinition(SqlGetByUser, new { pUserId }, cancellationToken: pCancellationToken));
        }

        public async Task SaveAsync(SesionResultadoModel pResultado, CancellationToken pCancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                new CommandDefinition(SqlSave,
                    new
                    {
                        pSesionId = pResultado.SesionId,
                        pUserId = pResultado.UserId,
                        pTotalScore = pResultado.TotalScore,
                        pGlobalLevel = pResultado.GlobalLevel,
                        pPassed = pResultado.Passed,
                        pTotalDurationSeconds = pResultado.TotalDurationSeconds,
                        pSkillComment = pResultado.SkillComment
                    },
                    cancellationToken: pCancellationToken));
        }
    }
}
