CREATE TABLE tDSVEXAMrespuestaD
(
    answer_id     INT            NOT NULL IDENTITY(1,1),
    sesion_id    INT            NOT NULL,
    competency_id INT            NOT NULL,
    answer_text   NVARCHAR(MAX)  NOT NULL,
    score         DECIMAL(4,2)   NULL,
    expertise_level NVARCHAR(30)   NULL,
    answered_at   DATETIME2      NOT NULL CONSTRAINT DF_tDSVEXAMrespuestaD_answered_at DEFAULT SYSDATETIME(),

    CONSTRAINT PK_tDSVEXAMrespuestaD PRIMARY KEY (answer_id),
    CONSTRAINT FK_tDSVEXAMrespuestaD_Sesion
        FOREIGN KEY (sesion_id)
        REFERENCES tDSVEXAMsesionE (sesion_id),
    CONSTRAINT FK_tDSVEXAMrespuestaD_Competencia
        FOREIGN KEY (competency_id)
        REFERENCES tDSVCOMPmatrizCompetencias (competency_id)
);
